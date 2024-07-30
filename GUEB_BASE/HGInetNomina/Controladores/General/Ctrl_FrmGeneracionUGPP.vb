Imports FworkHgi
Imports LibreriaGlobalHGInet
Public Class Ctrl_FrmGeneracionUGPP

#Region "Variables Globales"
    Dim LectorSaldos As DataTable = New DataTable
    Dim LectorCompensaciones As DataTable = New DataTable
    Dim LectorNoIncluidos As DataTable = New DataTable
    Dim LectorCuentas As DataTable = New DataTable
    Dim LectorColumnas As DataTable = New DataTable
    Dim LectorConceptosPagados As DataTable = New DataTable
    Dim LectorNoIBC As DataTable = New DataTable
    Dim LectorIncapacidad As DataTable = New DataTable
    Dim LectorLR As DataTable = New DataTable
    Dim LectorLNR As DataTable = New DataTable
    Dim LectorVacionesDisfrutadas As DataTable = New DataTable
    Dim LectorVacionesCompensadas As DataTable = New DataTable
    Dim LectorVacionesliquidadas As DataTable = New DataTable
    Dim LectorCompensacionExtraordinaria As DataTable = New DataTable
    Dim LectorCesantias As DataTable = New DataTable
    Dim LectorICesantias As DataTable = New DataTable
    Dim LectorPrima As DataTable = New DataTable
    Dim LectorIndemnizacion As DataTable = New DataTable
    Dim LectorAuxilioTransporte As DataTable = New DataTable
    Dim LectorDotacion As DataTable = New DataTable
    Dim LectorBeneficios As DataTable = New DataTable
#End Region

