Imports FworkHgi
Imports System.IO
Imports FworkHgi.Cl_FuncionesTexto

Public Class Ctrl_FrmPlanillaUnica
	Private forma As FrmPlanillaUnica
	Private cmd As Cl_EjecutarSQL
	Public Strsql As String
	Public StrCondicion As String = ""


	Public Sub New(ByVal form As FrmPlanillaUnica)
		forma = form
		cmd = New Cl_EjecutarSQL()
	End Sub


	Public Sub GenerarPlanillaU()
		Dim CboEmpleado As New HgiComboTabla
		CboEmpleado.TxtClave.Text = "*"
		Dim Strsql As String
		Dim FechaI As Date
		Dim FechaF As Date
		FechaI = Cl_VariablesGlobales.AgnoActual & "-" & Cl_VariablesGlobales.MesActual & "-01"
		FechaF = Cl_VariablesGlobales.AgnoActual & "-" & Cl_VariablesGlobales.MesActual & "-" & Cl_FuncionesFecha.DiasMes(Cl_VariablesGlobales.MesActual)

		StrCondicion = Cl_FuncionesBD.GetCondCombo(forma.CboSucursal, "TblEmpleados.StrSucursal")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblCCosto1, "TblEmpleados.StrCCosto")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblSubCCosto, "TblEmpleados.StrSubCCosto")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblEmpleados, "TblEmpleados.StrIdEmpleado")
		'Se adiciona el recalculo de los acumulados para que tome el saldo real del empleado
		'Ya que no se sabe si se modificaron los Concepto despues de realizar la liquidacion de la nomina
		Call Ctrl_GeneralNomina.LeerAcumulados(CboEmpleado, 0, False, 0, 1, FechaI, FechaF, True, 0)
		Call Ctrl_GeneralNomina.DiasEmpleadosMes(CboEmpleado, Cl_VariablesGlobales.MesActual, 0)


		forma.Ley1429 = Cl_FuncionesBD.GetEmpresaCampoByte("IntLey1429")
		forma.Ley1604 = Cl_FuncionesBD.GetEmpresaCampoByte("IntLey1604")

		Strsql = "Delete  From  TblPlu2" & vbCrLf
		Strsql += "Where  IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And  Intano = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And  Intmes = " & Cl_VariablesGlobales.MesActual & vbCrLf
		Strsql += "And  StrTipoPlanilla = '" & forma.CboTipoPlanilla.Text & "'" & vbCrLf
		Strsql += "And StrEmpleado in (Select StrIdEmpleado From TblEmpleados Where StrIdEmpleado <> '0'" & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += ")" & vbCrLf
		Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)


		Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "," & Cl_VariablesGlobales.MesActual & vbCrLf
		Strsql += ",'" & forma.CboTipoPlanilla.Text & "'" & vbCrLf
		Strsql += ",TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += ",TblEmpleadosContratos.IntContrato" & vbCrLf
		Strsql += ",TblEmpleados.StrNombre" & vbCrLf
		If forma.Ley1429 = 1 Or forma.Ley1604 = 1 Then
			Strsql += ",'S'" & vbCrLf
		Else
			Strsql += ",'N'" & vbCrLf
		End If
		Strsql += ",TblEmpleadosContratos.IntSalarioActual" & vbCrLf
		Strsql += ",left(TblEmpleados.StrFondoPensiones,6)" & vbCrLf
		Strsql += ",''" & vbCrLf
		Strsql += ",left(TblEmpleados.StrFondoSalud,6)" & vbCrLf
		Strsql += ",''" & vbCrLf
		Strsql += ",left(TblEmpleados.StrAsf,6)" & vbCrLf
		If Cl_FuncionesBD.GetEmpresaCampoByte("IntDestajo") = 1 Then
			Strsql += ", case when QryAcumulados.IntHoras7/InthorasBase > 30 Then  30 else QryAcumulados.IntHoras7/InthorasBase End" & vbCrLf
			Strsql += ", case when QryAcumulados.IntHoras4/InthorasBase > 30 Then  30 else QryAcumulados.IntHoras4/InthorasBase End" & vbCrLf
			Strsql += ", case when QryAcumulados.IntHoras8/InthorasBase > 30 Then  30 else QryAcumulados.IntHoras8/InthorasBase End" & vbCrLf
			Strsql += ", case when QryAcumulados.IntHoras9/InthorasBase > 30 Then  30 else QryAcumulados.IntHoras9/InthorasBase End" & vbCrLf
			Strsql += ", case when QryAcumulados.IntHoras10/InthorasBase > 30 Then  30 else QryAcumulados.IntHoras10/InthorasBase End" & vbCrLf
		Else
			Strsql += ", case when ROUND(QryAcumulados.IntHoras7 / TblEmpleados.IntHorasDia, 0) > 30 Then  30 else ROUND(QryAcumulados.IntHoras7 / TblEmpleados.IntHorasDia, 0) End" & vbCrLf
			Strsql += ", case when ROUND(QryAcumulados.IntHoras4 / TblEmpleados.IntHorasDia, 0) > 30 Then  30 else ROUND(QryAcumulados.IntHoras4 / TblEmpleados.IntHorasDia, 0) End" & vbCrLf
			Strsql += ", case when ROUND(QryAcumulados.IntHoras8 / TblEmpleados.IntHorasDia, 0) > 30 Then  30 else ROUND(QryAcumulados.IntHoras8 / TblEmpleados.IntHorasDia, 0) End" & vbCrLf
			Strsql += ", case when ROUND(QryAcumulados.IntHoras9 / TblEmpleados.IntHorasDia, 0) > 30 Then  30 else ROUND(QryAcumulados.IntHoras9 / TblEmpleados.IntHorasDia, 0) End" & vbCrLf
			Strsql += ", case when ROUND(QryAcumulados.IntHoras10 / TblEmpleados.IntHorasDia, 0) > 30 Then  30 else ROUND(QryAcumulados.IntHoras10 / TblEmpleados.IntHorasDia, 0) End" & vbCrLf

		End If
		Strsql += ",QryAcumulados.IntValor7" & vbCrLf
		Strsql += ",QryAcumulados.IntValor4" & vbCrLf
		Strsql += ",QryAcumulados.IntValor8" & vbCrLf
		Strsql += ",QryAcumulados.IntValor9" & vbCrLf
		Strsql += ",QryAcumulados.IntValor10" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ", case when TblEmpleados.InTUpcAdicional > 0 Then  TblEmpleados.InTUpcAdicional else 0 End" & vbCrLf
		Strsql += "FROM TblEmpleados" & vbCrLf
		Strsql += "Inner Join TblEmpleadosContratos on TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		If Cl_FuncionesBD.GetEmpresaCampoByte("IntDestajo") = 1 Then
			Strsql += "Inner Join Tblturnos on Tblturnos.IntIdturno = TblEmpleados.Intturno" & vbCrLf
		End If
		Strsql += "Left Join TblAcumulado on TblAcumulado.StrEmpleado = TblEmpleadosContratos.StrEmpleado and TblAcumulado.IntContrato = TblEmpleadosContratos.IntContrato" & vbCrLf
		Strsql += "Inner Join QryAcumulados on QryAcumulados.StrEmpleado = TblEmpleadosContratos.StrEmpleado and QryAcumulados.IntContrato = TblEmpleadosContratos.IntContrato" & vbCrLf
		Strsql += "Where TblEmpleados.intEmpresaE =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And QryAcumulados.intano =" & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And QryAcumulados.intmes =" & Cl_VariablesGlobales.MesActual & vbCrLf
		Strsql += "And IntMarcado = 0" & vbCrLf
		If forma.CboTipoPlanilla.Text = "K" Then
			Strsql += "And TblEmpleadosContratos.StrTipoCotizante = '23'" & vbCrLf
		Else
			Strsql += "And TblEmpleadosContratos.StrTipoCotizante <> '23'" & vbCrLf
		End If
		Strsql += "And QryAcumulados.StrEmpleado in (Select StrIdEmpleado From TblEmpleados Where StrIdEmpleado <> '0'" & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += ")" & vbCrLf
		Cl_FuncionesBD.TblPlU2Insertar(Strsql, 1, "Ninguna", 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)
		'CargarVacaciones(FechaI, FechaF)
		'Se quita por caso 173892


		CargarSalarios(FechaI, FechaF)
	End Sub
	''' <summary>
	''' consulta y carga que cantidad de horas tubo por cada una de las novedades
	''' </summary>
	''' <param name="PFechaI">fecha inicial</param>
	''' <param name="PFechaF">fecha final</param>
	''' <remarks></remarks>
	Private Sub CargarIncapacidadesNovedades(ByVal PFechaI As Date, ByVal PFechaF As Date)
		Dim Strsql As String

		Dim Cmd As New Cl_EjecutarSQL
		Dim Dt As DataTable
		Dim j As Integer
		Dim i As Integer
		Dim k As Integer
		Dim z As Integer
		Dim Empleado As String
		Dim HEG As Integer
		Dim HLM As Integer
		Dim HAT As Integer
		Dim HLNR As Integer
		Dim HAUS As Integer
		Dim HLR As Integer
		Dim HVAC As Integer
		Dim DiasLab As Integer
		Dim TDiasLab As Integer
		Dim PIntIBCP As Double
		Dim PIntIbcS As Double
		Dim PIntIbcRP As Double
		Dim PIntIbcCCF As Double
		Dim PIntIbcPF As Double
		Dim Contrato As Integer



		Strsql = "SELECT TblEmpleados.StrIdEmpleado as Empleado" & vbCrLf
		Strsql += ",Abs(IntHoras1) / TblEmpleados.IntHorasDia as HEG " & vbCrLf
		Strsql += ",Abs(IntHoras2) / TblEmpleados.IntHorasDia as HLM " & vbCrLf
		Strsql += ",Abs(IntHoras3) / TblEmpleados.IntHorasDia as HAT " & vbCrLf
		Strsql += ",Abs(IntHoras5) / TblEmpleados.IntHorasDia as HLNR " & vbCrLf
		Strsql += ",Abs(IntHoras6) / TblEmpleados.IntHorasDia as HAUS " & vbCrLf
		Strsql += ",QryAcumulados.IntValor7 as IntIBCP" & vbCrLf
		Strsql += ",QryAcumulados.IntValor4 as IntIbcS" & vbCrLf
		Strsql += ",QryAcumulados.IntValor8 as IntIbcRP" & vbCrLf
		Strsql += ",QryAcumulados.IntValor9 as IntIbcCCF" & vbCrLf
		Strsql += ",QryAcumulados.IntValor10 as IntIbcPF" & vbCrLf
		Strsql += ",QryAcumulados.intContrato as Contrato " & vbCrLf
		Strsql += "From QryAcumulados" & vbCrLf & vbCrLf
		Strsql += "Inner Join TblEmpleados on  QryAcumulados.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "Inner Join TblEmpleadosContratos on TblEmpleadosContratos.StrEmpleado = QryAcumulados.StrEmpleado and QryAcumulados.IntContrato = TblEmpleadosContratos.IntContrato" & vbCrLf
		Strsql += "WHERE IntEmpresaE = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
		Strsql += "And IntMarcado = 0" & vbCrLf
		If forma.CboTipoPlanilla.Text = "K" Then
			Strsql += "And TblEmpleadosContratos.StrTipoCotizante = '23'" & vbCrLf
		Else
			Strsql += "And TblEmpleadosContratos.StrTipoCotizante <> '23'" & vbCrLf
		End If
		Strsql += StrCondicion
		Dt = Cmd.SelectSql(Strsql)
		For j = 0 To Dt.Rows.Count - 1

			Empleado = Dt.Rows(j)("Empleado")
			If Empleado = "1128269475" Then
				Empleado = Empleado
			End If

			HEG = Dt.Rows(j)("HEG")
			HLM = Dt.Rows(j)("HLM")
			HAT = Dt.Rows(j)("HAT")
			HLNR = Dt.Rows(j)("HLNR")
			HAUS = Dt.Rows(j)("HAUS")
			PIntIBCP = Dt.Rows(j)("IntIBCP")
			PIntIbcS = Dt.Rows(j)("IntIbcS")
			PIntIbcRP = Dt.Rows(j)("IntIbcRP")
			PIntIbcCCF = Dt.Rows(j)("IntIbcCCF")
			PIntIbcPF = Dt.Rows(j)("IntIbcPF")
			Contrato = Dt.Rows(j)("Contrato")

			DiasLab = Cl_FuncionesBD.GetPlanillaUCampoInteger(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.MesActual, Empleado, "IntDiasCotP", Contrato)
			'si tiene horas de incapacidad general ingresa a crear cada uno de los registros en laplanilla unica
			If HEG > 0 Then
				Dim dataHEG As DataTable = GetLicencia(1, Empleado, Contrato)

				If dataHEG.Rows.Count > 0 Then
					For k = 0 To dataHEG.Rows.Count - 1

						HEG = CInt(dataHEG.Rows(k)("Horas"))
						HEG = HEG / Cl_FuncionesBD.GetEmpleadoCampoInteger(Empleado, "IntHorasDia")

						If HEG > 0 Then
							TDiasLab = DiasLab - HEG

							If dataHEG.Rows(k)("TipoConcepto") = 1 Then
								GeneraNuevoRegistro(HEG, DiasLab, Empleado, dataHEG.Rows(k)("fechaIni"), dataHEG.Rows(k)("fechaFin"), "IGE", dataHEG.Rows(k)("Periodo"), dataHEG.Rows(k)("Documento"), dataHEG.Rows(k)("Concepto"), Contrato)
								MarcarNovedades("IGE", TDiasLab, DiasLab, HEG, Empleado, dataHEG.Rows(k)("Periodo"), dataHEG.Rows(k)("Documento"), dataHEG.Rows(k)("Concepto"), Contrato)
							Else
								GeneraNuevoRegistroPromedio(HEG, DiasLab, Empleado, dataHEG.Rows(k)("fechaIni"), dataHEG.Rows(k)("fechaFin"), "IGE")
								MarcarNovedadesPromedio(PIntIBCP, PIntIbcS, PIntIbcCCF, PIntIbcPF, PIntIbcRP, TDiasLab, DiasLab, HEG, Empleado, False, Contrato)
							End If


						End If
					Next
				End If
			End If
			'si tiene horas de licencia de maternidad ingresa a crear cada uno de los registros en la planilla unica
			If HLM > 0 Then
				Dim dataHLM As DataTable = GetLicencia(2, Empleado, Contrato)

				If dataHLM.Rows.Count > 0 Then
					For k = 0 To dataHLM.Rows.Count - 1

						HLM = CDbl(dataHLM.Rows(k)("Horas"))
						HLM = HLM / Cl_FuncionesBD.GetEmpleadoCampoDouble(Empleado, "IntHorasDia")

						If HLM > 0 Then

							TDiasLab = DiasLab - HLM
							GeneraNuevoRegistro(HLM, DiasLab, Empleado, dataHLM.Rows(k)("fechaIni"), dataHLM.Rows(k)("fechaFin"), "LMA", dataHLM.Rows(k)("Periodo"), dataHLM.Rows(k)("Documento"), dataHLM.Rows(k)("Concepto"), Contrato)
							MarcarNovedades("LMA", TDiasLab, DiasLab, HLM, Empleado, dataHLM.Rows(k)("Periodo"), dataHLM.Rows(k)("Documento"), dataHLM.Rows(k)("Concepto"), Contrato)
						End If
					Next
				End If
			End If
			'si tiene horas de accidente de trabajo  ingresa a crear cada uno de los registros en la planilla unica
			If HAT > 0 Then

				Dim dataHAT As DataTable = GetLicencia(3, Empleado, Contrato)

				If dataHAT.Rows.Count > 0 Then
					For k = 0 To dataHAT.Rows.Count - 1

						HAT = CInt(dataHAT.Rows(k)("Horas"))
						HAT = HAT / Cl_FuncionesBD.GetEmpleadoCampoInteger(Empleado, "IntHorasDia")

						If HAT > 0 Then

							TDiasLab = DiasLab - HAT
							GeneraNuevoRegistro(HAT, DiasLab, Empleado, dataHAT.Rows(k)("fechaIni"), dataHAT.Rows(k)("fechaFin"), "IRP", dataHAT.Rows(k)("Periodo"), dataHAT.Rows(k)("Documento"), dataHAT.Rows(k)("Concepto"), Contrato)
							MarcarNovedades("IRP", TDiasLab, DiasLab, HAT, Empleado, dataHAT.Rows(k)("Periodo"), dataHAT.Rows(k)("Documento"), dataHAT.Rows(k)("Concepto"), Contrato)
						End If
					Next
				End If

			End If
			'si tiene horas de licencia no remunerada ingresa a crear cada uno de los registros en la planilla unica
			If HLNR > 0 Then

				Dim dataLNR As DataTable = GetLicencia(5, Empleado, Contrato)

				If dataLNR.Rows.Count > 0 Then
					For k = 0 To dataLNR.Rows.Count - 1

						HLNR = CInt(dataLNR.Rows(k)("Horas"))
						HLNR = HLNR / Cl_FuncionesBD.GetEmpleadoCampoInteger(Empleado, "IntHorasDia")

						If HLNR > 0 Then

							TDiasLab = DiasLab - HLNR
							GeneraNuevoRegistroBasico(HLNR, DiasLab, Empleado, dataLNR.Rows(k)("fechaIni"), dataLNR.Rows(k)("fechaFin"), "SLN", Contrato)
							MarcarNovedadesPromedio(PIntIBCP, PIntIbcS, PIntIbcCCF, PIntIbcPF, PIntIbcRP, TDiasLab, DiasLab, HLNR, Empleado, True, Contrato)


						End If
					Next
				End If

			End If
			'si tiene horas de ausentismo ingresa a crear cada uno de los registros en la planilla unica
			If HAUS > 0 Then

				Dim dataHAUS As DataTable = GetLicencia(6, Empleado, Contrato)

				If dataHAUS.Rows.Count > 0 Then
					For k = 0 To dataHAUS.Rows.Count - 1

						HAUS = CInt(dataHAUS.Rows(k)("Horas"))
						HAUS = HAUS / Cl_FuncionesBD.GetEmpleadoCampoInteger(Empleado, "IntHorasDia")

						If HAUS > 0 Then

							TDiasLab = DiasLab - HAUS
							GeneraNuevoRegistroBasico(HAUS, DiasLab, Empleado, dataHAUS.Rows(k)("fechaIni"), dataHAUS.Rows(k)("fechaFin"), "SLN", Contrato)
							MarcarNovedadesPromedio(PIntIBCP, PIntIbcS, PIntIbcCCF, PIntIbcPF, PIntIbcRP, TDiasLab, DiasLab, HAUS, Empleado, False, Contrato)
						End If
					Next
				End If

			End If

			'valida si tiene licencia remunerada para crear la novedad en planilla unica
			Dim dataLR As DataTable = GetLicencia(11, Empleado, Contrato)

			If dataLR.Rows.Count > 0 Then
				For i = 0 To dataLR.Rows.Count - 1
					HLR = CInt(dataLR.Rows(i)("Horas"))
					Try
						HLR = HLR / Cl_FuncionesBD.GetEmpleadoCampoInteger(Empleado, "IntHorasDia")
					Catch ex As Exception
						HLR = HLR / 8
					End Try


					If HLR > 0 Then

						TDiasLab = DiasLab - HLR
						GeneraNuevoRegistro(HLR, DiasLab, Empleado, dataLR.Rows(i)("fechaIni"), dataLR.Rows(i)("fechaFin"), "LR", dataLR.Rows(i)("Periodo"), dataLR.Rows(i)("Documento"), dataLR.Rows(i)("Concepto"), Contrato)
						MarcarNovedades("LR", TDiasLab, DiasLab, HLR, Empleado, dataLR.Rows(i)("Periodo"), dataLR.Rows(i)("Documento"), dataLR.Rows(i)("Concepto"), Contrato)

					End If
				Next
			End If

			'valida si tiene vacaciones para crear la novedad en planilla unica
			Dim dataVAC As DataTable = GetVacacionesDisfrutadas(Empleado)

			If dataVAC.Rows.Count > 0 Then

				'caso - 702724
				'Se valida si las vacaciones del empleado son en el mismo mes y tiene habilitado este parametro
				Dim val_liq_mes As Double = 0
				Dim mes_vac_liq As Boolean = False

				If Cl_VariablesGlobales.VacacionesIBCParafiscales = 1 Then
					Dim fecha_vac_fin As DateTime
					Dim fecha_vac_ini As DateTime
					For z = 0 To dataVAC.Rows.Count - 1
						If z = 0 Then
							fecha_vac_fin = dataVAC.Rows(z)("fechaFin")
						Else
							fecha_vac_ini = dataVAC.Rows(z)("fechaIni")
						End If
					Next
					Dim mes_vac As Integer = Cl_FuncionesFecha.MesesEntreFechas(fecha_vac_fin, fecha_vac_ini, 0)

					If mes_vac = 0 Then
						mes_vac_liq = True
					End If

				End If


				For z = 0 To dataVAC.Rows.Count - 1
					HVAC = CInt(dataVAC.Rows(z)("Dias"))
					Try
						HVAC = HVAC / Cl_FuncionesBD.GetEmpleadoCampoInteger(Empleado, "IntHorasDia")
					Catch ex As Exception
						HVAC = HVAC / 8
					End Try

					'Si tiene vacaciones en el mismo mes se obtiene el acumulado por cada periodo del empleado correspondiente a las vacaciones
					If mes_vac_liq = True And HVAC > 0 Then
						Dim PStrsql As String

						PStrsql = "SELECT intAcu " & vbCrLf
						PStrsql += "FROM TblLiquidacion" & vbCrLf
						PStrsql += "where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
						PStrsql += "And  IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
						PStrsql += "And  IntPeriodo = " & dataVAC.Rows(z)("Periodo") & vbCrLf
						PStrsql += "And  StrEmpleado = '" & Empleado & "'" & vbCrLf
						PStrsql += "And  IntContrato = " & Contrato & vbCrLf
						PStrsql += "And  StrConcepto  = " & dataVAC.Rows(z)("Concepto") & vbCrLf
						Try
							val_liq_mes = Cl_VariablesGlobales.RetornaSql(PStrsql)
						Catch ex As Exception
						End Try


					End If

					If HVAC > 0 Then
						TDiasLab = DiasLab - HVAC
						GeneraNuevoRegistro(HVAC, DiasLab, Empleado, dataVAC.Rows(z)("fechaIni"), dataVAC.Rows(z)("fechaFin"), "VAC", dataVAC.Rows(z)("Periodo"), dataVAC.Rows(z)("Documento"), dataVAC.Rows(z)("Concepto"), Contrato, val_liq_mes)
						MarcarNovedades("VAC", TDiasLab, DiasLab, HVAC, Empleado, dataVAC.Rows(z)("Periodo"), dataVAC.Rows(z)("Documento"), dataVAC.Rows(z)("Concepto"), Contrato, val_liq_mes)
						ActualizaVacaciones(HVAC, DiasLab, Empleado, dataVAC.Rows(z)("Periodo"), dataVAC.Rows(z)("Documento"), dataVAC.Rows(z)("Concepto"))
					End If
				Next

			End If


		Next

	End Sub
	''' <summary>
	''' Genera un nuevo registro en la planilla
	''' </summary>
	''' <param name="TDiasNovedad">Total días de la novedad a ingresar</param>
	''' <param name="DiasLab">Días laborados</param>
	''' <param name="Empleado">Empleado</param>
	''' <param name="Vac_liq_mes">Si el empleado tiene Vacaciones en el mismo mes y tiene habilitado el parametro de vacaciones en parafiscales</param>
	''' <remarks></remarks>
	Private Sub GeneraNuevoRegistro(ByVal TDiasNovedad As Integer, ByVal DiasLab As Integer, ByVal Empleado As String, ByVal DatFechaI As String, ByVal DatFechaF As String, ByVal PTipoNovedad As String, ByVal Periodo As String, ByVal NumDocumento As Integer, ByVal Concepto As String, ByVal Pcontrato As Integer, Optional ByVal Vac_liq_mes As Double = 0)

		Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "," & Cl_VariablesGlobales.MesActual & vbCrLf
		Strsql += ",'" & forma.CboTipoPlanilla.Text & "'" & vbCrLf
		Strsql += ",TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += ",TblEmpleadosContratos.IntContrato" & vbCrLf
		Strsql += ",TblEmpleados.StrNombre" & vbCrLf
		If forma.Ley1429 = 1 Or forma.Ley1604 = 1 Then
			Strsql += ",'S'" & vbCrLf
		Else
			Strsql += ",'N'" & vbCrLf
		End If
		Strsql += ",TblEmpleadosContratos.IntSalarioActual" & vbCrLf
		Strsql += ",TblEmpleados.StrFondoPensiones" & vbCrLf
		Strsql += ",''" & vbCrLf
		Strsql += ", TblEmpleados.StrFondoSalud" & vbCrLf
		Strsql += ",''" & vbCrLf
		Strsql += ",TblEmpleados.StrAsf" & vbCrLf
		Strsql += "," & TDiasNovedad & vbCrLf
		Strsql += "," & TDiasNovedad & vbCrLf
		Strsql += "," & TDiasNovedad & vbCrLf
		Strsql += "," & TDiasNovedad & vbCrLf
		Strsql += "," & TDiasNovedad & vbCrLf
		Strsql += ",QryAcumuladosNov.IntValor7 " & vbCrLf
		Strsql += ",QryAcumuladosNov.IntValor4  " & vbCrLf
		Strsql += ",QryAcumuladosNov.IntValor8  " & vbCrLf
		If Vac_liq_mes = 0 Then
			Strsql += ",QryAcumuladosNov.IntValor9  " & vbCrLf
			Strsql += ",QryAcumuladosNov.IntValor10  " & vbCrLf
		Else
			Strsql += "," & Vac_liq_mes & vbCrLf
			Strsql += "," & Vac_liq_mes & vbCrLf
		End If

		Strsql += ",1"
		Strsql += ",'" & DatFechaI & "'" & vbCrLf
		Strsql += ",'" & DatFechaF & "'" & vbCrLf
		If PTipoNovedad = "LR" Then
			Strsql += ",'L' " & vbCrLf

		ElseIf PTipoNovedad = "IRP" Then
			Strsql += "," & TDiasNovedad & vbCrLf
		Else
			Strsql += ",'X' " & vbCrLf
		End If
		Strsql += ",0" & vbCrLf
		Strsql += "FROM TblEmpleados" & vbCrLf
		Strsql += "Inner Join TblEmpleadosContratos on TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "Inner Join QryAcumuladosNov on QryAcumuladosNov.StrEmpleado = TblEmpleadosContratos.StrEmpleado and QryAcumuladosNov.IntContrato = TblEmpleadosContratos.IntContrato" & vbCrLf
		Strsql += "WHERE IntEmpresaE = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And QryAcumuladosNov.intano =" & Cl_VariablesGlobales.AgnoActual
		Strsql += "And QryAcumuladosNov.intmes =" & Cl_VariablesGlobales.MesActual
		Strsql += "And IntMarcado = 0" & vbCrLf
		Strsql += "And StrIdEmpleado = '" & Empleado & "'" & vbCrLf
		Strsql += "And " & PTipoNovedad & " > 0" & vbCrLf
		Strsql += "And QryAcumuladosNov.Periodo=" & Periodo & vbCrLf
		Strsql += "And QryAcumuladosNov.Documento=" & NumDocumento & vbCrLf
		Strsql += "And QryAcumuladosNov.StrConcepto='" & Concepto & "'" & vbCrLf
		Strsql += "And QryAcumuladosNov.intContrato=" & Pcontrato & vbCrLf
		Cl_FuncionesBD.TblPlU2Insertar(Strsql, 1, PTipoNovedad, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)
	End Sub
	''' <summary>
	''' Genera un nuevo registro en la planilla por el promedio
	''' </summary>
	''' <param name="TDiasNovedad">Total días de la novedad a ingresar</param>
	''' <param name="DiasLab">Días laborados</param>
	''' <param name="Empleado">Empleado</param>
	''' <remarks></remarks>
	Private Sub GeneraNuevoRegistroPromedio(ByVal TDiasNovedad As Integer, ByVal DiasLab As Integer, ByVal Empleado As String, ByVal DatFechaI As String, ByVal DatFechaF As String, ByVal PTipoNovedad As String)

		Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "," & Cl_VariablesGlobales.MesActual & vbCrLf
		Strsql += ",'" & forma.CboTipoPlanilla.Text & "'" & vbCrLf
		Strsql += ",TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += ",TblEmpleadosContratos.IntContrato" & vbCrLf
		Strsql += ",TblEmpleados.StrNombre" & vbCrLf
		If forma.Ley1429 = 1 Or forma.Ley1604 = 1 Then
			Strsql += ",'S'" & vbCrLf
		Else
			Strsql += ",'N'" & vbCrLf
		End If
		Strsql += ",TblEmpleadosContratos.IntSalarioActual" & vbCrLf
		Strsql += ",TblEmpleados.StrFondoPensiones" & vbCrLf
		Strsql += ",''" & vbCrLf
		Strsql += ", TblEmpleados.StrFondoSalud" & vbCrLf
		Strsql += ",''" & vbCrLf
		Strsql += ",TblEmpleados.StrAsf" & vbCrLf
		Strsql += "," & TDiasNovedad & vbCrLf
		Strsql += "," & TDiasNovedad & vbCrLf
		Strsql += "," & TDiasNovedad & vbCrLf
		Strsql += "," & TDiasNovedad & vbCrLf
		Strsql += "," & TDiasNovedad & vbCrLf

		Strsql += ", case when " & DiasLab & " = 0 Then 0 else CEILING (QryAcumulados.IntValor7 / " & DiasLab & " * " & TDiasNovedad & ") End " & vbCrLf
		Strsql += ", case when " & DiasLab & " = 0 Then 0 else CEILING (QryAcumulados.IntValor4 / " & DiasLab & " * " & TDiasNovedad & ") End " & vbCrLf
		Strsql += ", case when " & DiasLab & " = 0 Then 0 else CEILING (QryAcumulados.IntValor8 / " & DiasLab & " * " & TDiasNovedad & ") End " & vbCrLf
		Strsql += ", case when " & DiasLab & " = 0 Then 0 else CEILING (QryAcumulados.IntValor9 / " & DiasLab & " * " & TDiasNovedad & ") End " & vbCrLf
		Strsql += ", case when " & DiasLab & " = 0 Then 0 else CEILING (QryAcumulados.IntValor10 / " & DiasLab & " * " & TDiasNovedad & " )End " & vbCrLf
		Strsql += ",1"
		Strsql += ",'" & DatFechaI & "'" & vbCrLf
		Strsql += ",'" & DatFechaF & "'" & vbCrLf
		If PTipoNovedad = "LR" Then
			Strsql += ",'L' " & vbCrLf

		ElseIf PTipoNovedad = "IRP" Then
			Strsql += "," & TDiasNovedad & vbCrLf
		Else
			Strsql += ",'X' " & vbCrLf
		End If
		Strsql += ",0" & vbCrLf
		Strsql += "FROM TblEmpleados" & vbCrLf
		Strsql += "Inner Join TblEmpleadosContratos on TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "Inner Join QryAcumulados on QryAcumulados.StrEmpleado = TblEmpleadosContratos.StrEmpleado and QryAcumulados.IntContrato = TblEmpleadosContratos.IntContrato" & vbCrLf
		Strsql += "WHERE IntEmpresaE = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And QryAcumulados.intano =" & Cl_VariablesGlobales.AgnoActual
		Strsql += "And QryAcumulados.intmes =" & Cl_VariablesGlobales.MesActual
		Strsql += "And IntMarcado = 0" & vbCrLf
		Strsql += "And StrIdEmpleado = '" & Empleado & "'" & vbCrLf
		Cl_FuncionesBD.TblPlU2Insertar(Strsql, 1, PTipoNovedad, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)
	End Sub

	''' <summary>
	''' Genera un nuevo registro en la planilla por el Basico
	''' </summary>
	''' <param name="TDiasNovedad">Total días de la novedad a ingresar</param>
	''' <param name="DiasLab">Días laborados</param>
	''' <param name="Empleado">Empleado</param>
	''' <remarks></remarks>
	Private Sub GeneraNuevoRegistroBasico(ByVal TDiasNovedad As Integer, ByVal DiasLab As Integer, ByVal Empleado As String, ByVal DatFechaI As String, ByVal DatFechaF As String, ByVal PTipoNovedad As String, ByVal PintContrato As Integer)

		Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "," & Cl_VariablesGlobales.MesActual & vbCrLf
		Strsql += ",'" & forma.CboTipoPlanilla.Text & "'" & vbCrLf
		Strsql += ",TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "," & PintContrato & vbCrLf
		Strsql += ",TblEmpleados.StrNombre" & vbCrLf
		If forma.Ley1429 = 1 Or forma.Ley1604 = 1 Then
			Strsql += ",'S'" & vbCrLf
		Else
			Strsql += ",'N'" & vbCrLf
		End If
		Strsql += ",TblEmpleadosContratos.IntSalarioActual" & vbCrLf
		Strsql += ",TblEmpleados.StrFondoPensiones" & vbCrLf
		Strsql += ",''" & vbCrLf
		Strsql += ", TblEmpleados.StrFondoSalud" & vbCrLf
		Strsql += ",''" & vbCrLf
		Strsql += ",TblEmpleados.StrAsf" & vbCrLf
		Strsql += "," & TDiasNovedad & vbCrLf
		Strsql += "," & TDiasNovedad & vbCrLf
		Strsql += "," & TDiasNovedad & vbCrLf
		Strsql += "," & TDiasNovedad & vbCrLf
		Strsql += "," & TDiasNovedad & vbCrLf

		Strsql += ",  CEILING (TblEmpleadosContratos.IntSalarioActual/30  * " & TDiasNovedad & ")  " & vbCrLf
		Strsql += ",  CEILING (TblEmpleadosContratos.IntSalarioActual/30  * " & TDiasNovedad & ")  " & vbCrLf
		Strsql += ",  CEILING (TblEmpleadosContratos.IntSalarioActual/30  * " & TDiasNovedad & ")  " & vbCrLf
		Strsql += ",  CEILING (TblEmpleadosContratos.IntSalarioActual/30  * " & TDiasNovedad & ")  " & vbCrLf
		Strsql += ",  CEILING (TblEmpleadosContratos.IntSalarioActual/30  * " & TDiasNovedad & " ) " & vbCrLf
		Strsql += ",1"
		Strsql += ",'" & DatFechaI & "'" & vbCrLf
		Strsql += ",'" & DatFechaF & "'" & vbCrLf
		If PTipoNovedad = "LR" Then
			Strsql += ",'L' " & vbCrLf

		ElseIf PTipoNovedad = "IRP" Then
			Strsql += "," & TDiasNovedad & vbCrLf
		Else
			Strsql += ",'X' " & vbCrLf
		End If
		Strsql += ",0" & vbCrLf
		Strsql += "FROM TblEmpleados" & vbCrLf
		Strsql += "Inner Join TblEmpleadosContratos on TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado  And TblEmpleadosContratos.IntContrato = TblEmpleados.IntContratoActual " & vbCrLf
		Strsql += "WHERE IntEmpresaE = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And IntMarcado = 0" & vbCrLf
		Strsql += "And StrIdEmpleado = '" & Empleado & "'" & vbCrLf

		Cl_FuncionesBD.TblPlU2Insertar(Strsql, 1, PTipoNovedad, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)
	End Sub


	''' <summary>
	''' Obtiene el valor Riesgo segun la parametización del concepto
	''' </summary>
	''' <param name="PCondicion">Condición por concepto</param>
	''' <param name="Empleado">empleado</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function GetTiempoRiesgo(ByVal PCondicion As String, ByVal Empleado As String) As Integer
		Dim Strsql As String


		Strsql = "Select IntHaceBaseH8 as riesgo" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "Left Join TblConceptosNom on TblConceptosNom.StrIdConcepto=TblLiquidacion.StrConcepto" & vbCrLf
		Strsql += "Left Join TblCalendarioNom on TblCalendarioNom.IntEmpresa=TblLiquidacion.IntEmpresa and TblCalendarioNom.IntAno=TblLiquidacion.IntAno and TblCalendarioNom.IntPeriodo=TblLiquidacion.IntPeriodo" & vbCrLf
		Strsql += "Where TblLiquidacion.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And TblLiquidacion.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And TblCalendarioNom.intmes = " & Cl_VariablesGlobales.MesActual & vbCrLf
		Strsql += PCondicion & vbCrLf
		Strsql += "And StrEmpleado = '" & Empleado & "'" & vbCrLf

		Try
			Return Cl_VariablesGlobales.RetornaSql(Strsql)
		Catch ex As Exception

		End Try
	End Function

	Private Sub MarcarNovedades(ByVal PtipoNovedad As String, ByVal TDiasLab As Integer, ByVal DiasLab As Integer, ByVal TDias As Integer, ByVal Empleado As String, ByVal Periodo As String, ByVal NumDocumento As Integer, ByVal Concepto As String, ByVal PContrato As Integer, Optional ByVal Vac_liq_mes As Double = 0)

		Dim Cmd As New Cl_EjecutarSQL
		Dim DtValor As DataTable
		Dim DtPadre As DataTable
		Dim i As Integer
		Try
			Strsql = "Update TblPlu2" & vbCrLf
			Strsql += "Set IntDiasCotP = IntDiasCotP -" & TDias & vbCrLf
			Strsql += ",IntDiasCotS = IntDiasCotS -" & TDias & vbCrLf
			Strsql += ",IntDiasCotCCF = IntDiasCotCCF -" & TDias & vbCrLf
			Strsql += ",IntDiasCotPF = IntDiasCotPF-" & TDias & vbCrLf
			Strsql += ",IntDiasCotRP = IntDiasCotRP-" & TDias & vbCrLf
			Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
			Strsql += "And StrEmpleado = '" & Empleado & "'" & vbCrLf
			Strsql += "And IntContrato =" & PContrato & vbCrLf
			Strsql += "And IntRegPadre = 0" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			'Obtiene el valor que realmente se le pago al empleado y no realiza promedios.
			Strsql = "SELECT StrEmpleado as Empleado" & vbCrLf
			Strsql += ",IntValor7 as IntIBCP" & vbCrLf
			Strsql += ",IntValor4 as IntIbcS" & vbCrLf
			Strsql += ",IntValor8 as IntIbcRP" & vbCrLf
			If Vac_liq_mes = 0 Then
				Strsql += ",IntValor9 as IntIbcCCF" & vbCrLf
				Strsql += ",IntValor10 as IntIbcPF" & vbCrLf

			Else
				Strsql += "," & Vac_liq_mes & " as IntIbcCCF" & vbCrLf
				Strsql += "," & Vac_liq_mes & " as IntIbcPF" & vbCrLf
			End If

			Strsql += "From QryAcumuladosNov" & vbCrLf & vbCrLf
			Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
			Strsql += "And StrEmpleado = '" & Empleado & "'" & vbCrLf
			Strsql += "And " & PtipoNovedad & " > 0" & vbCrLf
			Strsql += "And Periodo=" & Periodo & vbCrLf
			Strsql += "And Documento=" & NumDocumento & vbCrLf
			Strsql += "And StrConcepto='" & Concepto & "'" & vbCrLf
			Strsql += "And IntContrato =" & PContrato & vbCrLf
			DtValor = Cmd.SelectSql(Strsql)
			For i = 0 To DtValor.Rows.Count - 1
				Strsql = "Update TblPlu2" & vbCrLf
				Strsql += "Set IntIBCP = IntIBCP-" & DtValor.Rows(i)("IntIBCP") & vbCrLf
				Strsql += ",IntIBCS = IntIBCS-" & DtValor.Rows(i)("IntIbcS") & vbCrLf
				Strsql += ",IntIBCCCF = IntIBCCCF-" & DtValor.Rows(i)("IntIbcCCF") & vbCrLf
				Strsql += ",IntIBCPF = IntIBCPF-" & DtValor.Rows(i)("IntIbcPF") & vbCrLf
				Strsql += ",IntIBCRP = IntIBCRP-" & DtValor.Rows(i)("IntIbcRP") & vbCrLf
				Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
				Strsql += "And StrEmpleado = '" & DtValor.Rows(i)("Empleado") & "'" & vbCrLf
				Strsql += "And IntRegPadre = 0" & vbCrLf
				Strsql += "And IntContrato =" & PContrato & vbCrLf
				Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Next
			''recupera los ibc y los dias del primer registro 
			Strsql = "SELECT StrEmpleado as Empleado" & vbCrLf
			Strsql += ",IntDiasCotS" & vbCrLf
			Strsql += ",IntIBCP" & vbCrLf
			Strsql += ",IntIBCS" & vbCrLf
			Strsql += ",IntIBCCCF " & vbCrLf
			Strsql += ",IntIBCPF" & vbCrLf
			Strsql += ",IntIBCRP" & vbCrLf
			Strsql += "From TblPlu2" & vbCrLf
			Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
			Strsql += "And StrEmpleado = '" & Empleado & "'" & vbCrLf
			Strsql += "And IntRegPadre = 0" & vbCrLf
			Strsql += "And IntContrato =" & PContrato & vbCrLf
			DtPadre = Cmd.SelectSql(Strsql)
			'se valida si el registro principal los dias quedan en cero para asignarle el valor del acumulado a  la primera novedad
			If DtPadre.Rows(0)("IntDiasCotS") = 0 Then
				Strsql = "Update TblPlu2" & vbCrLf
				Strsql += "Set IntIBCP = IntIBCP+" & DtPadre.Rows(0)("IntIBCP") & vbCrLf
				Strsql += ",IntIBCS = IntIBCS+" & DtPadre.Rows(0)("IntIbcS") & vbCrLf
				Strsql += ",IntIBCCCF = IntIBCCCF+" & DtPadre.Rows(0)("IntIbcCCF") & vbCrLf
				Strsql += ",IntIBCPF = IntIBCPF+" & DtPadre.Rows(0)("IntIbcPF") & vbCrLf
				Strsql += ",IntIBCRP = IntIBCRP+" & DtPadre.Rows(0)("IntIbcRP") & vbCrLf
				Strsql += "WHERE IntId = (select Min(IntId) from TblPlu2" & vbCrLf
				Strsql += " WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
				Strsql += "And StrEmpleado = '" & DtPadre.Rows(0)("Empleado") & "'" & vbCrLf
				Strsql += "And IntRegPadre = 1)" & vbCrLf
				Strsql += "And IntContrato =" & PContrato & vbCrLf
				Cl_Funciones.EjecutaInstruccion(Strsql, 1)

				'coloca los valores de los acumulados  de la primera linea en cero
				Strsql = "Update TblPlu2" & vbCrLf
				Strsql += "Set IntIBCP = 0 " & vbCrLf
				Strsql += ",IntIBCS = 0" & vbCrLf
				Strsql += ",IntIBCCCF = 0" & vbCrLf
				Strsql += ",IntIBCPF = 0" & vbCrLf
				Strsql += ",IntIBCRP = 0" & vbCrLf
				Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
				Strsql += "And StrEmpleado = '" & DtPadre.Rows(0)("Empleado") & "'" & vbCrLf
				Strsql += "And IntRegPadre = 0" & vbCrLf
				Strsql += "And IntContrato =" & PContrato & vbCrLf
				Cl_Funciones.EjecutaInstruccion(Strsql, 1)


			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Sub

	Private Sub MarcarNovedadesPromedio(ByVal PBaseP As Double, ByVal PBaseS As Double, ByVal PBaseCCF As Double, ByVal PBasePF As Double, ByVal PBaseRP As Double, ByVal TDiasLab As Integer, ByVal DiasLab As Integer, ByVal TDias As Integer, ByVal Empleado As String, ByVal BoolActualizaSoloDias As Boolean, ByVal Pintcontrato As Integer)

		Strsql = "Update TblPlu2" & vbCrLf
		Strsql += "Set IntDiasCotP = IntDiasCotP -" & TDias & vbCrLf
		Strsql += ",IntDiasCotS = IntDiasCotS -" & TDias & vbCrLf
		Strsql += ",IntDiasCotCCF = IntDiasCotCCF -" & TDias & vbCrLf
		Strsql += ",IntDiasCotPF = IntDiasCotPF-" & TDias & vbCrLf
		Strsql += ",IntDiasCotRP = IntDiasCotRP-" & TDias & vbCrLf
		Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
		Strsql += "And StrEmpleado = '" & Empleado & "'" & vbCrLf
		Strsql += "And IntRegPadre = 0" & vbCrLf
		Strsql += "And IntContrato = " & Pintcontrato & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		If DiasLab > 0 And BoolActualizaSoloDias = False Then
			Strsql = "Update TblPlu2" & vbCrLf
			Strsql += "Set IntIBCP = (" & PBaseP & "/CONVERT(decimal(19,12)," & DiasLab & ")) * IntDiasCotP" & vbCrLf
			Strsql += ",IntIBCS = (" & PBaseS & "/CONVERT(decimal(19,12), " & DiasLab & ")) * IntDiasCotS" & vbCrLf
			Strsql += ",IntIBCCCF = (" & PBaseCCF & " /CONVERT(decimal(19,12),  " & DiasLab & ")) * IntDiasCotCCF" & vbCrLf
			Strsql += ",IntIBCPF = (" & PBasePF & "/CONVERT(decimal(19,12), " & DiasLab & " ))* IntDiasCotPF " & vbCrLf
			Strsql += ",IntIBCRP = (" & PBaseRP & "/CONVERT(decimal(19,12), " & DiasLab & ")) * IntDiasCotRP " & vbCrLf
			Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
			Strsql += "And StrEmpleado = '" & Empleado & "'" & vbCrLf
			Strsql += "And IntRegPadre = 0" & vbCrLf
			Strsql += "And IntContrato = " & Pintcontrato & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		End If




	End Sub
	''' <summary>
	''' Actualiza los valores de IBC salud y pension con los valores del año anterioro
	''' </summary>
	''' <param name="TDiasNovedad">Dias Novedad</param>
	''' <param name="DiasLab">Dias Laborados</param>
	''' <param name="Empleado">Empleado</param>
	''' <remarks></remarks>
	Private Sub ActualizaVacaciones(ByVal TDiasNovedad As Integer, ByVal DiasLab As Integer, ByVal Empleado As String, ByVal Periodo As String, ByVal NumDocumento As Integer, ByVal Concepto As String)

		Dim Cmd As New Cl_EjecutarSQL
		Dim DtValor As DataTable
		Dim i As Integer

		'Obtiene el valor que realmente se le pago al empleado y no realiza promedios.
		Strsql = "SELECT StrEmpleado as Empleado" & vbCrLf
		If Cl_FuncionesBD.GetEmpresaCampoInteger("IntIbcVacacionesMes") = 1 Then
			Strsql += ",QryAcumuladosNov.IntValor7 as IntIBCP" & vbCrLf
			Strsql += ",QryAcumuladosNov.IntValor4 as IntIbcS" & vbCrLf
			Strsql += "From QryAcumuladosNov" & vbCrLf
			Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
			Strsql += "And VAC>0" & vbCrLf
			Strsql += "And QryAcumuladosNov.Periodo=" & Periodo & vbCrLf
			Strsql += "And QryAcumuladosNov.Documento=" & NumDocumento & vbCrLf
			Strsql += "And QryAcumuladosNov.StrConcepto='" & Concepto & "'" & vbCrLf
		Else
			'se busca el año de la novedad y mes de la novedad
			Dim AnoNovedad As Integer
			Dim sqlAnomes As String
			sqlAnomes = "Select Min(IntAno)  " & vbCrLf
			sqlAnomes += "From  Tblliquidacion " & vbCrLf
			sqlAnomes += "Where  StrEmpleado = '" & Empleado & "'" & vbCrLf
			sqlAnomes += " And IntDocumento=" & NumDocumento & vbCrLf
			AnoNovedad = Cl_VariablesGlobales.RetornaSql(sqlAnomes)

			Dim MesNovedad As Integer
			sqlAnomes = "Select Min(IntMes)  " & vbCrLf
			sqlAnomes += "From  Tblliquidacion " & vbCrLf
			sqlAnomes += " inner Join TblCalendarioNom c on TblLiquidacion.IntAno = c.IntAno And TblLiquidacion.IntPeriodo = c.IntPeriodo  " & vbCrLf
			sqlAnomes += "Where  StrEmpleado = '" & Empleado & "'" & vbCrLf
			sqlAnomes += " And Tblliquidacion.IntDocumento=" & NumDocumento & vbCrLf
			sqlAnomes += " And Tblliquidacion.Intano=" & AnoNovedad & vbCrLf
			MesNovedad = Cl_VariablesGlobales.RetornaSql(sqlAnomes)



			Strsql += ",QryAcumulados.IntValor7 / " & DiasLab & " * " & TDiasNovedad & "As IntIBCP" & vbCrLf
			Strsql += ",QryAcumulados.IntValor4 / " & DiasLab & " * " & TDiasNovedad & "As IntIbcS" & vbCrLf
			Strsql += "From QryAcumulados" & vbCrLf


			If MesNovedad - 1 <= 0 Then
				Strsql += "WHERE IntAno = " & AnoNovedad - 1 & vbCrLf
				Strsql += "And IntMes = 12" & vbCrLf
			Else
				Strsql += "WHERE IntAno = " & AnoNovedad & vbCrLf
				Strsql += "And IntMes = " & MesNovedad - 1 & vbCrLf
			End If


		End If

		Strsql += "And StrEmpleado = '" & Empleado & "'" & vbCrLf

		DtValor = Cmd.SelectSql(Strsql)
		For i = 0 To DtValor.Rows.Count - 1
			Strsql = "Update TblPlu2" & vbCrLf
			Strsql += "Set IntIBCP = " & DtValor.Rows(i)("IntIBCP") & vbCrLf
			Strsql += ",IntIBCS = " & DtValor.Rows(i)("IntIbcS") & vbCrLf
			Strsql += ",IntIBCRP = " & DtValor.Rows(i)("IntIbcS") & vbCrLf
			Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
			Strsql += "And StrEmpleado = '" & DtValor.Rows(i)("Empleado") & "'" & vbCrLf
			Strsql += "And VAC = 'X'" & vbCrLf
			Strsql += "And IntDiasCotS = " & TDiasNovedad & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
		Next




	End Sub
	''' <summary>
	''' Marcar la LNR 0 AUS
	''' </summary>
	''' <param name="TDiasLab">Total días laborados</param>
	''' <param name="DiasLab">Días laborados</param>
	''' <param name="TDiasNR">Total día de la novedad</param>
	''' <param name="HEG">Hora de Incapacidad General</param>
	''' <param name="Empleado">Empleado</param>
	''' <remarks></remarks>
	Private Sub MarcarLNR(ByVal TDiasLab As Integer, ByVal DiasLab As Integer, ByVal TDiasNR As Integer, ByVal HEG As Integer, ByVal Empleado As String)
		'Caos 277945 
		Strsql = "Update TblPlu2" & vbCrLf
		Strsql += "Set SLN = 'X'" & vbCrLf
		Strsql += ",IGE = ''" & vbCrLf

		Strsql += ",IntIBCP = IntBasico / " & DiasLab & " * " & TDiasNR & vbCrLf
		Strsql += ",IntIBCS = IntBasico / " & DiasLab & " * " & TDiasNR & vbCrLf
		Strsql += ",IntIBCRP = IntBasico / " & DiasLab & " * " & TDiasNR & vbCrLf
		Strsql += ",IntIBCCCF = IntBasico /  " & DiasLab & " * " & TDiasNR & vbCrLf
		Strsql += ",IntIBCPF = IntBasico /  " & DiasLab & " * " & TDiasNR & vbCrLf

		Strsql += ",IntDiasCotP =" & TDiasNR & vbCrLf
		Strsql += ",IntDiasCotS =" & TDiasNR & vbCrLf
		Strsql += ",IntDiasCotRP =" & TDiasNR & vbCrLf
		Strsql += ",IntDiasCotCCF =" & TDiasNR & vbCrLf
		Strsql += ",IntDiasCotPF =" & TDiasNR & vbCrLf

		Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
		Strsql += "And StrEmpleado = '" & Empleado & "'" & vbCrLf
		If HEG > 0 Then
			Strsql += "And IntNovedad <> 2" & vbCrLf
		Else
			Strsql += "And IntDiasCotP =" & TDiasLab & vbCrLf
		End If
		Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		'se realiza un nuevo Update para el registro de IGE debido a que las horas y los valores
		'de los IBC deben cambiar

		Strsql = "Update TblPlu2" & vbCrLf
		Strsql += "Set IntDiasCotP = IntDiasCotP -" & TDiasNR & vbCrLf
		Strsql += ",IntDiasCotS = IntDiasCotS -" & TDiasNR & vbCrLf
		Strsql += ",IntDiasCotCCF = IntDiasCotCCF -" & TDiasNR & vbCrLf
		Strsql += ",IntDiasCotPF = IntDiasCotPF-" & TDiasNR & vbCrLf
		Strsql += ",IntDiasCotRP = IntDiasCotRP-" & TDiasNR & vbCrLf
		Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
		Strsql += "And StrEmpleado = '" & Empleado & "'" & vbCrLf
		If HEG > 0 Then
			Strsql += "And IGE = 'X'" & vbCrLf
		Else
			Strsql += "And IntDiasCotP =" & DiasLab & vbCrLf
		End If
		Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		Strsql = "Update TblPlu2" & vbCrLf
		Strsql += "Set IntIBCP = IntIBCS/" & DiasLab & " * IntDiasCotP" & vbCrLf
		Strsql += ",IntIBCS = IntIBCS /" & DiasLab & " * IntDiasCotS" & vbCrLf
		Strsql += ",IntIBCCCF = IntIBCCCF /" & DiasLab & " * IntDiasCotCCF" & vbCrLf
		Strsql += ",IntIBCPF = IntIBCPF / " & DiasLab & " * IntDiasCotPF " & vbCrLf
		Strsql += ",IntIBCRP = IntIBCRP / " & DiasLab & " * IntDiasCotRP " & vbCrLf
		Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
		Strsql += "And StrEmpleado = '" & Empleado & "'" & vbCrLf
		If HEG > 0 Then
			Strsql += "And IGE = 'X'" & vbCrLf
		Else
			Strsql += "And IntDiasCotP =" & TDiasLab & vbCrLf
		End If

		Cl_Funciones.EjecutaInstruccion(Strsql, 1)
	End Sub
	''' <summary>
	''' Obtiene los empleado que tienen algun tipo de novedad(LR,IGE)
	''' </summary>
	''' <param name="StrEmpleado">Empleado.</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Function GetLicencia(ByVal PBase As Integer, Optional ByVal StrEmpleado As String = "*", Optional ByVal PContrato As Integer = 0) As DataTable

		Strsql = "Select TblLiquidacion.intHoras as Horas, TblLiquidacion.strempleado as Empleado" & vbCrLf
		Strsql += ",TblLiquidacion.DatFechaInicial as fechaIni,TblLiquidacion.DatFechaFinal as fechaFin" & vbCrLf
		Strsql += ",TblLiquidacion.IntPeriodo as Periodo,TblLiquidacion.IntDocumento as Documento" & vbCrLf
		Strsql += ",TblConceptosNom.IntTipoConcepto as TipoConcepto,TblConceptosNom.StrIdConcepto as Concepto" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "Left Join TblConceptosNom On TblConceptosNom.StrIdConcepto=TblLiquidacion.StrConcepto" & vbCrLf
		Strsql += "Left Join TblCalendarioNom On TblCalendarioNom.IntEmpresa=TblLiquidacion.IntEmpresa And TblCalendarioNom.IntAno=TblLiquidacion.IntAno And TblCalendarioNom.IntPeriodo=TblLiquidacion.IntPeriodo" & vbCrLf
		Strsql += "Where TblLiquidacion.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And TblLiquidacion.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And TblCalendarioNom.intmes = " & Cl_VariablesGlobales.MesActual & vbCrLf
		'Strsql += "And TblConceptosNom.IntTipoConcepto=1" & vbCrLf
		Select Case PBase
			Case 1
				Strsql += "And TblConceptosNom.IntHaceBaseH1=1" & vbCrLf
			Case 2
				Strsql += "And TblConceptosNom.IntHaceBaseH2=1" & vbCrLf
			Case 3
				Strsql += "And TblConceptosNom.IntHaceBaseH3=1" & vbCrLf
			Case 5
				Strsql += "And TblConceptosNom.IntHaceBaseH5=1" & vbCrLf
			Case 6
				Strsql += "And TblConceptosNom.IntHaceBaseH6=1" & vbCrLf
			Case 11
				Strsql += "And TblConceptosNom.IntHaceBaseH11=1" & vbCrLf
		End Select

		If StrEmpleado <> "*" Then
			Strsql += "And StrEmpleado = '" & StrEmpleado & "'" & vbCrLf
		End If
		If PContrato <> 0 Then
			Strsql += "And TblLiquidacion.IntContrato =" & PContrato & vbCrLf
		End If
		Strsql += "order by strempleado" & vbCrLf

		Return cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
	End Function

	''' <summary>
	''' Obtiene los empleado que tienen Vacaciones Disfrutadas.
	''' </summary>
	''' <param name="StrEmpleado">Empleado.</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Function GetVacacionesDisfrutadas(Optional ByVal StrEmpleado As String = "*") As DataTable

		Strsql = ""
		Strsql = "Select  TblLiquidacion.strempleado as Empleado," & vbCrLf
		Strsql += "TblLiquidacion.DatFechaInicial as fechaIni,TblLiquidacion.DatFechaFinal as fechaFin" & vbCrLf
		Strsql += ",TblLiquidacion.IntPeriodo as Periodo,TblLiquidacion.IntDocumento as Documento,Sum(TblLiquidacion.intHoras) as Dias,TblConceptosNom.StrIdConcepto as Concepto" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "Left Join TblConceptosNom on TblConceptosNom.StrIdConcepto=TblLiquidacion.StrConcepto" & vbCrLf
		Strsql += "Left Join TblCalendarioNom on TblCalendarioNom.IntEmpresa=TblLiquidacion.IntEmpresa and TblCalendarioNom.IntAno=TblLiquidacion.IntAno and TblCalendarioNom.IntPeriodo=TblLiquidacion.IntPeriodo" & vbCrLf
		Strsql += "Where TblLiquidacion.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And TblLiquidacion.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And TblCalendarioNom.intmes = " & Cl_VariablesGlobales.MesActual & vbCrLf
		Strsql += "And TblConceptosNom.StrIdConcepto='" & Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoVacaciones") & "'" & vbCrLf

		If StrEmpleado <> "*" Then
			Strsql += "And StrEmpleado = '" & StrEmpleado & "'" & vbCrLf
		End If
		Strsql += "Group By TblLiquidacion.strempleado,TblLiquidacion.DatFechaInicial,TblLiquidacion.DatFechaFinal,TblLiquidacion.IntPeriodo,TblLiquidacion.IntDocumento,TblConceptosNom.StrIdConcepto" & vbCrLf

		Return cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
	End Function

	''' <summary>
	''' Obtiene los empleado que tienen Licenia NoRemunerada
	''' </summary>
	''' <param name="StrEmpleado">Empleado.</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Function GetLicenciaNoRemunerada(Optional ByVal StrEmpleado As String = "*") As DataTable

		Strsql = "Select TblLiquidacion.intHoras as HorasLNR, TblLiquidacion.strempleado as Empleado" & vbCrLf
		Strsql += ",TblLiquidacion.DatFechaInicial as fechaIni,TblLiquidacion.DatFechaFinal as fechaFin" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "Left Join TblConceptosNom on TblConceptosNom.StrIdConcepto=TblLiquidacion.StrConcepto" & vbCrLf
		Strsql += "Left Join TblCalendarioNom on TblCalendarioNom.IntEmpresa=TblLiquidacion.IntEmpresa and TblCalendarioNom.IntAno=TblLiquidacion.IntAno and TblCalendarioNom.IntPeriodo=TblLiquidacion.IntPeriodo" & vbCrLf
		Strsql += "Where TblLiquidacion.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And TblLiquidacion.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And TblCalendarioNom.intmes = " & Cl_VariablesGlobales.MesActual & vbCrLf
		Strsql += "And TblConceptosNom.IntTipoConcepto=2" & vbCrLf
		Strsql += "And TblConceptosNom.IntHaceBaseH5=1" & vbCrLf
		If StrEmpleado <> "*" Then
			Strsql += "And StrEmpleado = '" & StrEmpleado & "'" & vbCrLf
		End If
		Strsql += "order by strempleado" & vbCrLf

		Return cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
	End Function

	''' <summary>
	''' Obtiene los empleado que tienen Acidente de trabajo
	''' </summary>
	''' <param name="StrEmpleado">Empleado.</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Function GetAcidenteTrabajo(Optional ByVal StrEmpleado As String = "*") As DataTable

		Strsql = "Select TblLiquidacion.intHoras as HorasLNR, TblLiquidacion.strempleado as Empleado" & vbCrLf
		Strsql += ",TblLiquidacion.DatFechaInicial as fechaIni,TblLiquidacion.DatFechaFinal as fechaFin" & vbCrLf
		Strsql += "From TblLiquidacion" & vbCrLf
		Strsql += "Left Join TblConceptosNom on TblConceptosNom.StrIdConcepto=TblLiquidacion.StrConcepto" & vbCrLf
		Strsql += "Left Join TblCalendarioNom on TblCalendarioNom.IntEmpresa=TblLiquidacion.IntEmpresa and TblCalendarioNom.IntAno=TblLiquidacion.IntAno and TblCalendarioNom.IntPeriodo=TblLiquidacion.IntPeriodo" & vbCrLf
		Strsql += "Where TblLiquidacion.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And TblLiquidacion.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And TblCalendarioNom.intmes = " & Cl_VariablesGlobales.MesActual & vbCrLf
		Strsql += "And TblConceptosNom.IntTipoConcepto=1" & vbCrLf
		Strsql += "And TblConceptosNom.IntHaceBaseH3=1" & vbCrLf
		If StrEmpleado <> "*" Then
			Strsql += "And StrEmpleado = '" & StrEmpleado & "'" & vbCrLf
		End If
		Strsql += "order by strempleado" & vbCrLf

		Return cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
	End Function
	''' <summary>
	''' Cargar salarios
	''' </summary>
	''' <param name="PFechaI">fecha inicial</param>
	''' <param name="PFechaF">fecha final</param>
	''' <remarks></remarks>
	Private Sub CargarSalarios(ByVal PFechaI As Date, ByVal PFechaF As Date)
		Dim Strsql As String = ""
		Dim PrdatFecha As Date
		Dim Cmd As New Cl_EjecutarSQL
		Dim Dt As DataTable
		Dim j As Integer
		Dim Empleado As String

		Strsql += "Select TblEmpleados.StrIdEmpleado as Empleado" & vbCrLf
		Strsql += ",DatFecha AS Fecha" & vbCrLf
		Strsql += "From TblSalarios" & vbCrLf & vbCrLf
		Strsql += "Inner Join TblEmpleados on TblSalarios.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf & vbCrLf
		Strsql += "WHERE IntEmpresaE = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And DatFecha BETWEEN '" & PFechaI & "' AND '" & PFechaF & "'" & vbCrLf

		Dt = Cmd.SelectSql(Strsql)
		For j = 0 To Dt.Rows.Count - 1

			Empleado = Dt.Rows(j)("Empleado")
			PrdatFecha = Dt.Rows(j)("Fecha")
			Strsql = "Update TblPlu2" & vbCrLf
			Strsql += "Set VSP = 'X'" & vbCrLf
			Strsql += ",DatFecIniVSP ='" & PrdatFecha & "'" & vbCrLf
			Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
			Strsql += "And StrEmpleado = '" & Empleado & "'" & vbCrLf

			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
		Next

	End Sub
	Public Sub NovedadesPlanillaULector()

		Dim Strsql As String
		Dim Empleado As String
		Dim Contrato As Integer
		Dim TipoCotizante1 As String
		Dim PrDatFecha As Date
		Dim PrdatFechaI As Date
		Dim PrdatFechaF As Date
		Dim PbytGraba As Byte
		Dim IntVrDia As Double
		Dim IntVrDiaDep As Double
		Dim IntVrDiaPrac As Double
		Dim AjustaDias As Boolean
		Try
			AjustaDias = Cl_FuncionesBD.GetEmpresaCampoBoolean("IntAjustaDias")
			'ajusta los dias a 30 si tiene el parametro activo o es la planilla tipo K
			If AjustaDias Or forma.CboTipoPlanilla.Text = "K" Then
				ReajustaDiasPlanilla()
			End If
			'Genera las novedades (incapacidades, vacaciones, ect)
			CargarIncapacidadesNovedades(PrdatFechaI, PrdatFechaF)

			IntVrDiaDep = Math.Round(Cl_VariablesGlobalesNomina.GintSalarioMinimo / 30, 2)
			IntVrDiaPrac = Math.Round(IntVrDiaDep * 0.75, 2)
			PrdatFechaI = Cl_VariablesGlobales.AgnoActual & "-" & Cl_VariablesGlobales.MesActual & "-01"
			PrdatFechaF = Cl_FuncionesFecha.UltimaFechaMes(Cl_VariablesGlobales.MesActual, False)

			'se valida si la fecha final termina en 31 para que quede en 30
			If PrdatFechaF.Day = 31 Then
				PrdatFechaF = Cl_FuncionesFecha.SumaFecha(PrdatFechaF, DateInterval.Day, -1)
			End If

			Strsql = "Select StrEmpleado,IntDiasCotP" & vbCrLf
			Strsql += "FROM TblPlu2" & vbCrLf
			Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
			Strsql += "And IntDiasCotP = 0" & vbCrLf

			Dim Msg As String
			Msg = "Los Siguientes Empleados Presentan Inconsistencia en los Dias Cotizados de Pensión" & vbCrLf
			Msg = Msg & "Favor Corregir y repetir el proceso" & vbCrLf
			Msg = Msg & vbCrLf


			Strsql = SqlPlu2(False)



			Dim Cmd As Cl_EjecutarSQL
			Dim Lector As DataTable
			Cmd = New Cl_EjecutarSQL(1)
			Lector = New DataTable
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
			Dim J As Integer
			Dim GintRegistros As Integer
			'Dim LarrRegistro1()
			Dim a As String = ""
			Dim Linea As String
			For J = 0 To Lector.Rows.Count - 1
				Try


					Empleado = Lector.Rows(J)("Empleado")
					Contrato = Lector.Rows(J)("Contrato")
					TipoCotizante1 = Cl_FuncionesBD.GetEmpleadoContratoCampoString(Empleado, Contrato, "StrTipoCotizante")
					PbytGraba = 0
					If Empleado = "1020395355" Then
						a = a
					End If
					Try

						If Lector.Rows(J)("DiasCotP") > 30 Then
							Lector.Rows(J)("DiasCotP") = 30
							PbytGraba = 1
						End If
						If Lector.Rows(J)("DiasCotS") > 30 Then
							Lector.Rows(J)("DiasCotS") = 30
							PbytGraba = 1
						End If
						If Lector.Rows(J)("DiasCotRP") > 30 Then
							Lector.Rows(J)("DiasCotRP") = 30
							PbytGraba = 1
						End If
						If Lector.Rows(J)("DiasCotPF") > 30 Then
							Lector.Rows(J)("DiasCotPF") = 30
							PbytGraba = 1
						End If
						If Lector.Rows(J)("DiasCotCCF") > 30 Then
							Lector.Rows(J)("DiasCotCCF") = 30
							PbytGraba = 1
						End If
					Catch ex As Exception

					End Try




					IntVrDia = IntVrDiaDep

					If TipoCotizante1 = 12 Or TipoCotizante1 = 19 Or TipoCotizante1 = 20 Then
						IntVrDia = IntVrDiaPrac
					End If




					Try
						'ingresos
						PrDatFecha = Cl_FuncionesBD.GetEmpleadoContratoCampoDate(Empleado, Contrato, "DatFecIngreso")
						'Valida si el registro para actualizar es el padre
						If Lector.Rows(J)("Padre") = 0 Then
							If PrDatFecha >= PrdatFechaI And PrDatFecha <= PrdatFechaF Then
								If Lector.Rows(J)("SLN") <> "X" Then
									Lector.Rows(J)("ING") = "X"
									Lector.Rows(J)("VSP") = ""
									Lector.Rows(J)("Novedad") = 3

									If AjustaDias = True Then
										Lector.Rows(J)("DiasCotP") = Cl_FuncionesFecha.DiasEntreFechas(PrDatFecha, PrdatFechaF, 1)
										Lector.Rows(J)("DiasCotS") = Cl_FuncionesFecha.DiasEntreFechas(PrDatFecha, PrdatFechaF, 1)
										Lector.Rows(J)("DiasCotRP") = Cl_FuncionesFecha.DiasEntreFechas(PrDatFecha, PrdatFechaF, 1)
										Lector.Rows(J)("DiasCotCCF") = Cl_FuncionesFecha.DiasEntreFechas(PrDatFecha, PrdatFechaF, 1)
										Lector.Rows(J)("DiasCotPF") = Cl_FuncionesFecha.DiasEntreFechas(PrDatFecha, PrdatFechaF, 1)
									End If

									PbytGraba = 1
								End If
							End If

						End If

						'Retiros
						PrDatFecha = Cl_FuncionesBD.GetEmpleadoContratoCampoDate(Empleado, Contrato, "DatFecRetiro")
						'Valida si el registro para actualizar es el padre
						If Lector.Rows(J)("Padre") = 0 Then
							If PrDatFecha >= PrdatFechaI And PrDatFecha <= PrdatFechaF Then
								If Lector.Rows(J)("SLN") <> "X" Then
									Lector.Rows(J)("RET") = "X"
									Lector.Rows(J)("Novedad") = 3

									If AjustaDias = True Then
										Lector.Rows(J)("DiasCotP") = Cl_FuncionesFecha.DiasEntreFechas(PrdatFechaI, PrDatFecha, 1)
										Lector.Rows(J)("DiasCotS") = Cl_FuncionesFecha.DiasEntreFechas(PrdatFechaI, PrDatFecha, 1)
										Lector.Rows(J)("DiasCotRP") = Cl_FuncionesFecha.DiasEntreFechas(PrdatFechaI, PrDatFecha, 1)
										Lector.Rows(J)("DiasCotCCF") = Cl_FuncionesFecha.DiasEntreFechas(PrdatFechaI, PrDatFecha, 1)
										Lector.Rows(J)("DiasCotPF") = Cl_FuncionesFecha.DiasEntreFechas(PrdatFechaI, PrDatFecha, 1)
									End If

									PbytGraba = 1
								End If
							End If
						End If


						If Lector.Rows(J)("IBCP") > 0 Then



							If (Lector.Rows(J)("IBCP") / Lector.Rows(J)("DiasCotP")) < IntVrDia Then
								Linea = ""
								Linea = Linea & "IBC De Pension inferior al Salario Minimo" & vbCrLf
								'MessageBox.Show(Lector.Rows(J)("IBCP"))
								Linea = Linea & "Empleado:   " & Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrNombre") & vbCrLf
								Linea = Linea & "Ibc:        " & Format(Lector.Rows(J)("IBCP"), "#,###") & vbCrLf
								Lector.Rows(J)("IBCP") = Lector.Rows(J)("DiasCotP") * IntVrDia
								Linea = Linea & "Nuevo IBC:  " & Format(Lector.Rows(J)("IBCP"), "#,###") & vbCrLf
								Linea = Linea & " " & vbCrLf
								GintRegistros = GintRegistros + 1
								'MessageBox.Show(Lector.Rows(J)("IBCP"))
								PbytGraba = 1
							End If
							If Lector.Rows(J)("IBCP") > (Cl_VariablesGlobalesNomina.GintSalarioMinimo * Cl_VariablesGlobalesNomina.NroSalariosTope1) Then
								a = "IBC De Pension Superior a " & Cl_VariablesGlobalesNomina.NroSalariosTope1 & " salarios Minimos" & vbCrLf
								a = a & "Sera Reajustado a " & Cl_VariablesGlobalesNomina.NroSalariosTope1 & " Salario Minimos " & vbCrLf
								a = a & "Empleado:   " & Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrNombre") & vbCrLf
								a = a & "Ibc:        " & Format(Lector.Rows(J)("IBCP"), "#,###") & vbCrLf
								Lector.Rows(J)("IBCP") = Cl_VariablesGlobalesNomina.GintSalarioMinimo * Cl_VariablesGlobalesNomina.NroSalariosTope1
								a = a & "Nuevo IBC:  " & Format(Lector.Rows(J)("IBCP"), "#,###") & vbCrLf
								a = a & " " & vbCrLf

								PbytGraba = 1
								GintRegistros = GintRegistros + 1
							End If
						End If
					Catch ex As Exception

					End Try

					IntVrDia = IntVrDiaDep

					PbytGraba = 0
					Try
						If Lector.Rows(J)("IBCS") > 0 Then
							If (Lector.Rows(J)("IBCS") / Lector.Rows(J)("DiasCotS")) < IntVrDia Then
								a = "IBC De Salud inferior al Salario Minimo" & vbCrLf
								a = a & "Sera Reajustado al Salario Minimo " & vbCrLf
								a = a & "Empleado:   " & Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrNombre") & vbCrLf
								a = a & "Ibc:        " & Format(Lector.Rows(J)("IBCS"), "#,###") & vbCrLf
								Lector.Rows(J)("IBCS") = Lector.Rows(J)("DiasCotS") * IntVrDia
								a = a & "Nuevo IBC:  " & Format(Lector.Rows(J)("IBCS"), "#,###") & vbCrLf
								a = a & " " & vbCrLf
								PbytGraba = 1
								GintRegistros = GintRegistros + 1
							End If
							If Lector.Rows(J)("IBCS") > (Cl_VariablesGlobalesNomina.GintSalarioMinimo * Cl_VariablesGlobalesNomina.NroSalariosTope1) Then
								a = "IBC De Salud Superior a " & Cl_VariablesGlobalesNomina.NroSalariosTope1 & " salarios Minimos" & vbCrLf
								a = a & "Sera Reajustado a " & Cl_VariablesGlobalesNomina.NroSalariosTope1 & " Salario Minimos " & vbCrLf
								a = a & "Empleado:   " & Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrNombre") & vbCrLf
								a = a & "Ibc:        " & Format(Lector.Rows(J)("IBCS"), "#,###") & vbCrLf
								Lector.Rows(J)("IBCS") = Cl_VariablesGlobalesNomina.GintSalarioMinimo * Cl_VariablesGlobalesNomina.NroSalariosTope1
								a = a & "Nuevo IBC:  " & Format(Lector.Rows(J)("IBCS"), "#,###") & vbCrLf
								a = a & " " & vbCrLf

								PbytGraba = 1
								GintRegistros = GintRegistros + 1
							End If
						End If
					Catch ex As Exception

					End Try


					IntVrDia = IntVrDiaDep
					PbytGraba = 0
					If Lector.Rows(J)("IBCRP") > 0 Then

						Try
							If (Lector.Rows(J)("IBCRP") / Lector.Rows(J)("DiasCotRP")) < IntVrDia Then
								a = "IBC De Riesgos inferior al Salario Minimo" & vbCrLf
								a = a & "Sera Reajustado al Salario Minimo " & vbCrLf
								a = a & "Empleado:   " & Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrNombre") & vbCrLf
								a = a & "Ibc:        " & Format(Lector.Rows(J)("IBCRP"), "#,###") & vbCrLf
								Lector.Rows(J)("IBCRP") = Lector.Rows(J)("DiasCotRP") * IntVrDia
								a = a & "Nuevo IBC:  " & Format(Lector.Rows(J)("IBCRP"), "#,###") & vbCrLf
								a = a & " " & vbCrLf
								PbytGraba = 1
								GintRegistros = GintRegistros + 1
							End If

						Catch ex As Exception

						End Try
						Try
							If Lector.Rows(J)("IBCRP") > (Cl_VariablesGlobalesNomina.GintSalarioMinimo * Cl_VariablesGlobalesNomina.NroSalariosTope1) Then
								a = "IBC De Riesgos Superior a " & Cl_VariablesGlobalesNomina.NroSalariosTope1 & " salarios Minimos" & vbCrLf
								a = a & "Sera Reajustado a " & Cl_VariablesGlobalesNomina.NroSalariosTope1 & " Salario Minimos " & vbCrLf
								a = a & "Empleado:   " & Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrNombre") & vbCrLf
								a = a & "Ibc:        " & Format(Lector.Rows(J)("IBCRP"), "#,###") & vbCrLf
								Lector.Rows(J)("IBCRP") = Cl_VariablesGlobalesNomina.GintSalarioMinimo * Cl_VariablesGlobalesNomina.NroSalariosTope1
								a = a & "Nuevo IBC:  " & Format(Lector.Rows(J)("IBCRP"), "#,###") & vbCrLf
								a = a & " " & vbCrLf

								PbytGraba = 1
								GintRegistros = GintRegistros + 1
							End If
						Catch ex As Exception

						End Try



					End If


					Try

						If forma.Ley1429 = 1 Or forma.Ley1604 = 1 Then
							If Empleado = "1069462326" Then
								Empleado = Empleado

							End If
							'Valida el valor total del empleado para marcar la exoneración de parafiscales 
							If Cl_FuncionesBD.GetQryAcumuladoCampoDouble(Lector.Rows(J)("Ano"), Lector.Rows(J)("mes"), Empleado, Contrato, "IntValor7") > (Cl_VariablesGlobalesNomina.GintSalarioMinimo * forma.NroSalariosEPpF) Then
								Lector.Rows(J)("EPPF") = "N"
								PbytGraba = 1
								GintRegistros = GintRegistros + 1

							End If

							If TipoCotizante1 = 12 Or TipoCotizante1 = 19 Or TipoCotizante1 = 20 Or TipoCotizante1 = 23 Then
								Lector.Rows(J)("EPPF") = "N"
								PbytGraba = 1
								GintRegistros = GintRegistros + 1
							End If

							'Se vaalida que el empleado tenga salario inetegral y se marca como exoneración de parafiscales 
							'Segun el art. 25 de la Ley 1607 y el art. 7 del Decreto 1828 de agosto 27 2013 
							If Cl_FuncionesBD.GetEmpleadoCampoByte(Empleado, "IntSalarioIntegral") = 1 Then
								Lector.Rows(J)("EPPF") = "N"
								PbytGraba = 1
								GintRegistros = GintRegistros + 1
							End If

							If Lector.Rows(J)("IBCCCF") > 0 Then
								If (Lector.Rows(J)("IBCCCF") / Lector.Rows(J)("DiasCotCCF")) < IntVrDia Then
									a = "IBC De CCF inferior al Salario Minimo" & vbCrLf
									a = a & "Sera Reajustado al Salario Minimo " & vbCrLf
									a = a & "Empleado:   " & Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrNombre") & vbCrLf
									a = a & "Ibc:        " & Format(Lector.Rows(J)("IBCRP"), "#,###") & vbCrLf
									Lector.Rows(J)("IBCCCF") = Lector.Rows(J)("DiasCotCCF") * IntVrDia
									a = a & "Nuevo IBC:  " & Format(Lector.Rows(J)("IBCCCF"), "#,###") & vbCrLf
									a = a & " " & vbCrLf
									PbytGraba = 1
									GintRegistros = GintRegistros + 1
								End If
							End If
						End If
					Catch ex As Exception

					End Try

					'Valida si la planilla es para Cooperativas y Precooperativas de Trabajo asociado y le asocia a los ibc otros el valor del salario minimo
					If Cl_FuncionesBD.GetEmpresaCampoInteger("IntTipoAportante") = "5" Then
						Lector.Rows(J)("IBC_Otros") = Cl_VariablesGlobalesNomina.GintSalarioMinimo
					Else
						If Lector.Rows(J)("IBCCCF") > 0 Then
							Lector.Rows(J)("IBC_Otros") = Lector.Rows(J)("IBCCCF")
							PbytGraba = 1
						End If
					End If



					IntVrDia = IntVrDiaDep
					If TipoCotizante1 = 12 Or TipoCotizante1 = 19 Or TipoCotizante1 = 20 Then
						IntVrDia = IntVrDiaPrac
					End If
					If Lector.Rows(J)("IBCCCF") > 0 Then

						Try



							If (Lector.Rows(J)("IBCPF") / Lector.Rows(J)("DiasCotPF")) < IntVrDia Then
								a = "IBC De Parafiscales inferior al Salario Minimo" & vbCrLf
								a = a & "Sera Reajustado al Salario Minimo " & vbCrLf
								a = a & "Empleado:   " & Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrNombre") & vbCrLf
								a = a & "Ibc:        " & Format(Lector.Rows(J)("IBCPF"), "#,###") & vbCrLf
								Lector.Rows(J)("IBCPF") = Lector.Rows(J)("DiasCotPF") * IntVrDia
								a = a & "Nuevo IBC:  " & Format(Lector.Rows(J)("IBCPF"), "#,###") & vbCrLf
								a = a & " " & vbCrLf

								PbytGraba = 1
								GintRegistros = GintRegistros + 1
							End If
						Catch ex As Exception

						End Try

					End If


					'Cambio Transitorio de salario
					Try
						Dim dias As Integer

						If AjustaDias = True Then
							dias = 30
						Else
							dias = Lector.Rows(J)("DiasCotP")
						End If
						If Math.Round(Lector.Rows(J)("Basico") / 30, 0) <> Math.Round(Lector.Rows(J)("IBCP") / dias, 0) Then
							If Lector.Rows(J)("SLN") <> "X" Then
								If Cl_FuncionesBD.GetEmpleadoCampoByte(Empleado, "IntSalarioIntegral") <> 1 And Cl_FuncionesBD.GetEmpleadoContratoCampoString(Empleado, Contrato, "StrTipoCotizante") <> "12" And Cl_FuncionesBD.GetEmpleadoContratoCampoString(Empleado, Contrato, "StrTipoCotizante") <> "19" And Cl_FuncionesBD.GetEmpleadoContratoCampoString(Empleado, Contrato, "StrTipoCotizante") <> "20" Then
									If Lector.Rows(J)("Padre") = 0 Then
										'se coloca un try antes de hacer la validacion para controlar el null y poder marcar la novedad
										Try
											Lector.Rows(J)("VST") = "X"
											'If Lector.Rows(J)("ING") <> "X" Then

											'End If
										Catch ex As Exception
											Lector.Rows(J)("VST") = "X"
										End Try

									End If
									PbytGraba = 1
								End If
							End If

						End If
					Catch ex As Exception

					End Try


					'Vacaciones
					'If Cl_FuncionesBD.GetVacacionesDisEntreFechas(Empleado, PrdatFechaI, PrdatFechaF) Then
					'	If IsDBNull(Lector.Rows(J)("VAC")) Then
					'		Lector.Rows(J)("VAC") = "X"
					'		PbytGraba = 1
					'	End If

					'End If



					If PbytGraba = 1 Then
						Dim MsgGraba As String
						MsgGraba = Cmd.ActualizarDatosDataSet2("TB1", True)
						If MsgGraba <> "OK" Then
							MsgGraba = MsgGraba

						End If

					End If

					ActualizaFechaEmpleado(Empleado, Contrato)

				Catch ex As Exception

				End Try

			Next J


			'CalculaAportes()
			'se actualiza la fecha de variacion de salario cuando hay ingreso
			Strsql = "Update TblPlu2" & vbCrLf
			Strsql += "Set DatFecIniVSP = Null" & vbCrLf
			Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
			Strsql += "And ING = 'X' " & vbCrLf

			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		Catch ex As Exception

		End Try


	End Sub
	''' <summary>
	''' Actualiza las fechas de ingreso y retiro del empleado
	''' </summary>
	''' <param name="Empleado">empleado</param>
	''' <param name="Contrato">contrato</param>
	''' <remarks></remarks>
	Private Sub ActualizaFechaEmpleado(ByVal Empleado As String, ByVal Contrato As Byte)
		Dim PrDatFecha As Date

		'ingresos
		PrDatFecha = Cl_FuncionesBD.GetEmpleadoContratoCampoDate(Empleado, Contrato, "DatFecIngreso")

		Strsql = "Update TblPlu2" & vbCrLf
		Strsql += "Set DatFecIngreso ='" & PrDatFecha & "'" & vbCrLf
		Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
		Strsql += "And StrEmpleado = '" & Empleado & "'" & vbCrLf
		Strsql += "And IntContrato = " & Contrato & vbCrLf
		Strsql += "And ING = 'X'" & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		'Retiros
		PrDatFecha = Cl_FuncionesBD.GetEmpleadoContratoCampoDate(Empleado, Contrato, "DatFecRetiro")

		Strsql = "Update TblPlu2" & vbCrLf
		Strsql += "Set DatFecRetiro ='" & PrDatFecha & "'" & vbCrLf
		Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
		Strsql += "And StrEmpleado = '" & Empleado & "'" & vbCrLf
		Strsql += "And IntContrato = " & Contrato & vbCrLf
		Strsql += "And RET = 'X'" & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1)

	End Sub
	Public Sub NovedadesPlanillaUCambios()

		Dim Strsql As String
		Dim Empleado As String
		Dim Contrato As Integer
		Dim TipoCotizante As String
		Dim PbytGraba As Byte
		Try

			Strsql = SqlPlu2(False)

			Dim Cmd As Cl_EjecutarSQL
			Dim Lector As DataTable
			Cmd = New Cl_EjecutarSQL(1)
			Lector = New DataTable
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
			Dim J As Integer

			For J = 0 To Lector.Rows.Count - 1
				Try


					Empleado = Lector.Rows(J)("Empleado")
					Contrato = Lector.Rows(J)("Contrato")
					TipoCotizante = Cl_FuncionesBD.GetEmpleadoContratoCampoString(Empleado, Contrato, "StrTipoCotizante")
					PbytGraba = 0
					Try

						If forma.Ley1429 = 1 Or forma.Ley1604 = 1 Then
							If Empleado = "20160711" Then
								Empleado = Empleado

							End If
							If Lector.Rows(J)("IBCS") > (Cl_VariablesGlobalesNomina.GintSalarioMinimo * forma.NroSalariosEPpF) Then
								PbytGraba = 1

							End If

							If TipoCotizante = 12 Or TipoCotizante = 19 Or TipoCotizante = 20 Or TipoCotizante = 23 Then
								PbytGraba = 1
							End If
						End If
					Catch ex As Exception

					End Try

					If PbytGraba = 1 Then
						Dim Strsql1 As String
						Strsql1 = "Update TblPlu2" & vbCrLf
						Strsql1 += "Set ExoneracionParaf = 'N'" & vbCrLf
						Strsql1 += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual
						Strsql1 += "And IntMes = " & Cl_VariablesGlobales.MesActual
						Strsql1 += "And StrEmpleado = '" & Empleado & "'" & vbCrLf
						Strsql1 += "And IntContrato = " & Contrato & vbCrLf
						Cl_Funciones.EjecutaInstruccion(Strsql1, 1)



					End If

				Catch ex As Exception

				End Try

			Next J


			'CalculaAportes()


		Catch ex As Exception

		End Try

	End Sub
	Public Sub ReajustaDiasPlanilla()
		Dim Strsql As String
		Try
			Strsql = " update TblPlu2" & vbCrLf
			Strsql += "set IntDiasCotP=30, intdiascots=30, intdiascotrp=30, IntDiasCotCCF=30, IntDiasCotPF=30" & vbCrLf
			Strsql += "where intdiasCotP < 30" & vbCrLf
			Strsql += "and ING is null " & vbCrLf
			Strsql += "and RET is null" & vbCrLf
			Strsql += "and IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf

			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
		Catch ex As Exception

		End Try

	End Sub

	Public Sub CalculaAportes()
		Dim PstrEmpleado As String
		Dim TipoCotizante As String
		Dim SubTipoCotizante As String


		Dim CodAfp As String
		Dim CodAFPT As String
		Dim CodEPS As String
		Dim CodEPST As String
		Dim CodCCF As String

		Dim DiasCotP As Long
		Dim DiasCotS As Long
		Dim DiasCotRP As Long
		Dim DiasCotCCF As Long
		Dim DiasCotPF As Long

		Dim IbcP As Double
		Dim IbcPFSP As Double
		Dim IbcS As Double
		Dim IbcRp As Double
		Dim IbcCCF As Double
		Dim IbcPF As Double




		Dim SalarioMP As Double
		Dim SalarioMS As Double
		Dim SalarioMRp As Double
		Dim SalarioMCCF As Double
		Dim SalarioMPF As Double

		Dim TarP As Double
		Dim TarRiesgoAFP As Double = 0.1
		Dim TarS As Double
		Dim TarRP As Double
		Dim TarCC As Double
		Dim TarSena As Double
		Dim TarICBF As Double
		Dim TarEsap As Double
		Dim TarMen As Double
		Dim TarFsp As Double

		Dim CotP As Long
		Dim ApoFsp As Long
		Dim ApoFspSub As Long
		Dim CotS As Long
		Dim CotRp As Long
		Dim CotCC As Long
		Dim CotSena As Long
		Dim CotIcBf As Long
		Dim CotEsap As Long
		Dim CotMen As Long

		Dim PagaP As Boolean
		Dim PagaS As Boolean
		Dim PagaRP As Boolean
		Dim PagaPF As Boolean

		Dim ApoMinSena As Long
		Dim ApoMinIcbf As Long
		Dim ApoMinCCF As Long
		Dim IntValor As Double
		Dim Contrato As Byte
		Dim NumSalarios As Long
		Dim fechapago As Short
		Dim AporteSln As Byte
		Dim RegimenEspecial As Byte

		Strsql = SqlPlu2(False)




		Try



			Dim Cmd As Cl_EjecutarSQL
			Dim Lector As DataTable
			Cmd = New Cl_EjecutarSQL(1)
			Lector = New DataTable
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
			fechapago = Cl_FuncionesFecha.MesesEntreFechas(CType(forma.FechaPP, Date), Date.Now.Date, False)
			AporteSln = Cl_FuncionesBD.GetEmpresaCampoInteger("IntAportesSLN")
			Dim J As Integer
			Dim a As String = ""
			For J = 0 To Lector.Rows.Count - 1
				Try


					PstrEmpleado = Lector.Rows(J)("Empleado")
					Contrato = Lector.Rows(J)("Contrato")
					TipoCotizante = Cl_FuncionesBD.GetEmpleadoContratoCampoString(PstrEmpleado, Contrato, "StrTipoCotizante")
					SubTipoCotizante = Cl_FuncionesBD.GetEmpleadoCampoString(PstrEmpleado, "IntSubTipoCotizante")
					If PstrEmpleado = "201422" Then
						a = a
					Else
						a = a
					End If
					PagaP = True
					PagaS = True
					PagaRP = True
					PagaPF = True


					CodAfp = Lector.Rows(J)("CodAfp")
					CodAFPT = Lector.Rows(J)("CodAFPT")
					CodEPS = Lector.Rows(J)("CodEPS")
					CodEPST = Lector.Rows(J)("CodEPST")
					CodCCF = Lector.Rows(J)("CodCCF")
					DiasCotP = Lector.Rows(J)("DiasCotP")
					DiasCotS = Lector.Rows(J)("DiasCotS")
					DiasCotRP = Lector.Rows(J)("DiasCotRP")
					DiasCotCCF = Lector.Rows(J)("DiasCotCCF")
					DiasCotPF = Lector.Rows(J)("DiasCotPF")
					IbcP = Lector.Rows(J)("IBCP")
					IbcS = Lector.Rows(J)("IBCS")
					IbcRp = Lector.Rows(J)("IBCRP")
					IbcCCF = Lector.Rows(J)("IBCCCF")
					IbcPF = Lector.Rows(J)("IBCPF")
					SalarioMP = (Cl_VariablesGlobalesNomina.GintSalarioMinimo * DiasCotP) / 30
					'valida la cantidad de salarios a reportar para realizar el redondeo
					NumSalarios = IbcP / Cl_VariablesGlobalesNomina.GintSalarioMinimo
					If NumSalarios < Cl_VariablesGlobalesNomina.NroSalariosTope1 Then
						If Cl_FuncionesValores.RedondearABase(IbcP, 1, 2) > SalarioMP Then
							IbcP = Cl_FuncionesValores.RedondearABase(IbcP, 1, 2)
						Else
							IbcP = Cl_FuncionesValores.RedondearABase(SalarioMP, 1, 2)
						End If
					End If

					SalarioMS = (Cl_VariablesGlobalesNomina.GintSalarioMinimo * DiasCotS) / 30
					NumSalarios = IbcS / Cl_VariablesGlobalesNomina.GintSalarioMinimo
					If NumSalarios < Cl_VariablesGlobalesNomina.NroSalariosTope1 Then
						If Cl_FuncionesValores.RedondearABase(IbcS, 1, 2) > SalarioMS Then
							IbcS = Cl_FuncionesValores.RedondearABase(IbcS, 1, 2)
						Else
							IbcS = Cl_FuncionesValores.RedondearABase(SalarioMS, 1, 2)
						End If
					End If

					SalarioMRp = (Cl_VariablesGlobalesNomina.GintSalarioMinimo * DiasCotRP) / 30
					NumSalarios = IbcRp / Cl_VariablesGlobalesNomina.GintSalarioMinimo
					If NumSalarios < Cl_VariablesGlobalesNomina.NroSalariosTope1 Then
						If Cl_FuncionesValores.RedondearABase(IbcRp, 1, 2) > SalarioMRp Then
							IbcRp = Cl_FuncionesValores.RedondearABase(IbcRp, 1, 2)
						Else
							IbcRp = Cl_FuncionesValores.RedondearABase(SalarioMRp, 1, 2)
						End If
					End If

					SalarioMCCF = (Cl_VariablesGlobalesNomina.GintSalarioMinimo * DiasCotCCF) / 30
					NumSalarios = IbcCCF / Cl_VariablesGlobalesNomina.GintSalarioMinimo
					If NumSalarios < Cl_VariablesGlobalesNomina.NroSalariosTope1 Then
						If Cl_FuncionesValores.RedondearABase(IbcCCF, 1, 2) > SalarioMCCF Then
							IbcCCF = Cl_FuncionesValores.RedondearABase(IbcCCF, 1, 2)
						Else
							IbcCCF = Cl_FuncionesValores.RedondearABase(SalarioMCCF, 1, 2)
						End If
					End If

					SalarioMPF = (Cl_VariablesGlobalesNomina.GintSalarioMinimo * DiasCotPF) / 30
					NumSalarios = IbcPF / Cl_VariablesGlobalesNomina.GintSalarioMinimo
					If NumSalarios < Cl_VariablesGlobalesNomina.NroSalariosTope1 Then
						If Cl_FuncionesValores.RedondearABase(IbcPF, 1, 2) > SalarioMPF Then
							IbcPF = Cl_FuncionesValores.RedondearABase(IbcPF, 1, 2)
						Else
							IbcPF = Cl_FuncionesValores.RedondearABase(SalarioMPF, 1, 2)
						End If
					End If

					Dim extraNoPension As Integer = Cl_FuncionesBD.GetEmpleadoCampoString(PstrEmpleado, "IntExtranjeroNoCotizaPension")

					If SubTipoCotizante <> "0" Or extraNoPension = 1 Then
						PagaP = False
					End If

					'Se agrega validacion para no calcular salud cuando sea colombiano en el extranjero
					'Caso 692180
					If Cl_FuncionesBD.GetEmpleadoCampoString(PstrEmpleado, "IntColombianoExterior") = 1 Then
						PagaS = False
					End If


					'se valida el tipo de cotizante para indicar si hace aportes o no
					Select Case TipoCotizante
						'tipo cotizante 12=Aprendices SENA en etapa Lectiva.
						Case "12"
							PagaP = False
							PagaPF = False
							PagaRP = False
							'tipo cotizante 19=Aprendices SENA en etapa Productiva.
						Case "19"
							PagaP = False
							PagaPF = False
						' Ley 789 de 2002
						Case "20"
							PagaP = False
							PagaPF = False
							'Estudiante Decreto 055/2015
						Case "23"
							PagaP = False
							PagaS = False
							PagaPF = False
							'Trabajador de Tiempo Parcial Decreto 2616 de 2013 Afiliado al regimen subsidiado en salud
						Case "51"
							If Lector.Rows(J)("DiasCotS") < 30 Then
								PagaS = False
							End If
					End Select

					'EPPF=Exonoerado de pago Para Fiscales(S/N)
					If Lector.Rows(J)("EPPF") = "S" Then
						If forma.Ley1429 = 1 And forma.Ley1604 = 0 Then
							If fechapago < 36 Then
								TarICBF = 0
								TarSena = 0
								TarS = 0.11
								TarCC = 0
							ElseIf fechapago >= 36 And fechapago < 48 Then
								TarICBF = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValICBF") * 0.25 '25%
								TarSena = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSena") * 0.25
								TarS = 0.11 + (Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSalud") - 0.11) * 0.25
								TarCC = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValCC") * 0.25
							ElseIf fechapago >= 48 And fechapago < 60 Then
								TarICBF = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValICBF") * 0.5 '50%
								TarSena = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSena") * 0.5
								TarS = 0.11 + (Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSalud") - 0.11) * 0.5
								TarCC = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValCC") * 0.5
							ElseIf fechapago >= 60 And fechapago < 72 Then
								TarICBF = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValICBF") * 0.75 '75%
								TarSena = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSena") * 0.75
								TarS = 0.11 + (Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSalud") - 0.11) * 0.75
								TarCC = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValCC") * 0.75
							ElseIf fechapago >= 72 Then
								TarICBF = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValICBF") '100%
								TarSena = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSena")
								TarS = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSalud")
								TarCC = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValCC")
							End If
						ElseIf forma.Ley1604 = 1 And forma.Ley1429 = 0 Then
							TarICBF = 0
							TarSena = 0

							TarS = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSaludE")
							TarCC = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValCC")
						ElseIf forma.Ley1429 = 1 And forma.Ley1604 = 1 Then
							If fechapago < 36 Then
								TarICBF = 0
								TarSena = 0
								TarS = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSaludE")
								TarCC = 0
							ElseIf fechapago >= 36 And fechapago < 48 Then
								TarICBF = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValICBF") * 0.25
								TarSena = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSena") * 0.25
								TarS = 0.04 + (Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSalud") - 0.04) * 0.25
								TarCC = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValCC") * 0.25
							ElseIf fechapago >= 48 And fechapago < 60 Then
								TarICBF = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValICBF") * 0.5 '50%
								TarSena = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSena") * 0.5
								TarS = 0.04 + (Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSalud") - 0.04) * 0.5
								TarCC = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValCC") * 0.5
							ElseIf fechapago >= 60 And fechapago < 72 Then
								TarICBF = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValICBF") * 0.75
								TarSena = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSena") * 0.75
								TarS = 0.04 + (Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSalud") - 0.04) * 0.75
								TarCC = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValCC") * 0.75
							ElseIf fechapago >= 72 Then
								TarICBF = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValICBF") '100%
								TarSena = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSena")
								TarS = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSalud")
								TarCC = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValCC")
							End If
						Else
							TarICBF = 0
							TarSena = 0
							TarS = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSaludE")
						End If
					Else
						TarICBF = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValICBF")
						TarSena = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSena")
						TarS = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSalud")
						TarCC = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValCC")
					End If



					TarP = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValPension")
					If Cl_FuncionesBD.GetEmpleadoCampoByte(PstrEmpleado, "IntRiesgoAFP") = 1 Then
						TarP = TarP + TarRiesgoAFP
					End If
					Try
						If Lector.Rows(J)("SLN") = "X" Then
							'valida si aporta en SLN para indicar que porcentaje toma para el calculo de salud y pension
							Select Case AporteSln
								Case 0
									TarS = 0
									TarP = 0
								Case 1
									TarS = TarS - Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSaludE")
									If TarS < 0 Then
										TarS = 0
									End If
									TarP = TarP - Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValPensionE")
									If TarP < 0 Then
										TarP = 0
									End If




							End Select



						End If
					Catch ex As Exception
					End Try



					IntValor = Cl_FuncionesValores.RedondearABase(IbcP * TarP, 100, 2)
					If IntValor < (SalarioMP * TarP) Then
						IntValor = IbcP * TarP
					End If
					CotP = IntValor

					'Obtiene el valor real IbcP para realizar el calculo de los aporte para fondo de solidaridad 
					If Lector.Rows(J)("SLN") = "X" Then
						Dim AportesEnSLNEmpresa As Integer = Cl_FuncionesBD.GetEmpresaCampoByte("IntAportesSLN")
						Select Case AportesEnSLNEmpresa
							Case 2
								IbcPFSP = Cl_FuncionesBD.GetQryAcumuladoCampoDouble(Lector.Rows(J)("Ano"), Lector.Rows(J)("mes"), PstrEmpleado, Contrato, "IntValor7")
							Case Else
								IbcPFSP = 0

						End Select

					Else
						IbcPFSP = Cl_FuncionesBD.GetQryAcumuladoCampoDouble(Lector.Rows(J)("Ano"), Lector.Rows(J)("mes"), PstrEmpleado, Contrato, "IntValor7")
					End If

					TarFsp = Cl_FuncionesBD.GetPorFSPSOL(IbcPFSP, Cl_VariablesGlobalesNomina.GintSalarioMinimo)
					IntValor = Cl_FuncionesValores.RedondearABase(IbcP * TarFsp, 100, 2)
					If IntValor <= (SalarioMP * TarFsp) Then
						IntValor = IbcP * TarFsp
					End If
					ApoFsp = IntValor

					TarFsp = Cl_FuncionesBD.GetPorFSPSUB(IbcPFSP, Cl_VariablesGlobalesNomina.GintSalarioMinimo)

					IntValor = IntValor + (Cl_FuncionesValores.RedondearABase(IbcP * TarFsp, 100, 2))
					If IntValor < (SalarioMP * TarFsp) Then
						IntValor = IntValor + (IbcP * TarFsp)
					End If
					ApoFspSub = IntValor


					'TarS1 = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSalud")
					Try
						If Lector.Rows(J)("SLN") = "X" Then
							'TarS = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSalud") - Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSaludE")
						End If
					Catch ex As Exception
					End Try

					IntValor = Cl_FuncionesValores.RedondearABase(IbcS * TarS, 100, 2)
					If IntValor < SalarioMS * TarS Then
						IntValor = Cl_FuncionesValores.RedondearABase(IbcS * TarS, 100, 2)
					End If
					CotS = IntValor

					TarRP = Cl_FuncionesBD.GetTarifasArpCampoDouble(Cl_FuncionesBD.GetEmpleadoCampoString(PstrEmpleado, "StrTarifaArp"), "IntValor")
					Try
						If Lector.Rows(J)("Padre") > 0 Then
							TarRP = 0


						End If
					Catch ex As Exception

					End Try

					'IntValor = Cl_FuncionesValores.RedondearABase(IbcRp * (DiasCotRP / 30) * TarRP, 100, 1)
					IntValor = Cl_FuncionesValores.RedondearABase(IbcRp * TarRP, 100, 2)


					If IntValor < (SalarioMRp * TarRP) Then
						IntValor = IbcRp * TarRP
						'IntValor = Cl_FuncionesTexto.Redondear(IbcRp * TarRP1, 1, 2)

					End If

					CotRp = IntValor
					If forma.Ley1429 = 0 And forma.Ley1604 = 0 Then
						TarCC = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValCC")
					End If

					RegimenEspecial = Cl_FuncionesBD.GetEmpresaCampoByte("IntRegimenEspPlanU")

					Try
						'se valida que el registro no sea padre y que no tenga marcado vacaciones
						If Lector.Rows(J)("Padre") > 0 And Lector.Rows(J)("VAC-LR").ToString() = "" And RegimenEspecial = 0 Then
							'If AporteSln = 0 Then
							TarCC = 0
							'End If

						End If
					Catch ex As Exception
					End Try
					ApoMinCCF = ((Cl_VariablesGlobalesNomina.GintSalarioMinimo * TarCC) / 30) * DiasCotCCF
					IntValor = Cl_FuncionesValores.RedondearABase(IbcCCF * TarCC, 100, 2)
					If IntValor <= ApoMinCCF Then
						IntValor = IbcCCF * TarCC
					End If
					CotCC = IntValor




					'TarSena = Cl_FuncionesBD.GetAnoCampoDouble(Ano, "IntValSena") 
					'ApoMinSena1 = ((SalarioMinimo * TarSena) / 30) * DiasCotPF
					'IntValor = IbcPf * TarSena
					'If IntValor = ApoMinSena Then
					'    If IbcPf <> SalarioMPF Then
					'        IntValor = Cl_FuncionesTexto.Redondear(IbcPf * TarSena, 100, 1)
					'    End If
					'Else
					'    If IntValor > ApoMinSena Then
					'        IntValor = Cl_FuncionesTexto.Redondear(IbcPf * TarSena, 100, 1)
					'    End If
					'End If
					'CotSena = IntValor



					Try
						'se valida que el registro no sea padre y que no tenga marcado vacaciones
						If Lector.Rows(J)("Padre") > 0 And Lector.Rows(J)("VAC-LR").ToString() = "" And RegimenEspecial = 0 Then
							'If AporteSln = 0 Then
							TarSena = 0
							'End If
						End If
					Catch ex As Exception
					End Try
					ApoMinSena = ((Cl_VariablesGlobalesNomina.GintSalarioMinimo * TarSena) / 30) * DiasCotPF
					IntValor = Cl_FuncionesValores.RedondearABase(IbcPF * TarSena, 100, 2)
					If IntValor <= ApoMinSena Then
						IntValor = IbcPF * TarSena
					End If
					CotSena = IntValor







					Try
						'se valida que el registro no sea padre y que no tenga marcado vacaciones
						If Lector.Rows(J)("Padre") > 0 And Lector.Rows(J)("VAC-LR").ToString() = "" And RegimenEspecial = 0 Then

							'If AporteSln = 0 Then
							TarICBF = 0
							' End If
						End If
					Catch ex As Exception
					End Try
					ApoMinIcbf = ((Cl_VariablesGlobalesNomina.GintSalarioMinimo * TarICBF) / 30) * DiasCotPF

					IntValor = Cl_FuncionesValores.RedondearABase(IbcPF * TarICBF, 100, 2)
					If IntValor <= ApoMinIcbf Then
						IntValor = IbcPF * TarICBF

					End If
					CotIcBf = IntValor




					TarEsap = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValEsap")
					Try
						If Lector.Rows(J)("SLN") = "X" Then
							TarEsap = 0
						End If
					Catch ex As Exception
					End Try

					IntValor = Cl_FuncionesValores.RedondearABase(IbcPF * TarEsap, 100, 2)
					If IntValor <= (SalarioMPF * TarEsap) Then
						IntValor = IbcPF * TarEsap
					End If
					CotEsap = IntValor
					TarMen = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValMine")
					Try
						If Lector.Rows(J)("SLN") = "X" Then
							TarMen = 0
						End If
					Catch ex As Exception
					End Try

					If Cl_FuncionesBD.GetEmpresaCampoInteger("IntTipoAportante") <> "5" Then
						IntValor = Cl_FuncionesValores.RedondearABase(IbcPF * TarMen, 100, 2)

						If IntValor < (SalarioMPF * TarMen) Then
							'realiza el calculo para el campo CotMen
							IntValor = IbcPF * TarMen
						End If
						CotMen = IntValor
						If PagaP = False Then
							CodAfp = ""
							DiasCotP = 0
							IbcP = 0
							TarP = 0
							CotP = 0

							ApoFsp = 0
							ApoFspSub = 0
						End If
					Else
						IntValor = Cl_FuncionesValores.RedondearABase(Lector.Rows(J)("Basico"), 100, 2)

						If IntValor < (SalarioMPF) Then
							'realiza el calculo para el campo CotMen
							IntValor = Lector.Rows(J)("Basico")
						End If
						CotMen = IntValor
						If PagaP = False Then
							CodAfp = ""
							DiasCotP = 0
							IbcP = 0
							TarP = 0
							CotP = 0

							ApoFsp = 0
							ApoFspSub = 0
						End If
					End If




					If PagaS = False Then
						CodEPS = ""
						DiasCotS = 0
						IbcS = 0
						TarS = 0
						CotS = 0

					End If

					If PagaPF = False Then
						CodCCF = ""
						DiasCotCCF = 0
						DiasCotPF = 0
						IbcCCF = 0
						IbcPF = 0
						TarCC = 0
						TarICBF = 0
						TarSena = 0
						CotCC = 0
						CotIcBf = 0
						CotSena = 0
					End If
					If PagaRP = False Then

						DiasCotRP = 0
						IbcRp = 0
						TarRP = 0
						CotRp = 0
					Else

					End If
					Lector.Rows(J)("DiasCotP") = DiasCotP
					Lector.Rows(J)("DiasCotS") = DiasCotS
					Lector.Rows(J)("DiasCotRP") = DiasCotRP
					Lector.Rows(J)("DiasCotCCF") = DiasCotCCF
					Lector.Rows(J)("DiasCotPF") = DiasCotPF

					Lector.Rows(J)("CodAfp") = CodAfp
					Lector.Rows(J)("CodAFPT") = CodAFPT
					Lector.Rows(J)("CodEPS") = CodEPS
					Lector.Rows(J)("CodEPST") = CodEPST
					Lector.Rows(J)("CodCCF") = CodCCF


					Lector.Rows(J)("IBCP") = IbcP
					Lector.Rows(J)("IBCS") = IbcS
					Lector.Rows(J)("IBCRP") = IbcRp
					Lector.Rows(J)("IBCCCF") = IbcCCF

					'Valida si la planilla es para Cooperativas y Precooperativas de Trabajo asociado
					If Cl_FuncionesBD.GetEmpresaCampoInteger("IntTipoAportante") = "5" Then
						Lector.Rows(J)("IBC_Otros") = Cl_VariablesGlobalesNomina.GintSalarioMinimo
					Else
						'según validación de la resolución 2388 de 2016
						Lector.Rows(J)("IBC_Otros") = IbcCCF
					End If


					Lector.Rows(J)("IBCPF") = IbcPF
					Lector.Rows(J)("TarP") = TarP
					Lector.Rows(J)("CotP") = CotP
					Lector.Rows(J)("ApoFspSSol") = ApoFsp
					Lector.Rows(J)("ApoFspSSub") = ApoFspSub
					Lector.Rows(J)("TarS") = TarS
					Lector.Rows(J)("CotS") = CotS
					Lector.Rows(J)("TarRP") = TarRP
					Lector.Rows(J)("CotRp") = CotRp
					Lector.Rows(J)("TarCC") = TarCC
					Lector.Rows(J)("CotCC") = CotCC
					Lector.Rows(J)("TarSena") = TarSena
					Lector.Rows(J)("CotSena") = CotSena
					Lector.Rows(J)("TarIcbf") = TarICBF
					Lector.Rows(J)("CotIcbf") = CotIcBf
					Lector.Rows(J)("TarEsap") = TarEsap
					Lector.Rows(J)("CotEsap") = CotEsap
					Lector.Rows(J)("TarMen") = TarMen
					Lector.Rows(J)("CotMen") = CotMen



					Cmd.ActualizarDatosDataSet2("TB1")


				Catch ex As Exception

				End Try

			Next J




		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	''' <summary>
	''' ??? Formatea campo
	''' </summary>
	''' <param name="Pcampo">Campo</param>
	''' <relation>Utilidades</relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function FormateaCampo(ByVal Pcampo As CampoPlano) As String
		Dim llenado As String = ""
		Dim i As Integer
		Dim Palabra As String = Pcampo.Valor
		Dim LongPalabra As Integer = Pcampo.Tamano
		Dim Caracter As String
		Dim Alineacion As Byte = Pcampo.Alin
		If LongPalabra = 0 Then
			Return Palabra

		End If
		If Len(Palabra) >= LongPalabra Then
			Palabra = Mid(Palabra, 1, LongPalabra)
			Return Palabra
		End If
		If Palabra Is Nothing Then
			Palabra = ""


		End If
		If Pcampo.Relleno = "" Then
			Caracter = "0"
			Select Case Pcampo.Alin
				Case 0, 2
					Caracter = " "
				Case 1
					Caracter = "0"
			End Select

		Else
			Caracter = Pcampo.Relleno
		End If

		For i = 1 To LongPalabra - Len(Palabra)
			llenado = llenado & Caracter
		Next i
		Select Case Alineacion
			Case 0
				Palabra = Palabra & llenado
			Case 1, 2
				Palabra = llenado & Palabra
		End Select

		Return Palabra

	End Function
	''' <summary>
	''' Elimina los registros de la table TblPlu4 e ingresa un nuevo registro
	''' </summary>
	''' <relation> Datos </relation>
	''' <remarks>
	''' <see>
	'''   Cl_FuncionesBD
	'''   Cl_Funciones
	'''   Cl_VariablesGlobales
	''' </see>
	''' </remarks>
	Public Sub GenerarPlanillaU4()

		Dim Strsql As String

		StrCondicion = Cl_FuncionesBD.GetCondCombo(forma.CboSucursal, "TblEmpleados.StrSucursal")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblCCosto1, "TblEmpleados.StrCCosto")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblSubCCosto, "TblEmpleados.StrSubCCosto")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblEmpleados, "TblEmpleados.StrIdEmpleado")

		Strsql = "Delete From  TblPlu4 " & vbCrLf
		Strsql += "Where  IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And  Intano = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And  Intmes = " & Cl_VariablesGlobales.MesActual & vbCrLf
		Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)


		Strsql = "INSERT INTO TblPlu4 ( IntEmpresa,IntAno, IntMes,StrEps)" & vbCrLf
		Strsql += "SELECT " & Cl_VariablesGlobales.EmpresaActual & " AS Expr0, " & Cl_VariablesGlobales.AgnoActual & " AS Expr1, " & Cl_VariablesGlobales.MesActual & "  AS Expr2, TblPlu2.StrCodEps" & vbCrLf
		Strsql += "From TblPlu2" & vbCrLf
		Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
		Strsql += "And StrTipoPlanilla = '" & forma.CboTipoPlanilla.Text & "'" & vbCrLf

		Strsql += "And StrEmpleado in (Select StrIdEmpleado From TblEmpleados Where StrIdEmpleado <> '0'" & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += ")" & vbCrLf

		Strsql += "GROUP BY TblPlu2.StrCodEps" & vbCrLf


		Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)

	End Sub
	''' <summary>
	''' Elimina los registros de la table TblPlu5 e ingresa un nuevo registro
	''' </summary>
	''' <relation> Datos </relation>
	''' <remarks>
	''' <see>
	'''   Cl_FuncionesBD
	'''   Cl_VariablesGlobales
	'''   Cl_Funciones
	''' </see>
	''' </remarks>
	Public Sub GenerarPlanillaU5()

		Dim PstrArp As String
		Dim Strsql As String
		PstrArp = Cl_FuncionesBD.GetEmpresaCampoString("StrArp")
		Strsql = "Delete From  TblPlu5 " & vbCrLf
		Strsql += "Where  IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And  Intano = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And  Intmes = " & Cl_VariablesGlobales.MesActual & vbCrLf
		Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)


		Strsql = "INSERT INTO TblPlu5 ( IntEmpresa,IntAno, IntMes,StrArp)" & vbCrLf
		Strsql += "SELECT " & Cl_VariablesGlobales.EmpresaActual & " AS Expr0, " & Cl_VariablesGlobales.AgnoActual & " AS Expr1, " & Cl_VariablesGlobales.MesActual & "  AS Expr2,'" & PstrArp & "'" & vbCrLf
		Strsql += "From TblEmpresas" & vbCrLf
		Strsql += "Where IntIdEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "GROUP BY StrArp" & vbCrLf
		Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)

	End Sub
	''' <summary>
	''' Novedades que se almacenan para el informe de UGPP
	''' </summary>
	''' <param name="procesar">realiza el proceso de acumulados o no</param>
	''' <remarks></remarks>
	Public Sub NovedadesUGPP(ByVal procesar As Boolean)

		Dim Strsql As String
		Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
		Dim Lector As DataTable = New DataTable
		Dim J As Integer = 0

		Try
			'Conceptos No IBC
			Strsql = "Select TblLiquidacion.intValor as NoIBC, TblLiquidacion.strempleado as Empleado" & vbCrLf
			Strsql += "From TblLiquidacion" & vbCrLf
			Strsql += "Left Join TblConceptosNom on TblConceptosNom.StrIdConcepto=TblLiquidacion.StrConcepto" & vbCrLf
			Strsql += "Left Join TblCalendarioNom on TblCalendarioNom.IntEmpresa=TblLiquidacion.IntEmpresa and TblCalendarioNom.IntAno=TblLiquidacion.IntAno and TblCalendarioNom.IntPeriodo=TblLiquidacion.IntPeriodo" & vbCrLf
			Strsql += "Where TblLiquidacion.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And TblLiquidacion.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And TblCalendarioNom.intmes = " & Cl_VariablesGlobales.MesActual & vbCrLf
			Strsql += "And TblConceptosNom.IntTipoConcepto=1" & vbCrLf
			Strsql += "And TblConceptosNom.IntHaceBase10=0" & vbCrLf
			Strsql += "order by strempleado" & vbCrLf

			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			For J = 0 To Lector.Rows.Count - 1
				Try
					Strsql = "Update TblPlu2" & vbCrLf
					Strsql += "Set IntValorNoIBC = " & Lector.Rows(J)("NoIBC") & vbCrLf
					Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual
					Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
					Strsql += "And StrEmpleado = '" & Lector.Rows(J)("Empleado") & "'" & vbCrLf
					Cl_Funciones.EjecutaInstruccion(Strsql, 1)
				Catch ex As Exception

				End Try

			Next J

			'Licencias Remunardas
			Lector = GetLicencia(11)

			For J = 0 To Lector.Rows.Count - 1
				Try
					Dim LR = Lector.Rows(J)("Horas") / Cl_FuncionesBD.GetEmpleadoCampoDouble(Lector.Rows(J)("Empleado"), "IntHorasDia")
					Strsql = "Update TblPlu2" & vbCrLf
					Strsql += "Set IntHorasLr = " & LR & vbCrLf
					Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual
					Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
					Strsql += "And StrEmpleado = '" & Lector.Rows(J)("Empleado") & "'" & vbCrLf
					Strsql += "And VAC = 'L'" & vbCrLf
					Cl_Funciones.EjecutaInstruccion(Strsql, 1)
				Catch ex As Exception

				End Try

			Next J

			'Licencias No Remunardas
			'Lector = GetLicenciaNoRemunerada()

			'For J = 0 To Lector.Rows.Count - 1
			'    Try
			'        Strsql = "Update TblPlu2" & vbCrLf
			'        Strsql += "Set DatFecIniSLN = '" & Lector.Rows(J)("fechaIni") & "'" & vbCrLf
			'        Strsql += ",DatFecFinSLN = '" & Lector.Rows(J)("fechaFin") & "'" & vbCrLf
			'        Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual
			'        Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
			'        Strsql += "And StrEmpleado = '" & Lector.Rows(J)("Empleado") & "'" & vbCrLf
			'        Strsql += "And SLN = 'X'" & vbCrLf
			'        Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			'    Catch ex As Exception

			'    End Try

			'Next J

			' vacaciones Disfrutadas.
			Lector = GetVacacionesDisfrutadas()

			For J = 0 To Lector.Rows.Count - 1
				Try
					Dim dias As Integer = Lector.Rows(J)("Dias") / Cl_FuncionesBD.GetEmpleadoCampoDouble(Lector.Rows(J)("Empleado"), "IntHorasDia")
					Strsql = "Update TblPlu2" & vbCrLf
					Strsql += "Set IntDiasVacaciones = " & dias & vbCrLf
					Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
					Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
					Strsql += "And StrEmpleado = '" & Lector.Rows(J)("Empleado") & "'" & vbCrLf
					Strsql += "And VAC = 'X'" & vbCrLf
					Cl_Funciones.EjecutaInstruccion(Strsql, 1)
				Catch ex As Exception

				End Try

			Next J

			'Vaciones Compensadas.
			Strsql = ""
			Strsql = "Select  TblLiquidacion.strempleado as Empleado," & vbCrLf
			Strsql += "Sum(TblLiquidacion.intHoras) as Dias ,TblLiquidacion.intValor as Valor" & vbCrLf
			Strsql += "From TblLiquidacion" & vbCrLf
			Strsql += "Left Join TblConceptosNom on TblConceptosNom.StrIdConcepto=TblLiquidacion.StrConcepto" & vbCrLf
			Strsql += "Left Join TblCalendarioNom on TblCalendarioNom.IntEmpresa=TblLiquidacion.IntEmpresa and TblCalendarioNom.IntAno=TblLiquidacion.IntAno and TblCalendarioNom.IntPeriodo=TblLiquidacion.IntPeriodo" & vbCrLf
			Strsql += "Where TblLiquidacion.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And TblLiquidacion.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And TblCalendarioNom.intmes = " & Cl_VariablesGlobales.MesActual & vbCrLf
			Strsql += "And TblConceptosNom.StrIdConcepto='" & Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoVacacionesCom") & "'" & vbCrLf
			Strsql += "Group By TblLiquidacion.strempleado,TblLiquidacion.intValor" & vbCrLf

			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			For J = 0 To Lector.Rows.Count - 1
				Try
					Dim dias As Integer = Lector.Rows(J)("Dias") / Cl_FuncionesBD.GetEmpleadoCampoDouble(Lector.Rows(J)("Empleado"), "IntHorasDia")
					Strsql = "Update TblPlu2" & vbCrLf
					Strsql += "Set IntValorVacionesCom = " & Lector.Rows(J)("Valor") & vbCrLf
					Strsql += ",IntDiasVacionesCom = " & dias & vbCrLf
					Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual
					Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual
					Strsql += "And StrEmpleado = '" & Lector.Rows(J)("Empleado") & "'" & vbCrLf
					Cl_Funciones.EjecutaInstruccion(Strsql, 1)
				Catch ex As Exception

				End Try

			Next J

			'Acidente de Trabajo
			'Lector = GetAcidenteTrabajo()

			'For J = 0 To Lector.Rows.Count - 1
			'    Try
			'        Strsql = "Update TblPlu2" & vbCrLf
			'        Strsql += "Set DatFecIniIRL = '" & Lector.Rows(J)("fechaIni") & "'" & vbCrLf
			'        Strsql += ",DatFecFinIRL = '" & Lector.Rows(J)("fechaFin") & "'" & vbCrLf
			'        Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual
			'        Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
			'        Strsql += "And StrEmpleado = '" & Lector.Rows(J)("Empleado") & "'" & vbCrLf
			'        Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			'    Catch ex As Exception

			'    End Try

			'Next J

			'Incapacidades del mes.
			Strsql = ""
			Strsql = "Select  TblLiquidacion.strempleado as Empleado," & vbCrLf
			Strsql += "SUM(TblLiquidacion.intHoras) as HorasIncacidad" & vbCrLf
			Strsql += ",TblLiquidacion.DatFechaInicial as fechaIni,TblLiquidacion.DatFechaFinal as fechaFin" & vbCrLf
			Strsql += "From TblLiquidacion" & vbCrLf
			Strsql += "Left Join TblConceptosNom on TblConceptosNom.StrIdConcepto=TblLiquidacion.StrConcepto" & vbCrLf
			Strsql += "Left Join TblCalendarioNom on TblCalendarioNom.IntEmpresa=TblLiquidacion.IntEmpresa and TblCalendarioNom.IntAno=TblLiquidacion.IntAno and TblCalendarioNom.IntPeriodo=TblLiquidacion.IntPeriodo" & vbCrLf
			Strsql += "Where TblLiquidacion.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And TblLiquidacion.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And TblCalendarioNom.intmes = " & Cl_VariablesGlobales.MesActual & vbCrLf
			Strsql += "And (TblConceptosNom.inthacebaseH1=1" & vbCrLf
			Strsql += "Or TblConceptosNom.inthacebaseH2=1" & vbCrLf
			Strsql += "Or TblConceptosNom.inthacebaseH3=1)" & vbCrLf
			Strsql += "Group By TblLiquidacion.strempleado,TblLiquidacion.DatFechaInicial,TblLiquidacion.DatFechaFinal" & vbCrLf
			Strsql += "Order By TblLiquidacion.strempleado" & vbCrLf

			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			For J = 0 To Lector.Rows.Count - 1
				Try
					Dim dias As Integer = Lector.Rows(J)("HorasIncacidad") / Cl_FuncionesBD.GetEmpleadoCampoDouble(Lector.Rows(J)("Empleado"), "IntHorasDia")
					Strsql = "Update TblPlu2" & vbCrLf
					Strsql += "Set IntDiasIncapacidad = " & dias & vbCrLf
					Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual
					Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual
					Strsql += "And StrEmpleado = '" & Lector.Rows(J)("Empleado") & "'" & vbCrLf
					Strsql += "And IGE = 'X'" & vbCrLf
					Cl_Funciones.EjecutaInstruccion(Strsql, 1)
				Catch ex As Exception

				End Try

			Next J

			'Riegos APF.
			Strsql = ""
			Strsql = "Select  TblNetos.IntRiesgoAFP,TblEmpleados.StrIdEmpleado as Empleado" & vbCrLf
			Strsql += "From TblNetos" & vbCrLf
			Strsql += "Left Join TblEmpleados on TblNetos.StrEmpleado=TblEmpleados.StrIdEmpleado and TblNetos.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			Strsql += "Left Join Tblcalendarionom on TblCalendarioNom.IntEmpresa=TblNetos.IntEmpresa and Tblcalendarionom.IntAno=TblNetos.IntAno and Tblcalendarionom.Intperiodo=TblNetos.intperiodo" & vbCrLf
			Strsql += "Where TblNetos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And Tblcalendarionom.IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
			Strsql += "And TblNetos.intRiesgoAFP=1" & vbCrLf

			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			For J = 0 To Lector.Rows.Count - 1
				Try
					Strsql = "Update TblPlu2" & vbCrLf
					Strsql += "Set StrRiesgoAFP = 'X' " & vbCrLf
					Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual
					Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual
					Strsql += "And StrEmpleado = '" & Lector.Rows(J)("Empleado") & "'" & vbCrLf
					Cl_Funciones.EjecutaInstruccion(Strsql, 1)
				Catch ex As Exception

				End Try

			Next J

			'Beneficiario Pacto.
			Strsql = ""
			Strsql = "Select  TblEmpleados.StrBeneficiarioPacto as Beneficiario,TblEmpleados.StrIdEmpleado as Empleado" & vbCrLf
			Strsql += "From TblEmpleados" & vbCrLf
			Strsql += "WHERE StrBeneficiarioPacto <> ''"

			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			For J = 0 To Lector.Rows.Count - 1
				Try
					Strsql = "Update TblPlu2" & vbCrLf
					Strsql += "Set StrBeneficiarioPacto  = '" & Lector.Rows(J)("Beneficiario") & "'" & vbCrLf
					Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual
					Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual
					Strsql += "And StrEmpleado = '" & Lector.Rows(J)("Empleado") & "'" & vbCrLf
					Cl_Funciones.EjecutaInstruccion(Strsql, 1)
				Catch ex As Exception

				End Try

			Next J

			'Días laborados del empleado en el mes.
			DiasLaboradosUGPP(procesar)

		Catch ex As Exception

		End Try

	End Sub
	''' <summary>
	''' Obtiene los dias laborados del empleado y los actualiza para la UGPP
	''' </summary>
	''' <param name="procesar">realiza el proceso de acumulados o no</param>
	''' <remarks></remarks>
	Private Sub DiasLaboradosUGPP(ByVal procesar As Boolean)

		Dim Strsql As String
		Dim Strsql1 As String
		Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
		Dim Lector As DataTable = New DataTable
		Dim J As Integer = 0
		Dim FechaI As Date
		Dim FechaF As Date
		Dim CboEmpleado As New HgiComboTabla
		CboEmpleado.TxtClave.Text = "*"

		FechaI = Cl_VariablesGlobales.AgnoActual & "-" & Cl_VariablesGlobales.MesActual & "-01"
		FechaF = Cl_VariablesGlobales.AgnoActual & "-" & Cl_VariablesGlobales.MesActual & "-" & Cl_FuncionesFecha.DiasMes(Cl_VariablesGlobales.MesActual)


		StrCondicion = Cl_FuncionesBD.GetCondCombo(forma.CboSucursal, "TblEmpleados.StrSucursal")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblCCosto1, "TblEmpleados.StrCCosto")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblSubCCosto, "TblEmpleados.StrSubCCosto")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblEmpleados, "TblEmpleados.StrIdEmpleado")

		If procesar = True Then
			'Se adiciona el recalculo de los acumulados para que tome el saldo real del empleado
			'Ya que no se sabe si se modificaron los Concepto despues de realizar la liquidacion de la nomina
			Call Ctrl_GeneralNomina.LeerAcumulados(CboEmpleado, 0, False, 0, 1, FechaI, FechaF, True, 0)
			Call Ctrl_GeneralNomina.DiasEmpleadosMes(CboEmpleado, Cl_VariablesGlobales.MesActual, 0)
		End If

		Strsql = ""
		Strsql = "SELECT TblEmpleados.StrIdEmpleado as Empleado" & vbCrLf
		Strsql += ",TblEmpleadosContratos.IntContrato as contrato" & vbCrLf
		If Cl_FuncionesBD.GetEmpresaCampoByte("IntDestajo") = 1 Then
			Strsql += ",QryAcumulados.IntHoras8/InthorasBase as Dias" & vbCrLf
		Else
			Strsql += ",ROUND (QryAcumulados.IntHoras8 / TblEmpleados.IntHorasDia,0) as Dias" & vbCrLf
		End If
		Strsql += ",QryAcumulados.IntHoras8 as Horas" & vbCrLf
		Strsql += "FROM TblEmpleados" & vbCrLf
		Strsql += "Inner Join TblEmpleadosContratos on TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		If Cl_FuncionesBD.GetEmpresaCampoByte("IntDestajo") = 1 Then
			Strsql += "Inner Join Tblturnos on Tblturnos.IntIdturno = TblEmpleados.Intturno" & vbCrLf
		End If
		Strsql += "Left Join TblAcumulado on TblAcumulado.StrEmpleado = TblEmpleadosContratos.StrEmpleado and TblAcumulado.IntContrato = TblEmpleadosContratos.IntContrato" & vbCrLf
		Strsql += "Inner Join QryAcumulados on QryAcumulados.StrEmpleado = TblEmpleadosContratos.StrEmpleado and QryAcumulados.IntContrato = TblEmpleadosContratos.IntContrato" & vbCrLf
		Strsql += "Where TblEmpleados.intEmpresaE =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And QryAcumulados.intano =" & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And QryAcumulados.intmes =" & Cl_VariablesGlobales.MesActual & vbCrLf
		Strsql += "And IntMarcado = 0" & vbCrLf
		If forma.CboTipoPlanilla.Text = "K" Then
			Strsql += "And TblEmpleadosContratos.StrTipoCotizante = '23'" & vbCrLf
		Else
			Strsql += "And TblEmpleadosContratos.StrTipoCotizante <> '23'" & vbCrLf
		End If
		Strsql += "And QryAcumulados.StrEmpleado in (Select StrIdEmpleado From TblEmpleados Where StrIdEmpleado <> '0'" & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += ")" & vbCrLf

		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		For J = 0 To Lector.Rows.Count - 1
			Try
				Strsql = "Update TblPlu2" & vbCrLf
				Strsql += "Set IntDiasLaborales  = " & Lector.Rows(J)("Dias") & vbCrLf
				Strsql += ",IntHorasLaboradas= " & Lector.Rows(J)("Horas") & vbCrLf
				Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
				Strsql += "And StrEmpleado = '" & Lector.Rows(J)("Empleado") & "'" & vbCrLf
				Strsql += "And IntContrato = " & Lector.Rows(J)("contrato") & vbCrLf
				Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Catch ex As Exception

			End Try

		Next J

		'actualiza los días de los empleados que tuvieron un accidente de trabajo
		Strsql1 = ""
		Strsql1 = "SELECT TblEmpleados.StrIdEmpleado as Empleado" & vbCrLf
		Strsql1 += ",TblEmpleadosContratos.IntContrato as contrato" & vbCrLf
		Strsql1 += ",Abs(IntHoras3) / TblEmpleados.IntHorasDia as HAT " & vbCrLf
		If Cl_FuncionesBD.GetEmpresaCampoByte("IntDestajo") = 1 Then
			Strsql1 += ",QryAcumulados.IntHoras8/InthorasBase as Dias" & vbCrLf
		Else
			Strsql1 += ",QryAcumulados.IntHoras8 / TblEmpleados.IntHorasDia as Dias" & vbCrLf
		End If
		Strsql1 += "From QryAcumulados" & vbCrLf
		Strsql1 += "Inner Join TblEmpleados on  QryAcumulados.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql1 += "Inner Join TblEmpleadosContratos on TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql1 += "Inner Join Tblturnos on Tblturnos.IntIdturno = TblEmpleados.Intturno" & vbCrLf
		Strsql1 += "Where intEmpresaE =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql1 += "And intano =" & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql1 += "And intmes =" & Cl_VariablesGlobales.MesActual & vbCrLf

		Lector = Cmd.SelectSqlDataSet(Strsql1, "TB1").Tables("TB1")

		Try
			For J = 0 To Lector.Rows.Count - 1

				If Lector.Rows(J)("HAT") > 1 Then
					Strsql = "Update TblPlu2" & vbCrLf
					Strsql += "Set IntDiasLaborales  = " & Lector.Rows(J)("Dias") & " - " & Lector.Rows(J)("HAT") & vbCrLf
					Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
					Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
					Strsql += "And StrEmpleado = '" & Lector.Rows(J)("Empleado") & "'" & vbCrLf
					Strsql += "And IntContrato = " & Lector.Rows(J)("contrato") & vbCrLf
					Cl_Funciones.EjecutaInstruccion(Strsql, 1)
				End If

			Next J


		Catch ex As Exception

		End Try

	End Sub
	Public Sub LeerDetalle(ByVal Foco As Boolean)
		forma.TblFondo.Visible = False
		forma.DgrEmpleados.Visible = False
		forma.DgrArp.Visible = False
		forma.DgrEps.Visible = False
		Select Case forma.CboDetalle1.Text
			Case "Empleados"
				forma.DgrEmpleados.Visible = True
				LeerDetalleEmpleados(Foco)

			Case "Eps"
				forma.DgrEps.Visible = True
				forma.TblFondo.Visible = True
				LeerDetalleEps(Foco)

			Case "Arp"
				forma.DgrArp.Visible = True
				forma.TblFondo.Visible = True
				LeerDetalleArp(Foco)

		End Select

	End Sub

