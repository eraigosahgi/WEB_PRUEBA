Option Strict Off
Option Explicit On
Imports FworkHgi
Imports VB = Microsoft.VisualBasic

Public Class Cl_FuncionesLiquidar
	Dim Forma As Form
	Dim FuncionesForms As Cl_FuncionesForms
	Dim DtEmpleadosNuevos As DataTable = New DataTable()
	'Dim PstrEmpleado As String
	'Dim PIntContrato As Integer
	Dim XPStrConcepto As String
	Dim PDocumento As Integer
	Dim Pintvalor As Double
	Dim PintCuota As Double
	Dim PIntBase As Integer
	Dim PIntAcu As Integer
	Dim PintHoras As Single
	Dim PintDias As Double
	Dim GIntUVT As Double
	Dim PintTasa As Single
	Dim PstrSucursal As String
	Dim PstrCCosto As String
	Dim PstrSubCCosto As String

	Dim dtValores As DataTable
	Dim pagos As Double = 0
	Dim deduccionesPrioridadCero As Double = 0
	Dim deduccionesOtraPrioridad As Double = 0
	Dim netoEmpleado As Double = 0

	Dim saldoAnterior As Double = 0

	'Dim intRes As Single
	Public Function liqNet(ByVal PstrBanco As String, ByRef PBytTodos As Byte, ByRef PBytFormaPAgo As Byte, ByRef PintConsecutivo As Short, ByRef PstrSucursalI As String, ByRef PstrSucursalF As String, ByRef PstrCCostoI As String, ByRef pstrCCostoF As String, ByRef PstrSubCCostoI As String, ByRef PstrSubCCostoF As String, ByRef PbytVez As Byte) As Byte
		'Call CreaNetos(PstrBanco, PBytTodos, PBytFormaPAgo, PstrSucursal, PstrCCostoI, PstrSubCCosto)

	End Function

	Public Function liquidar(ByVal PstrBanco As String, ByVal PBolTodos As Boolean, ByVal PBytFormaPago As Byte, ByRef PintConsecutivo As Short, ByRef CboSucursal As HgiComboTabla, ByRef CboCCosto As HgiComboTabla, ByRef CboSubCCosto As HgiComboTabla, ByRef CboEmpleado As HgiComboTabla, ByRef PbytVez As Byte, ByVal PBolPrestamoEnVacaciones As Boolean, Optional Aplicativo_externo As Boolean = False, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Byte

		Try
			'Validacion Happgi
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
			Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
			Dim GintSalarioMinimo As Double = Cl_VariablesGlobalesNomina.GintSalarioMinimo
			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
				AgnoActual = obj_variables_globales.AgnoActual
				PeriodoActual = obj_variables_globales.PeriodoActual
				GintSalarioMinimo = obj_variables_globales.GintSalarioMinimo
			End If

			Try

				Cl_Versiones.EstablecerConfiguracionRegional()

				liquidar = 0

				GIntUVT = Cl_FuncionesBD.GetAnoCampoDouble(AgnoActual, "IntUVT", obj_variables_globales)
				Dim Msg As String = ""
				If GIntUVT = 0 Then
					Msg = "UVT debe ser un valor superior a 0"
				End If
				If GintSalarioMinimo = 0 Then
					Msg = "Salario Mínimo debe ser un valor superior a 0"
				End If

				If Len(Msg) > 0 Then

					If Aplicativo_externo = False Then
						Cl_Funciones.PararBarraProgreso()
						Cl_FuncionesForms.MensajeCritico(Msg, obj_variables_globales)
						Return 0
					Else
						Throw New ApplicationException(Msg)
					End If

				End If

			Catch ex As Exception

				Dim detalle_error As String = String.Empty
				If ex.InnerException IsNot Nothing Then
					detalle_error = ex.InnerException.Message
				End If
				Throw New ApplicationException(String.Format("1-{0} - {1}", ex.Message, detalle_error))
			End Try



			'Valida el parametro del calendario
			If Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntNovedadesP", obj_variables_globales) Then

				Try
					Call ActualizaBancoConsecutivo(PstrBanco, PintConsecutivo, obj_variables_globales)
					CargarNovedadesP(0, CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)
					CargarNovedadesP(1, CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)
					CargarNovedadesTurnoP(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)
					Call CreaNetos(PstrBanco, PBolTodos, PBytFormaPago, CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, True, obj_variables_globales)
				Catch ex As Exception

					Dim detalle_error As String = String.Empty
					If ex.InnerException IsNot Nothing Then
						detalle_error = ex.InnerException.Message
					End If
					Throw New ApplicationException(String.Format("2-{0} - {1}", ex.Message, detalle_error))
				End Try


			Else

				Try
					Call ActualizaBancoConsecutivo(PstrBanco, PintConsecutivo, obj_variables_globales)
				Catch ex As Exception

					Dim detalle_error As String = String.Empty
					If ex.InnerException IsNot Nothing Then
						detalle_error = ex.InnerException.Message
					End If
					Throw New ApplicationException(String.Format("3-{0} - {1}", ex.Message, detalle_error))
				End Try

				Try
					If ValidarContratos(obj_variables_globales) = False Then
						liquidar = 1
						Exit Function
					End If
				Catch ex As Exception

					Dim detalle_error As String = String.Empty
					If ex.InnerException IsNot Nothing Then
						detalle_error = ex.InnerException.Message
					End If
					Throw New ApplicationException(String.Format("4-{0} - {1}", ex.Message, detalle_error))
				End Try


				Try
					Liquidacion0(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, PBolPrestamoEnVacaciones, obj_variables_globales)
					CargarNovedadesTurnos(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)
					CargarEmpleadosNuevos(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)
					'Carga las incapacidades como novedad en el periodo
					CargarIncapacidades(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)
					RestarHoras(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)
				Catch ex As Exception

					Dim detalle_error As String = String.Empty
					If ex.InnerException IsNot Nothing Then
						detalle_error = ex.InnerException.Message
					End If
					Throw New ApplicationException(String.Format("5-{0} - {1}", ex.Message, detalle_error))
				End Try

				'Sep 4
				'Copelia caso 159669
				'Se quito porque Duplicaba los aportes en Plu
				'CargarVacacionesRetiro(CboSucursal, CboCCosto, CboSubCCosto1, CboEmpleado)

				Try
					'liquida las novedades relacionadas por turno
					CargarNovedadesTurnoG(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)
					CargarNovedadesTurnoP(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)
					'EliminarNovedadesTurno()

					'liquida las novedades relacionadas del periodo o generales
					CargarNovedadesG(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)
					CargarNovedadesP(0, CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)

					CargarVacaciones(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, False, obj_variables_globales)
					CargarNovedadesP(1, CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)
					RestarHorasXTurnos(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)

					liquidacion1(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)
					ActualizaNovedadesCeros(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)

					'Se realiza proceso  de cambiar el salario basico por el concepto de apoyo de sostenimiento  a los aprendices
					ActualizaApoyoSostenimiento(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)

					'Liquidacion2
					Liquidacion4(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales) ' horas extras

					Liquidacion5(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)

					Liquidacion6(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)

					LeerAcumuladoMes(CboEmpleado, False, True, 1, obj_variables_globales)


					Liquidacion7(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales) 'porcentaje a las horas de novedad
					Liquidacion16(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, True, obj_variables_globales)
					Liquidacion16(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, False, obj_variables_globales)

					Liquidacion8(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales) 'Valor por unidad'


					Liquidacion9(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)


					Liquidacion12(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)

					Liquidacion13(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)

					Liquidacion19(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales) ' Liquidacion Promedio Dominical Tipo 19

					Liquidacion3(1, CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales) 'Liquidacion  Ingresos por porcentaje
					'EliminaNoLiquidables(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado)

					'porcentaje a los conceptos matriculados Valida Base(Tipo Pago)
					Liquidacion22(1, CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)

					'Valor Fijo Para Salario mensual inferior a Base
					Liquidacion2(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales) ' Crea Subsidio Tte

					'Valor Fijo Para Salario Mayor a Base
					Liquidacion23(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)

					'Subsidio de Transporte Mensual
					Liquidacion10(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales) 'Subsidio Tte Horas Mes

					'Subsidio de Transporte Quincenal
					Liquidacion17(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)

					Liquidacion14(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)

					'Caso 712336 - Se ajusta para que haga parte el auxilio liquidado
					Liquidacion21(1, CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales) 'Liquidacion conceptos Embargos Judiciales

					'se eliminan los conceptos no liquidables antes de realizar la deducion de salud y pension caso 615583
					EliminaNoLiquidables(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)
					'calcula el valor para las novedades de aportes deducción de pensión y salud(porcentaje a los conceptos matriculados)
					Liquidacion3(2, CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales) 'Liquidacion  de Aportes

					Liquidacion24(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales) 'Liquidacion  de Aportes mensual

					'porcentaje a los conceptos matriculados Valida Base(Tipo Deducción)
					Liquidacion22(2, CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)

					ActualizaNovedadesCeros(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)
					'se valida si para los acumulados de retencion  y fondo de solidadrida toma la base del valor pagado en vacaciones o el acu
					If Cl_FuncionesBD.GetEmpresaCampoBoolean("IntVlrFondoSolidaridad", obj_variables_globales) = 1 Then
						LeerAcumuladoMes(CboEmpleado, False, False, 0, obj_variables_globales)
					Else
						LeerAcumuladoMes(CboEmpleado, True, False, 0, obj_variables_globales)
					End If

					Liquidacion15(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales) ' Fondo solidaidad Pensional
					EliminaNoLiquidables(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)
					LiquidacionRF11y18(1, CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales) ' retefte Proc 1
					LiquidacionRF11y18(2, CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales) ' retefte Proc 2
					'LiquidaPromDominical(CboSucursal, CboCCosto, CboSubCCosto1, CboEmpleado)

					EliminaNoLiquidables(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)

					'se omite proceso para que no se haga cada que se liquida nomina y que solo lo haga cuando se liquide vacaciones.
					'GeneraVacaciones(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)
					Call CreaNetos(PstrBanco, PBolTodos, PBytFormaPago, CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, True, obj_variables_globales)
					'si la deduccion queda saldo negativo actualzia la deduccion en cero
					ValidarSaldoNegativo(CboEmpleado, obj_variables_globales)
					' Actualzia los saldos de prestamos
					GeneraSaldos(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)

					'Actualiza los conceptos ingresados con valor 3 en la columna de sistema.
					ActualizaLiquidacion(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)

					Call CreaNetos(PstrBanco, PBolTodos, PBytFormaPago, CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, True, obj_variables_globales)
					EmpleadosNoDeducciones(CboEmpleado, obj_variables_globales)
					'Caso 292593 UGPP
					GetRiesgoAFP(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)
				Catch ex As Exception

					Dim detalle_error As String = String.Empty
					If ex.InnerException IsNot Nothing Then
						detalle_error = ex.InnerException.Message
					End If
					Throw New ApplicationException(String.Format("6-{0} - {1}", ex.Message, detalle_error))
				End Try



			End If
		Catch ex As Exception
			'Cl_Funciones.DesplegarError(ex)
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try

	End Function

	Private Sub Liquidacion0(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, ByVal PBolPrestamoEnVacaciones As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim PeriodicidadNomina As Integer
		Dim PeriodosMes As Integer
		'Validacion Happgi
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
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If


		Dim StrCondicionE As String
		StrCondicionE = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblEmpleados.StrSucursal", obj_variables_globales)
		StrCondicionE += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblEmpleados.StrCCosto", obj_variables_globales)
		StrCondicionE += Cl_FuncionesBD.GetCondCombo(CboSubCCosto, "TblEmpleados.StrSubCCosto", obj_variables_globales)
		StrCondicionE += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblEmpleados.StrIdEmpleado", obj_variables_globales)

		Dim StrCondicionL As String
		StrCondicionL = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblLiquidacion.StrSucursal", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblLiquidacion.StrCCosto", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboSubCCosto, "TblLiquidacion.StrSubCCosto", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)

		Dim Strsql As String

		PeriodicidadNomina = Cl_FuncionesBD.GetEmpresaCampoInteger("IntIntervalo", obj_variables_globales)
		Select Case PeriodicidadNomina
				' Semanal
			Case 0
				PeriodosMes = 4
				'"Decada"
			Case 1
				PeriodosMes = 3
				'"Catorcena" "Quincena"
			Case 2, 3
				PeriodosMes = 2

				'"Mes"
			Case 4
				PeriodosMes = 1
		End Select


		'Strsql = "UPDATE TblEmpleados "
		'Strsql = Strsql & " SET TblEmpleados.IntSalarioActual = TblEmpleadosContratos.IntSalarioActual,"
		'Strsql = Strsql & " TblEmpleados.DatFecIngreso = TblEmpleadosContratos.DatFecIngreso"
		'Strsql = Strsql & " From TblEmpleados INNER JOIN TblEmpleadosContratos ON (TblEmpleadosContratos.IntContrato = TblEmpleados.IntContratoActual) AND (TblEmpleados.StrIdEmpleado = TblEmpleadosContratos.StrEmpleado) "
		'Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		Strsql = " UPDATE TblEmpleadosContratos" & vbCrLf
		Strsql += "SET IntSalarioHora  = (IntSalarioActual /inthorasdia) / 30" & vbCrLf
		Strsql += "From TblEmpleadosContratos " & vbCrLf
		Strsql += "INNER JOIN TblEmpleados  ON TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado And TblEmpleadosContratos.IntContrato = TblEmpleados.IntContratoActual " & vbCrLf
		Strsql += "Where InthorasDia > 0" & vbCrLf
		Strsql += "And  IntEmpresaE =" & EmpresaActual & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Strsql = " UPDATE TblEmpleadosContratos" & vbCrLf
		Strsql += "SET IntSalarioHora  = 0" & vbCrLf
		Strsql += "From TblEmpleadosContratos " & vbCrLf
		Strsql += "INNER JOIN TblEmpleados  ON TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado And TblEmpleadosContratos.IntContrato = TblEmpleados.IntContratoActual " & vbCrLf
		Strsql += "Where InthorasDia =  0" & vbCrLf
		Strsql += "And  IntEmpresaE =" & EmpresaActual & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		BorraLiquidacion(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)





		' Carga Saldo Anterior
		Strsql = "Delete TblSaldosNom from TblSaldosNom" & vbCrLf
		Strsql += "Inner Join TblEmpleados on TblSaldosNom.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		'Strsql += "INNER JOIN TblEmpleadosContratos  ON TblEmpleados.StrIdEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato " & vbCrLf
		Strsql += "WHERE TblSaldosNom.intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And intAno = " & AgnoActual & vbCrLf
		Strsql += "AND intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += StrCondicionE
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)




		'Strsql = " INSERT INTO TblSaldosNom(IntAno, IntPeriodo, StrEmpleado, StrConcepto, IntDocumento, IntSaldoAnterior)" & vbCrLf

		Strsql = "SELECT " & EmpresaActual & vbCrLf
		Strsql += "," & AgnoActual & vbCrLf
		Strsql += "," & PeriodoActual & vbCrLf
		Strsql += ",StrEmpleado" & vbCrLf
		Strsql += ",StrConcepto" & vbCrLf
		Strsql += ",IntDocumento" & vbCrLf
		Strsql += ",IntSaldoActual" & vbCrLf
		Strsql += ",0" & vbCrLf
		'Strsql += ",IntCuota" & vbCrLf
		'Strsql += ",IntCuotaFija" & vbCrLf
		'Strsql += ",IntTasa" & vbCrLf
		Strsql += "From TblSaldosNom" & vbCrLf
		Strsql += "Inner Join TblEmpleados on TblSaldosNom.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "WHERE TblSaldosNom.IntEmpresa = " & EmpresaActual & vbCrLf
		If PeriodoActual = 1 Then
			Strsql += "And IntAno = " & AgnoActual - 1 & vbCrLf
			Strsql += "AND IntPeriodo = " & PeriodosAno1 & vbCrLf
		Else
			Strsql += "And IntAno = " & AgnoActual & vbCrLf
			Strsql += "AND IntPeriodo = " & PeriodoActual - 1 & vbCrLf

		End If
		Strsql += "AND IntSaldoActual <> 0" & vbCrLf
		Strsql += "AND TblEmpleados.IntEstado=1" & vbCrLf
		Strsql += StrCondicionE
		'Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
		Cl_FuncionesBD.TblSaldosNomInsertar(Strsql, 0, 1, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales)

		Strsql = "SELECT " & EmpresaActual & vbCrLf
		Strsql += "," & AgnoActual & vbCrLf
		Strsql += "," & PeriodoActual & vbCrLf
		Strsql += ",TblSaldosNom.StrEmpleado" & vbCrLf
		Strsql += ",StrConcepto" & vbCrLf
		Strsql += ",IntDocumento" & vbCrLf
		Strsql += ",IntSaldoActual" & vbCrLf
		Strsql += ",0" & vbCrLf
		'Strsql += ",IntCuota" & vbCrLf
		'Strsql += ",IntCuotaFija" & vbCrLf
		'Strsql += ",IntTasa" & vbCrLf
		Strsql += "From TblSaldosNom" & vbCrLf
		Strsql += "Inner Join TblEmpleados on TblSaldosNom.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "Inner Join TblEmpleadosContratos con On TblEmpleados.StrIdEmpleado = con.StrEmpleado and TblEmpleados.IntContratoActual= con.IntContrato " & vbCrLf
		Strsql += "WHERE TblSaldosNom.IntEmpresa = " & EmpresaActual & vbCrLf
		If PeriodoActual = 1 Then
			Strsql += "And IntAno = " & AgnoActual - 1 & vbCrLf
			Strsql += "AND IntPeriodo = " & PeriodosAno1 & vbCrLf
		Else
			Strsql += "And IntAno = " & AgnoActual & vbCrLf
			Strsql += "AND IntPeriodo = " & PeriodoActual - 1 & vbCrLf

		End If
		Strsql += "AND IntSaldoActual <> 0" & vbCrLf
		Strsql += "AND con.DatFecRetiro  BETWEEN '" & FechaInicial & "' AND '" & FechaFinal & "'" & vbCrLf
		Strsql += StrCondicionE
		'Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
		Cl_FuncionesBD.TblSaldosNomInsertar(Strsql, 0, 1, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales)

		CreaPrestamosNuevos(CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, obj_variables_globales)
		'se actualiza la cuota del mes para los prestamos
		Strsql = "UPDATE TblSaldosNom" & vbCrLf
		Strsql += "SET TblSaldosNom.intSalidas = TblPrestamos.intCuota" & vbCrLf
		Strsql += ", TblSaldosNom.IntCuota = TblPrestamos.intCuota" & vbCrLf
		Strsql += "From TblSaldosNom" & vbCrLf
		Strsql += "Inner Join TblEmpleados on TblSaldosNom.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN  TblPrestamos On TblSaldosNom.IntDocumento = TblPrestamos.IntDocumento and TblSaldosNom.StrEmpleado = TblPrestamos.StrEmpleado and TblSaldosNom.StrConcepto = TblPrestamos.StrConcepto" & vbCrLf
		'Strsql += "Where TblSaldosNom.IntSaldoAnterior  > TblPrestamos.intCuota" & vbCrLf
		Strsql += "Where TblSaldosNom.intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblSaldosNom.intAno = " & AgnoActual & vbCrLf
		Strsql += "AND TblSaldosNom.intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += StrCondicionE
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'se actualiza el interes cuando se maneja la financiacion
		Strsql = "UPDATE TblSaldosNom" & vbCrLf
		Strsql += "SET TblSaldosNom.IntInteres = (TblSaldosNom.IntSaldoAnterior + TblSaldosNom.IntIngresos) * (TblPrestamos.IntTasa / " & PeriodosMes & ")" & vbCrLf
		Strsql += "From TblSaldosNom" & vbCrLf
		Strsql += "Inner Join TblEmpleados on TblSaldosNom.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN  TblPrestamos On TblSaldosNom.IntDocumento = TblPrestamos.IntDocumento and TblSaldosNom.StrEmpleado = TblPrestamos.StrEmpleado and TblSaldosNom.StrConcepto = TblPrestamos.StrConcepto" & vbCrLf
		Strsql += "Where TblSaldosNom.intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblSaldosNom.intAno = " & AgnoActual & vbCrLf
		Strsql += "AND TblSaldosNom.intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "AND TblPrestamos.IntTipo= 1 " & vbCrLf
		Strsql += StrCondicionE

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'se actualiza el valor real del capidal a deducir restando los intereses cuando es financiacion
		Strsql = "UPDATE TblSaldosNom" & vbCrLf
		Strsql += "SET TblSaldosNom.intSalidas = TblSaldosNom.IntCuota - TblSaldosNom.IntInteres  " & vbCrLf
		Strsql += "From TblSaldosNom" & vbCrLf
		Strsql += "Inner Join TblEmpleados on TblSaldosNom.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN  TblPrestamos On TblSaldosNom.IntDocumento = TblPrestamos.IntDocumento and TblSaldosNom.StrEmpleado = TblPrestamos.StrEmpleado and TblSaldosNom.StrConcepto = TblPrestamos.StrConcepto" & vbCrLf
		Strsql += "Where TblSaldosNom.intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblSaldosNom.intAno = " & AgnoActual & vbCrLf
		Strsql += "AND TblSaldosNom.intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "AND TblPrestamos.IntTipo= 1 " & vbCrLf
		Strsql += StrCondicionE

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		Strsql = "UPDATE TblSaldosNom" & vbCrLf
		Strsql += "SET TblSaldosNom.intSalidas = TblSaldosNom.IntSaldoAnterior" & vbCrLf
		Strsql += "From TblSaldosNom" & vbCrLf
		Strsql += "Inner Join TblEmpleados on TblSaldosNom.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "Inner Join TblConceptosNom on TblSaldosNom.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "Where TblSaldosNom.IntSalidas > (TblSaldosNom.IntSaldoAnterior + TblSaldosNom.IntIngresos)  " & vbCrLf
		Strsql += "And TblSaldosNom.IntSaldoAnterior > 0" & vbCrLf
		Strsql += "And TblSaldosNom.intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblSaldosNom.intAno = " & AgnoActual & vbCrLf
		Strsql += "AND TblSaldosNom.intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "AND TblConceptosNom.intControlSaldo = 1" & vbCrLf
		Strsql += StrCondicionE
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Strsql = "UPDATE TblSaldosNom" & vbCrLf
		Strsql += "SET TblSaldosNom.intSalidas = 0" & vbCrLf
		Strsql += "From TblSaldosNom" & vbCrLf
		Strsql += "Inner Join TblEmpleados on TblSaldosNom.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "Inner Join TblConceptosNom on TblSaldosNom.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "Where TblSaldosNom.IntSalidas > (TblSaldosNom.IntSaldoAnterior + TblSaldosNom.IntIngresos)  " & vbCrLf
		Strsql += "And TblSaldosNom.IntSaldoAnterior < 0" & vbCrLf
		Strsql += "And TblSaldosNom.intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblSaldosNom.intAno = " & AgnoActual & vbCrLf
		Strsql += "AND TblSaldosNom.intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "AND TblConceptosNom.intControlSaldo = 1" & vbCrLf
		Strsql += StrCondicionE
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)



		'Strsql = "INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, IntDocumento,IntHoras, intValor, IntSaldo, IntCuota, intSaldoAnt, StrSucursal, StrCCosto, StrSubCCosto,IntTasa )" & vbCrLf
		Strsql = "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TblSaldosNom.IntAno" & vbCrLf
		Strsql += ",TblSaldosNom.IntPeriodo" & vbCrLf
		Strsql += ",TblSaldosNom.StrEmpleado" & vbCrLf
		Strsql += ",TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += ",TblSaldosNom.StrConcepto" & vbCrLf
		Strsql += ",TblSaldosNom.IntDocumento" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",TblSaldosNom.IntSalidas" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		'Strsql += ",TblSaldosNom.IntSaldoActual + TblSaldosNom.IntIngresos - TblSaldosNom.IntSalidas AS Expr1" & vbCrLf
		Strsql += ",TblSaldosNom.IntSaldoAnterior + TblSaldosNom.IntIngresos - TblSaldosNom.IntSalidas AS Expr1" & vbCrLf
		Strsql += ",TblSaldosNom.IntSalidas" & vbCrLf
		'Strsql += ",TblSaldosNom.IntSaldoActual" & vbCrLf
		Strsql += ",TblSaldosNom.IntSaldoAnterior + TblSaldosNom.IntIngresos AS Expr1" & vbCrLf
		If PBolPrestamoEnVacaciones Then
			Strsql += ",0" & vbCrLf
		Else
			Strsql += ",1" & vbCrLf
		End If
		Strsql += ",TblEmpleados.StrSucursal" & vbCrLf
		Strsql += ",TblEmpleados.StrCCosto" & vbCrLf
		Strsql += ",TblEmpleados.StrSubCCosto" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",''" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += "FROM TblEmpleados INNER JOIN TblSaldosNom ON TblEmpleados.StrIdEmpleado = TblSaldosNom.StrEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblEmpleadosContratos  ON TblEmpleados.StrIdEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato " & vbCrLf
		Strsql += "Where TblSaldosNom.intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblSaldosNom.intAno = " & AgnoActual & vbCrLf
		Strsql += "AND TblSaldosNom.intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "AND TblEmpleados.IntEstado=1" & vbCrLf
		Strsql += StrCondicionE
		'Strsql += "And Strconcepto in(Select StrIdconcepto from TblConceptosNom" & vbCrLf
		'Strsql += "Where (TblConceptosNom.intPeriodicidad = 0"
		'Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento",obj_variables_globales) & ")"

		'Strsql += ")" & vbCrLf
		Cl_FuncionesBD.TblLiquidacionInsertar(Strsql, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales)

		'inserta los prestamos de los empleados  retirados en el periodo
		Strsql = "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TblSaldosNom.IntAno" & vbCrLf
		Strsql += ",TblSaldosNom.IntPeriodo" & vbCrLf
		Strsql += ",TblSaldosNom.StrEmpleado" & vbCrLf
		Strsql += ",TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += ",TblSaldosNom.StrConcepto" & vbCrLf
		Strsql += ",TblSaldosNom.IntDocumento" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",TblSaldosNom.IntSalidas" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		'Strsql += ",TblSaldosNom.IntSaldoActual + TblSaldosNom.IntIngresos - TblSaldosNom.IntSalidas AS Expr1" & vbCrLf
		Strsql += ",TblSaldosNom.IntSaldoAnterior + TblSaldosNom.IntIngresos - TblSaldosNom.IntSalidas AS Expr1" & vbCrLf
		Strsql += ",TblSaldosNom.IntSalidas" & vbCrLf
		'Strsql += ",TblSaldosNom.IntSaldoActual" & vbCrLf
		Strsql += ",TblSaldosNom.IntSaldoAnterior + TblSaldosNom.IntIngresos AS Expr1" & vbCrLf
		If PBolPrestamoEnVacaciones Then
			Strsql += ",0" & vbCrLf
		Else
			Strsql += ",1" & vbCrLf
		End If
		Strsql += ",TblEmpleados.StrSucursal" & vbCrLf
		Strsql += ",TblEmpleados.StrCCosto" & vbCrLf
		Strsql += ",TblEmpleados.StrSubCCosto" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",''" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += "FROM TblEmpleados INNER JOIN TblSaldosNom ON TblEmpleados.StrIdEmpleado = TblSaldosNom.StrEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblEmpleadosContratos  ON TblEmpleados.StrIdEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato " & vbCrLf
		Strsql += "Where TblSaldosNom.intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblSaldosNom.intAno = " & AgnoActual & vbCrLf
		Strsql += "AND TblSaldosNom.intPeriodo = " & PeriodoActual & vbCrLf
		'Strsql += "AND TblEmpleados.IntEstado=1" & vbCrLf
		Strsql += "AND TblEmpleadosContratos.DatFecRetiro BETWEEN '" & FechaInicial & "' AND '" & FechaFinal & "'" & vbCrLf
		Strsql += StrCondicionE

		Cl_FuncionesBD.TblLiquidacionInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales)

		'Inserta los intereses cuando  no es por cuota fija
		Strsql = "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TblSaldosNom.IntAno" & vbCrLf
		Strsql += ",TblSaldosNom.IntPeriodo" & vbCrLf
		Strsql += ",TblSaldosNom.StrEmpleado" & vbCrLf
		Strsql += ",TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += ",TblConceptosNom.StrConceptoDed" & vbCrLf
		Strsql += ",TblSaldosNom.IntDocumento" & vbCrLf
		Strsql += ",0" & vbCrLf
		If GIntDiasCalendario > 0 Then
			Strsql += ",(TblSaldosNom.IntSaldoAnterior * TblPrestamos.IntTasa ) / (30 / " & GIntDiasCalendario & ")" & vbCrLf
		Else
			Strsql += ",0" & vbCrLf
		End If
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		If PBolPrestamoEnVacaciones = 1 Then
			Strsql += ",0" & vbCrLf
		Else
			Strsql += ",1" & vbCrLf
		End If
		Strsql += ",TblEmpleados.StrSucursal" & vbCrLf
		Strsql += ",TblEmpleados.StrCCosto" & vbCrLf
		Strsql += ",TblEmpleados.StrSubCCosto" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",''" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += "FROM TblSaldosNom" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TblSaldosNom.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblSaldosNom.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN  TblPrestamos On TblSaldosNom.IntDocumento = TblPrestamos.IntDocumento and TblSaldosNom.StrEmpleado = TblPrestamos.StrEmpleado and TblSaldosNom.StrConcepto = TblPrestamos.StrConcepto" & vbCrLf
		Strsql += "Where TblSaldosNom.intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblSaldosNom.intAno = " & AgnoActual & vbCrLf
		Strsql += "AND TblSaldosNom.intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += StrCondicionE
		Strsql += "AND TblPrestamos.IntTasa <> 0" & vbCrLf
		Strsql += "AND TblEmpleados.IntEstado=1" & vbCrLf
		Strsql += "AND TblPrestamos.IntTipo= 0 " & vbCrLf
		Cl_FuncionesBD.TblLiquidacionInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales)


		'Inserta los intereses  de la financiacion cuando es por cuota fija
		Strsql = "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TblSaldosNom.IntAno" & vbCrLf
		Strsql += ",TblSaldosNom.IntPeriodo" & vbCrLf
		Strsql += ",TblSaldosNom.StrEmpleado" & vbCrLf
		Strsql += ",TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += ",TblConceptosNom.StrConceptoDed" & vbCrLf
		Strsql += ",TblSaldosNom.IntDocumento" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",TblSaldosNom.IntInteres " & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		If PBolPrestamoEnVacaciones = 1 Then
			Strsql += ",0" & vbCrLf
		Else
			Strsql += ",1" & vbCrLf
		End If
		Strsql += ",TblEmpleados.StrSucursal" & vbCrLf
		Strsql += ",TblEmpleados.StrCCosto" & vbCrLf
		Strsql += ",TblEmpleados.StrSubCCosto" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",''" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += "FROM TblSaldosNom" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TblSaldosNom.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblSaldosNom.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN  TblPrestamos On TblSaldosNom.IntDocumento = TblPrestamos.IntDocumento and TblSaldosNom.StrEmpleado = TblPrestamos.StrEmpleado and TblSaldosNom.StrConcepto = TblPrestamos.StrConcepto" & vbCrLf
		Strsql += "Where TblSaldosNom.intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblSaldosNom.intAno = " & AgnoActual & vbCrLf
		Strsql += "AND TblSaldosNom.intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += StrCondicionE
		Strsql += "AND TblPrestamos.IntTasa <> 0" & vbCrLf
		Strsql += "AND TblEmpleados.IntEstado=1" & vbCrLf
		Strsql += "AND TblPrestamos.IntTipo= 1 " & vbCrLf
		Cl_FuncionesBD.TblLiquidacionInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales)



		Strsql = "UPDATE TblLiquidacion " & vbCrLf
		Strsql += "SET TblLiquidacion.intValor = 0" & vbCrLf
		Strsql += "From TblLiquidacion " & vbCrLf
		Strsql += "Inner Join TblEmpleados on TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "WHERE TblLiquidacion.IntEmpresa=" & EmpresaActual & vbCrLf
		Strsql += "And TblLiquidacion.IntAno=" & AgnoActual & vbCrLf
		Strsql += "AND TblLiquidacion.IntPeriodo=" & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicionL
		'Strsql += "Where  TblConceptosNom.IntPeriodicidad<>" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento",obj_variables_globales) & vbCrLf
		Strsql += "And Strconcepto in(Select StrIdconcepto from TblConceptosNom" & vbCrLf
		Strsql += "Where (TblConceptosNom.intPeriodicidad <> 0"
		Strsql += "And TblConceptosNom.intPeriodicidad <>" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")"
		Strsql += ")" & vbCrLf


		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'Strsql = " UPDATE TblSaldosNomTmp SET TblSaldosNomTmp.intSalidas = TblSaldosNomTmp.intCuota "
		'Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'Strsql = " UPDATE TblSaldosNomTmp SET TblSaldosNomTmp.IntSaldoActual = TblSaldosNomTmp.IntSaldoAnterior + TblSaldosNomTmp.IntIngresos - TblSaldosNomTmp.IntSalidas"
		'Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)




	End Sub



	Private Sub Liquidacion9(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String
		Dim StrCondicionL As String
		Dim StrCondicionE As String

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
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If

		StrCondicionL = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblLiquidacion.StrSucursal", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblLiquidacion.StrCCosto", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblLiquidacion.StrSubCCosto", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)

		StrCondicionE = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblEmpleados.StrSucursal", obj_variables_globales)
		StrCondicionE += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblEmpleados.StrCCosto", obj_variables_globales)
		StrCondicionE += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblEmpleados.StrSubCCosto", obj_variables_globales)
		StrCondicionE += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrIdEmpleado", obj_variables_globales)


		' Borra las novedades ya liquidadas tipo 9

		Strsql = "DELETE TblLiquidacion From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
		Strsql += "Where intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And intAno = " & AgnoActual & vbCrLf
		Strsql += "AND intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "AND intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicionE & vbCrLf
		Strsql += "And StrConcepto in (Select StrIdConcepto From TblConceptosNom Where intFormaLiquida = 9)" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		' elimina los datos temporales
		Strsql = "DELETE  FROM TmpTemporal" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'Saca El valor de la sumatoria de conceptos para mirar la base
		Strsql = "INSERT INTO TmpTemporal ( IntAno, intPeriodo, StrEmpleado, StrConcepto, intValor )" & vbCrLf
		Strsql += "SELECT TblLiquidacion.IntAno" & vbCrLf
		Strsql += ",TblLiquidacion.IntPeriodo" & vbCrLf
		Strsql += ",TblLiquidacion.StrEmpleado" & vbCrLf
		Strsql += ",TblLiqConceptos.StrConceptoPPal" & vbCrLf
		Strsql += ",Sum(TblLiquidacion.intValor) AS SumaDeintValor " & vbCrLf
		Strsql += "FROM TblLiquidacion " & vbCrLf
		'Strsql += "FROM TblCalendarioNom "
		Strsql += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StridConcepto" & vbCrLf
		Strsql += "INNER JOIN TblLiqConceptos ON TblConceptosNom.StridConcepto = TblLiqConceptos.StrConceptoLiq" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StridConcepto" & vbCrLf
		Strsql += "Where TblLiquidacion.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And TblLiquidacion.IntPeriodo = " & PeriodoActual & vbCrLf
		Strsql += StrCondicionL & vbCrLf
		Strsql += "and TblConceptos_1.intFormaLiquida=9 " & vbCrLf
		Strsql += "GROUP BY TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, TblConceptos_1.intFormaLiquida" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'Calcula el valor para los conceptos tipo 9 y los lleva a las Liquidacion
		Strsql = "INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor,StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ", TmpTemporal.IntAno" & vbCrLf
		Strsql += ",TmpTemporal.IntPeriodo" & vbCrLf
		Strsql += ",TmpTemporal.StrEmpleado" & vbCrLf
		Strsql += ",TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += ",TmpTemporal.StrConcepto" & vbCrLf
		Strsql += ",(TblEmpleadosContratos.IntSalarioHora * (TblCalendarioNom.intDias*TblEmpleados.IntHorasDia)) - ([TmpTemporal].[intvalor]) AS Expr1" & vbCrLf
		Strsql += ",TblEmpleados.StrSucursal" & vbCrLf
		Strsql += ",TblEmpleados.StrCCosto" & vbCrLf
		Strsql += ",TblEmpleados.StrSubCCosto" & vbCrLf
		Strsql += ",TmpTemporal.intvalor" & vbCrLf
		'Strsql += "FROM TblEmpleados INNER JOIN (TblConceptosNom INNER JOIN (TblCalendarioNom INNER JOIN TmpTemporal ON (TblCalendarioNom.IntPeriodo = TmpTemporal.IntPeriodo) AND (TblCalendarioNom.IntAno = TmpTemporal.IntAno)) ON TblConceptosNom.StrIdConcepto = TmpTemporal.StrConcepto) ON TblEmpleados.StrIdEmpleado = TmpTemporal.StrEmpleado" & vbCrLf
		Strsql += "From TmpTemporal " & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TmpTemporal.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblEmpleadosContratos  ON TblEmpleados.StrIdEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato " & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TmpTemporal.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom ON TmpTemporal.IntAno = TblCalendarioNom.IntAno  And TmpTemporal.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += " AND TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "WHERE TblConceptosNom.intFormaLiquida=9 " & vbCrLf
		Strsql += "AND TblConceptosNom.IntLiquidaPorEmpleado=0" & vbCrLf
		Strsql += StrCondicionE & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)



		Strsql = "INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TmpTemporal.IntAno" & vbCrLf
		Strsql += ",TmpTemporal.IntPeriodo" & vbCrLf
		Strsql += ",TmpTemporal.StrEmpleado" & vbCrLf
		Strsql += ",TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += ",TmpTemporal.StrConcepto" & vbCrLf
		Strsql += ",(TblEmpleadosContratos.IntSalarioHora * (TblCalendarioNom.intDias*TblEmpleados.IntHorasDia)) - ([TmpTemporal].[intvalor]) AS Expr1" & vbCrLf
		Strsql += ",TblEmpleados.StrSucursal" & vbCrLf
		Strsql += ",TblEmpleados.StrCCosto" & vbCrLf
		Strsql += ",TblEmpleados.StrSubCCosto" & vbCrLf
		Strsql += ",TmpTemporal.intvalor" & vbCrLf
		'Strsql += "FROM (TblEmpleados INNER JOIN (TblConceptosNom INNER JOIN (TblCalendarioNom INNER JOIN TmpTemporal ON (TblCalendarioNom.IntPeriodo = TmpTemporal.IntPeriodo) AND (TblCalendarioNom.IntAno = TmpTemporal.IntAno)) ON TblConceptosNom.StrIdConcepto = TmpTemporal.StrConcepto) ON TblEmpleados.StrIdEmpleado = TmpTemporal.StrEmpleado) INNER JOIN TblConceptoEmpleado ON (TblConceptosNom.StrIdConcepto = TblConceptoEmpleado.StrConcepto) AND (TblEmpleados.StrIdEmpleado = TblConceptoEmpleado.StrEmpleado)" & vbCrLf
		Strsql += "From TmpTemporal " & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TmpTemporal.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblEmpleadosContratos  ON TblEmpleados.StrIdEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato " & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TmpTemporal.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom ON TmpTemporal.IntAno = TblCalendarioNom.IntAno  And TmpTemporal.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += " AND TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "WHERE TblConceptosNom.intFormaLiquida =9" & vbCrLf
		Strsql += StrCondicionE & vbCrLf
		Strsql += "AND TblConceptosNom.IntLiquidaPorEmpleado=1" & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
	End Sub

	Private Sub liquidacion1(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		' Actualiza la liquidacion de pagos tipo 1
		Dim Strsql As String
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
		End If

		Dim StrCondicion As String
		StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblLiquidacion.StrSucursal", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblLiquidacion.StrCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblLiquidacion.StrSubCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)



		'Strsql = "UPDATE TblLiquidacion"
		'Strsql = Strsql & " SET TblLiquidacion.intAno = TblCalendarioNom.Intano"
		'Strsql = Strsql & ", TblLiquidacion.IntPeriodo = TblCalendarioNom.Intperiodo"
		'Strsql = Strsql & ", TblLiquidacion.StrEmpleado = tblempleados.StrIdEmpleado"
		'Strsql = Strsql & ", TblLiquidacion.StrConcepto = TblConceptosNom.StridConcepto"
		'Strsql = Strsql & ", TblLiquidacion.intValor = round(tblempleados.intsalarioHora*TblLiquidacion.inthoras,0)"
		'Strsql = Strsql & ", TblLiquidacion.intAcu = round(tblempleados.intsalarioHora*TblLiquidacion.inthoras,0)"
		'Strsql = Strsql & " From TblCalendarioNom INNER JOIN (TblEmpleados INNER JOIN (TblConceptosNom INNER JOIN TblLiquidacion ON TblConceptosNom.StridConcepto = TblLiquidacion.StrConcepto) ON TblEmpleados.StrIdEmpleado = TblLiquidacion.StrEmpleado) ON (TblCalendarioNom.intPeriodo = TblLiquidacion.intPeriodo) AND (TblCalendarioNom.intAno = TblLiquidacion.IntAno) "
		'Strsql = Strsql & " WHERE TblConceptosNom.intFormaLiquida = 1 "
		'Strsql = Strsql & " AND TblCalendarioNom.intAno = " & AgnoActual
		'Strsql = Strsql & " AND TblCalendarioNom.intPeriodo= " & PeriodoActual
		'Strsql += StrCondicion



		Strsql = "UPDATE TblLiquidacion" & vbCrLf
		Strsql += "Set TblLiquidacion.intValor = round((TblEmpleadosContratos.IntSalarioActual/CONVERT(decimal(19,12), (TblEmpleados.IntHorasDia*30)))*TblLiquidacion.inthoras,1)" & vbCrLf
		Strsql += ",TblLiquidacion.intAcu =       round((TblEmpleadosContratos.IntSalarioActual/CONVERT(decimal(19,12), (TblEmpleados.IntHorasDia*30)))*TblLiquidacion.inthoras,1)" & vbCrLf
		Strsql += "From TblLiquidacion " & vbCrLf
		Strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
		Strsql += "INNER JOIN TblEmpleadosContratos  ON TblEmpleados.StrIdEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato " & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblConceptosNom.StridConcepto = TblLiquidacion.StrConcepto " & vbCrLf
		Strsql += "Where TblLiquidacion.intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "AND TblLiquidacion.intAno = " & AgnoActual & vbCrLf
		Strsql += "AND TblLiquidacion.intPeriodo= " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += "And TblConceptosNom.intFormaLiquida = 1 " & vbCrLf

		Strsql += StrCondicion & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

	End Sub

	Private Sub ActualizaNovedadesCeros(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String
		Dim StrCondicion As String
		'Validacion Happgi
		Dim AgnoActual As String = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As String = Cl_VariablesGlobales.PeriodoActual
		If Not IsNothing(obj_variables_globales) Then
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
		End If

		StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblLiquidacion.StrSucursal", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblLiquidacion.StrCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblLiquidacion.StrSubCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)




		Strsql = "UPDATE TblLiquidacion" & vbCrLf
		Strsql += "SET TblLiquidacion.IntSaldo = [tblLiquidacion].[intsaldoant]-[tblLiquidacion].[intvalor]" & vbCrLf
		Strsql += "From TblConceptosNom " & vbCrLf
		Strsql += "INNER JOIN TblLiquidacion ON TblConceptosNom.StrIdConcepto = TblLiquidacion.StrConcepto " & vbCrLf
		Strsql += "inner join  TblEmpleados on TblLiquidacion.StrEmpleado = tblEmpleados.strIdEmpleado" & vbCrLf
		Strsql += "Where TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
		Strsql += "AND TblLiquidacion.IntPeriodo= " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "And TblConceptosNom.IntCtaCte=1" & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

	End Sub

	''' <summary>
	''' Elimina los valores de los conceptos que no son liquidables ya cargados en la tabla TblLiquidacion
	''' </summary>
	''' <param name="CboSucursal">Sucursal</param>
	''' <param name="CboCCosto">Centro de Costo</param>
	''' <param name="CboSubCCosto1">Subcentro de Costo</param>
	''' <param name="CboEmpleado">Empleado(s)</param>
	''' <remarks></remarks>
	Private Sub EliminaNoLiquidables(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim Strsql As String
		Dim StrConcepto As String
		Dim StrRegimen As String
		Dim StrEmpleado As String
		Dim StrSucursal As String
		Dim StrCCosto As String
		Dim StrSubCCosto1 As String
		Dim StrCargo As String
		Dim Cmd As New Cl_EjecutarSQL
		Dim Lector As New DataTable
		Dim j As Long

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
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If


		Strsql = "Select StrConcepto as Concepto" & vbCrLf
		Strsql += ",StrEmpleado as Empleado" & vbCrLf
		Strsql += ",StrRegimen as Regimen" & vbCrLf
		Strsql += ",StrSucursal as Sucursal" & vbCrLf
		Strsql += ",StrCCosto as CCosto" & vbCrLf
		Strsql += ",StrSubCCosto as SubCCosto" & vbCrLf
		Strsql += ",StrCargo as Cargo" & vbCrLf
		Strsql += "From TblNoLiquidables" & vbCrLf
		Strsql += "WHERE StrConcepto <> '0'" & vbCrLf

		Lector = Cmd.SelectSql(Strsql)
		For j = 0 To Lector.Rows.Count - 1
			StrConcepto = Lector.Rows(j).Item("Concepto")
			Try
				StrRegimen = Lector.Rows(j).Item("Regimen")
			Catch ex As Exception
				Cl_FuncionesForms.MensajeAdvierte("El Concepto " & StrConcepto & " en los no liquidables no tiene parametrizado el regimen ", obj_variables_globales)
				StrRegimen = "*"
			End Try
			Try
				StrEmpleado = Lector.Rows(j).Item("Empleado")
			Catch ex As Exception
				Cl_FuncionesForms.MensajeAdvierte("El Concepto " & StrConcepto & " en los no liquidables no tiene parametrizado el empleado ", obj_variables_globales)
				StrEmpleado = "*"
			End Try

			Try
				StrSucursal = Lector.Rows(j).Item("Sucursal")
			Catch ex As Exception
				Cl_FuncionesForms.MensajeAdvierte("El Concepto " & StrConcepto & " en los no liquidables no tiene parametrizado la sucursal ", obj_variables_globales)
				StrSucursal = "*"
			End Try
			Try
				StrCCosto = Lector.Rows(j).Item("CCosto")
			Catch ex As Exception
				Cl_FuncionesForms.MensajeAdvierte("El Concepto " & StrConcepto & " en los no liquidables no tiene parametrizado el centro de costo ", obj_variables_globales)
				StrCCosto = "*"
			End Try
			Try
				StrSubCCosto1 = Lector.Rows(j).Item("SubCCosto")
			Catch ex As Exception
				Cl_FuncionesForms.MensajeAdvierte("El Concepto " & StrConcepto & " en los no liquidables no tiene parametrizado el subcentro de costo ", obj_variables_globales)
				StrSubCCosto1 = "*"
			End Try
			Try
				StrCargo = Lector.Rows(j).Item("Cargo")
			Catch ex As Exception
				Cl_FuncionesForms.MensajeAdvierte("El Concepto " & StrConcepto & " en los no liquidables no tiene parametrizado el Cargo", obj_variables_globales)
				StrCargo = "*"
			End Try


			Strsql = "UPDATE TblLiquidacion " & vbCrLf
			Strsql += "SET TblLiquidacion.intValor = 0" & vbCrLf
			Strsql += ",TblLiquidacion.intAcu = 0" & vbCrLf
			Strsql += ",TblLiquidacion.intHoras = 0" & vbCrLf
			Strsql += "From TblLiquidacion" & vbCrLf
			Strsql += "WHERE TblLiquidacion.IntEmpresa=" & EmpresaActual & vbCrLf
			Strsql += "And TblLiquidacion.IntAno=" & AgnoActual & vbCrLf
			Strsql += "AND TblLiquidacion.IntPeriodo=" & PeriodoActual & vbCrLf
			Strsql += "AND TblLiquidacion.StrConcepto='" & StrConcepto & "'" & vbCrLf
			Strsql += "AND StrEmpleado in(" & SqlNoLiq(StrRegimen, StrEmpleado, StrSucursal, StrCCosto, StrSubCCosto1, StrCargo) & ")" & vbCrLf

			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
		Next
	End Sub
	''' <summary>
	''' Obtiene la consulta de los empleados no liquidables.
	''' </summary>
	''' <param name="PStrRegimen">Regimen</param>
	''' <param name="PStrEmpleado">Empleado</param>
	''' <param name="PStrSucursal">Sucursal</param>
	''' <param name="PStrCCosto">CCosto</param>
	''' <param name="PStrSubCCosto1">SubCCosto</param>
	''' <param name="PStrCargo">Cargo</param>
	''' <returns>Consulta del SQL</returns>
	''' <remarks></remarks>
	Private Function SqlNoLiq(PStrRegimen As String, PStrEmpleado As String, PStrSucursal As String, PStrCCosto As String, PStrSubCCosto1 As String, PStrCargo As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Dim StrSql As String
		Dim StrCondicion As String
		Dim CboRegimen As New HgiComboTabla
		Dim CboEmpleado As New HgiComboTabla
		Dim CboSucursal As New HgiComboTabla
		Dim CboCCosto As New HgiComboTabla
		Dim CboSubCCosto1 As New HgiComboTabla
		Dim CboCargo As New HgiComboTabla

		CboRegimen.TxtClave.Text = PStrRegimen
		CboEmpleado.TxtClave.Text = PStrEmpleado
		CboSucursal.TxtClave.Text = PStrSucursal
		CboCCosto.TxtClave.Text = PStrCCosto
		CboSubCCosto1.TxtClave.Text = PStrSubCCosto1
		CboCargo.TxtClave.Text = PStrCargo

		StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblEmpleados.StrSucursal", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblEmpleados.StrCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblEmpleados.StrSubCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblEmpleados.StrIdEmpleado", obj_variables_globales) & vbCrLf
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboRegimen, "TblEmpleados.IntRegimen", obj_variables_globales) & vbCrLf
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCargo, "TblEmpleados.StrCargo", obj_variables_globales) & vbCrLf

		StrSql = "Select StrIdEmpleado as StrEmpleado" & vbCrLf
		StrSql += "From TblEmpleados" & vbCrLf
		StrSql += "Where IntEstado = IntEstado" & vbCrLf
		StrSql += StrCondicion

		Return StrSql



	End Function
	Private Sub XEliminaNoLiquidables(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String
		Dim StrCondicionL As String
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
		End If
		StrCondicionL = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblLiquidacion.StrSucursal", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblLiquidacion.StrCCosto", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblLiquidacion.StrSubCCosto", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)

		Strsql = "UPDATE TblLiquidacion " & vbCrLf
		Strsql += "SET TblLiquidacion.intValor = 0" & vbCrLf
		Strsql += ",TblLiquidacion.intAcu = 0" & vbCrLf
		Strsql += ",TblLiquidacion.intHoras = 0" & vbCrLf
		'Strsql += "From TblLiquidacion  INNER JOIN TblNoLiquidables ON (TblLiquidacion.StrConcepto = TblNoLiquidables.StrConcepto) AND (TblLiquidacion.StrEmpleado = TblNoLiquidables.StrEmpleado) " & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblNoLiquidables ON TblLiquidacion.StrConcepto = TblNoLiquidables.StrConcepto AND TblLiquidacion.StrEmpleado = TblNoLiquidables.StrEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
		Strsql += "WHERE TblLiquidacion.IntEmpresa=" & EmpresaActual & vbCrLf
		Strsql += "And TblLiquidacion.IntAno=" & AgnoActual & vbCrLf
		Strsql += "AND TblLiquidacion.IntPeriodo=" & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicionL & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


	End Sub

	Private Sub CargarNovedadesTurnos(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String
		Dim PintTurno As Short
		Dim Cmd As New Cl_EjecutarSQL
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
			Cmd.CerrarConexionSQL(obj_variables_globales)
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If

		Dim Lector As New DataTable
		Dim Lector1 As New DataTable
		Dim ValorCombo As String = CboEmpleado.TxtClave.Text
		Dim j As Long


		Dim FechaIni As Date = Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial", obj_variables_globales)
		Dim FechaFin As Date = Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal", obj_variables_globales)

		Dim StrCondicion As String
		StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblNovedadesP.StrSucursal", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblNovedadesP.StrCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblNovedadesP.StrSubCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblNovedadesP.StrEmpleado", obj_variables_globales)


		Strsql = "delete TblNovedadesP" & vbCrLf
		Strsql += "From TblNovedadesP" & vbCrLf
		Strsql += "Inner Join TblEmpleados on TblNovedadesP.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "Where TblNovedadesP.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And Intano = " & AgnoActual & vbCrLf
		Strsql += "And IntPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And IntOrigen = 1" & vbCrLf
		Strsql += "And IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicion
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		Strsql = "Select IntIdTurno as Turno" & vbCrLf
		Strsql += "From TblTurnos" & vbCrLf
		Strsql += "inner join TblEmpleados E on E.IntTurno = TblTurnos.IntIdTurno" & vbCrLf
		Strsql += "where IntIdTurno= IntIdTurno" & vbCrLf
		Strsql += Cl_FuncionesBD.GetCondCombo(CboSucursal, "E.StrSucursal", obj_variables_globales)
		Strsql += Cl_FuncionesBD.GetCondCombo(CboCCosto, "E.StrCCosto", obj_variables_globales)
		Strsql += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "E.StrSubCCosto", obj_variables_globales)
		Strsql += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "E.StrIdEmpleado", obj_variables_globales)
		Strsql += " group by Intidturno"
		Lector = Cmd.SelectSql(Strsql, obj_variables_globales)
		For j = 0 To Lector.Rows.Count - 1
			PintTurno = Lector.Rows(j).Item("Turno")
			Call ResumirDetalleDelTurno(PintTurno, CboSucursal, CboCCosto, CboSubCCosto1, CboEmpleado, GIntDiasCalendario, 0, obj_variables_globales)
		Next




	End Sub

	Private Sub CargarNovedadesP(ByVal PBytOrigen As Byte, ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String

		Dim Cmd As New Cl_EjecutarSQL

		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim VacacionesEnNomina As Byte = Cl_VariablesGlobales.VacacionesEnNomina

		If Not IsNothing(obj_variables_globales) Then
			Cmd.CerrarConexionSQL(obj_variables_globales)
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			VacacionesEnNomina = obj_variables_globales.VacacionesEnNomina
		End If

		Dim Dt As New DataTable
		Dim StrCondicion As String
		Try

			StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblNovedadesP.StrSucursal", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblNovedadesP.StrCCosto", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblNovedadesP.StrSubCCosto", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblNovedadesP.StrEmpleado", obj_variables_globales)

			'Strsql = "INSERT INTO TblLiquidacion (IntEmpresa,IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto,IntDocumento,intHoras, intValor,IntSaldo,IntCuota,IntSaldoAnt,StrSucursal,StrCCosto,StrSubCCosto,IntBase,IntAcu,IntTasa,DatFecha, intHorasW,StrObservaciones,IntOrigen )" & vbCrLf
			Strsql = "SELECT " & EmpresaActual & vbCrLf
			Strsql += ",IntAno" & vbCrLf
			Strsql += ",IntPeriodo" & vbCrLf
			'Strsql += ",TblNovedadesP.StrEmpleado " & vbCrLf
			Strsql += ",TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += ",TblNovedadesP.IntContrato " & vbCrLf
			'Strsql += ",StrConcepto as Concepto" & vbCrLf
			Strsql += ",TblConceptosNom.StrIdConcepto" & vbCrLf
			Strsql += ",IntDocumento as Documento" & vbCrLf

			Strsql += ",IntHoras " & vbCrLf
			Strsql += ",TblNovedadesP.IntValor " & vbCrLf
			Strsql += ",TblNovedadesP.DatFechaInicial" & vbCrLf
			Strsql += ",TblNovedadesP.DatFechaFinal " & vbCrLf
			Strsql += ",0 " & vbCrLf
			Strsql += ",0 " & vbCrLf
			Strsql += ",0 " & vbCrLf
			If VacacionesEnNomina = 0 Then
				Strsql += ",TblNovedadesP.IntNomina " & vbCrLf
			Else
				Strsql += ",1" & vbCrLf
			End If
			Strsql += ",TblNovedadesP.StrSucursal as Sucursal" & vbCrLf
			Strsql += ",TblNovedadesP.StrCCosto as CCosto" & vbCrLf
			Strsql += ",TblNovedadesP.StrSubCCosto as SubCCosto" & vbCrLf
			Strsql += ",TblNovedadesP.IntAcu as Acu" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf

			Strsql += ",TblNovedadesP.DatFecha as Fecha" & vbCrLf
			Strsql += ",IntHorasW " & vbCrLf
			Strsql += ",TblNovedadesP.StrObservaciones"
			Strsql += ",TblNovedadesP.IntOrigen" & vbCrLf
			Strsql += "From TblNovedadesP" & vbCrLf
			Strsql += "inner join  TblEmpleados on TblNovedadesp.StrEmpleado = tblEmpleados.stridempleado" & vbCrLf
			Strsql += "inner join  TblConceptosNom on TblNovedadesp.StrConcepto = TblConceptosNom.StridConcepto" & vbCrLf
			Strsql += "inner join  TblEmpleadosContratos on TblEmpleados.StrIdEmpleado = tblEmpleadosContratos.strempleado And TblEmpleados.IntContratoActual = tblEmpleadosContratos.IntContrato" & vbCrLf
			Strsql += "WHERE TblNovedadesP.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And IntAno = " & AgnoActual & vbCrLf
			Strsql += "AND IntPeriodo=" & PeriodoActual & vbCrLf
			Strsql += "AND TblNovedadesP.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			Strsql += StrCondicion & vbCrLf
			If PBytOrigen = 1 Then
				Strsql += "AND TblNovedadesP.IntOrigen=0" & vbCrLf
			End If
			Strsql += "AND cast(IntAno as varchar) + cast(IntPeriodo as varchar) + cast(StrIdEmpleado as varchar) + cast(IntContratoActual as varchar) + cast(StrConcepto as varchar) + cast(IntDocumento as varchar)"
			Strsql += "not in (Select cast(IntAno as varchar) + cast(IntPeriodo as varchar) + cast(StrEmpleado as varchar) + cast(IntContrato as varchar) + cast(StrConcepto as varchar) + cast(IntDocumento as varchar) " & vbCrLf
			Strsql += "From TblLiquidacion" & vbCrLf
			Strsql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And IntAno = " & AgnoActual & vbCrLf
			Strsql += "AND IntPeriodo=" & PeriodoActual & vbCrLf
			Strsql += ")" & vbCrLf

			Cl_FuncionesBD.TblLiquidacionInsertar(Strsql, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, obj_variables_globales)

			'Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


			Strsql = "UPDATE TblLiquidacion SET TblLiquidacion.intValor = TblNovedadesP.IntValor" & vbCrLf
			Strsql += ",TblLiquidacion.Inthoras = TblNovedadesP.IntHoras" & vbCrLf
			Strsql += ",TblLiquidacion.IntAcu = TblNovedadesP.IntAcu" & vbCrLf
			Strsql += "From TblLiquidacion" & vbCrLf
			Strsql += "inner join  TblEmpleados on TblLiquidacion.StrEmpleado = tblEmpleados.strIdEmpleado" & vbCrLf
			Strsql += "Inner Join TblNovedadesP On" & vbCrLf
			Strsql += "TblLiquidacion.IntEmpresa = TblNovedadesP.IntEmpresa" & vbCrLf
			Strsql += "And TblLiquidacion.IntAno = TblNovedadesP.IntAno" & vbCrLf
			Strsql += "And TblLiquidacion.IntPeriodo = TblNovedadesP.IntPeriodo" & vbCrLf
			Strsql += "And TblLiquidacion.StrEmpleado = TblNovedadesP.StrEmpleado" & vbCrLf
			Strsql += "And TblLiquidacion.IntContrato = TblNovedadesP.IntContrato" & vbCrLf
			Strsql += "And TblLiquidacion.StrConcepto = TblNovedadesP.StrConcepto" & vbCrLf
			Strsql += "And TblLiquidacion.IntDocumento = TblNovedadesP.IntDocumento" & vbCrLf
			Strsql += "And TblLiquidacion.DatFecha = TblNovedadesP.DatFecha" & vbCrLf
			Strsql += "WHERE TblLiquidacion.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
			Strsql += "AND TblLiquidacion.IntPeriodo=" & PeriodoActual & vbCrLf
			Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
			Strsql += StrCondicion & vbCrLf
			If PBytOrigen = 1 Then
				Strsql += "AND TblNovedadesP.IntOrigen=0" & vbCrLf
			End If

			'Validacion Happgi			
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

			'Actualiza el valor de las horas del maestro de empleados.
			ActualizaValorTipoLiquida20(String.Empty, String.Empty, obj_variables_globales)


		Catch ex As Exception

		End Try
	End Sub

	Private Sub CargarNovedadesG(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String
		Dim Cmd As New Cl_EjecutarSQL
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
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If
		Dim Dt As New DataTable
		Dim StrCondicion As String
		Try



			StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblNovedadesG.StrSucursal", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblNovedadesG.StrCCosto", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto, "TblNovedadesG.StrSubCCosto", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblNovedadesG.StrEmpleado", obj_variables_globales)

			'Strsql = "INSERT INTO TblLiquidacion (IntEmpresa,IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto,IntDocumento, IntHorasW,intHoras, intValor,IntCuota,StrSucursal,StrCCosto,StrSubCCosto,StrObservaciones,IntBase,IntAcu,IntTasa,IntOrigen )" & vbCrLf
			Strsql = "SELECT " & EmpresaActual & vbCrLf
			Strsql += "," & AgnoActual & vbCrLf
			Strsql += "," & PeriodoActual & vbCrLf
			Strsql += ",StrEmpleado " & vbCrLf
			Strsql += ",IntContratoActual" & vbCrLf
			Strsql += ",StrConcepto as Concepto" & vbCrLf
			Strsql += ",IntDocumento as Documento" & vbCrLf
			Strsql += ",IntHoras " & vbCrLf
			Strsql += ",TblNovedadesG.IntValor " & vbCrLf
			Strsql += ",TblNovedadesG.DatFechaInicial" & vbCrLf
			Strsql += ",TblNovedadesG.DatFechaFinal " & vbCrLf
			Strsql += ",0 " & vbCrLf
			Strsql += ",0 " & vbCrLf
			Strsql += ",0 " & vbCrLf
			Strsql += ",1 " & vbCrLf
			Strsql += ",TblNovedadesG.StrSucursal as Sucursal" & vbCrLf
			Strsql += ",TblNovedadesG.StrCCosto as CCosto" & vbCrLf
			Strsql += ",TblNovedadesG.StrSubCCosto as SubCCosto" & vbCrLf
			Strsql += ",IntAcu as Acu" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",IntHorasW " & vbCrLf
			Strsql += ",TblNovedadesG.StrObservaciones"
			Strsql += ",TblNovedadesG.IntOrigen" & vbCrLf
			Strsql += "From TblNovedadesG" & vbCrLf
			Strsql += "inner join  TblEmpleados on TblNovedadesG.StrEmpleado = tblEmpleados.stridempleado" & vbCrLf
			Strsql += "inner join  TblConceptosNom on TblNovedadesG.StrConcepto = tblConceptosNom.StrIdConcepto" & vbCrLf
			Strsql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += StrCondicion & vbCrLf
			Strsql += "And TblEmpleados.IntEstado=1" & vbCrLf
			Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
			Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf

			Strsql += "AND cast(" & AgnoActual & " as varchar) + cast(" & PeriodoActual & " as varchar) + cast(StrEmpleado as varchar) + cast(IntContratoActual as varchar) + cast(StrConcepto as varchar) + cast(IntDocumento as varchar)"
			Strsql += "not in (Select cast(IntAno as varchar) + cast(IntPeriodo as varchar) + cast(StrEmpleado as varchar) + cast(IntContrato as varchar) + cast(StrConcepto as varchar) + cast(IntDocumento as varchar) " & vbCrLf
			Strsql += "From TblLiquidacion" & vbCrLf
			Strsql += "WHERE TblLiquidacion.IntEmpresa=" & EmpresaActual & vbCrLf
			Strsql += "And TblLiquidacion.IntAno=" & AgnoActual & vbCrLf
			Strsql += "AND IntPeriodo=" & PeriodoActual & vbCrLf
			Strsql += ")" & vbCrLf
			Cl_FuncionesBD.TblLiquidacionInsertar(Strsql, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, obj_variables_globales)

			'Inserta las novedades de los empleados retirados  en el perido
			Strsql = "SELECT " & EmpresaActual & vbCrLf
			Strsql += "," & AgnoActual & vbCrLf
			Strsql += "," & PeriodoActual & vbCrLf
			Strsql += ",TblNovedadesG.StrEmpleado " & vbCrLf
			Strsql += ",IntContratoActual" & vbCrLf
			Strsql += ",StrConcepto as Concepto" & vbCrLf
			Strsql += ",IntDocumento as Documento" & vbCrLf
			Strsql += ",IntHoras " & vbCrLf
			Strsql += ",TblNovedadesG.IntValor " & vbCrLf
			Strsql += ",TblNovedadesG.DatFechaInicial" & vbCrLf
			Strsql += ",TblNovedadesG.DatFechaFinal " & vbCrLf
			Strsql += ",0 " & vbCrLf
			Strsql += ",0 " & vbCrLf
			Strsql += ",0 " & vbCrLf
			Strsql += ",1" & vbCrLf
			Strsql += ",TblNovedadesG.StrSucursal as Sucursal" & vbCrLf
			Strsql += ",TblNovedadesG.StrCCosto as CCosto" & vbCrLf
			Strsql += ",TblNovedadesG.StrSubCCosto as SubCCosto" & vbCrLf
			Strsql += ",IntAcu as Acu" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",IntHorasW " & vbCrLf
			Strsql += ",TblNovedadesG.StrObservaciones"
			Strsql += ",TblNovedadesG.IntOrigen" & vbCrLf
			Strsql += "From TblNovedadesG" & vbCrLf
			Strsql += "inner join  TblEmpleados on TblNovedadesG.StrEmpleado = tblEmpleados.stridempleado" & vbCrLf
			Strsql += "inner join  TblConceptosNom on TblNovedadesG.StrConcepto = tblConceptosNom.StrIdConcepto" & vbCrLf
			Strsql += "inner Join TblEmpleadosContratos On TblNovedadesG.StrEmpleado =TblEmpleadosContratos.StrEmpleado And TblNovedadesG.Intcontrato = TblEmpleadosContratos.IntContrato" & vbCrLf

			Strsql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += StrCondicion & vbCrLf
			Strsql += "And TblEmpleadosContratos.DatFecRetiro Between'" & FechaInicial & "' AND '" & FechaFinal & "'" & vbCrLf
			Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
			Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf

			Strsql += "AND cast(" & AgnoActual & " as varchar) + cast(" & PeriodoActual & " as varchar) + cast(TblNovedadesG.StrEmpleado as varchar) + cast(IntContratoActual as varchar) + cast(StrConcepto as varchar) + cast(IntDocumento as varchar)"
			Strsql += "not in (Select cast(IntAno as varchar) + cast(IntPeriodo as varchar) + cast(StrEmpleado as varchar) + cast(IntContrato as varchar) + cast(StrConcepto as varchar) + cast(IntDocumento as varchar) " & vbCrLf
			Strsql += "From TblLiquidacion" & vbCrLf
			Strsql += "WHERE TblLiquidacion.IntEmpresa=" & EmpresaActual & vbCrLf
			Strsql += "And TblLiquidacion.IntAno=" & AgnoActual & vbCrLf
			Strsql += "AND IntPeriodo=" & PeriodoActual & vbCrLf
			Strsql += ")" & vbCrLf
			Cl_FuncionesBD.TblLiquidacionInsertar(Strsql, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, obj_variables_globales)


			Strsql = "UPDATE TblLiquidacion SET TblLiquidacion.intValor = TblNovedadesG.IntValor" & vbCrLf
			Strsql += ",TblLiquidacion.Inthoras = TblNovedadesG.IntHoras" & vbCrLf
			'Strsql += ",TblLiquidacion.IntAcu = TblNovedadesG.IntHoras" & vbCrLf
			Strsql += "From TblLiquidacion" & vbCrLf
			Strsql += "Inner Join TblNovedadesG On" & vbCrLf
			Strsql += "TblLiquidacion.StrEmpleado = TblNovedadesG.StrEmpleado" & vbCrLf
			Strsql += "And TblLiquidacion.StrConcepto = TblNovedadesG.StrConcepto" & vbCrLf
			Strsql += "And TblLiquidacion.IntDocumento = TblNovedadesG.IntDocumento" & vbCrLf
			Strsql += "inner join  TblEmpleados on TblLiquidacion.StrEmpleado = tblEmpleados.strIdEmpleado" & vbCrLf
			Strsql += "WHERE TblLiquidacion.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
			Strsql += "AND TblLiquidacion.IntPeriodo=" & PeriodoActual & vbCrLf
			Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
			Strsql += StrCondicion & vbCrLf

			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

			'Actualiza el valor de las horas del maestro de empleados.
			ActualizaValorTipoLiquida20(String.Empty, String.Empty, obj_variables_globales)


		Catch ex As Exception

		End Try

	End Sub

	Private Sub CargarNovedadesTurnoP(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String
		Dim Cmd As New Cl_EjecutarSQL
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual

		If Not IsNothing(obj_variables_globales) Then
			Cmd.CerrarConexionSQL(obj_variables_globales)
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
		End If

		Dim Dt As New DataTable
		Dim StrCondicion As String
		Try
			StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblNovedadesTurnoP.StrSucursal", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblNovedadesTurnoP.StrCCosto", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblNovedadesTurnoP.StrSubCCosto", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblEmpleados.StrIdEmpleado", obj_variables_globales)

			Strsql = "SELECT " & EmpresaActual & vbCrLf
			Strsql += ",IntAno" & vbCrLf
			Strsql += ",IntPeriodo" & vbCrLf
			Strsql += ",TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += ",TblEmpleados.IntContratoActual " & vbCrLf
			Strsql += ",TblConceptosNom.StrIdConcepto" & vbCrLf
			Strsql += ",IntDocumento as Documento" & vbCrLf
			Strsql += ",IntHoras " & vbCrLf
			Strsql += ",TblNovedadesTurnoP.IntValor " & vbCrLf
			Strsql += ",TblNovedadesTurnoP.DatFechaInicial" & vbCrLf
			Strsql += ",TblNovedadesTurnoP.DatFechaFinal " & vbCrLf
			Strsql += ",0 " & vbCrLf
			Strsql += ",0 " & vbCrLf
			Strsql += ",0 " & vbCrLf
			Strsql += ",1 " & vbCrLf
			Strsql += ",Case When TblNovedadesTurnoP.StrSucursal='0' Then TblEmpleados.StrSucursal Else TblNovedadesTurnoP.StrSucursal End as Sucursal" & vbCrLf
			Strsql += ",Case When TblNovedadesTurnoP.StrCCosto='0' Then TblEmpleados.StrCCosto Else TblNovedadesTurnoP.StrCCosto End as CCosto" & vbCrLf
			Strsql += ",Case When TblNovedadesTurnoP.StrSubCCosto='0' Then TblEmpleados.StrSubCCosto Else TblNovedadesTurnoP.StrSubCCosto End as SubCCosto" & vbCrLf
			Strsql += ",TblNovedadesTurnoP.IntAcu as Acu" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",TblNovedadesTurnoP.DatFecha as Fecha" & vbCrLf
			Strsql += ",IntHorasW " & vbCrLf
			Strsql += ",TblNovedadesTurnoP.StrObservaciones"
			Strsql += ",1" & vbCrLf
			Strsql += "From TblNovedadesTurnoP" & vbCrLf
			Strsql += "inner join  TblEmpleados on TblNovedadesTurnoP.IntTurno = tblEmpleados.IntTurno" & vbCrLf
			Strsql += "inner join  TblConceptosNom on TblNovedadesTurnoP.StrConcepto = TblConceptosNom.StridConcepto" & vbCrLf
			Strsql += "inner join  TblEmpleadosContratos on TblEmpleados.StrIdEmpleado = tblEmpleadosContratos.strempleado And TblEmpleados.IntContratoActual = tblEmpleadosContratos.IntContrato" & vbCrLf
			Strsql += "WHERE TblNovedadesTurnoP.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And IntAno = " & AgnoActual & vbCrLf
			Strsql += "AND IntPeriodo=" & PeriodoActual & vbCrLf

			Strsql += "AND StrEmpleado not in (" & vbCrLf
			Strsql += "Select TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "From TblNovedadesTurnoP" & vbCrLf
			Strsql += "Inner Join  TblEmpleados on TblNovedadesTurnoP.IntTurno = tblEmpleados.IntTurno " & vbCrLf
			Strsql += "Inner Join  TblEmpleadosContratos on TblEmpleados.StrIdEmpleado = tblEmpleadosContratos.strempleado And TblEmpleados.IntContratoActual = tblEmpleadosContratos.IntContrato" & vbCrLf
			Strsql += "WHERE TblNovedadesTurnoP.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "AND TblNovedadesTurnoP.IntAno= " & AgnoActual & vbCrLf
			Strsql += "AND TblNovedadesTurnoP.IntPeriodo= " & PeriodoActual & vbCrLf
			Strsql += "And TblEmpleadosContratos.datFecIngreso >= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial", obj_variables_globales) & "'" & vbCrLf
			Strsql += "And TblEmpleadosContratos.datFecIngreso <= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal", obj_variables_globales) & "'" & vbCrLf
			Strsql += ") " & vbCrLf
			Strsql += "And TblEmpleadosContratos.intestado=1"
			Strsql += StrCondicion & vbCrLf
			Strsql += "AND cast(IntAno as varchar) + cast(IntPeriodo as varchar) + cast(StrIdEmpleado as varchar) + cast(IntContratoActual as varchar) + cast(StrConcepto as varchar) + cast(IntDocumento as varchar)"
			Strsql += "not in (Select cast(IntAno as varchar) + cast(IntPeriodo as varchar) + cast(StrEmpleado as varchar) + cast(IntContrato as varchar) + cast(StrConcepto as varchar) + cast(IntDocumento as varchar) " & vbCrLf
			Strsql += "From TblLiquidacion" & vbCrLf
			Strsql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And IntAno = " & AgnoActual & vbCrLf
			Strsql += "AND IntPeriodo=" & PeriodoActual & vbCrLf
			Strsql += ")" & vbCrLf
			Cl_FuncionesBD.TblLiquidacionInsertar(Strsql, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, obj_variables_globales)




			'Actualiza el valor de las horas del maestro de empleados.
			ActualizaValorTipoLiquida20(Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblEmpleados.StrIdEmpleado"), String.Empty, obj_variables_globales)


		Catch ex As Exception

		End Try
	End Sub

	Private Sub CargarNovedadesTurnoG(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String
		Dim Cmd As New Cl_EjecutarSQL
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
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If
		Dim Dt As New DataTable
		Dim StrCondicion As String
		Try



			StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblNovedadesTurnoG.StrSucursal", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblNovedadesTurnoG.StrCCosto", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto, "TblNovedadesTurnoG.StrSubCCosto", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblEmpleados.StrIdEmpleado", obj_variables_globales)

			Strsql = "SELECT " & EmpresaActual & vbCrLf
			Strsql += "," & AgnoActual & vbCrLf
			Strsql += "," & PeriodoActual & vbCrLf
			Strsql += ",StrIdEmpleado " & vbCrLf
			Strsql += ",IntContratoActual" & vbCrLf
			Strsql += ",StrConcepto as Concepto" & vbCrLf
			Strsql += ",IntDocumento as Documento" & vbCrLf
			Strsql += ",IntHoras " & vbCrLf
			Strsql += ",TblNovedadesTurnoG.IntValor " & vbCrLf
			Strsql += ",TblNovedadesTurnoG.DatFechaInicial" & vbCrLf
			Strsql += ",TblNovedadesTurnoG.DatFechaFinal " & vbCrLf
			Strsql += ",0 " & vbCrLf
			Strsql += ",0 " & vbCrLf
			Strsql += ",0 " & vbCrLf
			Strsql += ",1 " & vbCrLf
			Strsql += ",Case When TblNovedadesTurnoG.StrSucursal='0' Then TblEmpleados.StrSucursal Else TblNovedadesTurnoG.StrSucursal End as Sucursal" & vbCrLf
			Strsql += ",Case When TblNovedadesTurnoG.StrCCosto='0' Then TblEmpleados.StrCCosto Else TblNovedadesTurnoG.StrCCosto End as CCosto" & vbCrLf
			Strsql += ",Case When TblNovedadesTurnoG.StrSubCCosto='0' Then TblEmpleados.StrSubCCosto Else TblNovedadesTurnoG.StrSubCCosto End as SubCCosto" & vbCrLf
			Strsql += ",IntAcu as Acu" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",IntHorasW " & vbCrLf
			Strsql += ",TblNovedadesTurnoG.StrObservaciones"
			Strsql += ",1" & vbCrLf
			Strsql += "From TblNovedadesTurnoG" & vbCrLf
			Strsql += "inner join  TblEmpleados on TblNovedadesTurnoG.IntTurno = tblEmpleados.IntTurno" & vbCrLf
			Strsql += "inner join  TblConceptosNom on TblNovedadesTurnoG.StrConcepto = tblConceptosNom.StrIdConcepto" & vbCrLf
			Strsql += "Inner Join  TblEmpleadosContratos on TblEmpleados.StrIdEmpleado = tblEmpleadosContratos.strempleado And TblEmpleados.IntContratoActual = tblEmpleadosContratos.IntContrato" & vbCrLf
			Strsql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "AND  StridEmpleado  not in (" & vbCrLf
			Strsql += "Select TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "From TblNovedadesTurnoG" & vbCrLf
			Strsql += "Inner Join  TblEmpleados on TblNovedadesTurnoG.IntTurno = tblEmpleados.IntTurno " & vbCrLf
			Strsql += "Inner Join  TblEmpleadosContratos on TblEmpleados.StrIdEmpleado = tblEmpleadosContratos.strempleado And TblEmpleados.IntContratoActual = tblEmpleadosContratos.IntContrato" & vbCrLf
			Strsql += "WHERE TblNovedadesTurnoG.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "AND TblNovedadesTurnoG.IntAno= " & AgnoActual & vbCrLf
			Strsql += "And TblEmpleadosContratos.datFecIngreso >= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial", obj_variables_globales) & "'" & vbCrLf
			Strsql += "And TblEmpleadosContratos.datFecIngreso <= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal", obj_variables_globales) & "'" & vbCrLf
			Strsql += ") " & vbCrLf

			Strsql += "And TblEmpleadosContratos.intestado=1"
			Strsql += StrCondicion & vbCrLf
			Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
			Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf

			Cl_FuncionesBD.TblLiquidacionInsertar(Strsql, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, obj_variables_globales)

			'Actualiza el valor de las horas del maestro de empleados.
			ActualizaValorTipoLiquida20(Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblEmpleados.StrIdEmpleado", obj_variables_globales), String.Empty, obj_variables_globales)


		Catch ex As Exception

		End Try

	End Sub


	Private Sub CargarEmpleadosNuevos(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Cmd As New Cl_EjecutarSQL
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim PeriodosAno1 As Short = Cl_VariablesGlobales.PeriodosAno1
		Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
		Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
		Dim GIntDiasCalendario As Short = Cl_VariablesGlobalesNomina.GIntDiasCalendario
		Dim PstrConcepto As String = Cl_VariablesGlobalesNomina.GStrConceptoBasico

		If Not IsNothing(obj_variables_globales) Then
			Cmd.CerrarConexionSQL(obj_variables_globales)
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			PstrConcepto = obj_variables_globales.GStrConceptoBasico
		End If

		Dim j As Integer
		Dim Strsql As String
		Dim Strcondicion As String
		Dim PrdatFechaI As Date
		Dim PrdatFechaF As Date
		Dim PEmpleado As String
		Dim PContrato As Integer

		Dim PFechaI As Date
		Dim PFechaR As Date

		Dim IntTurno As Integer
		Strcondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "StrSucursal", obj_variables_globales)
		Strcondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "StrCCosto", obj_variables_globales)
		Strcondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "StrSubCCosto", obj_variables_globales)
		Strcondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrEmpleado", obj_variables_globales)

		Strsql = " SELECT StrIdEmpleado as Empleado" & vbCrLf
		Strsql += ",TblEmpleadosContratos.datFecIngreso as FechaI" & vbCrLf
		Strsql += ",TblEmpleadosContratos.datFecRetiro as FechaR" & vbCrLf
		Strsql += ",StrSucursal as Sucursal" & vbCrLf
		Strsql += ",StrCCosto as CCosto" & vbCrLf
		Strsql += ",StrSubCCosto as SubCCosto" & vbCrLf
		Strsql += ",0.00000 as Horas" & vbCrLf
		Strsql += "From TblEmpleadosContratos" & vbCrLf
		Strsql += "Inner Join TblEmpleados On TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado And TblEmpleadosContratos.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += "Where  IntEmpresaE =" & EmpresaActual & vbCrLf
		Strsql += "And TblEmpleadosContratos.datFecIngreso >= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial", obj_variables_globales) & "'" & vbCrLf
		Strsql += "And TblEmpleadosContratos.datFecIngreso <= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal", obj_variables_globales) & "'" & vbCrLf
		Strsql += Strcondicion & vbCrLf

		DtEmpleadosNuevos = Cmd.SelectSqlDataSet(Strsql, "TB1", True, obj_variables_globales).Tables(0)
		For j = 0 To DtEmpleadosNuevos.Rows.Count - 1

			'PstrEmpleado = Dt.Rows(j).Item(0)
			PEmpleado = DtEmpleadosNuevos.Rows(j).Item("Empleado")
			If PEmpleado = "1036926341" Then
				PEmpleado = PEmpleado
			End If

			PstrSucursal = DtEmpleadosNuevos.Rows(j).Item("Sucursal")
			PstrCCosto = DtEmpleadosNuevos.Rows(j).Item("CCosto")
			PstrSubCCosto = DtEmpleadosNuevos.Rows(j).Item("SubCCosto")
			PContrato = Cl_FuncionesBD.GetEmpleadoCampoByte(PEmpleado, "IntContratoActual", obj_variables_globales)
			PrdatFechaI = Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial", obj_variables_globales)
			PrdatFechaF = Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal", obj_variables_globales)

			Try
				PFechaI = DtEmpleadosNuevos.Rows(j).Item("FechaI")
			Catch ex As Exception
				PFechaI = PrdatFechaI
			End Try

			Try
				PFechaR = DtEmpleadosNuevos.Rows(j).Item("FechaR")
			Catch ex As Exception
				PFechaR = PrdatFechaF
			End Try

			PDocumento = 0

			If PFechaR < PrdatFechaF Then
				PintHoras = Ctrl_GeneralNomina.HorasEntreFechasEmpleado(PEmpleado, PFechaI, PFechaR, 1, obj_variables_globales)
			Else
				PintHoras = Ctrl_GeneralNomina.HorasEntreFechasEmpleado(PEmpleado, PrdatFechaI, PFechaI, 0, obj_variables_globales)
				PintHoras = Ctrl_GeneralNomina.CalendarioHorasEmpleado(AgnoActual, PeriodoActual, PEmpleado, obj_variables_globales) - PintHoras

			End If

			'Actualiza la colimna de Horas, con las horas de los empleados nuevos
			DtEmpleadosNuevos.Rows(j).Item("Horas") = PintHoras

			Cmd.ActualizarDatosDataSet2("TB1")

			IntTurno = Cl_FuncionesBD.GetEmpleadoCampoInteger(PEmpleado, "IntTurno", obj_variables_globales)

			'IntCalendarioHoras = CalendarioHoras(PintAno, PintPeriodo)

			PintDias = PintHoras / Cl_FuncionesBD.GetTurnoCampoInteger(IntTurno, "InthorasBase", obj_variables_globales)


			'PintHoras = Ctrl_GeneralNomina.HorasEntreFechasEmpleado(PstrEmpleado, PrdatFechaI, PrdatFechaF)
			Dim TblEmpleado As New HgiComboTabla
			TblEmpleado.TxtClave.Text = PEmpleado


			Call ResumirDetalleDelTurno(IntTurno, CboSucursal, CboCCosto, CboSubCCosto1, TblEmpleado, PintDias, 1, obj_variables_globales)



			'Pintvalor = 0
			'PintCuota = 0

			'If Cl_FuncionesBD.CrearNovedadP(PstrEmpleado, PstrConcepto, PDocumento, "0", "0", "0", PintHoras, 0, 1, 0) <> "0" Then
			'    Call Cl_FuncionesBD.ActualizarNovedadP(PstrEmpleado, PstrConcepto, PDocumento, PintHoras, 0)
			'End If


		Next

	End Sub
	''' <summary>
	''' Resta las horas del periodo
	''' </summary>
	''' <param name="CboSucursal">Sucursal</param>
	''' <param name="CboCCosto">Centro de Costo</param>
	''' <param name="CboSubCCosto1">SubCentro de Costo</param>
	''' <param name="CboEmpleado">Empleado</param>
	''' <remarks></remarks>
	Private Sub RestarHoras(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Cmd As New Cl_EjecutarSQL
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
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If

		Dim Dt As DataTable
		Dim j As Integer
		Dim i As Integer
		Dim inthoras As Double
		Dim Strsql As String
		Dim Strcondicion As String
		Dim IntTurno As Integer
		Dim DiferenciaHoras As Short
		Dim fechaPeriodo As DateTime
		Dim PEmpleado As String = String.Empty
		Dim FechaI As Date
		Dim DiasSalarioEmp As Double = GIntDiasCalendario 'Se agrega variable para que vaya restando si hay varias novedades
		Dim Novedad_no_resta As Boolean = False ' se agrega por si la novedad la cargan el periodo pero por fechas no deben restar

		Try

			fechaPeriodo = Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial", obj_variables_globales)
			Strcondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblNovedadesp.StrSucursal", obj_variables_globales)
			Strcondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblNovedadesp.StrCCosto", obj_variables_globales)
			Strcondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblNovedadesp.StrSubCCosto", obj_variables_globales)
			Strcondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblNovedadesp.StrEmpleado", obj_variables_globales)

			Strsql = " SELECT TblNovedadesp.StrEmpleado as Empleado" & vbCrLf
			Strsql += ",Sum(IntHoras) as Horas" & vbCrLf
			Strsql += ",TblEmpleados.IntTurno as Turno" & vbCrLf
			Strsql += ",TblEmpleadoscontratos.DatFecRetiro as FecRetiro" & vbCrLf
			Strsql += ",TblEmpleadoscontratos.IntEstado as Estado" & vbCrLf
			Strsql += ",TblNovedadesp.StrConcepto as Concepto" & vbCrLf
			Strsql += ",TblNovedadesp.DatFechaInicial as FechaIni" & vbCrLf
			Strsql += ",TblNovedadesp.DatFechaFinal as FechaFin" & vbCrLf
			Strsql += ",TblNovedadesp.IntDocumento as Documento" & vbCrLf
			Strsql += "From TblNovedadesP" & vbCrLf
			Strsql += "Inner Join TblConceptosNom on TblNovedadesp.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
			Strsql += "Inner Join TblEmpleados on TblEmpleados.StrIdEmpleado = TblNovedadesp.StrEmpleado" & vbCrLf
			Strsql += "Inner Join TblEmpleadoscontratos on TblEmpleados.StrIdEmpleado = TblEmpleadoscontratos.StrEmpleado and TblEmpleados.intcontratoactual = TblEmpleadoscontratos.intcontrato" & vbCrLf
			Strsql += "WHERE TblNovedadesP.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And IntAno = " & AgnoActual & vbCrLf
			Strsql += "And IntPeriodo = " & PeriodoActual & vbCrLf
			Strsql += "And TblConceptosNom.IntRestaHorasBase = 1" & vbCrLf
			Strsql += "And TblNovedadesp.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			Strsql += Strcondicion & vbCrLf
			Strsql += "Group By TblNovedadesp.StrEmpleado,TblEmpleados.IntTurno,TblEmpleadoscontratos.DatFecRetiro,TblEmpleadoscontratos.IntEstado,TblNovedadesp.StrConcepto,TblNovedadesp.DatFechaInicial,TblNovedadesp.DatFechaFinal,TblNovedadesp.IntDocumento"
			Dt = Cmd.SelectSql(Strsql, obj_variables_globales)
			For i = 0 To Dt.Rows.Count - 1
				Try
					Dim validacion_empleado_nuevo As Boolean = False

					'Se resetea los dias cada vez que se cambia de empleado para que se deduzca correctamente
					If (Not String.IsNullOrEmpty(PEmpleado) And PEmpleado <> Dt.Rows(i).Item("Empleado")) Then
						DiasSalarioEmp = GIntDiasCalendario
					End If

					If (String.IsNullOrEmpty(PEmpleado) Or PEmpleado <> Dt.Rows(i).Item("Empleado")) And DtEmpleadosNuevos.Rows.Count > 0 Then
						validacion_empleado_nuevo = True
					End If

					'PstrEmpleado = Dt.Rows(j).Item(0)
					PEmpleado = Dt.Rows(i).Item("Empleado")
					PintHoras = Dt.Rows(i).Item("Horas")
					IntTurno = Dt.Rows(i).Item("Turno")
					'PIntContrato = Cl_FuncionesBD.GetEmpleadoCampoByte(PstrEmpleado, "IntContratoActual")

					'IntTurno = Cl_FuncionesBD.GetEmpleadoCampoInteger(PstrEmpleado, "IntTurno")

					inthoras = Ctrl_GeneralNomina.CalendarioHorasEmpleado(AgnoActual, PeriodoActual, PEmpleado, obj_variables_globales)

					'Horas Base del turno del empleado
					Dim IntHorasBTurno As Double = Cl_FuncionesBD.GetTurnoCampoInteger(IntTurno, "InthorasBase", obj_variables_globales)

					'Horas laboradas segun los dias y las horas de calendario
					Dim horas_laboral As Double = inthoras / GIntDiasCalendario

					If DtEmpleadosNuevos.Rows.Count > 0 And validacion_empleado_nuevo = True Then
						For j = 0 To DtEmpleadosNuevos.Rows.Count - 1
							If PEmpleado = DtEmpleadosNuevos.Rows(j).Item("Empleado") Then
								inthoras = DtEmpleadosNuevos.Rows(j).Item("Horas")
								FechaI = DtEmpleadosNuevos.Rows(j).Item("FechaI")
								DiasSalarioEmp = Decimal.Round((inthoras) / IntHorasBTurno, 0, MidpointRounding.AwayFromZero)
								'GIntDiasCalendario = DiasSalarioEmp
								validacion_empleado_nuevo = True
								Exit For
							Else
								validacion_empleado_nuevo = False
							End If
						Next

					End If

					'Caso 288135
					'Valida si el empleado tiene liquidación definitiva
					'If Dt.Rows(i).Item("FecRetiro").ToString() = "" Then
					DiferenciaHoras = 0
					If Dt.Rows(i).Item("Estado") = 1 Then
						PintDias = Decimal.Round((inthoras - PintHoras) / IntHorasBTurno, 0, MidpointRounding.AwayFromZero)
						If PintDias <> DiasSalarioEmp Then
							PintDias = DiasSalarioEmp
						End If
					Else
						'Valida si la fecha de ingreo y de retiro es el mismo mes para obtener los dias del empleado
						If Cl_FuncionesFecha.MesesEntreFechas(FechaI, Dt.Rows(i).Item("FecRetiro"), 1) = 1 Then
							DiferenciaHoras = Cl_FuncionesFecha.DiasEntreFechas(FechaI, Dt.Rows(i).Item("FecRetiro"), 1)
						Else
							'se valida si el retiro es en febrero
							Select Case Month(Dt.Rows(i).Item("FecRetiro"))
								Case 2
									'se valida si es el 28 
									If DateAndTime.Day(Dt.Rows(i).Item("FecRetiro")) = 28 Then
										DiferenciaHoras = Cl_FuncionesFecha.DiasEntreFechas(fechaPeriodo, Dt.Rows(i).Item("FecRetiro"), 3)
									Else
										'se valida si es el 29
										If DateAndTime.Day(Dt.Rows(i).Item("FecRetiro")) = 29 Then
											DiferenciaHoras = Cl_FuncionesFecha.DiasEntreFechas(fechaPeriodo, Dt.Rows(i).Item("FecRetiro"), 2)
										Else
											DiferenciaHoras = Cl_FuncionesFecha.DiasEntreFechas(fechaPeriodo, Dt.Rows(i).Item("FecRetiro"), 1)
										End If

									End If
								Case Else
									DiferenciaHoras = Cl_FuncionesFecha.DiasEntreFechas(fechaPeriodo, Dt.Rows(i).Item("FecRetiro"), 1)
							End Select

						End If
						If DiasSalarioEmp > DiferenciaHoras And DiferenciaHoras > 0 Then
							'DiferenciaHoras = DiasSalarioEmp - DiferenciaHoras
							DiasSalarioEmp = DiferenciaHoras
						End If

						'Toma los dias reales del empleado ya liquidado.
						inthoras = DiasSalarioEmp * IntHorasBTurno
						PintDias = Decimal.Round((inthoras - PintHoras) / IntHorasBTurno, 0, MidpointRounding.AwayFromZero)
						If PintDias <> DiasSalarioEmp Then
							PintDias = DiasSalarioEmp
						End If
					End If

					Try

						'756818 - Cuando es una novedad de vacaciones y cuentan el dia 31 no debe aumentar
						Dim PstrConceptoVac = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoVacaciones", obj_variables_globales)
						Dim dia31 As Integer = Cl_FuncionesBD.GetEmpresaCampoString("IntCuentaDia31Vac", obj_variables_globales)

						Dim aumenta As Integer = 1

						'Se ajusta validacion para que solo lo haga cuando cuenta el dia 31 y es una novedad de vacaciones y el dia final es el 31 para que no lo sume
						If PstrConceptoVac = Dt.Rows(i).Item("Concepto") Then

							If dia31 = 1 And Cl_FuncionesFecha.Dia(Dt.Rows(i).Item("FechaFin")) = 31 Then
								aumenta = 0
							End If

						End If

						Dim dias_novedad As Double = Cl_FuncionesFecha.DiasEntreFechas(Dt.Rows(i).Item("FechaIni"), Dt.Rows(i).Item("FechaFin"), aumenta)


						'Se agrega validacion para respetar cuando la cantidad de horas es diferente
						If (CDate(Dt.Rows(i).Item("FechaIni")).Year = 1900 Or CDate(Dt.Rows(i).Item("FechaFin")).Year = 1900) And PintHoras < IntHorasBTurno And validacion_empleado_nuevo = False Then
							dias_novedad = 0
						End If

						If CDate(Dt.Rows(i).Item("FechaIni")) > FechaFinal Then
							Novedad_no_resta = True
						End If

						Dim horas_novedad As Decimal = Decimal.Round(horas_laboral * dias_novedad, 5, MidpointRounding.ToEven)

						If PintHoras <> horas_novedad And dias_novedad >= 1 And Novedad_no_resta = False Then
							PintHoras = horas_novedad
							Strsql = "Update TblNovedadesP " & vbCrLf
							Strsql += "Set IntHoras = '" & horas_novedad & "'" & vbCrLf
							Strsql += " Where IntEmpresa = " & EmpresaActual & vbCrLf
							Strsql += "And IntAno = " & AgnoActual & vbCrLf
							Strsql += "And IntPeriodo = " & PeriodoActual & vbCrLf
							Strsql += "And StrConcepto ='" & Dt.Rows(i).Item("Concepto") & "'" & vbCrLf
							Strsql += "And StrEmpleado ='" & PEmpleado & "'" & vbCrLf
							Strsql += "And IntDocumento ='" & Dt.Rows(i).Item("Documento") & "'" & vbCrLf

							Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
						Else
							If PintHoras < horas_laboral Then
								dias_novedad = Decimal.Round(PintHoras / horas_laboral, 5, MidpointRounding.ToEven)
								'horas_laboral = ((horas_laboral * DiasSalarioEmp))
								'dias_novedad = DiasSalarioEmp - Decimal.Round(((horas_laboral - PintHoras) / Cl_FuncionesBD.GetTurnoCampoInteger(IntTurno, "InthorasBase", obj_variables_globales)),2,MidpointRounding.AwayFromZero)

							End If

						End If

						DiasSalarioEmp -= dias_novedad
						If PintDias <> DiasSalarioEmp Then
							PintDias = DiasSalarioEmp
						End If

					Catch ex As Exception

					End Try


					'PintHoras = Ctrl_GeneralNomina.HorasEntreFechasEmpleado(PstrEmpleado, PrdatFechaI, PrdatFechaF)
					Dim TblEmpleado As New HgiComboTabla
					TblEmpleado.TxtClave.Text = PEmpleado
					'Validación de los empleados con liquidacion definitiva y con novedeades que tiene la misma
					'cantidad de tiempo que el laborado
					DiferenciaHoras = DiferenciaHoras * IntHorasBTurno
					If DiferenciaHoras = PintHoras And DiferenciaHoras <> 0 Then
						PintDias = 0
					End If

					Call ResumirDetalleDelTurno(IntTurno, CboSucursal, CboCCosto, CboSubCCosto1, TblEmpleado, PintDias, 1, obj_variables_globales)
				Catch ex As Exception
					Cl_Funciones.DesplegarError(ex)
				End Try


			Next
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)

		End Try


	End Sub
	''' <summary>
	''' Resta las horas del periodo por Turnos
	''' </summary>
	''' <param name="CboSucursal">Sucursal</param>
	''' <param name="CboCCosto">Centro de Costo</param>
	''' <param name="CboSubCCosto1">SubCentro de Costo</param>
	''' <param name="CboEmpleado">Empleado</param>
	''' <remarks></remarks>
	Private Sub RestarHorasXTurnos(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Cmd As New Cl_EjecutarSQL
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
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If
		Dim Dt As DataTable
		Dim i As Integer
		Dim Strsql As String
		Dim Strcondicion As String
		Dim IntTurno As Integer
		Dim fechaPeriodo As DateTime
		Dim PEmpleado As String

		Try


			fechaPeriodo = Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial", obj_variables_globales)
			Strcondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblNovedadesp.StrSucursal", obj_variables_globales)
			Strcondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblNovedadesp.StrCCosto", obj_variables_globales)
			Strcondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblNovedadesp.StrSubCCosto", obj_variables_globales)
			Strcondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblNovedadesp.StrEmpleado", obj_variables_globales)

			Strsql = " SELECT TblNovedadesp.StrEmpleado as Empleado" & vbCrLf
			Strsql += ",Sum(IntHoras) as Horas" & vbCrLf
			Strsql += ",TblEmpleados.IntTurno as Turno" & vbCrLf
			Strsql += ",TblEmpleadoscontratos.DatFecRetiro as FecRetiro" & vbCrLf
			Strsql += ",TblEmpleadoscontratos.IntEstado as Estado" & vbCrLf
			Strsql += "From TblNovedadesP" & vbCrLf
			Strsql += "Inner Join TblConceptosNom on TblNovedadesp.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
			Strsql += "Inner Join TblEmpleados on TblEmpleados.StrIdEmpleado = TblNovedadesp.StrEmpleado" & vbCrLf
			Strsql += "Inner Join TblEmpleadoscontratos on TblEmpleados.StrIdEmpleado = TblEmpleadoscontratos.StrEmpleado and TblEmpleados.intcontratoactual = TblEmpleadoscontratos.intcontrato" & vbCrLf
			Strsql += "Inner Join TblRegimenLab ON TblEmpleados.IntRegimen = TblRegimenLab.IntIdRegimen" & vbCrLf
			Strsql += "WHERE TblNovedadesP.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And IntAno = " & AgnoActual & vbCrLf
			Strsql += "And IntPeriodo = " & PeriodoActual & vbCrLf
			Strsql += "And TblConceptosNom.IntRestaHorasBase = 1" & vbCrLf
			Strsql += "And TblRegimenLab.IntLiquidaSalario = 0" & vbCrLf
			Strsql += Strcondicion & vbCrLf
			Strsql += "Group By TblNovedadesp.StrEmpleado,TblEmpleados.IntTurno,TblEmpleadoscontratos.DatFecRetiro,TblEmpleadoscontratos.IntEstado"
			Dt = Cmd.SelectSql(Strsql, obj_variables_globales)
			For i = 0 To Dt.Rows.Count - 1
				Try

					PEmpleado = Dt.Rows(i).Item("Empleado")
					PintHoras = Dt.Rows(i).Item("Horas")
					IntTurno = Dt.Rows(i).Item("Turno")

					Ctrl_GeneralNomina.RestaHorasEmpleadoNovedadTurno(AgnoActual, PeriodoActual, PEmpleado, PintHoras, obj_variables_globales)
					ActualizaValorTipoLiquida20("", PEmpleado, obj_variables_globales)
				Catch ex As Exception
					Cl_Funciones.DesplegarError(ex)
				End Try


			Next
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Public Sub CargarVacaciones(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, ByVal PActualiza As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String
		Dim PrdatFechaI As Date
		Dim PrdatFechaF As Date
		Dim PrdatFechaRetiro1 As Date
		Dim StrCondicion As String
		Dim PstrConcepto As String
		Dim EmpleadoAnt As String = ""
		Dim Cmd As New Cl_EjecutarSQL
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim PeriodosAno1 As Short = Cl_VariablesGlobales.PeriodosAno1
		Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
		Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
		Dim GIntDiasCalendario As Short = Cl_VariablesGlobalesNomina.GIntDiasCalendario
		PstrConcepto = Cl_VariablesGlobalesNomina.GStrConceptoBasico
		If Not IsNothing(obj_variables_globales) Then
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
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


			StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "StrSucursal", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "StrCCosto", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "StrSubCCosto", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrIdEmpleado", obj_variables_globales)

			Strsql = "Update TblEmpleados Set IntVacaciones = 0" & vbCrLf
			Strsql += "Where StrIdEmpleado = strIdEmpleado" & vbCrLf
			Strsql += StrCondicion & vbCrLf

			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)



			Dim Dt As DataTable
			Dim j As Integer
			Dim PEmpleado As String
			Dim PContrato As Integer



			Strsql = "SELECT StrEmpleado as Empleado" & vbCrLf
			Strsql += ", min(DatFechaInicialD) AS FechaInicial" & vbCrLf
			Strsql += ", max(DatFechaFinalD) AS FechaFinal" & vbCrLf
			Strsql += ", max(DatFechaRegreso) AS FechaRegreso" & vbCrLf
			Strsql += "From TblVacacionesDet" & vbCrLf
			Strsql += "Inner Join TblEmpleados on  TblVacacionesDet.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "WHERE ((DatFechaInicialD >= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial", obj_variables_globales) & "'" & vbCrLf
			Strsql += "And DatFechaInicialD <= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal", obj_variables_globales) & "')" & vbCrLf
			Strsql += "Or (DatFechaFinalD >= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial", obj_variables_globales) & "'" & vbCrLf
			Strsql += "And DatFechaFinalD <= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal", obj_variables_globales) & "')" & vbCrLf
			Strsql += "Or (DatFechaInicialD < '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial", obj_variables_globales) & "'" & vbCrLf
			Strsql += "And DatFechaFinalD > '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal", obj_variables_globales) & "'))" & vbCrLf
			Strsql += StrCondicion & vbCrLf
			Strsql += "GROUP BY TblVacacionesDet.StrEmpleado" & vbCrLf
			Strsql += "order BY TblVacacionesDet.StrEmpleado" & vbCrLf



			Dt = Cmd.SelectSql(Strsql, obj_variables_globales)
			For j = 0 To Dt.Rows.Count - 1
				Try
					PEmpleado = Dt.Rows(j).Item("Empleado")

					If PEmpleado = "43254265" Then
						PEmpleado = PEmpleado

					End If
					PContrato = Cl_FuncionesBD.GetEmpleadoCampoByte(PEmpleado, "IntContratoActual", obj_variables_globales)


					PrdatFechaRetiro1 = Cl_FuncionesBD.GetEmpleadoContratoCampoDate(PEmpleado, PContrato, "DatFecRetiro", obj_variables_globales)
					PrdatFechaRetiro1 = Cl_FuncionesFecha.Fecha(PrdatFechaRetiro1)

					PrdatFechaI = Dt.Rows(j).Item("FechaInicial")
					Try

						PrdatFechaF = Dt.Rows(j).Item("FechaFinal")
					Catch ex As Exception
						'PrdatFechaF = Dt.Rows(j).Item("FechaFinal")
						PrdatFechaF = Dt.Rows(j).Item("FechaRegreso")
					End Try


					PDocumento = 0
					'PintHoras = Ctrl_GeneralNomina.HorasEntreFechasVac(PrdatFechaI, PrdatFechaF, PrdatFechaRetiro1)
					PintHoras = HorasVacacionesEmpleado(PEmpleado, obj_variables_globales)

					Pintvalor = 0
					PintCuota = 0
					If PActualiza Then
						If GrabaNovedadEnLiquidacion(PEmpleado, PContrato, PstrConcepto, False, 1, obj_variables_globales) <> "OK" Then
							ActualizaNovedadEnLiquidacion1(PEmpleado, PstrConcepto, False, True, obj_variables_globales)
						End If

					End If

					If PintHoras = 0 Then
						Strsql = "Update TblEmpleados set IntVacaciones = 1"
						Strsql = Strsql & " Where StrIdEmpleado = '" & PEmpleado & "'"
						Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
					End If

					If PrdatFechaI >= Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial", obj_variables_globales) And PrdatFechaI <= Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal", obj_variables_globales) Then
						Strsql = "Update TblEmpleados set IntVacaciones = 1"
						Strsql = Strsql & " Where StrIdEmpleado = '" & PEmpleado & "'"
						Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
					End If

					If PrdatFechaI < Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial", obj_variables_globales) And PrdatFechaF > Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal", obj_variables_globales) Then
						Strsql = "Update TblEmpleados set IntVacaciones = 1"
						Strsql = Strsql & " Where StrIdEmpleado = '" & PEmpleado & "'"
						Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
					End If
					EmpleadoAnt = PEmpleado
				Catch ex As Exception
					Cl_Funciones.DesplegarError(ex)
				End Try

			Next
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Public Function HorasVacacionesEmpleado(ByVal PEmpleado As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim Strsql As String
		Dim PrdatFechaI As Date
		Dim PrdatFechaF As Date
		Dim PrdatFechaRetiro1 As Date
		Dim PstrConcepto As String
		Dim EmpleadoAnt As String = ""
		Dim IntDiasPeriodo As Integer
		Dim IntDiasVac As Integer
		Dim IntHorasDia As Double
		Dim Cmd As New Cl_EjecutarSQL
		PstrConcepto = Cl_VariablesGlobalesNomina.GStrConceptoBasico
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
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
			PstrConcepto = obj_variables_globales.GStrConceptoBasico
		End If

		Try


			IntDiasPeriodo = Cl_FuncionesBD.GetCalendarioNomCampoInteger(AgnoActual, PeriodoActual, "IntDias", obj_variables_globales)




			Dim Dt As DataTable
			Dim j As Integer

			Dim PContrato As Integer



			Strsql = "SELECT StrEmpleado as Empleado" & vbCrLf
			Strsql += ",DatFechaInicialD" & vbCrLf
			Strsql += ", min(DatFechaInicialD) AS FechaInicial" & vbCrLf
			Strsql += ", max(DatFechaFinalD) AS FechaFinal" & vbCrLf
			Strsql += ", max(DatFechaRegreso) AS FechaRegreso" & vbCrLf
			Strsql += ", TblEmpleados.IntHorasDia AS HorasDia" & vbCrLf
			Strsql += "From TblVacacionesDet" & vbCrLf
			Strsql += "Inner Join TblEmpleados on  TblVacacionesDet.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "WHERE TblEmpleados.StrIdEmpleado = '" & PEmpleado & "'" & vbCrLf
			Strsql += "And ((DatFechaInicialD >= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial", obj_variables_globales) & "'" & vbCrLf
			Strsql += "And DatFechaInicialD <= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal", obj_variables_globales) & "')" & vbCrLf
			Strsql += "Or (DatFechaFinalD >= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial", obj_variables_globales) & "'" & vbCrLf
			Strsql += "And DatFechaFinalD <= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal", obj_variables_globales) & "')" & vbCrLf
			Strsql += "Or (DatFechaInicialD < '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial", obj_variables_globales) & "'" & vbCrLf
			Strsql += "And DatFechaFinalD > '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal", obj_variables_globales) & "'))" & vbCrLf
			Strsql += "GROUP BY TblVacacionesDet.StrEmpleado" & vbCrLf
			Strsql += ",DatFechaInicialD,TblEmpleados.IntHorasDia" & vbCrLf
			Strsql += "order BY TblVacacionesDet.StrEmpleado" & vbCrLf



			Dt = Cmd.SelectSql(Strsql)
			For j = 0 To Dt.Rows.Count - 1
				Try
					PEmpleado = Dt.Rows(j).Item("Empleado")
					If PEmpleado = "1053776329" Then
						PEmpleado = PEmpleado

					End If
					PContrato = Cl_FuncionesBD.GetEmpleadoCampoByte(PEmpleado, "IntContratoActual", obj_variables_globales)


					PrdatFechaRetiro1 = Cl_FuncionesBD.GetEmpleadoContratoCampoDate(PEmpleado, PContrato, "DatFecRetiro", obj_variables_globales)
					PrdatFechaRetiro1 = Cl_FuncionesFecha.Fecha(PrdatFechaRetiro1)

					PrdatFechaI = Dt.Rows(j).Item("FechaInicial")
					Try

						PrdatFechaF = Dt.Rows(j).Item("FechaFinal")
					Catch ex As Exception
						'PrdatFechaF = Dt.Rows(j).Item("FechaFinal")
						PrdatFechaF = Dt.Rows(j).Item("FechaRegreso")
					End Try


					PDocumento = 0
					'IntDiasVac1 = IntDiasVac1 + Ctrl_GeneralNomina.DiasEntreFechasVac(PrdatFechaI, PrdatFechaF, PrdatFechaRetiro1)
					'IntDiasVac = Ctrl_GeneralNomina.DiasEntreFechasVac(PrdatFechaI, PrdatFechaF, PrdatFechaRetiro1, IntDiasPeriodo)
					'Se cambia para vacaciones consecutivas
					IntDiasVac = IntDiasVac + Ctrl_GeneralNomina.DiasEntreFechasVac(PrdatFechaI, PrdatFechaF, PrdatFechaRetiro1, IntDiasPeriodo, obj_variables_globales)

					Pintvalor = 0
					PintCuota = 0
					'Tomas las horas del turno que tiene el tercero
					IntHorasDia = Dt.Rows(j).Item("HorasDia")

				Catch ex As Exception
					Cl_Funciones.DesplegarError(ex)
				End Try

			Next


			HorasVacacionesEmpleado = IntDiasVac * IntHorasDia
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Function

	Private Function GrabaNovedadEnLiquidacion(PEmpleado As String, PContrato As Integer, ByVal PConcepto As String, ByRef PBolMensaje As Boolean, ByRef PbytDatosTercero As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Dim Strsql As String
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
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If

		'Dim PStrSucursal As String
		'Dim PstrCCosto As String
		'Dim PstrSubCCosto As String
		If PbytDatosTercero = 1 Then
			PstrSucursal = Cl_FuncionesBD.GetEmpleadoCampoString(PEmpleado, "StrSucursal", obj_variables_globales)
			PstrCCosto = Cl_FuncionesBD.GetEmpleadoCampoString(PEmpleado, "StrCCosto", obj_variables_globales)
			PstrSubCCosto = Cl_FuncionesBD.GetEmpleadoCampoString(PEmpleado, "StrSubCCosto", obj_variables_globales)
		End If
		Strsql = "INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto,IntDocumento, intHoras, intValor,IntCuota,StrSucursal,StrCCosto,StrSubCCosto,IntBase,IntAcu,IntTasa,IntOrigen )"
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += "," & AgnoActual & vbCrLf
		Strsql += "," & PeriodoActual & vbCrLf
		Strsql += ",'" & PEmpleado & "'" & vbCrLf
		Strsql += "," & PContrato & vbCrLf
		Strsql += ",'" & PConcepto & "'" & vbCrLf
		Strsql += "," & PDocumento & vbCrLf
		Strsql += "," & PintHoras & vbCrLf
		Strsql += "," & Pintvalor & vbCrLf
		Strsql += "," & PintCuota & vbCrLf
		Strsql += ",'" & PstrSucursal & "'" & vbCrLf
		Strsql += ",'" & PstrCCosto & "'" & vbCrLf
		Strsql += ",'" & PstrSubCCosto & "'" & vbCrLf
		Strsql += "," & PIntBase & vbCrLf
		Strsql += "," & PIntAcu & vbCrLf
		Strsql += "," & PintTasa & vbCrLf
		Strsql += "," & 1 & vbCrLf

		If PBolMensaje = True Then
			GrabaNovedadEnLiquidacion = Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
		Else
			GrabaNovedadEnLiquidacion = Cl_Funciones.EjecutaInstruccion(Strsql, 0, obj_variables_globales)
		End If
	End Function
	Private Sub ActualizaNovedadEnLiquidacion1(PEmpleado As String, ByVal PConcepto As String, ByVal PAdiciona As Boolean, ByRef PBolMensaje As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String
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
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If

		Strsql = "UPDATE TblLiquidacion" & vbCrLf

		If PAdiciona Then
			Strsql += "Set TblLiquidacion.intValor = TblLiquidacion.intValor + " & Pintvalor & vbCrLf
			Strsql += ",TblLiquidacion.Inthoras = TblLiquidacion.Inthoras + " & PintHoras & vbCrLf
			Strsql += ",TblLiquidacion.IntCuota = TblLiquidacion.IntCuota + " & PintCuota & vbCrLf
			Strsql += ",TblLiquidacion.IntBase = TblLiquidacion.IntBase + " & PIntBase & vbCrLf
			Strsql += ",TblLiquidacion.IntAcu = TblLiquidacion.IntAcu + " & PIntAcu & vbCrLf
			Strsql += ",TblLiquidacion.IntTasa = " & PintTasa & vbCrLf
		Else
			Strsql += "Set TblLiquidacion.intValor = " & Pintvalor & vbCrLf
			Strsql += ",TblLiquidacion.Inthoras = " & PintHoras & vbCrLf
			Strsql += ",TblLiquidacion.IntCuota = " & PintCuota & vbCrLf
			Strsql += ",TblLiquidacion.IntBase = " & PIntBase & vbCrLf
			Strsql += ",TblLiquidacion.IntAcu = " & PIntAcu & vbCrLf
			Strsql += ",TblLiquidacion.IntTasa = " & PintTasa & vbCrLf

		End If

		Strsql += "WHERE TblLiquidacion.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
		Strsql += "AND TblLiquidacion.IntPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "AND TblLiquidacion.StrEmpleado= '" & PEmpleado & "'" & vbCrLf
		Strsql += "AND TblLiquidacion.StrConcepto = '" & PConcepto & "'" & vbCrLf
		Strsql += "AND TblLiquidacion.IntDocumento= " & PDocumento & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

	End Sub
	Private Sub Liquidacion2(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		' Crea Subsidio de Tte

		' Borra las novedades ya liquidadas tipo 2
		Dim Strsql As String
		Dim StrCondicion As String

		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim GIntDiasCalendario As Short = Cl_VariablesGlobalesNomina.GIntDiasCalendario
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
		End If
		StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblLiquidacion.StrSucursal", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblLiquidacion.StrCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblLiquidacion.StrSubCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)

		Strsql = "DELETE From TblLiquidacion" & vbCrLf
		Strsql += "Where intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And intAno = " & AgnoActual & vbCrLf
		Strsql += "AND intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "And StrConcepto in (Select StrIdConcepto From TblConceptosNom Where intFormaLiquida = 2)" & vbCrLf
		'   call EjecutalaInstruccion (Strsql,1)



		Strsql = "DELETE FROM TmpTemporal" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		'Saca El valor de la sumatoria de conceptos para mirar la base


		Strsql = "INSERT INTO TmpTemporal ( IntAno, IntPeriodo, StrEmpleado, StrConcepto, intValor,IntHoras )" & vbCrLf
		Strsql += "SELECT TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, Sum(TblLiquidacion.intValor  * TblConceptosNom.IntOperacion)  AS SumaDeintValor, Sum(TblLiquidacion.intHoras * TblConceptosNom.IntOperacion) AS SumaDeintHoras" & vbCrLf


		'Strsql += "FROM TblEmpleados INNER JOIN (TblCalendarioNom INNER JOIN ((TblConceptosNom INNER JOIN (TblLiqConceptos INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StridConcepto) ON TblConceptosNom.StridConcepto = TblLiqConceptos.StrConceptoLiq) INNER JOIN TblLiquidacion ON TblConceptosNom.StridConcepto = TblLiquidacion.StrConcepto) " & vbCrLf
		'Strsql += "ON (TblCalendarioNom.IntPeriodo = TblLiquidacion.IntPeriodo) AND (TblCalendarioNom.IntAno = TblLiquidacion.IntAno)) ON TblEmpleados.StrIdEmpleado = TblLiquidacion.StrEmpleado" & vbCrLf

		Strsql += "FROM TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom ON TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa And TblLiquidacion.IntAno = TblCalendarioNom.IntAno And TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StridConcepto" & vbCrLf
		Strsql += "INNER JOIN TblLiqConceptos ON TblConceptosNom.StridConcepto = TblLiqConceptos.StrConceptoLiq" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StridConcepto" & vbCrLf

		Strsql += "Where TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntPeriodo = " & PeriodoActual & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "And TblConceptos_1.intFormaLiquida = 2 " & vbCrLf
		Strsql += "And TblEmpleados.IntPagaTransporte = 1" & vbCrLf
		Strsql += "GROUP BY TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, TblConceptos_1.intFormaLiquida;" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'Calcula el valor para los conceptos tipo 2 y los lleva a las novedades
		Strsql = "UPDATE TmpTemporal " & vbCrLf
		Strsql += "SET TmpTemporal.IntMarcado = 1" & vbCrLf
		Strsql += "From TmpTemporal INNER JOIN TblLiquidacion ON TmpTemporal.IntAno = TblLiquidacion.IntAno AND TmpTemporal.IntPeriodo = TblLiquidacion.IntPeriodo AND TmpTemporal.StrEmpleado = TblLiquidacion.StrEmpleado AND TmpTemporal.StrConcepto = TblLiquidacion.StrConcepto " & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Strsql = "INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TmpTemporal.IntAno, TmpTemporal.IntPeriodo, TmpTemporal.StrEmpleado, TblEmpleados.IntContratoActual,TmpTemporal.StrConcepto, TblConceptosNom.IntValor AS Expr1, TblEmpleados.StrSucursal, TblEmpleados.StrCCosto, TblEmpleados.StrSubCCosto,TmpTemporal.intvalor" & vbCrLf
		Strsql += "FROM TmpTemporal " & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TblEmpleados.StrIdEmpleado = TmpTemporal.StrEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblConceptosNom.StrIdConcepto = TmpTemporal.StrConcepto" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom ON TblCalendarioNom.IntAno = TmpTemporal.IntAno AND TblCalendarioNom.IntPeriodo = TmpTemporal.IntPeriodo" & vbCrLf
		Strsql += "AND TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "WHERE (TmpTemporal.intValor/TblCalendarioNom.inthoras*(30 * TblEmpleados.IntHorasDia))< TblConceptosNom.intbase" & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf
		Strsql += "And TmpTemporal.intMarcado = 0" & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


	End Sub

	Private Sub Liquidacion14(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		' Borra las novedades ya liquidadas tipo 14
		Dim Strsql As String
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim gIntMes As Integer = Cl_VariablesGlobalesNomina.gIntMes
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			gIntMes = obj_variables_globales.gIntMes
		End If

		Dim StrCondicionL As String
		StrCondicionL = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblLiquidacion.StrSucursal", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblLiquidacion.StrCCosto", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboSubCCosto, "TblLiquidacion.StrSubCCosto", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)

		Dim StrCondicionE1 As String
		StrCondicionE1 = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblEmpleados.StrSucursal", obj_variables_globales)
		StrCondicionE1 += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblEmpleados.StrCCosto", obj_variables_globales)
		StrCondicionE1 += Cl_FuncionesBD.GetCondCombo(CboSubCCosto, "TblEmpleados.StrSubCCosto", obj_variables_globales)
		StrCondicionE1 += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblEmpleados.StrIdEmpleado", obj_variables_globales)

		Strsql = "DELETE TblLiquidacion" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
		Strsql += "Where intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And intAno = " & AgnoActual & vbCrLf
		Strsql += "AND intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicionL & vbCrLf
		Strsql += "And StrConcepto in (Select StrIdConcepto From TblConceptosNom Where intFormaLiquida = 14)" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)



		Strsql = "DELETE FROM TmpTemporal" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		'Saca El valor de la sumatoria de conceptos para mirar la base


		Strsql = "INSERT INTO TmpTemporal ( IntAno, intPeriodo, StrEmpleado, StrConcepto, intValor, IntHorasDia )" & vbCrLf
		Strsql += "SELECT " & AgnoActual & " AS Expr1, " & PeriodoActual & " AS Expr2, QryAcumulados.StrEmpleado, TblConceptosNom.StrIdConcepto, Sum(QryAcumulados.intValor4) AS SumaDeintValor4, TblEmpleados.IntHorasDia" & vbCrLf
		Strsql += "FROM TblConceptosNom, TblEmpleados INNER JOIN QryAcumulados ON TblEmpleados.StrIdEmpleado = QryAcumulados.StrEmpleado" & vbCrLf
		Strsql += "Where qryAcumulados.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And QryAcumulados.IntMes = " & gIntMes & vbCrLf
		Strsql += StrCondicionE1 & vbCrLf
		Strsql += "And TblConceptosNom.intFormaLiquida = 14" & vbCrLf
		Strsql += "GROUP BY QryAcumulados.StrEmpleado, TblConceptosNom.StrIdConcepto, TblEmpleados.IntHorasDia" & vbCrLf


		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		'Calcula el valor para los conceptos tipo 2 y los lleva a las novedades
		Strsql = "INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TmpTemporal.IntAno, TmpTemporal.IntPeriodo, TmpTemporal.StrEmpleado,TblEmpleados.IntContratoActual, TmpTemporal.StrConcepto, TblConceptosNom.IntValor AS Expr1, TblEmpleados.StrSucursal, TblEmpleados.StrCCosto, TblEmpleados.StrSubCCosto,TmpTemporal.intvalor" & vbCrLf
		Strsql += "FROM TmpTemporal " & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TblEmpleados.StrIdEmpleado = TmpTemporal.StrEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblConceptosNom.StrIdConcepto = TmpTemporal.StrConcepto" & vbCrLf
		'Strsql += "FROM TblEmpleados INNER JOIN (TblConceptosNom INNER JOIN (TblCalendarioNom INNER JOIN TmpTemporal ON (TblCalendarioNom.IntAno = TmpTemporal.IntAno) AND (TblCalendarioNom.IntPeriodo = TmpTemporal.IntPeriodo)) ON TblConceptosNom.StrIdConcepto = TmpTemporal.StrConcepto) ON TblEmpleados.StrIdEmpleado = TmpTemporal.StrEmpleado" & vbCrLf

		'Strsql = Strsql & " WHERE (TmpTemporal.intValor/TblCalendarioNom.inthoras*240)< TblConceptosNom.intbase"
		Strsql += "WHERE TmpTemporal.intValor < TblConceptosNom.intbase" & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


	End Sub

	Private Sub Liquidacion17(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		'Subsidio TTe Horas
		' Borra las novedades ya liquidadas tipo 17
		Dim Strsql As String
		Dim StrCondicion As String
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
		End If
		StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblLiquidacion.StrSucursal", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblLiquidacion.StrCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto, "TblLiquidacion.StrSubCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)


		Strsql = "DELETE TblLiquidacion" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
		Strsql += "Where intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And intAno = " & AgnoActual & vbCrLf
		Strsql += "AND intPeriodo = " & PeriodoActual
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += "And TblEmpleados.StrIdEmpleado in (Select strempleado From TblLiquidacion " & vbCrLf
		Strsql += "where intAno = " & AgnoActual & vbCrLf
		Strsql += "and intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += StrCondicion & ")" & vbCrLf
		Strsql = Strsql & " And StrConcepto in (Select StrIdConcepto From TblConceptosNom Where intFormaLiquida = 17)"

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Strsql = "DELETE  FROM TmpTemporal"
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		'Saca El valor de la sumatoria de conceptos para mirar la base


		Strsql = "INSERT INTO TmpTemporal ( IntAno, IntPeriodo, StrEmpleado, StrConcepto, intValor,IntHoras,IntHorasDia )" & vbCrLf
		Strsql += "SELECT TblLiquidacion.IntAno" & vbCrLf
		Strsql += ",TblLiquidacion.IntPeriodo" & vbCrLf
		Strsql += ",TblLiquidacion.StrEmpleado" & vbCrLf
		Strsql += ",TblLiqConceptos.StrConceptoPPal" & vbCrLf
		'Strsql += ",Sum(TblLiquidacion.intValor * TblConceptos_1.IntOperacion)  AS SumaDeintValor" & vbCrLf
		Strsql += ",Sum(TblLiquidacion.intValor * TblConceptosNom.IntOperacion)  AS SumaDeintValor" & vbCrLf
		Strsql += ",Sum(TblLiquidacion.intHoras * TblConceptosNom.IntOperacionHoras) AS SumaDeintHoras" & vbCrLf
		Strsql += ",TblEmpleados.IntHorasDia" & vbCrLf
		Strsql += "FROM TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom ON TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa And TblLiquidacion.IntAno = TblCalendarioNom.IntAno And TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON  TblLiquidacion.StrConcepto = TblConceptosNom.StridConcepto" & vbCrLf
		Strsql += "INNER JOIN TblLiqConceptos ON TblConceptosNom.StridConcepto = TblLiqConceptos.StrConceptoLiq" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StridConcepto" & vbCrLf
		Strsql += "Where TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblConceptos_1.intFormaLiquida = 17 " & vbCrLf
		Strsql += "AND TblConceptosNom.IntLiquidaPorEmpleado=0" & vbCrLf
		Strsql += "And TblEmpleados.IntPagaTransporte = 1" & vbCrLf
		Strsql += "And IntContrato  = IntContratoActual" & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, TblConceptos_1.intFormaLiquida,TblEmpleados.IntHorasDia" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'Calcula el valor para los conceptos tipo 17 y los lleva a las novedades
		Strsql = "INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TmpTemporal.IntAno" & vbCrLf
		Strsql += ",TmpTemporal.IntPeriodo" & vbCrLf
		Strsql += ",TmpTemporal.StrEmpleado" & vbCrLf
		Strsql += ",TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += ",TmpTemporal.StrConcepto" & vbCrLf
		Strsql += ",TblConceptosNom.IntValor / 30 * TmpTemporal.IntHoras / TmpTemporal.IntHorasDia AS Expr1" & vbCrLf
		Strsql += ",TblEmpleados.StrSucursal" & vbCrLf
		Strsql += ",TblEmpleados.StrCCosto" & vbCrLf
		Strsql += ",TblEmpleados.StrSubCCosto" & vbCrLf
		Strsql += ",TmpTemporal.intvalor" & vbCrLf
		'Strsql += "FROM TblEmpleados INNER JOIN (TblConceptosNom INNER JOIN (TblCalendarioNom INNER JOIN TmpTemporal ON (TblCalendarioNom.IntAno = TmpTemporal.IntAno) AND (TblCalendarioNom.IntPeriodo = TmpTemporal.IntPeriodo)) ON TblConceptosNom.StrIdConcepto = TmpTemporal.StrConcepto) ON TblEmpleados.StrIdEmpleado = TmpTemporal.StrEmpleado" & vbCrLf
		Strsql += "FROM TmpTemporal" & vbCrLf
		Strsql += "INNER JOIN  TblEmpleados  ON  TmpTemporal.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TmpTemporal.StrConcepto  = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom ON TmpTemporal.IntAno = TblCalendarioNom.IntAno  AND  TmpTemporal.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		'se agrega una toleracncia de 2 ene l calculo de la base para que pueda liquidar caso 682484
		'Se cambia el calculo de horas mensuales segun las horas diarias del empleado
		Strsql += "WHERE ((TmpTemporal.intValor/TblCalendarioNom.inthoras*(30 * TmpTemporal.IntHorasDia))<(TblConceptosNom.intbase+2))" & vbCrLf
		Strsql += "And TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblConceptosNom.intFormaLiquida=17" & vbCrLf
		Strsql += "AND TblConceptosNom.IntLiquidaPorEmpleado=0" & vbCrLf
		Strsql += "And TblCalendarioNom.inthoras > 0"
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'Query para el Subsidio Auxiliar por empleado
		Strsql = "INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TmpTemporal.IntAno" & vbCrLf
		Strsql += "," & PeriodoActual & vbCrLf
		Strsql += ", TmpTemporal.StrEmpleado" & vbCrLf
		Strsql += ",TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += ", TmpTemporal.StrConcepto" & vbCrLf
		Strsql += ",TblConceptosNom.IntValor / 30 * TmpTemporal.IntHoras / TmpTemporal.IntHorasDia AS Expr1" & vbCrLf
		Strsql += ", TblEmpleados.StrSucursal" & vbCrLf
		Strsql += ", TblEmpleados.StrCCosto" & vbCrLf
		Strsql += ", TblEmpleados.StrSubCCosto" & vbCrLf
		Strsql += ",TmpTemporal.intvalor" & vbCrLf
		Strsql += "FROM TmpTemporal " & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TmpTemporal.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados   ON TmpTemporal.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblEmpleadosContratos ON TblEmpleadosContratos.strEmpleado= TblEmpleados.StrIdEmpleado and TblEmpleadosContratos.IntContrato= TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += "INNER JOIN TblConceptoEmpleado ON TblEmpleados.StrIdEmpleado = TblConceptoEmpleado.StrEmpleado AND TblConceptosNom.StrIdConcepto = TblConceptoEmpleado.StrConcepto" & vbCrLf
		Strsql += "WHERE TblConceptosNom.intFormaLiquida=17" & vbCrLf
		Strsql += "AND TblConceptosNom.IntLiquidaPorEmpleado=1" & vbCrLf
		Strsql += "And TmpTemporal.intvalor <= TblConceptosNom.IntBase" & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


	End Sub
	Private Sub Liquidacion10(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		'Subsidio de tte Horas Mes

		' Borra las novedades ya liquidadas tipo 10
		Dim Strsql As String
		Dim StrCondicion As String
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim MesActual As Integer = Cl_VariablesGlobales.MesActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			MesActual = obj_variables_globales.MesActual
		End If
		StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblLiquidacion.StrSucursal", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblLiquidacion.StrCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto, "TblLiquidacion.StrSubCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)

		Strsql = "DELETE TblLiquidacion" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
		Strsql += "Where intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And intAno = " & AgnoActual & vbCrLf
		Strsql += "AND intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += "And TblEmpleados.StrIdEmpleado in (Select strempleado From TblLiquidacion " & vbCrLf
		Strsql += "where intAno = " & AgnoActual & vbCrLf
		Strsql += "and intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += StrCondicion & ")" & vbCrLf
		Strsql = Strsql & " And StrConcepto in (Select StrIdConcepto From TblConceptosNom Where intFormaLiquida = 10)"

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
		Strsql = "DELETE  FROM TmpTemporal"
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		'Saca El valor de la sumatoria de conceptos para mirar la base


		Strsql = "INSERT INTO TmpTemporal ( IntAno, IntPeriodo, StrEmpleado, StrConcepto, intValor,IntHoras,IntHorasDia )" & vbCrLf
		Strsql += "SELECT TblLiquidacion.IntAno" & vbCrLf
		Strsql += ",TblCalendarioNom.IntMes" & vbCrLf
		Strsql += ",TblLiquidacion.StrEmpleado" & vbCrLf
		Strsql += ",TblLiqConceptos.StrConceptoPPal" & vbCrLf
		'Strsql += ",Sum(TblLiquidacion.intValor * TblConceptos_1.IntOperacion)  AS SumaDeintValor" & vbCrLf
		'Strsql += ",Sum(TblLiquidacion.intAcu * TblConceptos_1.IntOperacion)  AS SumaDeintValor" & vbCrLf
		Strsql += ",CASE (TblLiquidacion.intAcu)"
		Strsql += "When 0 THEN Sum(TblLiquidacion.intValor * TblConceptosNom.IntOperacion)  "
		Strsql += "else Sum(TblLiquidacion.intAcu * TblConceptosNom.IntOperacion)  "
		Strsql += "End as SumaDeintValor"

		Strsql += ",Sum(TblLiquidacion.intHoras * TblConceptosNom.IntOperacionHoras) AS SumaDeintHoras" & vbCrLf
		Strsql += ",TblEmpleados.IntHorasDia" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados on TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom ON TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa and TblLiquidacion.IntAno = TblCalendarioNom.IntAno and TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StridConcepto" & vbCrLf
		Strsql += "INNER JOIN TblLiqConceptos On TblConceptosNom.StridConcepto = TblLiqConceptos.StrConceptoLiq" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StridConcepto" & vbCrLf
		Strsql += "Where TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntMes = " & MesActual
		Strsql += StrCondicion
		Strsql += "And TblConceptos_1.intFormaLiquida = 10 " & vbCrLf
		Strsql += "And TblEmpleados.IntPagaTransporte = 1" & vbCrLf
		Strsql += "And TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += "GROUP BY TblLiquidacion.IntAno, TblCalendarioNom.IntMes, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, TblConceptos_1.intFormaLiquida,TblEmpleados.IntHorasDia" & vbCrLf
		Strsql += ",TblLiquidacion.intAcu" & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'Calcula el valor para los conceptos tipo 2 y los lleva a las novedades
		Strsql = "INSERT INTO TblLiquidacion(IntEmpresa,IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TmpTemporal.IntAno" & vbCrLf
		Strsql += "," & PeriodoActual & vbCrLf
		Strsql += ",TmpTemporal.StrEmpleado" & vbCrLf
		Strsql += ",TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += ",TmpTemporal.StrConcepto" & vbCrLf
		Strsql += ",TblConceptosNom.IntValor / 30 * TmpTemporal.IntHoras / TmpTemporal.IntHorasDia AS Expr1" & vbCrLf
		Strsql += ",TblEmpleados.StrSucursal" & vbCrLf
		Strsql += ",TblEmpleados.StrCCosto" & vbCrLf
		Strsql += ",TblEmpleados.StrSubCCosto" & vbCrLf
		Strsql += ",TmpTemporal.intvalor" & vbCrLf
		Strsql += "FROM QryTemporal as TmpTemporal" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TmpTemporal.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON  TmpTemporal.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		'Strsql += "INNER JOIN TblCalendarioNom ON TmpTemporal.IntAno = TblCalendarioNom.IntAno  AND TmpTemporal.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf

		'Strsql += "FROM TblEmpleados INNER JOIN (TblConceptosNom INNER JOIN (TblCalendarioNom INNER JOIN TmpTemporal ON (TblCalendarioNom.IntAno = TmpTemporal.IntAno) AND (TblCalendarioNom.IntPeriodo = TmpTemporal.IntPeriodo)) ON TblConceptosNom.StrIdConcepto = TmpTemporal.StrConcepto) ON TblEmpleados.StrIdEmpleado = TmpTemporal.StrEmpleado" & vbCrLf
		Strsql += "Where TmpTemporal.IntAno =" & AgnoActual & vbCrLf
		Strsql += "And TblConceptosNom.intFormaLiquida=10" & vbCrLf
		Strsql += "AND TblConceptosNom.IntLiquidaPorEmpleado=0" & vbCrLf
		Strsql += "And TmpTemporal.intValor <= TblConceptosNom.intbase" & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		'Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento",obj_variables_globales) & ")" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & vbCrLf
		Strsql += "or TblEmpleados.IntEstado = 0" & vbCrLf
		Strsql += ")" & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'Query para el Subsidio Auxiliar por empleado
		Strsql = "INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TmpTemporal.IntAno" & vbCrLf
		Strsql += "," & PeriodoActual & vbCrLf
		Strsql += ", TmpTemporal.StrEmpleado" & vbCrLf
		Strsql += ",TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += ", TmpTemporal.StrConcepto" & vbCrLf
		Strsql += ",TblConceptosNom.IntValor / 30 * TmpTemporal.IntHoras / TmpTemporal.IntHorasDia AS Expr1" & vbCrLf
		Strsql += ", TblEmpleados.StrSucursal" & vbCrLf
		Strsql += ", TblEmpleados.StrCCosto" & vbCrLf
		Strsql += ", TblEmpleados.StrSubCCosto" & vbCrLf
		Strsql += ",TmpTemporal.intvalor" & vbCrLf
		Strsql += "FROM QryTemporal as TmpTemporal " & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TmpTemporal.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		'Strsql += "INNER JOIN TblCalendarioNom ON TmpTemporal.IntAno = TblCalendarioNom.IntAno AND TmpTemporal.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados   ON TmpTemporal.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblEmpleadosContratos ON TblEmpleadosContratos.strEmpleado= TblEmpleados.StrIdEmpleado and TblEmpleadosContratos.IntContrato= TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += "INNER JOIN TblConceptoEmpleado ON TblEmpleados.StrIdEmpleado = TblConceptoEmpleado.StrEmpleado AND TblConceptosNom.StrIdConcepto = TblConceptoEmpleado.StrConcepto" & vbCrLf
		Strsql += "WHERE TblConceptosNom.intFormaLiquida=10" & vbCrLf
		Strsql += "AND TblConceptosNom.IntLiquidaPorEmpleado=1" & vbCrLf
		Strsql += "And TmpTemporal.intvalor <= TblConceptosNom.IntBase" & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


	End Sub

	'calcula el valor para las novedades de aportes deducción de pensión y salud(porcentaje a los conceptos matriculados)

	Private Sub Liquidacion3(ByVal PTipoConcepto As Byte, ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		' Borra las novedades ya liquidadas tipo 3
		Dim Strsql As String
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim PeriodosAno1 As Short = Cl_VariablesGlobales.PeriodosAno1
		Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
		Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
		Dim GIntDiasCalendario As Short = Cl_VariablesGlobalesNomina.GIntDiasCalendario
		Dim GintSalarioMinimo As Double = Cl_VariablesGlobalesNomina.GintSalarioMinimo
		Dim NroSalariosTope1 As Integer = Cl_VariablesGlobalesNomina.NroSalariosTope1
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
			GintSalarioMinimo = obj_variables_globales.GintSalarioMinimo
			NroSalariosTope1 = obj_variables_globales.NroSalariosTope1
		End If
		'0jo se cambia filtro urbano
		Dim StrCondicionL As String
		StrCondicionL = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblEmpleados.StrSucursal", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblEmpleados.StrCCosto", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblEmpleados.StrSubCCosto", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblEmpleados.StrIdEmpleado", obj_variables_globales)


		Strsql = "DELETE TblLiquidacion" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
		Strsql += "Where intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And intAno = " & AgnoActual & vbCrLf
		Strsql += "AND intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += "And TblEmpleados.StrIdEmpleado in (Select strempleado From TblLiquidacion " & vbCrLf
		Strsql += "where intAno = " & AgnoActual & vbCrLf
		Strsql += "and intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += StrCondicionL & ")" & vbCrLf
		Strsql += "And StrConcepto in (Select StrIdConcepto " & vbCrLf
		Strsql += "From TblConceptosNom " & vbCrLf
		Strsql += "Where intFormaLiquida = 3" & vbCrLf
		Strsql += "And intTipoConcepto = " & PTipoConcepto & ")" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		' elimina los datos temporales
		Strsql = "DELETE  FROM TmpTemporal" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)



		Strsql = "INSERT INTO TmpTemporal ( IntAno, intPeriodo, StrEmpleado,intnomina, StrConcepto, intValor )" & vbCrLf
		Strsql += "SELECT TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado,TblLiquidacion.intnomina, TblLiqConceptos.StrConceptoPPal, Sum((TblLiquidacion.intValor * 1) * TblConceptosNom.IntOperacion)  AS SumaDeintValor" & vbCrLf
		'Strsql += "FROM TblEmpleados INNER JOIN ((TblCalendarioNom INNER JOIN (TblConceptosNom INNER JOIN TblLiquidacion ON TblConceptosNom.StrIdConcepto = TblLiquidacion.StrConcepto) ON (TblCalendarioNom.IntPeriodo = TblLiquidacion.IntPeriodo) AND (TblCalendarioNom.IntAno = TblLiquidacion.IntAno)) INNER JOIN (TblLiqConceptos INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StrIdConcepto) ON TblConceptosNom.StrIdConcepto = TblLiqConceptos.StrConceptoLiq) ON TblEmpleados.StrIdEmpleado = TblLiquidacion.StrEmpleado" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom ON TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa And TblLiquidacion.IntAno = TblCalendarioNom.IntAno And TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblLiqConceptos ON TblConceptosNom.StrIdConcepto = TblLiqConceptos.StrConceptoLiq" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StrIdConcepto" & vbCrLf
		Strsql += "Where TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicionL
		Strsql += "and TblConceptos_1.intFormaLiquida=3 " & vbCrLf
		Strsql += "And TblConceptos_1.intTipoConcepto = " & PTipoConcepto & vbCrLf
		Strsql += "And TblEmpleados.IntSalarioIntegral = 0" & vbCrLf
		Strsql += "GROUP BY TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.intnomina, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, TblConceptos_1.intFormaLiquida" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Strsql = "INSERT INTO TmpTemporal ( IntAno, intPeriodo, StrEmpleado,IntNomina, StrConcepto, intValor )" & vbCrLf
		Strsql += "SELECT TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiquidacion.IntNomina,TblLiqConceptos.StrConceptoPPal, Sum((TblLiquidacion.intValor * .7) * TblConceptosNom.IntOperacion) AS SumaDeintValor" & vbCrLf
		'Strsql += "FROM TblEmpleados INNER JOIN ((TblCalendarioNom INNER JOIN (TblConceptosNom INNER JOIN TblLiquidacion ON TblConceptosNom.StrIdConcepto = TblLiquidacion.StrConcepto) ON (TblCalendarioNom.IntPeriodo = TblLiquidacion.IntPeriodo) AND (TblCalendarioNom.IntAno = TblLiquidacion.IntAno)) INNER JOIN (TblLiqConceptos INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StrIdConcepto) ON TblConceptosNom.StrIdConcepto = TblLiqConceptos.StrConceptoLiq) ON TblEmpleados.StrIdEmpleado = TblLiquidacion.StrEmpleado" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom ON TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa And TblLiquidacion.IntAno = TblCalendarioNom.IntAno And TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblLiqConceptos ON TblConceptosNom.StrIdConcepto = TblLiqConceptos.StrConceptoLiq" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StrIdConcepto" & vbCrLf
		Strsql += "Where TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicionL
		Strsql += "and TblConceptos_1.intFormaLiquida=3 " & vbCrLf
		Strsql += "And TblConceptos_1.intTipoConcepto = " & PTipoConcepto & vbCrLf
		Strsql += "And TblEmpleados.IntSalarioIntegral = 1" & vbCrLf
		Strsql += "GROUP BY TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado,TblLiquidacion.intnomina, TblLiqConceptos.StrConceptoPPal, TblConceptos_1.intFormaLiquida" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'validacion del acumulado del perido
		Strsql = "Update TmpTemporal" & vbCrLf
		Strsql += "Set IntValorbase = (SELECT        SUM(TblLiquidacion.IntBase) AS base " & vbCrLf
		Strsql += "FROM TblLiquidacion INNER JOIN  TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += " INNER Join TblCalendarioNom ON TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa AND TblLiquidacion.IntAno = TblCalendarioNom.IntAno AND TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += " WHERE (TblLiquidacion.StrEmpleado = TmpTemporal.StrEmpleado) " & vbCrLf
		Strsql += " AND TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
		Strsql += "AND TblCalendarioNom.IntMes = " & Cl_FuncionesBD.GetCalendarioNomCampoInteger(AgnoActual, PeriodoActual, "IntMes", obj_variables_globales) & vbCrLf
		Strsql += " AND (TblConceptosNom.IntFormaLiquida = 3)" & vbCrLf
		Strsql += " AND  (TblConceptosNom.IntTipoConcepto = 2) " & vbCrLf
		Strsql += " AND TMPtemporal.strconcepto= TblLiquidacion.StrConcepto" & vbCrLf
		Strsql += " GROUP BY TblLiquidacion.StrConcepto)" & vbCrLf
		Strsql += " FROM TmpTemporal" & vbCrLf
		Strsql += "INNER JOIN TblLiquidacion on TblLiquidacion.strempleado=TmpTemporal.Strempleado and TblLiquidacion.StrConcepto=TmpTemporal.StrConcepto" & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'Actualzia el valor null a cero para poder hacer la operacion
		Strsql = "Update TmpTemporal" & vbCrLf
		Strsql += "Set IntValorBase =  0" & vbCrLf
		Strsql += "Where (IntValorBase  Is Null)" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'valida si el valor de la base supera el tope de salarioa minimos para actualizarla
		Strsql = "Update TmpTemporal" & vbCrLf
		Strsql += "Set IntValor = " & GintSalarioMinimo * NroSalariosTope1 & " - IntValorBase " & vbCrLf
		Strsql += "Where (IntValorBase + IntValor)  > " & GintSalarioMinimo * NroSalariosTope1 & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		'[710413]Valida las novedades de vacaciones y le hace la deduccion segun los IBC del mes pasado	para calcular la deduccion de salud y pension
		If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDedVacacionesIBC", obj_variables_globales) = 1 Then

			Dim Dt As DataTable
			Dim j As Integer
			Dim Cmd As New Cl_EjecutarSQL

			Strsql = "SELECT TblLiquidacion.IntAno, TblCalendarioNom.IntMes, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado,TblLiquidacion.IntContrato, TblLiquidacion.intnomina, TblLiqConceptos.StrConceptoPPal, TblConceptos_1.IntGrupo, TblConceptosNom.StrIdConcepto, TblLiquidacion.intHoras / TblEmpleados.IntHorasDia As InDiasNov" & vbCrLf
			'Strsql += "FROM TblEmpleados INNER JOIN ((TblCalendarioNom INNER JOIN (TblConceptosNom INNER JOIN TblLiquidacion ON TblConceptosNom.StrIdConcepto = TblLiquidacion.StrConcepto) ON (TblCalendarioNom.IntPeriodo = TblLiquidacion.IntPeriodo) AND (TblCalendarioNom.IntAno = TblLiquidacion.IntAno)) INNER JOIN (TblLiqConceptos INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StrIdConcepto) ON TblConceptosNom.StrIdConcepto = TblLiqConceptos.StrConceptoLiq) ON TblEmpleados.StrIdEmpleado = TblLiquidacion.StrEmpleado" & vbCrLf
			Strsql += "From TblLiquidacion" & vbCrLf
			Strsql += "INNER JOIN TblEmpleados ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "INNER JOIN TblCalendarioNom ON TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa And TblLiquidacion.IntAno = TblCalendarioNom.IntAno And TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
			Strsql += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
			Strsql += "INNER JOIN TblLiqConceptos ON TblConceptosNom.StrIdConcepto = TblLiqConceptos.StrConceptoLiq" & vbCrLf
			Strsql += "INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StrIdConcepto" & vbCrLf
			Strsql += "INNER JOIN TmpTemporal on TblLiquidacion.StrEmpleado = TmpTemporal.StrEmpleado" & vbCrLf
			Strsql += "Where TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And TblCalendarioNom.IntAno = " & AgnoActual & vbCrLf
			Strsql += "And TblCalendarioNom.IntPeriodo = " & PeriodoActual & vbCrLf
			Strsql += "And TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			Strsql += StrCondicionL
			Strsql += "and TblConceptos_1.intFormaLiquida=3 " & vbCrLf
			Strsql += "And TblConceptos_1.intTipoConcepto = " & PTipoConcepto & vbCrLf
			Strsql += "And TblConceptosNom.StrIdConcepto = '" & Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoVacaciones", obj_variables_globales) & "'" & vbCrLf
			Strsql += "GROUP BY TblLiquidacion.IntAno, TblCalendarioNom.IntMes, TblLiquidacion.IntPeriodo, TblLiquidacion.IntContrato, TblLiquidacion.StrEmpleado, TblLiquidacion.intnomina, TblLiqConceptos.StrConceptoPPal, TblConceptos_1.IntGrupo, TblConceptos_1.intFormaLiquida, TblConceptosNom.StrIdConcepto, TblLiquidacion.intHoras,TblEmpleados.IntHorasDia" & vbCrLf
			'Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


			Dt = Cmd.SelectSql(Strsql, obj_variables_globales)
			For j = 0 To Dt.Rows.Count - 1

				'se busca el año de la novedad y mes de la novedad
				Dim AnoNovedad As Integer = Dt.Rows(j)("IntAno")
				Dim MesNovedad As Integer = Dt.Rows(j)("IntMes")
				Dim DiasLab As Integer


				If MesNovedad - 1 <= 0 Then
					MesNovedad = 12
					AnoNovedad = AnoNovedad - 1
				Else
					MesNovedad = MesNovedad - 1
				End If

				Strsql = "SELECT" & vbCrLf

				If Dt.Rows(j)("IntGrupo") = 11 Then
					DiasLab = Cl_FuncionesBD.GetPlanillaUCampoInteger(AnoNovedad, MesNovedad, Dt.Rows(j)("StrEmpleado"), "IntDiasCotS", Dt.Rows(j)("IntContrato"))
					'Strsql += "QryAcumulados.IntValor7 As Base " & vbCrLf
					Strsql += "QryAcumulados.IntValor7 / " & DiasLab & " * " & Decimal.Round(Dt.Rows(j)("InDiasNov"), 5) & "As IntValor" & vbCrLf
				End If

				If Dt.Rows(j)("IntGrupo") = 12 Then
					DiasLab = Cl_FuncionesBD.GetPlanillaUCampoInteger(AnoNovedad, MesNovedad, Dt.Rows(j)("StrEmpleado"), "IntDiasCotP", Dt.Rows(j)("IntContrato"))
					'Strsql += "QryAcumulados.IntValor4 As Base " & vbCrLf
					Strsql += "QryAcumulados.IntValor4 / " & DiasLab & " * " & Decimal.Round(Dt.Rows(j)("InDiasNov"), 5) & "As IntValor" & vbCrLf
				End If

				Strsql += "From QryAcumulados" & vbCrLf


				If MesNovedad - 1 <= 0 Then
					Strsql += "WHERE IntAno = " & AnoNovedad - 1 & vbCrLf
					Strsql += "And IntMes = 12" & vbCrLf
				Else
					Strsql += "WHERE IntAno = " & AnoNovedad & vbCrLf
					Strsql += "And IntMes = " & MesNovedad & vbCrLf
				End If

				Strsql += "And QryAcumulados.StrEmpleado = '" & Dt.Rows(j)("StrEmpleado") & "'" & vbCrLf

				Dim DtValor As DataTable
				Dim i As Integer
				Dim Cmd2 As New Cl_EjecutarSQL
				DtValor = Cmd2.SelectSql(Strsql)
				For i = 0 To DtValor.Rows.Count - 1
					Strsql = "Update TmpTemporal" & vbCrLf

					Strsql += "Set intValor = " & DtValor.Rows(i)("IntValor") & vbCrLf
					'Strsql += ",IntValorbase = " & DtValor.Rows(i)("Base") & vbCrLf

					'Strsql += ",IntIBCS = " & DtValor.Rows(i)("IntIbcS") & vbCrLf
					'Strsql += ",IntIBCRP = " & DtValor.Rows(i)("IntIbcS") & vbCrLf
					Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
					Strsql += "And IntPeriodo = " & PeriodoActual & vbCrLf
					Strsql += "And StrEmpleado = '" & Dt.Rows(j)("StrEmpleado") & "'" & vbCrLf
					Strsql += "And StrConcepto = " & Dt.Rows(j)("StrConceptoPPal") & vbCrLf
					Strsql += "And TmpTemporal.IntNomina = 0" & vbCrLf

					Cl_Funciones.EjecutaInstruccion(Strsql, 1)
				Next


			Next

		End If



		'Calcula el valor para los conceptos tipo 3 y los lleva a las novedades
		Strsql = "INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, IntNomina, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TmpTemporal.IntAno, TmpTemporal.IntPeriodo, TmpTemporal.StrEmpleado, TblEmpleados.IntContratoActual,TmpTemporal.StrConcepto, Round(IntRecargo*TmpTemporal.intvalor,0) * TblConceptosNom.IntPorcentajeBase AS Expr1,TmpTemporal.IntNomina, TblEmpleados.StrSucursal, TblEmpleados.StrCCosto, TblEmpleados.StrSubCCosto,(TmpTemporal.intvalor * TblConceptosNom.IntPorcentajeBase) as Base" & vbCrLf
		Strsql += "FROM TmpTemporal " & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TmpTemporal.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TmpTemporal.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
		Strsql += "WHERE TblConceptosNom.intFormaLiquida=3" & vbCrLf
		Strsql += "AND TblConceptosNom.IntLiquidaPorEmpleado=0" & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Strsql = "INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, IntNomina, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TmpTemporal.IntAno, TmpTemporal.IntPeriodo, TmpTemporal.StrEmpleado,TblEmpleados.IntContratoActual, TmpTemporal.StrConcepto, Round(IntRecargo*TmpTemporal.intvalor,0) * TblConceptosNom.IntPorcentajeBase AS Expr1, TmpTemporal.IntNomina, TblEmpleados.StrSucursal, TblEmpleados.StrCCosto, TblEmpleados.StrSubCCosto,(TmpTemporal.intvalor * TblConceptosNom.IntPorcentajeBase) as Base" & vbCrLf
		Strsql += "FROM TmpTemporal " & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TmpTemporal.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados   ON TmpTemporal.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblConceptoEmpleado ON TblEmpleados.StrIdEmpleado = TblConceptoEmpleado.StrEmpleado AND TblConceptosNom.StrIdConcepto = TblConceptoEmpleado.StrConcepto" & vbCrLf
		Strsql += "WHERE TblConceptosNom.intFormaLiquida=3" & vbCrLf
		Strsql += "AND TblConceptosNom.IntLiquidaPorEmpleado=1" & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)



	End Sub

	Private Sub Liquidacion24(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		'Aportes de salud y pension mensual

		' Borra las novedades ya liquidadas tipo 24
		Dim Strsql As String
		Dim StrCondicion As String
		Dim PorcentajeExoneracion As Double = 0.4
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim PeriodosAno1 As Short = Cl_VariablesGlobales.PeriodosAno1
		Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
		Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
		Dim GIntDiasCalendario As Short = Cl_VariablesGlobalesNomina.GIntDiasCalendario
		Dim MesActual = Cl_VariablesGlobales.MesActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If

		StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblLiquidacion.StrSucursal", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblLiquidacion.StrCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto, "TblLiquidacion.StrSubCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)

		Strsql = "DELETE TblLiquidacion" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
		Strsql += "Where intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And intAno = " & AgnoActual & vbCrLf
		Strsql += "AND intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += "And TblEmpleados.StrIdEmpleado in (Select strempleado From TblLiquidacion " & vbCrLf
		Strsql += "where intAno = " & AgnoActual & vbCrLf
		Strsql += "and intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += StrCondicion & ")" & vbCrLf
		Strsql = Strsql & " And StrConcepto in (Select StrIdConcepto From TblConceptosNom Where intFormaLiquida = 24)"

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
		Strsql = "DELETE  FROM TmpTemporal"
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		'Saca El valor de la sumatoria de conceptos para mirar la base

		Strsql = "INSERT INTO TmpTemporal ( IntAno, intPeriodo, StrEmpleado,IntNomina, StrConcepto, intValor )" & vbCrLf
		Strsql += "SELECT TblLiquidacion.IntAno, TblCalendarioNom.IntMes, TblLiquidacion.StrEmpleado, IntNomina,TblLiqConceptos.StrConceptoPPal, Sum((TblLiquidacion.intValor * 1) * TblConceptosNom.IntOperacion)  AS SumaDeintValor" & vbCrLf
		'Strsql += "FROM TblEmpleados INNER JOIN ((TblCalendarioNom INNER JOIN (TblConceptosNom INNER JOIN TblLiquidacion ON TblConceptosNom.StrIdConcepto = TblLiquidacion.StrConcepto) ON (TblCalendarioNom.IntPeriodo = TblLiquidacion.IntPeriodo) AND (TblCalendarioNom.IntAno = TblLiquidacion.IntAno)) INNER JOIN (TblLiqConceptos INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StrIdConcepto) ON TblConceptosNom.StrIdConcepto = TblLiqConceptos.StrConceptoLiq) ON TblEmpleados.StrIdEmpleado = TblLiquidacion.StrEmpleado" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom ON TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa And TblLiquidacion.IntAno = TblCalendarioNom.IntAno And TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblLiqConceptos ON TblConceptosNom.StrIdConcepto = TblLiqConceptos.StrConceptoLiq" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StrIdConcepto" & vbCrLf
		Strsql += "Where TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And TblCalendarioNom.Intmes = " & MesActual & vbCrLf
		Strsql += "And TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicion
		Strsql += "and TblConceptos_1.intFormaLiquida=24 " & vbCrLf
		Strsql += "And TblEmpleados.IntSalarioIntegral = 0" & vbCrLf
		Strsql += "GROUP BY TblLiquidacion.IntAno, TblCalendarioNom.IntMes, TblLiquidacion.StrEmpleado, IntNomina,TblLiqConceptos.StrConceptoPPal, TblConceptos_1.intFormaLiquida" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Strsql = "INSERT INTO TmpTemporal ( IntAno, intPeriodo, StrEmpleado, IntNomina, StrConcepto, intValor )" & vbCrLf
		Strsql += "SELECT TblLiquidacion.IntAno, TblCalendarioNom.IntMes, TblLiquidacion.StrEmpleado,IntNomina, TblLiqConceptos.StrConceptoPPal, Sum((TblLiquidacion.intValor * .7) * TblConceptosNom.IntOperacion) AS SumaDeintValor" & vbCrLf
		'Strsql += "FROM TblEmpleados INNER JOIN ((TblCalendarioNom INNER JOIN (TblConceptosNom INNER JOIN TblLiquidacion ON TblConceptosNom.StrIdConcepto = TblLiquidacion.StrConcepto) ON (TblCalendarioNom.IntPeriodo = TblLiquidacion.IntPeriodo) AND (TblCalendarioNom.IntAno = TblLiquidacion.IntAno)) INNER JOIN (TblLiqConceptos INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StrIdConcepto) ON TblConceptosNom.StrIdConcepto = TblLiqConceptos.StrConceptoLiq) ON TblEmpleados.StrIdEmpleado = TblLiquidacion.StrEmpleado" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom ON TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa And TblLiquidacion.IntAno = TblCalendarioNom.IntAno And TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblLiqConceptos ON TblConceptosNom.StrIdConcepto = TblLiqConceptos.StrConceptoLiq" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StrIdConcepto" & vbCrLf
		Strsql += "Where TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And TblCalendarioNom.Intmes = " & MesActual & vbCrLf
		Strsql += "And TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicion
		Strsql += "and TblConceptos_1.intFormaLiquida=24 " & vbCrLf
		Strsql += "And TblEmpleados.IntSalarioIntegral = 1" & vbCrLf
		Strsql += "GROUP BY TblLiquidacion.IntAno, TblCalendarioNom.IntMes, TblLiquidacion.StrEmpleado, IntNomina,TblLiqConceptos.StrConceptoPPal, TblConceptos_1.intFormaLiquida" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'validacion de los no IBC
		Strsql = "Update TmpTemporal" & vbCrLf
		Strsql += "Set IntValorbase = (SELECT  sum(TblLiquidacion.intValor)   AS SumaDeintValor" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom ON TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa And TblLiquidacion.IntAno = TblCalendarioNom.IntAno And TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += " Where TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And TblCalendarioNom.Intmes = " & MesActual & vbCrLf
		Strsql += "And TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += " And TblLiquidacion.StrEmpleado=TmpTemporal.StrEmpleado" & vbCrLf
		Strsql += "And TblConceptosNom.IntHaceBase11=1)" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'aplicacion 40% IBC
		Strsql = "Update TmpTemporal" & vbCrLf
		Strsql += " SET Intvalor=Intvalor +(IntvalorBase - ((IntValorbase+intValor)* " & PorcentajeExoneracion & " )) " & vbCrLf
		Strsql += " Where (IntvalorBase- ((IntValorbase+intValor)* " & PorcentajeExoneracion & " )) >0 "
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Strsql = "Update TmpTemporal" & vbCrLf
		Strsql += "Set IntValor = " & Cl_VariablesGlobalesNomina.GintSalarioMinimo * Cl_VariablesGlobalesNomina.NroSalariosTope1 & vbCrLf
		Strsql += "Where (IntValor)  > " & Cl_VariablesGlobalesNomina.GintSalarioMinimo * Cl_VariablesGlobalesNomina.NroSalariosTope1 & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		'Calcula el valor para los conceptos tipo 24 y los lleva a las novedades

		Strsql = "INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, IntNomina,StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TmpTemporal.IntAno," & vbCrLf
		Strsql += "" & PeriodoActual & vbCrLf
		Strsql += ",TmpTemporal.StrEmpleado, TblEmpleados.IntContratoActual,TmpTemporal.StrConcepto, Round(IntRecargo*TmpTemporal.intvalor,0) * TblConceptosNom.IntPorcentajeBase AS Expr1, IntNomina, TblEmpleados.StrSucursal, TblEmpleados.StrCCosto, TblEmpleados.StrSubCCosto,(TmpTemporal.intvalor * TblConceptosNom.IntPorcentajeBase) as Base" & vbCrLf
		Strsql += "FROM TmpTemporal " & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TmpTemporal.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TmpTemporal.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
		Strsql += "WHERE TblConceptosNom.intFormaLiquida=24" & vbCrLf
		Strsql += "AND TblConceptosNom.IntLiquidaPorEmpleado=0" & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Strsql = "INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, IntNomina, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TmpTemporal.IntAno, "
		Strsql += "" & PeriodoActual & vbCrLf
		Strsql += ", TmpTemporal.StrEmpleado,TblEmpleados.IntContratoActual, TmpTemporal.StrConcepto, Round(IntRecargo*TmpTemporal.intvalor,0) * TblConceptosNom.IntPorcentajeBase AS Expr1, IntNomina, TblEmpleados.StrSucursal, TblEmpleados.StrCCosto, TblEmpleados.StrSubCCosto,(TmpTemporal.intvalor * TblConceptosNom.IntPorcentajeBase) as Base" & vbCrLf
		Strsql += "FROM TmpTemporal " & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TmpTemporal.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados   ON TmpTemporal.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblConceptoEmpleado ON TblEmpleados.StrIdEmpleado = TblConceptoEmpleado.StrEmpleado AND TblConceptosNom.StrIdConcepto = TblConceptoEmpleado.StrConcepto" & vbCrLf
		Strsql += "WHERE TblConceptosNom.intFormaLiquida=24" & vbCrLf
		Strsql += "AND TblConceptosNom.IntLiquidaPorEmpleado=1" & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


	End Sub

	Private Sub Liquidacion4(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)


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
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If



		'Calcula el valor para las novedades tipo 4
		Dim Strsql As String
		Dim StrCondicion As String
		StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblLiquidacion.StrSucursal", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblLiquidacion.StrCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblLiquidacion.StrSubCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)

		Strsql = "UPDATE TblLiquidacion" & vbCrLf
		Strsql += "SET TblLiquidacion.intValor = round((1+TblConceptosNom.intrecargo)* TblLiquidacion.inthoras*tblempleadosContratos.intsalariohora,0) " & vbCrLf
		Strsql += ",TblLiquidacion.intAcu = round((1+TblConceptosNom.intrecargo)* TblLiquidacion.inthoras*tblempleadosContratos.intsalariohora,0) " & vbCrLf
		Strsql += "From TblLiquidacion " & vbCrLf
		Strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
		Strsql += "INNER JOIN TblEmpleadosContratos  ON TblEmpleados.StrIdEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato " & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblConceptosNom.StridConcepto = TblLiquidacion.StrConcepto " & vbCrLf
		Strsql += "Where TblLiquidacion.intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "AND TblLiquidacion.intAno = " & AgnoActual & vbCrLf
		Strsql += "AND TblLiquidacion.intPeriodo= " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += "And TblConceptosNom.intFormaLiquida=4 " & vbCrLf
		Strsql += StrCondicion & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

	End Sub
	Private Sub Liquidacion5(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		'  lo procesa en las novedades





	End Sub


	Private Sub ConvierteNegativos(Forma As Form, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim Strsql As String
		Strsql = "UPDATE TblConceptosNom INNER JOIN TblNovedadesG ON TblConceptosNom.StridConcepto = TblNovedadesG.StrConcepto SET TblNovedadesG.intValor = TblNovedadesG.intValor * -1"
		Strsql = Strsql & " WHERE (((TblConceptosNom.IntTipoConcepto)=2));"
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

	End Sub
	''' <summary>
	''' Arma y ejecuta las sentencias SQL para crear los netos
	''' </summary>
	''' <param name="PstrBanco">Banco</param>
	''' <param name="PBolTodos">True o False</param>
	''' <param name="PBytFormaPAgo"></param>
	''' <param name="CboSucursal">Sucursal</param>
	''' <param name="CboCCosto">Centro de costo</param>
	''' <param name="CboSubCCosto1">Subcentro de costo</param>
	''' <param name="CboEmpleado">Empleado</param>
	''' <param name="PbolSoloContratoActual">True o False</param>
	''' <relation>Datos</relation>
	''' <remarks></remarks>
	Public Sub CreaNetos(ByVal PstrBanco As String, ByVal PBolTodos As Boolean, ByVal PBytFormaPAgo As Byte, ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, ByVal PbolSoloContratoActual As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
		End If

		Dim Strsql As String = String.Empty
		Dim StrCondicion As String = String.Empty

		Try
			StrCondicion = "(Select StrIdEmpleado from tblempleados" & vbCrLf
			StrCondicion += "Where StrIdEmpleado = StrIdEmpleado" & vbCrLf

			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSucursal, "StrSucursal", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "StrCCosto", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "StrSubCCosto", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrIdEmpleado", obj_variables_globales)

			StrCondicion += ")" & vbCrLf

			CrearDeduccionesYpagosEmpleado(PbolSoloContratoActual, StrCondicion, obj_variables_globales)

			'Elimina Netos del Periodo
			Strsql = "Delete TblNetos" & vbCrLf
			Strsql += "From TblNetos" & vbCrLf
			Strsql += "INNER JOIN TblEmpleados  ON TblNetos.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
			Strsql += "Where IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And IntAno = " & AgnoActual & vbCrLf
			Strsql += "And IntPeriodo = " & PeriodoActual & vbCrLf
			If PbolSoloContratoActual Then
				Strsql += "AND TblNetos.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			End If
			Strsql += "And StrEmpleado in " & StrCondicion & vbCrLf

			'Validacion Happgi
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

			'Crea Netos del Periodo
			'Strsql = "INSERT INTO tblnetos (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato,StrSucursal,StrCcosto,StrSubCCosto ) " & vbCrLf
			'Strsql += "SELECT TblLiquidacion.IntEmpresa" & vbCrLf
			'Strsql += ",TblLiquidacion.IntAno" & vbCrLf
			'Strsql += ",TblLiquidacion.IntPeriodo" & vbCrLf
			'Strsql += ",TblLiquidacion.StrEmpleado" & vbCrLf
			'Strsql += ",TblLiquidacion.IntContrato" & vbCrLf
			'Strsql += ",TblLiquidacion.StrSucursal" & vbCrLf
			'Strsql += ",TblLiquidacion.StrCCosto" & vbCrLf
			'Strsql += ",TblLiquidacion.StrSubCCosto" & vbCrLf
			'Strsql += "FROM TblConceptosNom INNER JOIN TblLiquidacion ON TblConceptosNom.StridConcepto = TblLiquidacion.StrConcepto " & vbCrLf
			'Strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
			'Strsql += "Where TblLiquidacion.IntEmpresa = " & EmpresaActual & vbCrLf
			'Strsql += "And TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
			'Strsql += "And TblLiquidacion.IntPeriodo = " & PeriodoActual & vbCrLf
			'If PbolSoloContratoActual Then
			'    Strsql += "AND TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			'End If
			'Strsql += "GROUP BY TblLiquidacion.IntEmpresa,TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado,TblLiquidacion.StrSucursal, TblLiquidacion.StrCCosto, TblLiquidacion.StrSubCCosto" & vbCrLf


			Strsql = "INSERT INTO tblnetos (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato,  IntNomina, StrBancoOr,StrEntidadF ) " & vbCrLf
			Strsql += "SELECT TblLiquidacion.IntEmpresa" & vbCrLf
			Strsql += ",TblLiquidacion.IntAno" & vbCrLf
			Strsql += ",TblLiquidacion.IntPeriodo" & vbCrLf
			Strsql += ",TblLiquidacion.StrEmpleado" & vbCrLf
			Strsql += ",TblLiquidacion.IntContrato" & vbCrLf
			Strsql += ",TblLiquidacion.IntNomina" & vbCrLf
			Strsql += ",'" & PstrBanco & "'" & vbCrLf
			Strsql += ",'0'" & vbCrLf
			Strsql += "FROM TblConceptosNom INNER JOIN TblLiquidacion ON TblConceptosNom.StridConcepto = TblLiquidacion.StrConcepto " & vbCrLf
			Strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
			Strsql += "Where TblLiquidacion.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
			Strsql += "And TblLiquidacion.IntPeriodo = " & PeriodoActual & vbCrLf
			If PbolSoloContratoActual Then
				Strsql += "AND TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			End If
			Strsql += "And TblLiquidacion.StrEmpleado in " & StrCondicion & vbCrLf
			Strsql += "GROUP BY TblLiquidacion.IntEmpresa" & vbCrLf
			Strsql += ",TblLiquidacion.IntAno" & vbCrLf
			Strsql += ",TblLiquidacion.IntPeriodo" & vbCrLf
			Strsql += ",TblLiquidacion.StrEmpleado" & vbCrLf
			Strsql += ",TblLiquidacion.IntContrato" & vbCrLf
			Strsql += ",TblLiquidacion.IntNomina" & vbCrLf

			'Validacion Happgi			
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


			Strsql = " UPDATE TblNetos " & vbCrLf
			Strsql += "SET TblNetos.intValorPagos = [TblPagosEmpleado].[intvalor]" & vbCrLf
			Strsql += "From TblNetos "
			Strsql += "INNER JOIN TblEmpleados  ON TblNetos.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
			Strsql += "INNER JOIN TblPagosEmpleado ON TblNetos.StrEmpleado = TblPagosEmpleado.StrEmpleado  " & vbCrLf
			Strsql += " And TblNetos.IntContrato = TblPagosEmpleado.IntContrato AND TblNetos.IntEmpresa = TblPagosEmpleado.IntEmpresa " & vbCrLf
			Strsql += "And TblNetos.IntAno = TblPagosEmpleado.IntAno AND TblNetos.IntPeriodo = TblPagosEmpleado.IntPeriodo and TblNetos.IntNomina = TblPagosEmpleado.IntNomina" & vbCrLf
			Strsql += "WHERE TblNetos.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And TblNetos.IntAno = " & AgnoActual & vbCrLf
			Strsql += "AND TblNetos.IntPeriodo = " & PeriodoActual & vbCrLf
			If PbolSoloContratoActual Then
				Strsql += "AND TblNetos.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			End If
			Strsql += "And TblNetos.StrEmpleado in " & StrCondicion & vbCrLf

			'Validacion Happgi
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

			Strsql = "UPDATE TblNetos " & vbCrLf
			Strsql += "SET TblNetos.intValorDeducciones = [tblDeducciones].[intvalor]" & vbCrLf
			Strsql += "From TblNetos INNER JOIN TblDeducciones ON TblNetos.StrEmpleado = TblDeducciones.StrEmpleado " & vbCrLf
			Strsql += "And TblNetos.IntContrato = TblDeducciones.IntContrato And TblNetos.IntEmpresa = TblDeducciones.IntEmpresa  " & vbCrLf
			Strsql += " And TblNetos.IntAno = TblDeducciones.IntAno AND TblNetos.IntPeriodo = TblDeducciones.IntPeriodo  and TblNetos.IntNomina = TblDeducciones.IntNomina" & vbCrLf
			Strsql += "INNER JOIN TblEmpleados  ON TblNetos.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
			Strsql += "WHERE TblNetos.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And TblNetos.IntAno = " & AgnoActual & vbCrLf
			Strsql += "AND TblNetos.IntPeriodo = " & PeriodoActual & vbCrLf
			If PbolSoloContratoActual Then
				Strsql += "AND TblNetos.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			End If
			Strsql += "And TblNetos.StrEmpleado in " & StrCondicion & vbCrLf

			'Validacion Happgi
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

			'Actualiza Netos del Periodo
			Strsql = "UPDATE TblNetos " & vbCrLf
			Strsql += "SET TblNetos.intValorNetos = tblNetos.IntvalorPagos-TblNetos.intValorDeducciones" & vbCrLf
			Strsql += ", TblNetos.IntFormaPago = [TblEmpleados].[IntFormaPago]" & vbCrLf
			Strsql += ",TblNetos.StrEntidadF = [TblEmpleados].[StrEntidadF]" & vbCrLf
			Strsql += ",TblNetos.StrBancoor = '" & PstrBanco & "'" & vbCrLf
			Strsql += ",TblNetos.StrDocumento = [TblEmpleados].[StrCuentaBancaria]" & vbCrLf
			Strsql += "From TblNetos" & vbCrLf
			Strsql += "INNER JOIN TblEmpleados  On TblNetos.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
			Strsql += "WHERE TblNetos.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And TblNetos.IntAno = " & AgnoActual & vbCrLf
			Strsql += "And TblNetos.IntPeriodo = " & PeriodoActual & vbCrLf
			If PbolSoloContratoActual Then
				Strsql += "And TblNetos.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			End If
			Strsql += "And TblNetos.StrEmpleado In " & StrCondicion & vbCrLf

			'Validacion Happgi			
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

			'Strsql = " UPDATE TblNetos " & vbCrLf
			'Strsql += "Set TblNetos.IntFormaPago = [TblEmpleados].[IntFormaPago]" & vbCrLf
			'Strsql += ",TblNetos.StrEntidadF = [TblEmpleados].[StrEntidadF]" & vbCrLf
			'Strsql += "From TblNetos" & vbCrLf
			'Strsql += "INNER JOIN TblEmpleados  On TblNetos.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
			'Strsql += "WHERE TblNetos.IntEmpresa = " & EmpresaActual & vbCrLf
			'Strsql += "And TblNetos.IntAno = " & AgnoActual & vbCrLf
			'Strsql += "And TblNetos.IntPeriodo = " & PeriodoActual & vbCrLf
			'If PbolSoloContratoActual Then
			'    Strsql += "And TblNetos.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			'End If
			'Strsql += "And TblNetos.StrEmpleado In " & StrCondicion & vbCrLf

			'Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

			If PBolTodos Then
				Strsql = " UPDATE TblNetos " & vbCrLf
				Strsql += "Set TblNetos.IntFormaPago = " & PBytFormaPAgo & vbCrLf
				Strsql += "From TblNetos" & vbCrLf
				Strsql += "INNER JOIN TblEmpleados  On TblNetos.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf

				Strsql += "WHERE TblNetos.IntEmpresa = " & EmpresaActual & vbCrLf
				Strsql += "And TblNetos.IntAno = " & AgnoActual & vbCrLf
				Strsql += "And TblNetos.IntPeriodo = " & PeriodoActual & vbCrLf
				If PbolSoloContratoActual Then
					Strsql += "And TblNetos.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
				End If
				Strsql += "And TblNetos.StrEmpleado In " & StrCondicion & vbCrLf

				'Validacion Happgi				
				Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
			End If

			'Strsql = " UPDATE TblNetos " & vbCrLf
			'Strsql += "Set TblNetos.StrBancoor = '" & PstrBanco & "'" & vbCrLf
			''Strsql = Strsql & ",TblNetos.StrEntidadF = '01'"
			'Strsql += "from TblEmpleados INNER JOIN TblNetos ON TblEmpleados.StrIdEmpleado = TblNetos.StrEmpleado " & vbCrLf
			'Strsql += "WHERE TblNetos.IntEmpresa = " & EmpresaActual & vbCrLf
			'Strsql += "And TblNetos.IntAno = " & AgnoActual & vbCrLf
			'Strsql += "AND TblNetos.IntPeriodo = " & PeriodoActual & vbCrLf
			'If PbolSoloContratoActual Then
			'    Strsql += "AND TblNetos.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			'End If
			'Strsql += "AND TblNetos.IntFormaPago=3" & vbCrLf
			'Strsql += "And TblNetos.StrEmpleado in " & StrCondicion & vbCrLf
			'Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

			Strsql = " UPDATE TblNetos " & vbCrLf
			Strsql += "SEt TblNetos.StrBancoor = '01'" & vbCrLf
			Strsql += ",TblNetos.StrEntidadF = '0'" & vbCrLf
			Strsql += "From TblNetos" & vbCrLf
			Strsql += "INNER JOIN TblEmpleados  ON TblNetos.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf

			Strsql += "WHERE TblNetos.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And TblNetos.IntAno = " & AgnoActual & vbCrLf
			Strsql += "AND TblNetos.IntPeriodo = " & PeriodoActual & vbCrLf
			If PbolSoloContratoActual Then
				Strsql += "AND TblNetos.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			End If
			Strsql += "AND TblNetos.IntFormaPago=1" & vbCrLf
			Strsql += "And TblNetos.StrEmpleado in " & StrCondicion & vbCrLf
			'Validacion Happgi			
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

			'Strsql = " UPDATE TblNetos " & vbCrLf
			'Strsql += "SET TblNetos.StrDocumento = [TblEmpleados].[StrCuentaBancaria]" & vbCrLf
			'Strsql += "From TblEmpleados INNER JOIN TblNetos ON TblEmpleados.StrIdEmpleado = TblNetos.StrEmpleado " & vbCrLf
			'Strsql += "WHERE TblNetos.IntEmpresa = " & EmpresaActual & vbCrLf
			'Strsql += "And TblNetos.IntAno = " & AgnoActual & vbCrLf
			'Strsql += "AND TblNetos.IntPeriodo = " & PeriodoActual & vbCrLf
			'If PbolSoloContratoActual Then
			'    Strsql += "AND TblNetos.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			'End If
			'Strsql += "AND TblNetos.IntFormaPago=2" & vbCrLf
			'Strsql += "And TblNetos.StrEmpleado in " & StrCondicion & vbCrLf
			'Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

			'Actualiza el valor de salario basico para el periodo
			Strsql = " UPDATE TblNetos " & vbCrLf
			Strsql += "SET TblNetos.IntSalario = [TblEmpleadosContratos].[IntSalarioActual]" & vbCrLf
			Strsql += "From TblEmpleadosContratos " & vbCrLf
			Strsql += "INNER JOIN TblNetos ON TblEmpleadosContratos.StrEmpleado = TblNetos.StrEmpleado " & vbCrLf
			Strsql += "INNER JOIN TblEmpleados  ON TblEmpleados.StrIdEmpleado = TblEmpleadosContratos.StrEmpleado " & vbCrLf
			Strsql += "And TblEmpleados.IntcontratoActual = TblEmpleadosContratos.IntContrato " & vbCrLf
			Strsql += "WHERE TblNetos.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And TblNetos.IntAno = " & AgnoActual & vbCrLf
			Strsql += "AND TblNetos.IntPeriodo = " & PeriodoActual & vbCrLf
			If PbolSoloContratoActual Then
				Strsql += "AND TblNetos.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			End If
			Strsql += "And TblNetos.StrEmpleado in " & StrCondicion & vbCrLf

			'Validacion Happgi
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Catch ex As Exception

		End Try

	End Sub

	Public Sub CrearDeduccionesYpagosEmpleado(ByVal PbolSoloContratoActual As Boolean, ByVal StrCondicion As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim strsql As String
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
			'Elimina los pagos temporales
			strsql = "Delete TblLiquidacion" & vbCrLf
			strsql += "From TblLiquidacion" & vbCrLf
			strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
			strsql += "Where intEmpresa = " & EmpresaActual & vbCrLf
			strsql += "And intAno = " & AgnoActual & vbCrLf
			strsql += "And intPeriodo = " & PeriodoActual & vbCrLf
			If PbolSoloContratoActual Then
				strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
			End If
			strsql += "And intValor = 0" & vbCrLf
			strsql += "And intSaldo = 0" & vbCrLf
			strsql += "And intCuota = 0" & vbCrLf
			strsql += "And intAcu = 0" & vbCrLf
			strsql += "And intHoras = 0" & vbCrLf
			strsql += "And intDocumento = 0" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(strsql, 1, obj_variables_globales)

			strsql = "delete from tblpagosEmpleado" & vbCrLf
			strsql += "Where StrEmpleado in " & StrCondicion & vbCrLf

			Cl_Funciones.EjecutaInstruccion(strsql, 1, obj_variables_globales)

			'Crea los pagos temporales
			'Strsql = "INSERT INTO TblPagosEmpleado ( IntEmpresa,IntAno, IntPeriodo, intValor, StrEmpleado,IntContrato ) " & vbCrLf
			strsql = "SELECT TblLiquidacion.IntEmpresa" & vbCrLf
			strsql += ",TblLiquidacion.IntAno" & vbCrLf
			strsql += ",TblLiquidacion.IntPeriodo" & vbCrLf

			'****Se comenta proceso generado del commit 8385
			'If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDedVacacionesIBC", obj_variables_globales) = 1 And Cl_FuncionesBD.GetEmpresaCampoInteger("IntVacAnticipadas", obj_variables_globales) = 1 Then
			'	strsql += ",Sum(CASE When (TblLiquidacion.intValor = 0 And TblConceptosNom.StrIdConcepto ='" & Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoVacaciones", obj_variables_globales) &"') THEN TblLiquidacion.intAcu  ELSE TblLiquidacion.intValor END) AS SumaDeintValor" & vbCrLf
			'Else
			'	strsql += ",Sum(TblLiquidacion.intValor) AS SumaDeintValor" & vbCrLf
			'End If

			'749842	- se deja como se estaba llevando la informacion a lo neto
			strsql += ",Sum(TblLiquidacion.intValor) AS SumaDeintValor" & vbCrLf

			strsql += ",TblLiquidacion.StrEmpleado" & vbCrLf
			strsql += ",TblLiquidacion.IntContrato" & vbCrLf
			strsql += ",TblLiquidacion.IntNomina" & vbCrLf
			strsql += "FROM TblConceptosNom INNER JOIN TblLiquidacion ON TblConceptosNom.StridConcepto = TblLiquidacion.StrConcepto " & vbCrLf
			strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
			strsql += "WHERE TblLiquidacion.IntEmpresa = " & EmpresaActual & vbCrLf
			strsql += "And TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
			strsql += "And TblLiquidacion.IntPeriodo = " & PeriodoActual & vbCrLf
			If PbolSoloContratoActual Then
				strsql += "AND TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			End If
			strsql += "And TblLiquidacion.StrEmpleado in " & StrCondicion & vbCrLf
			strsql += "GROUP BY TblLiquidacion.IntEmpresa" & vbCrLf
			strsql += ",TblLiquidacion.IntAno" & vbCrLf
			strsql += ",TblLiquidacion.IntPeriodo" & vbCrLf
			strsql += ",TblLiquidacion.StrEmpleado" & vbCrLf
			strsql += ",TblLiquidacion.IntContrato" & vbCrLf
			strsql += ",TblConceptosNom.IntTipoConcepto " & vbCrLf
			strsql += ",TblLiquidacion.IntNomina" & vbCrLf
			strsql += "HAVING (((TblConceptosNom.IntTipoConcepto)=1));" & vbCrLf

			'Cl_Funciones.EjecutaInstruccion(Strsql1, 1)
			Cl_FuncionesBD.TblPagosEmpleadoInsertar(strsql, 0, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales)

			'Elimina las Deducciones temporales
			strsql = "delete from tbldeducciones" & vbCrLf
			strsql += "Where StrEmpleado in " & StrCondicion & vbCrLf
			Cl_Funciones.EjecutaInstruccion(strsql, 1, obj_variables_globales)

			'Crea las Deducciones temporales
			strsql = "INSERT INTO TblDeducciones (IntEmpresa, IntAno, IntPeriodo, intValor, StrEmpleado,IntContrato, IntNomina ) " & vbCrLf
			strsql += "SELECT TblLiquidacion.IntEmpresa" & vbCrLf
			strsql += ",TblLiquidacion.IntAno" & vbCrLf
			strsql += ",TblLiquidacion.IntPeriodo" & vbCrLf
			strsql += ",Sum(TblLiquidacion.intValor) AS SumaDeintValor" & vbCrLf
			strsql += ",TblLiquidacion.StrEmpleado" & vbCrLf
			strsql += ",TblLiquidacion.IntContrato" & vbCrLf
			strsql += ",TblLiquidacion.IntNomina" & vbCrLf
			strsql += "FROM TblConceptosNom "
			strsql += "INNER JOIN TblLiquidacion ON TblConceptosNom.StridConcepto = TblLiquidacion.StrConcepto " & vbCrLf
			strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
			strsql += "Where TblLiquidacion.IntEmpresa = " & EmpresaActual & vbCrLf
			strsql += "And TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
			strsql += "And TblLiquidacion.IntPeriodo = " & PeriodoActual & vbCrLf
			If PbolSoloContratoActual Then
				strsql += "AND TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			End If
			strsql += "And TblLiquidacion.StrEmpleado in " & StrCondicion & vbCrLf
			strsql += "GROUP BY TblLiquidacion.IntEmpresa"
			strsql += ",TblLiquidacion.IntAno"
			strsql += ",TblLiquidacion.IntPeriodo"
			strsql += ",TblLiquidacion.StrEmpleado"
			strsql += ",TblLiquidacion.IntContrato" & vbCrLf
			strsql += ",TblConceptosNom.IntTipoConcepto " & vbCrLf
			strsql += ",TblLiquidacion.IntNomina" & vbCrLf
			strsql += "HAVING TblConceptosNom.IntTipoConcepto=2" & vbCrLf

			Cl_Funciones.EjecutaInstruccion(strsql, 1, obj_variables_globales)
		Catch ex As Exception

		End Try
	End Sub

	''' <summary>
	''' Muestra una lista de empleados a los que no se les realizó algunas deducciones.
	''' </summary>
	''' <relation>Datos</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_FuncionesForms
	'''    Cl_Funciones
	''' </see></remarks>
	Private Sub EmpleadosNoDeducciones(ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim Strsql As String = String.Empty
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim MesActual As Integer = Cl_VariablesGlobales.MesActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			MesActual = obj_variables_globales.MesActual
		End If
		Dim StrCondicion As String = Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)

		Strsql = "SELECT TblLiquidacion.strEmpleado as Empleado, TblEmpleados.StrNombre as Nombre, TblLiquidacion.StrConcepto as Concepto, TblConceptosNom.StrDescripcion as Descripcion,TblLiquidacion.IntDocumento as Documento, TblLiquidacion.IntCuota as Cuota " & vbCrLf
		Strsql += "FROM TblEmpleados INNER JOIN "
		Strsql += "(TblLiquidacion INNER JOIN TblConceptosNom on "
		Strsql += "(TblConceptosNom.StrIdConcepto=TblLiquidacion.StrConcepto)) on "
		Strsql += "(TblLiquidacion.strEmpleado=TblEmpleados.StrIdEmpleado) " & vbCrLf
		Strsql += "WHERE TblLiquidacion.IntEmpresa=" & EmpresaActual & vbCrLf
		Strsql += "and TblLiquidacion.IntAno=" & AgnoActual & vbCrLf
		Strsql += "and TblLiquidacion.IntPeriodo=" & PeriodoActual & vbCrLf
		Strsql += "and TblLiquidacion.IntValor='0' " & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "and TblConceptosNom.IntTipoConcepto='2' " & vbCrLf
		Strsql += "Order By TblEmpleados.StrSucursal, TblEmpleados.StrCCosto, TblEmpleados.StrSubccosto, TblEmpleados.StrNombre" & vbCrLf

		Dim Msg As String
		Msg = "A los siguientes empleados no se les realizó algunas deducciones. " & vbCrLf
		Msg = Msg & vbCrLf

		Try
			If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, Msg, True, obj_variables_globales) = False Then
				Cl_Funciones.PararBarraProgreso()
			End If
		Catch ex As Exception
			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

	End Sub
	''' <summary>
	''' Suma valores de un DataTable
	''' </summary>
	''' <param name="dt">DataTable</param>
	''' <relation>Utilidades</relation>
	''' <returns>Valor</returns>
	''' <remarks></remarks>
	Private Function sumarValores(ByVal dt As DataTable) As Double
		Dim valor As Double = 0
		Dim cantidadFilas As Integer = dt.Rows.Count - 1

		Try
			For index As Integer = 0 To cantidadFilas
				valor = valor + dt.Rows(index).Item("intValor")
			Next
		Catch ex As Exception

		End Try

		Return valor
	End Function

	''' <summary>
	''' Valida las liquidaciones con valires negativos y realiza los ajustes.
	''' </summary>
	''' <realtion>Datos</realtion>
	''' <remarks></remarks>
	Private Sub ValidarSaldoNegativo(ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim prioridad As Integer = 0
		Dim documento As Integer = 0
		Dim prestamo As Integer = 0
		Dim saldoAnterior As Integer = 0
		Dim saldoActual As Integer = 0
		Dim cuota As Integer = 0
		Dim neto As Integer = 0
		Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
		Dim Cmd1 As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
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
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			Cmd1 = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If

		Dim Lector As DataTable = New DataTable
		Dim Lector2 As DataTable = New DataTable
		Dim J As Integer = 0
		Dim i As Integer = 0
		Dim Strsql As String = ""

		Dim StrCondicion As String = Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrEmpleado", obj_variables_globales)
		' Query que obtiene los empleados con liquidación negativa.
		Strsql = "SELECT StrEmpleado as Empleados" & vbCrLf
		Strsql += ",IntValorPagos as Netopago" & vbCrLf
		Strsql += ",IntNomina as Nomina" & vbCrLf
		Strsql += "FROM TblNetos" & vbCrLf
		Strsql += "WHERE IntEmpresa=" & EmpresaActual & vbCrLf
		Strsql += "And IntAno=" & AgnoActual & vbCrLf
		Strsql += "AND IntPeriodo=" & PeriodoActual & vbCrLf
		Strsql += StrCondicion
		Strsql += "AND intvalornetos<0" & vbCrLf

		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1", True, obj_variables_globales).Tables("TB1")

		If Lector.Rows.Count > 0 Then
			For i = 0 To Lector.Rows.Count - 1
				neto = Lector.Rows(i)("Netopago")
				'Query que obtine los liquidación del empleado que se le va a pagar.
				Strsql = ""
				Strsql = "SELECT tblliquidacion.strempleado as Empleados,tblliquidacion.StrConcepto,TblConceptosNom.IntPrioridad " & vbCrLf
				Strsql += ",tblliquidacion.IntSaldoAnt as SaldoAnterior, tblliquidacion.IntSaldo as SaldoActaul" & vbCrLf
				Strsql += ",tblliquidacion.IntDocumento,TblSaldosNom.IntIngresos" & vbCrLf
				Strsql += ",case when tblliquidacion.IntCuota > 0 then tblliquidacion.IntCuota else tblliquidacion.Intvalor end as IntSalidas" & vbCrLf
				Strsql += "FROM TblLiquidacion " & vbCrLf
				Strsql += "LEFT JOIN TblConceptosNom on tblliquidacion.StrConcepto=TblConceptosNom.StrIdConcepto " & vbCrLf
				Strsql += "LEFT JOIN TblSaldosNom on tblliquidacion.StrConcepto=TblSaldosNom.StrConcepto AND tblliquidacion.StrEmpleado=TblSaldosNom.StrEmpleado AND tblliquidacion.IntEmpresa=TblSaldosNom.IntEmpresa AND tblliquidacion.IntAno=TblSaldosNom.IntAno AND tblliquidacion.IntPeriodo=TblSaldosNom.IntPeriodo " & vbCrLf
				Strsql += "WHERE tblliquidacion.StrEmpleado='" & Lector.Rows(i)("Empleados") & "'" & vbCrLf
				Strsql += "AND TblLiquidacion.IntNomina = " & Lector.Rows(i)("Nomina") & vbCrLf
				Strsql += "AND TblLiquidacion.IntEmpresa=" & EmpresaActual & vbCrLf
				Strsql += "AND TblLiquidacion.IntAno=" & AgnoActual & vbCrLf
				Strsql += "AND TblLiquidacion.IntPeriodo=" & PeriodoActual & vbCrLf
				Strsql += "AND TblConceptosNom.IntTipoConcepto=2" & vbCrLf
				Strsql += "ORDER BY IntPrioridad" & vbCrLf

				Lector2 = Cmd1.SelectSqlDataSet(Strsql, "TB2", True, obj_variables_globales).Tables("TB2")
				If Lector2.Rows.Count > 0 Then
					For J = 0 To Lector2.Rows.Count - 1
						prioridad = Lector2.Rows(J)("IntPrioridad")
						documento = Lector2.Rows(J)("IntDocumento")
						Try
							prestamo = Lector2.Rows(J)("IntIngresos")
						Catch ex As Exception
							prestamo = 0
						End Try
						saldoAnterior = Lector2.Rows(J)("SaldoAnterior")
						saldoActual = Lector2.Rows(J)("SaldoActaul")
						cuota = Lector2.Rows(J)("IntSalidas")
						neto = neto - cuota

						If neto < 0 Then

							neto = neto + cuota

							If prestamo.Equals(0) And saldoAnterior.Equals(0) And saldoActual.Equals(0) Then

								Strsql = "UPDATE TblLiquidacion " & vbCrLf
								Strsql += "SET TblLiquidacion.IntSaldo=" & prestamo & ", TblLiquidacion.intValor=0, TblLiquidacion.intCuota=" & cuota & vbCrLf
								Strsql += "FROM TblLiquidacion INNER JOIN TblConceptosNom on TblLiquidacion.StrConcepto=TblConceptosNom.StrIdConcepto " & vbCrLf
								Strsql += "WHERE TblLiquidacion.IntEmpresa=" & EmpresaActual & vbCrLf
								Strsql += "AND TblLiquidacion.IntAno=" & AgnoActual & vbCrLf
								Strsql += "AND TblLiquidacion.IntPeriodo=" & PeriodoActual & vbCrLf
								Strsql += "AND TblLiquidacion.IntDocumento=" & documento & vbCrLf
								Strsql += "AND TblLiquidacion.StrEmpleado ='" & Lector2.Rows(J)("Empleados") & "'" & vbCrLf
								Strsql += "AND TblConceptosNom.IntTipoConcepto='2'" & vbCrLf
								Strsql += "AND TblConceptosNom.IntPrioridad=" & prioridad
								Strsql += "AND TblLiquidacion.StrConcepto ='" & Lector2.Rows(J)("StrConcepto") & "'" & vbCrLf

								Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

							Else


								Strsql = "UPDATE TblLiquidacion " & vbCrLf
								Strsql += "SET TblLiquidacion.IntSaldo=" & saldoAnterior & ", TblLiquidacion.intValor=0" & vbCrLf
								Strsql += "FROM TblLiquidacion INNER JOIN TblConceptosNom on TblLiquidacion.StrConcepto=TblConceptosNom.StrIdConcepto " & vbCrLf
								Strsql += "WHERE TblLiquidacion.IntEmpresa=" & EmpresaActual & vbCrLf
								Strsql += "AND TblLiquidacion.IntAno=" & AgnoActual & vbCrLf
								Strsql += "AND TblLiquidacion.IntPeriodo=" & PeriodoActual & vbCrLf
								Strsql += "AND TblLiquidacion.IntDocumento=" & documento & vbCrLf
								Strsql += "AND TblLiquidacion.StrEmpleado ='" & Lector2.Rows(J)("Empleados") & "'" & vbCrLf
								Strsql += "AND TblConceptosNom.IntTipoConcepto='2'" & vbCrLf
								Strsql += "AND TblConceptosNom.IntPrioridad=" & prioridad
								Strsql += "AND TblLiquidacion.StrConcepto ='" & Lector2.Rows(J)("StrConcepto") & "'" & vbCrLf

								Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)



							End If
						End If
					Next
				End If
			Next
		End If
	End Sub

	Private Sub GeneraSaldos(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String
		Dim IntRes As Single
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
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If

		Dim StrCondicion As String
		StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblLiquidacion.StrSucursal", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblLiquidacion.StrCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblLiquidacion.StrSubCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)
		IntRes = PeriodoActual Mod 2

		If IntRes > 0 Then
			Strsql = "DELETE TblLiquidacion"
			Strsql += "FROM TblConceptosNom INNER JOIN TblLiquidacion ON TblConceptosNom.StrIdConcepto = TblLiquidacion.StrConcepto"
			Strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
			Strsql += "WHERE TblLiquidacion.IntEmpresa = " & EmpresaActual
			Strsql += "And TblLiquidacion.IntAno = " & AgnoActual
			Strsql += "AND TblLiquidacion.IntPeriodo = " & PeriodoActual
			Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
			Strsql += StrCondicion
			Strsql += "AND TblConceptosNom.IntPeriodicidad=1"
			Strsql += "AND TblLiquidacion.IntSaldo=0"

		End If

		Strsql = "DELETE TblLiquidacion" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblEmpleadosContratos  ON TblEmpleados.StridEmpleado = TblEmpleadosContratos.StrEmpleado and TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato" & vbCrLf
		Strsql += "Where TblLiquidacion.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
		Strsql += "AND TblLiquidacion.IntPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += "And TblEmpleadosContratos.IntEstado = 0" & vbCrLf
		Strsql += "And TblEmpleados.IntEstado = 0" & vbCrLf
		Strsql += "And TblLiquidacion.intOrigen <> 4" & vbCrLf
		Strsql += "And datFecRetiro < '" & FechaInicial & "'"

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		Strsql = "Update TblSaldosNom" & vbCrLf
		Strsql += "SET TblSaldosNom.InTSalidas = TblLiquidacion.IntValor" & vbCrLf
		Strsql += "From TblSaldosNom" & vbCrLf
		Strsql += "INNER JOIN  TblConceptosNom ON TblSaldosNom.StrConcepto = TblConceptosNom.StridConcepto" & vbCrLf
		Strsql += "INNER JOIN TblLiquidacion ON TblSaldosNom.StrConcepto = TblLiquidacion.StrConcepto AND TblSaldosNom.StrEmpleado = TblLiquidacion.StrEmpleado " & vbCrLf
		Strsql += "AND TblSaldosNom.IntEmpresa = TblLiquidacion.IntEmpresa" & vbCrLf
		Strsql += "AND TblSaldosNom.IntAno = TblLiquidacion.IntAno" & vbCrLf
		Strsql += "AND TblSaldosNom.IntPeriodo = TblLiquidacion.IntPeriodo" & vbCrLf
		Strsql += "AND TblSaldosNom.IntDocumento = TblLiquidacion.IntDocumento" & vbCrLf
		Strsql += "WHERE TblLiquidacion.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
		Strsql += "AND TblLiquidacion.IntPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblConceptosNom.IntCtaCte=1 " & vbCrLf
		Strsql += StrCondicion
		'Strsql = Strsql & " AND TblConceptosNom.IntGenDeduccion=1"
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "StrSucursal", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "StrCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "StrSubCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrEmpleado", obj_variables_globales)

		Strsql = " UPDATE TblSaldosNom SET TblSaldosNom.IntSaldoActual = [TblSaldosNom].[IntSaldoAnterior]+[TblSaldosNom].[IntIngresos]-[TblSaldosNom].[IntSalidas]" & vbCrLf
		Strsql += "From TblSaldosNom" & vbCrLf
		Strsql += "Inner Join TblEmpleados on  TblSaldosNom.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN  TblConceptosNom ON TblSaldosNom.StrConcepto = TblConceptosNom.StridConcepto" & vbCrLf
		Strsql += "WHERE TblSaldosNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblSaldosNom.IntAno = " & AgnoActual & vbCrLf
		Strsql += "AND TblSaldosNom.IntPeriodo=" & PeriodoActual & vbCrLf
		Strsql += "And TblConceptosNom.IntCtaCte=1 " & vbCrLf
		Strsql += StrCondicion & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


	End Sub


	Private Sub Liquidacion6(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
		End If
		' Borra las novedades ya liquidadas tipo 6
		Dim Strsql As String
		Dim StrCondicion As String
		StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblLiquidacion.StrSucursal", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblLiquidacion.StrCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblLiquidacion.StrSubCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)


		Strsql = "DELETE TblLiquidacion" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "inner join  TblEmpleados on TblLiquidacion.StrEmpleado = tblEmpleados.strIdEmpleado" & vbCrLf
		Strsql += "Where intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And intAno = " & AgnoActual & vbCrLf
		Strsql += "AND intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "And StrConcepto in (Select StrIdConcepto From TblConceptosNom Where intFormaLiquida = 6)"

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		' elimina los datos temporales
		Strsql = "DELETE  FROM TmpTemporal"
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'Saca El valor de la sumatoria de conceptos para mirar la base

		Strsql = "INSERT INTO TmpTemporal ( IntAno, intPeriodo, StrEmpleado, StrConcepto, intValor,IntHorasDia )" & vbCrLf
		Strsql += "SELECT TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, Sum(TblLiquidacion.intValor) AS SumaDeintValor,TblEmpleados.IntHorasDia" & vbCrLf
		'Strsql += "FROM TblEmpleados INNER JOIN ((TblCalendarioNom INNER JOIN (TblConceptosNom INNER JOIN TblLiquidacion ON TblConceptosNom.StrIdConcepto = TblLiquidacion.StrConcepto) ON (TblCalendarioNom.IntPeriodo = TblLiquidacion.IntPeriodo) AND (TblCalendarioNom.IntAno = TblLiquidacion.IntAno)) INNER JOIN (TblLiqConceptos INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StrIdConcepto) ON TblConceptosNom.StrIdConcepto = TblLiqConceptos.StrConceptoLiq) ON TblEmpleados.StrIdEmpleado = TblLiquidacion.StrEmpleado" & vbCrLf
		Strsql += "FROM TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON  TblLiquidacion.StrEmpleado  = TblEmpleados.StrIdEmpleado" & vbCrLf
		'Strsql += "INNER JOIN TblCalendarioNom ON  TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa And TblLiquidacion.IntAno = TblCalendarioNom.IntAno And TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo "
		Strsql += "INNER JOIN TblConceptosNom  ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto " & vbCrLf
		Strsql += "INNER JOIN TblLiqConceptos ON  TblLiqConceptos.StrConceptoLiq = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StrIdConcepto" & vbCrLf

		Strsql += "Where TblLiquidacion.intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And TblLiquidacion.IntPeriodo = " & PeriodoActual & vbCrLf
		Strsql += StrCondicion
		Strsql += "And TblConceptos_1.intFormaLiquida = 6" & vbCrLf
		Strsql += "And TblEmpleados.intSalarioIntegral = 0" & vbCrLf
		Strsql += "GROUP BY TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, TblConceptos_1.intFormaLiquida,TblEmpleados.IntHorasDia" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Strsql = "INSERT INTO TmpTemporal ( IntAno, intPeriodo, StrEmpleado, StrConcepto, intValor,IntHorasDia )" & vbCrLf
		Strsql += "SELECT TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, Sum(TblLiquidacion.intValor) * .7 AS SumaDeintValor,TblEmpleados.IntHorasDia" & vbCrLf
		Strsql += "FROM TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON  TblLiquidacion.StrEmpleado  = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom  ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto " & vbCrLf
		Strsql += "INNER JOIN TblLiqConceptos ON  TblLiqConceptos.StrConceptoLiq = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StrIdConcepto" & vbCrLf

		Strsql += "Where TblLiquidacion.intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And TblLiquidacion.IntPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblConceptos_1.intFormaLiquida = 6" & vbCrLf
		Strsql += "And TblEmpleados.intSalarioIntegral = 1" & vbCrLf
		Strsql += StrCondicion
		Strsql += "GROUP BY TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, TblConceptos_1.intFormaLiquida,TblEmpleados.IntHorasDia" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)



		'Calcula el valor para los conceptos tipo 6 y los lleva a las Liquidacion
		Strsql = " INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TmpTemporal.IntAno, TmpTemporal.IntPeriodo, TmpTemporal.StrEmpleado,TblEmpleados.IntContratoActual, TmpTemporal.StrConcepto, [IntRecargo]*[TmpTemporal].[intvalor] AS Expr1, TblEmpleados.StrSucursal, TblEmpleados.StrCCosto, TblEmpleados.StrSubCCosto,TmpTemporal.Intvalor" & vbCrLf
		Strsql += "FROM TmpTemporal" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TblEmpleados.StrIdEmpleado = TmpTemporal.StrEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblConceptosNom.StrIdConcepto = TmpTemporal.StrConcepto" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom ON TblCalendarioNom.IntPeriodo = TmpTemporal.IntPeriodo AND TblCalendarioNom.IntAno = TmpTemporal.IntAno" & vbCrLf
		Strsql += "AND TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf

		Strsql += "WHERE TblConceptosNom.intFormaLiquida=6" & vbCrLf
		Strsql += "And TmpTemporal.intValor/TblCalendarioNom.inthoras*(30 * TblEmpleados.IntHorasDia)>TblConceptosNom.intbase" & vbCrLf
		Strsql += "AND TblConceptosNom.IntLiquidaPorEmpleado=0" & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'Calcula el valor para los conceptos tipo 6 y los lleva a las Liquidacion por Empleado




		Strsql = "INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TmpTemporal.IntAno, TmpTemporal.IntPeriodo, TmpTemporal.StrEmpleado, TblEmpleados.IntContratoActual,TmpTemporal.StrConcepto, [IntRecargo]*[TmpTemporal].[intvalor] AS Expr1, TblEmpleados.StrSucursal, TblEmpleados.StrCCosto, TblEmpleados.StrSubCCosto,TmpTemporal.intvalor" & vbCrLf
		'Strsql += "FROM (TblEmpleados INNER JOIN (TblConceptosNom INNER JOIN (TblCalendarioNom INNER JOIN TmpTemporal ON (TblCalendarioNom.IntAno = TmpTemporal.IntAno) AND (TblCalendarioNom.IntPeriodo = TmpTemporal.IntPeriodo)) ON TblConceptosNom.StrIdConcepto = TmpTemporal.StrConcepto) ON TblEmpleados.StrIdEmpleado = TmpTemporal.StrEmpleado) INNER JOIN TblConceptoEmpleado ON (TblEmpleados.StrIdEmpleado = TblConceptoEmpleado.StrEmpleado) AND (TblConceptosNom.StrIdConcepto = TblConceptoEmpleado.StrConcepto)" & vbCrLf
		Strsql += "FROM TmpTemporal " & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TmpTemporal.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom ON TmpTemporal.IntAno = TblCalendarioNom.IntAno AND TmpTemporal.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += "AND TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "INNER JOIN TblEmpleados   ON TmpTemporal.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblConceptoEmpleado ON TblEmpleados.StrIdEmpleado = TblConceptoEmpleado.StrEmpleado AND TblConceptosNom.StrIdConcepto = TblConceptoEmpleado.StrConcepto" & vbCrLf

		Strsql += "WHERE TblConceptosNom.intFormaLiquida=6" & vbCrLf
		Strsql += "AND [TmpTemporal].[intValor]/[TblCalendarioNom].[inthoras]*(30 * TblEmpleados.IntHorasDia)>[TblConceptosNom].[intbase] " & vbCrLf
		Strsql += "AND TblConceptosNom.IntLiquidaPorEmpleado=1" & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf


		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)




	End Sub



	Private Sub Liquidacion16(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, ByVal PEsPago As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		'Calcula el valor para las novedades tipo 16

		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim PeriodosAno1 As Short = Cl_VariablesGlobales.PeriodosAno1
		Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
		Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
		Dim GIntDiasCalendario As Short = Cl_VariablesGlobalesNomina.GIntDiasCalendario
		Dim GintSalarioMinimo As Double = Cl_VariablesGlobalesNomina.GintSalarioMinimo
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
			GintSalarioMinimo = obj_variables_globales.GintSalarioMinimo
		End If

		Dim Strsql0 As String
		Dim Strsql1 As String
		Dim Strsql2 As String
		Dim Strsql3 As String
		Dim StrCondicion As String
		Dim StrCondicion1 As String
		Dim StrCondicion2 As String
		Dim StrCondicion3 As String






		StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblLiquidacion.StrSucursal", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblLiquidacion.StrCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblLiquidacion.StrSubCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)

		StrCondicion1 = StrCondicion & "And TblConceptosNom.intValorBase = 0" & vbCrLf
		StrCondicion2 = StrCondicion & "And TblConceptosNom.intValorBase = 1" & vbCrLf
		StrCondicion3 = StrCondicion & "And TblConceptosNom.intValorBase = 2" & vbCrLf



		Strsql1 = "UPDATE TblLiquidacion" & vbCrLf
		Strsql1 += "SET TblLiquidacion.intValor = TblConceptosNom.intrecargo* TblLiquidacion.inthoras*(TblEmpleadosContratos.intsalariohora) " & vbCrLf


		Strsql2 = "UPDATE TblLiquidacion" & vbCrLf
		Strsql2 += "SET TblLiquidacion.intValor = TblConceptosNom.intrecargo* TblLiquidacion.inthoras*(TblAcumulado.intValor4 / (30 * TblEmpleados.IntHorasDia)) " & vbCrLf

		Strsql3 = "UPDATE TblLiquidacion" & vbCrLf
		Strsql3 += "SET TblLiquidacion.intValor = TblConceptosNom.intrecargo* TblLiquidacion.inthoras*(TblIncapacidades.intBase / (30 * TblEmpleados.IntHorasDia)) " & vbCrLf



		Strsql0 = "From TblLiquidacion " & vbCrLf
		Strsql0 += "INNER JOIN TblEmpleados ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql0 += "INNER JOIN TblEmpleadosContratos  ON TblEmpleados.StrIdEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato " & vbCrLf
		Strsql0 += "lEFT JOIN TblAcumulado ON TblEmpleados.StrIdEmpleado = TblAcumulado.StrEmpleado  " & vbCrLf
		Strsql0 += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StridConcepto " & vbCrLf
		Strsql0 += "INNER JOIN TblCalendarioNom ON TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa AND TblLiquidacion.IntAno = TblCalendarioNom.IntAno AND TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql0 += "Left JOIN TblIncapacidades ON TblLiquidacion.StrEmpleado = TblIncapacidades.StrEmpleado AND TblLiquidacion.IntDocumento = TblIncapacidades.StrDocumento" & vbCrLf
		Strsql0 += "WHERE TblConceptosNom.intFormaLiquida=16 " & vbCrLf
		Strsql0 += "AND TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql0 += "AND TblCalendarioNom.IntAno = " & AgnoActual & vbCrLf
		Strsql0 += "AND TblCalendarioNom.intperiodo =" & PeriodoActual & vbCrLf
		Strsql0 += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql0 += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql0 += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf

		Strsql1 += Strsql0 & StrCondicion1
		Strsql2 += Strsql0 & StrCondicion2
		Strsql3 += Strsql0 & StrCondicion3

		Dim Horas_Mes As Double = 30 * (Cl_FuncionesBD.GetCalendarioNomCampoDouble(AgnoActual, PeriodoActual, "Inthoras", obj_variables_globales) / GIntDiasCalendario)

		If PEsPago Then
			Strsql1 += "And  (TblConceptosNom.intrecargo) * TblEmpleadosContratos.intsalariohora >=" & GintSalarioMinimo / Horas_Mes
			Strsql2 += "And  (TblConceptosNom.intrecargo) * (TblAcumulado.intValor4 / (30 * TblEmpleados.IntHorasDia)) >=" & GintSalarioMinimo / Horas_Mes
			Strsql3 += "And  (TblConceptosNom.intrecargo) * (TblIncapacidades.intBase / (30 * TblEmpleados.IntHorasDia)) >=" & GintSalarioMinimo / Horas_Mes
		Else
			Strsql1 += "And  (1 - TblConceptosNom.intrecargo) * TblEmpleadosContratos.intsalariohora >=" & GintSalarioMinimo / Horas_Mes
			Strsql2 += "And  (1 - TblConceptosNom.intrecargo) * (TblAcumulado.intValor4 / (30 * TblEmpleados.IntHorasDia)) >=" & GintSalarioMinimo / Horas_Mes
			Strsql3 += "And  (1 - TblConceptosNom.intrecargo) * (TblIncapacidades.intBase / (30 * TblEmpleados.IntHorasDia)) >=" & GintSalarioMinimo / Horas_Mes
		End If



		Cl_Funciones.EjecutaInstruccion(Strsql1, 1, obj_variables_globales)
		Cl_Funciones.EjecutaInstruccion(Strsql2, 1, obj_variables_globales)
		Cl_Funciones.EjecutaInstruccion(Strsql3, 1, obj_variables_globales)


		Strsql1 = "UPDATE TblLiquidacion" & vbCrLf
		Strsql2 = "UPDATE TblLiquidacion" & vbCrLf
		Strsql3 = "UPDATE TblLiquidacion" & vbCrLf
		If PEsPago Then
			Strsql1 += "SET TblLiquidacion.intValor = TblLiquidacion.inthoras * " & GintSalarioMinimo / Horas_Mes & vbCrLf
			Strsql2 += "SET TblLiquidacion.intValor = TblLiquidacion.inthoras * " & GintSalarioMinimo / Horas_Mes & vbCrLf
			Strsql3 += "SET TblLiquidacion.intValor = TblLiquidacion.inthoras * " & GintSalarioMinimo / Horas_Mes & vbCrLf

			'Strsql1 += "SET TblLiquidacion.intValor = TblLiquidacion.inthoras * (TblConceptosNom.intrecargo * TblEmpleadosContratos.intsalariohora) "
			'Strsql2 += "SET TblLiquidacion.intValor = TblLiquidacion.inthoras * (TblConceptosNom.intrecargo * (TblAcumulado.intValor4 / 240)) "



			StrCondicion1 += "And TblConceptosNom.intTipoConcepto = 1" & vbCrLf
			StrCondicion2 += "And TblConceptosNom.intTipoConcepto = 1" & vbCrLf
			StrCondicion3 += "And TblConceptosNom.intTipoConcepto = 1" & vbCrLf
		Else
			Strsql1 += "SET TblLiquidacion.intValor = TblLiquidacion.inthoras * ((TblConceptosNom.intrecargo * TblEmpleadosContratos.intsalariohora) - ((" & GintSalarioMinimo / Horas_Mes & ") - (TblEmpleadosContratos.intsalariohora - (TblConceptosNom.intrecargo  * TblEmpleadosContratos.intsalariohora))))"
			Strsql2 += "SET TblLiquidacion.intValor = TblLiquidacion.inthoras * ((TblConceptosNom.intrecargo * (TblAcumulado.intValor4 / (30 * TblEmpleados.IntHorasDia))) - ((" & GintSalarioMinimo / Horas_Mes & ") - ((TblAcumulado.intValor4 / (30 * TblEmpleados.IntHorasDia)) - (TblConceptosNom.intrecargo  * (TblAcumulado.intValor4 / (30 * TblEmpleados.IntHorasDia))))))"
			Strsql3 += "SET TblLiquidacion.intValor = TblLiquidacion.inthoras * ((TblConceptosNom.intrecargo * (TblIncapacidades.IntBase / (30 * TblEmpleados.IntHorasDia))) - ((" & GintSalarioMinimo / Horas_Mes & ") - ((TblIncapacidades.IntBase / (30 * TblEmpleados.IntHorasDia)) - (TblConceptosNom.intrecargo  * (TblIncapacidades.IntBase / (30 * TblEmpleados.IntHorasDia))))))"
			StrCondicion1 += "And TblConceptosNom.intTipoConcepto = 2" & vbCrLf
			StrCondicion2 += "And TblConceptosNom.intTipoConcepto = 2" & vbCrLf
			StrCondicion3 += "And TblConceptosNom.intTipoConcepto = 2" & vbCrLf
		End If









		Strsql1 += Strsql0 & StrCondicion1
		Strsql2 += Strsql0 & StrCondicion2
		Strsql3 += Strsql0 & StrCondicion3

		If PEsPago Then
			Strsql1 += "And  (TblConceptosNom.intrecargo) * TblEmpleadosContratos.intsalariohora <" & GintSalarioMinimo / Horas_Mes & vbCrLf
			Strsql2 += "And  (TblConceptosNom.intrecargo) * (TblAcumulado.intValor4 / (30 * TblEmpleados.IntHorasDia)) <" & GintSalarioMinimo / Horas_Mes & vbCrLf
			Strsql3 += "And  (TblConceptosNom.intrecargo) * (TblIncapacidades.intBase / (30 * TblEmpleados.IntHorasDia)) <" & GintSalarioMinimo / Horas_Mes & vbCrLf

		Else
			Strsql1 += "And  (1 - TblConceptosNom.intrecargo) * TblEmpleadosContratos.intsalariohora <" & GintSalarioMinimo / Horas_Mes & vbCrLf
			Strsql2 += "And  (1 - TblConceptosNom.intrecargo) * (TblAcumulado.intValor4 / (30 * TblEmpleados.IntHorasDia)) <" & GintSalarioMinimo / Horas_Mes & vbCrLf
			Strsql3 += "And  (1 - TblConceptosNom.intrecargo) * (TblIncapacidades.intBase / (30 * TblEmpleados.IntHorasDia)) <" & GintSalarioMinimo / Horas_Mes & vbCrLf

		End If




		Cl_Funciones.EjecutaInstruccion(Strsql1, 1, obj_variables_globales)
		Cl_Funciones.EjecutaInstruccion(Strsql2, 1, obj_variables_globales)
		Cl_Funciones.EjecutaInstruccion(Strsql3, 1, obj_variables_globales)


		Strsql1 = "UPDATE TblLiquidacion" & vbCrLf
		Strsql1 += "SET TblLiquidacion.intValor = 0 " & vbCrLf
		Strsql1 += "From TblLiquidacion " & vbCrLf
		Strsql1 += "INNER JOIN TblEmpleados ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql1 += "INNER JOIN TblEmpleadosContratos  ON TblEmpleados.StrIdEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato " & vbCrLf
		Strsql1 += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StridConcepto " & vbCrLf
		Strsql1 += "WHERE TblConceptosNom.intFormaLiquida=16 " & vbCrLf
		Strsql1 += "AND TblLiquidacion.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql1 += "AND TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
		Strsql1 += "AND TblLiquidacion.intperiodo =" & PeriodoActual & vbCrLf
		Strsql1 += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql1 += "And TblLiquidacion.intValor < 0" & vbCrLf
		Strsql1 += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql1 += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf
		Strsql1 += StrCondicion
		Cl_Funciones.EjecutaInstruccion(Strsql1, 1, obj_variables_globales)


		Strsql1 = "UPDATE TblLiquidacion" & vbCrLf
		Strsql1 += "SET TblLiquidacion.intAcu = TblLiquidacion.intValor " & vbCrLf
		Strsql1 += "From TblLiquidacion " & vbCrLf
		Strsql1 += "INNER JOIN TblEmpleados ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql1 += "INNER JOIN TblEmpleadosContratos  ON TblEmpleados.StrIdEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato " & vbCrLf
		Strsql1 += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StridConcepto " & vbCrLf
		Strsql1 += "WHERE TblConceptosNom.intFormaLiquida=16 " & vbCrLf
		Strsql1 += "AND TblLiquidacion.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql1 += "AND TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
		Strsql1 += "AND TblLiquidacion.intperiodo =" & PeriodoActual & vbCrLf
		Strsql1 += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql1 += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql1 += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf
		Strsql1 += StrCondicion
		Cl_Funciones.EjecutaInstruccion(Strsql1, 1, obj_variables_globales)


	End Sub
	''' <summary>
	''' porcentaje a las horas de novedad
	''' </summary>
	''' <param name="CboSucursal"></param>
	''' <param name="CboCCosto"></param>
	''' <param name="CboSubCCosto1"></param>
	''' <param name="CboEmpleado"></param>
	Private Sub Liquidacion7(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		'Calcula el valor para las novedades tipo 7
		Dim Strsql0 As String
		Dim Strsql1 As String
		Dim Strsql2 As String
		Dim Strsql3 As String
		Dim StrCondicion As String
		Dim StrCondicion1 As String
		Dim StrCondicion2 As String
		Dim StrCondicion3 As String

		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
		End If

		StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblLiquidacion.StrSucursal", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblLiquidacion.StrCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblLiquidacion.StrSubCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)

		StrCondicion1 = StrCondicion & "And TblConceptosNom.intValorBase = 0" & vbCrLf
		StrCondicion2 = StrCondicion & "And TblConceptosNom.intValorBase = 1" & vbCrLf
		StrCondicion3 = StrCondicion & "And TblConceptosNom.intValorBase = 2" & vbCrLf


		Strsql1 = "UPDATE TblLiquidacion" & vbCrLf
		Strsql1 += "SET TblLiquidacion.intValor = (TblConceptosNom.intrecargo)* TblLiquidacion.inthoras* round((TblEmpleadosContratos.IntSalarioActual/CONVERT(decimal(19,12), (TblEmpleados.IntHorasDia*30))),9) " & vbCrLf
		Strsql1 += ",IntAcu = 0"
		Strsql1 += ",IntBase = 0"
		'Strsql1 += ",TblLiquidacion.intAcu = (TblConceptosNom.intrecargo)* TblLiquidacion.inthoras*(TblEmpleadosContratos.intsalariohora) " & vbCrLf

		Strsql2 = "UPDATE TblLiquidacion" & vbCrLf
		Strsql2 += "SET TblLiquidacion.intValor = (TblConceptosNom.intrecargo)* TblLiquidacion.inthoras*(isnull(TblAcumulado.intValor4,0) / (TblEmpleados.IntHorasDia*30)) " & vbCrLf
		Strsql2 += ",IntAcu = 0"
		Strsql2 += ",IntBase = isnull(TblAcumulado.intValor4,0)" & vbCrLf
		'Strsql2 += ",TblLiquidacion.intAcu = (TblConceptosNom.intrecargo)* TblLiquidacion.inthoras*(TblAcumulado.intValor4 / 240) " & vbCrLf

		Strsql3 = "UPDATE TblLiquidacion" & vbCrLf
		Strsql3 += "SET TblLiquidacion.intValor = (TblConceptosNom.intrecargo)* TblLiquidacion.inthoras*(isnull(TblLiquidacion.IntAcu, 0) / (TblEmpleados.IntHorasDia*30)) " & vbCrLf
		Strsql3 += ",IntAcu =  (TblConceptosNom.intrecargo)* TblLiquidacion.inthoras*(isnull(TblLiquidacion.IntAcu, 0) / (TblEmpleados.IntHorasDia*30)) " & vbCrLf

		Strsql0 = "From TblLiquidacion " & vbCrLf
		Strsql0 += "INNER JOIN TblEmpleados On TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql0 += "INNER JOIN TblEmpleadosContratos  On TblEmpleados.StrIdEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato " & vbCrLf
		Strsql0 += "lEFT JOIN TblAcumulado On TblEmpleados.StrIdEmpleado = TblAcumulado.StrEmpleado  " & vbCrLf
		Strsql0 += "INNER JOIN TblConceptosNom On TblLiquidacion.StrConcepto = TblConceptosNom.StridConcepto " & vbCrLf
		Strsql0 += "INNER JOIN TblCalendarioNom On TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa And TblLiquidacion.IntAno = TblCalendarioNom.IntAno And TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo " & vbCrLf
		Strsql0 += "WHERE TblConceptosNom.intFormaLiquida=7 " & vbCrLf
		Strsql0 += "And TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql0 += "And TblCalendarioNom.IntAno = " & AgnoActual & vbCrLf
		Strsql0 += "And TblCalendarioNom.intperiodo =" & PeriodoActual & vbCrLf
		Strsql0 += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql0 += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql0 += "Or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf

		Strsql1 += Strsql0 & StrCondicion1
		Strsql2 += Strsql0 & StrCondicion2
		Strsql3 += Strsql0 & StrCondicion3



		Cl_Funciones.EjecutaInstruccion(Strsql1, 1, obj_variables_globales)
		Cl_Funciones.EjecutaInstruccion(Strsql2, 1, obj_variables_globales)
		Cl_Funciones.EjecutaInstruccion(Strsql3, 1, obj_variables_globales)









	End Sub

	Private Sub Liquidacion8(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String
		Dim StrCondicion As String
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
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If
		StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblLiquidacion.StrSucursal", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblLiquidacion.StrCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblLiquidacion.StrSubCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)


		Strsql = "UPDATE TblLiquidacion " & vbCrLf
		Strsql += "Set TblLiquidacion.intValor = TblConceptosNom.intValor * TblLiquidacion.inthoras " & vbCrLf
		'Strsql += "From TblCalendarioNom INNER JOIN (TblEmpleados INNER JOIN (TblConceptosNom INNER JOIN TblLiquidacion On TblConceptosNom.StridConcepto = TblLiquidacion.StrConcepto) On TblEmpleados.StrIdEmpleado = TblLiquidacion.StrEmpleado) On (TblCalendarioNom.IntAno = TblLiquidacion.IntAno) And (TblCalendarioNom.IntPeriodo = TblLiquidacion.IntPeriodo) " & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados On TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom On  TblLiquidacion.StrConcepto = TblConceptosNom.StridConcepto" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom  On TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa And TblLiquidacion.IntAno = TblCalendarioNom.IntAno And TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += "WHERE TblConceptosNom.intFormaLiquida=8 " & vbCrLf
		Strsql += "And TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And TblCalendarioNom.intperiodo =" & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicion & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		Strsql = "UPDATE TblLiquidacion " & vbCrLf
		Strsql += "Set TblLiquidacion.intValor = TblLiquidacion.intValor + (TblLiquidacion.intValor * TblConceptosNom.intRecargo)" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados On TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom On  TblLiquidacion.StrConcepto = TblConceptosNom.StridConcepto" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom  On TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa And TblLiquidacion.IntAno = TblCalendarioNom.IntAno And TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += "WHERE TblConceptosNom.intFormaLiquida=8 " & vbCrLf
		Strsql += "And TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And TblCalendarioNom.intperiodo =" & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += "And DatFecha > '1999-01-01'" & vbCrLf
		Strsql += "And (datepart(dw, DatFecha) in ('7')" & vbCrLf
		Strsql += "Or TblLiquidacion.DatFecha in (Select DatFecha From TblFestivos)" & vbCrLf
		Strsql += ")"

		Strsql += StrCondicion & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

	End Sub

	Private Sub LiquidacionRF11y18(ByVal PProc As Byte, ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Cmd As New Cl_EjecutarSQL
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
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If

		Dim Dt As New DataTable
		Dim j As Integer
		Dim Strsql As String
		Dim FormaLiquida As Byte


		Dim PStrConcepto As String
		Dim StrCondicionL As String
		Select Case PProc
			Case 1
				FormaLiquida = 11
			Case 2
				FormaLiquida = 18

		End Select
		StrCondicionL = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblLiquidacion.StrSucursal", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblLiquidacion.StrCCosto", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblLiquidacion.StrSubCCosto", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)



		Strsql = "DELETE TblLiquidacion" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom  ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto " & vbCrLf
		Strsql += "Where intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And intAno = " & AgnoActual & vbCrLf
		Strsql += "AND intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicionL & vbCrLf
		Strsql += "And TblConceptosNom.intFormaLiquida = " & FormaLiquida & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		' elimina los datos temporales
		Strsql = "DELETE  FROM TmpTemporal" & vbCrLf
		'Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		'Saca El valor de la sumatoria de conceptos para mirar la base
		Strsql = "INSERT INTO TmpTemporal ( IntAno, intPeriodo, StrEmpleado, StrConcepto, intValor )" & vbCrLf
		Strsql += "SELECT IntAno" & vbCrLf
		Strsql += ",IntPeriodo" & vbCrLf
		Strsql += ",TblLiquidacion.StrEmpleado" & vbCrLf
		Strsql += ",TblLiqConceptos.StrConceptoPPal" & vbCrLf

		Strsql += ",Sum(TblLiquidacion.intValor) AS SumaDeintValor " & vbCrLf
		'Strsql += ",Sum(TblLiquidacion.intAcu) AS SumaDeintValor " & vbCrLf
		Strsql += "FROM TblLiquidacion " & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StridConcepto" & vbCrLf
		Strsql += "INNER JOIN TblLiqConceptos ON TblConceptosNom.StridConcepto = TblLiqConceptos.StrConceptoLiq" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StridConcepto" & vbCrLf
		Strsql += "Where TblLiquidacion.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And TblLiquidacion.IntPeriodo = " & PeriodoActual & vbCrLf
		Strsql += StrCondicionL & vbCrLf
		Strsql += "and TblConceptos_1.intFormaLiquida=9 " & vbCrLf
		Strsql += "GROUP BY TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, TblConceptos_1.intFormaLiquida" & vbCrLf
		'Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		Strsql = "select StrIdConcepto as Concepto" & vbCrLf
		Strsql += "from TblConceptosNom" & vbCrLf
		Strsql += "Where intFormaLiquida = " & FormaLiquida & vbCrLf
		Strsql += "and (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf

		Dt = Cmd.SelectSql(Strsql)
		For j = 0 To Dt.Rows.Count - 1
			Try
				PStrConcepto = Dt.Rows(j).Item("Concepto")
				LiquidacionRFDetalle(PProc, PStrConcepto, CboSucursal, CboCCosto, CboSubCCosto1, CboEmpleado, obj_variables_globales)

			Catch ex As Exception

			End Try


		Next

	End Sub
	Private Sub LiquidacionRFDetalle(ByVal PProc As Byte, ByVal PStrConcepto As String, ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Cmd As New Cl_EjecutarSQL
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
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If

		Dim Dt As New DataTable
		Dim j As Integer
		Dim Strsql As String
		Dim PstrEmpleado As String
		Dim StrCondicion As String

		Try

			StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "StrSucursal", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "StrCCosto", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "StrSubCCosto", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrEmpleado", obj_variables_globales)


			Strsql = "select StrIdEmpleado as Empleado" & vbCrLf
			Strsql += ",IntProcRf as Proced" & vbCrLf
			Strsql += ",IntValor5 as Promedio" & vbCrLf
			Strsql += ",IntPromedioRf as PromedioRF" & vbCrLf
			Strsql += "From TblAcumulado " & vbCrLf
			Strsql += "Inner Join TblEmpleados On TblAcumulado.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "Where intEmpresaE =" & EmpresaActual & vbCrLf
			Strsql += "And intContrato =IntContratoActual" & vbCrLf
			Strsql += "And TblEmpleados.Intestado = 1 " & vbCrLf
			Strsql += "And IntProcRf = " & PProc & vbCrLf
			Strsql += StrCondicion

			Dt = Cmd.SelectSql(Strsql)
			For j = 0 To Dt.Rows.Count - 1
				Try


					PstrEmpleado = Dt.Rows(j).Item("Empleado")
					Select Case PProc
						Case 1
							CalculaRetencionEmpleado(PStrConcepto, PstrEmpleado, PProc)
						Case 2
							CalculaRetencionEmpleado(PStrConcepto, PstrEmpleado, PProc)
							'CalculaRetencionEmpleadoPr2(PStrConcepto, PstrEmpleado)
					End Select

				Catch ex As Exception

				End Try
			Next
		Catch ex As Exception

		End Try

	End Sub
	Private Sub CalculaRetencionEmpleado(ByVal PConcepto As String, ByVal PEmpleado As String, ByVal PProcedimiento As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)


		Dim PintRet As Integer
		Dim PintRetPrima As Integer
		Dim PintRetF As Integer

		Dim PIntPorcentaje As Double
		Dim PIntPorcentajePrima As Double
		Dim PIntUVTSuma As Double
		Dim PIntUVTSumaPrima As Double
		Dim PIntUVTResta As Double
		Dim PIntUVTRestaPrima As Double
		Dim PIntUVTNeto As Double
		Dim PIntUVTNetoPrima As Double
		Dim PIntRetEnUVT As Double
		Dim PIntRetEnUVTPrima As Double
		Dim PIntRetTotEnUVT As Double
		Dim PIntRetTotalEnUVTPrima As Double
		Dim IngNeto As Double
		Dim IngNetoPrima As Double
		Dim IngGravados As Double
		Dim IngGraMes As Double
		Dim PIntExento As Double
		Dim PIntExentoPrima As Double
		Dim OtrasDed As Double
		Dim SalarioLiq As Double
		Dim PIntMedPrep1 As Double
		Dim PIntEduViv As Double
		Dim PIntPersonasCargo As Double
		Dim PIntSalUVT As Double
		Dim PIntPrimaUVT As Double
		Dim PintAOblPension As Double
		Dim PintAOblSalud As Double
		Dim PintAVolPensionAhoExtra As Double
		Dim PintAVolPenSionAho As Double
		Dim PintAVolPenAhoCb As Object
		Dim PintAportesAFC As Double
		Dim PintAportesAFCPeriodo As Double
		Dim PintAportesAFCEmpleado As Double
		Dim PintPagos As Double
		Dim PbytProcRF As Byte
		Dim PintPrima As Double
		Dim RentaExenta As Double
		Dim SubtotalIng As Double
		Dim SubtotalRentaExentas As Double
		Dim PorcentajeIngNeto As Double
		Dim RentaExentaAcum As Double

		'Dim RetMinimaBase As Double
		'Dim RetMinimaBaseUVT As Double
		'Dim RetMinimaValor As Double
		'Dim RetMinUVT As Double
		Dim IntContrato As Integer

		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim gIntMes As Integer = Cl_VariablesGlobalesNomina.gIntMes
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim PeriodosAno1 As Short = Cl_VariablesGlobales.PeriodosAno1
		Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
		Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
		Dim GIntDiasCalendario As Short = Cl_VariablesGlobalesNomina.GIntDiasCalendario
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
			gIntMes = obj_variables_globales.gIntMes
		End If


		Try


			PIntPorcentaje = Cl_FuncionesBD.GetEmpleadoCampoDouble(PEmpleado, "IntPorcentajeRfP2", obj_variables_globales)
			If PEmpleado = "1020395355" Then
				PEmpleado = PEmpleado
			End If

			PbytProcRF = Cl_FuncionesBD.GetEmpleadoCampoByte(PEmpleado, "IntProcRf", obj_variables_globales)
			IntContrato = Cl_FuncionesBD.GetEmpleadoCampoInteger(PEmpleado, "IntContratoActual", obj_variables_globales)

			PintPagos = Cl_FuncionesBD.GetAcumuladoCampoDouble(PEmpleado, IntContrato, "IntValor5", obj_variables_globales)

			'716118 - Cuando se dan vacaciones anticipadas el calculo no puede hacer sobre el acumulado
			Try
				Dim PintPagos2 As Double = 0

				Dim concepto_vac_anti As String = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoVacaAnticipada")

				Dim periodicidad As Integer = Cl_FuncionesBD.GetEmpresaCampoInteger("IntInTerValo", obj_variables_globales)

				Dim Strsql1 As String
				Dim cmd As New Cl_EjecutarSQL
				Dim Dt As New DataTable
				Dim periodoIni As Integer
				Dim periodoFin As Integer

				Select Case periodicidad
					Case 0
						'NombreIntervalo = "Semana"
					Case 1
						'NombreIntervalo = "Decada"
						periodoIni = (gIntMes * 3) - 2
						periodoFin = (gIntMes * 2)
					Case 2
						'NombreIntervalo = "Catorcena"
					Case 3
						'NombreIntervalo = "Quincena"
						periodoIni = (gIntMes * 2) - 1
						periodoFin = (gIntMes * 2)
					Case 4
						'NombreIntervalo = "Mes"
						periodoIni = gIntMes
						periodoFin = gIntMes
				End Select

				Dim ValidaNovedad As Boolean = False
				Strsql1 = "select *  from TblNovedadesP" & vbCrLf
				Strsql1 += "where IntEmpresa = " & EmpresaActual & vbCrLf
				Strsql1 += "And IntAno = " & AgnoActual & vbCrLf
				Strsql1 += "And IntPeriodo > " & periodoIni - 1 & vbCrLf
				Strsql1 += "And IntPeriodo < " & periodoFin + 1 & vbCrLf
				Strsql1 += "And StrEmpleado = '" & PEmpleado & "'" & vbCrLf
				Strsql1 += "And StrConcepto = '" & concepto_vac_anti & "'" & vbCrLf

				Dt = cmd.SelectSql(Strsql1, obj_variables_globales)
				If Dt.Rows.Count > 0 Then
					ValidaNovedad = True
				End If

				If ValidaNovedad = True Then
					Strsql1 = "select Sum(TblLiquidacion.IntValor) as valor" & vbCrLf
					Strsql1 += "from TblLiquidacion " & vbCrLf
					Strsql1 += "inner join TblConceptosNom On TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto " & vbCrLf
					Strsql1 += "where IntEmpresa = " & EmpresaActual & vbCrLf
					Strsql1 += "And IntAno = " & AgnoActual & vbCrLf
					Strsql1 += "And IntPeriodo > " & periodoIni - 1 & vbCrLf
					Strsql1 += "And IntPeriodo < " & periodoFin + 1 & vbCrLf
					Strsql1 += "And StrEmpleado = '" & PEmpleado & "'" & vbCrLf
					Strsql1 += "And TblConceptosNom.IntTipoConcepto = 1" & vbCrLf
					Strsql1 += "And TblConceptosNom.IntHaceBase5 = 1" & vbCrLf

					Dt = cmd.SelectSql(Strsql1, obj_variables_globales)
					If Dt.Rows.Count > 0 Then
						PintPagos2 = Dt.Rows(0).Item("Valor")
						If PintPagos <> PintPagos2 Then
							PintPagos = PintPagos2
						End If
					End If

				End If

			Catch ex As Exception

			End Try

			' Obtiene el valor de la prima liquidada
			PintPrima = Cl_FuncionesBD.GetValorPrima(PEmpleado, obj_variables_globales)

			If PProcedimiento = 2 Then
				PintPagos += PintPrima
			End If

			PintAOblPension = Ctrl_GeneralNomina.GetLiquidacionGrupoMes(PEmpleado, AgnoActual, gIntMes, 12, obj_variables_globales)

			PintAOblSalud = Ctrl_GeneralNomina.GetLiquidacionGrupoMes(PEmpleado, AgnoActual, gIntMes, 11, obj_variables_globales)
			Cl_FuncionesBD.SetEmpleadoCampoDouble(PEmpleado, "IntAporteSalud", PintAOblSalud, obj_variables_globales)

			'RetMinimaBase = 0
			'RetMinimaBaseUVT = 0
			'RetMinUVT = 0
			'RetMinimaValor = 0

			'If Cl_FuncionesBD.GetEmpleadoCampoByte(PEmpleado, "IntDeclaraRenta") = 1 Then
			'	RetMinimaBase = PintPagos - PintAOblPension - PintAOblSalud
			'	RetMinimaBaseUVT = Math.Round(RetMinimaBase / GIntUVT, 2, MidpointRounding.AwayFromZero)
			'	RetMinUVT = Ctrl_GeneralNomina.RetencionMinFte(RetMinimaBaseUVT)
			'	RetMinimaValor = GIntUVT * RetMinUVT
			'	RetMinimaValor = Cl_FuncionesValores.RedondearABase(RetMinimaValor, 1000, 0)
			'Else
			'	RetMinimaValor = 0
			'End If

			' Obtiene el aporte voluntario del empleado no deducible de nómina
			PintAVolPensionAhoExtra = Cl_FuncionesBD.GetEmpleadoCampoDouble(PEmpleado, "IntApoVolPension", obj_variables_globales)

			' Obtiene el aporte voluntario del empleado deducible de nómina
			PintAVolPenSionAho = Ctrl_GeneralNomina.GetLiquidacionGrupoMes(PEmpleado, AgnoActual, gIntMes, 13, obj_variables_globales)

			'Subtotal del ingreso menos salud y pensional
			SubtotalIng = PintPagos - PintAOblPension - PintAOblSalud - PintAVolPenSionAho

			''validacion del aporte AFC 
			PintAportesAFCPeriodo = Ctrl_GeneralNomina.GetLiquidacionGrupoMes(PEmpleado, AgnoActual, gIntMes, 20, obj_variables_globales)
			PintAportesAFCEmpleado = Cl_FuncionesBD.GetEmpleadoCampoDouble(PEmpleado, "IntAporteAFC", obj_variables_globales)

			PintAportesAFC = PintAportesAFCPeriodo + PintAportesAFCEmpleado
			PintAVolPenAhoCb = PintAVolPenSionAho + PintAVolPensionAhoExtra

			If (PintAVolPenAhoCb + PintAportesAFC) > PintPagos * 0.3 Then
				RentaExenta = PintPagos * 0.3
			Else
				RentaExenta = PintAVolPenAhoCb + PintAportesAFC

			End If



			PIntMedPrep1 = Cl_FuncionesBD.GetEmpleadoCampoDouble(PEmpleado, "IntMedPrepEdu", obj_variables_globales)
			PIntEduViv = Cl_FuncionesBD.GetEmpleadoCampoDouble(PEmpleado, "IntEduViv", obj_variables_globales)
			PIntPersonasCargo = 0
			If Cl_FuncionesBD.GetEmpleadoCampoByte(PEmpleado, "IntPersonasCargo", obj_variables_globales) = 1 Then
				PIntPersonasCargo = PintPagos * 0.1
			End If
			If PIntMedPrep1 > (GIntUVT * 16) Then
				PIntMedPrep1 = GIntUVT * 16
			End If

			If PIntEduViv > (GIntUVT * 100) Then
				PIntEduViv = GIntUVT * 100
			End If

			If PIntPersonasCargo > (GIntUVT * 32) Then
				PIntPersonasCargo = GIntUVT * 32
			End If

			IngNeto = PintPagos - PintAOblPension - RentaExenta - PintAOblSalud - PIntMedPrep1 - PIntEduViv - PIntPersonasCargo

			If AgnoActual < 2023 Then
				' Calcula el valor excento Se quita la multiplicacion x 12 segun caso 573975
				PIntExento = (IngNeto) * 0.25
				If PIntExento > (240 * GIntUVT) Then
					PIntExento = (240 * GIntUVT)
				End If

				If PProcedimiento = 1 Then
					' Calcula el valor excento para prima excento Se quita la multiplicacion x 12 segun caso 573975
					PIntExentoPrima = (PintPrima) * 0.25
					If PIntExentoPrima > (240 * GIntUVT) Then
						PIntExentoPrima = (240 * GIntUVT)
					End If
				End If

			Else

				PIntExento = (IngNeto) * 0.25

				'Se le suma a la Renta Exenta el acumulado que se digita en el empleado
				RentaExentaAcum = Cl_FuncionesBD.GetEmpleadoCampoDouble(PEmpleado, "IntAcumRentaExenta", obj_variables_globales)

				'Si es inicio de año y tiene valor acumulado pregunta para resetear y acumule la renta exenta del nuevo año
				If AgnoActual > 2023 And gIntMes = 1 And RentaExentaAcum > 0 Then

					If Cl_FuncionesForms.MensajeOkCancelar(String.Format("Desea resetear a 0 el acumulado de Renta exenta para el empleado {0} - {1}", PEmpleado, Cl_FuncionesBD.GetEmpleadoCampoString(PEmpleado, "StrNombre", obj_variables_globales))) = DialogResult.OK Then
						RentaExentaAcum = 0
						Cl_FuncionesBD.SetEmpleadoCampoDouble(PEmpleado, "IntAcumRentaExenta", RentaExentaAcum, obj_variables_globales)
					End If
				End If

				'pasa de 240 uvt mensuales queda en (790 uvt anuales) segun caso 693874
				'Segun Analisis con gerencia el valor limite que se debe tomar 
				If PIntExento > ((790 * GIntUVT) - RentaExentaAcum) And RentaExentaAcum <= (790 * GIntUVT) Then
					PIntExento = ((790 * GIntUVT) - RentaExentaAcum)
				ElseIf RentaExentaAcum > (790 * GIntUVT) Then
					PIntExento = 0
				End If

				'If RentaExentaAcum > 0 And RentaExentaAcum >= (790 * GIntUVT)
				'	PIntExento = (790 * GIntUVT) - RentaExentaAcum
				'End If

				'if RentaExentaAcum > (790 * GIntUVT) And
				'	 PIntExento = 0
				'End If

				If PProcedimiento = 1 Then
					'pasa de 240 uvt mensuales queda en (790 uvt anuales) segun caso 693874
					PIntExentoPrima = (PintPrima) * 0.25
					If PIntExentoPrima > ((1340 / 12) * GIntUVT) Then
						PIntExentoPrima = ((1340 / 12) * GIntUVT)
					End If
				End If

			End If

			'OtrasDed = PIntSPrepEd + PintAOblSalud
			OtrasDed = 0

			'Se calcula el valor de las rentas exentas y deducciones para control en la auditoria
			PorcentajeIngNeto = (IngNeto * 0.25)

			' Validacion si las deducciones superan el 40%  permitido
			Dim Base40 As Double
			Dim IngresosMObl As Double = (PintPagos - PintAOblPension - PintAOblSalud - PintAVolPenAhoCb) * 0.4
			Dim CifraControl As Double = (1340 / 12) * GIntUVT
			Dim val3 As Double = (PIntEduViv + PIntExento + PIntPersonasCargo + RentaExenta + PIntMedPrep1) - PintAVolPenAhoCb
			If (IngresosMObl < CifraControl And IngresosMObl < val3) Then
				Base40 = IngresosMObl
			Else
				If (CifraControl < IngresosMObl And CifraControl < val3) Then
					Base40 = CifraControl
				Else
					Base40 = val3
				End If
			End If
			If (PintAVolPenAhoCb + PIntMedPrep1 + PIntEduViv + PIntExento + PIntPersonasCargo + RentaExenta) >= IngresosMObl Then
				If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDeduccionRteFte", obj_variables_globales) Then
					IngGravados = PintPagos - Base40
				Else
					IngGravados = PintPagos - PintAOblPension - PintAOblSalud - Base40 - PintAVolPenAhoCb
				End If
			Else
				IngGravados = IngNeto - PIntExento
			End If

			IngGraMes = IngGravados

			SalarioLiq = IngGraMes - OtrasDed
			PIntSalUVT = SalarioLiq / GIntUVT

			PIntPorcentaje = Ctrl_GeneralNomina.RetencionFtePorcentaje(PIntSalUVT, obj_variables_globales)
			PIntUVTSuma = Ctrl_GeneralNomina.RetencionFteUVTSuma(PIntSalUVT, obj_variables_globales)
			PIntUVTResta = Ctrl_GeneralNomina.RetencionFteUVTResta(PIntSalUVT, obj_variables_globales)
			PIntUVTNeto = PIntSalUVT - PIntUVTResta
			'se valida que despues de hacer la resta de las UVT no quede negativa
			If PIntUVTNeto < 0 Then
				PIntUVTNeto = 0
			End If
			PIntRetEnUVT = (PIntUVTNeto * PIntPorcentaje)
			PIntRetTotEnUVT = (PIntRetEnUVT + PIntUVTSuma)

			If PProcedimiento = 1 Then
				' Calcula de la prima
				IngNetoPrima = PintPrima - PIntExentoPrima
				PIntPrimaUVT = IngNetoPrima / GIntUVT
				PIntPorcentajePrima = Ctrl_GeneralNomina.RetencionFtePorcentaje(PIntPrimaUVT, obj_variables_globales)
				PIntUVTSumaPrima = Ctrl_GeneralNomina.RetencionFteUVTSuma(PIntPrimaUVT, obj_variables_globales)
				PIntUVTRestaPrima = Ctrl_GeneralNomina.RetencionFteUVTResta(PIntPrimaUVT, obj_variables_globales)
				PIntUVTNetoPrima = PIntPrimaUVT - PIntUVTRestaPrima
				PIntRetEnUVTPrima = (PIntUVTNetoPrima * PIntPorcentajePrima)
				PIntRetTotalEnUVTPrima = PIntRetEnUVTPrima + PIntUVTSumaPrima

			End If



			'Calcula la retención en la fuente de acuerdo con la opción seleccionada de cada empleado
			Select Case PProcedimiento
				Case 1
					PintRet = (PIntRetTotEnUVT * GIntUVT)
					PintRetPrima = (PIntRetTotalEnUVTPrima * GIntUVT)
				Case 2
					PIntPorcentaje = Cl_FuncionesBD.GetEmpleadoCampoDouble(PEmpleado, "IntPorcentajeRfP2", obj_variables_globales)
					PintRet = SalarioLiq * PIntPorcentaje
			End Select

			'PintRet1 = Cl_FuncionesTexto.Redondear(PintRet1, 1000, 2)
			PintRet = Cl_FuncionesValores.RedondearABase(PintRet, 1000, 0)
			PintRetPrima = Cl_FuncionesValores.RedondearABase(PintRetPrima, 1000, 0)

			' Valor retención en la fuente
			'If RetMinimaValor > PintRet Then
			'	PintRetF = RetMinimaValor
			'Else
			If PProcedimiento = 1 Then
				PintRetF = PintRet + PintRetPrima
			Else
				PintRetF = PintRet
			End If

			'Sumatoria de rentas Exentas + deducciones
			If PIntExento > 0 Then
				SubtotalRentaExentas = PIntExento + PIntMedPrep1 + PIntEduViv + PIntPersonasCargo
			Else
				SubtotalRentaExentas = RentaExenta + PIntMedPrep1 + PIntEduViv + PIntPersonasCargo
			End If


			'End If

			If Cl_FuncionesBD.GetEmpleadoCampoByte(PEmpleado, "IntAuditaRf") = 1 Then
				Dim StrMsg As String
				StrMsg = "Empleado:  " & PEmpleado & " " & Cl_FuncionesBD.GetEmpleadoCampoString(PEmpleado, "StrNombre", obj_variables_globales) & vbCrLf & vbCrLf
				StrMsg += "Procedimiento:  " & PProcedimiento & vbCrLf
				StrMsg += "1 - Ingresos:  " & Format(PintPagos, "#,##0") & vbCrLf
				StrMsg += "2 - Ingresos no constitutivos de renta ni ganancia ocasional:  " & vbCrLf
				StrMsg += "	Aportes Obligatorios Salud:  " & Format(PintAOblSalud, "#,##0") & vbCrLf
				StrMsg += "	Aportes Obligatorios Pensión:  " & Format(PintAOblPension, "#,##0") & vbCrLf
				StrMsg += "	Aportes Voluntarios Pensión:  " & Format(PintAVolPenAhoCb, "#,##0") & vbCrLf
				StrMsg += "->SubTotal (A) (1-2)" & vbCrLf
				StrMsg += "(A) Ingresos:  " & Format(SubtotalIng, "#,##0") & vbCrLf
				StrMsg += "3 - Deducciones:  " & vbCrLf
				StrMsg += "	Med Prep:  " & Format(PIntMedPrep1, "#,##0") & vbCrLf
				StrMsg += "	Viv. Ed.:  " & Format(PIntEduViv, "#,##0") & vbCrLf
				StrMsg += "	Personas a Cargo:  " & Format(PIntPersonasCargo, "#,##0") & vbCrLf
				StrMsg += "Total Deducciones:  " & Format(PIntMedPrep1 + PIntEduViv + PIntPersonasCargo, "#,##0") & vbCrLf
				StrMsg += "4 - Rentas exentas(AFC + AvP):  " & vbCrLf
				'StrMsg += " Aportes Cuentas AFC:  " & Format(PintAportesAFC, "#,##0") & vbCrLf
				'StrMsg += " Renta Exenta (AFC + AvP):  " & Format(RentaExenta, "#,##0") & vbCrLf
				StrMsg += "Total Rentas Exentas (AFC + AvP):  " & Format(RentaExenta, "#,##0") & vbCrLf
				StrMsg += "->SubTotal (B) (A-3-4)" & vbCrLf
				StrMsg += "(B) Ingreso Neto:  " & Format(IngNeto, "#,##0") & vbCrLf
				StrMsg += "->SubTotal (C) (B * 25%) :  " & Format(PorcentajeIngNeto, "#,##0") & vbCrLf
				StrMsg += "Opciones Limite General" & vbCrLf
				StrMsg += "	(A) * 40%: " & Format(IngresosMObl, "#,##0") & vbCrLf
				StrMsg += "	Cifra Control 40%: " & Format(CifraControl, "#,##0") & vbCrLf
				StrMsg += "	Rentas Exentas + Deducciones: " & Format(SubtotalRentaExentas, "#,##0") & vbCrLf
				StrMsg += "Limite general de rentas exentas y deducciones 40% del ingreso neto y hasta 1.340 uvt" & vbCrLf
				StrMsg += "	Valor a deducir: " & Format(Base40, "#,##0") & vbCrLf
				StrMsg += "->Exento: " & Format(PIntExento, "#,##0") & vbCrLf
				StrMsg += "Base Gravable" & vbCrLf
				StrMsg += "	->Ingreso Gravado:  " & Format(IngGraMes, "#,##0") & vbCrLf
				'StrMsg += "Ingreso Mes:  " & Format(IngGraMes, "#,##0") & vbCrLf
				'StrMsg += "Otras Ded:  " & Format(OtrasDed, "#,##0") & vbCrLf
				'StrMsg += "Salario Liq:  " & Format(SalarioLiq, "#,##0") & vbCrLf
				StrMsg += "Valor Ret:  " & Format(PintRet, "#,##0") & vbCrLf & vbCrLf
				If PProcedimiento = 1 And PintPrima > 0 Then
					StrMsg += "Valor Ret Prima:  " & Format(PintRetPrima, "#,##0") & vbCrLf & vbCrLf
				End If
				StrMsg += "OTROS DATOS DE CALCULO" & vbCrLf
				If PProcedimiento = 1 Then
					If RentaExentaAcum > 0 Then
						StrMsg += " Renta Exenta Acumulada:  " & Format(RentaExentaAcum, "#,###.00") & vbCrLf
					End If
					StrMsg += " Salario Liquido en UVT:  " & Format(PIntSalUVT, "#,###.00") & vbCrLf

					StrMsg += " Descuento En UVT:  " & Format(PIntUVTResta, "#,###.00") & vbCrLf
					StrMsg += " Base En UVT:  " & Format(PIntUVTNeto, "#,###.00") & vbCrLf
					StrMsg += " Porcentaje:  " & Format(PIntPorcentaje, "0.00%") & vbCrLf
					StrMsg += " Ret En UVT:  " & Format(PIntRetEnUVT, "#,###.00") & vbCrLf
					StrMsg += " Adición En UVT:  " & Format(PIntUVTSuma, "#,###.00") & vbCrLf
					StrMsg += " Ret Total En UVT:  " & Format(PIntRetTotEnUVT, "#,###.00") & vbCrLf
				Else
					StrMsg += " Porcentaje:  " & Format(PIntPorcentaje, "0.00%") & vbCrLf

				End If

				'If PProcedimiento = 1 And PintPrima > 0 Then
				'	StrMsg += vbCrLf & "Prima:  " & Format(PintPrima, "#,##0") & vbCrLf
				'	StrMsg += "Exento Prima:  " & Format(PIntExentoPrima, "#,##0") & vbCrLf
				'	StrMsg += "Neto Prima:  " & Format(IngNetoPrima, "#,##0") & vbCrLf
				'	StrMsg += "Prima Liquido en UVT:  " & Format(PIntPrimaUVT, "#,###.00") & vbCrLf
				'	StrMsg += "Descuento En UVT Prima:  " & Format(PIntUVTRestaPrima, "#,###.00") & vbCrLf
				'	StrMsg += "Base En UVT Prima:  " & Format(PIntUVTNetoPrima, "#,###.00") & vbCrLf
				'	StrMsg += "Porcentaje Prima:  " & Format(PIntPorcentajePrima, "0.00%") & vbCrLf
				'	StrMsg += "Ret Prima En UVT:  " & Format(PIntRetEnUVTPrima, "#,###.00") & vbCrLf
				'	StrMsg += "Adición En UVT Prima:  " & Format(PIntUVTSumaPrima, "#,###.00") & vbCrLf
				'	StrMsg += "Ret Total En UVT Prima:  " & Format(PIntRetTotalEnUVTPrima, "#,###.00") & vbCrLf
				'	StrMsg += "Valor Ret Prima:  " & Format(PintRetPrima, "#,##0") & vbCrLf
				'End If

				'StrMsg += vbCrLf





				'StrMsg += "Base Ret Min:  " & Format(RetMinimaBase, "#,##0") & vbCrLf
				'StrMsg += "Base Ret Min UVT:  " & Format(RetMinimaBaseUVT, "#,##0.00") & vbCrLf
				'StrMsg += "Ret Mínima:  " & Format(RetMinimaValor, "#,##0") & vbCrLf
				StrMsg += vbCrLf



				StrMsg += "Total RetFte:   " & Format(PintRetF, "#,##0") & vbCrLf
				'Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeSatisfactorio(StrMsg)

				If PProcedimiento = 1 And PintPrima > 0 Then
					If Cl_FuncionesForms.MensajeOkCancelar("Desea ver los detalles de los valores liquidados de la Retención de Prima") = DialogResult.OK Then
						StrMsg = "Empleado:  " & PEmpleado & " " & Cl_FuncionesBD.GetEmpleadoCampoString(PEmpleado, "StrNombre", obj_variables_globales) & vbCrLf & vbCrLf
						StrMsg += "Procedimiento:  " & PProcedimiento & vbCrLf
						StrMsg += vbCrLf & "Prima:  " & Format(PintPrima, "#,##0") & vbCrLf
						StrMsg += "Exento Prima:  " & Format(PIntExentoPrima, "#,##0") & vbCrLf
						StrMsg += "Neto Prima:  " & Format(IngNetoPrima, "#,##0") & vbCrLf
						StrMsg += "Prima Liquido en UVT:  " & Format(PIntPrimaUVT, "#,###.00") & vbCrLf
						StrMsg += "Descuento En UVT Prima:  " & Format(PIntUVTRestaPrima, "#,###.00") & vbCrLf
						StrMsg += "Base En UVT Prima:  " & Format(PIntUVTNetoPrima, "#,###.00") & vbCrLf
						StrMsg += "Porcentaje Prima:  " & Format(PIntPorcentajePrima, "0.00%") & vbCrLf
						StrMsg += "Ret Prima En UVT:  " & Format(PIntRetEnUVTPrima, "#,###.00") & vbCrLf
						StrMsg += "Adición En UVT Prima:  " & Format(PIntUVTSumaPrima, "#,###.00") & vbCrLf
						StrMsg += "Ret Total En UVT Prima:  " & Format(PIntRetTotalEnUVTPrima, "#,###.00") & vbCrLf
						StrMsg += "Valor Ret Prima:  " & Format(PintRetPrima, "#,##0") & vbCrLf

						Cl_FuncionesForms.MensajeSatisfactorio(StrMsg)
					End If
				End If
				'Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Liquidando Nomina del Periodo ... "

				'Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, False, False)

				'Se hace validacion si hay que actualizar el acumulado de la renta para que autorice el usuario de hacerlo luego de validar si esta correcto
				Dim actualizar_renta As Boolean = False
				If AgnoActual >= 2023 And PIntExento > 0 Then

					If RentaExentaAcum > 0 Then
						RentaExentaAcum += PIntExento
						actualizar_renta = True
					Else
						RentaExentaAcum = PIntExento
						actualizar_renta = True
					End If
				End If

				If actualizar_renta = True Then
					StrMsg = String.Format("Desea actualizar el acumulado de Renta Exenta para el empleado {0} - {1}", PEmpleado, Cl_FuncionesBD.GetEmpleadoCampoString(PEmpleado, "StrNombre", obj_variables_globales)) & vbCrLf & vbCrLf
					StrMsg += "Valor Acumulado:  " & Format(RentaExentaAcum - PIntExento, "#,##0") & vbCrLf
					StrMsg += "Valor Actualizado:  " & Format(RentaExentaAcum, "#,##0") & vbCrLf & vbCrLf
					StrMsg += "Nota: Si acepta la actualización de este dato, debe tener claro que si liquida la nomina de nuevo a este empleado los calculos tendrán en cuenta este nuevo acumulado."
					'StrMsg += "Nota: Acepte la actualización de este dato siempre y cuando este correcta el calculo de la Rentención, tener en cuenta que si liquida la nomina de nuevo a este empleado los calculos tendrán en cuenta este nuevo acumulado."

					If Cl_FuncionesForms.MensajeOkCancelar(StrMsg) = DialogResult.OK Then
						Cl_FuncionesBD.SetEmpleadoCampoDouble(PEmpleado, "IntAcumRentaExenta", RentaExentaAcum, obj_variables_globales)
					End If
				End If




			End If

			Dim Strsql As String



			Strsql = "INSERT INTO TblLiquidacion (IntEmpresa,IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
			Strsql += "SELECT " & EmpresaActual & vbCrLf
			Strsql += "," & AgnoActual & vbCrLf
			Strsql += "," & PeriodoActual & vbCrLf
			Strsql += ",StrIdEmpleado" & vbCrLf
			Strsql += ",TblEmpleados.IntContratoActual" & vbCrLf
			Strsql += ",'" & PConcepto & "'" & vbCrLf
			Strsql += "," & PintRetF & vbCrLf
			Strsql += ",TblEmpleados.StrSucursal" & vbCrLf
			Strsql += ",TblEmpleados.StrCCosto" & vbCrLf
			Strsql += ",TblEmpleados.StrSubCCosto" & vbCrLf
			Strsql += "," & SalarioLiq & vbCrLf
			Strsql += "FROM TblEmpleados " & vbCrLf
			Strsql += "WHERE StrIdEmpleado = '" & PEmpleado & "'" & vbCrLf
			If PintRetF > 0 Then
				Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Private Sub CalculaRetencionEmpleadoPr2(Forma As Form, ByVal PConcepto As String, ByVal PEmpleado As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)


		Dim Pintvalor As Integer
		Dim PintPagos As Double
		Dim PintPorcentaje As Double
		Dim IntContrato As Integer
		Try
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
				EmpresaActual = obj_variables_globales.EmpresaActual
				AgnoActual = obj_variables_globales.AgnoActual
				PeriodoActual = obj_variables_globales.PeriodoActual
				IdAplicativo = obj_variables_globales.IdAplicativo
				PeriodosAno1 = obj_variables_globales.PeriodosAno1
				FechaInicial = obj_variables_globales.FechaInicial
				FechaFinal = obj_variables_globales.FechaFinal
				GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
			End If




			If PEmpleado = "71623921" Then
				PEmpleado = PEmpleado
			End If
			IntContrato = Cl_FuncionesBD.GetEmpleadoCampoInteger(PEmpleado, "IntContratoActual", obj_variables_globales)

			If Cl_FuncionesBD.GetConceptoNomCampoByte(PConcepto, "IntValorBase", obj_variables_globales) = 1 Then

				PintPagos = Cl_FuncionesBD.GetAcumuladoCampoDouble(PEmpleado, IntContrato, "IntValor5", obj_variables_globales)
			Else
				PintPagos = Cl_FuncionesBD.GetLiquidacionSumaValor(PEmpleado, 5, obj_variables_globales)

			End If





			PintPorcentaje = Cl_FuncionesBD.GetEmpleadoCampoDouble(PEmpleado, "IntPorcentajeRfP2", obj_variables_globales)


			'PintPagos = Cl_FuncionesBD.GetEmpleadoCampoInteger(PEmpleado, "IntPromedioRf")



			Pintvalor = (PintPagos * PintPorcentaje)
			Pintvalor = Cl_FuncionesValores.RedondearABase(Pintvalor, 1000, 0)
			If Cl_FuncionesBD.GetEmpleadoCampoByte(PEmpleado, "IntAuditaRf", obj_variables_globales) = 1 Then
				Dim StrMsg As String
				StrMsg = "Empleado:  " & PEmpleado & " " & Cl_FuncionesBD.GetEmpleadoCampoString(PEmpleado, "StrNombre", obj_variables_globales) & vbCrLf
				StrMsg += "Ingresos:  " & Format(PintPagos, "#,##0") & vbCrLf
				StrMsg += "Porcentaje:  " & Format(PintPorcentaje, "0.00%") & vbCrLf
				StrMsg += "Valor:  " & Format(Pintvalor, "#,##0") & vbCrLf

				Cl_FuncionesForms.MensajeSatisfactorio(StrMsg)




			End If

			Dim Strsql As String



			Strsql = "INSERT INTO TblLiquidacion (IntEmpresa,IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
			Strsql += "SELECT " & EmpresaActual & vbCrLf
			Strsql += "," & AgnoActual & vbCrLf
			Strsql += "," & PeriodoActual & vbCrLf
			Strsql += ",StrIdEmpleado" & vbCrLf
			Strsql += ",TblEmpleados.IntContratoActual" & vbCrLf
			Strsql += ",'" & PConcepto & "'" & vbCrLf
			Strsql += "," & Pintvalor & vbCrLf
			Strsql += ",TblEmpleados.StrSucursal" & vbCrLf
			Strsql += ",TblEmpleados.StrCCosto" & vbCrLf
			Strsql += ",TblEmpleados.StrSubCCosto" & vbCrLf
			Strsql += "," & PintPagos & vbCrLf
			Strsql += "FROM TblEmpleados " & vbCrLf
			Strsql += "WHERE StrIdEmpleado = '" & PEmpleado & "'" & vbCrLf
			If Pintvalor > 0 Then
				Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
			End If
		Catch ex As Exception

		End Try
	End Sub
	Private Sub CreaPrestamosNuevos(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Cmd As New Cl_EjecutarSQL
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		If Not IsNothing(obj_variables_globales) Then
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If
		Dim Lector As New DataTable
		Dim j As Integer
		Dim Strsql As String
		Dim Ano As Integer
		Dim Periodo As Integer
		Dim Empleado As String
		Dim Concepto As String
		Dim Documento As Integer
		Dim Valor As Double
		Dim StrCondicionE As String

		Try

			StrCondicionE = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblEmpleados.StrSucursal", obj_variables_globales)
			StrCondicionE += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblEmpleados.StrCCosto", obj_variables_globales)
			StrCondicionE += Cl_FuncionesBD.GetCondCombo(CboSubCCosto, "TblEmpleados.StrSubCCosto", obj_variables_globales)
			StrCondicionE += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblEmpleados.StrIdEmpleado", obj_variables_globales)

			Strsql = Cl_FuncionesBD.GetPrestamos(obj_variables_globales)
			Strsql += StrCondicionE



			Lector = Cmd.SelectSql(Strsql, obj_variables_globales)
			For j = 0 To Lector.Rows.Count - 1
				Try

					Ano = Lector.Rows(j).Item("Ano")
					Periodo = Lector.Rows(j).Item("Periodo")
					Empleado = Lector.Rows(j).Item("Empleado")
					Concepto = Lector.Rows(j).Item("Concepto")
					Documento = Lector.Rows(j).Item("Documento")
					Valor = Lector.Rows(j).Item("Valor")


					'Strsql = " INSERT INTO TblSaldosNom(IntAno, IntPeriodo, StrEmpleado, StrConcepto, IntDocumento, IntSaldoAnterior,IntIngresos)" & vbCrLf
					Strsql = "SELECT " & EmpresaActual & vbCrLf
					Strsql += "," & Ano & vbCrLf
					Strsql += "," & Periodo & vbCrLf
					Strsql += ",'" & Empleado & "'" & vbCrLf
					Strsql += ",'" & Concepto & "'" & vbCrLf
					Strsql += "," & Documento & vbCrLf
					Strsql += "," & 0 & vbCrLf
					Strsql += "," & Valor & vbCrLf



					If Cl_FuncionesBD.TblSaldosNomInsertar(Strsql, 0, 1, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales) = False Then
						Dim Msg As String
						Msg = "No se pudo agregar el Siguiente Prestamo, Favor Verificar y repetir nuevamente el proceso" & vbCrLf
						Msg += vbCrLf
						Msg += "Empleado " & Empleado & vbCrLf
						Msg += "Concepto " & Concepto & vbCrLf
						Msg += "Documento " & Documento & vbCrLf
						Cl_Funciones.PararBarraProgreso()
						Cl_FuncionesForms.MensajeCritico(Msg)
						Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)


					End If

				Catch ex As Exception

				End Try
			Next
		Catch ex As Exception

		End Try

	End Sub


	Private Sub Liquidacion15(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		' Fondo de solidaridad Pensional
		Dim Cmd As New Cl_EjecutarSQL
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
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If
		Dim Dt As New DataTable
		Dim j As Integer
		Dim Strsql As String
		Dim PStrConcepto As String

		Dim StrCondicionL As String
		StrCondicionL = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblLiquidacion.StrSucursal", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblLiquidacion.StrCCosto", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblLiquidacion.StrSubCCosto", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)


		Strsql = "DELETE TblLiquidacion" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
		Strsql += "Where intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And intAno = " & AgnoActual & vbCrLf
		Strsql += "AND intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicionL & vbCrLf
		Strsql += "AND IntOrigen <> 1" & vbCrLf
		Strsql += "And StrConcepto in (Select StrIdConcepto From TblConceptosNom Where intFormaLiquida = 15)" & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		' elimina los datos temporales
		Strsql = "DELETE  FROM TmpTemporal"
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Strsql = "select stridconcepto as Concepto" & vbCrLf
		Strsql += "from TblConceptosNom " & vbCrLf
		Strsql += "Where intFormaLiquida =15" & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf

		Dt = Cmd.SelectSql(Strsql)
		For j = 0 To Dt.Rows.Count - 1

			PStrConcepto = Dt.Rows(j).Item("Concepto")
			Liquidacion15Detalle(PStrConcepto, CboSucursal, CboCCosto, CboSubCCosto1, CboEmpleado, obj_variables_globales)

		Next

	End Sub

	Private Sub Liquidacion15Detalle(ByVal PStrConcepto As String, ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Cmd As New Cl_EjecutarSQL
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim PeriodosAno1 As Short = Cl_VariablesGlobales.PeriodosAno1
		Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
		Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
		Dim GIntDiasCalendario As Short = Cl_VariablesGlobalesNomina.GIntDiasCalendario
		Dim GintSalarioMinimo As Double = Cl_VariablesGlobalesNomina.GintSalarioMinimo
		Dim NroSalariosTope1 As Integer = Cl_VariablesGlobalesNomina.NroSalariosTope1
		If Not IsNothing(obj_variables_globales) Then
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
			GintSalarioMinimo = obj_variables_globales.GintSalarioMinimo
			NroSalariosTope1 = obj_variables_globales.NroSalariosTope1
		End If

		Dim Dt As New DataTable
		Dim j As Integer
		Dim Strsql As String
		Dim PEmpleado As String
		'Dim PContrato As Integer
		Dim intValor As Double
		Dim intBase As Double
		Dim IntValSol As Double
		Dim IntValSub As Double
		Dim intSalarios As Double
		Dim StrCondicion As String
		StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "StrSucursal", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "StrCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "StrSubCCosto")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrEmpleado")


		Strsql = "select StrIdEmpleado as Empleado" & vbCrLf
		Strsql += ",IntContrato as Contrato" & vbCrLf
		Strsql += ",IntValor7 as Base" & vbCrLf
		Strsql += "From TblAcumulado " & vbCrLf
		Strsql += "Inner Join TblEmpleados On TblAcumulado.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf

		'en la condicion tomo el empleado cuando esta activo o tiene liquidacion definitiva
		Strsql += "Where (intEstado =1 or intEstado =0)" & vbCrLf
		Strsql += "And intContrato =IntContratoActual" & vbCrLf
		Strsql += "And IntEmpresaE=" & EmpresaActual & vbCrLf
		Strsql += StrCondicion


		'Strsql = "select StrIdEmpleado as Empleado" & vbCrLf
		'Strsql += ",IntValor7 as Pagos" & vbCrLf
		'Strsql += "From QryAcumulados " & vbCrLf
		'Strsql += "Inner Join TblEmpleados On QryAcumulados.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		'Strsql += "Where intEstado =1" & vbCrLf
		'Strsql += "And intContrato =IntContratoActual" & vbCrLf
		'Strsql += "And intAno = " & AgnoActual & vbCrLf
		'Strsql += "And intMes = " & MesActual & vbCrLf
		'Strsql += StrCondicion

		Dt = Cmd.SelectSql(Strsql)
		For j = 0 To Dt.Rows.Count - 1

			PEmpleado = Dt.Rows(j).Item("Empleado")
			'PContrato = Dt.Rows(j).Item("Contrato")
			If PEmpleado = "43604639" Then
				PEmpleado = PEmpleado
			End If
			IntValSol = 0
			IntValSub = 0
			intBase = Dt.Rows(j).Item("Base")
			If intBase > GintSalarioMinimo * NroSalariosTope1 Then
				intBase = GintSalarioMinimo * NroSalariosTope1
			End If


			intSalarios = intBase / GintSalarioMinimo

			If intSalarios >= 4 Then

				'intValor = Cl_FuncionesBD.GetQryAcumuladoCampoDouble(AgnoActual, MesActual, StrEmpleado, IntContrato, "IntValor7")
				'IntValSol = intValor * 0.01
				IntValSol = intBase * 0.01

			End If



			Select Case intSalarios
				Case 16.0001 To 17
					IntValSub = intBase * 0.002
				Case 17.0001 To 18
					IntValSub = intBase * 0.004
				Case 18.0001 To 19
					IntValSub = intBase * 0.006
				Case 19.0001 To 20
					IntValSub = intBase * 0.008
				Case Is > 20
					IntValSub = intBase * 0.01


			End Select
			intValor = IntValSol + IntValSub

			'Pintvalor = Redondear(Pintvalor, 1000, 0)
			intValor = Cl_FuncionesValores.RedondearABase(intValor, 1, 0)



			Strsql = " INSERT INTO TblLiquidacion (IntEmpresa,IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
			Strsql += "SELECT " & EmpresaActual & vbCrLf
			Strsql += "," & AgnoActual & vbCrLf
			Strsql += "," & PeriodoActual & vbCrLf
			Strsql += ",StrIdEmpleado" & vbCrLf
			Strsql += ",TblEmpleados.IntContratoActual" & vbCrLf
			Strsql += ",'" & PStrConcepto & "'" & vbCrLf
			Strsql += "," & intValor & vbCrLf
			Strsql += ",TblEmpleados.StrSucursal" & vbCrLf
			Strsql += ",TblEmpleados.StrCCosto" & vbCrLf
			Strsql += ",TblEmpleados.StrSubCCosto" & vbCrLf
			Strsql += "," & intBase & vbCrLf
			Strsql += "FROM TblEmpleados " & vbCrLf
			Strsql += "WHERE StrIdEmpleado = '" & PEmpleado & "'" & vbCrLf
			If intValor > 0 Then
				'If Ctrl_GeneralNomina.ValidaNovedad(PstrEmpleado, PStrConcepto, AgnoActual, PeriodoActual) = False Then
				If Ctrl_GeneralNomina.ValidaNovedad(PEmpleado, PStrConcepto, AgnoActual, PeriodoActual, obj_variables_globales) = False Then
					Cl_Funciones.EjecutaInstruccion(Strsql, 0, obj_variables_globales)
				End If
			End If
		Next


	End Sub

	Private Sub Liquidacion12(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim PeriodosAno1 As Short = Cl_VariablesGlobales.PeriodosAno1
		Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
		Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
		Dim GIntDiasCalendario As Short = Cl_VariablesGlobalesNomina.GIntDiasCalendario
		Dim gIntMes As Integer = Cl_VariablesGlobalesNomina.gIntMes
		Dim GintSalarioMinimo As Double = Cl_VariablesGlobalesNomina.GintSalarioMinimo
		Dim NroSalariosTope1 As Integer = Cl_VariablesGlobalesNomina.NroSalariosTope1
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
			gIntMes = obj_variables_globales.gIntMes
			GintSalarioMinimo = obj_variables_globales.GintSalarioMinimo
			NroSalariosTope1 = obj_variables_globales.NroSalariosTope1
		End If
		' Borra las novedades ya liquidadas tipo 12
		Dim Strsql As String
		Dim StrCondicion As String
		StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblEmpleados.StrSucursal", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblEmpleados.StrCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblEmpleados.StrSubCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblEmpleados.StrIdEmpleado", obj_variables_globales)


		Strsql = "DELETE TblLiquidacion" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
		Strsql += "Where intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And intAno = " & AgnoActual & vbCrLf
		Strsql += "AND intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "And StrConcepto in (Select StrIdConcepto From TblConceptosNom Where intFormaLiquida = 12)" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		' elimina los datos temporales
		Strsql = "DELETE  FROM TmpTemporal" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'Saca El valor de la sumatoria de conceptos para mirar la base



		Strsql = "INSERT INTO TmpTemporal ( IntAno, intPeriodo, StrEmpleado, StrConcepto, intValor, IntHorasDia )" & vbCrLf
		Strsql += "SELECT " & AgnoActual & " AS Expr1, " & PeriodoActual & " AS Expr2, qryAcumulados.StrEmpleado, TblConceptosNom.StrIdConcepto, Sum(QryAcumulados.intValor4) AS SumaDeintValor4, TblEmpleados.IntHorasDia" & vbCrLf
		Strsql += "FROM TblConceptosNom, TblEmpleados" & vbCrLf
		Strsql += "INNER JOIN QryAcumulados ON TblEmpleados.StrIdEmpleado = QryAcumulados.StrEmpleado" & vbCrLf

		Strsql += "Where QryAcumulados.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And QryAcumulados.IntMes = " & gIntMes & vbCrLf
		Strsql += "And QryAcumulados.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "And TblConceptosNom.intFormaLiquida = 12" & vbCrLf
		Strsql += "GROUP BY QryAcumulados.StrEmpleado, TblConceptosNom.StrIdConcepto, TblEmpleados.IntHorasDia;" & vbCrLf


		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		Strsql = "Update TmpTemporal" & vbCrLf
		Strsql += "Set IntValor = " & GintSalarioMinimo * NroSalariosTope1 & vbCrLf
		Strsql += "Where IntValor > " & GintSalarioMinimo * NroSalariosTope1 & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		'Calcula el valor para los conceptos tipo 6 y los lleva a las Liquidacion

		Strsql = " INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TmpTemporal.IntAno, TmpTemporal.IntPeriodo, TmpTemporal.StrEmpleado,TblEmpleados.IntContratoActual, TblConceptosNom.StridConcepto, [IntRecargo]*[TmpTemporal].[intvalor] AS Expr1, TblEmpleados.StrSucursal, TblEmpleados.StrCCosto, TblEmpleados.StrSubCCosto,TmpTemporal.intvalor" & vbCrLf
		Strsql += "FROM TmpTemporal" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TmpTemporal.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TmpTemporal.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf

		Strsql += "WHERE TblConceptosNom.intFormaLiquida=12" & vbCrLf
		'Strsql = Strsql & " And TmpTemporal.intValor  > TblConceptosNom.intbase"
		Strsql += "AND TblConceptosNom.IntLiquidaPorEmpleado=0" & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'Calcula el valor para los conceptos tipo 6 y los lleva a las Liquidacion por Empleado




		Strsql = "INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TmpTemporal.IntAno, TmpTemporal.IntPeriodo, TmpTemporal.StrEmpleado,TblEmpleados.IntContratoActual, TmpTemporal.StrConcepto, [IntRecargo]*[TmpTemporal].[intvalor] AS Expr1, TblEmpleados.StrSucursal, TblEmpleados.StrCCosto, TblEmpleados.StrSubCCosto,TmpTemporal.intvalor" & vbCrLf
		'Strsql += "FROM (TblEmpleados INNER JOIN (TblConceptosNom INNER JOIN (TblCalendarioNom INNER JOIN TmpTemporal ON (TblCalendarioNom.IntAno = TmpTemporal.IntAno) AND (TblCalendarioNom.IntPeriodo = TmpTemporal.IntPeriodo)) ON TblConceptosNom.StrIdConcepto = TmpTemporal.StrConcepto) ON TblEmpleados.StrIdEmpleado = TmpTemporal.StrEmpleado) INNER JOIN TblConceptoEmpleado ON (TblEmpleados.StrIdEmpleado = TblConceptoEmpleado.StrEmpleado) AND (TblConceptosNom.StrIdConcepto = TblConceptoEmpleado.StrConcepto)" & vbCrLf
		Strsql += "FROM TmpTemporal" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TmpTemporal.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		'Strsql += "INNER JOIN TblCalendarioNom ON TmpTemporal.IntAno = TblCalendarioNom.IntAno AND TmpTemporal.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados   ON TmpTemporal.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblConceptoEmpleado ON TblEmpleados.StrIdEmpleado = TblConceptoEmpleado.StrEmpleado AND TblConceptosNom.StrIdConcepto = TblConceptoEmpleado.StrConcepto" & vbCrLf
		Strsql += "WHERE TblConceptosNom.intFormaLiquida=12" & vbCrLf
		'Strsql = Strsql & " AND TmpTemporal.intValor > TblConceptosNom.intbase "
		Strsql += "AND TblConceptosNom.IntLiquidaPorEmpleado=1" & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf


		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)




	End Sub
	Private Sub Liquidacion13(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim PeriodosAno1 As Short = Cl_VariablesGlobales.PeriodosAno1
		Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
		Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
		Dim GIntDiasCalendario As Short = Cl_VariablesGlobalesNomina.GIntDiasCalendario
		Dim gIntMes As Integer = Cl_VariablesGlobalesNomina.gIntMes
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
			gIntMes = obj_variables_globales.gIntMes
		End If


		' Borra las novedades ya liquidadas tipo 13
		Dim Strsql As String
		Dim StrCondicionE As String
		StrCondicionE = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblEmpleados.StrSucursal", obj_variables_globales)
		StrCondicionE += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblEmpleados.StrCCosto", obj_variables_globales)
		StrCondicionE += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblEmpleados.StrSubCCosto", obj_variables_globales)
		StrCondicionE += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblEmpleados.StrIdEmpleado", obj_variables_globales)


		Dim StrCondicionL As String
		StrCondicionL = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblLiquidacion.StrSucursal", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblLiquidacion.StrCCosto", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblLiquidacion.StrSubCCosto", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)


		Strsql = "DELETE TblLiquidacion" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
		Strsql += "Where intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And intAno = " & AgnoActual & vbCrLf
		Strsql += "AND intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicionL & vbCrLf
		Strsql += "And StrConcepto in (Select StrIdConcepto From TblConceptosNom Where intFormaLiquida = 13)" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		' elimina los datos temporales
		Strsql = "DELETE  FROM TmpTemporal" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'Saca El valor de la sumatoria de conceptos para mirar la base


		Strsql = "INSERT INTO TmpTemporal ( IntAno, intPeriodo, StrEmpleado, StrConcepto, intValor, IntHorasDia )" & vbCrLf
		Strsql += "SELECT " & AgnoActual & " AS Expr1, " & PeriodoActual & " AS Expr2, QryAcumulados.StrEmpleado, TblConceptosNom.StrIdConcepto, Sum(QryAcumulados.intValor4) AS SumaDeintValor4, TblEmpleados.IntHorasDia" & vbCrLf
		Strsql += "FROM TblConceptosNom"
		Strsql += ", TblEmpleados "
		Strsql += "INNER JOIN QryAcumulados ON TblEmpleados.StrIdEmpleado = QryAcumulados.StrEmpleado" & vbCrLf
		Strsql += "Where QryAcumulados.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And QryAcumulados.IntMes = " & gIntMes & vbCrLf
		Strsql += StrCondicionE & vbCrLf
		Strsql += "And TblConceptosNom.intFormaLiquida = 13" & vbCrLf
		Strsql += "GROUP BY QryAcumulados.StrEmpleado, TblConceptosNom.StrIdConcepto, TblEmpleados.IntHorasDia;" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'Calcula el valor para los conceptos tipo 6 y los lleva a las Liquidacion

		Strsql = " INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, StrSucursal, StrCCosto, StrSubCCosto,Intbase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TmpTemporal.IntAno, TmpTemporal.IntPeriodo, TmpTemporal.StrEmpleado,TblEmpleados.IntContratoActual, TblConceptosNom.StridConcepto, [IntRecargo]*[TmpTemporal].[intvalor] AS Expr1, TblEmpleados.StrSucursal, TblEmpleados.StrCCosto, TblEmpleados.StrSubCCosto,TmpTemporal.intvalor" & vbCrLf
		Strsql += "FROM TmpTemporal " & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TblEmpleados.StrIdEmpleado = TmpTemporal.StrEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblConceptosNom.StrIdConcepto = TmpTemporal.StrConcepto" & vbCrLf

		'Strsql += "FROM TblEmpleados INNER JOIN (TblConceptosNom INNER JOIN (TblCalendarioNom INNER JOIN TmpTemporal ON (TblCalendarioNom.IntPeriodo = TmpTemporal.IntPeriodo) AND (TblCalendarioNom.IntAno = TmpTemporal.IntAno)) ON TblConceptosNom.StrIdConcepto = TmpTemporal.StrConcepto) ON TblEmpleados.StrIdEmpleado = TmpTemporal.StrEmpleado" & vbCrLf
		Strsql += "WHERE TblConceptosNom.intFormaLiquida=13" & vbCrLf
		Strsql += "And TmpTemporal.intValor  > TblConceptosNom.intbase" & vbCrLf
		Strsql += "AND TblConceptosNom.IntLiquidaPorEmpleado=0" & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'Calcula el valor para los conceptos tipo 6 y los lleva a las Liquidacion por Empleado




		Strsql = " INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TmpTemporal.IntAno, TmpTemporal.IntPeriodo, TmpTemporal.StrEmpleado,TblEmpleados.IntContratoActual, TmpTemporal.StrConcepto, [IntRecargo]*[TmpTemporal].[intvalor] AS Expr1, TblEmpleados.StrSucursal, TblEmpleados.StrCCosto, TblEmpleados.StrSubCCosto,TmpTemporal.intvalor" & vbCrLf
		Strsql += "FROM TmpTemporal " & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TblEmpleados.StrIdEmpleado = TmpTemporal.StrEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblConceptosNom.StrIdConcepto = TmpTemporal.StrConcepto" & vbCrLf
		'Strsql += "INNER JOIN TblCalendarioNom ON TblCalendarioNom.IntAno = TmpTemporal.IntAno AND TblCalendarioNom.IntPeriodo = TmpTemporal.IntPeriodo"
		Strsql += "INNER JOIN TblConceptoEmpleado ON TblEmpleados.StrIdEmpleado = TblConceptoEmpleado.StrEmpleado AND TblConceptosNom.StrIdConcepto = TblConceptoEmpleado.StrConcepto" & vbCrLf
		Strsql += "WHERE TblConceptosNom.intFormaLiquida=13" & vbCrLf
		Strsql += "AND TmpTemporal.intValor > TblConceptosNom.intbase " & vbCrLf
		Strsql += "AND TblConceptosNom.IntLiquidaPorEmpleado=1" & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)




	End Sub


	Private Sub Liquidacion19(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		'Promedio Dominical
		' Borra las novedades ya liquidadas tipo 19
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
		End If

		Dim Strsql As String
		Dim StrCondicion1 As String
		Dim Concepto As String
		Concepto = Cl_FuncionesBD.GetConceptoNomFormaLiquida(19, obj_variables_globales)
		If Concepto = Nothing Then
			Exit Sub

		End If

		StrCondicion1 = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblEmpleados.StrSucursal", obj_variables_globales)
		StrCondicion1 += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblEmpleados.StrCCosto", obj_variables_globales)
		StrCondicion1 += Cl_FuncionesBD.GetCondCombo(CboSubCCosto, "TblEmpleados.StrSubCCosto", obj_variables_globales)
		StrCondicion1 += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblEmpleados.StrIdEmpleado", obj_variables_globales)


		Strsql = "DELETE TblLiquidacion" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
		Strsql += "Where intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And intAno = " & AgnoActual & vbCrLf
		Strsql += "AND intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicion1 & vbCrLf
		Strsql += "And StrConcepto in (Select StrIdConcepto From TblConceptosNom Where intFormaLiquida = 19)" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		Dim Festivos() As Date
		Dim j As Integer
		Dim Fecha As Date
		Dim FechaI As Date
		Dim FechaF As Date

		Festivos = Cl_FuncionesFecha.GetFestivosPeriodoNom(AgnoActual, PeriodoActual, obj_variables_globales)
		For j = 0 To UBound(Festivos)
			Fecha = Festivos(j)

			FechaF = Cl_FuncionesFecha.ProximoDomingo(Fecha)
			'FechaF = Cl_FuncionesFecha.SumaFecha(FechaF, DateInterval.Day, -1)


			FechaI = Cl_FuncionesFecha.SumaFecha(FechaF, DateInterval.Day, -6)
			InsertaPromedioDia(Fecha, FechaI, FechaF, Concepto, StrCondicion1, obj_variables_globales)

		Next




		' elimina los datos temporales
		Strsql = "DELETE  FROM TmpTemporal" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'Saca El valor de la sumatoria de conceptos para mirar la base










	End Sub

	Private Sub InsertaPromedioDia(ByVal PFecha As Date, ByVal PFechaI As Date, ByVal PFechaF As Date, ByVal PConcepto As String, ByVal PCondicion As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim StrSql As String
		Dim DiasBase As Integer
		Dim DiasResta As Integer
		DiasBase = 6
		DiasResta = 0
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
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If

		Dim Festivos() As Date

		Festivos = Cl_FuncionesFecha.GetFestivosEntreFechasNom(PFechaI, PFechaF, True)
		Try
			DiasResta = Festivos.Length
		Catch ex As Exception
			DiasResta = 0
		End Try
		DiasBase = DiasBase - DiasResta


		StrSql = "INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto,IntDocumento,DatFecha, intValor, StrSucursal, StrCCosto, StrSubCCosto)" & vbCrLf
		StrSql += "Select IntEmpresa"
		StrSql += ",IntAno"
		StrSql += ",IntPeriodo"
		StrSql += ",StrEmpleado"
		StrSql += ",intContrato"
		StrSql += ",'" & PConcepto & "'"
		StrSql += ",intdocumento"
		StrSql += ",'" & PFecha & "'"
		'StrSql += ",Avg(intValor) "
		'StrSql += ",Sum(intValor) / 6 "
		StrSql += ",Sum(intValor) / (" & DiasBase & " * 8) * 8" & vbCrLf
		StrSql += ",TblEmpleados.StrSucursal"
		StrSql += ",TblEmpleados.StrCCosto"
		StrSql += ",TblEmpleados.StrSubCCosto" & vbCrLf


		StrSql += "From QryLiquidacionFecha" & vbCrLf
		StrSql += "Inner join TblEmpleados on QryLiquidacionFecha.strEmpleado = tblEmpleados.stridEmpleado" & vbCrLf
		StrSql += "Where intEmpresa = " & EmpresaActual & vbCrLf
		StrSql += "And intAno = " & AgnoActual & vbCrLf
		StrSql += "AND intPeriodo = " & PeriodoActual & vbCrLf
		StrSql += "AND DatFecha >= '" & PFechaI & "'" & vbCrLf
		StrSql += "AND DatFecha < '" & PFechaF & "'" & vbCrLf
		StrSql += "and IntDocumento <> '0'" & vbCrLf
		StrSql += "And DatFecha <> '" & PFecha & "'" & vbCrLf
		StrSql += "And DatFecha not in (" & vbCrLf
		StrSql += "SELECT DatFecha" & vbCrLf
		StrSql += "From TblFestivos)" & vbCrLf


		StrSql += PCondicion & vbCrLf
		StrSql += "Group By IntEmpresa,IntAno,IntPeriodo,StrEmpleado,intContrato,intdocumento" & vbCrLf
		StrSql += ",TblEmpleados.StrSucursal"
		StrSql += ",TblEmpleados.StrCCosto"
		StrSql += ",TblEmpleados.StrSubCCosto" & vbCrLf
		'Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento",obj_variables_globales) & ")" & vbCrLf

		Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)
	End Sub
	Private Function ActualizaBancoConsecutivo(ByRef PstrBanco As String, ByRef PintConsecutivo As Short, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Integer
		Dim Strsql As String
		Strsql = "Update TblBancos Set IntConsecutivo = " & PintConsecutivo
		Strsql = Strsql & " Where StrIdBanco = '" & PstrBanco & "'"

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

	End Function


	Private Function ActualizaConsecutivodelBanco(Forma As Form, ByRef PstrBanco As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Integer
		Dim Cmd As New Cl_EjecutarSQL
		Dim Dt As New DataTable
		Dim j As Integer
		Dim Strsql As String
		Strsql = "Update TblBancos Set IntConsecutivo = IntConsecutivo + 1"
		Strsql = Strsql & " Where StrIdBanco = '" & PstrBanco & "'"
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		ActualizaConsecutivodelBanco = 0
		Strsql = "select IntConsecutivo  from tblBancos "
		Strsql = Strsql & " Where StrIdBanco = '" & PstrBanco & "'"
		Dt = Cmd.SelectSql(Strsql)
		For j = 0 To Dt.Rows.Count - 1


			ActualizaConsecutivodelBanco = Dt.Rows(j).Item(0)
		Next
	End Function
	Public Function BancoConsecutivo(ByRef PstrBanco As String) As Integer
		Dim Strsql As String
		Strsql = "select IntConsecutivo  from tblBancos "
		Strsql = Strsql & " Where StrIdBanco = '" & PstrBanco & "'"
		Return Cl_VariablesGlobales.RetornaSql(Strsql)
	End Function

	Private Function ValidarContratos(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim Strsql As String
		ValidarContratos = True
		Strsql = "SELECT TblEmpleados.StrIdEmpleado, TblEmpleados.StrNombre, TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += "FROM TblEmpleados "
		Strsql += "LEFT JOIN TblEmpleadosContratos ON TblEmpleados.IntContratoActual = TblEmpleadosContratos.Intcontrato AND TblEmpleados.StrIdEmpleado = TblEmpleadosContratos.StrEmpleado" & vbCrLf
		Strsql += "WHERE TblEmpleadosContratos.StrEmpleado Is Null" & vbCrLf
		Strsql += "And TblEmpleados.StrIdEmpleado <> '0'" & vbCrLf
		Dim Msg As String
		Msg = "Los Siguientes Empleados Presentan Inconsistencia en el Contrato Favor Corregir y repetir el proceso" & vbCrLf
		Msg = Msg & vbCrLf

		If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, Msg, True, obj_variables_globales) = False Then
			'Cl_Funciones.PararBarraProgreso()
			ValidarContratos = False
		End If

	End Function
	Private Sub ResumirDetalleDelTurno(ByVal PintTurno As Short, ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, PDias As Double, PActualiza As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim IntHorasOD As Double
		Dim IntHorasON As Double
		Dim IntHorasED As Double
		Dim IntHorasEN As Double
		Dim IntHorasFD As Double
		Dim IntHorasFN As Double
		Dim IntHorasEFD As Double
		Dim IntHorasEFN As Double
		Dim intHorasDia As Double
		Dim IntHorasTra As Double
		Dim IntDiasFestivos As Short
		Dim IntDiasCompensa As Short
		Dim BytTrabajaFestivos As Byte
		Dim BytCompensaFestivos As Byte
		Dim PDatHoraI As String
		Dim PdatHoraF As String
		Try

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
				EmpresaActual = obj_variables_globales.EmpresaActual
				AgnoActual = obj_variables_globales.AgnoActual
				PeriodoActual = obj_variables_globales.PeriodoActual
				IdAplicativo = obj_variables_globales.IdAplicativo
				PeriodosAno1 = obj_variables_globales.PeriodosAno1
				FechaInicial = obj_variables_globales.FechaInicial
				FechaFinal = obj_variables_globales.FechaFinal
				GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
			End If


			PDatHoraI = Ctrl_GeneralNomina.TurnoHoraI(PintTurno, obj_variables_globales)
			PdatHoraF = Ctrl_GeneralNomina.TurnoHoraF(PintTurno, obj_variables_globales)
			If PDatHoraI > PdatHoraF Then
				PDatHoraI = CDate(Today & " " & PDatHoraI)
				PdatHoraF = CDate(System.DateTime.FromOADate(Today.ToOADate + 1) & " " & PdatHoraF)
			End If




			IntDiasFestivos = Cl_FuncionesBD.GetCalendarioNomCampoInteger(AgnoActual, PeriodoActual, "IntFestivos", obj_variables_globales)

			intHorasDia = Ctrl_GeneralNomina.TurnoHorasBase(PintTurno, obj_variables_globales)
			BytTrabajaFestivos = Ctrl_GeneralNomina.GetTurnoCampoByte(PintTurno, "IntTrabajaFestivos", obj_variables_globales)
			BytCompensaFestivos = Ctrl_GeneralNomina.GetTurnoCampoByte(PintTurno, "IntCompensaFestivos", obj_variables_globales)

			'IntDiasCalendario = CalendarioDias(AgnoActual, PeriodoActual)



			IntHorasOD = 0
			IntHorasON = 0


			'PdatFecha = Year(PdatHoraI) & "-" & Month(PdatHoraI) & "-" & Day(PdatHoraI)



			'IntHorasOD1 = Ctrl_GeneralNomina.TurnoHorasDiurnas(PintTurno)
			IntHorasOD = Ctrl_GeneralNomina.TurnoHoras(PintTurno, obj_variables_globales)
			'IntHorasON = Cl_FuncionesFecha.HorasNocturnas(PDatHoraI, PdatHoraF)
			IntHorasON = Ctrl_GeneralNomina.TurnoHorasNocturnas(PintTurno, obj_variables_globales)



			If Cl_FuncionesFecha.DiaFestivo(PDatHoraI, False, False, obj_variables_globales) = True Then
				'    PintHorasAc = TiempoDiaEmpleado(PstrEmpleado, PdatFecha, "FN")
				'    PintHorasFN = HorasNocturnas1(PdatHoraI, PdatHoraF) + HorasNocturnas2(PdatHoraI, PdatHoraF)
				'    PintHorasFN = PintHorasFN + PintHorasAc

			Else
				'    PintHorasAc = TiempoDiaEmpleado(PstrEmpleado, PdatFecha, "ON")

				'PintHorasON = PintHorasON + PintHorasAc

			End If

			If BytTrabajaFestivos = 1 Then
				IntHorasFD = Cl_FuncionesFecha.HorasDiurnas(PDatHoraI, PdatHoraF, obj_variables_globales)
				IntHorasFN = Cl_FuncionesFecha.HorasNocturnas(PDatHoraI, PdatHoraF, obj_variables_globales)
			End If

			If IntHorasOD <> intHorasDia And IntHorasOD > 0 Then
				IntHorasOD = intHorasDia
			End If

			If IntHorasON > 0 And IntHorasON <> intHorasDia Then
				IntHorasON = intHorasDia
			End If

			If IntHorasOD > intHorasDia Then
				IntHorasTra = IntHorasOD
				IntHorasOD = intHorasDia
				IntHorasED = IntHorasTra - IntHorasOD
				If IntHorasON > 0 Then
					IntHorasEN = IntHorasON
					IntHorasON = 0
				End If
			End If

			If IntHorasFD > intHorasDia Then
				IntHorasTra = IntHorasFD
				IntHorasFD = intHorasDia
				IntHorasEFD = IntHorasTra - IntHorasFD
				If IntHorasFN > 0 Then
					IntHorasEFN = IntHorasFN
					IntHorasFN = 0
				End If
			End If
			IntDiasCompensa = 0
			If BytTrabajaFestivos = 0 Then
				IntDiasFestivos = 0
			Else
				If BytCompensaFestivos = 0 Then
					IntDiasCompensa = IntDiasFestivos
				End If
			End If

			IntHorasOD = IntHorasOD * (PDias + IntDiasCompensa - IntDiasFestivos)
			IntHorasED = IntHorasED * (PDias + IntDiasCompensa - IntDiasFestivos)
			IntHorasON = IntHorasON * (PDias + IntDiasCompensa - IntDiasFestivos)
			IntHorasEN = IntHorasEN * (PDias + IntDiasCompensa - IntDiasFestivos)

			IntHorasFD = IntHorasFD * (IntDiasFestivos)
			IntHorasFN = IntHorasFN * (IntDiasFestivos)
			IntHorasEFD = IntHorasEFD * (IntDiasFestivos)
			IntHorasEFN = IntHorasEFN * (IntDiasFestivos)



			Call CreaNovedadTurno(PintTurno, "OD", IntHorasOD, CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, PActualiza, obj_variables_globales)
			Call CreaNovedadTurno(PintTurno, "ED", IntHorasED, CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, PActualiza, obj_variables_globales)
			Call CreaNovedadTurno(PintTurno, "ON", IntHorasON, CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, PActualiza, obj_variables_globales)
			Call CreaNovedadTurno(PintTurno, "EN", IntHorasEN, CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, PActualiza, obj_variables_globales)
			Call CreaNovedadTurno(PintTurno, "FD", IntHorasFD, CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, PActualiza, obj_variables_globales)
			Call CreaNovedadTurno(PintTurno, "FN", IntHorasFN, CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, PActualiza, obj_variables_globales)
			Call CreaNovedadTurno(PintTurno, "EFD", IntHorasEFD, CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, PActualiza, obj_variables_globales)
			Call CreaNovedadTurno(PintTurno, "EFN", IntHorasEFN, CboSucursal, CboCCosto, CboSubCCosto, CboEmpleado, PActualiza, obj_variables_globales)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub


	Private Sub CreaNovedadTurno(ByVal PintTurno As Short, ByRef PConcepto As String, ByRef PintHoras As Double, ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, PActualiza As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Try

			'Validacion Happgi
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
			Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
			Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
			Dim PeriodosAno1 As Short = Cl_VariablesGlobales.PeriodosAno1
			Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
			Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
				AgnoActual = obj_variables_globales.AgnoActual
				PeriodoActual = obj_variables_globales.PeriodoActual
				IdAplicativo = obj_variables_globales.IdAplicativo
				PeriodosAno1 = obj_variables_globales.PeriodosAno1
				FechaInicial = obj_variables_globales.FechaInicial
				FechaFinal = obj_variables_globales.FechaFinal
			End If

			If PintHoras = 0 And PConcepto <> "OD" Then
				Exit Sub
			End If

			Dim PStrConcepto As String
			Dim Strsql As String

			Dim StrCondicion As String
			StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "StrSucursal", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "StrCCosto", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "StrSubCCosto", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrEmpleado", obj_variables_globales)

			PStrConcepto = Ctrl_GeneralNomina.EmpresaConcepto(EmpresaActual, PConcepto, 1, obj_variables_globales)






			'Strsql1 = "INSERT INTO TblNovedadesp ( IntAno, IntPeriodo, StrEmpleado,IntContrato, Strconcepto, IntDocumento, intHoras, IntOrigen,StrSucursal,StrCCosto,StrSubCCosto )" & vbCrLf
			Strsql = "SELECT " & EmpresaActual & vbCrLf
			Strsql += "," & AgnoActual & vbCrLf
			Strsql += "," & PeriodoActual & vbCrLf
			Strsql += ",StrIdEmpleado " & vbCrLf
			Strsql += ",IntContratoActual " & vbCrLf
			Strsql += ",'" & PStrConcepto & "'" & vbCrLf
			Strsql += ",0" & vbCrLf
			'Strsql += ",'" & Date.Now & "'" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",1" & vbCrLf
			Strsql += ",StrSucursal " & vbCrLf
			Strsql += ",StrCcosto " & vbCrLf
			Strsql += ",StrSubCcosto " & vbCrLf
			Strsql += "," & PintHoras & " AS Expr5 " & vbCrLf
			Strsql += "," & PintHoras & " AS Expr5 " & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",1" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += "From TblEmpleados" & vbCrLf
			Strsql += "INNER JOIN TblEmpleadosContratos On TblEmpleados.StrIdEmpleado = TblEmpleadosContratos.StrEmpleado and TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato" & vbCrLf
			Strsql += " INNER JOIN  TblRegimenLab ON TblEmpleados.IntRegimen = TblRegimenLab.IntIdRegimen" & vbCrLf
			Strsql += "Where IntTurno = " & PintTurno & vbCrLf
			Strsql += "And  TblRegimenLab.IntLiquidaSalario=1 " & vbCrLf
			Strsql += StrCondicion & vbCrLf
			Strsql += "And  IntEmpresaE =" & EmpresaActual & vbCrLf
			Strsql += "And StrIdEmpleado not in(select StrEmpleado "
			Strsql += "From TblNovedadesP" & vbCrLf
			Strsql += "Inner Join TblEmpleados on TblNovedadesP.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "where TblNovedadesP.IntEmpresa =" & EmpresaActual & vbCrLf
			Strsql += "And intano =" & AgnoActual & vbCrLf
			Strsql += "And intPeriodo= " & PeriodoActual & vbCrLf
			Strsql += "And IntContrato=TblEmpleados.IntContratoActual" & vbCrLf
			Strsql += "And StrConcepto= '" & PStrConcepto & "'" & vbCrLf
			Strsql += "And IntDocumento =0)" & vbCrLf
			Strsql += "And TblEmpleadosContratos.datFecIngreso <= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal", obj_variables_globales) & "'" & vbCrLf
			Strsql += "And TblEmpleadosContratos.IntEstado = 1" & vbCrLf

			Cl_FuncionesBD.TblNovedadesPInsertar(Strsql, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, obj_variables_globales)

			If PActualiza = 1 Then
				Call Cl_FuncionesBD.ActualizarNovedadP(CboEmpleado, PStrConcepto, PDocumento, PintHoras, 0, obj_variables_globales)
			End If


			Strsql = "SELECT " & EmpresaActual & vbCrLf
			Strsql += "," & AgnoActual & vbCrLf
			Strsql += "," & PeriodoActual & vbCrLf
			Strsql += ",StrIdEmpleado " & vbCrLf
			Strsql += ",IntContratoActual " & vbCrLf
			Strsql += ",'" & PStrConcepto & "' AS Expr3" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",1" & vbCrLf
			'Strsql += ",'" & Date.Now & "'" & vbCrLf
			Strsql += ",StrSucursal " & vbCrLf
			Strsql += ",StrCcosto " & vbCrLf
			Strsql += ",StrSubCcosto " & vbCrLf
			Strsql += "  ,   (CASE when month (TblEmpleadosContratos.DatFecRetiro) = 2  then
                                   Case
                                          when day(TblEmpleadosContratos.DatFecRetiro)='28' then (datediff(day,'" & FechaInicial & "',TblEmpleadosContratos.DatFecRetiro ) +3) * TblEmpleados.IntHorasDia
                                          when day(TblEmpleadosContratos.DatFecRetiro)='29' then (datediff(day,'" & FechaInicial & "',TblEmpleadosContratos.DatFecRetiro ) +2) * TblEmpleados.IntHorasDia
                                   Else (datediff(day,'" & FechaInicial & "',TblEmpleadosContratos.DatFecRetiro ) +1) * TblEmpleados.IntHorasDia
                                   End
                                   else (datediff(day,'" & FechaInicial & "',TblEmpleadosContratos.DatFecRetiro ) +1) * TblEmpleados.IntHorasDia

            End) As horas " & vbCrLf

			Strsql += "  ,   (CASE when month (TblEmpleadosContratos.DatFecRetiro) = 2  then
                                   Case
                                          when day(TblEmpleadosContratos.DatFecRetiro)='28' then (datediff(day,'" & FechaInicial & "',TblEmpleadosContratos.DatFecRetiro ) +3) * TblEmpleados.IntHorasDia
                                          when day(TblEmpleadosContratos.DatFecRetiro)='29' then (datediff(day,'" & FechaInicial & "',TblEmpleadosContratos.DatFecRetiro ) +2) * TblEmpleados.IntHorasDia
                                   Else (datediff(day,'" & FechaInicial & "',TblEmpleadosContratos.DatFecRetiro ) +1) * TblEmpleados.IntHorasDia
                                   End
                                   else                                    (datediff(day,'" & FechaInicial & "',TblEmpleadosContratos.DatFecRetiro ) +1) * TblEmpleados.IntHorasDia
            End) As horas2 " & vbCrLf

			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",1" & vbCrLf
			Strsql += ",0" & vbCrLf

			Strsql += "From TblEmpleados" & vbCrLf
			Strsql += "INNER JOIN TblEmpleadosContratos On TblEmpleados.StrIdEmpleado = TblEmpleadosContratos.StrEmpleado and TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato" & vbCrLf
			Strsql += " INNER JOIN  TblRegimenLab ON TblEmpleados.IntRegimen = TblRegimenLab.IntIdRegimen" & vbCrLf
			Strsql += "Where IntTurno = " & PintTurno & vbCrLf
			Strsql += "And  IntEmpresaE =" & EmpresaActual & vbCrLf
			Strsql += "And  TblRegimenLab.IntLiquidaSalario=1 " & vbCrLf
			Strsql += StrCondicion & vbCrLf
			Strsql += "And StrIdEmpleado not in(select StrEmpleado "
			Strsql += "From TblNovedadesP" & vbCrLf
			Strsql += "Inner Join TblEmpleados on TblNovedadesP.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "where TblNovedadesP.IntEmpresa =" & EmpresaActual & vbCrLf
			Strsql += "And intano =" & AgnoActual & vbCrLf
			Strsql += "And intPeriodo= " & PeriodoActual & vbCrLf
			Strsql += "And IntContrato=TblEmpleados.IntContratoActual" & vbCrLf
			Strsql += "And StrConcepto= '" & PStrConcepto & "'" & vbCrLf
			Strsql += "And IntDocumento =0)" & vbCrLf
			Strsql += "And TblEmpleadosContratos.DatFecRetiro >= '" & FechaInicial & "'" & vbCrLf
			Strsql += "And TblEmpleadosContratos.DatFecRetiro <= '" & FechaFinal & "'" & vbCrLf
			Strsql += "And TblEmpleadosContratos.IntEstado = 0" & vbCrLf
			Strsql += "And TblEmpleados.IntEmpresaE = " & EmpresaActual & vbCrLf

			Cl_FuncionesBD.TblNovedadesPInsertar(Strsql, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, obj_variables_globales)


		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub


	Public Sub GeneraVacaciones(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Empleado As String
		Dim Cmd As New Cl_EjecutarSQL
		Dim Dt As New DataTable
		Dim j As Integer
		Dim Strsql As String
		Dim StrCondicion As String
		StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "StrSucursal", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "StrCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "StrSubCCosto")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrIdEmpleado", obj_variables_globales)

		'UPGRADE_WARNING: Screen propiedad Screen.MousePointer tiene un nuevo comportamiento. Haga clic aquí para obtener más información: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6BA9B8D2-2A32-4B6E-8D36-44949974A5B4"'
		System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
		Strsql = "select StrIdEmpleado as Empleado" & vbCrLf
		Strsql += "from TblEmpleados" & vbCrLf
		Strsql += "Where IntEstado = 1" & vbCrLf
		Strsql += StrCondicion

		Dt = Cmd.SelectSql(Strsql)
		For j = 0 To Dt.Rows.Count - 1
			'Empleado = Dt.Rows(j).Item(0)
			Empleado = Dt.Rows(j).Item("Empleado")
			If Empleado = "8005097" Then
				Empleado = Empleado

			End If
			'Cl_FuncionesBD.CreaVacaciones(Empleado, obj_variables_globales)

		Next

	End Sub
	'Private Function Novedades() As Double
	'    Dim Strsql As String
	'    Strsql = "Select count(*) from tblnovedadesP" & vbCrLf
	'    Strsql += "Where IntAno = " & AgnoActual & vbCrLf
	'    Strsql += "And Intperiodo= " & PeriodoActual & vbCrLf
	'    Return Cl_VariablesGlobales.RetornaSql(Strsql)


	'End Function
	Public Function BorraLiquidacion(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim StrSql As String
		Dim StrCondicion As String
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
		End If

		StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblLiquidacion.StrSucursal", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblLiquidacion.StrCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblLiquidacion.StrSubCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)

		' Borra la liquidacion ya generada
		Try
			StrSql = "DELETE TblLiquidacion" & vbCrLf
			StrSql += "From TblLiquidacion" & vbCrLf
			StrSql += "Inner Join TblEmpleados on TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			StrSql += "WHERE intEmpresa = " & EmpresaActual & vbCrLf
			StrSql += "And intAno = " & AgnoActual & vbCrLf
			StrSql += "And intPeriodo = " & PeriodoActual & vbCrLf
			StrSql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
			StrSql += StrCondicion
			If Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales) = "OK" Then
				Call CreaNetos("0", False, "0", CboSucursal, CboCCosto, CboSubCCosto1, CboEmpleado, True, obj_variables_globales)
				Return True
			Else
				Return False
			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try



	End Function
	Public Shared Sub LeerAcumuladoMes(ByVal CboEmpleado As HgiComboTabla, ByVal PPagos As Boolean, ByVal PDisminuye As Boolean, ByVal PDivideMeses As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim PAno As Integer
		Dim PMes As Integer
		Dim Contrato As Integer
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
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
			obj_variables_globales.gIntMes = Cl_FuncionesBD.GetCalendarioNomCampoInteger(AgnoActual, PeriodoActual, "IntMes", obj_variables_globales)
			PAno = obj_variables_globales.AgnoActual
			PMes = obj_variables_globales.gIntMes
		Else
			Cl_VariablesGlobalesNomina.gIntMes = Cl_FuncionesBD.GetCalendarioNomCampoInteger(AgnoActual, PeriodoActual, "IntMes", obj_variables_globales)
			PAno = AgnoActual
			PMes = Cl_VariablesGlobalesNomina.gIntMes
		End If





		If PDisminuye Then
			Cl_FuncionesFecha.DisminuyeMes(PAno, PMes)

		End If


		Dim PDatFechaI As Date
		Dim PDatFechaF As Date
		PDatFechaI = CDate(PAno & "-" & PMes & "-01")
		PDatFechaF = CDate(PAno & "-" & PMes & "-" & Cl_FuncionesFecha.DiasMes(PMes))

		If CboEmpleado.TxtClave.Text <> "*" Then
			Contrato = Cl_FuncionesBD.GetEmpleadoCampoInteger(CboEmpleado.TxtClave.Text, "IntContratoActual", obj_variables_globales)
		End If

		Call Ctrl_GeneralNomina.LeerAcumulados(CboEmpleado, Contrato, PPagos, 0, PDivideMeses, PDatFechaI, PDatFechaF, True, 0, obj_variables_globales)






	End Sub

	Public Sub New(PForma As Form)
		Forma = PForma
		FuncionesForms = New Cl_FuncionesForms(Forma)

	End Sub

	Public Sub New()
	End Sub

	Private Sub XLiquidacion10(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		' Borra las novedades ya liquidadas tipo 10
		Dim Strsql As String

		Dim StrCondicionL As String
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
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If

		StrCondicionL = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblEmpleados.StrSucursal")
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblEmpleados.StrCCosto")
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblEmpleados.StrSubCCosto")
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblEmpleados.StrIdEmpleado")

		Strsql = "DELETE TblLiquidacion" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
		Strsql += "Where intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And intAno = " & AgnoActual & vbCrLf
		Strsql += "AND intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicionL
		Strsql = Strsql & " And StrConcepto in (Select StrIdConcepto From TblConceptosNom Where intFormaLiquida = 10)"
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'Subsidio de Transporte Mensual
		'CreaSubTteHorasmes(CboSucursal, CboCCosto, CboSubCCosto1, CboEmpleado)

		' elimina los datos temporales
		Strsql = "DELETE  FROM TmpTemporal" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Strsql = "INSERT INTO TmpTemporal ( IntAno, intPeriodo, StrEmpleado, StrConcepto, intValor )" & vbCrLf
		Strsql += "SELECT TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, TblConceptos_1.intValor  AS SumaDeintValor" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblEmpleadosContratos ON TblEmpleadosContratos.strEmpleado= TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom ON TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa And TblLiquidacion.IntAno = TblCalendarioNom.IntAno And TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblLiqConceptos ON TblConceptosNom.StrIdConcepto = TblLiqConceptos.StrConceptoLiq" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StrIdConcepto" & vbCrLf
		Strsql += "Where TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicionL
		Strsql += "and TblConceptos_1.intFormaLiquida=10 " & vbCrLf
		Strsql += "And TblEmpleados.IntSalarioIntegral = 0" & vbCrLf
		Strsql += "And TblEmpleadosContratos.IntSalarioActual <= TblConceptos_1.IntBase" & vbCrLf
		Strsql += "GROUP BY TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, TblConceptos_1.intFormaLiquida,TblConceptos_1.intValor" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Strsql = "INSERT INTO TmpTemporal ( IntAno, intPeriodo, StrEmpleado, StrConcepto, intValor )" & vbCrLf
		Strsql += "SELECT TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, TblConceptos_1.intValor AS SumaDeintValor" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblEmpleadosContratos ON TblEmpleadosContratos.strEmpleado= TblEmpleados.StrIdEmpleado and TblEmpleadosContratos.IntContrato= TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom ON TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa And TblLiquidacion.IntAno = TblCalendarioNom.IntAno And TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblLiqConceptos ON TblConceptosNom.StrIdConcepto = TblLiqConceptos.StrConceptoLiq" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StrIdConcepto" & vbCrLf
		Strsql += "Where TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicionL
		Strsql += "and TblConceptos_1.intFormaLiquida=10 " & vbCrLf
		Strsql += "And TblEmpleados.IntSalarioIntegral = 1" & vbCrLf
		Strsql += "And TblEmpleadosContratos.IntSalarioActual <= TblConceptos_1.IntBase" & vbCrLf
		Strsql += "GROUP BY TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, TblConceptos_1.intFormaLiquida,TblConceptos_1.intValor" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Strsql = "Update TmpTemporal" & vbCrLf
		Strsql += "Set IntValor = " & Cl_VariablesGlobalesNomina.GintSalarioMinimo * Cl_VariablesGlobalesNomina.NroSalariosTope1 & vbCrLf
		Strsql += "Where IntValor > " & Cl_VariablesGlobalesNomina.GintSalarioMinimo * Cl_VariablesGlobalesNomina.NroSalariosTope1 & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		'Calcula el valor para los conceptos tipo 10 y los lleva a las novedades
		'Query para el Subsidio Auxiliar
		Strsql = "INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TmpTemporal.IntAno, TmpTemporal.IntPeriodo, TmpTemporal.StrEmpleado,TblEmpleados.IntContratoActual, TmpTemporal.StrConcepto, TmpTemporal.intvalor AS Expr1, TblEmpleados.StrSucursal, TblEmpleados.StrCCosto, TblEmpleados.StrSubCCosto,TmpTemporal.intvalor" & vbCrLf
		Strsql += "FROM TmpTemporal " & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TmpTemporal.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		'Strsql += "INNER JOIN TblCalendarioNom ON TmpTemporal.IntAno = TblCalendarioNom.IntAno AND TmpTemporal.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados   ON TmpTemporal.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblEmpleadosContratos ON TblEmpleadosContratos.strEmpleado= TblEmpleados.StrIdEmpleado and TblEmpleadosContratos.IntContrato= TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += "INNER JOIN TblConceptoEmpleado ON TblEmpleados.StrIdEmpleado = TblConceptoEmpleado.StrEmpleado AND TblConceptosNom.StrIdConcepto = TblConceptoEmpleado.StrConcepto" & vbCrLf
		Strsql += "WHERE TblConceptosNom.intFormaLiquida=10" & vbCrLf
		Strsql += "AND TblConceptosNom.IntLiquidaPorEmpleado=1" & vbCrLf
		Strsql += "And TblEmpleadosContratos.IntSalarioActual <= TblConceptosNom.IntBase" & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


	End Sub

	Private Sub XLiquidacion17(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		' Borra las novedades ya liquidadas tipo 17
		Dim Strsql As String

		Dim StrCondicionL As String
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
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If

		StrCondicionL = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblEmpleados.StrSucursal")
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblEmpleados.StrCCosto")
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblEmpleados.StrSubCCosto")
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblEmpleados.StrIdEmpleado")

		Strsql = "DELETE TblLiquidacion" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
		Strsql += "Where intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And intAno = " & AgnoActual & vbCrLf
		Strsql += "AND intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicionL
		Strsql = Strsql & " And StrConcepto in (Select StrIdConcepto From TblConceptosNom Where intFormaLiquida = 17)"
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		' elimina los datos temporales
		Strsql = "DELETE  FROM TmpTemporal" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Strsql = "INSERT INTO TmpTemporal ( IntAno, intPeriodo, StrEmpleado, StrConcepto, intValor )" & vbCrLf
		Strsql += "SELECT TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, TblConceptos_1.intValor AS SumaDeintValor" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblEmpleadosContratos ON TblEmpleadosContratos.strEmpleado= TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom ON TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa And TblLiquidacion.IntAno = TblCalendarioNom.IntAno And TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblLiqConceptos ON TblConceptosNom.StrIdConcepto = TblLiqConceptos.StrConceptoLiq" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StrIdConcepto" & vbCrLf
		Strsql += "Where TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicionL
		Strsql += "and TblConceptos_1.intFormaLiquida=17 " & vbCrLf
		Strsql += "And TblEmpleados.IntSalarioIntegral = 0" & vbCrLf
		Strsql += "And TblEmpleadosContratos.IntSalarioActual <= TblConceptos_1.IntBase" & vbCrLf
		Strsql += "GROUP BY TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, TblConceptos_1.intFormaLiquida,TblConceptos_1.intValor" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Strsql = "INSERT INTO TmpTemporal ( IntAno, intPeriodo, StrEmpleado, StrConcepto, intValor )" & vbCrLf
		Strsql += "SELECT TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, TblConceptos_1.intValor AS SumaDeintValor" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblEmpleadosContratos ON TblEmpleadosContratos.strEmpleado= TblEmpleados.StrIdEmpleado and TblEmpleadosContratos.IntContrato= TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom ON TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa And TblLiquidacion.IntAno = TblCalendarioNom.IntAno And TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblLiqConceptos ON TblConceptosNom.StrIdConcepto = TblLiqConceptos.StrConceptoLiq" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StrIdConcepto" & vbCrLf
		Strsql += "Where TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicionL
		Strsql += "and TblConceptos_1.intFormaLiquida=17 " & vbCrLf
		Strsql += "And TblEmpleados.IntSalarioIntegral = 1" & vbCrLf
		Strsql += "And TblEmpleadosContratos.IntSalarioActual <= TblConceptos_1.IntBase" & vbCrLf
		Strsql += "GROUP BY TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, TblConceptos_1.intFormaLiquida,TblConceptos_1.intValor" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Strsql = "Update TmpTemporal" & vbCrLf
		Strsql += "Set IntValor = " & Cl_VariablesGlobalesNomina.GintSalarioMinimo * Cl_VariablesGlobalesNomina.NroSalariosTope1 & vbCrLf
		Strsql += "Where IntValor > " & Cl_VariablesGlobalesNomina.GintSalarioMinimo * Cl_VariablesGlobalesNomina.NroSalariosTope1 & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		'Calcula el valor para los conceptos tipo 17 y los lleva a las novedades
		'Query para el Subsidio Auxiliar
		Strsql = "INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TmpTemporal.IntAno, TmpTemporal.IntPeriodo, TmpTemporal.StrEmpleado,TblEmpleados.IntContratoActual, TmpTemporal.StrConcepto, Round(TmpTemporal.intvalor/2,0) AS Expr1, TblEmpleados.StrSucursal, TblEmpleados.StrCCosto, TblEmpleados.StrSubCCosto,TmpTemporal.intvalor" & vbCrLf
		Strsql += "FROM TmpTemporal " & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TmpTemporal.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		'Strsql += "INNER JOIN TblCalendarioNom ON TmpTemporal.IntAno = TblCalendarioNom.IntAno AND TmpTemporal.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados   ON TmpTemporal.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblEmpleadosContratos ON TblEmpleadosContratos.strEmpleado= TblEmpleados.StrIdEmpleado and TblEmpleadosContratos.IntContrato= TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += "INNER JOIN TblConceptoEmpleado ON TblEmpleados.StrIdEmpleado = TblConceptoEmpleado.StrEmpleado AND TblConceptosNom.StrIdConcepto = TblConceptoEmpleado.StrConcepto" & vbCrLf
		Strsql += "WHERE TblConceptosNom.intFormaLiquida=17" & vbCrLf
		Strsql += "AND TblConceptosNom.IntLiquidaPorEmpleado=1" & vbCrLf
		Strsql += "And TblEmpleadosContratos.IntSalarioActual <= TblConceptosNom.IntBase" & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

	End Sub

	''' <summary>
	''' 
	''' </summary>
	''' <param name="StrEmpleado"></param>
	''' <remarks></remarks>
	Public Shared Sub MensajeContratosVencidos(ByVal StrEmpleado As String)
		Dim Strsql As String

		Strsql = "Select TblEmpleadosContratos.strEmpleado as Empleado, TblEmpleados.StrNombre as Nombre,TblEmpleadosContratos.DatVenceContrato as FechaVencimiento" & vbCrLf
		Strsql += "From TblEmpleadosContratos" & vbCrLf
		Strsql += "Inner Join TblEmpleados on TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "FROM TblEmpleadosContratos " & vbCrLf
		Strsql += "Where TblEmpleadosContratos.IntEstado=1 " & vbCrLf
		Strsql += "AND IntTipoContrato=2 " & vbCrLf
		Strsql += "AND DatVenceContrato Is Not NULL " & vbCrLf
		If StrEmpleado <> "*" Then
			Strsql += "WHERE StrEmpleado='" & StrEmpleado & "'" & vbCrLf
		End If

		Dim Msg As String
		Msg = "A los siguientes empleados no se les realizó la liqudación del periodo " & vbCrLf
		Msg = Msg & "debido a que el contrato se vencio." & vbCrLf
		Msg = Msg & vbCrLf

		If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, Msg) = False Then
			Cl_Funciones.PararBarraProgreso()
		End If
	End Sub
	''' <summary>
	''' Obtiene la informacion que trabajo bajo riesgo APF
	''' </summary>
	''' <param name="CboSucursal"></param>
	''' <param name="CboCCosto"></param>
	''' <param name="CboSubCCosto"></param>
	''' <param name="CboEmpleado"></param>
	''' <remarks></remarks>
	Public Sub GetRiesgoAFP(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Cmd As New Cl_EjecutarSQL
		Dim Lector As New DataTable
		Dim j As Long
		Dim StrEmpleado As String = ""
		Dim Strsql As String = String.Empty
		Dim strCondicion As String = ""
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
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If

		strCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblEmpleados.StrSucursal", obj_variables_globales)
		strCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblEmpleados.StrCCosto", obj_variables_globales)
		strCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto, "TblEmpleados.StrSubCCosto", obj_variables_globales)
		strCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblEmpleados.StrIdEmpleado", obj_variables_globales)

		Strsql = "SELECT StrIdEmpleado as Empleado,IntRiesgoAFP as Riesgo" & vbCrLf
		Strsql += "FROM TblEmpleados" & vbCrLf
		Strsql += "WHERE IntRiesgoAFP=1" & vbCrLf
		Strsql += "And IntEmpresaE=" & EmpresaActual & vbCrLf
		Strsql += strCondicion
		Lector = Cmd.SelectSql(Strsql)

		For j = 0 To Lector.Rows.Count - 1

			StrEmpleado = Lector.Rows(j).Item("Empleado")

			Strsql = "UPDATE TblNetos " & vbCrLf
			Strsql += "SET IntRiesgoAFP = 1" & vbCrLf
			Strsql += "From TblNetos" & vbCrLf
			Strsql += "WHERE IntEmpresa=" & EmpresaActual & vbCrLf
			Strsql += "And IntAno=" & AgnoActual & vbCrLf
			Strsql += "AND IntPeriodo=" & PeriodoActual & vbCrLf
			Strsql += "AND StrEmpleado='" & StrEmpleado & "'" & vbCrLf

			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
		Next

	End Sub
	''' <summary>
	''' Realiza la liquidación de los conceptos de tipo liquida 21 Embargos Judiciales
	''' </summary>
	''' <param name="PTipoConcepto">Tipo Concepto</param>
	''' <param name="CboSucursal">Sucursal</param>
	''' <param name="CboCCosto">Centro de Costo</param>
	''' <param name="CboSubCCosto1">Sub Centro de Costo</param>
	''' <param name="CboEmpleado">Empleado</param>
	''' <remarks></remarks>
	Private Sub Liquidacion21(ByVal PTipoConcepto As Byte, ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim Strsql As String
		Dim StrCondicionL As String
		Dim StrCondicionE As String

		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim GIntDiasCalendario As Short = Cl_VariablesGlobalesNomina.GIntDiasCalendario
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
		End If

		StrCondicionL = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblLiquidacion.StrSucursal", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblLiquidacion.StrCCosto", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblLiquidacion.StrSubCCosto", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)

		StrCondicionE = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblEmpleados.StrSucursal", obj_variables_globales)
		StrCondicionE += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblEmpleados.StrCCosto", obj_variables_globales)
		StrCondicionE += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblEmpleados.StrSubCCosto", obj_variables_globales)
		StrCondicionE += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrIdEmpleado", obj_variables_globales)


		' Borra las novedades ya liquidadas tipo 21

		Strsql = "DELETE TblLiquidacion From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
		Strsql += "Where intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And intAno = " & AgnoActual & vbCrLf
		Strsql += "AND intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "AND intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicionE & vbCrLf
		Strsql += "And StrConcepto in (Select StrIdConcepto From TblConceptosNom Where intFormaLiquida = 21)" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		' elimina los datos temporales
		Strsql = "DELETE  FROM TmpTemporal" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'Saca El valor de la sumatoria de conceptos para mirar la base
		Strsql = "INSERT INTO TmpTemporal ( IntAno, intPeriodo, StrEmpleado, StrConcepto, intValor )" & vbCrLf
		Strsql += "SELECT TblLiquidacion.IntAno" & vbCrLf
		Strsql += ",TblLiquidacion.IntPeriodo" & vbCrLf
		Strsql += ",TblLiquidacion.StrEmpleado" & vbCrLf
		Strsql += ",TblLiqConceptos.StrConceptoPPal" & vbCrLf
		Strsql += ",Sum((TblLiquidacion.intValor ) * TblConceptosNom.IntOperacion) AS SumaDeintValor " & vbCrLf
		Strsql += "FROM TblLiquidacion " & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StridConcepto" & vbCrLf
		Strsql += "INNER JOIN TblLiqConceptos ON TblConceptosNom.StridConcepto = TblLiqConceptos.StrConceptoLiq" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StridConcepto" & vbCrLf
		Strsql += "Where TblLiquidacion.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And TblLiquidacion.IntPeriodo = " & PeriodoActual & vbCrLf
		Strsql += StrCondicionL & vbCrLf
		Strsql += "and TblConceptos_1.intFormaLiquida=21 " & vbCrLf
		Strsql += "GROUP BY TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, TblConceptos_1.intFormaLiquida" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'Calcula el valor para los conceptos tipo 21 y los lleva a las Liquidacion
		Strsql = "INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor,StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ", TmpTemporal.IntAno" & vbCrLf
		Strsql += ",TmpTemporal.IntPeriodo" & vbCrLf
		Strsql += ",TmpTemporal.StrEmpleado" & vbCrLf
		Strsql += ",TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += ",TmpTemporal.StrConcepto" & vbCrLf
		Strsql += ",case when round((([TmpTemporal].[intvalor])-(TblAnos.IntSalarioMinimo/CONVERT(decimal(19,12), (30 * TblEmpleados.IntHorasDia)))*(TblCalendarioNom.inthoras))*IntRecargo,0) > 0 then round((([TmpTemporal].[intvalor])-(TblAnos.IntSalarioMinimo/CONVERT(decimal(19,12), (30 * TblEmpleados.IntHorasDia)))*(TblCalendarioNom.inthoras))*IntRecargo,0) else 0 end AS Expr1 " & vbCrLf
		Strsql += ",TblEmpleados.StrSucursal" & vbCrLf
		Strsql += ",TblEmpleados.StrCCosto" & vbCrLf
		Strsql += ",TblEmpleados.StrSubCCosto" & vbCrLf
		Strsql += ",TmpTemporal.intvalor" & vbCrLf
		Strsql += "From TmpTemporal " & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TmpTemporal.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf

		Strsql += "INNER JOIN TblConceptosNom ON TmpTemporal.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblAnos ON TmpTemporal.IntAno = TblAnos.IntIdAno" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom ON TmpTemporal.IntAno = TblCalendarioNom.IntAno  And TmpTemporal.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += " AND TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "WHERE TblConceptosNom.intFormaLiquida=21 " & vbCrLf
		Strsql += "AND TblConceptosNom.IntLiquidaPorEmpleado=0" & vbCrLf
		Strsql += StrCondicionE & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)



		Strsql = "INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TmpTemporal.IntAno" & vbCrLf
		Strsql += ",TmpTemporal.IntPeriodo" & vbCrLf
		Strsql += ",TmpTemporal.StrEmpleado" & vbCrLf
		Strsql += ",TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += ",TmpTemporal.StrConcepto" & vbCrLf
		Strsql += ",case when round((([TmpTemporal].[intvalor])-(TblAnos.IntSalarioMinimo/CONVERT(decimal(19,12), (30 * TblEmpleados.IntHorasDia)))*(TblCalendarioNom.inthoras))*IntRecargo,0) > 0 then round((([TmpTemporal].[intvalor])-(TblAnos.IntSalarioMinimo/CONVERT(decimal(19,12), (30 * TblEmpleados.IntHorasDia)))*(TblCalendarioNom.inthoras))*IntRecargo,0) else 0 end AS Expr1" & vbCrLf
		Strsql += ",TblEmpleados.StrSucursal" & vbCrLf
		Strsql += ",TblEmpleados.StrCCosto" & vbCrLf
		Strsql += ",TblEmpleados.StrSubCCosto" & vbCrLf
		Strsql += ",TmpTemporal.intvalor" & vbCrLf
		Strsql += "From TmpTemporal " & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TmpTemporal.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf

		Strsql += "INNER JOIN TblConceptosNom ON TmpTemporal.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblAnos ON TmpTemporal.IntAno = TblAnos.IntIdAno" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom ON TmpTemporal.IntAno = TblCalendarioNom.IntAno  And TmpTemporal.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += "INNER JOIN TblConceptoEmpleado ON TblEmpleados.StrIdEmpleado = TblConceptoEmpleado.StrEmpleado AND TblConceptosNom.StrIdConcepto = TblConceptoEmpleado.StrConcepto" & vbCrLf
		Strsql += " AND TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "WHERE TblConceptosNom.intFormaLiquida =21" & vbCrLf
		Strsql += StrCondicionE & vbCrLf
		Strsql += "AND TblConceptosNom.IntLiquidaPorEmpleado=1" & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


	End Sub
	''' <summary>
	''' Realiza la liquidación de las Incapacidades
	''' </summary>
	''' <param name="CboSucursal">Sucursal</param>
	''' <param name="CboCCosto">Centro de Costo</param>
	''' <param name="CboSubCCosto1">Sub Centro de Costo</param>
	''' <param name="CboEmpleado">Empleado</param>
	''' <remarks></remarks>
	Private Sub CargarIncapacidades(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String
		Dim Strsql1 As String
		Dim Cmd As New Cl_EjecutarSQL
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
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If
		'se valida si la fecha final termina en 31 para que quede en 30
		If FechaFinal.Day = 31 Then
			FechaFinal = Cl_FuncionesFecha.SumaFecha(FechaFinal, DateInterval.Day, -1)
		End If

		Dim Dt As New DataTable
		Dim StrCondicion As String
		Dim DatFechaInicialIncapacidad As Date
		Dim DatFechaFinalIncapacidad As Date
		Dim DatFechaFProrroga As Date
		Dim DatFechaI As Date
		Dim DatFechaF As Date
		Dim DatFechaTMPI As Date
		Dim DatFechaTMPF As Date
		Dim j As Integer
		Dim Concepto As String = ""
		Dim Concepto2 As String = ""
		Dim DiasEGInicial As Integer
		Dim DiasIncapacidad As Integer
		Dim DiasAdicionales As Integer
		Dim DiasProrroga As Integer
		Dim Prorroga As Byte
		Try



			StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblEmpleados.StrSucursal", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblEmpleados.StrCCosto", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblEmpleados.StrSubCCosto", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrEmpleado", obj_variables_globales)


			Strsql = "SELECT IntEmpresa as Empresa" & vbCrLf
			Strsql += ",StrEmpleado as Empleado" & vbCrLf
			Strsql += ",IntTipo as Tipo" & vbCrLf
			Strsql += ",IntProrroga as Prorroga " & vbCrLf
			Strsql += ",StrDocumento as Documento" & vbCrLf
			Strsql += ",TblIncapacidades.IntBase as BaseIncapacidad" & vbCrLf
			Strsql += ",DatFechaInicial as FechaInicial" & vbCrLf
			Strsql += ",DatFechaFinal as FechaFinal" & vbCrLf
			Strsql += ",TblEmpleados.IntHorasDia As Hora" & vbCrLf
			Strsql += ",TblEmpleados.IntContratoActual As Contrato" & vbCrLf
			Strsql += ",TblEmpleados.StrSucursal As Sucursal" & vbCrLf
			Strsql += ",TblEmpleados.StrCCosto As CCosto" & vbCrLf
			Strsql += ",TblEmpleados.StrSubCCosto As SubCCosto" & vbCrLf
			Strsql += "From TblIncapacidades" & vbCrLf
			Strsql += "Left Join TblEmpleados On TblIncapacidades.StrEmpleado=TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And DatFechaInicial <= '" & FechaFinal & "'" & vbCrLf
			Strsql += "AND DatFechaFinal >='" & FechaInicial & "'" & vbCrLf
			Strsql += StrCondicion & vbCrLf

			Dt = Cmd.SelectSql(Strsql, obj_variables_globales)

			If Dt.Rows.Count > 0 Then
				For j = 0 To Dt.Rows.Count - 1
					Dim tipo As String = Dt.Rows(j)("Tipo")

					Select Case tipo
						Case "0" 'EG
							Concepto = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoEG", obj_variables_globales)
							Concepto2 = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoEGFinal", obj_variables_globales)
							DiasEGInicial = Cl_FuncionesBD.GetEmpresaCampoInteger("IntDiasEGInicial", obj_variables_globales)
						Case "1" 'LM
							Concepto = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoLM", obj_variables_globales)
						Case "2" 'LNR
							Concepto = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoLNR", obj_variables_globales)
						Case "3" 'AUS
							Concepto = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoAUS", obj_variables_globales)
						Case "4" 'AT
							Concepto = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoAT", obj_variables_globales)
					End Select


					Dim PDatFechaI As Date = Dt.Rows(j)("FechaInicial")
					Dim PDatFechaF As Date = Dt.Rows(j)("FechaFinal")

					'se paptura la fecha final de la Incapacidad
					DatFechaFinalIncapacidad = PDatFechaF
					'se captura la fecha inicial de la incapacidad
					DatFechaInicialIncapacidad = PDatFechaI
					'se paptura la fecha final de la prorroga
					DatFechaFProrroga = Cl_FuncionesFecha.SumaFecha(DatFechaInicialIncapacidad, 4, DiasEGInicial)
					'se valida si la fecha  final de la prorroga es menor a la fecha inicial del periodo para indicar
					'que en este perioro la incapacidad es una proroga del anterior
					If DatFechaFProrroga <= FechaInicial Then
						Prorroga = 1
					Else
						Prorroga = Dt.Rows(j)("Prorroga")
					End If

					If PDatFechaI <= FechaFinal Then
						If PDatFechaF >= FechaInicial Then
							If PDatFechaI >= FechaInicial Then
								DatFechaI = PDatFechaI
							Else
								DatFechaI = FechaInicial
							End If

							If PDatFechaF <= FechaFinal Then
								DatFechaF = PDatFechaF
							Else

								DatFechaF = FechaFinal

							End If
						End If
					End If


					Strsql1 = "Delete from TblNovedadesP" & vbCrLf
					Strsql1 += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
					Strsql1 += "And (StrConcepto = '" & Concepto & "' or StrConcepto = '" & Concepto2 & "') " & vbCrLf
					Strsql1 += "And IntDocumento = " & Dt.Rows(j)("Documento") & vbCrLf
					Strsql1 += "And StrEmpleado = '" & Dt.Rows(j)("Empleado") & "'" & vbCrLf
					Strsql1 += "And IntAno = " & AgnoActual & vbCrLf
					Strsql1 += "And IntPeriodo = " & PeriodoActual & vbCrLf
					Cl_Funciones.EjecutaInstruccion(Strsql1, 1, obj_variables_globales)

					DiasIncapacidad = Cl_FuncionesFecha.DiasEntreFechas(DatFechaI, DatFechaF, 1)
					'se valida si el mes es febrero para saber si suma los dias adicionales para completar 30
					If DatFechaF.Month = 2 Then
						'Obtiene la fecha con el ultimo dia del mes
						Dim datfechaFMes As Date = New Date(FechaFinal.Year, FechaFinal.Month, Date.DaysInMonth(FechaFinal.Year, FechaFinal.Month))
						'Valida si la fecha final de la incapacidad es mayor a la fecha final del periodo
						If DatFechaFinalIncapacidad > datfechaFMes And DatFechaF = datfechaFMes Then
							DiasAdicionales = 30 - DatFechaF.Day
							DiasIncapacidad += DiasAdicionales
						Else
							'se valida si la incapacidad inicia en el periodo y finaliza el ultimo dia del mes de febrero para que le pague los 30 dias
							If DatFechaI = FechaInicial And DatFechaF = datfechaFMes Then
								DiasAdicionales = 30 - DatFechaF.Day
								DiasIncapacidad += DiasAdicionales
							End If
						End If
					End If

					'se valida si la incapcidad es de enfermedad general
					If tipo = 0 And Concepto2 <> "0" Then
						'valida si la incapacidad es prorroga para saber si ingresa toda la incapacidad como prorroga o la divide
						If Prorroga = 0 Then
							If DiasEGInicial > DiasIncapacidad Then
								SQLinsertarIncapacidad(Dt.Rows(j)("Empleado"), Dt.Rows(j)("Contrato"), Concepto, Dt.Rows(j)("Documento"), Dt.Rows(j)("Sucursal"), Dt.Rows(j)("CCosto"), Dt.Rows(j)("SubCCosto"), DiasIncapacidad, DatFechaI, DatFechaF, Dt.Rows(j)("Hora"), Dt.Rows(j)("BaseIncapacidad"), obj_variables_globales)
							Else

								'se valida si al restar un dia a la fecha de prorroga es igual a la fecha inicial del periodo y dar solo un dia 
								If Cl_FuncionesFecha.SumaFecha(DatFechaFProrroga, 4, -1) = FechaInicial Then
									DiasProrroga = DiasIncapacidad - 1
									DatFechaTMPI = Cl_FuncionesFecha.SumaFecha(DatFechaI, 4, 1)
									SQLinsertarIncapacidad(Dt.Rows(j)("Empleado"), Dt.Rows(j)("Contrato"), Concepto, Dt.Rows(j)("Documento"), Dt.Rows(j)("Sucursal"), Dt.Rows(j)("CCosto"), Dt.Rows(j)("SubCCosto"), 1, DatFechaI, DatFechaI, Dt.Rows(j)("Hora"), Dt.Rows(j)("BaseIncapacidad"), obj_variables_globales)
									'se valida que la proroga sea diferente de 0 para insertar la novedad
									If DiasProrroga <> 0 Then
										SQLinsertarIncapacidad(Dt.Rows(j)("Empleado"), Dt.Rows(j)("Contrato"), Concepto2, Dt.Rows(j)("Documento"), Dt.Rows(j)("Sucursal"), Dt.Rows(j)("CCosto"), Dt.Rows(j)("SubCCosto"), DiasProrroga, DatFechaTMPI, DatFechaF, Dt.Rows(j)("Hora"), Dt.Rows(j)("BaseIncapacidad"), obj_variables_globales)
									End If


								Else
									DiasProrroga = DiasIncapacidad - DiasEGInicial
									DatFechaTMPI = Cl_FuncionesFecha.SumaFecha(DatFechaI, 4, DiasEGInicial)
									DatFechaTMPF = Cl_FuncionesFecha.SumaFecha(DatFechaI, 4, DiasEGInicial - 1)
									SQLinsertarIncapacidad(Dt.Rows(j)("Empleado"), Dt.Rows(j)("Contrato"), Concepto, Dt.Rows(j)("Documento"), Dt.Rows(j)("Sucursal"), Dt.Rows(j)("CCosto"), Dt.Rows(j)("SubCCosto"), DiasEGInicial, DatFechaI, DatFechaTMPF, Dt.Rows(j)("Hora"), Dt.Rows(j)("BaseIncapacidad"), obj_variables_globales)
									'se valida que la proroga sea diferente de 0 para insertar la novedad
									If DiasProrroga <> 0 Then
										SQLinsertarIncapacidad(Dt.Rows(j)("Empleado"), Dt.Rows(j)("Contrato"), Concepto2, Dt.Rows(j)("Documento"), Dt.Rows(j)("Sucursal"), Dt.Rows(j)("CCosto"), Dt.Rows(j)("SubCCosto"), DiasProrroga, DatFechaTMPI, DatFechaF, Dt.Rows(j)("Hora"), Dt.Rows(j)("BaseIncapacidad"), obj_variables_globales)
									End If

								End If

							End If
						Else
							SQLinsertarIncapacidad(Dt.Rows(j)("Empleado"), Dt.Rows(j)("Contrato"), Concepto2, Dt.Rows(j)("Documento"), Dt.Rows(j)("Sucursal"), Dt.Rows(j)("CCosto"), Dt.Rows(j)("SubCCosto"), DiasIncapacidad, DatFechaI, DatFechaF, Dt.Rows(j)("Hora"), Dt.Rows(j)("BaseIncapacidad"), obj_variables_globales)
						End If
					Else
						SQLinsertarIncapacidad(Dt.Rows(j)("Empleado"), Dt.Rows(j)("Contrato"), Concepto, Dt.Rows(j)("Documento"), Dt.Rows(j)("Sucursal"), Dt.Rows(j)("CCosto"), Dt.Rows(j)("SubCCosto"), DiasIncapacidad, DatFechaI, DatFechaF, Dt.Rows(j)("Hora"), Dt.Rows(j)("BaseIncapacidad"), obj_variables_globales)
					End If


				Next
			End If



		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try
	End Sub
	''' <summary>
	''' genera el SQL para insertar la novedad de incapadicad
	''' </summary>
	''' <param name="PEmpleado">Cedula del empelado</param>
	''' <param name="PContrado">contrato actual del empleado</param>
	''' <param name="PConcepto">concepto de incapacidad para ingresra la novedad</param>
	''' <param name="PDocumento">docuemnto de la incapacidad</param>
	''' <param name="PSucursal">sucursal del empleado con la que quedara  la novedad</param>
	''' <param name="PCCosto"> centro del empleado con la que quedara  la novedad</param>
	''' <param name="PSubCostos">Subcentro del empleado con la que quedara  la novedad</param>
	''' <param name="DiasIncapacidad">dias</param>
	''' <param name="DatFechaI">fecha inicial </param>
	''' <param name="DatFechaF">fecha final</param>
	Public Sub SQLinsertarIncapacidad(ByVal PEmpleado As String, ByVal PContrado As Integer, ByVal PConcepto As String, ByVal PDocumento As Integer, ByVal PSucursal As String, ByVal PCCosto As String, ByVal PSubCostos As String, ByVal DiasIncapacidad As Integer, ByVal DatFechaI As Date, ByVal DatFechaF As Date, ByVal PHorasEmpleado As Double, ByVal PintBase As Double, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String

		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			EmpresaActual = obj_variables_globales.EmpresaActual
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If

		Strsql = "SELECT " & EmpresaActual & vbCrLf
		Strsql += "," & AgnoActual & vbCrLf
		Strsql += "," & PeriodoActual & vbCrLf
		Strsql += ",'" & PEmpleado & "'" & vbCrLf
		Strsql += "," & PContrado & vbCrLf
		Strsql += ",'" & PConcepto & "'" & vbCrLf
		Strsql += "," & PDocumento & vbCrLf
		Strsql += ",'" & DatFechaI & "'" & vbCrLf
		Strsql += ",1 " & vbCrLf
		Strsql += ",'" & PSucursal & "'" & vbCrLf
		Strsql += ",'" & PCCosto & "'" & vbCrLf
		Strsql += ",'" & PSubCostos & "'" & vbCrLf
		Strsql += "," & DiasIncapacidad * PHorasEmpleado & vbCrLf
		Strsql += "," & DiasIncapacidad * PHorasEmpleado & vbCrLf
		Strsql += ",0 " & vbCrLf
		Strsql += ", " & PintBase & vbCrLf
		Strsql += ",'" & DatFechaI & "'" & vbCrLf
		Strsql += ",'" & DatFechaF & "'" & vbCrLf
		Strsql += ",1" & vbCrLf
		Strsql += ",0 " & vbCrLf

		Cl_FuncionesBD.TblNovedadesPInsertar(Strsql, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, obj_variables_globales)

	End Sub
	''' <summary>
	''' porcentaje a los conceptos matriculados Valida Base
	''' </summary>
	''' <param name="PTipoConcepto">Tipo Concepto</param>
	''' <param name="CboSucursal">Sucursal</param>
	''' <param name="CboCCosto">Centro de Costo</param>
	''' <param name="CboSubCCosto1">Sub Centro de Costo</param>
	''' <param name="CboEmpleado">Empleado</param>
	''' <remarks></remarks>
	Private Sub Liquidacion22(ByVal PTipoConcepto As Byte, ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim Strsql As String
		Dim StrCondicionL As String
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
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If


		StrCondicionL = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblEmpleados.StrSucursal", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblEmpleados.StrCCosto", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblEmpleados.StrSubCCosto", obj_variables_globales)
		StrCondicionL += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblEmpleados.StrIdEmpleado", obj_variables_globales)

		' Borra las novedades ya liquidadas tipo 22
		Strsql = "DELETE TblLiquidacion" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
		Strsql += "Where intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And intAno = " & AgnoActual & vbCrLf
		Strsql += "AND intPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicionL & vbCrLf
		Strsql += "And StrConcepto in (Select StrIdConcepto " & vbCrLf
		Strsql += "From TblConceptosNom " & vbCrLf
		Strsql += "Where intFormaLiquida = 22" & vbCrLf
		Strsql += "And intTipoConcepto = " & PTipoConcepto & ")" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		' elimina los datos temporales
		Strsql = "DELETE  FROM TmpTemporal" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)



		Strsql = "INSERT INTO TmpTemporal ( IntAno, intPeriodo, StrEmpleado, StrConcepto, intValor )" & vbCrLf
		Strsql += "SELECT TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, Sum((TblLiquidacion.intValor * 1) * TblConceptosNom.IntOperacion)  AS SumaDeintValor" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblLiqConceptos ON TblConceptosNom.StrIdConcepto = TblLiqConceptos.StrConceptoLiq" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StrIdConcepto" & vbCrLf
		Strsql += "Where TblLiquidacion.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And TblLiquidacion.IntPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicionL
		Strsql += "and TblConceptos_1.intFormaLiquida=22" & vbCrLf
		Strsql += "And TblConceptos_1.intTipoConcepto = " & PTipoConcepto & vbCrLf
		Strsql += "And TblEmpleados.IntSalarioIntegral = 0" & vbCrLf
		Strsql += "GROUP BY TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, TblConceptos_1.intFormaLiquida" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Strsql = "INSERT INTO TmpTemporal ( IntAno, intPeriodo, StrEmpleado, StrConcepto, intValor )" & vbCrLf
		Strsql += "SELECT TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, Sum((TblLiquidacion.intValor * .7) * TblConceptosNom.IntOperacion) AS SumaDeintValor" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblLiqConceptos ON TblConceptosNom.StrIdConcepto = TblLiqConceptos.StrConceptoLiq" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StrIdConcepto" & vbCrLf
		Strsql += "Where TblLiquidacion.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And TblLiquidacion.IntPeriodo = " & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicionL
		Strsql += "and TblConceptos_1.intFormaLiquida=22" & vbCrLf
		Strsql += "And TblConceptos_1.intTipoConcepto = " & PTipoConcepto & vbCrLf
		Strsql += "And TblEmpleados.IntSalarioIntegral = 1" & vbCrLf
		Strsql += "GROUP BY TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, TblConceptos_1.intFormaLiquida" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'Calcula el valor para los conceptos tipo 22 y los lleva a las novedades
		Strsql = "INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TmpTemporal.IntAno, TmpTemporal.IntPeriodo, TmpTemporal.StrEmpleado, TblEmpleados.IntContratoActual,TmpTemporal.StrConcepto" & vbCrLf
		Strsql += ",Case when Round(IntRecargo*TmpTemporal.intvalor,0) * TblConceptosNom.IntPorcentajeBase > TblConceptosNom.IntBase Then TblConceptosNom.IntBase Else Round(IntRecargo*TmpTemporal.intvalor,0) * TblConceptosNom.IntPorcentajeBase End AS Expr1" & vbCrLf
		Strsql += ", TblEmpleados.StrSucursal, TblEmpleados.StrCCosto, TblEmpleados.StrSubCCosto,(TmpTemporal.intvalor * TblConceptosNom.IntPorcentajeBase) as Base" & vbCrLf
		Strsql += "FROM TmpTemporal " & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TmpTemporal.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TmpTemporal.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
		Strsql += "WHERE TblConceptosNom.intFormaLiquida=22" & vbCrLf
		Strsql += "AND TblConceptosNom.IntLiquidaPorEmpleado=0" & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Strsql = "INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TmpTemporal.IntAno, TmpTemporal.IntPeriodo, TmpTemporal.StrEmpleado,TblEmpleados.IntContratoActual, TmpTemporal.StrConcepto" & vbCrLf
		Strsql += ",Case when Round(IntRecargo*TmpTemporal.intvalor,0) * TblConceptosNom.IntPorcentajeBase > TblConceptosNom.IntBase Then TblConceptosNom.IntBase Else Round(IntRecargo*TmpTemporal.intvalor,0) * TblConceptosNom.IntPorcentajeBase End AS Expr1" & vbCrLf
		Strsql += ", TblEmpleados.StrSucursal, TblEmpleados.StrCCosto, TblEmpleados.StrSubCCosto,(TmpTemporal.intvalor * TblConceptosNom.IntPorcentajeBase) as Base" & vbCrLf
		Strsql += "FROM TmpTemporal " & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TmpTemporal.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados   ON TmpTemporal.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblConceptoEmpleado ON TblEmpleados.StrIdEmpleado = TblConceptoEmpleado.StrEmpleado AND TblConceptosNom.StrIdConcepto = TblConceptoEmpleado.StrConcepto" & vbCrLf
		Strsql += "WHERE TblConceptosNom.intFormaLiquida=22" & vbCrLf
		Strsql += "AND TblConceptosNom.IntLiquidaPorEmpleado=1" & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

	End Sub
	''' <summary>
	''' Valor Fijo Para Salario Mayor a Base
	''' </summary>
	''' <param name="CboSucursal">Sucursal</param>
	''' <param name="CboCCosto">Centro de Costo</param>
	''' <param name="CboSubCCosto1">Sub Centro de Costo</param>
	''' <param name="CboEmpleado">Empleado</param>
	''' <remarks></remarks>
	Private Sub Liquidacion23(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String
		Dim StrCondicion As String
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim GIntDiasCalendario As Short = Cl_VariablesGlobalesNomina.GIntDiasCalendario
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
		End If
		StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblLiquidacion.StrSucursal", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblLiquidacion.StrCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblLiquidacion.StrSubCCosto", obj_variables_globales)
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)

		Strsql = "DELETE FROM TmpTemporal" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		'Saca El valor de la sumatoria de conceptos para mirar la base
		Strsql = "INSERT INTO TmpTemporal ( IntAno, IntPeriodo, StrEmpleado, StrConcepto, intValor,IntHoras )" & vbCrLf
		Strsql += "SELECT TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, Sum(TblLiquidacion.intValor  * TblConceptosNom.IntOperacion)  AS SumaDeintValor, Sum(TblLiquidacion.intHoras * TblConceptosNom.IntOperacion) AS SumaDeintHoras" & vbCrLf
		Strsql += "FROM TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom ON TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa And TblLiquidacion.IntAno = TblCalendarioNom.IntAno And TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StridConcepto" & vbCrLf
		Strsql += "INNER JOIN TblLiqConceptos ON TblConceptosNom.StridConcepto = TblLiqConceptos.StrConceptoLiq" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom AS TblConceptos_1 ON TblLiqConceptos.StrConceptoPPal = TblConceptos_1.StridConcepto" & vbCrLf
		Strsql += "Where TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntAno = " & AgnoActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntPeriodo = " & PeriodoActual & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "And TblConceptos_1.intFormaLiquida = 23 " & vbCrLf
		Strsql += "GROUP BY TblLiquidacion.IntAno, TblLiquidacion.IntPeriodo, TblLiquidacion.StrEmpleado, TblLiqConceptos.StrConceptoPPal, TblConceptos_1.intFormaLiquida;" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'Calcula el valor para los conceptos tipo 23 y los lleva a las novedades
		Strsql = "UPDATE TmpTemporal " & vbCrLf
		Strsql += "SET TmpTemporal.IntMarcado = 1" & vbCrLf
		Strsql += "From TmpTemporal INNER JOIN TblLiquidacion ON TmpTemporal.IntAno = TblLiquidacion.IntAno AND TmpTemporal.IntPeriodo = TblLiquidacion.IntPeriodo AND TmpTemporal.StrEmpleado = TblLiquidacion.StrEmpleado AND TmpTemporal.StrConcepto = TblLiquidacion.StrConcepto " & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Strsql = "INSERT INTO TblLiquidacion (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato, StrConcepto, intValor, StrSucursal, StrCCosto, StrSubCCosto,IntBase )" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",TmpTemporal.IntAno, TmpTemporal.IntPeriodo, TmpTemporal.StrEmpleado, TblEmpleados.IntContratoActual,TmpTemporal.StrConcepto, TblConceptosNom.IntValor AS Expr1, TblEmpleados.StrSucursal, TblEmpleados.StrCCosto, TblEmpleados.StrSubCCosto,TmpTemporal.intvalor" & vbCrLf
		Strsql += "FROM TmpTemporal " & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TblEmpleados.StrIdEmpleado = TmpTemporal.StrEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblConceptosNom.StrIdConcepto = TmpTemporal.StrConcepto" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom ON TblCalendarioNom.IntAno = TmpTemporal.IntAno AND TblCalendarioNom.IntPeriodo = TmpTemporal.IntPeriodo" & vbCrLf
		Strsql += "AND TblCalendarioNom.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "WHERE (TmpTemporal.intValor/TblCalendarioNom.inthoras*(30 * TblEmpleados.IntHorasDia))> TblConceptosNom.intbase" & vbCrLf
		Strsql += "And (TblConceptosNom.intPeriodicidad = 0" & vbCrLf
		Strsql += "or TblConceptosNom.intPeriodicidad =" & Cl_FuncionesBD.GetCalendarioNomCampoByte(AgnoActual, PeriodoActual, "IntEvento", obj_variables_globales) & ")" & vbCrLf
		Strsql += "And TmpTemporal.intMarcado = 0" & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


	End Sub
	Public Sub ActualizaValorTipoLiquida20(Optional ByVal StrCondicion As String = "", Optional ByVal StrEmpleado As String = "", Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String = ""

		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
		End If

		'Actualiza el valor de las horas del maestro de empleados.
		Strsql = "UPDATE TblLiquidacion SET TblLiquidacion.intValor = (TblEmpleados.IntValorHora * TblLiquidacion.IntHoras) * TblConceptosNom.IntRecargo" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "Inner join  TblEmpleados on TblLiquidacion.StrEmpleado = tblEmpleados.strIdEmpleado" & vbCrLf
		Strsql += "inner join TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "WHERE TblLiquidacion.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
		Strsql += "AND TblLiquidacion.IntPeriodo=" & PeriodoActual & vbCrLf
		Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "And TblConceptosNom.intFormaLiquida=20" & vbCrLf
		If StrEmpleado <> "" Then
			Strsql += "And TblLiquidacion.StrEmpleado = '" & StrEmpleado & "'" & vbCrLf
		End If

		'Validacion Happgi		
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

	End Sub
	'''<summary>
	''' Eliminación de los conceptos liquidados que se encuentre en las novedades del turno por periodo o general
	''' </summary>
	''' <remarks></remarks>
	Private Sub EliminarNovedadesTurno(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String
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
			'Elimina las Novedades del Turno del Periodo por empleados que ingresaron
			Strsql = "Delete from TblLiquidacion" & vbCrLf
			Strsql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "AND IntAno= " & AgnoActual & vbCrLf
			Strsql += "AND IntPeriodo= " & PeriodoActual & vbCrLf
			Strsql += "AND StrEmpleado in (" & vbCrLf
			Strsql += "Select TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "From TblNovedadesTurnoP" & vbCrLf
			Strsql += "Inner Join  TblEmpleados on TblNovedadesTurnoP.IntTurno = tblEmpleados.IntTurno " & vbCrLf
			Strsql += "Inner Join  TblEmpleadosContratos on TblEmpleados.StrIdEmpleado = tblEmpleadosContratos.strempleado And TblEmpleados.IntContratoActual = tblEmpleadosContratos.IntContrato" & vbCrLf
			Strsql += "WHERE TblNovedadesTurnoP.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "AND TblNovedadesTurnoP.IntAno= " & AgnoActual & vbCrLf
			Strsql += "AND TblNovedadesTurnoP.IntPeriodo= " & PeriodoActual & vbCrLf
			Strsql += "And TblEmpleadosContratos.datFecIngreso >= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial") & "'" & vbCrLf
			Strsql += "And TblEmpleadosContratos.datFecIngreso <= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal") & "'" & vbCrLf
			Strsql += ") " & vbCrLf
			Strsql += "AND StrConcepto in (" & vbCrLf
			Strsql += "Select TblNovedadesTurnoP.StrConcepto" & vbCrLf
			Strsql += "From TblNovedadesTurnoP" & vbCrLf
			Strsql += "Inner Join  TblEmpleados on TblNovedadesTurnoP.IntTurno = tblEmpleados.IntTurno " & vbCrLf
			Strsql += "Inner Join  TblEmpleadosContratos on TblEmpleados.StrIdEmpleado = tblEmpleadosContratos.strempleado And TblEmpleados.IntContratoActual = tblEmpleadosContratos.IntContrato" & vbCrLf
			Strsql += "WHERE TblNovedadesTurnoP.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "AND TblNovedadesTurnoP.IntAno= " & AgnoActual & vbCrLf
			Strsql += "AND TblNovedadesTurnoP.IntPeriodo= " & PeriodoActual & vbCrLf
			Strsql += "And TblEmpleadosContratos.datFecIngreso >= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial") & "'" & vbCrLf
			Strsql += "And TblEmpleadosContratos.datFecIngreso <= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal") & "'" & vbCrLf
			Strsql += ") " & vbCrLf

			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

			'Elimina las Novedades del Turno del Periodo por empleados que se Retiraron
			Strsql = "Delete from TblLiquidacion" & vbCrLf
			Strsql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "AND IntAno= " & AgnoActual & vbCrLf
			Strsql += "AND IntPeriodo= " & PeriodoActual & vbCrLf
			Strsql += "AND StrEmpleado in (" & vbCrLf
			Strsql += "Select TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "From TblNovedadesTurnoP" & vbCrLf
			Strsql += "Inner Join  TblEmpleados on TblNovedadesTurnoP.IntTurno = tblEmpleados.IntTurno " & vbCrLf
			Strsql += "Inner Join  TblEmpleadosContratos on TblEmpleados.StrIdEmpleado = tblEmpleadosContratos.strempleado And TblEmpleados.IntContratoActual = tblEmpleadosContratos.IntContrato" & vbCrLf
			Strsql += "WHERE TblNovedadesTurnoP.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "AND TblNovedadesTurnoP.IntAno= " & AgnoActual & vbCrLf
			Strsql += "AND TblNovedadesTurnoP.IntPeriodo= " & PeriodoActual & vbCrLf
			Strsql += "And TblEmpleadosContratos.datFecRetiro >= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial") & "'" & vbCrLf
			Strsql += "And TblEmpleadosContratos.datFecRetiro <= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal") & "'" & vbCrLf
			Strsql += ") " & vbCrLf
			Strsql += "AND StrConcepto in (" & vbCrLf
			Strsql += "Select TblNovedadesTurnoP.StrConcepto" & vbCrLf
			Strsql += "From TblNovedadesTurnoP" & vbCrLf
			Strsql += "Inner Join  TblEmpleados on TblNovedadesTurnoP.IntTurno = tblEmpleados.IntTurno " & vbCrLf
			Strsql += "Inner Join  TblEmpleadosContratos on TblEmpleados.StrIdEmpleado = tblEmpleadosContratos.strempleado And TblEmpleados.IntContratoActual = tblEmpleadosContratos.IntContrato" & vbCrLf
			Strsql += "WHERE TblNovedadesTurnoP.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "AND TblNovedadesTurnoP.IntAno= " & AgnoActual & vbCrLf
			Strsql += "AND TblNovedadesTurnoP.IntPeriodo= " & PeriodoActual & vbCrLf
			Strsql += "And TblEmpleadosContratos.datFecRetiro >= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial") & "'" & vbCrLf
			Strsql += "And TblEmpleadosContratos.datFecRetiro <= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal") & "'" & vbCrLf
			Strsql += ") " & vbCrLf

			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

			'Elimina las Novedades del Turno Generales por empleados que ingresaron
			Strsql = "Delete from TblLiquidacion" & vbCrLf
			Strsql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "AND IntAno= " & AgnoActual & vbCrLf
			Strsql += "AND IntPeriodo= " & PeriodoActual & vbCrLf
			Strsql += "AND StrEmpleado in (" & vbCrLf
			Strsql += "Select TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "From TblNovedadesTurnoG" & vbCrLf
			Strsql += "Inner Join  TblEmpleados on TblNovedadesTurnoG.IntTurno = tblEmpleados.IntTurno " & vbCrLf
			Strsql += "Inner Join  TblEmpleadosContratos on TblEmpleados.StrIdEmpleado = tblEmpleadosContratos.strempleado And TblEmpleados.IntContratoActual = tblEmpleadosContratos.IntContrato" & vbCrLf
			Strsql += "WHERE TblNovedadesTurnoG.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "AND TblNovedadesTurnoG.IntAno= " & AgnoActual & vbCrLf
			Strsql += "And TblEmpleadosContratos.datFecIngreso >= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial") & "'" & vbCrLf
			Strsql += "And TblEmpleadosContratos.datFecIngreso <= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal") & "'" & vbCrLf
			Strsql += ") " & vbCrLf
			Strsql += "AND StrConcepto in (" & vbCrLf
			Strsql += "Select TblNovedadesTurnoG.StrConcepto" & vbCrLf
			Strsql += "From TblNovedadesTurnoG" & vbCrLf
			Strsql += "Inner Join  TblEmpleados on TblNovedadesTurnoG.IntTurno = tblEmpleados.IntTurno " & vbCrLf
			Strsql += "Inner Join  TblEmpleadosContratos on TblEmpleados.StrIdEmpleado = tblEmpleadosContratos.strempleado And TblEmpleados.IntContratoActual = tblEmpleadosContratos.IntContrato" & vbCrLf
			Strsql += "WHERE TblNovedadesTurnoG.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "AND TblNovedadesTurnoG.IntAno= " & AgnoActual & vbCrLf
			Strsql += "And TblEmpleadosContratos.datFecIngreso >= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial") & "'" & vbCrLf
			Strsql += "And TblEmpleadosContratos.datFecIngreso <= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal") & "'" & vbCrLf
			Strsql += ") " & vbCrLf

			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

			'Elimina las Novedades del Turno  Generales por empleados que se Retiraron
			Strsql = "Delete from TblLiquidacion" & vbCrLf
			Strsql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "AND IntAno= " & AgnoActual & vbCrLf
			Strsql += "AND IntPeriodo= " & PeriodoActual & vbCrLf
			Strsql += "AND StrEmpleado in (" & vbCrLf
			Strsql += "Select TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "From TblNovedadesTurnoG" & vbCrLf
			Strsql += "Inner Join  TblEmpleados on TblNovedadesTurnoG.IntTurno = tblEmpleados.IntTurno " & vbCrLf
			Strsql += "Inner Join  TblEmpleadosContratos on TblEmpleados.StrIdEmpleado = tblEmpleadosContratos.strempleado And TblEmpleados.IntContratoActual = tblEmpleadosContratos.IntContrato" & vbCrLf
			Strsql += "WHERE TblNovedadesTurnoG.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "AND TblNovedadesTurnoG.IntAno= " & AgnoActual & vbCrLf
			Strsql += "And TblEmpleadosContratos.datFecRetiro >= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial") & "'" & vbCrLf
			Strsql += "And TblEmpleadosContratos.datFecRetiro <= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal") & "'" & vbCrLf
			Strsql += ") " & vbCrLf
			Strsql += "AND StrConcepto in (" & vbCrLf
			Strsql += "Select TblNovedadesTurnoG.StrConcepto" & vbCrLf
			Strsql += "From TblNovedadesTurnoG" & vbCrLf
			Strsql += "Inner Join  TblEmpleados on TblNovedadesTurnoG.IntTurno = tblEmpleados.IntTurno " & vbCrLf
			Strsql += "Inner Join  TblEmpleadosContratos on TblEmpleados.StrIdEmpleado = tblEmpleadosContratos.strempleado And TblEmpleados.IntContratoActual = tblEmpleadosContratos.IntContrato" & vbCrLf
			Strsql += "WHERE TblNovedadesTurnoG.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "AND TblNovedadesTurnoG.IntAno= " & AgnoActual & vbCrLf
			Strsql += "And TblEmpleadosContratos.datFecRetiro >= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaInicial") & "'" & vbCrLf
			Strsql += "And TblEmpleadosContratos.datFecRetiro <= '" & Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, PeriodoActual, "DatFechaFinal") & "'" & vbCrLf
			Strsql += ") " & vbCrLf

			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		Catch ex As Exception

		End Try

	End Sub
	''' <summary>
	''' Actualiza la liquidación todos los conceptos ingresados con valor 3 en la columna de sistema en las novedades del periodo.
	''' </summary>
	''' <param name="CboSucursal">Sucursal</param>
	''' <param name="CboCCosto">Centro de Costo</param>
	''' <param name="CboSubCCosto1">Sub Centro Costo</param>
	''' <param name="CboEmpleado">Empleado</param>
	''' <remarks></remarks>
	Private Sub ActualizaLiquidacion(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String
		Dim StrCondicion As String
		Try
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
				EmpresaActual = obj_variables_globales.EmpresaActual
				AgnoActual = obj_variables_globales.AgnoActual
				PeriodoActual = obj_variables_globales.PeriodoActual
				IdAplicativo = obj_variables_globales.IdAplicativo
				PeriodosAno1 = obj_variables_globales.PeriodosAno1
				FechaInicial = obj_variables_globales.FechaInicial
				FechaFinal = obj_variables_globales.FechaFinal
				GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
			End If
			StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblNovedadesP.StrSucursal", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblNovedadesP.StrCCosto", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblNovedadesP.StrSubCCosto", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblNovedadesP.StrEmpleado", obj_variables_globales)


			Strsql = "UPDATE TblLiquidacion SET TblLiquidacion.intValor = TblNovedadesP.IntValor" & vbCrLf
			Strsql += ",TblLiquidacion.Inthoras = TblNovedadesP.IntHoras" & vbCrLf
			Strsql += ",TblLiquidacion.IntAcu = TblNovedadesP.IntAcu" & vbCrLf
			Strsql += "From TblLiquidacion" & vbCrLf
			Strsql += "inner join  TblEmpleados on TblLiquidacion.StrEmpleado = tblEmpleados.strIdEmpleado" & vbCrLf
			Strsql += "Inner Join TblNovedadesP On" & vbCrLf
			Strsql += "TblLiquidacion.IntEmpresa = TblNovedadesP.IntEmpresa" & vbCrLf
			Strsql += "And TblLiquidacion.IntAno = TblNovedadesP.IntAno" & vbCrLf
			Strsql += "And TblLiquidacion.IntPeriodo = TblNovedadesP.IntPeriodo" & vbCrLf
			Strsql += "And TblLiquidacion.StrEmpleado = TblNovedadesP.StrEmpleado" & vbCrLf
			Strsql += "And TblLiquidacion.IntContrato = TblNovedadesP.IntContrato" & vbCrLf
			Strsql += "And TblLiquidacion.StrConcepto = TblNovedadesP.StrConcepto" & vbCrLf
			Strsql += "And TblLiquidacion.IntDocumento = TblNovedadesP.IntDocumento" & vbCrLf
			Strsql += "And TblLiquidacion.DatFecha = TblNovedadesP.DatFecha" & vbCrLf
			Strsql += "WHERE TblLiquidacion.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
			Strsql += "AND TblLiquidacion.IntPeriodo=" & PeriodoActual & vbCrLf
			Strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
			Strsql += StrCondicion & vbCrLf
			Strsql += "AND TblNovedadesP.IntOrigen=3" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)



			Strsql = "SELECT " & EmpresaActual & vbCrLf
			Strsql += ",TblNovedadesP.IntAno" & vbCrLf
			Strsql += ",TblNovedadesP.IntPeriodo" & vbCrLf
			Strsql += ",TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += ",TblNovedadesP.IntContrato " & vbCrLf
			Strsql += ",TblConceptosNom.StrIdConcepto" & vbCrLf
			Strsql += ",TblNovedadesP.IntDocumento as Documento" & vbCrLf
			Strsql += ",TblNovedadesP.IntHoras " & vbCrLf
			Strsql += ",TblNovedadesP.IntValor " & vbCrLf
			Strsql += ",TblNovedadesP.DatFechaInicial" & vbCrLf
			Strsql += ",TblNovedadesP.DatFechaFinal " & vbCrLf
			Strsql += ",0 " & vbCrLf
			Strsql += ",0 " & vbCrLf
			Strsql += ",0 " & vbCrLf
			Strsql += ",TblNovedadesP.IntNomina as Nomina" & vbCr
			Strsql += ",TblNovedadesP.StrSucursal as Sucursal" & vbCrLf
			Strsql += ",TblNovedadesP.StrCCosto as CCosto" & vbCrLf
			Strsql += ",TblNovedadesP.StrSubCCosto as SubCCosto" & vbCrLf
			Strsql += ",TblNovedadesP.IntAcu as Acu" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",TblNovedadesP.DatFecha as Fecha" & vbCrLf
			Strsql += ",TblNovedadesP.IntHorasW " & vbCrLf
			Strsql += ",TblNovedadesP.StrObservaciones"
			Strsql += ",1" & vbCrLf
			Strsql += "From TblNovedadesP" & vbCrLf
			Strsql += "inner join  TblEmpleados on TblNovedadesp.StrEmpleado = tblEmpleados.stridempleado" & vbCrLf
			Strsql += "inner join  TblConceptosNom on TblNovedadesp.StrConcepto = TblConceptosNom.StridConcepto" & vbCrLf
			Strsql += "inner join  TblEmpleadosContratos on TblEmpleados.StrIdEmpleado = tblEmpleadosContratos.strempleado And TblEmpleados.IntContratoActual = tblEmpleadosContratos.IntContrato" & vbCrLf
			Strsql += "left Join TblLiquidacion on TblLiquidacion.IntEmpresa = TblNovedadesP.IntEmpresa And TblLiquidacion.IntAno = TblNovedadesP.IntAno" & vbCrLf
			Strsql += "And TblLiquidacion.IntPeriodo = TblNovedadesP.IntPeriodo And TblLiquidacion.StrEmpleado = TblNovedadesP.StrEmpleado" & vbCrLf
			Strsql += "And TblLiquidacion.IntContrato = TblNovedadesP.IntContrato And TblLiquidacion.StrConcepto = TblNovedadesP.StrConcepto And TblLiquidacion.IntDocumento = TblNovedadesP.IntDocumento" & vbCrLf
			Strsql += "WHERE TblNovedadesP.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And TblNovedadesP.IntAno = " & AgnoActual & vbCrLf
			Strsql += "AND TblNovedadesP.IntPeriodo=" & PeriodoActual & vbCrLf
			Strsql += "AND TblNovedadesP.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			Strsql += StrCondicion & vbCrLf
			Strsql += "AND TblNovedadesP.IntOrigen=3" & vbCrLf
			Strsql += "AND TblLiquidacion.IntOrigen is null" & vbCrLf
			Cl_FuncionesBD.TblLiquidacionInsertar(Strsql, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, obj_variables_globales)

		Catch ex As Exception

		End Try

	End Sub

	Public Sub ActualizaApoyoSostenimiento(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto1 As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String
		Dim StrCondicion As String
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
		End If


		Try
			StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblLiquidacion.StrSucursal", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblLiquidacion.StrCCosto", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto1, "TblLiquidacion.StrSubCCosto", obj_variables_globales)
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblLiquidacion.StrEmpleado", obj_variables_globales)

			Strsql = "Update TblLiquidacion Set StrConcepto =  '" & Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoApoyoSostenimiento", obj_variables_globales) & "'" & vbCrLf
			Strsql += "From TblLiquidacion " & vbCrLf
			Strsql += "inner join  TblEmpleados On TblLiquidacion.StrEmpleado = tblEmpleados.stridempleado" & vbCrLf
			Strsql += "inner join  TblEmpleadosContratos On TblEmpleados.StrIdEmpleado = tblEmpleadosContratos.strempleado And TblEmpleados.IntContratoActual = tblEmpleadosContratos.IntContrato" & vbCrLf
			Strsql += "WHERE TblLiquidacion.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
			Strsql += "And TblLiquidacion.IntPeriodo=" & PeriodoActual & vbCrLf
			Strsql += "And TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			Strsql += "And StrConcepto = '" & Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoBasico", obj_variables_globales) & "'" & vbCrLf
			Strsql += StrCondicion & vbCrLf
			Strsql += " AND StrTipoCotizante In (12 ,19)"

			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
		Catch ex As Exception
			Throw
		End Try
	End Sub
End Class