#Region "Carga de Datos"

    Private Property ExportarDataTableAExcel As Boolean

    ''' <summary>
    ''' Carga la información para el informe de 02_PF-FOR-004_REQ_INF_NOMINA_SALARIOS.
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function CargarSaldos(ByRef fechaI As DateTime, ByRef fechaF As DateTime) As DataTable
        Dim Strsql As String
        Dim Strcondicion As String
        Dim meses As String
        Dim listaMes As List(Of String)

        Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim Cmd1 As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim J As Integer = 0
        Dim i As Integer = 0
        'se elimina la tabla de UGPP
        Strsql = "Delete from tblUGPP"
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        meses = GetNumeroMeses(fechaI, fechaF)
        listaMes = LibreriaGlobalHGInet.Formato.Coleccion.ConvertirLista(meses)

        Strcondicion = "Where TblPlu2.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strcondicion += "And TblPlu2.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strcondicion += "And TblPlu2.IntMes In(" & GetNumeroMeses(fechaI, fechaF) & ")" & vbCrLf

        'se insertan los datos basicos de los empleados  que tienen dias laborados
        Strsql = " INSERT INTO tblUGPP ( IntEmpresa, StrTipoCotizante, IntSubTipoCotizante, StrcondicionespecialEmpresa, IntExtranjeroNoCotizaPension, IntColombianoExterior, " & vbCrLf
        Strsql += " IntActividadAltoriesgo, IntContrato, StrTipoId, StrEmpleado,  TipoDocumentoPagodeaportes, DocumentoPagoDeAportes, StrNombre, StrCargo, IntAno, IntMes, " & vbCrLf
        Strsql += " IntSalarioIntegral, IntDiasLaborados,StrIngreso , DatFechaIngreso, StrRetiro, DatFecRetiro)" & vbCrLf

        Strsql += " select  " & vbCrLf
        Strsql += Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += ",convert(int,TblEmpleadosContratos.StrTipoCotizante) " & vbCrLf
        Strsql += ",Case  When TblEmpleados.IntSubTipoCotizante = 0 Then ''  else convert(varchar(2),TblEmpleados.IntSubTipoCotizante) end  as SubtipoCotizante" & vbCrLf
        Strsql += ",'' as 'CONDESPECIALEMPRESA'" & vbCrLf
        Strsql += ",case  when TblEmpleados.IntExtranjeroNoCotizaPension = 0 then ''  else 'X' end  as ExtranjeroNoPension" & vbCrLf
        Strsql += ",case  when TblEmpleados.IntColombianoExterior = 0 then ''  else 'X' end  as ColombianoExterior " & vbCrLf
        Strsql += ",TblPlu2.StrRiesgoAFP as RiesgoAFP" & vbCrLf
        Strsql += ",TblEmpleadosContratos.IntContrato" & vbCrLf
        Strsql += ",TblEmpleados.StrTipoId as 'Tipo documento'" & vbCrLf
        Strsql += ",TblEmpleados.StrIdEmpleado as Documento" & vbCrLf
        Strsql += ",case when TblPlu2.StrEmpleado=TblEmpleados.StrIdEmpleado then TblEmpleados.StrTipoId else TblEmpleados.StrTipoIdAnt end as 'TipoDocumento(pago de aportes)'" & vbCrLf
        Strsql += ",case when TblPlu2.StrEmpleado=TblEmpleados.StrIdEmpleado then TblEmpleados.StrIdEmpleado else TblEmpleados.StrIdentificacionAnt end as 'Documento(pago de aportes)'" & vbCrLf
        Strsql += ",TblEmpleados.StrNombre as Nombre" & vbCrLf
        Strsql += ",TblCargos.StrNombre as Cargo" & vbCrLf
        Strsql += ",TblPlu2.intano as 'Año Nomina'" & vbCrLf
        Strsql += ",TblPlu2.intmes as 'Mes Nomina'" & vbCrLf
        Strsql += ",case when TblEmpleados.IntSalarioIntegral=1 then 'X' else '' end as 'Salario Integral'" & vbCrLf
        Strsql += ",TblPlu2.IntDiasCotS  " & vbCrLf
        Strsql += ",TblPlu2.ING  " & vbCrLf
        Strsql += ",TblPlu2.DatFecIngreso " & vbCrLf
        Strsql += ",TblPlu2.RET " & vbCrLf
        Strsql += ",TblPlu2.DatFecRetiro " & vbCrLf
        Strsql += "From TblEmpleados" & vbCrLf
        Strsql += "Left Join TblEmpleadosContratos On TblEmpleadosContratos.StrEmpleado=TblEmpleados.StrIdEmpleado" & vbCrLf
        Strsql += "Left Join TblPlu2 On TblPlu2.StrEmpleado =TblEmpleados.StrIdEmpleado And TblEmpleadosContratos.IntContrato= TblPlu2.IntContrato" & vbCrLf
        Strsql += "Left Join TblCargos On TblEmpleadosContratos.StrCargo=TblCargos.StrIdCargo" & vbCrLf
        Strsql += Strcondicion
        Strsql += "And tblplu2.IntRegPadre = 0" & vbCrLf
        Strsql += "order by TblPlu2.intmes, TblEmpleados.StrIdEmpleado" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)


        Dim Strcondicion2 As String
        Strcondicion2 = "Where TblPlu2.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strcondicion2 += "And TblPlu2.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strcondicion2 += " And tblplu2.IntRegPadre = 0 " & vbCrLf
        'realiza el recorrido de la informacion segun la cantidad de meses
        For i = 0 To listaMes.Count - 1
            'inserta los demas empleados que no tienen dias laborados en cada mes
            Strsql = " INSERT INTO tblUGPP ( IntEmpresa, StrTipoCotizante, IntSubTipoCotizante, StrcondicionespecialEmpresa, IntExtranjeroNoCotizaPension, IntColombianoExterior, " & vbCrLf
            Strsql += " IntActividadAltoriesgo, IntContrato, StrTipoId, StrEmpleado, TipoDocumentoPagodeaportes, DocumentoPagoDeAportes, StrNombre, StrCargo, IntAno, IntMes, " & vbCrLf
            Strsql += " IntSalarioIntegral, IntDiasLaborados)" & vbCrLf
            Strsql += "Select   " & vbCrLf
            Strsql += Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += ",convert(int,TblEmpleadosContratos.StrTipoCotizante) " & vbCrLf
            Strsql += ",Case  When TblEmpleados.IntSubTipoCotizante = 0 Then ''  else convert(varchar(2),TblEmpleados.IntSubTipoCotizante) end  as SubtipoCotizante" & vbCrLf
            Strsql += ",'LEY 1429 AGV AÑO 1 - 8' as 'CONDESPECIALEMPRESA'" & vbCrLf
            Strsql += ",case  when TblEmpleados.IntExtranjeroNoCotizaPension = 0 then ''  else 'X' end  as ExtranjeroNoPension" & vbCrLf
            Strsql += ",case  when TblEmpleados.IntColombianoExterior = 0 then ''  else 'X' end  as ColombianoExterior " & vbCrLf
            Strsql += ",TblPlu2.StrRiesgoAFP as RiesgoAFP" & vbCrLf
            Strsql += ",max(TblEmpleadosContratos.IntContrato)" & vbCrLf
            Strsql += ",TblEmpleados.StrTipoId as 'Tipo documento'" & vbCrLf
            Strsql += ",TblEmpleados.StrIdEmpleado as Documento" & vbCrLf
            Strsql += ",case when TblPlu2.StrEmpleado=TblEmpleados.StrIdEmpleado then TblEmpleados.StrTipoId else TblEmpleados.StrTipoIdAnt end as 'TipoDocumento(pago de aportes)'" & vbCrLf
            Strsql += ",case when TblPlu2.StrEmpleado=TblEmpleados.StrIdEmpleado then TblEmpleados.StrIdEmpleado else TblEmpleados.StrIdentificacionAnt end as 'Documento(pago de aportes)'" & vbCrLf
            Strsql += ",TblEmpleados.StrNombre as Nombre" & vbCrLf
            Strsql += ",TblCargos.StrNombre as Cargo" & vbCrLf
            Strsql += ",TblPlu2.intano as 'Año Nomina'" & vbCrLf
            Strsql += ",TblPlu2.intmes as 'Mes Nomina'" & vbCrLf
            Strsql += ",case when TblEmpleados.IntSalarioIntegral=1 then 'X' else '' end as 'Salario Integral'" & vbCrLf
            Strsql += ", 0 " & vbCrLf
            Strsql += "From TblEmpleados" & vbCrLf
            Strsql += "Left Join TblEmpleadosContratos On TblEmpleadosContratos.StrEmpleado=TblEmpleados.StrIdEmpleado" & vbCrLf
            Strsql += "Left Join TblPlu2 On TblPlu2.StrEmpleado =TblEmpleados.StrIdEmpleado And TblEmpleadosContratos.IntContrato= TblPlu2.IntContrato" & vbCrLf
            Strsql += "Left Join TblCargos On TblEmpleadosContratos.StrCargo=TblCargos.StrIdCargo" & vbCrLf
            Strsql += "Where TblPlu2.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And TblPlu2.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += " And TblPlu2.IntMes = " & listaMes(i) & vbCrLf
            'se excluyen los empleados ingresados en la consulta anterior
            Strsql += " And tblplu2.StrEmpleado Not In (Select  
								TblEmpleados.StrIdEmpleado as Documento
								From TblEmpleados
								Left Join TblEmpleadosContratos On TblEmpleadosContratos.StrEmpleado=TblEmpleados.StrIdEmpleado
								Left Join TblPlu2 On TblPlu2.StrEmpleado =TblEmpleados.StrIdEmpleado And TblEmpleadosContratos.IntContrato= TblPlu2.IntContrato
								Left Join TblCargos On TblEmpleadosContratos.StrCargo=TblCargos.StrIdCargo
								 " & Strcondicion2 & "
							   And TblPlu2.IntMes = " & listaMes(i) & "
								) " & vbCrLf
            Strsql += " group by TblEmpleados.StrIdEmpleado, TblPlu2.IntMes, TblEmpleadosContratos.StrTipoCotizante, TblEmpleados.IntSubTipoCotizante
		  , TblEmpleados.IntExtranjeroNoCotizaPension, TblEmpleados.IntColombianoExterior, TblPlu2.StrRiesgoAFP, TblEmpleados.StrTipoId
		  , TblPlu2.StrEmpleado,TblEmpleados.StrTipoIdAnt, TblEmpleados.StrIdentificacionAnt, TblEmpleados.StrNombre, TblCargos.StrNombre
		  ,TblPlu2.IntAno, TblEmpleados.IntSalarioIntegral " & vbCrLf
            Strsql += "order by TblPlu2.intmes, TblEmpleados.StrIdEmpleado" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        Next

        'se actualiza la condicion especial de la empresa
        Strsql = "   update TblUGPP Set TblUGPP.StrcondicionespecialEmpresa = Tblempresas.StrCondicionEspecial " & vbCrLf
        Strsql += " From TblUGPP " & vbCrLf
        Strsql += " INNER Join    Tblempresas On Tblempresas.IntIdEmpresa = TblUGPP.IntEmpresa  " & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        'se actualiza el tipo de documento actual del aportante
        Strsql = "  update TblUGPP Set TblUGPP.StrTipoId = e.StrTipoId, StrEmpleado = e.StrIdEmpleado from TblUGPP " & vbCrLf
        Strsql += "inner Join TblEmpleados e On e.StrIdentificacionAnt = TblUGPP.DocumentoPagoDeAportes " & vbCrLf
        Strsql += "where e.StrIdEmpleado <> StrEmpleado  " & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        'Se actualzian las observaciones que tenga el empelado.
        Strsql = "    update TblUGPP set StrObserevaciones = StrDescripcion " & vbCrLf
        Strsql += "From TblUGPP " & vbCrLf
        Strsql += "Inner Join TblNotasUGPP N on N.StrEmpleado = TblUGPP.StrEmpleado  And n.IntAno = TblUGPP.IntAno And n.IntPeriodo = tblugpp.IntMes " & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        'se actualzian las novedades de enfernedad general
        Strsql = "   update TblUGPP Set TblUGPP.StrNovedadIncapacidad = TblPlu2.IGE, TblUGPP.IntDiasIncapacidad = TblUGPP.IntDiasIncapacidad+ TblPlu2.IntDiasCotS " & vbCrLf
        Strsql += " From TblUGPP " & vbCrLf
        Strsql += " INNER Join    TblPlu2 On TblPlu2.IntEmpresa = TblUGPP.IntEmpresa And TblPlu2.IntAno = TblUGPP.IntAno " & vbCrLf
        Strsql += "And TblPlu2.IntMes = TblUGPP.IntMes And TblPlu2.StrEmpleado = TblUGPP.DocumentoPagoDeAportes " & vbCrLf
        Strsql += Strcondicion
        Strsql += " And TblPlu2.IGE = 'X' " & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        'se actualzian las novedades de incapacidad por accidente de trabajo
        Strsql = "   update TblUGPP Set TblUGPP.StrNovedadIncapacidad = 'X', TblUGPP.IntDiasIncapacidad = TblUGPP.IntDiasIncapacidad + TblPlu2.IntDiasCotS " & vbCrLf
        Strsql += " From TblUGPP " & vbCrLf
        Strsql += " INNER Join    TblPlu2 ON TblPlu2.IntEmpresa = TblUGPP.IntEmpresa And TblPlu2.IntAno = TblUGPP.IntAno " & vbCrLf
        Strsql += "And TblPlu2.IntMes = TblUGPP.IntMes And TblPlu2.StrEmpleado = TblUGPP.DocumentoPagoDeAportes " & vbCrLf
        Strsql += Strcondicion
        Strsql += " And TblPlu2.IRP <> 0 " & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)


        'se actualzian las novedades maternidad
        Strsql = "   update TblUGPP Set TblUGPP.StrNovedadMaternidad = TblPlu2.LMA, TblUGPP.IntDiasMaternidad = TblPlu2.IntDiasCotS " & vbCrLf
        Strsql += " From TblUGPP " & vbCrLf
        Strsql += " INNER Join    TblPlu2 On TblPlu2.IntEmpresa = TblUGPP.IntEmpresa And TblPlu2.IntAno = TblUGPP.IntAno " & vbCrLf
        Strsql += "And TblPlu2.IntMes = TblUGPP.IntMes And TblPlu2.StrEmpleado = TblUGPP.DocumentoPagoDeAportes " & vbCrLf
        Strsql += Strcondicion
        Strsql += " And TblPlu2.LMA = 'X' " & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        'se actualzian las novedades Licencia remunerada
        Strsql = "   update TblUGPP Set TblUGPP.StrLicenciaRemunerada = 'X', TblUGPP.IntDiasLicenciaRemunerada =  TblUGPP.IntDiasLicenciaRemunerada + TblPlu2.IntDiasCotS " & vbCrLf
        Strsql += ", DatInicioLicenciaRemunerada =  DatFecIniVacLr  " & vbCrLf
        Strsql += " From TblUGPP " & vbCrLf
        Strsql += " INNER Join    TblPlu2 On TblPlu2.IntEmpresa = TblUGPP.IntEmpresa And TblPlu2.IntAno = TblUGPP.IntAno " & vbCrLf
        Strsql += "And TblPlu2.IntMes = TblUGPP.IntMes And TblPlu2.StrEmpleado = TblUGPP.DocumentoPagoDeAportes " & vbCrLf
        Strsql += Strcondicion
        Strsql += " And TblPlu2.VAC = 'L' " & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        'se actualzian las novedades Licencia Noremunerada remunerada
        Strsql = "   update TblUGPP Set TblUGPP.StrNovedadSuspencion = 'X', TblUGPP.IntLicenciaNoRemunerada = TblPlu2.IntDiasCotS " & vbCrLf
        Strsql += ", DatInicioLicenciaNoRemunerada =  DatFecIniSLN  " & vbCrLf
        Strsql += " From TblUGPP " & vbCrLf
        Strsql += " INNER Join    TblPlu2 On TblPlu2.IntEmpresa = TblUGPP.IntEmpresa And TblPlu2.IntAno = TblUGPP.IntAno " & vbCrLf
        Strsql += "And TblPlu2.IntMes = TblUGPP.IntMes And TblPlu2.StrEmpleado = TblUGPP.DocumentoPagoDeAportes " & vbCrLf
        Strsql += Strcondicion
        Strsql += " And TblPlu2.SLN= 'X' " & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)


        'se actualzian las novedades vacaciones
        Strsql = "   update TblUGPP Set TblUGPP. StrNovedadVacaciones = 'X', TblUGPP. IntDiasVacaciones = TblPlu2.IntDiasCotS " & vbCrLf
        Strsql += ", DatInicioVacaciones = DatFecIniVacLr, DatTerminaVacaciones = DatFecFinVacLr " & vbCrLf
        Strsql += " From TblUGPP " & vbCrLf
        Strsql += " INNER Join    TblPlu2 On TblPlu2.IntEmpresa = TblUGPP.IntEmpresa And TblPlu2.IntAno = TblUGPP.IntAno " & vbCrLf
        Strsql += "And TblPlu2.IntMes = TblUGPP.IntMes And TblPlu2.StrEmpleado = TblUGPP.DocumentoPagoDeAportes " & vbCrLf
        Strsql += Strcondicion
        Strsql += " And TblPlu2.VAC = 'X' " & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        'se actualzian los dias despues de haber ingresado todas las novedades
        Strsql = "   update TblUGPP  " & vbCrLf
        Strsql += " Set TblUGPP. IntTotalDias =  (IntDiasLaborados+ IntDiasIncapacidad+ IntDiasMaternidad+IntDiasLicenciaRemunerada+ IntLicenciaNoRemunerada+ IntDiasVacaciones+ IntDiasHuelga) " & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        'se consulta la tabla para mostrar los datos
        Strsql = "  Select rank() OVER (ORDER BY intmes, StrEmpleado) As Id ,
                         IntEmpresa,'', StrTipoCotizante, IntSubTipoCotizante, StrcondicionespecialEmpresa, IntExtranjeroNoCotizaPension, IntColombianoExterior, IntActividadAltoriesgo, IntContrato Contrato, StrTipoId, StrEmpleado , TipoDocumentoPagodeaportes,
						 DocumentoPagoDeAportes Documento, StrNombre, StrCargo, IntAno, IntMes 'Mes Nomina', IntSalarioIntegral, StrNovedadIncapacidad, StrNovedadMaternidad, StrLicenciaRemunerada, StrNovedadSuspencion, StrNovedadVacaciones, IntDiasLaborados,
						 IntDiasIncapacidad, IntDiasMaternidad, IntDiasLicenciaRemunerada, IntLicenciaNoRemunerada, IntDiasVacaciones, IntDiasHuelga, IntTotalDias, StrIngreso, DatFechaIngreso, StrRetiro, DatFecRetiro, DatInicioVacaciones,
						 DatTerminaVacaciones, DatInicioLicenciaRemunerada, DatInicioLicenciaNoRemunerada, DatInicioHuela,StrObserevaciones
						From TblUGPP
						order by StrEmpleado, intmes "
        LectorSaldos = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        ConceptosPagadosEmpleado(LectorSaldos, fechaI, fechaF)

        Return LectorSaldos
    End Function
    ''' <summary>
    ''' Carga la información de los dias de Licencia no remunerada
    ''' </summary>
    ''' <param name="Lector"></param>
    ''' <remarks></remarks>
    Public Sub LNR(ByVal Lector As DataTable, ByRef fechaI As DateTime, ByRef fechaF As DateTime)

        Dim Strsql As String
        Dim Lector1 As DataTable = New DataTable
        Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim J As Integer = 0
        Dim i As Integer = 0
        Dim Dias As Integer = 0
        Dim Empleado As String
        Dim Mes As Integer = 0
        Try



            CreaColumnas(New DataTable, "Días LNR", Lector)

            Strsql = "Select StrEmpleado As Empleado, intmes As mes,IntDiasCotRP As LNR" & vbCrLf
            Strsql += "From TblPlu2" & vbCrLf
            Strsql += "Where TblPlu2.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += " And TblPlu2.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += " And TblPlu2.IntMes In(" & GetNumeroMeses(fechaI, fechaF) & ")" & vbCrLf
            Strsql += "And SLN ='X'" & vbCrLf
            Strsql += "order by StrEmpleado,intmes" & vbCrLf

            Lector1 = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
            If Lector1.Rows.Count > 0 Then
                For J = 0 To Lector1.Rows.Count - 1
                    Empleado = Lector1.Rows(J)("Empleado")
                    Dias = Lector1.Rows(J)("LNR")
                    Mes = Lector1.Rows(J)("mes")
                    Try
                        For i = 0 To Lector.Rows.Count - 1

                            If Lector.Rows(i)("Documento") = Empleado And Lector.Rows(i)("Mes Nomina") = Mes Then
                                Lector.Rows(i)("Días LNR") = Dias
                            End If
                        Next
                    Catch ex As Exception
                        Cl_Funciones.DesplegarError(ex)
                    End Try
                Next
            End If
        Catch ex As Exception

        End Try
    End Sub
    ''' <summary>
    ''' Carga la información de los dias del DESCANSO ANUAL COMPENSADO
    ''' </summary>
    ''' <param name="Lector"></param>
    ''' <remarks></remarks>
    Public Sub DiasVacacionesCompensadas(ByVal Lector As DataTable, ByRef fechaI As DateTime, ByRef fechaF As DateTime)

        Dim Strsql As String
        Dim Lector1 As DataTable = New DataTable
        Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim J As Integer = 0
        Dim i As Integer = 0
        Dim Dias As Integer = 0
        Dim Empleado As String
        Dim Mes As Integer = 0

        CreaColumnas(New DataTable, "Días Vacaciones", Lector)

        Strsql = "Select StrEmpleado as Empleado,intmes as mes,IntDiasVacaciones as vacaciones" & vbCrLf
        Strsql += "From TblPlu2" & vbCrLf
        Strsql += "Where TblPlu2.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And TblPlu2.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And TblPlu2.IntMes IN(" & GetNumeroMeses(fechaI, fechaF) & ")" & vbCrLf
        Strsql += "And TblPlu2.IntDiasVacaciones<>0" & vbCrLf
        Strsql += "order by StrEmpleado,intmes" & vbCrLf

        Lector1 = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
        If Lector1.Rows.Count > 0 Then
            For J = 0 To Lector1.Rows.Count - 1
                Empleado = Lector1.Rows(J)("Empleado")
                Dias = Lector1.Rows(J)("Vacaciones")
                Mes = Lector1.Rows(J)("mes")
                Try
                    For i = 0 To Lector.Rows.Count - 1

                        If Lector.Rows(i)("Documento") = Empleado And Lector.Rows(i)("Mes Nomina") = Mes Then
                            Lector.Rows(i)("Días Vacaciones") = Dias
                        End If
                    Next
                Catch ex As Exception
                    Cl_Funciones.DesplegarError(ex)
                End Try
            Next
        End If
    End Sub
    ''' <summary>
    ''' se crean las columnas Días Vacaciones Disfrutadas,Días Totales y Días inferiores a 30
    ''' </summary>
    ''' <param name="Lector"></param>
    ''' <remarks></remarks>
    Public Sub MasInformacion(ByVal Lector As DataTable, ByRef fechaI As DateTime, ByRef fechaF As DateTime)
        Dim Strsql As String
        Dim Lector1 As DataTable = New DataTable
        Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim i As Integer = 0
        Dim j As Integer = 0

        CreaColumnas(New DataTable, "Días Vacaciones Disfrutadas", Lector)
        CreaColumnas(New DataTable, "Días Totales", Lector)
        CreaColumnas(New DataTable, "Días inferiores a 30", Lector)

        If Lector.Rows.Count > 0 Then
            For j = 0 To Lector.Rows.Count - 1
                Strsql = "Select StrEmpleado as empleado,intmes, TblPlu2.IntDiasVacaciones as Vacaciones" & vbCrLf
                Strsql += ",TblPlu2.IntDiasLaborales+TblPlu2.IntDiasIncapacidad+TblPlu2.IntHorasLr+" & Lector.Rows(j)("Días LNR") & "+TblPlu2.IntDiasVacaciones as Totales" & vbCrLf
                Strsql += ",case when TblPlu2.ING='X' then 'Ingreso' else case when TblPlu2.RET='X' then 'Retiro' else '' end end as  inferiores" & vbCrLf
                Strsql += "From TblPlu2" & vbCrLf
                Strsql += "Where TblPlu2.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Strsql += "And TblPlu2.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Strsql += "And TblPlu2.StrEmpleado='" & Lector.Rows(j)("Documento") & "'" & vbCrLf
                Strsql += "And TblPlu2.IntMes IN(" & Lector.Rows(j)("Mes Nomina") & ")" & vbCrLf
                Strsql += "And TblPlu2.SLN IS null" & vbCrLf
                Strsql += "And TblPlu2.IntContrato=" & Lector.Rows(j)("contrato") & vbCrLf
                Strsql += "order by StrEmpleado,intmes" & vbCrLf

                Lector1 = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
                If Lector1.Rows.Count > 0 Then
                    Lector.Rows(j)("Días Vacaciones Disfrutadas") = Lector1.Rows(0)("Vacaciones")
                    Lector.Rows(j)("Días Totales") = Lector1.Rows(0)("Totales")
                    Lector.Rows(j)("Días inferiores a 30") = Lector1.Rows(0)("inferiores")
                End If
            Next

        End If
    End Sub
    ''' <summary>
    ''' Carga la información de los Pagos que conforman el IBC para nomina Salarios
    ''' </summary>
    ''' <param name="Lector"></param>
    ''' <remarks></remarks>
    Public Sub ConceptosPagadosEmpleado(ByVal Lector As DataTable, ByRef fechaI As DateTime, ByRef fechaF As DateTime)
        Dim Strsql As String = ""
        Dim i As Integer = 0



        If Lector.Rows.Count > 0 Then
            CreacionColumnasExcel("IBC", fechaI, fechaF, Strsql)
            CreaColumnas(LectorConceptosPagados, "IBC", Lector)
            For i = 0 To Lector.Rows.Count - 1
                Dim posicion As Integer = i

                Cargardatos("IBC", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql, Lector, True, Lector.Rows(i)("contrato"))

            Next

        End If
    End Sub

    ''' <summary>
    ''' Carga la información de los Pagos que conforman el IBC para nomina Compensaciones
    ''' </summary>
    ''' <param name="Lector"></param>
    ''' <remarks></remarks>
    Public Sub PagosIBC(ByVal Lector As DataTable, ByRef fechaI As DateTime, ByRef fechaF As DateTime)
        Dim Strsql As String = ""
        Dim i As Integer = 0

        Strsql += "And TblConceptosNom.IntGrupo=1" & vbCrLf
        Strsql += "And TblConceptosNom.StrGrupoUGPP=22" & vbCrLf

        If Lector.Rows.Count > 0 Then
            CreacionColumnasExcel("IBC", fechaI, fechaF, Strsql)
            CreaColumnas(LectorConceptosPagados, "IBC", Lector)
            For i = 0 To Lector.Rows.Count - 1
                Dim posicion As Integer = i

                Cargardatos("IBC", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql, Lector, True, Lector.Rows(i)("contrato"))

            Next

        End If
    End Sub
    ''' <summary>
    ''' Carga la información de los Pagos que No conforman el IBC para nomina Salarios
    ''' </summary>
    ''' <param name="Lector"></param>
    ''' <remarks></remarks>
    Public Sub PagosNoIBCSalarios(ByVal Lector As DataTable, ByRef fechaI As DateTime, ByRef fechaF As DateTime)
        Dim Strsql As String = ""
        Dim i As Integer = 0
        'Carga la información de las pagos no IBC
        Strsql += "And TblConceptosNom.StrGrupoUGPP=23" & vbCrLf

        If Lector.Rows.Count > 0 Then
            CreacionColumnasExcel("NoIBC", fechaI, fechaF, Strsql)
            CreaColumnas(LectorNoIBC, "NoIBC", Lector)
            For i = 0 To Lector.Rows.Count - 1
                Dim posicion As Integer = i

                Cargardatos("NoIBC", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql, Lector, True, Lector.Rows(i)("contrato"))
            Next
        End If
    End Sub
    ''' <summary>
    ''' Carga la información de los Pagos que No conforman el IBC para nomina Compesaciones
    ''' </summary>
    ''' <param name="Lector"></param>
    ''' <remarks></remarks>
    Public Sub PagosNoIBC(ByVal Lector As DataTable, ByRef fechaI As DateTime, ByRef fechaF As DateTime)
        Dim Strsql As String = ""
        Dim i As Integer = 0
        Strsql += "And TblConceptosNom.StrGrupoUGPP=23" & vbCrLf
        Strsql += "And TblConceptosNom.IntGrupo=99" & vbCrLf

        If Lector.Rows.Count > 0 Then
            CreacionColumnasExcel("NoIBC", fechaI, fechaF, Strsql)
            CreaColumnas(LectorNoIBC, "NoIBC", Lector)
            For i = 0 To Lector.Rows.Count - 1
                Dim posicion As Integer = i

                Cargardatos("NoIBC", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql, Lector, True, Lector.Rows(i)("contrato"))
            Next
        End If
    End Sub
    ''' <summary>
    ''' Carga las novedades del mes (incapacidades,Licencias Remuneradas y Licencias No Remuneradas)
    ''' </summary>
    ''' <param name="Lector"></param>
    ''' <remarks></remarks>
    Public Sub Novedades(ByVal Lector As DataTable, ByRef fechaI As DateTime, ByRef fechaF As DateTime)
        Dim Strsql As String = ""
        'Carga la información de las incapacidades del Mes
        Strsql += "And TblConceptosNom.StrGrupoUGPP=31" & vbCrLf

        Dim Strsql1 As String = ""
        'Carga la información de las Licencias Remuneradas del Mes
        Strsql1 += "And TblConceptosNom.StrGrupoUGPP=32" & vbCrLf

        Dim Strsql2 As String = ""
        'Carga la información de las Licencias No Remuneradas del Mes
        Strsql2 += "And TblConceptosNom.StrGrupoUGPP=33" & vbCrLf
        Dim i As Integer = 0

        If Lector.Rows.Count > 0 Then
            CreacionColumnasExcel("Incapacidad", fechaI, fechaF, Strsql)
            CreaColumnas(LectorIncapacidad, "Incapacidad", Lector)
            CreacionColumnasExcel("LR", fechaI, fechaF, Strsql1)
            CreaColumnas(LectorLR, "LR", Lector)
            CreaColumnas(New DataTable, "Licencias No Remuneradas", Lector)
            For i = 0 To LectorSaldos.Rows.Count - 1
                Dim posicion As Integer = i
                'Carga la información de las incapacidades del Mes
                Cargardatos("Incapacidad", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql, Lector, False, Lector.Rows(i)("contrato"))

                'Carga la información de las Licencias Remuneradas del Mes
                Cargardatos("LR", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql1, Lector, False, Lector.Rows(i)("contrato"))

                'Carga la información de las Licencias No Remuneradas del Mes
                Cargardatos("Licencias No Remuneradas", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql2, Lector, False, Lector.Rows(i)("contrato"))
            Next
        End If
    End Sub
    ''' <summary>
    ''' Carga las novedades del mes (incapacidades,Licencias Remuneradas y Licencias No Remuneradas)
    ''' </summary>
    ''' <param name="Lector"></param>
    ''' <remarks></remarks>
    Public Sub NovedadesCompensacion(ByVal Lector As DataTable, ByRef fechaI As DateTime, ByRef fechaF As DateTime)
        Dim Strsql As String = ""
        'Carga la información de las incapacidades del Mes
        Strsql += "And TblConceptosNom.StrGrupoUGPP=31" & vbCrLf

        Dim Strsql1 As String = ""
        'Carga la información de las Licencias Remuneradas del Mes
        Strsql1 += "And TblConceptosNom.StrGrupoUGPP=32" & vbCrLf

        Dim Strsql2 As String = ""
        'Carga la información de las Licencias No Remuneradas del Mes
        Strsql2 += "And TblConceptosNom.StrGrupoUGPP=33" & vbCrLf

        Dim Strsql3 As String = ""
        'Carga los días de las incapacidades del Mes
        Strsql3 += ",TblPlu2.IntDiasIncapacidad as Dias_Incapacidad" & vbCrLf

        Dim Strsql4 As String = ""
        'Carga los días de las Licencia Remunera del Mes
        Strsql4 += ",TblPlu2.IntHorasLr as Dias_LR" & vbCrLf

        Dim i As Integer = 0

        If Lector.Rows.Count > 0 Then
            CreacionColumnasExcel("Incapacidad", fechaI, fechaF, Strsql)
            CreaColumnas(LectorIncapacidad, "Incapacidad", Lector)
            CreaColumnas(New DataTable, "Dias_Incapacidad", Lector)
            CreacionColumnasExcel("Licencias No Remuneradas", fechaI, fechaF, Strsql2)
            CreaColumnas(LectorLNR, "Licencias No Remuneradas", Lector)
            LNR(Lector, fechaI, fechaF)
            CreacionColumnasExcel("LR", fechaI, fechaF, Strsql1)
            CreaColumnas(LectorLR, "LR", Lector)
            CreaColumnas(New DataTable, "Dias_LR", Lector)
            'CreaColumnas(New DataTable, "Dias_Licencias No Remuneradas", Lector)
            For i = 0 To LectorCompensaciones.Rows.Count - 1
                Dim posicion As Integer = i
                'Carga la información de las incapacidades del Mes
                Cargardatos("Incapacidad", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql, Lector, False, Lector.Rows(i)("contrato"))
                CargarDias("Dias_Incapacidad", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql3, Lector)

                'Carga la información de las Licencias No Remuneradas del Mes
                Cargardatos("Licencias No Remuneradas", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql2, Lector, False, Lector.Rows(i)("contrato"))

                'Carga la información de las Licencias Remuneradas del Mes
                Cargardatos("LR", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql1, Lector, False, Lector.Rows(i)("contrato"))
                CargarDias("Dias_LR", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql4, Lector)

            Next
        End If
    End Sub
    ''' <summary>
    ''' Carga la información de los Pagos que conforman el IBC
    ''' </summary>
    ''' <param name="Lector"></param>
    ''' <remarks></remarks>
    Public Sub PagosCompensacionExtraordinaria(ByVal Lector As DataTable, ByRef fechaI As DateTime, ByRef fechaF As DateTime)
        Dim Strsql As String = ""
        Dim i As Integer = 0
        Strsql += "And TblConceptosNom.StrGrupoUGPP=21" & vbCrLf
        Strsql += "And TblConceptosNom.IntGrupo=9" & vbCrLf

        If Lector.Rows.Count > 0 Then
            CreacionColumnasExcel("ExtraOrdinaria", fechaI, fechaF, Strsql)
            CreaColumnas(LectorCompensacionExtraordinaria, "ExtraOrdinaria", Lector)
            For i = 0 To Lector.Rows.Count - 1
                Dim posicion As Integer = i

                Cargardatos("ExtraOrdinaria", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql, Lector, True, Lector.Rows(i)("contrato"))

            Next

        End If
    End Sub
    ''' <summary>
    ''' Carga la información de las Vacaciones(Disfrutadas,Compensadas y liquidadas)
    ''' </summary>
    ''' <param name="Lector"></param>
    ''' <remarks></remarks>
    Public Sub Vacaciones(ByVal Lector As DataTable, ByRef fechaI As DateTime, ByRef fechaF As DateTime)
        Dim Strsql As String = ""
        'Carga la información de las Vacaciones Disfrutadas
        Strsql += "And TblConceptosNom.StrGrupoUGPP=34" & vbCrLf

        Dim Strsql1 As String = ""
        'Carga la información de las Vacaciones Compensadas
        Strsql1 += "And TblConceptosNom.StrGrupoUGPP=35" & vbCrLf

        Dim Strsql2 As String = ""
        'Carga la información de las Vacaciones liquidadas por teminacion del contrato
        Strsql2 += "And TblConceptosNom.StrGrupoUGPP=36" & vbCrLf

        Dim i As Integer = 0

        Try


            If Lector.Rows.Count > 0 Then
                CreacionColumnasExcel("Vacaciones Disfrutadas", fechaI, fechaF, Strsql)
                CreaColumnas(LectorVacionesDisfrutadas, "Vacaciones Disfrutadas", Lector)
                CreacionColumnasExcel("Vacaciones Compensadas", fechaI, fechaF, Strsql1)
                CreaColumnas(LectorVacionesCompensadas, "Vacaciones Compensadas", Lector)
                CreacionColumnasExcel("Vacaciones liquidadas", fechaI, fechaF, Strsql2)
                CreaColumnas(LectorVacionesliquidadas, "Vacaciones liquidadas", Lector)
                For i = 0 To LectorSaldos.Rows.Count - 1
                    Dim posicion As Integer = i
                    'Carga la información de las Vacaciones Disfrutadas
                    Cargardatos("Vacaciones Disfrutadas", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql, Lector, False, Lector.Rows(i)("contrato"))

                    'Carga la información de las Vacaciones Compensadas
                    Cargardatos("Vacaciones Compensadas", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql1, Lector, False, Lector.Rows(i)("contrato"))

                    'Carga la información de las Vacaciones liquidadas por teminacion del contrato
                    Cargardatos("Vacaciones liquidadas", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql2, Lector, False, Lector.Rows(i)("contrato"))
                Next
            End If
        Catch ex As Exception

        End Try
    End Sub
    ''' <summary>
    ''' Carga la información de las Vacaciones(Disfrutadas y liquidadas) para Compensación
    ''' </summary>
    ''' <param name="Lector"></param>
    ''' <remarks></remarks>
    Public Sub VacacionesCompensacion(ByVal Lector As DataTable, ByRef fechaI As DateTime, ByRef fechaF As DateTime)
        Dim Strsql As String = ""
        'Carga la información de las Vacaciones Disfrutadas
        Strsql += "And TblConceptosNom.StrGrupoUGPP=34" & vbCrLf

        Dim Strsql2 As String = ""
        'Carga la información de las Vacaciones liquidadas por teminacion del contrato
        Strsql2 += "And TblConceptosNom.StrGrupoUGPP=36" & vbCrLf

        Dim i As Integer = 0

        If Lector.Rows.Count > 0 Then
            CreacionColumnasExcel("Vacaciones Disfrutadas", fechaI, fechaF, Strsql)
            CreaColumnas(LectorVacionesDisfrutadas, "Vacaciones Disfrutadas", Lector)
            DiasVacacionesCompensadas(Lector, fechaI, fechaF)
            CreacionColumnasExcel("Vacaciones liquidadas", fechaI, fechaF, Strsql2)
            CreaColumnas(LectorVacionesliquidadas, "Vacaciones liquidadas", Lector)
            For i = 0 To LectorCompensaciones.Rows.Count - 1
                Dim posicion As Integer = i
                'Carga la información de las Vacaciones Disfrutadas
                Cargardatos("Vacaciones Disfrutadas", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql, Lector, False, Lector.Rows(i)("contrato"))

                'Carga la información de las Vacaciones liquidadas por teminacion del contrato
                Cargardatos("Vacaciones liquidadas", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql2, Lector, False, Lector.Rows(i)("contrato"))
            Next
        End If
    End Sub
    ''' <summary>
    ''' Carga los valores en las columnas nuevos del Grid.
    ''' </summary>
    ''' <param name="nombrecolumna">nombre de la columna</param>
    ''' <param name="consecutivo">consecutivo</param>
    ''' <param name="documento">número del documento del empleado</param>
    ''' <param name="mes">mes de la nomina</param>
    ''' <param name="condicion">condicion de busqueda</param>
    ''' <param name="Lector">tabla principal donde se adicionan las nuevas columnas</param>
    ''' <param name="NombreNum">asignarle número en el nombre de la columna</param>
    ''' <param name="contrato">Numero del contrato del empleado</param>
    ''' <remarks></remarks>
    Public Sub Cargardatos(ByRef NombreColumna As String, ByRef Consecutivo As Integer, ByRef Documento As String, ByRef Mes As String, ByRef Condicion As String, ByVal Lector As DataTable, ByRef NombreNum As Boolean, ByRef contrato As Integer)
        Dim Lector1 As DataTable = New DataTable
        Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim j As Integer = 0
        Dim Strsql As String = ""
        Dim Num As String = ""
        'If Documento = 1598461 Then
        '    Stop
        'End If
        Strsql = "Select SUM(TblLiquidacion.intValor) as Valor" & vbCrLf
        Strsql += ",TblLiquidacion.StrEmpleado as Empleado" & vbCrLf
        Strsql += ",TblConceptosNom.StrIdConcepto as Concepto" & vbCrLf
        Strsql += ",TblConceptosNom.StrDescripcion as DescripcionConcepto" & vbCrLf
        Strsql += ",TblGruposUGPP.StrDescripcion as TipoDePago" & vbCrLf
        Strsql += "From TblLiquidacion" & vbCrLf
        Strsql += "Left Join TblConceptosNom ON TblConceptosNom.StrIdConcepto=TblLiquidacion.StrConcepto" & vbCrLf
        Strsql += "Left Join TblGruposUGPP ON TblConceptosNom.StrGrupoUGPP=TblGruposUGPP.StrIdGrupoUGPP" & vbCrLf
        Strsql += "Left Join TblCalendarioNom ON TblCalendarioNom.IntEmpresa=TblLiquidacion.IntEmpresa AND TblCalendarioNom.IntAno=TblLiquidacion.IntAno AND TblCalendarioNom.IntPeriodo=TblLiquidacion.IntPeriodo" & vbCrLf
        Strsql += "Where TblLiquidacion.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And TblLiquidacion.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And TblLiquidacion.StrEmpleado='" & Documento & "'" & vbCrLf
        Strsql += "And TblCalendarioNom.intmes=" & Mes & vbCrLf
        Strsql += "And TblLiquidacion.IntContrato=" & contrato & vbCrLf
        Strsql += " And  TblConceptosNom.IntTipoConcepto = 1 " & vbCrLf
        Strsql += "And TblGruposUGPP.StrIdGrupoUGPP <> '0' " & vbCrLf
        Strsql += "Group By TblLiquidacion.StrEmpleado,TblConceptosNom.StrDescripcion,TblConceptosNom.StrIdConcepto,TblGruposUGPP.StrDescripcion " & vbCrLf

        Strsql += "Order By TblConceptosNom.StrIdConcepto" & vbCrLf

        Lector1 = Cmd.SelectSqlDataSet(Strsql, "TB2").Tables("TB2")

        If Lector1.Rows.Count > 0 Then

            For j = 0 To Lector1.Rows.Count - 1
                Try
                    If NombreNum = True Then
                        Num = j.ToString()
                    Else
                        Num = ""
                    End If


                    Try
                        Lector.Rows(Consecutivo)(NombreColumna & Lector1.Rows(j)("Concepto")) = Lector1.Rows(j)("Valor")
                    Catch ex As Exception

                    End Try

                Catch ex As Exception
                    Cl_Funciones.DesplegarError(ex)
                End Try
            Next
        End If
    End Sub
    ''' <summary>
    ''' Carga los valores en las columnas nuevas de la Grid.
    ''' </summary>
    ''' <param name="nombrecolumna">nombre de la columna</param>
    ''' <param name="consecutivo">consecutivo</param>
    ''' <param name="documento">número del documento del empleado</param>
    ''' <param name="condicion">condicion de busqueda</param>
    ''' <param name="Lector">tabla principal donde se adicionan las nuevas columnas</param>
    ''' <remarks></remarks>
    Public Sub CargarDias(ByRef NombreColumna As String, ByRef Consecutivo As Integer, ByRef Documento As String, ByRef Mes As Integer, ByRef Condicion As String, ByVal Lector As DataTable)
        Dim Lector1 As DataTable = New DataTable
        Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim j As Integer = 0
        Dim Strsql As String = ""
        Dim Num As String = ""

        Strsql = "Select TblEmpleados.StrIdEmpleado as Empleado" & vbCrLf
        Strsql += Condicion & vbCrLf
        Strsql += "From TblEmpleados" & vbCrLf
        Strsql += "Left Join TblPlu2 on TblPlu2.StrEmpleado =TblEmpleados.StrIdEmpleado" & vbCrLf
        Strsql += "Where TblEmpleados.StrIdEmpleado='" & Documento & "'" & vbCrLf
        Strsql += "And TblPlu2.IntMes=" & Mes & vbCrLf

        Lector1 = Cmd.SelectSqlDataSet(Strsql, "TB2").Tables("TB2")

        If Lector1.Rows.Count > 0 Then

            For j = 0 To Lector1.Rows.Count - 1
                Try
                    If Lector.Columns.Contains(NombreColumna) Then
                        Lector.Rows(Consecutivo)(NombreColumna) = Lector1.Rows(j)(NombreColumna)
                    End If
                Catch ex As Exception
                    Cl_Funciones.DesplegarError(ex)
                End Try
            Next
        End If
    End Sub

    ''' <summary>
    ''' Crea las nuevas columnas en el orden como se ve en el archivo de excel.
    ''' </summary>
    ''' <param name="Lector"></param>
    ''' <remarks></remarks>
    Public Sub CreaColumnas(ByVal Lector As DataTable, ByRef NombreColumna As String, ByVal Origen As DataTable)
        Dim Lector1 As DataTable = New DataTable
        Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim j As Integer = 0
        Dim i As Integer = 0
        Dim Strsql As String = ""
        Dim Num As String = ""


        If Lector.Rows.Count > 0 Then
            For j = 0 To Lector.Rows.Count - 1
                Try
                    'crea columnas
                    'If Lector.Rows(j)("Agrupa") = 0 Then
                    If Origen.Columns.Contains(NombreColumna & Lector.Rows(j)("Codigo")) Then
                    Else
                        Origen.Columns.Add(NombreColumna & Lector.Rows(j)("Codigo"))
                    End If
                    'Else
                    '    If Origen.Columns.Contains(NombreColumna) Then
                    '    Else
                    '        Origen.Columns.Add(NombreColumna)
                    '    End If
                    'End If

                    'asigna valor cero en toda la columna
                    For i = 0 To Origen.Rows.Count - 1
                        'If Lector.Rows(j)("Agrupa") = 0 Then
                        Origen.Rows(i)(NombreColumna & Lector.Rows(j)("Codigo")) = 0
                        ' Else
                        'Origen.Rows(i)(NombreColumna) = 0
                        'End If

                    Next


                Catch ex As Exception
                    Cl_Funciones.DesplegarError(ex)
                End Try
            Next
        Else
            Origen.Columns.Add(NombreColumna)
            'asigna valor cero en toda la columna
            For i = 0 To Origen.Rows.Count - 1
                Origen.Rows(i)(NombreColumna) = 0
            Next
        End If
    End Sub
    ''' <summary>
    ''' Crea las nuevos columnas en el Excel.
    ''' </summary>
    ''' <param name="nombrecolumna">nombre de la columna</param>
    ''' <param name="condicion">condicion de busqueda</param>
    ''' <remarks></remarks>
    Public Sub CreacionColumnasExcel(ByRef NombreColumna As String, ByRef fechaI As DateTime, ByRef fechaF As DateTime, ByRef Condicion As String)
        Dim Lector1 As DataTable = New DataTable
        Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim j As Integer = 0
        Dim Strsql As String = ""
        Dim Strsql1 As String = ""
        Dim Num As String = ""
        Dim i As Integer = 0
        Dim conceptoActual As String = ""
        Dim Agrupacion As Integer = 0
        Dim valor As String = ""
        Dim LectorGenerico As DataTable = New DataTable

        Strsql = "Select Distinct '" & NombreColumna & "' as Grupo" & vbCrLf
        Strsql += ",TblConceptosNom.StrDescripcion as DescripcionConcepto" & vbCrLf
        Strsql += ",TblConceptosNom.StrIdConcepto as Codigo" & vbCrLf
        Strsql += ",TblGruposUGPP.StrDescripcion as TipoPagoUGPP" & vbCrLf
        Strsql += ",TblGruposUGPP.StrIdGrupoUGPP as CodigoGrupo" & vbCrLf
        If Cl_VariablesGlobales.ModoActual = 1 Then
            Strsql += ",TblParametrosContabilidadNom.StrCuentaNIIF as NumeroCuenta" & vbCrLf
        Else
            Strsql += ",TblParametrosContabilidadNom.StrCuentaPCGA as NumeroCuenta" & vbCrLf
        End If
        Strsql += ",'' as Cuentas" & vbCrLf
        Strsql += ",TblGruposUGPP.IntAgrupa as Agrupa" & vbCrLf
        Strsql += "From TblLiquidacion" & vbCrLf
        Strsql += "Left Join TblConceptosNom ON TblConceptosNom.StrIdConcepto=TblLiquidacion.StrConcepto" & vbCrLf
        Strsql += "Left Join TblGruposUGPP ON TblConceptosNom.StrGrupoUGPP=TblGruposUGPP.StrIdGrupoUGPP" & vbCrLf
        Strsql += "Left Join TblParametrosContabilidadNom ON TblLiquidacion.IntEmpresa = TblParametrosContabilidadNom.IntEmpresa AND "
        Strsql += "TblLiquidacion.StrConcepto = TblParametrosContabilidadNom.StrConcepto" & vbCrLf
        If Cl_VariablesGlobales.ModoActual = 1 Then
            Strsql += "left join TblPlanContableNIIF as PlanContable ON TblParametrosContabilidadNom.Intempresa = PlanContable.Intempresa and PlanContable.StrIdCuenta=TblParametrosContabilidadNom.StrCuentaNIIF" & vbCrLf
        Else
            Strsql += "left join TblPlanContablePCGA as PlanContable ON TblParametrosContabilidadNom.Intempresa = PlanContable.Intempresa and PlanContable.StrIdCuenta=TblParametrosContabilidadNom.StrCuentaPCGA" & vbCrLf
        End If
        Strsql += "Left Join TblCalendarioNom ON TblCalendarioNom.IntAno=TblLiquidacion.IntAno AND TblCalendarioNom.IntPeriodo=TblLiquidacion.IntPeriodo" & vbCrLf
        Strsql += "Where TblLiquidacion.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And TblLiquidacion.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += Condicion & vbCrLf
        Strsql += "And TblCalendarioNom.intmes IN(" & GetNumeroMeses(fechaI, fechaF) & ")" & vbCrLf
        Strsql += " And  TblConceptosNom.IntTipoConcepto = 1 " & vbCrLf
        Strsql += "And TblGruposUGPP.StrIdGrupoUGPP <> '0'  " & vbCrLf
        Strsql += "Order By Codigo" & vbCrLf


        LectorConceptosPagados = Cmd.SelectSqlDataSet(Strsql, "TB2").Tables("TB2")
        LectorGenerico = LectorConceptosPagados

        If LectorGenerico.Rows.Count > 0 Then
            conceptoActual = LectorGenerico.Rows(0)("DescripcionConcepto")
            Agrupacion = LectorGenerico.Rows(0)("Agrupa")
            For j = 0 To LectorGenerico.Rows.Count - 1
                'valida si el grupo tiene agrupamiento o no
                If Agrupacion = 0 Then
                    If conceptoActual = LectorGenerico.Rows(j)("DescripcionConcepto") Then
                        If valor.Length = 0 Then
                            valor = LectorGenerico.Rows(j)("NumeroCuenta")
                        Else
                            valor += "-" & LectorGenerico.Rows(j)("NumeroCuenta")
                        End If

                        'valida si la cuenta ya existe en la lista 
                        If valor.Contains("-") Then

                            If LectorGenerico.Rows(i)("Cuentas").Contains(LectorGenerico.Rows(j)("NumeroCuenta")) = False Then
                                LectorGenerico.Rows(i)("Cuentas") = LectorGenerico.Rows(i)("Cuentas") & ";" & LectorGenerico.Rows(j)("NumeroCuenta")
                            End If
                        Else
                            LectorGenerico.Rows(i)("Cuentas") = valor
                        End If
                    Else
                        valor = ""
                        conceptoActual = LectorGenerico.Rows(j)("DescripcionConcepto")
                        If LectorGenerico.Rows(j)("NumeroCuenta").ToString() <> "" Then
                            valor = LectorGenerico.Rows(j)("NumeroCuenta")
                        End If
                        i = j
                        LectorGenerico.Rows(i)("Cuentas") = valor
                    End If
                Else
                    If valor.Length = 0 Then
                        Try
                            valor = LectorGenerico.Rows(j)("NumeroCuenta")
                        Catch ex As Exception
                            Dim Mensaje As String = ""
                            Mensaje = "Revisar la cuenta del Concepto  " & LectorGenerico.Rows(i)("Codigo") & " , es nula, no hay parametrizacion contable"
                            Cl_FuncionesForms.MensajeCritico(Mensaje)
                        End Try

                    Else
                        valor += "-" & LectorGenerico.Rows(j)("NumeroCuenta")
                    End If

                    'valida si la cuenta ya existe en la lista 
                    If valor.Contains("-") Then

                        If LectorGenerico.Rows(i)("Cuentas").Contains(LectorGenerico.Rows(j)("NumeroCuenta")) = False Then
                            LectorGenerico.Rows(i)("Cuentas") = LectorGenerico.Rows(i)("Cuentas") & "-" & LectorGenerico.Rows(j)("NumeroCuenta")
                        End If
                    Else
                        LectorGenerico.Rows(i)("Cuentas") = valor
                    End If

                End If
            Next
            'borra los registros que tengan datos con null
            For j = 0 To LectorGenerico.Rows.Count - 1
                If j > LectorGenerico.Rows.Count - 1 Then
                    Exit For
                Else
                    If LectorGenerico.Rows(j)("Cuentas").ToString() = "" Then
                        If LectorGenerico.Rows(j)("NumeroCuenta").ToString() = "" Then
                            Dim men As String = ""
                            men = "Revisar la cuenta del Concepto  " & LectorGenerico.Rows(j)("Codigo") & " , no hay parametrización contable"
                            Cl_FuncionesForms.MensajeAdvierte(men)
                        End If

                        LectorGenerico.Rows.RemoveAt(j)
                        j = j - 1
                    End If
                End If

            Next
        End If



    End Sub
    ''' <summary>
    ''' Carga la información para el informe de 02_PF-FOR-010_REQ_INF_NOMINA_COMPENSACIONES.
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function CargarCompensaciones(ByRef fechaI As DateTime, ByRef fechaF As DateTime) As DataTable
        Dim Strsql As String
        Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim Cmd1 As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim J As Integer = 0
        Dim i As Integer = 0

        Strsql = "Select TblEmpleados.StrCondicionEspecial as 'Condición Especial'" & vbCrLf
        Strsql += ",TblPlu2.StrRiesgoAFP as RiesgoAFP" & vbCrLf
        Strsql += ",TblEmpleados.StrTipoId as 'Tipo documento'" & vbCrLf
        Strsql += ",TblEmpleados.StrIdEmpleado as Documento" & vbCrLf
        Strsql += ",case when TblPlu2.StrEmpleado=TblEmpleados.StrIdEmpleado then TblEmpleados.StrTipoId else TblEmpleados.StrTipoIdAnt end as 'Tipo Documento(pago de aportes)'" & vbCrLf
        Strsql += ",case when TblPlu2.StrEmpleado=TblEmpleados.StrIdEmpleado then TblEmpleados.StrIdEmpleado else TblEmpleados.StrIdentificacionAnt end as 'Documento(pago de aportes)'" & vbCrLf
        Strsql += ",TblEmpleados.StrNombre as Nombre" & vbCrLf
        Strsql += ",TblCargos.StrNombre as Cargo" & vbCrLf
        Strsql += ",TblEmpleadosContratos.datFecIngreso as 'Fecha Vinculacion'" & vbCrLf
        Strsql += ",case when TblPlu2.RET='X' then TblEmpleadosContratos.datFecRetiro else NULL end as 'Fecha Retiro'" & vbCrLf
        Strsql += ",TblPlu2.intano as 'Año Nomina'" & vbCrLf
        Strsql += ",TblPlu2.intmes as 'Mes Nomina'" & vbCrLf
        Strsql += ",TblPlu2.IntDiasLaborales as 'Días Mes'" & vbCrLf
        Strsql += ",TblPlu2.IntContrato as contrato " & vbCrLf
        Strsql += "From TblEmpleados" & vbCrLf
        Strsql += "Left Join TblEmpleadosContratos on TblEmpleadosContratos.StrEmpleado=TblEmpleados.StrIdEmpleado" & vbCrLf
        Strsql += "Left Join TblPlu2 on TblPlu2.StrEmpleado =TblEmpleados.StrIdEmpleado and TblEmpleadosContratos.IntContrato= TblPlu2.IntContrato" & vbCrLf
        Strsql += "Left Join TblCargos on TblEmpleadosContratos.StrCargo=TblCargos.StrIdCargo" & vbCrLf
        Strsql += "Where TblPlu2.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And TblPlu2.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And TblPlu2.IntMes IN(" & GetNumeroMeses(fechaI, fechaF) & ")" & vbCrLf
        Strsql += "And TblPlu2.SLN IS null" & vbCrLf
        Strsql += "order by TblEmpleados.StrIdEmpleado,TblPlu2.intmes" & vbCrLf

        LectorCompensaciones = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
        If LectorCompensaciones.Rows.Count > 0 Then

            PagosIBC(LectorCompensaciones, fechaI, fechaF)
            NovedadesCompensacion(LectorCompensaciones, fechaI, fechaF)
            PagosCompensacionExtraordinaria(LectorCompensaciones, fechaI, fechaF)
            VacacionesCompensacion(LectorCompensaciones, fechaI, fechaF)
            PagosNoIBC(LectorCompensaciones, fechaI, fechaF)
            TotalCompensaciones(LectorCompensaciones, fechaI, fechaF)

        End If

        Return LectorCompensaciones
    End Function
    ''' <summary>
    ''' Carga la informacion de los pagos NO incluidos en las IBC
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function CargarPagosNoIncluidos(ByRef fechaI As DateTime, ByRef fechaF As DateTime) As DataTable
        Dim Strsql As String
        Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim Cmd1 As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim j As Integer = 0

        Strsql = "Select TblConceptosNom.StrDescripcion as 'Nombre Concepto'" & vbCrLf
        Strsql += ",TblConceptosNom.StrDescripcionPago as Observaciones" & vbCrLf
        Strsql += ",TblConceptosNom.intFormaliquida as Forma" & vbCrLf
        Strsql += ",'' as Descipcion" & vbCrLf
        Strsql += ",TblConceptosNom.StrPeriodicidad as Periodicidad" & vbCrLf
        Strsql += ",TblConceptosNom.StrBeneficiarioPago as Beneficiarios" & vbCrLf
        Strsql += "From TblLiquidacion" & vbCrLf
        Strsql += "Left Join TblConceptosNom on TblConceptosNom.StrIdConcepto=TblLiquidacion.StrConcepto" & vbCrLf
        Strsql += "Left Join TblCalendarioNom on TblCalendarioNom.IntEmpresa=TblLiquidacion.IntEmpresa and TblCalendarioNom.IntAno=TblLiquidacion.IntAno and TblCalendarioNom.IntPeriodo=TblLiquidacion.IntPeriodo" & vbCrLf
        Strsql += "Left Join TblEmpleados on TblEmpleados.StrIdEmpleado=TblLiquidacion.StrEmpleado" & vbCrLf
        Strsql += "Where TblLiquidacion.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And TblLiquidacion.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And TblConceptosNom.StrGrupoUGPP='23'" & vbCrLf
        Strsql += "And TblCalendarioNom.IntMes IN(" & GetNumeroMeses(fechaI, fechaF) & ")" & vbCrLf
        Strsql += "Group By TblConceptosNom.StrDescripcion,TblConceptosNom.StrDescripcionPago,TblConceptosNom.intFormaliquida,TblConceptosNom.StrPeriodicidad,TblConceptosNom.StrBeneficiarioPago" & vbCrLf
        Strsql += "order by TblConceptosNom.StrDescripcion" & vbCrLf

        LectorNoIncluidos = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        If LectorNoIncluidos.Rows.Count > 0 Then
            For j = 0 To LectorNoIncluidos.Rows.Count - 1
                Dim posicion As Integer = j
                Dim codigo As Integer = LectorNoIncluidos.Rows(j)("Forma")
                DescripcionCampos("TipoLiquidacion", codigo, LectorNoIncluidos, posicion, "Descipcion")

            Next
        End If
        Return LectorNoIncluidos

    End Function
    ''' <summary>
    ''' Obtiene la descipción del campo que se encuentra en una lista fija
    ''' </summary>
    ''' <param name="NomLista">Nombre de la lista</param>
    ''' <param name="Cod">Codigo de la lista</param>
    ''' <param name="Lector">Tabla Principal</param>
    ''' <param name="posicion">Posicioón de la tabla principal</param>
    ''' <param name="NomCampo">Nombre de la columna que tendra la descipción</param>
    ''' <remarks></remarks>
    Public Sub DescripcionCampos(ByRef NomLista As String, ByRef Cod As Integer, ByVal Lector As DataTable, ByRef posicion As Integer, ByRef NomCampo As String)
        Dim datos As Cl_Tabla() = Nothing
        datos = Cl_Funciones.GetDatosFijos(NomLista)

        For Each item As Cl_Tabla In datos
            If item IsNot Nothing Then
                Dim codigolista As String = item.Codigo
                If codigolista = Cod.ToString() Then
                    Lector.Rows(posicion)(NomCampo) = item.Descripcion
                End If
            End If
        Next
    End Sub
    ''' <summary>
    ''' Carga las dias totales para el informe de 02_PF-FOR-010_REQ_INF_NOMINA_COMPENSACIONES.
    ''' </summary>
    ''' <param name="Origen">fuente de datos</param>
    ''' <param name="fechaI">fecha inicial</param>
    ''' <param name="fechaF">fecha final</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function TotalCompensaciones(ByVal Origen As DataTable, ByRef fechaI As DateTime, ByRef fechaF As DateTime) As DataTable
        Dim Strsql As String
        Dim Lector As DataTable = New DataTable
        Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim Cmd1 As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim i As Integer = 0

        CreaColumnas(New DataTable, "Días Totales", Origen)

        For i = 0 To Origen.Rows.Count - 1
            Strsql = "Select TblEmpleados.StrCondicionEspecial as 'Condición Especial'" & vbCrLf
            Strsql += ",TblPlu2.StrRiesgoAFP as RiesgoAFP" & vbCrLf
            Strsql += ",TblEmpleados.StrTipoId as 'Tipo documento'" & vbCrLf
            Strsql += ",TblEmpleados.StrIdEmpleado as Documento" & vbCrLf
            Strsql += ",case when TblPlu2.StrEmpleado=TblEmpleados.StrIdEmpleado then TblEmpleados.StrTipoId else TblEmpleados.StrTipoIdAnt end as 'Tipo Documento(pago de aportes)'" & vbCrLf
            Strsql += ",case when TblPlu2.StrEmpleado=TblEmpleados.StrIdEmpleado then TblEmpleados.StrIdEmpleado else TblEmpleados.StrIdentificacionAnt end as 'Documento(pago de aportes)'" & vbCrLf
            Strsql += ",TblEmpleados.StrNombre as Nombre" & vbCrLf
            Strsql += ",TblCargos.StrNombre as Cargo" & vbCrLf
            Strsql += ",TblEmpleadosContratos.datFecIngreso as 'Fecha Vinculacion'" & vbCrLf
            Strsql += ",case when TblPlu2.RET='X' then TblEmpleadosContratos.datFecRetiro else NULL end as 'Fecha Retiro'" & vbCrLf
            Strsql += ",TblPlu2.intano as 'Año Nomina'" & vbCrLf
            Strsql += ",TblPlu2.intmes as 'Mes Nomina'" & vbCrLf
            Strsql += ",TblPlu2.IntDiasLaborales as 'Días Mes'" & vbCrLf
            Strsql += ",TblPlu2.IntDiasLaborales+TblPlu2.IntDiasIncapacidad+TblPlu2.IntHorasLr+" & Origen.Rows(i)("Días LNR") & "+TblPlu2.IntDiasVacaciones as 'Totales'" & vbCrLf
            Strsql += "From TblEmpleados" & vbCrLf
            Strsql += "Left Join TblEmpleadosContratos on TblEmpleadosContratos.StrEmpleado=TblEmpleados.StrIdEmpleado" & vbCrLf
            Strsql += "Left Join TblPlu2 on TblPlu2.StrEmpleado =TblEmpleados.StrIdEmpleado and TblEmpleadosContratos.IntContrato= TblPlu2.IntContrato" & vbCrLf
            Strsql += "Left Join TblCargos on TblEmpleados.StrCargo=TblCargos.StrIdCargo" & vbCrLf
            Strsql += "Where TblPlu2.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And TblPlu2.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And TblPlu2.StrEmpleado='" & Origen.Rows(i)("Documento") & "'" & vbCrLf
            Strsql += "And TblPlu2.IntMes IN(" & Origen.Rows(i)("Mes Nomina") & ")" & vbCrLf
            Strsql += "And TblPlu2.SLN IS null" & vbCrLf
            Strsql += "And TblPlu2.IntContrato=" & Origen.Rows(i)("contrato") & vbCrLf
            Strsql += "order by TblEmpleados.StrIdEmpleado,TblPlu2.intmes" & vbCrLf

            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
            If Lector.Rows.Count > 0 Then
                Try
                    Origen.Rows(i)("Días Totales") = Lector.Rows(0)("Totales")
                Catch ex As Exception
                    Cl_Funciones.DesplegarError(ex)
                End Try


            End If

        Next
        Return LectorCompensaciones
    End Function
    ''' <summary>
    ''' Carga las Prestaciones Sociales pagadas del mes (Cesantias,Intereses a las Cesantías y Prima de Servicios)
    ''' </summary>
    ''' <param name="Lector"></param>
    ''' <remarks></remarks>
    Public Sub PrestacionesSociales(ByVal Lector As DataTable, ByRef fechaI As DateTime, ByRef fechaF As DateTime)
        Dim Strsql As String = ""
        'Carga la información de las Cesantias del Mes
        Strsql += "And TblConceptosNom.StrGrupoUGPP=24" & vbCrLf

        Dim Strsql1 As String = ""
        'Carga la información de los Intereses a las Cesantías del Mes
        Strsql1 += "And TblConceptosNom.StrGrupoUGPP=25" & vbCrLf

        Dim Strsql2 As String = ""
        'Carga la información de la Prima de Servicios del Mes
        Strsql2 += "And TblConceptosNom.StrGrupoUGPP=26" & vbCrLf
        Dim i As Integer = 0

        If Lector.Rows.Count > 0 Then
            CreacionColumnasExcel("Cesantias", fechaI, fechaF, Strsql)
            CreaColumnas(LectorCesantias, "Cesantias", Lector)
            CreacionColumnasExcel("ICesantias", fechaI, fechaF, Strsql1)
            CreaColumnas(LectorICesantias, "ICesantias", Lector)
            CreacionColumnasExcel("Prima", fechaI, fechaF, Strsql2)
            CreaColumnas(LectorPrima, "Prima", Lector)
            For i = 0 To LectorSaldos.Rows.Count - 1
                Dim posicion As Integer = i
                'Carga la información de las Cesantias
                Cargardatos("Cesantias", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql, Lector, False, Lector.Rows(i)("contrato"))

                'Carga la información de los Intereses a las Cesantías
                Cargardatos("ICesantias", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql1, Lector, False, Lector.Rows(i)("contrato"))

                'Carga la información de la Prima de Servicios
                Cargardatos("Prima", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql2, Lector, False, Lector.Rows(i)("contrato"))
            Next
        End If
    End Sub
    ''' <summary>
    ''' Carga las Otros Pagos del mes (Indemnizaciones Laborales,Auxilio Transporte y Dotaciones)
    ''' </summary>
    ''' <param name="Lector"></param>
    ''' <remarks></remarks>
    Public Sub OtrosPagos(ByVal Lector As DataTable, ByRef fechaI As DateTime, ByRef fechaF As DateTime)
        Dim Strsql As String = ""
        'Carga la información de las Indemnizaciones Laborales del Mes
        Strsql += "And TblConceptosNom.StrGrupoUGPP=27" & vbCrLf

        Dim Strsql1 As String = ""
        'Carga la información de los Auxilio Transporte del Mes
        Strsql1 += "And TblConceptosNom.StrGrupoUGPP=28" & vbCrLf

        Dim Strsql2 As String = ""
        'Carga la información de las Dotaciones del Mes
        Strsql2 += "And TblConceptosNom.StrGrupoUGPP=29" & vbCrLf
        Dim i As Integer = 0

        If Lector.Rows.Count > 0 Then
            CreacionColumnasExcel("Indemnizacion", fechaI, fechaF, Strsql)
            CreaColumnas(LectorIndemnizacion, "Indemnizacion", Lector)
            CreacionColumnasExcel("AuxilioTransporte", fechaI, fechaF, Strsql1)
            CreaColumnas(LectorAuxilioTransporte, "AuxilioTransporte", Lector)
            CreacionColumnasExcel("Dotaciones", fechaI, fechaF, Strsql2)
            CreaColumnas(LectorDotacion, "Dotaciones", Lector)
            For i = 0 To LectorSaldos.Rows.Count - 1
                Dim posicion As Integer = i
                'Carga la información de las Indemnizaciones Laborales del Mes
                Cargardatos("Indemnizacion", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql, Lector, False, Lector.Rows(i)("contrato"))

                'Carga la información de los Auxilio Transporte del Mes
                Cargardatos("AuxilioTransporte", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql1, Lector, False, Lector.Rows(i)("contrato"))

                'Carga la información de las Dotaciones del Mes
                Cargardatos("Dotaciones", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql2, Lector, False, Lector.Rows(i)("contrato"))
            Next
        End If
    End Sub
    ''' <summary>
    ''' Carga la información de los beneficios adicionales que recibe el trabajador, pagados por el empleador
    ''' </summary>
    ''' <param name="Lector"></param>
    ''' <remarks></remarks>
    Public Sub BeneficiosAdicionales(ByVal Lector As DataTable, ByRef fechaI As DateTime, ByRef fechaF As DateTime)
        Dim Strsql As String = ""
        Dim i As Integer = 0

        Strsql += "And TblConceptosNom.StrGrupoUGPP=30" & vbCrLf

        If Lector.Rows.Count > 0 Then
            CreacionColumnasExcel("Beneficios", fechaI, fechaF, Strsql)
            CreaColumnas(LectorBeneficios, "Beneficios", Lector)
            For i = 0 To Lector.Rows.Count - 1
                Dim posicion As Integer = i

                Cargardatos("Beneficios", posicion, Lector.Rows(i)("Documento"), Lector.Rows(i)("Mes Nomina"), Strsql, Lector, True, Lector.Rows(i)("contrato"))

            Next

        End If
    End Sub