#Region "Llenar grid"
	Public Sub LeerDetalleEmpleados(ByVal Foco As Boolean)

		Try
			Dim StrSql As String
			StrSql = SqlPlu2(False)
			With forma.DgrEmpleados

				.DataSource = forma.cmdEmpleados.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
				forma.cmdEmpleados.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
				forma.cmdEmpleados.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
				forma.cmdEmpleados.ds.Tables("TB1").Columns("Mes").DefaultValue = Cl_VariablesGlobales.MesActual
				.GridView1.Columns("Empresa").Visible = False
				.GridView1.Columns("Ano").Visible = False
				.GridView1.Columns("Mes").Visible = False
				.GridView1.Columns("TipoPlanilla").Visible = False
				.GridView1.Columns("Contrato").Visible = False
				.GridView1.Columns("Id").Visible = False
				.GridView1.Columns("Padre").Visible = False
				.GridView1.Columns("Nombre").OptionsColumn.AllowFocus = False
				.GridView1.Columns("Empleado").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
				.GridView1.Columns("Nombre").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
				.GridView1.Columns("Total").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Right
				.GridView1.Columns("Total").OptionsColumn.AllowFocus = False




				forma.DgrEmpleados.Formatogrid(False)
				.GridView1.BestFitColumns()
				PonerToolTipEmpleados()



				.GridView1.Columns("TarP").DisplayFormat.FormatString = "p2"
				.GridView1.Columns("TarS").DisplayFormat.FormatString = "p2"
				.GridView1.Columns("TarRP").DisplayFormat.FormatString = "p4"
				.GridView1.Columns("TarCC").DisplayFormat.FormatString = "p2"
				.GridView1.Columns("TarSena").DisplayFormat.FormatString = "p2"
				.GridView1.Columns("TarIcbf").DisplayFormat.FormatString = "p2"
				.GridView1.Columns("TarEsap").DisplayFormat.FormatString = "p2"
				.GridView1.Columns("TarMen").DisplayFormat.FormatString = "p2"
				.PonerTotalGrid("CotP", 1)
				.PonerTotalGrid("ApoFspSSol", 1)
				.PonerTotalGrid("ApoFspSSub", 1)
				.PonerTotalGrid("CotS", 1)
				.PonerTotalGrid("CotRP", 1)
				.PonerTotalGrid("CotCC", 1)
				.PonerTotalGrid("CotSena", 1)
				.PonerTotalGrid("CotIcbf", 1)
				.PonerTotalGrid("CotEsap", 1)
				.PonerTotalGrid("CotMen", 1)
				.PonerTotalGrid("Total", 1)
				.GridView1.Columns("Total").Width = 80
				forma.DgrEmpleados.AltoAnchoGrid(890, 890, 11)




				If Foco = True Then
					forma.DgrEmpleados.Focus()
				End If
			End With



		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Sub
	Public Sub LeerDetalleEps(ByVal Foco As Boolean)
		Try
			Dim StrSql As String
			StrSql = SqlPlu4()
			With forma.DgrEps



				.DataSource = forma.cmdEps.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
				forma.cmdEps.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
				forma.cmdEps.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
				forma.cmdEps.ds.Tables("TB1").Columns("Mes").DefaultValue = Cl_VariablesGlobales.MesActual
				.GridView1.Columns("Empresa").Visible = False
				.GridView1.Columns("Ano").Visible = False
				.GridView1.Columns("Mes").Visible = False

				forma.DgrEps.Formatogrid(False)
				.GridView1.BestFitColumns()
				PonerToolTipEps()
				forma.DgrEps.AltoAnchoGrid(890, 890, 12)
				If Foco = True Then
					forma.DgrEps.Focus()
				End If
			End With
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Sub


	Public Sub LeerDetalleArp(ByVal Foco As Boolean)
		Try
			Dim StrSql As String
			StrSql = SqlPlu5()
			With forma.DgrArp

				.DataSource = forma.cmdArp.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
				forma.cmdArp.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
				forma.cmdArp.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
				forma.cmdArp.ds.Tables("TB1").Columns("Mes").DefaultValue = Cl_VariablesGlobales.MesActual
				.GridView1.Columns("Empresa").Visible = False

				.GridView1.Columns("Ano").Visible = False
				.GridView1.Columns("Mes").Visible = False
				forma.DgrArp.Formatogrid(False)
				.GridView1.BestFitColumns()
				PonerToolTipArp()
				forma.DgrArp.AltoAnchoGrid(890, 890, 12)
				If Foco = True Then
					forma.DgrArp.Focus()
				End If
			End With
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
#End Region

	''' <summary>
	''' Elaboración del archivo Planilla Unica 
	''' </summary>
	''' <param name="PEditar">Permiso pata editar el archivo</param>
	''' <param name="PArchivo">Ruta donde se colocar el archivo fisicamente</param>
	''' <remarks>
	''' <see>
	'''  Cl_Funciones
	'''  Cl_FuncionesArchivos
	''' </see>
	''' </remarks>
	Public Sub EscribePlano(ByVal PEditar As Boolean, ByVal PArchivo As String)
		Cl_Funciones.IniciarBarrarProgreso(" ... Generando ... ", True, False)
		Cl_FuncionesArchivos.EliminarArchivo(PArchivo)
		Dim VPlano As New StreamWriter(PArchivo, True, System.Text.Encoding.Default)
		EscribeRegistro1(VPlano) 'Encabezado
		EscribeRegistro2(VPlano) 'Empleados
		EscribeRegistro4(VPlano) 'Fondo
		EscribeRegistro5(VPlano) 'Otro Fondo
		Cl_Funciones.PararBarraProgreso()
		VPlano.Close()
		Cl_FuncionesForms.MensajeSatisfactorio("proceso Finalizado")
		If PEditar Then
			Shell("notepad " & PArchivo, vbMaximizedFocus)
		End If

	End Sub

#Region "EscribeRegistro"
	''' <summary>
	''' Optiene el encabezado de la Planilla Unica
	''' </summary>
	''' <param name="PPlano">Secuencia de codificación determinada</param>
	''' <relation>Datos</relation>
	''' <remarks>
	''' <see>
	'''  Cl_FuncionesBD 
	'''  Cl_VariablesGlobales
	'''  Cl_FuncionesFecha
	''' </see>
	''' </remarks>
	Private Sub EscribeRegistro1(ByVal PPlano As StreamWriter)

		Dim MiRegistro As Tipo1
		Dim IntValor As Integer
		Dim GintAno1 As Integer
		Dim Linea As String
		MiRegistro = New Tipo1(1)
		With MiRegistro
			.Tipo.Valor = 1
			.ModoPlanilla.Valor = 1
			.Secuencia.Valor = 1

			.Nombre.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa")
			.TipoDoc.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrtIPOiD")
			'If EmpresaNit(Gintempresa) = "8005097" Then
			'    .TipoDoc = "CC"
			'Else
			'    .TipoDoc = "NI"
			'End If
			.Identificacion.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrNit")
			If .TipoDoc.Valor = "NI" Then
				.Dv.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrDv")
			Else
				.Dv.Valor = "0"
			End If



			.TipoPlanilla.Valor = forma.CboTipoPlanilla.EditValue
			.NroPlanilla.Valor = forma.TxtPlanilla.Text
			'.TipoPlanilla.Valor = "E"
			.NroPlanilla.Valor = ""
			.FechaPagoPlanilla.Valor = ""
			If forma.CboSucursal.TxtClave.Text = "*" Then
				.FormaPres.Valor = "U"
				.CodSucursal.Valor = ""
				.NomSucursal.Valor = ""
			Else
				.FormaPres.Valor = "S"
				.CodSucursal.Valor = forma.CboSucursal.TxtClave.Text
				.NomSucursal.Valor = Cl_FuncionesBD.GetSucursalCampoString(forma.CboSucursal.TxtClave.Text, "StrDescripcion")
			End If

			'[759072] Se agrega para que el plano quede con la sucursal ingresada por el usuario.
			If forma.ChkSucursalPlano.Checked Then
				.FormaPres.Valor = "S"
				.CodSucursal.Valor = forma.TxtCodigoSucursal.Text
				.NomSucursal.Valor = forma.TxtNombreSucursal.Text
			End If

			.CodArp.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrArp")
			.PerPago.Valor = Cl_VariablesGlobales.AgnoActual & "-" & Cl_FuncionesFecha.Mes2Periodo(Cl_VariablesGlobales.MesActual)
			IntValor = Cl_VariablesGlobales.MesActual + 1

			If IntValor = 13 Then
				GintAno1 = Cl_VariablesGlobales.AgnoActual + 1
				IntValor = 1
			Else
				GintAno1 = Cl_VariablesGlobales.AgnoActual
			End If
			.PerPagoSalud.Valor = GintAno1 & "-" & Cl_FuncionesFecha.Mes2Periodo(IntValor)
			.NRadicacion.Valor = 0
			.FechaPago.Valor = ""
			.TotEmpleados.Valor = Cl_FuncionesBD.GetPlanillaUEmpleados(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.MesActual, forma.CboTipoPlanilla.Text)
			.TotNomina.Valor = Cl_FuncionesBD.GetPlanillaUIbc(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.MesActual, forma.CboTipoPlanilla.Text)

			.TipoAportante.Valor = Cl_FuncionesBD.GetEmpresaCampoInteger("IntTipoAportante")
			.CodOperador.Valor = 1
			Linea = ""
			Linea = Linea & FormateaCampo(.Tipo)
			Linea = Linea & FormateaCampo(.ModoPlanilla)
			Linea = Linea & FormateaCampo(.Secuencia)
			Linea = Linea & FormateaCampo(.Nombre)
			Linea = Linea & FormateaCampo(.TipoDoc)
			Linea = Linea & FormateaCampo(.Identificacion)
			Linea = Linea & FormateaCampo(.Dv)
			Linea = Linea & FormateaCampo(.TipoPlanilla)
			Linea = Linea & FormateaCampo(.NroPlanilla)
			Linea = Linea & FormateaCampo(.FechaPagoPlanilla)
			Linea = Linea & FormateaCampo(.FormaPres)
			Linea = Linea & FormateaCampo(.CodSucursal)
			Linea = Linea & FormateaCampo(.NomSucursal)
			Linea = Linea & FormateaCampo(.CodArp)
			Linea = Linea & FormateaCampo(.PerPago)
			Linea = Linea & FormateaCampo(.PerPagoSalud)
			Linea = Linea & FormateaCampo(.NRadicacion)
			Linea = Linea & FormateaCampo(.FechaPago)
			Linea = Linea & FormateaCampo(.TotEmpleados)
			Linea = Linea & FormateaCampo(.TotNomina)
			Linea = Linea & FormateaCampo(.TipoAportante)
			Linea = Linea & FormateaCampo(.CodOperador)

			PPlano.WriteLine(Linea)
			PPlano.Flush()
		End With

	End Sub


	''' <summary>
	''' Detalle de la obligaciones de cada empleado
	''' </summary>
	''' <param name="PPlano">Secuencia de codificación determinada</param>
	''' <relation>Datos</relation>
	''' <remarks>
	''' <see>
	'''  Cl_EjecutarSQL
	'''  Cl_FuncionesBD
	''' </see>
	''' </remarks>
	Public Sub EscribeRegistro2(ByVal PPlano As StreamWriter)
		Dim Empleado As String = String.Empty
		Dim Contrato As Byte

		Dim Cmd As Cl_EjecutarSQL
		Dim Lector As DataTable
		Dim TipoCotizante As String = String.Empty
		Try

			Cmd = New Cl_EjecutarSQL(1)
			Lector = New DataTable
			Strsql = SqlPlu2(True, True)
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
			Dim J As Integer
			Dim a As String = ""
			Dim MiRegistro As Tipo2
			MiRegistro = New Tipo2(1)
			For J = 0 To Lector.Rows.Count - 1
				Try

					Empleado = Lector.Rows(J)("Empleado")
					Contrato = Lector.Rows(J)("Contrato")

					Dim Linea As String

					With MiRegistro
						.Tipo.Valor = 2
						.Secuencia.Valor = J + 1

						.TipoDoc.Valor = "CC"


						If Cl_FuncionesBD.GetEmpresaCampoByte("IntIdentificacionAlt") = 1 Then
							.TipoDoc.Valor = Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrTipoId")
							.Identificacion.Valor = Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrIdentificacion")
						Else
							'se valida si el empleado tiene identificacion alterna para seguridad social
							If Lector.Rows(J)("IndentificacionAlterna") = 0 Then
								.TipoDoc.Valor = Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrTipoId")
								.Identificacion.Valor = Empleado
							Else
								.TipoDoc.Valor = Lector.Rows(J)("TipoIDSeguridadSocial")
								.Identificacion.Valor = Lector.Rows(J)("IdentificacionSeguridadSocial")
							End If

						End If


						TipoCotizante = Cl_FuncionesBD.GetEmpleadoContratoCampoString(Empleado, Contrato, "StrTipoCotizante")
						.TipoCotizante.Valor = TipoCotizante
						.SubTipoCotizante.Valor = Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "IntSubTipoCotizante")
						.Extranjero.Valor = " "
						If Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "IntColombianoExterior") = 1 Then
							.Extranjero.Valor = "X"
						End If
						.Colombiano.Valor = " "

						.Departamento.Valor = Cl_FuncionesBD.GetCiudadCampoString((Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrCiudadLab")), "StrDepartamento")

						.Muncipio.Valor = Cl_FuncionesBD.GetCiudadCampoString((Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrCiudadLab")), "StrMunicipio")
						.PApellido.Valor = Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrPApellido")
						.SApellido.Valor = Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrSApellido")
						.PNombre.Valor = Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrPNombre")
						.SNombre.Valor = Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrSNombre")
						Try
							.Ing.Valor = Lector.Rows(J)("ING")
						Catch ex As Exception
							.Ing.Valor = ""
						End Try

						Try
							.Ret.Valor = Lector.Rows(J)("Ret")
						Catch ex As Exception
							.Ret.Valor = ""
						End Try
						Try
							.Tde.Valor = Lector.Rows(J)("Tde")
						Catch ex As Exception
							.Tde.Valor = ""
						End Try

						Try
							.Tae.Valor = Lector.Rows(J)("TAE")
						Catch ex As Exception
							.Tae.Valor = ""
						End Try
						Try
							.Tdp.Valor = Lector.Rows(J)("TDP")
						Catch ex As Exception
							.Tdp.Valor = ""
						End Try
						Try
							.Tap.Valor = Lector.Rows(J)("TAP")
						Catch ex As Exception
							.Tap.Valor = ""
						End Try
						Try
							.Vsp.Valor = Lector.Rows(J)("VSP")
						Catch ex As Exception
							.Vsp.Valor = ""
						End Try
						Try
							.Vte.Valor = Lector.Rows(J)("VTE")
						Catch ex As Exception
							.Vte.Valor = ""
						End Try
						Try
							.Vst.Valor = Lector.Rows(J)("VST")
						Catch ex As Exception
							.Vst.Valor = ""
						End Try
						Try
							.Sln.Valor = Lector.Rows(J)("SLN")
						Catch ex As Exception
							.Sln.Valor = ""
						End Try

						Try
							.Ige.Valor = Lector.Rows(J)("IGE")
						Catch ex As Exception
							.Ige.Valor = ""
						End Try


						Try
							.Lma.Valor = Lector.Rows(J)("LMA")
						Catch ex As Exception
							.Lma.Valor = ""
						End Try

						Try
							.Vac.Valor = Lector.Rows(J)("VAC-LR")
						Catch ex As Exception
							.Vac.Valor = ""
						End Try

						Try
							.Avp.Valor = Lector.Rows(J)("AVP")
						Catch ex As Exception
							.Avp.Valor = ""
						End Try

						Try
							.Vct.Valor = Lector.Rows(J)("VCT")
						Catch ex As Exception
							.Vct.Valor = ""
						End Try

						Try
							.Irp.Valor = Lector.Rows(J)("IRP")
						Catch ex As Exception
							.Irp.Valor = ""
						End Try

						Try
							.CodAfp.Valor = Lector.Rows(J)("CodAfp")
						Catch ex As Exception
							.CodAfp.Valor = ""
						End Try
						Try
							.CodAfpT.Valor = Lector.Rows(J)("CodAfpT")
						Catch ex As Exception
							.CodAfpT.Valor = ""
						End Try
						Try
							.CodEps.Valor = Lector.Rows(J)("CodEps")
						Catch ex As Exception
							.CodEps.Valor = ""
						End Try

						Try
							.CodEpsT.Valor = Lector.Rows(J)("CodEpsT")
						Catch ex As Exception
							.CodEpsT.Valor = ""
						End Try

						Try
							.CodCcf.Valor = Lector.Rows(J)("CodCcf")
						Catch ex As Exception
							.CodCcf.Valor = ""
						End Try

						.DiasCotP.Valor = Lector.Rows(J)("DiasCotP")
						.DiasCotS.Valor = Lector.Rows(J)("DiasCotS")
						.DiasCotRp.Valor = Lector.Rows(J)("DiasCotRP")
						.DiasCotPF.Valor = Lector.Rows(J)("DiasCotPF")
						.SalBasico.Valor = Lector.Rows(J)("Basico")
						If Cl_FuncionesBD.GetEmpleadoCampoByte(Empleado, "IntSalarioIntegral") = 1 Then
							.SalIntegral.Valor = "X"
						Else
							Select Case TipoCotizante
								'se valida el tipo de cotizante para saber si se llena el tipo de salario fijo o variable
								Case "01", "02", "20", "22", "32", "58"
									.SalIntegral.Valor = Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrTipoSalario")
								Case Else
									.SalIntegral.Valor = ""
							End Select




						End If

						.IbcP.Valor = Lector.Rows(J)("IbcP")
						.IbcS.Valor = Lector.Rows(J)("IbcS")
						.IbcRp.Valor = Lector.Rows(J)("IbcRP")
						.IbcCCF.Valor = Lector.Rows(J)("IbcCCF")

						.TarP.Valor = Format(Lector.Rows(J)("TarP"), "0.000")
						Try
							.CotP.Valor = Lector.Rows(J)("CotP")
						Catch ex As Exception
							.CotP.Valor = ""
						End Try
						.ApoVolCotP.Valor = Lector.Rows(J)("ApoVolCotP")
						.ApoVolEmpP.Valor = Lector.Rows(J)("ApoVolEmpP")

						.TotCotApoP.Valor = 0

						Try
							.ApoFsP.Valor = Lector.Rows(J)("ApoFspSSol")
						Catch ex As Exception
							.ApoFsP.Valor = ""
						End Try
						Try
							.ApoFsPSub.Valor = Lector.Rows(J)("ApoFspSSub")
						Catch ex As Exception
							.ApoFsPSub.Valor = ""
						End Try
						Try
							.NoRetApoVP.Valor = Lector.Rows(J)("ApoVrNoRet")
						Catch ex As Exception
							.NoRetApoVP.Valor = ""
						End Try


						.TarS.Valor = Format(Lector.Rows(J)("TarS"), "0.000")
						Try
							.CotS.Valor = Lector.Rows(J)("CotS")
						Catch ex As Exception
							.CotS.Valor = ""
						End Try

						.UpcAd.Valor = Lector.Rows(J)("UpcAdic")
						Try
							.NroAutIEG.Valor = Lector.Rows(J)("AutIncEG")
						Catch ex As Exception
							.NroAutIEG.Valor = ""
						End Try

						.VrIEG.Valor = Lector.Rows(J)("VrIncEg")
						Try
							.NroAutLM.Valor = Lector.Rows(J)("AutIncLM")
						Catch ex As Exception
							.NroAutLM.Valor = ""
						End Try

						.VrILM.Valor = Lector.Rows(J)("VrIncLM")

						.TarRp.Valor = Format(Lector.Rows(J)("TarRp"), "0.00000")
						Try
							.CodCt.Valor = Cl_FuncionesBD.GetTarifasArpCampoCodTrabajo(Empleado)
						Catch ex As Exception
							.CodCt.Valor = ""
						End Try

						.CotRP.Valor = Lector.Rows(J)("CotRp")

						.TarCc.Valor = Format(Lector.Rows(J)("TarCc"), "0.000")
						.CotCc.Valor = Lector.Rows(J)("CotCc")

						.TarSena.Valor = Format(Lector.Rows(J)("TarSena"), "0.000")
						.CotSena.Valor = Lector.Rows(J)("CotSena")
						.TarIcbf.Valor = Format(Lector.Rows(J)("TarIcbf"), "0.000")
						.CotIcbf.Valor = Lector.Rows(J)("CotIcbf")
						.TarEsap.Valor = Format(Lector.Rows(J)("TarEsap"), "0.000")

						.CotEsap.Valor = Lector.Rows(J)("CotEsap")
						.TarMen.Valor = Format(Lector.Rows(J)("TarMen"), "0.000")
						.CotMen.Valor = Lector.Rows(J)("CotMen")

						.TDRUpc.Valor = ""
						.NIDRUpc.Valor = ""
						.ExoneracionParaf.Valor = Lector.Rows(J)("EPPF")

						'campos nuevos seguna resolución 2388 
						'se asigna valor segun el caso 442260
						'tipo cotizante 12=Aprendices SENA en etapa Lectiva.
						'tipo cotizante 19=Aprendices SENA en etapa Productiva.
						If TipoCotizante = "12" Then
							.CodAdminRP.Valor = ""
						Else
							.CodAdminRP.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrArp")
						End If
						'se valida si el codigo de la tarifa es 0 para que no se reporte
						If Lector.Rows(J)("ClaseRP") = "0" Then
							.ClaseRP.Valor = ""
						Else
							.ClaseRP.Valor = Lector.Rows(J)("ClaseRP")
						End If

						.TarEP.Valor = ""

						Try
							.FecIngreso.Valor = Lector.Rows(J)("FecIngreso")
						Catch ex As Exception
							.FecIngreso.Valor = ""
						End Try
						Try
							.FecRetiro.Valor = Lector.Rows(J)("FecRetiro")
						Catch ex As Exception
							.FecRetiro.Valor = ""
						End Try
						Try
							.FecIniVSP.Valor = Lector.Rows(J)("FecIniVSP")
						Catch ex As Exception
							.FecIniVSP.Valor = ""
						End Try
						Try
							.FecIniSLN.Valor = Lector.Rows(J)("FecIniSLN")
						Catch ex As Exception
							.FecIniSLN.Valor = ""
						End Try
						Try
							.FecFinSLN.Valor = Lector.Rows(J)("FecFinSLN")
						Catch ex As Exception
							.FecFinSLN.Valor = ""
						End Try
						Try
							.FecIniIGE.Valor = Lector.Rows(J)("FecIniIGE")
						Catch ex As Exception
							.FecIniIGE.Valor = ""
						End Try
						Try
							.FecFinIGE.Valor = Lector.Rows(J)("FecFinIGE")
						Catch ex As Exception
							.FecFinIGE.Valor = ""
						End Try
						Try
							.FecIniLMA.Valor = Lector.Rows(J)("FecIniLMA")
						Catch ex As Exception
							.FecIniLMA.Valor = ""
						End Try
						Try
							.FecFinLMA.Valor = Lector.Rows(J)("FecFinLMA")
						Catch ex As Exception
							.FecFinLMA.Valor = ""
						End Try
						Try
							.FecIniVAC_LR.Valor = Lector.Rows(J)("FecIniVAC_LR")
						Catch ex As Exception
							.FecIniVAC_LR.Valor = ""
						End Try
						Try
							.FecFinVAC_LR.Valor = Lector.Rows(J)("FecFinVAC_LR")
						Catch ex As Exception
							.FecFinVAC_LR.Valor = ""
						End Try
						Try
							.FecIniVCT.Valor = Lector.Rows(J)("FecIniVCT")
						Catch ex As Exception
							.FecIniVCT.Valor = ""
						End Try
						Try
							.FecFinVCT.Valor = Lector.Rows(J)("FecFinVCT")
						Catch ex As Exception
							.FecFinVCT.Valor = ""
						End Try
						Try
							.FecIniIRL.Valor = Lector.Rows(J)("FecIniIRL")
						Catch ex As Exception
							.FecIniIRL.Valor = ""
						End Try
						Try
							.FecFinIRL.Valor = Lector.Rows(J)("FecFinIRL")
						Catch ex As Exception
							.FecFinIRL.Valor = ""
						End Try
						Try
							.IBC_Otros.Valor = Lector.Rows(J)("IBC_Otros")
						Catch ex As Exception
							.IBC_Otros.Valor = ""
						End Try
						Try
							'se valida el tipo de cotizante que debe llevar las horas laboradas
							Select Case TipoCotizante
								Case "01", "02", "18", "22", "30", "31", "51", "55"
									.HoraLab.Valor = Lector.Rows(J)("HoraLab")
								Case Else
									.HoraLab.Valor = 0
							End Select
							'.HoraLab.Valor = Format(Lector.Rows(J)("HoraLab"), "yyyyMMdd")

						Catch ex As Exception
							.HoraLab.Valor = ""
						End Try

						.FecRadExt.Valor = ""

						Dim SubActividad = Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrSubActividad")
						Dim Mes = Cl_VariablesGlobalesNomina.gIntMes
						Dim Anio = Cl_VariablesGlobales.AgnoActual

						If TipoCotizante = "57" Or (Anio <= 2022 And Mes < 11) Then
							.ActividadEcoRiesgos.Valor = "0000000"
						Else
							.ActividadEcoRiesgos.Valor = SubActividad
						End If


						Linea = ""

						Linea += FormateaCampo(.Tipo)
						Linea += FormateaCampo(.Secuencia)
						Linea += FormateaCampo(.TipoDoc)
						Linea += FormateaCampo(.Identificacion)
						Linea += FormateaCampo(.TipoCotizante)
						Linea += FormateaCampo(.SubTipoCotizante)
						Linea += FormateaCampo(.Colombiano)
						Linea += FormateaCampo(.Extranjero)
						Linea += FormateaCampo(.Departamento)
						Linea += FormateaCampo(.Muncipio)
						Linea += FormateaCampo(.PApellido)
						Linea += FormateaCampo(.SApellido)
						Linea += FormateaCampo(.PNombre)
						Linea += FormateaCampo(.SNombre)
						Linea += FormateaCampo(.Ing)
						Linea += FormateaCampo(.Ret)
						Linea += FormateaCampo(.Tde)
						Linea += FormateaCampo(.Tae)
						Linea += FormateaCampo(.Tdp)
						Linea += FormateaCampo(.Tap)
						Linea += FormateaCampo(.Vsp)
						Linea += FormateaCampo(.Vte)
						Linea += FormateaCampo(.Vst)
						Linea += FormateaCampo(.Sln)
						Linea += FormateaCampo(.Ige)
						Linea += FormateaCampo(.Lma)
						Linea += FormateaCampo(.Vac)
						Linea += FormateaCampo(.Avp)
						Linea += FormateaCampo(.Vct)
						Linea += FormateaCampo(.Irp)
						Linea += FormateaCampo(.CodAfp)
						Linea += FormateaCampo(.CodAfpT)
						Linea += FormateaCampo(.CodEps)
						Linea += FormateaCampo(.CodEpsT)
						Linea += FormateaCampo(.CodCcf)
						Linea += FormateaCampo(.DiasCotP)
						Linea += FormateaCampo(.DiasCotS)
						Linea += FormateaCampo(.DiasCotRp)
						Linea += FormateaCampo(.DiasCotPF)
						Linea += FormateaCampo(.SalBasico)
						Linea += FormateaCampo(.SalIntegral)
						Linea += FormateaCampo(.IbcP)
						Linea += FormateaCampo(.IbcS)
						Linea += FormateaCampo(.IbcRp)
						Linea += FormateaCampo(.IbcCCF)
						Linea += FormateaCampo(.TarP)
						Linea += FormateaCampo(.CotP)
						Linea += FormateaCampo(.ApoVolCotP)
						Linea += FormateaCampo(.ApoVolEmpP)
						Linea += FormateaCampo(.TotCotApoP)
						Linea += FormateaCampo(.ApoFsP)
						Linea += FormateaCampo(.ApoFsPSub)
						Linea += FormateaCampo(.NoRetApoVP)
						Linea += FormateaCampo(.TarS)
						Linea += FormateaCampo(.CotS)
						Linea += FormateaCampo(.UpcAd)
						Linea += FormateaCampo(.NroAutIEG)
						Linea += FormateaCampo(.VrIEG)
						Linea += FormateaCampo(.NroAutLM)
						Linea += FormateaCampo(.VrILM)
						Linea += FormateaCampo(.TarRp)
						Linea += FormateaCampo(.CodCt)
						Linea += FormateaCampo(.CotRP)
						Linea += FormateaCampo(.TarCc)
						Linea += FormateaCampo(.CotCc)
						Linea += FormateaCampo(.TarSena)
						Linea += FormateaCampo(.CotSena)
						Linea += FormateaCampo(.TarIcbf)
						Linea += FormateaCampo(.CotIcbf)
						Linea += FormateaCampo(.TarEsap)
						Linea += FormateaCampo(.CotEsap)
						Linea += FormateaCampo(.TarMen)
						Linea += FormateaCampo(.CotMen)
						Linea += FormateaCampo(.TDRUpc)
						Linea += FormateaCampo(.NIDRUpc)
						Linea += FormateaCampo(.ExoneracionParaf)

						Linea += FormateaCampo(.CodAdminRP)
						Linea += FormateaCampo(.ClaseRP)
						Linea += FormateaCampo(.TarEP)
						Linea += FormateaCampo(.FecIngreso)
						Linea += FormateaCampo(.FecRetiro)
						Linea += FormateaCampo(.FecIniVSP)
						Linea += FormateaCampo(.FecIniSLN)
						Linea += FormateaCampo(.FecFinSLN)
						Linea += FormateaCampo(.FecIniIGE)
						Linea += FormateaCampo(.FecFinIGE)
						Linea += FormateaCampo(.FecIniLMA)
						Linea += FormateaCampo(.FecFinLMA)
						Linea += FormateaCampo(.FecIniVAC_LR)
						Linea += FormateaCampo(.FecFinVAC_LR)
						Linea += FormateaCampo(.FecIniVCT)
						Linea += FormateaCampo(.FecFinVCT)
						Linea += FormateaCampo(.FecIniIRL)
						Linea += FormateaCampo(.FecFinIRL)
						Linea += FormateaCampo(.IBC_Otros)
						Linea += FormateaCampo(.HoraLab)
						Linea += FormateaCampo(.FecRadExt)
						Linea = Linea & FormateaCampo(.ActividadEcoRiesgos)

						PPlano.WriteLine(Linea)
						PPlano.Flush()
					End With

				Catch ex As Exception
					Cl_FuncionesForms.MensajeCritico("Validar Datos Empleado: " & Empleado & vbCrLf & " " & ex.Message)

				End Try
			Next J

		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try
	End Sub



	''' <summary>
	''' Generación del segundo encabezado con la información de cada empleado
	''' </summary>
	''' <param name="PPlano">Secuencia de codificación determinada</param>
	''' <relation>Datos</relation>
	''' <remarks>
	''' <see>
	'''  Cl_EjecutarSQL
	''' </see>
	''' </remarks>
	Private Sub EscribeRegistro4(ByVal PPlano As StreamWriter)

		Dim Fondo As String
		Dim Cmd As Cl_EjecutarSQL
		Dim Lector As DataTable
		Dim Linea As String
		Try


			Cmd = New Cl_EjecutarSQL(1)
			Lector = New DataTable
			Strsql = SqlPlu4()
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
			Dim J As Integer
			Dim a As String = ""
			Dim MiRegistro As Tipo4
			MiRegistro = New Tipo4(1)
			For J = 0 To Lector.Rows.Count - 1
				Try


					Fondo = Lector.Rows(J)("Fondo")

					With MiRegistro
						.Tipo.Valor = 4
						.Secuencia.Valor = J + 1


						.CodEps.Valor = Fondo
						.NitEps.Valor = ""
						.DvEps.Valor = 0
						.VrTotCotO.Valor = 0
						.VrTotUpcA.Valor = 0
						Try
							.NumAutPI.Valor = Lector.Rows(J)("AutPi")
						Catch ex As Exception
							.NumAutPI.Valor = ""
						End Try

						.VrTotIncP.Valor = Lector.Rows(J)("ValPi")
						Try
							.NumAutLmD.Valor = Lector.Rows(J)("AutDlm")
						Catch ex As Exception
							.NumAutLmD.Valor = ""
						End Try

						.VrTotLmP.Valor = Lector.Rows(J)("ValDlm")
						.VrNetoApo.Valor = 0
						.DiasMora.Valor = 0
						.VrIntMCo.Valor = 0
						.VrIntMUpc.Valor = 0
						.SubApCo.Valor = 0
						.SubApUpc.Valor = 0
						.NumForU.Valor = Lector.Rows(J)("NroPlanSf")
						.VrSFPACO.Valor = Lector.Rows(J)("ValSfCo")
						.VrSFPAUA.Valor = Lector.Rows(J)("ValSfUa")

						.TotPagCO.Valor = 0
						.TotPagUpc.Valor = 0
						.TotPag.Valor = 0
						.VrFosyga.Valor = 0
						.TotAfil.Valor = 0


						Linea = ""
						Linea = Linea & FormateaCampo(.Tipo)
						Linea = Linea & FormateaCampo(.Secuencia)
						Linea = Linea & FormateaCampo(.CodEps)
						Linea = Linea & FormateaCampo(.NitEps)
						Linea = Linea & FormateaCampo(.DvEps)
						Linea = Linea & FormateaCampo(.VrTotCotO)
						Linea = Linea & FormateaCampo(.VrTotUpcA)
						Linea = Linea & FormateaCampo(.NumAutPI)
						Linea = Linea & FormateaCampo(.VrTotIncP)
						Linea = Linea & FormateaCampo(.NumAutLmD)
						Linea = Linea & FormateaCampo(.VrTotLmP)
						Linea = Linea & FormateaCampo(.VrNetoApo)
						Linea = Linea & FormateaCampo(.DiasMora)
						Linea = Linea & FormateaCampo(.VrIntMCo)
						Linea = Linea & FormateaCampo(.VrIntMUpc)
						Linea = Linea & FormateaCampo(.SubApCo)
						Linea = Linea & FormateaCampo(.SubApUpc)
						Linea = Linea & FormateaCampo(.NumForU)
						Linea = Linea & FormateaCampo(.VrSFPACO)
						Linea = Linea & FormateaCampo(.VrSFPAUA)
						Linea = Linea & FormateaCampo(.TotPagCO)
						Linea = Linea & FormateaCampo(.TotPagUpc)
						Linea = Linea & FormateaCampo(.TotPag)
						Linea = Linea & FormateaCampo(.VrFosyga)
						Linea = Linea & FormateaCampo(.TotAfil)

						PPlano.WriteLine(Linea)
						PPlano.Flush()




					End With
				Catch ex As Exception
					Cl_FuncionesForms.MensajeCritico(ex.Message)
				End Try
			Next J

		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try



	End Sub

	''' <summary>
	''' Obtiene la información del Fondo
	''' </summary>
	''' <param name="PPlano">Secuencia de codificación determinada</param>
	''' <relation>Datos</relation>
	''' <remarks>
	''' <see>
	'''  Cl_EjecutarSQL
	''' </see>
	''' </remarks>
	Private Sub EscribeRegistro5(ByVal PPlano As StreamWriter)

		Dim Fondo As String
		Dim Cmd As Cl_EjecutarSQL
		Dim Lector As DataTable
		Dim Linea As String
		Try


			Cmd = New Cl_EjecutarSQL(1)
			Lector = New DataTable
			Strsql = SqlPlu5()
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
			Dim J As Integer
			Dim a As String = ""
			Dim MiRegistro As Tipo5
			MiRegistro = New Tipo5(1)
			For J = 0 To Lector.Rows.Count - 1
				Try


					With MiRegistro
						Fondo = Lector.Rows(J)("Fondo")
						.Tipo.Valor = 5
						.Secuencia.Valor = J + 1
						.CodArp.Valor = Fondo
						.NitArp.Valor = ""
						.DvArp.Valor = 0
						.VrTotCot.Valor = 0
						Try
							.NumAutPI.Valor = Lector.Rows(J)("AutPi")
						Catch ex As Exception
							.NumAutPI.Valor = ""
						End Try

						.VrIncPag.Valor = Lector.Rows(J)("ValPi")
						.VrApoPagOs.Valor = Lector.Rows(J)("VrApoOs")

						.VrNACot.Valor = 0
						.NumDiasMora.Valor = 0
						.VrInTMora.Valor = 0
						.SubApoCot.Valor = 0
						Try
							.NumForU.Valor = Lector.Rows(J)("NroPlanSf")
						Catch ex As Exception
							.NumForU.Valor = ""
						End Try

						.VrSalFavPant.Valor = Lector.Rows(J)("ValSf")
						.TotPag.Valor = 0
						.FonRP.Valor = 0
						.TotAfil.Valor = 0

						Linea = ""
						Linea = Linea & FormateaCampo(.Tipo)
						Linea = Linea & FormateaCampo(.Secuencia)
						Linea = Linea & FormateaCampo(.CodArp)
						Linea = Linea & FormateaCampo(.NitArp)
						Linea = Linea & FormateaCampo(.DvArp)
						Linea = Linea & FormateaCampo(.VrTotCot)
						Linea = Linea & FormateaCampo(.NumAutPI)
						Linea = Linea & FormateaCampo(.VrIncPag)
						Linea = Linea & FormateaCampo(.VrApoPagOs)
						Linea = Linea & FormateaCampo(.VrNACot)
						Linea = Linea & FormateaCampo(.NumDiasMora)
						Linea = Linea & FormateaCampo(.VrInTMora)
						Linea = Linea & FormateaCampo(.SubApoCot)
						Linea = Linea & FormateaCampo(.NumForU)
						Linea = Linea & FormateaCampo(.VrSalFavPant)
						Linea = Linea & FormateaCampo(.TotPag)
						Linea = Linea & FormateaCampo(.FonRP)
						Linea = Linea & FormateaCampo(.TotAfil)


						PPlano.WriteLine(Linea)
						PPlano.Flush()




					End With
				Catch ex As Exception
					Cl_FuncionesForms.MensajeCritico(ex.Message)
				End Try
			Next J

		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try


	End Sub
#End Region

#Region "ToolTips"

	Private Sub PonerToolTipEps()
		Try
			With forma.DgrEps.GridView1
				.Columns("Fondo").Tag = "TblFondosSalud"
				.Columns("AutPi").ToolTip = "NUMERO DE LA AUTORIZACION DE PAGO DE INCAPACIDADES"
				.Columns("ValPi").ToolTip = "VALOR TOTAL DE LAS INCAPACIDADES PAGADAS"
				.Columns("AutDlm").ToolTip = "NUMERO DE LA AUTORIZACION DE DESCUENTO DE LAS LICENCIAS DE MATERNIDAD"
				.Columns("ValDlm").ToolTip = "VALOR TOTAL DE LAS LICENCIAS DE MATERNIDAD"
				.Columns("NroPlanSF").ToolTip = "NRO PLANILLA INICIAL OBJETO DEL SALDO A FAVOR"
				.Columns("ValSfCo").ToolTip = "VALOR SALDO A FAVOR POR COTIZACION OBLIGATORIA"
				.Columns("ValSfUa").ToolTip = "VALOR SALDO A FAVOR POR UPC ADICIONAL"
			End With
		Catch ex As Exception
		End Try
	End Sub
	Private Sub PonerToolTipArp()
		Try
			With forma.DgrArp.GridView1
				.Columns("Fondo").Tag = "TblFondosRiesgos"
				.Columns("AutPi").ToolTip = "NUMERO DE LA AUTORIZACION DE PAGO DE INCAPACIDADES"
				.Columns("ValPi").ToolTip = "VALOR TOTAL DE LAS INCAPACIDADES PAGADAS"
				.Columns("VrApoOs").ToolTip = "VALOR APORTES PAGADOS A OTROS SUBSISTEMAS"
				.Columns("NroPlanSF").ToolTip = "NRO PLANILLA INICIAL OBJETO DEL SALDO A FAVOR"
				.Columns("ValSf").ToolTip = "VALOR SALDO A FAVOR"
			End With
		Catch ex As Exception
		End Try
	End Sub

	Private Sub PonerToolTipEmpleados()
		With forma.DgrEmpleados.GridView1
			.Columns("Empleado").Tag = "TblEmpleados"
			.Columns("EPPF").ToolTip = "EXONERACION PAGO PARAFISCALES"
			.Columns("ING").ToolTip = "INGRESO"
			.Columns("RET").ToolTip = "RETIRO"
			.Columns("TDE").ToolTip = "TRASLADO DESDE OTRA EPS"
			.Columns("TAE").ToolTip = "TRASLADO A OTRA EPS"
			.Columns("TDP").ToolTip = "TRASLADO DESDE OTRA ADMINISTRADORA DE PENSION"
			.Columns("TAP").ToolTip = "TRASLADO A OTRA ADMINISTRADORA DE PENSION"
			.Columns("VSP").ToolTip = "VARIACION PERMANENTE DE SALARIO"
			.Columns("VTE").ToolTip = "VARIACION DE TARIFA ESPECIAL"
			.Columns("VST").ToolTip = "VARIACION TRANSITORIA DE SALARIO"
			.Columns("SLN").ToolTip = "SUSPENSIÓN TEMPORAL DE CONTRATO DE TRABAJO Y LICENCIA NO REMUNERADA"
			.Columns("IGE").ToolTip = "INCAPACIDAD GENERAL"
			.Columns("LMA").ToolTip = "LICENCIA DE MATERNIDAD"
			.Columns("VAC-LR").ToolTip = "VACACIONES O LICENCIA REMUNERDA"
			.Columns("AVP").ToolTip = "APORTE VOLUNTARIO"
			.Columns("VCP").ToolTip = "VARIACION DE CENTROS DE TRABAJO"
			.Columns("IRP").ToolTip = "INCAPACIDAD POR ACCIDENTE DE TRABAJO O ENFERMEDAD PROFESIONAL"
			.Columns("CodAFP").ToolTip = "CODIGO DE LA ADMINISTRADORA DE PENSIONES A LA CUAL PERTENECE EL EMPLEADO"
			.Columns("CodAFP").Tag = "TblFondosPension"
			.Columns("CodAFPT").ToolTip = "CODIGO DE LA ADMINISTRADORA DE PENSIONES A LA CUAL SE TRASLADA EL EMPLEADO"
			.Columns("CodAFPT").Tag = "TblFondosPension"
			.Columns("CodEPS").ToolTip = "CODIGO DE LA EPS A LA CUAL PERTENECE EL EMPLEADO"
			.Columns("CodEPS").Tag = "TblFondosSalud"
			.Columns("CodEPST").ToolTip = "CODIGO DE LA EPS A LA CUAL SE TRASLADA EL EMPLEADO"
			.Columns("CodEPST").Tag = "TblFondosSalud"
			.Columns("CodCCF").ToolTip = "CODIGO DE LA CAJA DE COMPENSACION FAMILIAR A LA CUAL PERTENECE EL EMPLEADO"
			.Columns("CodCCF").Tag = "TblFondosCCF"
			.Columns("DiasCotP").ToolTip = "DIAS COTIZADOS PARA PENSION"
			.Columns("DiasCotS").ToolTip = "DIAS COTIZADOS PARA SALUD"
			.Columns("DiasCotRP").ToolTip = "DIAS COTIZADOS PARA RIESGOS PROFESIONALES"
			.Columns("DiasCotCCF").ToolTip = "DIAS COTIZADOS PARA CAJA DE COMPENSACION FAMILIAR"
			.Columns("DiasCotPF").ToolTip = "DIAS COTIZADOS PARA APORTES PARAFISCALES"
			.Columns("Basico").ToolTip = "SALARIO BASICO"
			.Columns("IBCP").ToolTip = "INGRESO BASE DE COTIZACION PARA PENSION"
			.Columns("IBCS").ToolTip = "INGRESO BASE DE COTIZACION PARA SALUD"
			.Columns("IBCRP").ToolTip = "INGRESO BASE DE COTIZACION PARA RIESGOS PROFESIONALES"
			.Columns("IBCPF").ToolTip = "INGRESO BASE DE COTIZACION PARA APORTES PARAFISCALES"
			'.Columns("IBCRef").ToolTip = "INGRESO BASE DE COTIZACION DE REFERENCIA"
			.Columns("ApoVolCotP").ToolTip = "APORTE VOLUNTARIO PENSION COTIZANTE"
			.Columns("ApoVolEmpP").ToolTip = "APORTE VOLUNTARIO APORTANTE"
			.Columns("UpcAdic").ToolTip = "UPC ADICIONAL"
			'.Columns("AU INC EG").ToolTip = "NUMERO DE AUTORIZACION DE INCAPACIDAD GENERAL"
			'.Columns("VR INC EG").ToolTip = "VALOR DE LA INCAPACIDAD DE INCAPACIDAD POR ENFERMEDAD GENERAL"
			'.Columns("AU INC LM").ToolTip = " - NUMERO DE AUTORIZACION DE INCAPACIDAD POR LICENCIA DE MATERNIDAD"
			'.Columns("VR INC LM").ToolTip = "VALOR DE LA INCAPACIDAD POR LICENCIA DE MATERNIDAD"
			'Se agraga los ToolTip faltantes.
			.Columns("TarS").ToolTip = "TARIFA DE APORTES SALUD"
			.Columns("CotS").ToolTip = "VALOR DE APORTES SALUD"
			.Columns("TarRP").ToolTip = "TARIFA DE APORTES A RIESGOS PROFESIONALES"
			.Columns("CotRP").ToolTip = "VALOR DE APORTES A RIESGOS PROFESIONALES"
			.Columns("TarCC").ToolTip = "TARIFA DE APORTES A CC"
			.Columns("CotCC").ToolTip = "VALOR DE APORTES A CC"
			.Columns("TarSena").ToolTip = "TARIFA DE APORTES SENA"
			.Columns("CotSena").ToolTip = "VALOR DE APORTES SENA"
			.Columns("TarIcbf").ToolTip = "TARIFA DE APORTES ICBF"
			.Columns("CotIcbf").ToolTip = "VALOR DE APORTES ICBF"
			.Columns("TarEsap").ToolTip = "TARIFA DE APORTES ESAP"
			.Columns("CotEsap").ToolTip = "VALOR DE APORTES ESAP"
			.Columns("TarMen").ToolTip = "TARIFA DE APORTES MEN"
			.Columns("CotMen").ToolTip = "VALOR DE APORTES MEN"
			.Columns("FecIngreso").ToolTip = "FECHA INGRESO"
			.Columns("FecRetiro").ToolTip = "FECHA RETIRO"
			.Columns("FecIniVSP").ToolTip = "FECHA DE INICIO VSP"
			.Columns("FecIniIGE").ToolTip = "FECHA DE INICIO INCAPACIDAD GENERAL"
			.Columns("FecFinIGE").ToolTip = "FECHA FINAL INCAPACIDAD GENERAL"
			.Columns("FecIniLMA").ToolTip = "FECHA DE INICIO DE LICENCIA DE MATERNIDAD"
			.Columns("FecFinLMA").ToolTip = "FECHA FINAL DE LICENCIA DE MATERNIDAD"
			.Columns("FecIniVAC_LR").ToolTip = "FECHA DE INICIO DE VACACIONES O LICENCIA REMUNERADA"
			.Columns("FecFinVAC_LR").ToolTip = "FECHA FINAL DE VACACIONES O LICENCIA REMUNERADA"
			.Columns("FecIniVCT").ToolTip = "FECHA DE INICIO VARIACION DE CENTROS DE TRABAJO"
			.Columns("FecFinVCT").ToolTip = "FECHA FINAL DE VARIACION DE CENTROS DE TRABAJO"
			.Columns("FecIniIRL").ToolTip = "FECHA DE INICIO INCAPACIDAD POR ACCIDENTE DE TRABAJO O ENFERMEDAD PROFESIONAL"
			.Columns("FecFinIRL").ToolTip = "FECHA FINAL DE INCAPACIDAD POR ACCIDENTE DE TRABAJO O ENFERMEDAD PROFESIONAL"
			.Columns("IBC_Otros").ToolTip = "IBC OTROS"
			.Columns("HoraLab").ToolTip = "HORAS LABORADAS"
		End With

	End Sub
#End Region

#Region "SqlPlu"
	Public Function SqlPlu2(ByVal PCambiaTercero As Boolean, Optional ByVal EscribeRegistro2 As Boolean = False) As String

		Dim Strsql As String

		StrCondicion = Cl_FuncionesBD.GetCondCombo(forma.CboSucursal, "TblEmpleados.StrSucursal")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblCCosto1, "TblEmpleados.StrCCosto")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblSubCCosto, "TblEmpleados.StrSubCCosto")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblEmpleados, "TblEmpleados.StrIdEmpleado")

		Strsql = "SELECT IntEmpresa as Empresa"
		Strsql += ",IntAno as Ano"
		Strsql += ",IntMes as Mes"
		Strsql += ",StrTipoPlanilla as TipoPlanilla"
		Strsql += ",StrEmpleado as Empleado" & vbCrLf
		Strsql += ",IntContrato as Contrato "
		Strsql += ",TblPlu2.IntId as Id "
		Strsql += ",TblPlu2.StrNombre as Nombre "
		Strsql += ",ExoneracionParaf as EPPF"
		Strsql += ",ING"
		Strsql += ",RET"
		Strsql += ",TDE"
		Strsql += ",TAE"
		Strsql += ",TDP"
		Strsql += ",TAP"
		Strsql += ",VSP"
		Strsql += ",VTE"
		Strsql += ",VST"
		Strsql += ",isnull(SLN,'') as SLN"
		Strsql += ",IGE"
		Strsql += ",LMA"
		Strsql += ",VAC as 'VAC-LR'"
		Strsql += ",AVP"
		Strsql += ",VCP"
		Strsql += ",IRP"
		Strsql += ",StrCodAfp as CodAFP"
		Strsql += ",StrCodAfpT as CodAFPT"
		Strsql += ",StrCodEps as CodEPS"
		Strsql += ",StrCodEpsT as CodEPST"
		Strsql += ",StrCodCcf as CodCCF"
		Strsql += ",IntDiasCotP as DiasCotP"
		Strsql += ",IntDiasCotS as DiasCotS"
		Strsql += ",IntDiasCotRP as DiasCotRP"
		Strsql += ",IntDiasCotCCF as DiasCotCCF"
		Strsql += ",IntDiasCotPF as DiasCotPF"
		Strsql += ",IntBasico as Basico"
		Strsql += ",IntIbcP as IBCP"
		Strsql += ",IntIbcS as IBCS"
		Strsql += ",IntIbcRP as IBCRP"
		Strsql += ",IntIbcCCF as IBCCCF"
		Strsql += ",IntIbcPF as IBCPF"
		Strsql += ",IBCOtros as IBC_Otros" & vbCrLf
		Strsql += ",IntTarP as TarP"
		Strsql += ",IntCotP as CotP"
		Strsql += ",IntApoVolCotP as ApoVolCotP"
		Strsql += ",IntApoVolEmpP as ApoVolEmpP"
		Strsql += ",IntApoFspSSol as ApoFspSSol"
		Strsql += ",IntApoFspSSub as ApoFspSSub"
		Strsql += ",IntApoVrNoRet as ApoVrNoRet"
		Strsql += ",IntTarS as TarS"
		Strsql += ",IntCotS as CotS"
		Strsql += ",IntUpcAdic as UpcAdic"
		Strsql += ",StrAutIncEg as AutIncEG"
		Strsql += ",IntVrIncEg as VrIncEG"
		Strsql += ",StrAutIncLm as AutIncLM"
		Strsql += ",IntVrIncLm as VrIncLM"
		Strsql += ",IntTarRP as TarRP"
		Strsql += ",IntCoTRP as CotRP"
		Strsql += ",IntTarCC as TarCC"
		Strsql += ",IntCotCC as CotCC"
		Strsql += ",IntTarSena as TarSena"
		Strsql += ",IntCotSena as CotSena"
		Strsql += ",IntTarIcbf as TarIcbf"
		Strsql += ",IntCotIcbf as CotIcbf"
		Strsql += ",IntTarEsap as TarEsap"
		Strsql += ",IntCotEsap as CotEsap"
		Strsql += ",IntTarMen as TarMen"
		Strsql += ",IntCotMen as CotMen"
		'Valida si la planilla es para Cooperativas y Precooperativas de Trabajo asociado
		If Cl_FuncionesBD.GetEmpresaCampoInteger("IntTipoAportante") <> "5" Then
			Strsql += ",IntCotP + IntApoFspSSol + IntApoFspSSub + IntCotS + IntCotRp + IntCotCC + IntCotIcbf + IntCotSena + IntCotEsap + IntCotMen as Total" & vbCrLf
		Else
			Strsql += ",IntCotP + IntApoFspSSol + IntApoFspSSub + IntCotS + IntCotRp + IntCotCC + IntCotIcbf + IntCotSena + IntCotEsap  as Total" & vbCrLf
		End If
		Strsql += ",Intnovedad as Novedad" & vbCrLf
		Strsql += ",DatFecIngreso as FecIngreso" & vbCrLf
		Strsql += ",DatFecRetiro as FecRetiro" & vbCrLf
		Strsql += ",DatFecIniVSP as FecIniVSP" & vbCrLf
		Strsql += ",DatFecIniSLN as FecIniSLN" & vbCrLf
		Strsql += ",DatFecFinSLN as FecFinSLN" & vbCrLf
		Strsql += ",DatFecIniIGE as FecIniIGE" & vbCrLf
		Strsql += ",DatFecFinIGE as FecFinIGE" & vbCrLf
		Strsql += ",DatFecIniLMA as FecIniLMA" & vbCrLf
		Strsql += ",DatFecFinLMA as FecFinLMA" & vbCrLf
		Strsql += ",DatFecIniVacLr as FecIniVAC_LR" & vbCrLf
		Strsql += ",DatFecFinVacLr as FecFinVAC_LR" & vbCrLf
		Strsql += ",DatFecIniVCT as FecIniVCT" & vbCrLf
		Strsql += ",DatFecFinVCT as FecFinVCT" & vbCrLf
		Strsql += ",DatFecIniIRL as FecIniIRL" & vbCrLf
		Strsql += ",DatFecFinIRL as FecFinIRL" & vbCrLf
		Strsql += ",IntHorasLaboradas as HoraLab" & vbCrLf
		Strsql += ",IntRegPadre as Padre" & vbCrLf
		If EscribeRegistro2 Then
			Strsql += ", TblEmpleados.StrTarifaArp as ClaseRP " & vbCrLf
			Strsql += ", TblEmpleados.IntIndentificacionAlterna as IndentificacionAlterna " & vbCrLf
			Strsql += ", TblEmpleados.StrTipoIDSeguridadSocial as TipoIDSeguridadSocial " & vbCrLf
			Strsql += ", TblEmpleados.StrIdentificacionSeguridadSocial as IdentificacionSeguridadSocial " & vbCrLf
		End If

		Strsql += "FROM TblPlu2" & vbCrLf
		If EscribeRegistro2 Then
			Strsql += "Left join TblEmpleados On  TblPlu2.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		End If
		' 
		Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
		Strsql += "And StrTipoPlanilla = '" & forma.CboTipoPlanilla.Text & "'" & vbCrLf
		'Strsql += "And StrTipoPlanilla = '" & CboTipoPlanilla.Text & "'" & vbCrLf
		'Strsql += "And StrEmpleado = '1020395355'" & vbCrLf
		Strsql += "And StrEmpleado in (Select StrIdEmpleado From TblEmpleados Where StrIdEmpleado <> '0'" & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += ")" & vbCrLf
		Strsql += "Order by  StrEmpleado" & vbCrLf
		Strsql += ",Sln" & vbCrLf
		Return Strsql
	End Function
	Private Function SqlPlu4() As String

		Dim Strsql As String
		Strsql = "SELECT IntEmpresa as Empresa"
		Strsql = Strsql & ",IntAno as Ano"
		Strsql = Strsql & ",IntMes as Mes"
		Strsql = Strsql & ",StrEps as Fondo"
		Strsql = Strsql & ",StrAutPI as AutPi"
		Strsql = Strsql & ",IntValPI as ValPi"
		Strsql = Strsql & ",StrAutDlm as AutDlm"
		Strsql = Strsql & ",IntValDlm as ValDlm"
		Strsql = Strsql & ",StrNroPlanSF as NroPlanSF"
		Strsql = Strsql & ",IntValSfCo as ValSfCo"
		Strsql = Strsql & ",IntValSfUa as ValSfUa"
		Strsql = Strsql & " FROM TblPlu4"
		Strsql = Strsql & " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
		Strsql = Strsql & " And IntAno = " & Cl_VariablesGlobales.AgnoActual
		Strsql = Strsql & " And IntMes = " & Cl_VariablesGlobales.MesActual
		Return Strsql

	End Function
	Private Function SqlPlu5() As String

		Dim Strsql As String
		Strsql = "SELECT IntEmpresa as Empresa"
		Strsql = Strsql & ",IntAno as Ano"
		Strsql = Strsql & ",IntMes as Mes"
		Strsql = Strsql & ",StrArp as Fondo"
		Strsql = Strsql & ",StrAutPI as AutPi"
		Strsql = Strsql & ",IntValPI as ValPi"
		Strsql = Strsql & ",IntVrApoOs as VrApoOs"
		Strsql = Strsql & ",StrNroPlanSF as NroPlanSF"
		Strsql = Strsql & ",IntValSf as ValSf"
		Strsql = Strsql & " FROM TblPlu5"
		Strsql = Strsql & " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
		Strsql = Strsql & " And IntAno = " & Cl_VariablesGlobales.AgnoActual
		Strsql = Strsql & " And IntMes = " & Cl_VariablesGlobales.MesActual
		Return Strsql

	End Function
#End Region
	''' <summary>
	''' Elimina el registro de la planilla unica que el valor del aporte sea cero y no tenga ninguna novedad
	''' </summary>
	''' <remarks></remarks>
	Public Sub EliminaRegistroCero()

		Dim Strsql As String
		Strsql = "DELETE FROM TblPlu2"
		Strsql += " WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
		Strsql += " AND IntAno = " & Cl_VariablesGlobales.AgnoActual
		Strsql += " AND IntMes = " & Cl_VariablesGlobales.MesActual
		Strsql += " AND (IntCotP + IntApoFspSSol + IntApoFspSSub + IntCotS + IntCotRp + IntCotCC + IntCotIcbf + IntCotSena + IntCotEsap + IntCotMen = 0)"
		Strsql += " AND (RET IS NULL)"
		Strsql += " AND (ING IS NULL)"
		Strsql += " AND (SLN IS NULL)"

		Cl_Funciones.EjecutaInstruccion(Strsql, 0)
	End Sub

	''' <summary>
	''' valida que empleados superan el tope de los 25 SMLV, realiza el ajuste y Salario Integral con novedades no salariales
	''' </summary>
	Public Sub ValidacionTopeIBC()
		Dim Strsql As String
		Dim Strsql2 As String
		Dim LECTOR As New DataTable
		Dim j As Integer
		Dim IntTopesalario As Double = Cl_VariablesGlobalesNomina.GintSalarioMinimo * Cl_VariablesGlobalesNomina.NroSalariosTope1
		'se selecionan los empleados que la base supera el tope
		Strsql = "select StrEmpleado" & vbCrLf
		Strsql += " from QryAcumulados" & vbCrLf
		Strsql += " Where IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += " AND IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
		Strsql += "And Intvalor8 > " & IntTopesalario & vbCrLf
		'se recorre el resultado haciendo el update
		LECTOR = cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
		For j = 0 To LECTOR.Rows.Count - 1
			Strsql2 = "update TblPlu2 " & vbCrLf
			Strsql2 += " Set IntIBCS =  (" & IntTopesalario & "/30) * IntDiasCotS " & vbCrLf
			Strsql2 += ",IntIBCP =(" & IntTopesalario & "/30) * IntDiasCotP " & vbCrLf
			Strsql2 += ",IntIBCRP = (" & IntTopesalario & "/30) * IntDiasCotRP " & vbCrLf
			Strsql2 += " WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql2 += " AND IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql2 += " AND IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
			Strsql2 += " AND Strempleado = '" & LECTOR.Rows(j)("StrEmpleado") & "'" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql2, 1)
		Next


		'[734362]Se hace validacion de novedades no salariales y empleados con salario integral
		Strsql = "SELECT TblLiquidacion.StrEmpleado, Sum((TblLiquidacion.intValor) * TblConceptosNom.IntOperacion) AS SumaDeintValor" & vbCrLf
		Strsql += " From TblLiquidacion" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblCalendarioNom ON TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa And TblLiquidacion.IntAno = TblCalendarioNom.IntAno And TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		Strsql += "Where TblCalendarioNom.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And TblCalendarioNom.IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
		Strsql += "And TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
		Strsql += "And TblConceptosNom.IntHaceBase11 = 1" & vbCrLf
		Strsql += "And TblConceptosNom.intFormaLiquida = 5" & vbCrLf
		Strsql += "And TblEmpleados.IntSalarioIntegral = 1" & vbCrLf
		Strsql += "GROUP BY TblLiquidacion.StrEmpleado, TblConceptosNom.intFormaLiquida" & vbCrLf

		Dim LECTOR2 As New DataTable
		LECTOR2 = cmd.SelectSqlDataSet(Strsql, "TB2").Tables("TB2")

		For j = 0 To LECTOR2.Rows.Count - 1
			Dim SalarioLiq As Double
			Dim Ingresos As Double
			Dim Tope40 As Double
			Dim Diferencia As Double
			Dim BaseSalarial As Double
			Dim ValorIbc As Double

			'Se obtiene el salario liquidado para el mes
			Strsql = "SELECT Sum((TblLiquidacion.intValor) * TblConceptosNom.IntOperacion) AS SumaDeintValor" & vbCrLf
			Strsql += " From TblLiquidacion" & vbCrLf
			Strsql += "INNER JOIN TblEmpleados ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "INNER JOIN TblCalendarioNom ON TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa And TblLiquidacion.IntAno = TblCalendarioNom.IntAno And TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
			Strsql += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
			Strsql += "Where TblCalendarioNom.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And TblCalendarioNom.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And TblCalendarioNom.IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
			Strsql += "And TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			Strsql += "And TblConceptosNom.intFormaLiquida = 1" & vbCrLf
			Strsql += "And TblEmpleados.IntSalarioIntegral = 1" & vbCrLf
			Strsql += "AND Strempleado = '" & LECTOR2.Rows(j)("StrEmpleado") & "'" & vbCrLf
			Strsql += "GROUP BY  TblConceptosNom.intFormaLiquida" & vbCrLf

			'Se calcula el 70% correspondiente de las novedades para el nuevo IBC
			SalarioLiq = Cl_VariablesGlobales.RetornaSql(Strsql)
			Ingresos = SalarioLiq + LECTOR2.Rows(j)("SumaDeintValor")
			Tope40 = Ingresos * 0.4
			Diferencia = LECTOR2.Rows(j)("SumaDeintValor") - Tope40
			BaseSalarial = SalarioLiq + Diferencia
			ValorIbc = BaseSalarial * 0.7

			Strsql2 = "update TblPlu2 " & vbCrLf
			Strsql2 += " Set IntIBCS = " & ValorIbc & vbCrLf
			Strsql2 += ",IntIBCP = " & ValorIbc & vbCrLf
			Strsql2 += ",IntIBCRP = " & ValorIbc & vbCrLf
			Strsql2 += " WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql2 += " AND IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql2 += " AND IntMes = " & Cl_VariablesGlobales.MesActual & vbCrLf
			Strsql2 += " AND Strempleado = '" & LECTOR2.Rows(j)("StrEmpleado") & "'" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql2, 1)
		Next


	End Sub
End Class
