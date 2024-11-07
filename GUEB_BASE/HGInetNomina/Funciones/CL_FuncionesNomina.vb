Option Explicit On
Imports System.Linq
Imports ConexionDatosHGInet
'Imports FastReport
'Imports FastReport.Utils
Imports FworkHgi

''' <summary>
''' Funciones de Fast-Report
''' </summary>
''' <remarks></remarks>
Public Class CL_FuncionesNomina

    Public Shared UVT As Double

    Dim FuncionesBd As Cl_FuncionesBD
    Dim FuncionesForms As Cl_FuncionesForms



    Public Sub MostrarEmpresaYPeriodo1()
        Try
            Cl_VariablesGlobales.MesActual = Cl_FuncionesBD.GetCalendarioNomCampoInteger(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntMes")
            FrmPpalNomina.Empresa.EditValue = Cl_Funciones.ConsultarDescripcion("TblEmpresas", Cl_VariablesGlobales.EmpresaActual, "", "")

            FrmPpalNomina.Periodo.EditValue = String.Format("{0} de {1}", Cl_VariablesGlobales.PeriodoActual, Cl_VariablesGlobales.AgnoActual)
            FrmPpalNomina.Periodo.EditValue += " de " & DateAndTime.MonthName(Cl_VariablesGlobales.MesActual)
            'Cl_VariablesGlobales.EstadoPeriodo = Cl_FuncionesBD.GetEstadoAplicacion(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Cl_VariablesGlobales.IdAplicativo)

            If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, True, False) = True Then

                FrmPpalNomina.HuCerrado.Caption = "Cerrar Periodo"
                FrmPpalNomina.OpcPeriodo.ImageIndex = 53
                FrmPpalNomina.OpcPeriodo.LargeImageIndex = 53
                FrmPpalNomina.Periodo.EditValue += " (Abierto)"
            Else
                FrmPpalNomina.HuCerrado.Caption = "Abrir Periodo"
                FrmPpalNomina.OpcPeriodo.ImageIndex = 54
                FrmPpalNomina.OpcPeriodo.LargeImageIndex = 54
                FrmPpalNomina.Periodo.EditValue += " (Cerrado)"

            End If
        Catch ex As Exception

        End Try
    End Sub

    Public Shared Function ActualizaDatosRFP2(ByVal CboEmpleado As HgiComboTabla, ByVal PDatFechaI As Date, ByVal PDatFechaF As Date) As Boolean
        Dim Cmd As New Cl_EjecutarSQL
        Dim Dt As New DataTable
        Dim j As Integer
        Dim Strsql As String
        Dim PstrEmpleado As String
        Dim IntContrato As Integer
        Dim IntAcumulado As Double
        Dim intAOblSalud As Double
        Dim intAOblPension As Double
        Dim intAVolPension As Double
        Dim StrCondicion As String = ""


        Try

            Call Ctrl_GeneralNomina.LeerAcumulados(CboEmpleado, 0, False, 0, 0, PDatFechaI, PDatFechaF, True, 0)

            UVT = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntUVT")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrIdEmpleado") & vbCrLf



            Strsql = "select StrIdEmpleado as Empleado" & vbCrLf
            Strsql += ",IntProcRf as Proced" & vbCrLf
            Strsql += ",IntPromedioRf as PromedioRF" & vbCrLf
            Strsql += "From TblEmpleados " & vbCrLf
            Strsql += "Where intEstado =1" & vbCrLf
            Strsql += "And intProcRf =2" & vbCrLf
            Strsql += StrCondicion

            Dt = Cmd.SelectSql(Strsql)
            For j = 0 To Dt.Rows.Count - 1
                Try


                    PstrEmpleado = Dt.Rows(j).Item("Empleado")
                    IntContrato = Cl_FuncionesBD.GetEmpleadoCampoInteger(PstrEmpleado, "IntContratoActual")

                    IntAcumulado = Cl_FuncionesBD.GetAcumuladoCampoDouble(PstrEmpleado, IntContrato, "IntValor5")


                    intAOblPension = Ctrl_GeneralNomina.GetLiquidacionGrupoRango(PstrEmpleado, PDatFechaI, PDatFechaF, 12, 0)
                    intAVolPension = Ctrl_GeneralNomina.GetLiquidacionGrupoRango(PstrEmpleado, PDatFechaI, PDatFechaF, 13, 0)
                    intAOblSalud = Ctrl_GeneralNomina.GetLiquidacionGrupoRango(PstrEmpleado, PDatFechaI, PDatFechaF, 11, 1)

                    Cl_FuncionesBD.SetEmpleadoCampoDouble(PstrEmpleado, "IntPromedioRf", IntAcumulado)
                    Cl_FuncionesBD.SetEmpleadoCampoDouble(PstrEmpleado, "IntAportePension", intAOblPension)
                    Cl_FuncionesBD.SetEmpleadoCampoDouble(PstrEmpleado, "IntApoVolPension", intAVolPension)
                    Cl_FuncionesBD.SetEmpleadoCampoDouble(PstrEmpleado, "IntAporteSalud", intAOblSalud)




                Catch ex As Exception

                End Try
            Next
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function
    Public Function CalculaPorcentaRFP_2(ByVal CboEmpleado As HgiComboTabla) As Boolean
        Dim Cmd As New Cl_EjecutarSQL
        Dim Dt As New DataTable
        Dim j As Integer
        Dim Strsql As String
        Dim PstrEmpleado As String
        Dim StrCondicion As String = ""


        Try

            UVT = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntUVT")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrEmpleado") & vbCrLf



            Strsql = "select StrIdEmpleado as Empleado" & vbCrLf
            Strsql += ",IntProcRf as Proced" & vbCrLf
            Strsql += ",IntValor5 as Promedio" & vbCrLf
            Strsql += ",IntPromedioRf as PromedioRF" & vbCrLf
            Strsql += "From TblAcumulado " & vbCrLf
            Strsql += "Inner Join TblEmpleados On TblAcumulado.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
            Strsql += "Where intEstado =1" & vbCrLf
            Strsql += "And intContrato =IntContratoActual" & vbCrLf
            Strsql += "And intProcRf =2" & vbCrLf
            Strsql += StrCondicion

            Dt = Cmd.SelectSql(Strsql)
            For j = 0 To Dt.Rows.Count - 1
                Try


                    PstrEmpleado = Dt.Rows(j).Item("Empleado")
                    CalculaRetencionEmpleadoPr2(PstrEmpleado)
                Catch ex As Exception

                End Try
            Next
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function
    Public Sub CalculaRetencionEmpleadoPr2(ByVal PEmpleado As String)


        Dim Pintvalor As Integer
        Dim PIntPorcentaje1 As Double
        Dim PIntPorcentajeUvt As Double
        Dim PIntPorcentajeTotal As Double
        Dim PIntPorcentajeNeto As Double
        Dim PIntUVTSuma As Double
        Dim PIntUVTResta As Double
        Dim PIntUVTNeto As Double
        Dim IngNetos As Double
        Dim IngGrabados1 As Double
        Dim IngGraMes As Double
        Dim PIntExcento As Double
        Dim OtrasDed As Double
        Dim SalarioLiq As Double
        Dim PIntSPrepEd As Double
        Dim PIntSalUVT As Double
        Dim PintAOblPension As Double
        Dim PintAOblSalud As Double
        Dim PintAVolPenSionAho As Double
        Dim PintAVolPenAhoCb As Object
        Dim PintAVolPenAhoSb As Object
        Dim PintPagos As Double
        Dim PbytProcRF As Byte
        Dim IntContrato As Integer
        Try





            If PEmpleado = "71623921" Then
                PEmpleado = PEmpleado
            End If
            PbytProcRF = Cl_FuncionesBD.GetEmpleadoCampoByte(PEmpleado, "IntProcRf")
            If PbytProcRF = 1 Then


                'PintPagos = Cl_FuncionesBD.GetEmpleadoCampoInteger(PEmpleado, "IntValor5")
                IntContrato = Cl_FuncionesBD.GetEmpleadoCampoInteger(PEmpleado, "IntContratoActual")
                PintPagos = Cl_FuncionesBD.GetAcumuladoCampoDouble(PEmpleado, IntContrato, "IntValor5")

                PintAOblPension = Ctrl_GeneralNomina.GetLiquidacionGrupoMes(PEmpleado, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobalesNomina.gIntMes, 12)
                PintAOblSalud = Ctrl_GeneralNomina.GetLiquidacionGrupoMes(PEmpleado, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobalesNomina.gIntMes, 11)
            Else
                PintPagos = Cl_FuncionesBD.GetEmpleadoCampoInteger(PEmpleado, "IntPromedioRf")
                PintAOblPension = Cl_FuncionesBD.GetEmpleadoCampoDouble(PEmpleado, "IntAportePension")
                PintAOblSalud = Cl_FuncionesBD.GetEmpleadoCampoDouble(PEmpleado, "IntAporteSalud")
            End If

            PintAVolPenSionAho = Cl_FuncionesBD.GetEmpleadoCampoDouble(PEmpleado, "IntApoVolPension")
            If (PintAVolPenSionAho + PintAOblPension) > PintPagos * 0.3 Then
                PintAVolPenAhoSb = (PintAVolPenSionAho + PintAOblPension) - (PintPagos * 0.3)

            Else
                PintAVolPenAhoSb = 0
            End If
            PintAVolPenAhoCb = PintAVolPenSionAho - PintAVolPenAhoSb
            PIntSPrepEd = Cl_FuncionesBD.GetEmpleadoCampoDouble(PEmpleado, "IntMedPrepEdu")
            IngNetos = PintPagos - PintAOblPension - PintAVolPenAhoCb
            PIntExcento = IngNetos * 0.25
            If PIntExcento > (240 * 12 * UVT) Then
                PIntExcento = (240 * 12 * UVT)
            End If
            OtrasDed = PIntSPrepEd + PintAOblSalud
            IngGrabados1 = IngNetos - PIntExcento
            IngGraMes = IngGrabados1 / 13
            SalarioLiq = IngGraMes - OtrasDed
            PIntSalUVT = SalarioLiq / UVT

            PIntPorcentaje1 = Ctrl_GeneralNomina.RetencionFtePorcentaje(PIntSalUVT)
            PIntUVTSuma = Ctrl_GeneralNomina.RetencionFteUVTSuma(PIntSalUVT)
            PIntUVTResta = Ctrl_GeneralNomina.RetencionFteUVTResta(PIntSalUVT)
            PIntUVTNeto = PIntSalUVT - PIntUVTResta

            PIntPorcentajeUvt = (PIntPorcentaje1 * PIntUVTNeto)
            PIntPorcentajeTotal = PIntPorcentajeUvt + PIntUVTSuma

            If PIntSalUVT <> 0 Then
                PIntPorcentajeNeto = PIntPorcentajeTotal / PIntSalUVT
            Else
                PIntPorcentajeNeto = 0
            End If




            'Pintvalor = (PIntSalUVT - PIntUVTResta1) * GIntUVT * (PIntPorcentaje) + PIntUVTSuma1 * GIntUVT

            Pintvalor = (PIntUVTNeto * UVT * PIntPorcentajeNeto)
            Pintvalor = Cl_FuncionesValores.RedondearABase(Pintvalor, 1000, 0)
            'Muestra = True
            If Cl_FuncionesBD.GetEmpleadoCampoByte(PEmpleado, "IntAuditaRf") = 1 Then
                Dim StrMsg As String
                StrMsg = "Empleado:  " & PEmpleado & " " & Cl_FuncionesBD.GetEmpleadoCampoString(PEmpleado, "StrNombre") & vbCrLf
                StrMsg += "Ingresos:  " & Format(PintPagos, "#,##0") & vbCrLf
                StrMsg += "Aportes Obligatorios Salud:  " & Format(PintAOblSalud, "#,##0") & vbCrLf
                StrMsg += "Aportes Obligatorios Pension:  " & Format(PintAOblPension, "#,##0") & vbCrLf
                StrMsg += "Ingreso Neto:  " & Format(IngNetos, "#,##0") & vbCrLf
                StrMsg += "Aportes Voluntarios Pension:  " & Format(PintAVolPenAhoCb, "#,##0") & vbCrLf
                StrMsg += "Med Prep. Ed. Viv.:  " & Format(PIntSPrepEd, "#,##0") & vbCrLf
                StrMsg += "Excento.:  " & Format(PIntExcento, "#,##0") & vbCrLf
                StrMsg += "Ingreso Grabado:  " & Format(IngGrabados1, "#,##0") & vbCrLf
                StrMsg += "Ingreso Mes:  " & Format(IngGraMes, "#,##0") & vbCrLf
                StrMsg += "Otras Ded:  " & Format(OtrasDed, "#,##0") & vbCrLf
                StrMsg += "Salario Liq:  " & Format(SalarioLiq, "#,##0") & vbCrLf
                StrMsg += "Salario Liquido en UVT:  " & Format(PIntSalUVT, "#,###.00") & vbCrLf
                StrMsg += "Descuento En UVT:  " & Format(PIntUVTResta, "#,###.00") & vbCrLf
                StrMsg += "Base En UVT:  " & Format(PIntUVTNeto, "#,###.00") & vbCrLf
                StrMsg += "Porcentaje:  " & Format(PIntPorcentaje1, "0.00%") & vbCrLf
                StrMsg += "Ret En UVT:  " & Format(PIntPorcentajeUvt, "0.00") & vbCrLf
                StrMsg += "Adición En UVT:  " & Format(PIntUVTSuma, "#,###.00") & vbCrLf
                StrMsg += "Ret Total En UVT:  " & Format(PIntPorcentajeTotal, "0.00") & vbCrLf
                StrMsg += "Porcentaje Apl:  " & Format(PIntPorcentajeNeto, "0.00%") & vbCrLf
                StrMsg += "Valor:  " & Format(Pintvalor, "#,##0") & vbCrLf

                Cl_FuncionesForms.MensajeSatisfactorio(StrMsg)




            End If

            Dim Strsql As String
            Strsql = "update TblEmpleados" & vbCrLf
            Strsql += "Set IntPorcentajeRfP2=" & PIntPorcentajeNeto & vbCrLf
            Strsql += "Where  StrIdEmpleado ='" & PEmpleado & "'" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)


        Catch ex As Exception

        End Try
    End Sub
	''' <summary>
	''' genera los consolidados para prestaciones
	''' </summary>
	''' <param name="PFecha">fecha de corte</param>
	''' <param name="Externo">Indica si el aplicativo es diferente a forms</param>
	''' <param name="ProcesoNominae">Indica si se esta incocando el porceso dede nominaE para el envio </param>
	Public Shared Sub GeneraConsolidadoPrestaciones(PFecha As Date, Optional ByVal Externo As Boolean = False, Optional ByVal ProcesoNominae As Boolean = vbFalse, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim StrSql As String
		Dim Factor As Double
		Dim dias As Integer
		Dim FechaI As Date
		Dim FechaF As Date
		Dim Cmd As New Cl_EjecutarSQL(obj_variables_globales)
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
			'Cmd.CerrarConexionSQL()
			'Cmd = New Cl_EjecutarSQL(obj_variables_globales)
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

		Factor = 360 / 15
		FechaI = Cl_FuncionesFecha.Ano4(PFecha) & "-01-01"
		FechaF = PFecha
		'Regimen = Cl_FuncionesBD.GetEmpleadoCampoByte(PStrEmpleado, "IntRegimen")
		'IntDiasVac = Cl_FuncionesBD.GetRegimenLabCampoByte(Regimen, "IntDiasVacaciones")

		Dim TblEmpleado As New HgiComboTabla
		TblEmpleado.TxtClave.Text = "*"



		If Externo = False Then

			Ctrl_GeneralNomina.LeerAcumulados(TblEmpleado, 0, False, 0, 0, FechaI, FechaF, True, 1, obj_variables_globales)
			'Salario3Meses(Cl_VariablesGlobales.AgnoActual)
			'liquidacionCesantias(TblSucursal, TblCCosto, TblSubCCosto, TblEmpleado)

			Cl_FuncionesBD.QryVacacionesPendientes(PFecha, obj_variables_globales)

			StrSql = "Delete" & vbCrLf
			StrSql += "From TblPrestaciones" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)


			StrSql = "Insert into TblPrestaciones(StrEmpleado)" & vbCrLf
			StrSql += "Select StrEmpleado" & vbCrLf
			StrSql += "From  TblEmpleadosContratos" & vbCrLf
			StrSql += "Inner Join  TblEmpleados on TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado and TblEmpleadosContratos.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			'712348 - Se agrega validacion que sea un regimen valido
			StrSql += "Inner Join TblRegimenLab on TblEmpleados.IntRegimen = TblRegimenLab.IntIdRegimen" & vbCrLf
			StrSql += "Where (TblEmpleadosContratos.IntEstado = 1" & vbCrLf
			StrSql += "or TblEmpleadosContratos.DatFecRetiro > '" & PFecha & "')" & vbCrLf
			StrSql += "And TblEmpleadosContratos.DatFecIngreso <= '" & PFecha & "'" & vbCrLf
			StrSql += "And TblEmpleados.IntEmpresaE = " & EmpresaActual & vbCrLf
			StrSql += "And (TblRegimenLab.IntCesantias = 1" & vbCrLf
			StrSql += "Or TblRegimenLab.IntPrimaServicios = 1" & vbCrLf
			StrSql += "Or TblRegimenLab.IntVacaciones = 1)" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)

			StrSql = "update TblPrestaciones" & vbCrLf
			StrSql += "Set IntCesantiasDiasBase = intdiaslab" & vbCrLf
			StrSql += ",IntCesantiasDias = intdiasPag" & vbCrLf
			StrSql += ",IntCesantiasValor = intValor" & vbCrLf
			StrSql += ",IntCesantiasIntereses = intIntereses" & vbCrLf
			StrSql += "From TblPrestaciones" & vbCrLf
			StrSql += "inner join tblcesantiasAno on TblPrestaciones.StrEmpleado = TblCesantiasAno.StrEmpleado" & vbCrLf
			StrSql += "Where tblcesantiasAno.intano = " & Cl_FuncionesFecha.Ano4(PFecha)
			StrSql += "And  tblcesantiasAno.intEmpresa = " & EmpresaActual
			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)

		End If



		'se seleccionan todos los empleados activos con la fecha de ingreso
		StrSql = "Select StrIdEmpleado, IntContrato, DatFecIngreso" & vbCrLf
		StrSql += " From TblEmpleados" & vbCrLf
		StrSql += " Inner Join TblEmpleadosContratos on TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
		StrSql += " and TblEmpleadosContratos.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
		StrSql += " Inner Join TblRegimenLab on TblEmpleados.IntRegimen = TblRegimenLab.IntIdRegimen " & vbCrLf
		StrSql += " where (TblEmpleadosContratos.IntEstado = 1" & vbCrLf
		StrSql += "or TblEmpleadosContratos.DatFecRetiro > '" & PFecha.ToString(LibreriaGlobalHGInet.Funciones.Fecha.formato_fecha_hginet) & "') " & vbCrLf
		'se valida si  el proceso es desde el envio de nomina para que tenga en cuenta los dias del regimen
		If ProcesoNominae = False Then
			'712348 - Se agrega validacion que sea un regimen valido
			StrSql += "And (TblRegimenLab.IntCesantias = 1" & vbCrLf
			StrSql += "Or TblRegimenLab.IntPrimaServicios = 1" & vbCrLf
			StrSql += "Or (TblRegimenLab.IntVacaciones = 1" & vbCrLf
			StrSql += " And Tblregimenlab.IntDiasVacaciones > 0)) " & vbCrLf
		End If


		Dt = Cmd.SelectSql(StrSql, obj_variables_globales)
		'Se calculan los dias de vacaciones para cada uno de los empelados con la misma funcion de la liquidacion definitiva
		For j = 0 To Dt.Rows.Count - 1
			Try
				'If Dt.Rows(j).Item("StrIdEmpleado") = "15482733" Then
				'    Stop
				'End If

				'Se hace Try ya que esto genera error en happgi
				Try
					'741202 - Se pone actualizaar las vacaciones para que haga un buen calculo de los dias en el informe
					Ctrl_GeneralNomina.ActualizaVacaciones(Dt.Rows(j).Item("StrIdEmpleado"), obj_variables_globales)
				Catch ex As Exception

				End Try


				If ProcesoNominae = True Then
					Try
						dias = Cl_FuncionesFecha.DiasEntreFechasMes(Dt.Rows(j).Item("DatFecIngreso"), PFecha, 1)
					Catch ex As Exception
						'Cl_FuncionesForms.MensajeCritico("Validar la fecha  de ingreso del empleado " & Dt.Rows(j).Item("StrIdEmpleado"))
						Throw New ApplicationException("Validar la fecha  de ingreso del empleado " & Dt.Rows(j).Item("StrIdEmpleado"))
					End Try

				Else
					dias = Cl_FuncionesFecha.DiasEntreFechasMes(Dt.Rows(j).Item("DatFecIngreso"), PFecha, 1) - (Cl_FuncionesBD.GetVacacionesDiasDisFrutados(Dt.Rows(j).Item("StrIdEmpleado"), Dt.Rows(j).Item("IntContrato"), obj_variables_globales) * 360 / 15)
				End If

				If dias > 0 Then
					StrSql = "update TblEmpleadosContratos" & vbCrLf
					StrSql += "Set IntDiasLaborados =" & dias & vbCrLf
					StrSql += "where Intcontrato = " & Dt.Rows(j).Item("IntContrato") & vbCrLf
					StrSql += "And StrEmpleado = '" & Dt.Rows(j).Item("StrIdEmpleado") & "'" & vbCrLf
					Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)
				End If

			Catch ex As Exception
				'Cl_FuncionesForms.MensajeCritico(ex.Message)
				Throw New ApplicationException(ex.Message, ex.InnerException)
			End Try
		Next

		If Externo = False Then

			'se actualiza la tabla de prestaciones con los dias calculados
			StrSql = "update TblPrestaciones" & vbCrLf
			StrSql += "set IntVacacionesDiasBase = TblEmpleadosContratos.IntDiasLaborados" & vbCrLf
			StrSql += "From TblPrestaciones" & vbCrLf
			StrSql += "inner join TblEmpleados on TblPrestaciones.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			StrSql += "Inner Join TblEmpleadosContratos on TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado and TblEmpleadosContratos.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)

			'se actualzia la tabla segun los dias a los que tiene derecho de vacaciones
			StrSql = "update TblPrestaciones" & vbCrLf
			StrSql += "set IntVacacionesDias = IntVacacionesDiasBase  / " & Factor & vbCrLf
			StrSql += "From TblPrestaciones" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)
			'se calcula el valor de vacaciones
			StrSql = "update TblPrestaciones" & vbCrLf
			If Cl_FuncionesBD.GetEmpresaCampoByte("IntVacPromBasico", obj_variables_globales) Then
				StrSql += "set IntVacacionesValor = IntVacacionesDias  * ((TblEmpleadosContratos.IntSalarioActual + TblAcumulado.IntValor3) / 30)" & vbCrLf

			Else
				StrSql += "set IntVacacionesValor = IntVacacionesDias  * (TblAcumulado.IntValor3 / 30)" & vbCrLf
			End If

			StrSql += "From TblPrestaciones" & vbCrLf
			StrSql += "inner join TblEmpleados on TblPrestaciones.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			StrSql += "Inner Join TblEmpleadosContratos on TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado and TblEmpleadosContratos.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			StrSql += "Inner Join TblAcumulado On TblAcumulado.StrEmpleado = TblEmpleados.strIdEmpleado And TblAcumulado.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf


			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)

		End If



	End Sub
	Public Sub New(PForma As Form)
		FuncionesBd = New Cl_FuncionesBD(PForma)
		FuncionesForms = New Cl_FuncionesForms(PForma)

	End Sub
	''' <summary>
	''' Realiza la actualizacion de datos de salud para el procedimento 1
	''' </summary>
	''' <param name="CboEmpleado">empleado(s)</param>
	''' <returns>acccion correcta o incorrecta</returns>
	''' <remarks></remarks>
	Public Shared Function ActualizaDatosRFP1(ByVal CboEmpleado As HgiComboTabla) As Boolean
		Dim Cmd As New Cl_EjecutarSQL
		Dim Dt As New DataTable
		Dim j As Integer
		Dim Strsql As String
		Dim PstrEmpleado As String
		Dim IntContrato As Integer
		Dim IntAcumulado As Double
		Dim intAOblSalud As Double
		Dim StrCondicion As String = ""
		Dim PDatFechaI As Date = Cl_VariablesGlobales.AgnoActual - 1 & "-01-01"
		Dim PDatFechaF As Date = Cl_VariablesGlobales.AgnoActual - 1 & "-12-30"

		Try

			Call Ctrl_GeneralNomina.LeerAcumulados(CboEmpleado, 0, False, 0, 0, PDatFechaI, PDatFechaF, True, 0)

			UVT = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntUVT")
			StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrIdEmpleado") & vbCrLf

			Strsql = "select StrIdEmpleado as Empleado" & vbCrLf
			Strsql += ",IntProcRf as Proced" & vbCrLf
			Strsql += ",IntPromedioRf as PromedioRF" & vbCrLf
			Strsql += "From TblEmpleados " & vbCrLf
			Strsql += "Where intEstado =1" & vbCrLf
			Strsql += "And intProcRf =1" & vbCrLf
			Strsql += StrCondicion

			Dt = Cmd.SelectSql(Strsql)
			For j = 0 To Dt.Rows.Count - 1
				Try


					PstrEmpleado = Dt.Rows(j).Item("Empleado")
					IntContrato = Cl_FuncionesBD.GetEmpleadoCampoInteger(PstrEmpleado, "IntContratoActual")
					IntAcumulado = Cl_FuncionesBD.GetAcumuladoCampoDouble(PstrEmpleado, IntContrato, "IntValor5")

					intAOblSalud = Ctrl_GeneralNomina.GetLiquidacionGrupoRango(PstrEmpleado, PDatFechaI, PDatFechaF, 11, 1)

					Cl_FuncionesBD.SetEmpleadoCampoDouble(PstrEmpleado, "IntPromedioRf", IntAcumulado)
					Cl_FuncionesBD.SetEmpleadoCampoDouble(PstrEmpleado, "IntAporteSalud", intAOblSalud)
				Catch ex As Exception

				End Try
			Next
			Return True
		Catch ex As Exception
			Return False
		End Try

	End Function

	Public Shared Sub GeneraPrestacionesNominaE(PFecha As Date, ByRef CboEmpleado As HgiComboTabla, Optional ByVal Externo As Boolean = False, Optional ByVal ProcesoNominae As Boolean = vbFalse, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim StrSql As String
		Dim Factor As Double
		Dim dias As Integer
		Dim FechaI As Date
		Dim FechaF As Date
		Dim Cmd As New Cl_EjecutarSQL(obj_variables_globales)
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim PeriodosAno1 As Short = Cl_VariablesGlobales.PeriodosAno1
		Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
		Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
		Dim GIntDiasCalendario As Short = Cl_VariablesGlobalesNomina.GIntDiasCalendario
		Dim MesActual As Integer = Cl_VariablesGlobales.MesActual
		Try

			If Not IsNothing(obj_variables_globales) Then
				'Cmd.CerrarConexionSQL()
				'Cmd = New Cl_EjecutarSQL(obj_variables_globales)
				EmpresaActual = obj_variables_globales.EmpresaActual
				AgnoActual = obj_variables_globales.AgnoActual
				MesActual = obj_variables_globales.MesActual
				PeriodoActual = obj_variables_globales.PeriodoActual
				IdAplicativo = obj_variables_globales.IdAplicativo
				PeriodosAno1 = obj_variables_globales.PeriodosAno1
				FechaInicial = obj_variables_globales.FechaInicial
				FechaFinal = obj_variables_globales.FechaFinal
				GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
			End If



			'Dim Valor_cesantias As Double
			'Dim intereses_cesantias As Double
			'Dim empleado As String = Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrEmpleado", obj_variables_globales)
			'Dim MintBasico As Double
			'Dim PintBaseCes As Double
			'Dim MintAuxTTe As Double = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntSubTransporte")
			'Dim PIntDiasLab As Integer
			'Dim PintBaseVac As Double
			'Dim MintPromedioVac As Integer
			'Dim Valor_Vacaciones As Double
			'Dim MintDiasVac As Integer
			'Dim PintBasePri As Double
			'Dim Valor_Prima As Double

			''TransaccionG = New ConexionDatosHGInet.TblTransacciones
			''Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", StrTransaccion)
			''TransaccionG = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

			FechaI = Cl_FuncionesFecha.Ano4(PFecha) & "-" & Cl_FuncionesFecha.Mes2(PFecha) & "-01"
			FechaF = Cl_FuncionesFecha.UltimaFechaMes(MesActual, False)

			'se valida si la fecha final termina en 31 para que quede en 30
			If FechaF.Day = 31 Then
				FechaF = Cl_FuncionesFecha.SumaFecha(FechaF, DateInterval.Day, -1)
			End If

			'Dim EmpleadoG As TblEmpleados = New TblEmpleados
			'Dim empleadodt As DataTable = Cl_FuncionesBD.GetTabla("TblEmpleados", empleado)
			'EmpleadoG = empleadodt.DataTableToList(Of TblEmpleados)().FirstOrDefault()

			'Dim EmpleadoContG As TblEmpleadosContratos = New TblEmpleadosContratos
			'Dim empleado_cont As DataTable = Cl_FuncionesBD.GetTabla("TblEmpleadosContratos", empleado, EmpleadoG.IntContratoActual)
			'EmpleadoContG = empleado_cont.DataTableToList(Of TblEmpleadosContratos)().FirstOrDefault()

			'MintBasico = EmpleadoContG.IntSalarioActual
			''MintBasicoAnt = Cl_FuncionesBD.GetSalarioEmpleado(empleado, Cl_VariablesGlobales.AgnoActual - 1, Cl_FuncionesBD.GetEmpresaCampoInteger("IntPeriodosNom"))
			'If EmpleadoG.IntPagaTransporte = 1 Then  'Cl_FuncionesBD.GetEmpleadoCampoByte(empleado, "IntPagaTransporte") = 1 Then
			'	If MintBasico > (Cl_VariablesGlobalesNomina.GintSalarioMinimo * 2) Then
			'		PintBaseCes = MintBasico
			'	Else
			'		PintBaseCes = MintBasico + MintAuxTTe
			'	End If
			'Else
			'	PintBaseCes = MintBasico
			'End If

			'' se consultan los dias generales  de sln del empleado
			'Dim MintDiasSLN = Cl_FuncionesBD.GetDiasSlNEmpleado(empleado, EmpleadoG.IntContratoActual, FechaI.Date, FechaF, 0)

			'PIntDiasLab = Cl_FuncionesFecha.DiasEntreFechasMes(FechaI.Date, FechaF, 1) - MintDiasSLN


			'Valor_cesantias = (PintBaseCes / 30) * (PIntDiasLab / 360) * Cl_FuncionesBD.GetRegimenLabCampoInteger(EmpleadoG.IntRegimen, "IntDiasCesantias")
			''TxtCesantias.EditValue = TxtCesantias.EditValue - TxtAnticipoCes.EditValue
			''StrCesantias = "= " & Format(PintBaseCes, "#,###") & " / 30 * (" & PIntDiasCes & " / 360) * " & Cl_FuncionesBD.GetRegimenLabCampoInteger(Cl_FuncionesBD.GetEmpleadoCampoString(TblEmpleado.TxtClave.Text, "IntRegimen"), "IntDiasCesantias")


			'intereses_cesantias = Valor_cesantias * 0.12 * (PIntDiasLab / 360)

			'Ctrl_GeneralNomina.LeerAcumuladosLiquidacion(CboEmpleado, EmpleadoG.IntContratoActual, False, 0, 1, FechaI, FechaF, True, 1)

			'If Cl_FuncionesBD.GetEmpresaCampoByte("IntVacPromBasico") Then
			'	MintPromedioVac = EmpleadoContG.IntSalarioActual + Cl_FuncionesBD.GetAcumuladoCampoDouble(empleado, EmpleadoG.IntContratoActual, "IntValor6")
			'Else
			'	MintPromedioVac = Cl_FuncionesBD.GetAcumuladoCampoDouble(empleado, EmpleadoG.IntContratoActual, "IntValor6")
			'End If

			'If EmpleadoG.StrTipoSalario = "F" Then
			'	PintBaseVac = MintBasico
			'Else
			'	PintBaseVac = MintPromedioVac

			'End If
			'If EmpleadoContG.StrTipoCotizante = 12 Or EmpleadoContG.StrTipoCotizante = 19 Then
			'	PintBaseVac = 0
			'End If

			'MintDiasVac = Cl_FuncionesFecha.DiasEntreFechasMes(FechaI.Date, FechaF, 1) - (Cl_FuncionesBD.GetVacacionesDiasDisFrutados(empleado, EmpleadoG.IntContratoActual) * 360 / 15) - MintDiasSLN
			'If MintDiasVac < 0 Then
			'	MintDiasVac = 0
			'End If

			'Valor_Vacaciones = PintBaseVac / 2 * MintDiasVac / 360
			''StrVacaciones = "= (" & Format(PintBaseVac, "#,###") & " / 2) * (" & TxtDiasVacaciones.Text & " / 360)"

			'PintBasePri = Cl_FuncionesBD.GetAcumuladoCampoDouble(empleado, EmpleadoG.IntContratoActual, "IntValor2")

			'If Cl_FuncionesBD.GetEmpresaCampoByte("IntPrimaAuxTte") Then
			'             PintBasePri = PintBasePri + MintAuxTTe
			'         End If

			'If Cl_FuncionesBD.GetRegimenLabCampoByte(Cl_FuncionesBD.GetEmpleadoCampoString(empleado, "IntRegimen"), "IntPrimaServicios") = 0 Then
			'	PintBasePri = 0
			'End If
			'If EmpleadoContG.StrTipoCotizante = 12 Or EmpleadoContG.StrTipoCotizante = 19 Then
			'	PintBasePri = 0
			'End If

			''= Cl_FuncionesFecha.Intervalo(Cl_VariablesGlobales.FechaInicial, 6)
			''Dim DiasSLNSem As Integer = 0

			''MintDiasSem = Cl_FuncionesFecha.DiasEntreFechasMes(PFechaSem, PFecha, 1)
			''If MintDiasSem > 180 Then
			''	MintDiasSem = MintDiasSem - 180
			''End If
			'''se valida si tiene el parametro activo para restar los dias de sln del empleado
			''If BolCalDiasSLN Then
			''	DiasSLNSem = Cl_FuncionesBD.GetDiasSlNEmpleado(TblEmpleado.TxtClave.Text, TxtContrato.Text, DatFechaIngreso.DateTime.Date, DatFecRetiro.DateTime.Date, tipo)
			''End If

			''DiasSem = MintDiasSem - DiasSLNSem

			'Valor_Prima = (PintBasePri / 2) * (PIntDiasLab / 180)
			''StrPrima = "= (" & Format(PintBasePri, "#,###") & " / 2) * (" & TxtDiasSem.Text & " / 180)"

















			Dim Dt As New DataTable
			Dim j As Integer

			Factor = 360 / 15

			'Dim TblEmpleado As New HgiComboTabla
			'TblEmpleado.TxtClave.Text = "*"



			Ctrl_GeneralNomina.LeerAcumulados(CboEmpleado, 0, False, 0, 0, FechaI, FechaF, True, 1, obj_variables_globales)
			'Salario3Meses(Cl_VariablesGlobales.AgnoActual)
			'liquidacionCesantias(TblSucursal, TblCCosto, TblSubCCosto, TblEmpleado)

			Dim forma As FrmPCesantias = New FrmPCesantias
			forma.DatFechaAI.EditValue = FechaI
			forma.DatFechaAF.EditValue = FechaF 'Cl_VariablesGlobales.AgnoActual & "-12-30"
			forma.DatFechaCorte.EditValue = FechaF 'Cl_VariablesGlobales.AgnoActual & "-12-30"
			forma.TblEmpleado = CboEmpleado
			forma.TblSucursal.TxtClave.Text = "*"
			forma.TblCCosto.TxtClave.Text = "*"
			forma.TblSubCCosto.TxtClave.Text = "*"
			forma.Liquidar(False)

			Dim forma_prima As FrmPPrima = New FrmPPrima
			forma_prima.Semestre = Cl_FuncionesFecha.Intervalo(Cl_VariablesGlobales.FechaInicial, 6)

			forma_prima.DatFechaPI.EditValue = FechaI 'Cl_VariablesGlobales.AgnoActual & "-01-01"
			forma_prima.DatFechaPF.EditValue = FechaF 'Cl_VariablesGlobales.AgnoActual & "-06-30"

			'If forma_prima.Semestre = 1 Then
			'	forma_prima.DatFechaPI.EditValue = FechaI 'Cl_VariablesGlobales.AgnoActual & "-01-01"
			'	forma_prima.DatFechaPF.EditValue = FechaF 'Cl_VariablesGlobales.AgnoActual & "-06-30"

			'Else
			'	forma_prima.DatFechaPI.EditValue = Cl_VariablesGlobales.AgnoActual & "-07-01"
			'	forma_prima.DatFechaPF.EditValue = Cl_VariablesGlobales.AgnoActual & "-12-30"

			'End If

			forma_prima.DatFechaAI.EditValue = forma_prima.DatFechaPI.EditValue
			forma_prima.DatFechaAF.EditValue = forma_prima.DatFechaPF.EditValue
			forma_prima.TblEmpleado = CboEmpleado
			forma_prima.TblSucursal.TxtClave.Text = "*"
			forma_prima.TblCCosto.TxtClave.Text = "*"
			forma_prima.TblSubCCosto.TxtClave.Text = "*"
			forma_prima.Documento = CInt(String.Format("{0}{1}", AgnoActual, Cl_VariablesGlobalesNomina.gIntMes))
			forma_prima.PrestacionesNominaE = True
			forma_prima.Liquidar(False, obj_variables_globales)

			Cl_FuncionesBD.QryVacacionesPendientes(FechaF, obj_variables_globales)

			StrSql = "Delete" & vbCrLf
			StrSql += "From TblPrestaciones" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)


			StrSql = "Insert into TblPrestaciones(StrEmpleado)" & vbCrLf
			StrSql += "Select StrEmpleado" & vbCrLf
			StrSql += "From  TblEmpleadosContratos" & vbCrLf
			StrSql += "Inner Join  TblEmpleados on TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado and TblEmpleadosContratos.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			'712348 - Se agrega validacion que sea un regimen valido
			StrSql += "Inner Join TblRegimenLab on TblEmpleados.IntRegimen = TblRegimenLab.IntIdRegimen" & vbCrLf
			StrSql += "Where (TblEmpleadosContratos.IntEstado = 1" & vbCrLf
			StrSql += "or TblEmpleadosContratos.DatFecRetiro > '" & FechaF & "')" & vbCrLf
			StrSql += "And TblEmpleadosContratos.DatFecIngreso <= '" & FechaF & "'" & vbCrLf
			StrSql += "And TblEmpleados.IntEmpresaE = " & EmpresaActual & vbCrLf
			StrSql += "And (TblRegimenLab.IntCesantias = 1" & vbCrLf
			StrSql += "Or TblRegimenLab.IntPrimaServicios = 1" & vbCrLf
			StrSql += "Or TblRegimenLab.IntVacaciones = 1)" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)

			StrSql = "update TblPrestaciones" & vbCrLf
			StrSql += "Set IntCesantiasDiasBase = intdiaslab" & vbCrLf
			StrSql += ",IntCesantiasDias = intdiasPag" & vbCrLf
			StrSql += ",IntCesantiasValor = intValor" & vbCrLf
			'732126 - Se cambia el calculo de los interes por el resultado del 12% de las cesantias del mes
			Dim Tasa_Cesantia As Double
			Try
				Tasa_Cesantia = CDbl(forma.TxtTasa.EditValue)
			Catch ex As Exception
				Tasa_Cesantia = 0.12
			End Try
			'StrSql += ",IntCesantiasIntereses = intIntereses" & vbCrLf
			StrSql += ",IntCesantiasIntereses = intValor * " & Tasa_Cesantia & vbCrLf
			StrSql += "From TblPrestaciones" & vbCrLf
			StrSql += "inner join tblcesantiasAno on TblPrestaciones.StrEmpleado = TblCesantiasAno.StrEmpleado" & vbCrLf
			StrSql += "Inner Join  TblEmpleados on TblPrestaciones.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			StrSql += "Inner Join TblRegimenLab on TblEmpleados.IntRegimen = TblRegimenLab.IntIdRegimen" & vbCrLf
			StrSql += "Where tblcesantiasAno.intano = " & Cl_FuncionesFecha.Ano4(FechaF)
			StrSql += " And tblcesantiasAno.intEmpresa = " & EmpresaActual & vbCrLf
			StrSql += "And TblEmpleados.IntRegimen in (Select IntIdRegimen From TblRegimenLab" & vbCrLf
			StrSql += "Where IntCesantias = 1 And IntDiasCesantias > 0)" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)

			'se seleccionan todos los empleados activos con la fecha de ingreso
			StrSql = "Select StrIdEmpleado, IntContrato, DatFecIngreso" & vbCrLf
			StrSql += " From TblEmpleados" & vbCrLf
			StrSql += " Inner Join TblEmpleadosContratos on TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
			StrSql += " and TblEmpleadosContratos.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			StrSql += " Inner Join TblRegimenLab on TblEmpleados.IntRegimen = TblRegimenLab.IntIdRegimen " & vbCrLf
			StrSql += " where (TblEmpleadosContratos.IntEstado = 1" & vbCrLf
			StrSql += "or TblEmpleadosContratos.DatFecRetiro > '" & FechaF.ToString(LibreriaGlobalHGInet.Funciones.Fecha.formato_fecha_hginet) & "') " & vbCrLf
			StrSql += "And TblRegimenLab.IntCesantias = 1" & vbCrLf
			StrSql += "or TblRegimenLab.IntPrimaServicios = 1" & vbCrLf
			StrSql += "or (TblRegimenLab.IntVacaciones = 1" & vbCrLf
			StrSql += " And Tblregimenlab.IntDiasVacaciones > 0) " & vbCrLf

			Dt = Cmd.SelectSql(StrSql)
			'Se calculan los dias de vacaciones para cada uno de los empelados con la misma funcion de la liquidacion definitiva
			For j = 0 To Dt.Rows.Count - 1
				Try
					'If Dt.Rows(j).Item("StrIdEmpleado") = "15482733" Then
					'    Stop
					'End If
					Dim vac_disfrutadas As Integer = (Cl_FuncionesBD.GetVacacionesDiasDisFrutados(Dt.Rows(j).Item("StrIdEmpleado"), Dt.Rows(j).Item("IntContrato"), obj_variables_globales) * 360 / 15)
					If Dt.Rows(j).Item("DatFecIngreso") <= FechaI Then
						dias = Cl_FuncionesFecha.DiasEntreFechasMes(FechaI, FechaF, 1) '- (Cl_FuncionesBD.GetVacacionesDiasDisFrutados(Dt.Rows(j).Item("StrIdEmpleado"), Dt.Rows(j).Item("IntContrato"), obj_variables_globales) * 360 / 15)
					Else
						dias = Cl_FuncionesFecha.DiasEntreFechasMes(Dt.Rows(j).Item("DatFecIngreso"), FechaF, 1) '- (Cl_FuncionesBD.GetVacacionesDiasDisFrutados(Dt.Rows(j).Item("StrIdEmpleado"), Dt.Rows(j).Item("IntContrato"), obj_variables_globales) * 360 / 15)
					End If

					If dias > 0 Then
						StrSql = "update TblEmpleadosContratos" & vbCrLf
						StrSql += "Set IntDiasLaborados =" & dias & vbCrLf
						StrSql += "where Intcontrato = " & Dt.Rows(j).Item("IntContrato") & vbCrLf
						StrSql += "And StrEmpleado = '" & Dt.Rows(j).Item("StrIdEmpleado") & "'" & vbCrLf
						Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)
					End If

				Catch ex As Exception
					'Cl_FuncionesForms.MensajeCritico(ex.Message)
					Throw New ApplicationException(ex.Message, ex.InnerException)
				End Try
			Next

			'se actualiza la tabla de prestaciones con los dias calculados
			StrSql = "update TblPrestaciones" & vbCrLf
			StrSql += "set IntVacacionesDiasBase = TblEmpleadosContratos.IntDiasLaborados" & vbCrLf
			StrSql += "From TblPrestaciones" & vbCrLf
			StrSql += "inner join TblEmpleados on TblPrestaciones.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			StrSql += "Inner Join TblEmpleadosContratos on TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado and TblEmpleadosContratos.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			StrSql += "Where TblEmpleados.IntRegimen in (Select IntIdRegimen From TblRegimenLab" & vbCrLf
			StrSql += "Where IntVacaciones = 1 And IntDiasVacaciones > 0)" & vbCrLf

			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)

			'se actualzia la tabla segun los dias a los que tiene derecho de vacaciones
			StrSql = "update TblPrestaciones" & vbCrLf
			StrSql += "set IntVacacionesDias = IntVacacionesDiasBase  / " & Factor & vbCrLf
			StrSql += "From TblPrestaciones" & vbCrLf
			StrSql += "inner join TblEmpleados on TblPrestaciones.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			StrSql += "Where TblEmpleados.IntRegimen in (Select IntIdRegimen From TblRegimenLab" & vbCrLf
			StrSql += "Where IntVacaciones = 1 And IntDiasVacaciones > 0)" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)
			'se calcula el valor de vacaciones
			StrSql = "update TblPrestaciones" & vbCrLf
			If Cl_FuncionesBD.GetEmpresaCampoByte("IntVacPromBasico", obj_variables_globales) Then
				StrSql += "set IntVacacionesValor = IntVacacionesDias  * ((TblEmpleadosContratos.IntSalarioActual + TblAcumulado.IntValor3) / 30)" & vbCrLf

			Else
				StrSql += "set IntVacacionesValor = IntVacacionesDias  * (TblAcumulado.IntValor3 / 30)" & vbCrLf
			End If

			StrSql += "From TblPrestaciones" & vbCrLf
			StrSql += "inner join TblEmpleados on TblPrestaciones.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			StrSql += "Inner Join TblEmpleadosContratos on TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado and TblEmpleadosContratos.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			StrSql += "Inner Join TblAcumulado On TblAcumulado.StrEmpleado = TblEmpleados.strIdEmpleado And TblAcumulado.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			StrSql += "Where TblEmpleados.IntRegimen in (Select IntIdRegimen From TblRegimenLab" & vbCrLf
			StrSql += "Where IntVacaciones = 1 And IntDiasVacaciones > 0)" & vbCrLf


			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)

			StrSql = "Delete" & vbCrLf
			StrSql += "From TblPrestacionesNominaE" & vbCrLf
			StrSql += "Where IntEmpresa = " & EmpresaActual & vbCrLf
			StrSql += "And IntAno = " & AgnoActual & vbCrLf
			StrSql += "And IntMes = " & Cl_VariablesGlobalesNomina.gIntMes & vbCrLf
			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)


			StrSql = "INSERT INTO TblPrestacionesNominaE (IntEmpresa, IntAno, IntMes, StrEmpleado, IntCesantiasDiasBase, IntCesantiasDias, IntCesantiasValor, IntCesantiasIntereses, IntVacacionesDiasBase, IntVacacionesDias, IntVacacionesValor, IntPrimaDias, IntPrimaValor, IntSalario)" & vbCrLf
			StrSql += "SELECT " & EmpresaActual & vbCrLf
			StrSql += ", " & AgnoActual & vbCrLf
			StrSql += "," & Cl_VariablesGlobalesNomina.gIntMes & vbCrLf
			StrSql += ",p.StrEmpleado" & vbCrLf
			StrSql += ",p.IntCesantiasDiasBase" & vbCrLf
			StrSql += ",p.IntCesantiasDias" & vbCrLf
			StrSql += ",p.IntCesantiasValor" & vbCrLf
			StrSql += ",p.IntCesantiasIntereses" & vbCrLf
			StrSql += ",p.IntVacacionesDiasBase" & vbCrLf
			StrSql += ",p.IntVacacionesDias" & vbCrLf
			StrSql += ",p.IntVacacionesValor" & vbCrLf
			StrSql += ",0 as IntPrimaDias" & vbCrLf
			StrSql += ",0 as IntPrimaValor" & vbCrLf
			StrSql += ",0" & vbCrLf
			StrSql += "From TblPrestaciones as P" & vbCrLf
			'Strsql += "INNER JOIN TblPrimaSem Pri on p.StrEmpleado = Pri.StrEmpleado and " & " Pri.IntAno = " & Cl_VariablesGlobales.AgnoActual & " and Pri.IntSemestre = " & forma_prima.Semestre & vbCrLf
			'Strsql += "Where Pri.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			'Strsql += "And Pri.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf

			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)

			'se actualiza la tabla de prestaciones con los dias calculados
			StrSql = "update TblPrestacionesNominaE" & vbCrLf
			StrSql += "set IntPrimaDias = Pri.IntDias" & vbCrLf
			'StrSql += ",IntPrimaValor = Pri.intValor" & vbCrLf
			StrSql += ",IntSalario = Pri.IntSalario" & vbCrLf
			StrSql += "From TblPrimaSem Pri" & vbCrLf
			'Strsql += "INNER JOIN TblPrimaSem Pri on p.StrEmpleado = Pri.StrEmpleado and " & " Pri.IntAno = " & Cl_VariablesGlobales.AgnoActual & " and Pri.IntSemestre = " & forma_prima.Semestre & vbCrLf
			StrSql += "Where Pri.IntEmpresa = " & EmpresaActual & vbCrLf
			StrSql += "And Pri.IntAno = " & AgnoActual & vbCrLf
			StrSql += "And Pri.IntSemestre = " & forma_prima.Semestre & vbCrLf
			StrSql += "And Pri.StrEmpleado = TblPrestacionesNominaE.StrEmpleado" & vbCrLf

			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)

			'751355 - Se hace este ajuste que es como se debe liquidar las prestaciones para NominaE
			StrSql = "update TblPrestacionesNominaE" & vbCrLf
			StrSql += "set IntCesantiasValor = Acu.IntValor1 * 0.0833" & vbCrLf
			StrSql += ",IntPrimaValor = Acu.IntValor2 * 0.0833" & vbCrLf
			StrSql += ",IntVacacionesValor = Acu.IntValor3 * 0.0417" & vbCrLf
			StrSql += ",IntCesantiasIntereses = (Acu.IntValor1 * 0.0833) * 0.12" & vbCrLf
			StrSql += "From QryAcumulados Acu" & vbCrLf
			StrSql += "Inner Join  TblEmpleados on Acu.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			StrSql += "Inner Join TblRegimenLab on TblEmpleados.IntRegimen = TblRegimenLab.IntIdRegimen" & vbCrLf
			StrSql += "WHERE Acu.IntAno =" & AgnoActual & vbCrLf
			StrSql += "AND Acu.IntMes =" & Cl_VariablesGlobalesNomina.gIntMes & vbCrLf
			StrSql += "And Acu.StrEmpleado = TblPrestacionesNominaE.StrEmpleado" & vbCrLf
			StrSql += "And TblEmpleados.IntRegimen in (Select IntIdRegimen From TblRegimenLab" & vbCrLf
			StrSql += "Where IntCesantias = 1 And IntDiasCesantias > 0)" & vbCrLf

			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)

			StrSql = "Delete" & vbCrLf
			StrSql += "From TblPrestaciones" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)

			StrSql = "DELETE  TblPrimaSem " & vbCrLf
			StrSql += "FROM TblPrimaSem" & vbCrLf
			'Strsql += "INNER JOIN TblEmpleados on TblPrimaSem.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			StrSql += "Where IntEmpresa = " & EmpresaActual & vbCrLf
			StrSql += "And IntAno = " & AgnoActual & vbCrLf
			StrSql += "And IntSemestre = " & forma_prima.Semestre & vbCrLf
			StrSql += "And IntDocumento = " & forma_prima.Documento & vbCrLf

			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)



		Catch ex As Exception

		End Try


	End Sub

End Class