#End Region

#Region "Funciones Fecha"
    ''' <summary>
    ''' Obtiene los meses que se estan consultado por medio de un rango de fechas
    ''' </summary>
    ''' <param name="fechaI">Fecha Inicial</param>
    ''' <param name="fechaF">Fecha Final</param>
    ''' <returns>Lista de Meses Concatenados.</returns>
    ''' <remarks></remarks>
    Public Function GetNumeroMeses(ByRef fechaI As DateTime, ByRef fechaF As DateTime) As String
        Dim meses As String = ""
        Dim mesI As Integer
        Dim mesF As Integer
        Dim j As Integer = 0
        Dim periodo As String = ""

        mesI = Cl_FuncionesFecha.Mes(fechaI)
        mesF = Cl_FuncionesFecha.Mes(fechaF)

        For j = mesI To mesF
            If j = mesF Then
                meses = meses + j.ToString()
            Else
                meses = meses + j.ToString() + ","
            End If
        Next

        Return meses

    End Function
    ''' <summary>
    ''' Optiene los periodos de acuerdo a un rango de fechas.
    ''' </summary>
    ''' <param name="fechaI">Fecha inicial</param>
    ''' <param name="fechaF">Fecha Final</param>
    ''' <returns>lista de periodos concatenados.</returns>
    ''' <remarks></remarks>
    Public Function GetNumeroPerirodo(ByRef fechaI As DateTime, ByRef fechaF As DateTime) As String
        Dim meses As String = ""
        Dim mesI As Integer
        Dim mesF As Integer
        Dim Strsql As String
        Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim Lector As DataTable = New DataTable
        Dim j As Integer = 0
        Dim periodo As String = ""

        mesI = Cl_FuncionesFecha.Mes(fechaI)
        mesF = Cl_FuncionesFecha.Mes(fechaF)

        Strsql = "Select IntPeriodo as Periodo" & vbCrLf
        Strsql += "From TblCalendarioNom" & vbCrLf
        Strsql += "Where IntAno = " & Cl_FuncionesFecha.Ano4(fechaI) & vbCrLf
        Strsql += "And IntMes IN( " & GetNumeroMeses(fechaI, fechaF) & ")" & vbCrLf
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        If Lector.Rows.Count > 0 Then

            For j = 0 To Lector.Rows.Count - 1
                If j = Lector.Rows.Count - 1 Then
                    periodo = periodo + Lector.Rows(j)("Periodo").ToString()
                Else
                    periodo = periodo + Lector.Rows(j)("Periodo").ToString() + ","
                End If
            Next

        End If
        Return periodo
    End Function
#End Region

#Region "Exportación a Excel"

    ''' <summary>
    ''' exporta la informacion a la segunda hoja del informe de  nomina saldas a Excel
    ''' </summary>
    ''' <param name="Tabla">fuente de datos</param>
    ''' <param name="archivo">ruta el archivo a exportar</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function ExportarDataTableAExcelnomina(Tabla As DataTable, archivo As String) As Boolean
        Dim j As Integer = 0
        Dim i As Integer = 0
        Dim GrUGPP As String
        Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)

        Dim ArOrigen As String

        Try
            'Creamos las variables
            Dim exApp As New Microsoft.Office.Interop.Excel.Application
            Dim exLibro As Microsoft.Office.Interop.Excel.Workbook
            Dim exHoja As Microsoft.Office.Interop.Excel.Worksheet
            ArOrigen = My.Application.Info.DirectoryPath & "\UGPP V2" & ".xlsx"

            '
            ' Create an invisible Excel instance.
            '
            ' Open a previously created worksheet that has most
            ' of the desired formatting already. Save this template
            ' as a new file so as not to destroy it.
            '
            exApp = CreateObject("EXCEL.APPLICATION")
            Try
                If Dir(archivo) <> "" Then
                    Kill(archivo)
                End If
            Catch ex As Exception
                Cl_FuncionesForms.MensajeCritico("Revisar Archivo    " & archivo)
                Exit Function
            End Try
            exApp.Workbooks.Open(Filename:=ArOrigen, ReadOnly:=False, IgnoreReadOnlyRecommended:=True)

            exHoja = exApp.ActiveSheet
            exLibro = exApp.ActiveWorkbook
            exLibro.SaveAs(Filename:=archivo, Password:="")

            'Hoja1 Formulario 7001 Aportante
            exHoja = exLibro.Sheets.Item(1)
            With exHoja
                .Range("C4").Value = Cl_FuncionesBD.GetEmpresaCampoString("StrNit")
                .Range("C5").Value = Cl_VariablesGlobales.FechaFinal
                .Range("C11").Value = Cl_FuncionesBD.GetEmpresaCampoString("StrTipoId")
                .Range("D11").Value = Cl_FuncionesBD.GetEmpresaCampoString("StrNit")
                .Range("E11").Value = Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa")
                .Range("F11").Value = Cl_FuncionesBD.GetEmpresaCampoString("IntNaturalezaJuridica")
                .Range("G11").Value = Cl_FuncionesBD.GetEmpresaCampoInteger("IntTipoAportante")

                If Cl_FuncionesBD.GetEmpresaCampoString("IntResp35") = 1 Then
                    .Range("H11").Value = "SI"
                Else
                    .Range("H11").Value = "NO"
                End If
                .Columns("E:E").AutoFit()
            End With

            'Hoja2 Formulario 7003 Conceptos
            exHoja = exLibro.Sheets.Item(2)
            With exHoja
                .Range("C4").Value = Cl_FuncionesBD.GetEmpresaCampoString("StrNit")
                .Range("C5").Value = Cl_VariablesGlobales.FechaFinal

                'Crea los conceptos con el respectivo tipo de pago y cuentas contables
                If LectorConceptosPagados.Rows.Count > 0 Then
                    For j = LectorConceptosPagados.Rows.Count - 1 To 0 Step -1
                        'Inserta una nueva fila en las coordenadas indicadas
                        .Range("12:12").Insert(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftDown, .Range("A11"))
                        'Copia la informacion de la fila anterior y la pega en la nueva
                        .Range("11:11").Copy(.Range("12:12"))
                        'ingresa la informacion en la nueva fila
                        GrUGPP = LectorConceptosPagados.Rows(j)("TipoPagoUGPP")
                        .Range("F12").Value = "2 TP NO Salarial"

                        'Se valida el grupo UGGPP para colocarle la clasificacion en caso de ser no Salarial
                        Select Case GrUGPP
                            Case "Mera liberalidad"
                                .Range("G12").Value = "1 " & GrUGPP
                            Case "Pacto colectivo"
                                .Range("G12").Value = "2 " & GrUGPP
                            Case "Contrato"
                                .Range("G12").Value = "3 " & GrUGPP
                            Case "Otrosi"
                                .Range("G12").Value = "4 " & GrUGPP
                        End Select

                        'Se agrega el nombre del grupo para 
                        If .Range("G12").Value = "" Then
                            .Range("F12").Value = LectorConceptosPagados.Rows(j)("CodigoGrupo") & " " & GrUGPP
                        End If

                        .Range("E12").Value = LectorConceptosPagados.Rows(j)("Cuentas")
                        .Range("E12").Value = Replace(.Range("E12").Value, Chr(10), "")
                        .Range("E12").HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft
                        .Range("D12").Value = LectorConceptosPagados.Rows(j)("DescripcionConcepto")
                        .Range("B12").Value = ("FILA_" & j + 1)
                        .Range("A12").Value = j + 1
                    Next
                End If
                .Range("11:11").Delete(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftDown)
                .Columns("D:G").AutoFit
            End With

            'Hoja3 Formulario 7002 Nomina
            exHoja = exLibro.Sheets.Item(3)
            With exHoja
                .Range("C4").Value = Cl_FuncionesBD.GetEmpresaCampoString("StrNit")
                .Range("C5").Value = Cl_VariablesGlobales.FechaFinal
                'inserta en las columnas el primer y ultimo concepto de la tabla
                If LectorConceptosPagados.Rows.Count > 0 Then
                    For j = 0 To LectorConceptosPagados.Rows.Count - 1
                        If j = 0 Then
                            .Range("AO10").Value = ("CONCEPTO 1")
                        End If
                        If j = LectorConceptosPagados.Rows.Count - 1 And j <> 0 Then
                            .Range("AQ10").Value = ("CONCEPTO " & j + 1)
                        End If
                    Next
                End If

                'Si solo hay 1 concepto liquidado, se elimina la ultima columna que esta vacia
                If LectorConceptosPagados.Rows.Count = 1 Then
                    .Range("AP:AP").Delete(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftToRight)
                End If

                'inserta las columnas con todos los conceptos liquidados
                If LectorConceptosPagados.Rows.Count > 0 Then
                    'Variable para controlar el numero del concepto
                    i = (LectorConceptosPagados.Rows.Count * 4) + 272
                    For j = LectorConceptosPagados.Rows.Count - 2 To 1 Step -1
                        .Range("AQ9").Value = i
                        'Inserta una nueva columna en las coordenadas indicadas
                        .Range("AQ:AQ").Insert(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftToRight, .Range("AQ1"))
                        'Copia la informacion de la columna anterior y la pega en la nueva
                        .Range("AP:AP").Copy(.Range("AQ:AQ"))
                        'ingresa la informacion en la nueva columna
                        i -= 4
                        .Range("AQ9").Value = i
                        .Range("AQ10").Value = ("CONCEPTO " & j + 1)
                    Next
                    .Columns("AO:GI").AutoFit
                End If

                .Range("AP:AP").Delete(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftToRight)

                If LectorConceptosPagados.Rows.Count = 2 Then
                    .Range("AP9").Value = i
                End If

                'Se llena el informe con la informacion de los empleados
                'Primera fila
                Dim filaExcel As Integer = 12
                Dim filaTabla As Integer = 0

                Dim DtDiasCero As DataTable = New DataTable

                'Se crea tabla con los empleados que tengan los dias reportados en 0
                If Tabla.Select("IntTotalDias = 0").Length > 0 Then
                    DtDiasCero = Tabla.Select("IntTotalDias = 0").CopyToDataTable
                End If

                For Each row As DataRow In Tabla.Rows
                    'Se valida si el empleado tiene total de dias reportados en 0 y se cambian los valores de las novedades al mes anterior
                    diasReportadosCero(Tabla, DtDiasCero, filaTabla)

                    ' Primera columna
                    Dim columna As Integer = 1

                    'Inserta una nueva fila en las coordenadas indicadas
                    .Range(String.Format("A{0}:ZZ{0}", filaExcel)).Insert(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftDown)

                    For Each dc As DataColumn In Tabla.Columns

                        If (dc.ColumnName <> "Forma" And dc.ColumnName <> "Contrato" And dc.ColumnName <> "IntEmpresa") Then

                            Select Case columna
                                Case 1
                                    .Cells(filaExcel, columna) = (filaExcel - 11)
                                Case 2
                                    .Cells(filaExcel, columna) = "FILA_" & (filaExcel - 11)
                                Case Else
                                    .Cells(filaExcel, columna) = row(dc.ColumnName)
                            End Select
                            ' Siguiente columna
                            columna += 1
                        End If
                    Next
                    'Elimina los dias de huelga cuando se tiene licencia no remunerada
                    If (.Range("AA" & filaExcel).Value) <> 0 Then
                        .Range("AC" & filaExcel).Value = ""
                    End If
                    'Si el total de dias reportados es 0, elimina la fila ingresada
                    If .Range("AD" & filaExcel).Value = 0 Then
                        .Range("A" & filaExcel & ":ZZ" & filaExcel).Delete(Microsoft.Office.Interop.Excel.XlDeleteShiftDirection.xlShiftUp)
                        filaExcel -= 1
                    End If
                    ' Siguiente fila
                    filaExcel += 1
                    filaTabla += 1
                Next

                'borra la primera y la ultima fila
                .Range("A11:ZZ11").Delete(Microsoft.Office.Interop.Excel.XlDeleteShiftDirection.xlShiftUp)
                .Range(filaExcel - 1 & ":" & filaExcel - 1).Delete(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftToRight)
                .Range(String.Format("A{0}:ZZ{0}", filaExcel)).Delete(Microsoft.Office.Interop.Excel.XlDeleteShiftDirection.xlShiftUp)
                '.Range("A21").Value = "Celdas para Ingresar la Información"
                ' Autoajustamos el ancho de todas las columnas utilizadas.
                .Columns("C:Z").AutoFit()
                exLibro.Worksheets(1).Activate
                exLibro.Activate()
            End With
            exLibro.Save()
            exLibro.Saved = True
            exApp.WindowState = Microsoft.Office.Interop.Excel.XlWindowState.xlMaximized
            exApp.Visible = True


        Catch ex As Exception
            MessageBox.Show(" ERROR : " & ex.Message & " --UtilForm.ExportarDataTableAExcel", "Administrador", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ExportarDataTableAExcelnomina = False
        End Try
    End Function
    ''' <summary>
    ''' Valida si un empleado tiene total dias reportados en 0 y cambia el valor de las novedades al mes anterior 
    ''' </summary>
    Sub diasReportadosCero(ByVal Tabla As DataTable, ByVal DtDiasCero As DataTable, ByVal filaTabla As Integer)
        Dim Indice As Integer
        Dim DtEmpleado As DataTable = New DataTable
        Dim empleadoProcesado As String = String.Empty
        Dim empleadoAnterior As String
        Dim qryEmpleado As String

        Try
            empleadoAnterior = empleadoProcesado
            empleadoProcesado = Tabla.Rows(filaTabla)("StrEmpleado")

            If empleadoProcesado = empleadoAnterior Then
                Exit Sub
            End If

            ' Se valida si el empleado tiene dias reportados en 0, si no retorna -1
            Indice = buscarValorEnFila(DtDiasCero, empleadoProcesado, "StrEmpleado")

            If Indice = -1 Then
                Exit Sub
            End If

            qryEmpleado = "StrEmpleado = " & "'" & DtDiasCero.Rows(Indice)("StrEmpleado") & "'"
            'Se crea tabla con todos los registro que tenga el empleado en la tabla principal
            DtEmpleado = Tabla.Select(qryEmpleado).CopyToDataTable
            ' Se valida cual es el registro que tiene los dias reportados en 0, si no retorna -1
            Indice = buscarValorEnFila(DtEmpleado, "0", "IntTotalDias")

            If Indice = -1 Then
                Exit Sub
            End If

            Dim columnaEmpleado As Integer
            'Se recorren las columnas para encontrar cual es el valor diferente de 0
            'Unicamente se recorren las columnas de los conceptos
            For columnaEmpleado = 42 To DtEmpleado.Columns.Count - 1
                If (DtEmpleado.Rows(Indice)(columnaEmpleado) <> 0) Then
                    ' Se valida si el registro anterior pertenece al mismo empleado, para pegar el valor de la novedad en dicho registro
                    If Tabla.Rows(filaTabla + (Indice - 1))("StrEmpleado") = empleadoProcesado Then
                        Tabla.Rows(filaTabla + (Indice - 1))(columnaEmpleado) += CInt(DtEmpleado.Rows(Indice)(columnaEmpleado))
                    End If
                End If
            Next
        Catch ex As Exception

        End Try
    End Sub
    ''' <summary>
    ''' Retorna la fila en la que se encuentra el valor buscado en un datatable.
    ''' Si no se encuentra el valor retorna -1
    ''' </summary>
    Function buscarValorEnFila(ByVal Tabla As DataTable, ByVal valorBuscado As String, ByVal columna As String) As Integer
        Dim i = 0

        For i = 0 To Tabla.Rows.Count - 1
            'Se valida si el empleado se encuentra en la tabla de empleados con total dias en 0
            If valorBuscado = Tabla.Rows(i)(columna) Then
                Return i
            End If
        Next
        Return -1
    End Function
    ''' <summary>
    ''' exporta la información a la tercera pestaña del informe de nomina saldos.
    ''' </summary>
    ''' <param name="Tabla">fuente de datos</param>
    ''' <param name="archivo">ruta del archivo</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function ExportarDataTableAExcelHoja2(Tabla As DataTable, archivo As String) As Boolean
        Dim j As Integer = 0
        Dim i As Integer = 0

        Try
            'Creamos las variables
            Dim exApp As New Microsoft.Office.Interop.Excel.Application
            Dim exLibro As Microsoft.Office.Interop.Excel.Workbook
            Dim exHoja As Microsoft.Office.Interop.Excel.Worksheet
            'Dim filaTabla As System.Data.DataRow

            exApp = CreateObject("EXCEL.APPLICATION")
            exApp.Workbooks.Open(Filename:=archivo, ReadOnly:=False, IgnoreReadOnlyRecommended:=True)

            exHoja = exApp.ActiveSheet
            exLibro = exApp.ActiveWorkbook

            exHoja = exLibro.Sheets.Item(2)

            With exHoja
                'llenamos el detalle del informe
                Dim fila As Integer = 16

                For Each row As DataRow In Tabla.Rows

                    ' Primera columna
                    Dim columna As Integer = 1

                    'Inserta una nueva fila en las coordenadas indicadas
                    .Range(String.Format("A{0}:E{0}", fila)).Insert(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftDown)

                    For Each dc As DataColumn In Tabla.Columns

                        If (dc.ColumnName <> "Forma" And dc.ColumnName <> "contrato") Then

                            .Cells(fila, columna) = row(dc.ColumnName)

                            ' Siguiente columna
                            columna += 1
                        End If

                    Next

                    ' Siguiente fila
                    fila += 1

                Next

                'borra la primera y la ultima fila
                .Range("A15:E15").Delete(Microsoft.Office.Interop.Excel.XlDeleteShiftDirection.xlShiftUp)
                .Range(String.Format("A{0}:E{0}", fila)).Delete(Microsoft.Office.Interop.Excel.XlDeleteShiftDirection.xlShiftUp)

                ' Autoajustamos el ancho de todas las columnas utilizadas.
                '
                .Columns().AutoFit()



            End With
            exLibro.Save()
            exLibro.Saved = True

            exApp.WindowState = Microsoft.Office.Interop.Excel.XlWindowState.xlMaximized
            exApp.Visible = True


        Catch ex As Exception
            MessageBox.Show(" ERROR : " & ex.Message & " --UtilForm.ExportarDataTableAExcel", "Administrador", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ExportarDataTableAExcelHoja2 = False
        End Try
    End Function
    ''' <summary>
    ''' exporta la informacion a la segunda hoja del informe de  nomina compensación a Excel
    ''' </summary>
    ''' <param name="Tabla">fuente de datos</param>
    ''' <param name="archivo">ruta el archivo a exportar</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function ExportarDataTableAExcelCompensacion(Tabla As DataTable, archivo As String) As Boolean
        Dim j As Integer = 0
        Dim i As Integer = 0
        Dim ArOrigen As String

        Try
            'Creamos las variables
            Dim exApp As New Microsoft.Office.Interop.Excel.Application
            Dim exLibro As Microsoft.Office.Interop.Excel.Workbook
            Dim exHoja As Microsoft.Office.Interop.Excel.Worksheet
            ArOrigen = My.Application.Info.DirectoryPath & "\UGPPCompensacion" & ".xlsx"

            '
            ' Create an invisible Excel instance.
            '
            ' Open a previously created worksheet that has most
            ' of the desired formatting already. Save this template
            ' as a new file so as not to destroy it.
            '
            exApp = CreateObject("EXCEL.APPLICATION")
            Try
                If Dir(archivo) <> "" Then
                    Kill(archivo)
                End If
            Catch ex As Exception
                Cl_FuncionesForms.MensajeCritico("Revisar Archivo    " & archivo)
                Exit Function
            End Try

            exApp.Workbooks.Open(Filename:=ArOrigen, ReadOnly:=False, IgnoreReadOnlyRecommended:=True)

            exHoja = exApp.ActiveSheet
            exLibro = exApp.ActiveWorkbook
            exLibro.SaveAs(Filename:=archivo, Password:="")
            exHoja = exLibro.Sheets.Item(2)


            With exHoja
                .Range("F9").Value = Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa")
                .Range("C9").Value = Cl_FuncionesBD.GetEmpresaCampoString("StrNit")


                If LectorNoIBC.Rows.Count > 0 Then
                    For j = 0 To LectorNoIBC.Rows.Count - 1
                        If j = 0 Then
                            .Range("AD13").Value = LectorNoIBC.Rows(j)("TipoPagoUGPP")
                            .Range("AD15").Value = LectorNoIBC.Rows(j)("Cuentas")
                        End If
                        If j = LectorNoIBC.Rows.Count - 1 Then
                            .Range("AF13").Value = LectorNoIBC.Rows(j)("TipoPagoUGPP")
                            .Range("AF15").Value = LectorNoIBC.Rows(j)("Cuentas")
                        End If
                    Next

                End If

                If LectorVacionesliquidadas.Rows.Count > 0 Then
                    .Range("AC13").Value = LectorVacionesliquidadas.Rows(0)("TipoPagoUGPP")
                    .Range("AC15").Value = LectorVacionesliquidadas.Rows(0)("Cuentas")
                End If

                If LectorVacionesDisfrutadas.Rows.Count > 0 Then
                    .Range("AA13").Value = LectorVacionesDisfrutadas.Rows(0)("TipoPagoUGPP")
                    .Range("AA15").Value = LectorVacionesDisfrutadas.Rows(0)("Cuentas")
                End If

                If LectorCompensacionExtraordinaria.Rows.Count > 0 Then
                    For j = 0 To LectorCompensacionExtraordinaria.Rows.Count - 1
                        If j = 0 Then
                            .Range("X13").Value = LectorCompensacionExtraordinaria.Rows(j)("TipoPagoUGPP")
                            .Range("X15").Value = LectorCompensacionExtraordinaria.Rows(j)("Cuentas")
                        End If
                        If j = LectorCompensacionExtraordinaria.Rows.Count - 1 Then
                            .Range("Z13").Value = LectorCompensacionExtraordinaria.Rows(j)("TipoPagoUGPP")
                            .Range("Z15").Value = LectorCompensacionExtraordinaria.Rows(j)("Cuentas")
                        End If
                    Next

                End If

                If LectorLR.Rows.Count > 0 Then
                    .Range("V13").Value = LectorLR.Rows(0)("TipoPagoUGPP")
                    .Range("V15").Value = LectorLR.Rows(0)("Cuentas")
                End If

                If LectorLNR.Rows.Count > 0 Then
                    .Range("T13").Value = LectorLNR.Rows(0)("TipoPagoUGPP")
                    .Range("T15").Value = LectorLNR.Rows(0)("Cuentas")
                End If

                If LectorIncapacidad.Rows.Count > 0 Then
                    .Range("R13").Value = LectorIncapacidad.Rows(0)("TipoPagoUGPP")
                    .Range("R15").Value = LectorIncapacidad.Rows(0)("Cuentas")
                End If

                'inserta las columnas existentes
                If LectorConceptosPagados.Rows.Count > 0 Then
                    For j = 0 To LectorConceptosPagados.Rows.Count - 1
                        If j = 0 Then
                            .Range("O13").Value = LectorConceptosPagados.Rows(j)("TipoPagoUGPP")
                            .Range("O15").Value = LectorConceptosPagados.Rows(j)("Cuentas")
                        End If
                        If j = LectorConceptosPagados.Rows.Count - 1 Then
                            .Range("Q13").Value = LectorConceptosPagados.Rows(j)("TipoPagoUGPP")
                            .Range("Q15").Value = LectorConceptosPagados.Rows(j)("Cuentas")
                        End If
                    Next

                End If

                'Crea las nuevas columnas en el grupo de finido
                If LectorNoIBC.Rows.Count > 0 Then
                    For j = LectorNoIBC.Rows.Count - 2 To 1 Step -1
                        'Inserta una nueva columna en las coordenadas indicadas
                        .Range("AF:AF").Insert(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftToRight, .Range("AF1"))
                        'Copia la informacion de la columna anterior y la pega en la nueva
                        .Range("AE:AE").Copy(.Range("AF:AF"))
                        'ingresa la informacion en la nueva columna
                        .Range("AF13").Value = LectorNoIBC.Rows(j)("TipoPagoUGPP")
                        .Range("AF15").Value = LectorNoIBC.Rows(j)("Cuentas")
                    Next

                End If
                'Elimina la columna que estaba copiando 
                .Range("AE:AE").Delete(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftToRight)

                'se valida si solo hay un concepto para reportar en el excel
                If LectorNoIBC.Rows.Count = 1 Then
                    'Elimina la columna que estaba copiando 
                    .Range("AE:AE").Delete(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftToRight)
                End If

                'Crea las nuevas columnas en el grupo de finido
                If LectorCompensacionExtraordinaria.Rows.Count > 0 Then
                    For j = LectorCompensacionExtraordinaria.Rows.Count - 2 To 1 Step -1
                        'Inserta una nueva columna en las coordenadas indicadas
                        .Range("Z:Z").Insert(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftToRight, .Range("Z1"))
                        'Copia la informacion de la columna anterior y la pega en la nueva
                        .Range("Y:Y").Copy(.Range("Z:Z"))
                        'ingresa la informacion en la nueva columna
                        .Range("Z13").Value = LectorCompensacionExtraordinaria.Rows(j)("TipoPagoUGPP")
                        .Range("Z15").Value = LectorCompensacionExtraordinaria.Rows(j)("Cuentas")
                    Next

                End If
                'Elimina la columna que estaba copiando 
                .Range("Y:Y").Delete(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftToRight)

                'se valida si solo hay un concepto para reportar en el excel
                If LectorCompensacionExtraordinaria.Rows.Count = 1 Then
                    'Elimina la columna que estaba copiando 
                    .Range("Y:Y").Delete(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftToRight)
                End If

                'Crea las nuevas columnas en el grupo de finido
                If LectorConceptosPagados.Rows.Count > 0 Then
                    For j = LectorConceptosPagados.Rows.Count - 2 To 1 Step -1
                        'Inserta una nueva columna en las coordenadas indicadas
                        .Range("Q:Q").Insert(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftToRight, .Range("Q1"))
                        'Copia la informacion de la columna anterior y la pega en la nueva
                        .Range("P:P").Copy(.Range("Q:Q"))
                        'ingresa la informacion en la nueva columna
                        .Range("Q13").Value = LectorConceptosPagados.Rows(j)("TipoPagoUGPP")
                        .Range("Q15").Value = LectorConceptosPagados.Rows(j)("Cuentas")
                    Next

                End If

                .Range("P:P").Delete(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftToRight)

                'se valida si solo hay un concepto para reportar en el excel
                If LectorConceptosPagados.Rows.Count = 1 Then
                    'Elimina la columna que estaba copiando 
                    .Range("P:P").Delete(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftToRight)
                End If

                'llenamos el detalle del informe
                Dim fila As Integer = 18

                For Each row As DataRow In Tabla.Rows

                    'Primera columna
                    Dim columna As Integer = 2

                    'Inserta una nueva fila en las coordenadas indicadas
                    .Range(String.Format("A{0}:ZZ{0}", fila)).Insert(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftDown)

                    For Each dc As DataColumn In Tabla.Columns

                        If (dc.ColumnName <> "Forma" And dc.ColumnName <> "contrato") Then

                            .Cells(fila, columna) = row(dc.ColumnName)

                            'Siguiente columna
                            columna += 1
                        End If

                    Next

                    'Siguiente fila
                    fila += 1

                Next

                'borra la primera y la ultima fila
                .Range("A17:ZZ17").Delete(Microsoft.Office.Interop.Excel.XlDeleteShiftDirection.xlShiftUp)
                .Range(String.Format("A{0}:ZZ{0}", fila)).Delete(Microsoft.Office.Interop.Excel.XlDeleteShiftDirection.xlShiftUp)
                .Range("A17").Value = "Celdas para Ingresar la Información"
                'Autoajustamos el ancho de todas las columnas utilizadas.

                .Columns().AutoFit()

            End With
            exLibro.Save()
            exLibro.Saved = True

            exApp.WindowState = Microsoft.Office.Interop.Excel.XlWindowState.xlMaximized
            exApp.Visible = True

            exApp.Quit()

        Catch ex As Exception
            MessageBox.Show(" ERROR : " & ex.Message & " --UtilForm.ExportarDataTableAExcel", "Administrador", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ExportarDataTableAExcelCompensacion = False
        End Try
    End Function
#End Region

End Class
