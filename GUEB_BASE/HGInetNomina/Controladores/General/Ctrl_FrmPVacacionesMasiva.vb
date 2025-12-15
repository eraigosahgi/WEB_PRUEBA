Imports FworkHgi
Public Class Ctrl_FrmPVacacionesMasiva

    Private forma As FrmPVacacionesMasiva
    Private cmd As Cl_EjecutarSQL
    Public Strsql As String
    Public Shared StrCondicion As String = ""
    Dim DatFechaCompI As Date
    Dim DatFechaCompF As Date
    Dim PbytPagaDia31A As Byte = Cl_FuncionesBD.GetEmpresaCampoByte("IntPagaDia31Vac")
    Dim AnoActual As Integer
    Dim PeriodoActual As Integer
    Dim IntVacAnticipadas As Byte
    Dim Regresadomingo As Integer
    Dim GstrConceptoVacaciones As String
    Dim GstrConceptoVacacionesCom As String
    Dim GstrConceptoVacacionesAnt As String
    Dim GstrConceptoPrivac As String
    Dim DatFechaIPeriodo As Date
    Dim DatFechaFPeriodo As Date
    Dim GIntCargaVac As Integer
    Dim Periodo As Integer
    Dim Secuencia As Integer
    Dim DatFechaInicial As Date
    Dim DatFechaFinal As Date
    Public Sub New(ByVal form As FrmPVacacionesMasiva)
        forma = form
        cmd = New Cl_EjecutarSQL()
    End Sub



    Public Sub LeerDetalleLiquidacion(ByVal Foco As Boolean)

        Try
            Dim StrSql As String
            StrSql = SqlDetalle()
            With forma.DgrDetalle

                .DataSource = forma.cmdDetalle.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
                forma.cmdDetalle.ds.Tables("TB1").Columns("Empleado").DefaultValue = "0"
                .GridView1.Columns("Empleado").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                .GridView1.Columns("Nombre").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left



                forma.DgrDetalle.Formatogrid(False)
                .GridView1.BestFitColumns()
                PonerToolDetalle()

                '.GridView1.Columns("TarMen").DisplayFormat.FormatString = "p2"
                '.PonerTotalGrid("CotP", 1)

                '.GridView1.Columns("Total").Width = 80





                If Foco = True Then
                    forma.DgrDetalle.Focus()
                End If
            End With



        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

    ''' <summary>
    ''' retorna el sql del la tabla TMPLiquidacionEmpleados
    ''' </summary>
    ''' <returns></returns>
    Public Function SqlDetalle() As String
        Dim Strsql As String = ""
        StrCondicion = ""
        Try

            StrCondicion = Cl_FuncionesBD.GetCondCombo(forma.TblSucursal, "TblEmpleados.StrSucursal")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblCCosto, "TblEmpleados.StrCCosto")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblSubCCosto, "TblEmpleados.StrSubCCosto")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblEmpleados, "TblEmpleados.StrIdEmpleado")

            Strsql = "SELECT StrEmpleado as Empleado 
                        ,StrNombre as  Nombre  
                        ,IntContrato as Contrato
                        ,IntPeriodo as Periodo  
                        ,IntBasico as Basico
                        ,IntPromedio As Promedio 
                        , DatFechaInicial  as FechaInicial 
                        , DatFechaFinal as FechaFinal
                        , IntDiasCausados DiasCausados
                        , IntDiasLiquidados DiasLiquidados
                        ,IntDiasPendientes DiasPendientes " & vbCrLf

            Strsql += ",DatFechaInicialD As FInicialD" & vbCrLf
            Strsql += ",DatFechaFinalD As FFinalD" & vbCrLf
            Strsql += ",DatFechaRegreso As FRegreso" & vbCrLf
            Strsql += ",IntDiasDisfrutados As Dis" & vbCrLf
            Strsql += ",IntDiasCompensados As Com" & vbCrLf
            Strsql += ",IntValor As Valor" & vbCrLf
            Strsql += ",IntValorAct As ValorAct" & vbCrLf
            Strsql += ",IntValorAnt As ValorAnt" & vbCrLf
            Strsql += ",IntValorDis As ValorDis" & vbCrLf
            Strsql += ",IntValorCom As ValorCom" & vbCrLf
            Strsql += ",IntValorPV As ValorPv" & vbCrLf
            Strsql += ",IntValorP1 As ValorPD1" & vbCrLf
            Strsql += ",IntValorP2 As ValorPD2" & vbCrLf
            Strsql += ",IntValorP3 As ValorPD3" & vbCrLf
            Strsql += ",IntValorPC1 As ValorPC1" & vbCrLf
            Strsql += ",IntValorPC2 As ValorPC2" & vbCrLf
            Strsql += ",IntValorPC3 As ValorPC3" & vbCrLf
            Strsql += ",IntBase As Base" & vbCrLf
            Strsql += " FROM  TmpVacacionesMasiva as Liquidacion " & vbCrLf
            Strsql += " WHERE(StrEmpleado = StrEmpleado)" & vbCrLf
            If StrCondicion <> "" Then
                Strsql += "And StrEmpleado in ( Select StrIdempleado  from tblempleados WHERE(StrEmpleado = StrEmpleado)" & vbCrLf
                Strsql += StrCondicion
                Strsql += "  ) " & vbCrLf
            End If



            Return Strsql
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
        Return Strsql
    End Function

    Private Sub PonerToolDetalle()
        With forma.DgrDetalle.GridView1
            .Columns("Empleado").Tag = "TblEmpleados"
        End With

    End Sub

    Public Function CargarEmpleados() As Boolean
        Dim StrtSql As String = ""


        Try
            StrCondicion = Cl_FuncionesBD.GetCondCombo(forma.TblSucursal, "TblEmpleados.StrSucursal")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblCCosto, "TblEmpleados.StrCCosto")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblSubCCosto, "TblEmpleados.StrSubCCosto")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblEmpleados, "TblEmpleados.StrIdEmpleado")


            StrtSql = "Select  StrEmpleado, IntContrato, datFecIngreso
                    From tblempleadoscontratos contrato
                    Inner Join TblEmpleados on  contrato.StrEmpleado = TblEmpleados.StrIdEmpleado And contrato.IntContrato = TblEmpleados.IntContratoActual
                  WHERE TblEmpleados.IntEstado = 1" & vbCrLf
            StrtSql += " And TblEmpleados.IntEmpresaE = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrtSql += StrCondicion

            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Lector = Cmd.SelectSqlDataSet(StrtSql, "TB1").Tables("TB1")

            Dim J As Integer
            J = 0

            For J = 0 To Lector.Rows.Count - 1
                'se cargan las vacaciones de los empleados a la tabla de vacaciones
                Cl_FuncionesBD.CreaVacaciones(Lector.Rows(J)("StrEmpleado"), Lector.Rows(J)("datFecIngreso"), Cl_VariablesGlobalesNomina.GIntDiasCalendario)

                Dim PbytMeses As Integer
                Dim PDatFechaI As Date
                Dim PDatFechaF As Date
                Dim Pbytdias As Integer
                Dim empleado As New HgiComboTabla

                PbytMeses = forma.TxtMeses.EditValue
                Pbytdias = PbytMeses * 30
                PDatFechaF = forma.DatFechaAF.DateTime
                PDatFechaI = PDatFechaF.AddDays(-Pbytdias)
                empleado.TxtClave.Text = Lector.Rows(J)("StrEmpleado")


                Ctrl_GeneralNomina.LeerAcumuladosLiquidacion(empleado, Lector.Rows(J)("IntContrato"), False, 0, 1, PDatFechaI, PDatFechaF, True, 1)
            Next



            Strsql = "Delete From TmpVacacionesMasiva"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "INSERT INTO TmpVacacionesMasiva  ( StrEmpleado, IntContrato, StrNombre,  IntPeriodo,   DatFechaInicial, DatFechaFinal, IntDiasCausados, IntDiasLiquidados, IntDiasPendientes) " & vbCrLf
            Strsql += "select TblVacaciones. StrEmpleado, TblVacaciones.IntContrato , TblEmpleados.StrNombre" & vbCrLf
            Strsql += " , min(TblVacaciones.IntPeriodo), min(TblVacaciones.DatFechaInicial) , min(TblVacaciones.DatFechaFinal), 15,0,15
                    from TblVacaciones
                        Inner join  tblempleadoscontratos contrato on contrato.StrEmpleado = TblVacaciones.StrEmpleado and contrato.IntContrato = TblVacaciones.IntContrato
                        Inner Join TblEmpleados on  contrato.StrEmpleado = TblEmpleados.StrIdEmpleado And contrato.IntContrato = TblEmpleados.IntContratoActual
                        WHERE TblEmpleados.IntEstado = 1
                        And IntDiasPendientes = 15 " & vbCrLf
            Strsql += StrCondicion
            Strsql += " AND TblEmpleados.IntEmpresaE = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += " group by TblVacaciones.StrEmpleado, TblVacaciones.IntContrato , TblEmpleados.StrNombre  
                        order by TblVacaciones.StrEmpleado" & vbCrLf

            If Cl_Funciones.EjecutaInstruccion(Strsql, 1) = "OK" Then

                'se actualiza el salario basico de los empleados
                Strsql = " Update TmpVacacionesMasiva  Set TmpVacacionesMasiva.IntBasico = TblEmpleadosContratos.IntSalarioActual , TmpVacacionesMasiva.IntPromedio = TblEmpleadosContratos.IntSalarioActual
								 FROM TmpVacacionesMasiva, TblEmpleadosContratos
                            where  TmpVacacionesMasiva.StrEmpleado =  TblEmpleadosContratos.StrEmpleado and TblEmpleadosContratos.IntContrato = TmpVacacionesMasiva.IntContrato
                             " & vbCrLf
                Cl_Funciones.EjecutaInstruccion(Strsql, 1)

                'se actualia el promedio de los empleados
                Strsql = "Update TmpVacacionesMasiva  " & vbCrLf

                If Cl_FuncionesBD.GetEmpresaCampoByte("IntVacPromBasico") Then
                    Strsql += "Set TmpVacacionesMasiva.IntPromedio = TmpVacacionesMasiva.IntPromedio + TblAcumulado.Intvalor3 " & vbCrLf
                Else
                    Strsql += " Set  TmpVacacionesMasiva.IntPromedio = TblAcumulado.Intvalor3 " & vbCrLf
                End If

                Strsql += "   From TmpVacacionesMasiva, TblAcumulado
                                 where  TmpVacacionesMasiva.StrEmpleado =  TblAcumulado.StrEmpleado and TblAcumulado.IntContrato = TmpVacacionesMasiva.IntContrato "
                Cl_Funciones.EjecutaInstruccion(Strsql, 1)
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Function
    ''' <summary>
    ''' retorna los dias que hay entre la el inicio del año y le fecha de retito
    ''' </summary>
    ''' <param name="PFechaRetitro"> fecha de retiro</param>
    '''  <param name="PFechaIngreso"> fecha de retiro</param>
    ''' <returns></returns>
    Private Function DiasAno(ByVal PFechaRetitro As Date, ByVal PFechaIngreso As Date) As Integer
        Dim MintDiasAno As Integer
        Dim PFechaAno As Date
        PFechaAno = FechaAno(PFechaRetitro, PFechaIngreso)
        MintDiasAno = Cl_FuncionesFecha.DiasEntreFechasMes(PFechaAno, PFechaRetitro, 1)
        DiasAno = MintDiasAno
    End Function


    Private Function FechaAno(ByVal PFechaRetiro As Date, ByVal PFechaIngreso As Date) As Date
        Dim Fecha As Date
        Fecha = Year(PFechaRetiro) & "-01-01"
        If Fecha < PFechaIngreso Then
            Fecha = PFechaIngreso

        End If
        FechaAno = Fecha


    End Function

    Private Function DiasSem(ByVal PFechaIngreso As Date, ByVal PFechaRetiro As Date) As Integer
        Dim MintDiasSem As Integer
        Dim PFechaSem As Date


        If Month(PFechaRetiro) > 6 Then
            PFechaSem = Year(PFechaRetiro) & "-07-01"
        Else
            PFechaSem = Year(PFechaRetiro) & "-01-01"
        End If
        If PFechaSem < PFechaIngreso Then
            PFechaSem = PFechaIngreso
        End If
        MintDiasSem = Cl_FuncionesFecha.DiasEntreFechasMes(PFechaSem, PFechaRetiro, 1)
        If MintDiasSem > 180 Then
            MintDiasSem = MintDiasSem - 180
        End If
        DiasSem = MintDiasSem

    End Function


    ''' <summary>
    ''' Días de indemnización para contrato tipo Indefinido
    ''' </summary>
    ''' <param name="SuperaSalario">Empleado con salario igual o mayor a 10 salarios minimos; 0=menor;1=mayor</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function DiasLiquidaindemnizacionCTI(ByVal SuperaSalario As Byte, ByVal PDias As Integer) As Double
        Dim intDias As Double
        Dim MintDias1 As Double
        Dim MintDias2 As Double
        Dim MintAnos As Double


        Select Case CDbl(PDias)
            Case Is <= 360
                If SuperaSalario = 0 Then
                    intDias = 30
                Else
                    intDias = 20
                End If
            Case Else
                MintAnos = PDias / 360
                If SuperaSalario = 0 Then
                    MintDias1 = 30
                    MintDias2 = (MintAnos - 1) * 20
                Else
                    MintDias1 = 20
                    MintDias2 = (MintAnos - 1) * 15
                End If

                intDias = MintDias1 + MintDias2

        End Select
        Return intDias



    End Function

    Private Function DiasLiquidaindemnizacionCTF(PstrEmpleado As String, PIntcontrato As Integer, PDatFechaRetiro As Date) As Double
        Dim FechaVence As Date
        Dim intDias As Double
        FechaVence = Cl_FuncionesBD.GetEmpleadoContratoCampoDate(PstrEmpleado, PIntcontrato, "DatVenceContrato")
        intDias = Cl_FuncionesFecha.DiasEntreFechasMes(PDatFechaRetiro, FechaVence, 0)
        Return intDias

    End Function

    Function LiquidacionVacaciones(ByVal pstrEmpleado As String, ByVal intBasico As Double, ByVal intPromedio As Double, ByVal DatFechaCauI As Date, ByVal DatFechaCauF As Date) As Boolean
        Dim DiasDis As Integer
        Dim DiasTot As Integer
        Dim DiasAct As Integer
        Dim DiasAnt As Integer
        Dim DiasPag As Integer
        Dim DiasCom As Integer
        Dim DiasPV As Integer
        Dim DiasP1D As Integer
        Dim DiasP2D As Integer
        Dim DiasP3D As Integer
        Dim DiasP1C As Integer
        Dim DiasP2C As Integer
        Dim DiasP3C As Integer
        Dim IntValor As Long
        Dim IntValorAct As Long
        Dim IntValorAnt As Long
        Dim IntValorDis As Long
        Dim IntValorCom As Long
        Dim IntValorPV As Long
        Dim Intbase As Long
        Dim IntvalorP1D As Double
        Dim IntvalorP2D As Long
        Dim IntvalorP3D As Long
        Dim IntvalorP1C As Long
        Dim IntvalorP2C As Long
        Dim IntvalorP3C As Long
        Dim Dia31Periodo1 As Integer
        Dim Dia31Periodo2 As Integer
        Dim Dia31Periodo3 As Integer


        Dim Regimen As Byte

        Regimen = Cl_FuncionesBD.GetEmpleadoCampoString(pstrEmpleado, "IntRegimen")
        DiasPV = Cl_FuncionesBD.GetRegimenLabCampoByte(Regimen, "IntDiasPrimaVacaciones")
        PbytPagaDia31A = Cl_FuncionesBD.GetEmpresaCampoByte("IntPagaDia31Vac")



        Try



            DiasDis = forma.TxtDiasPDis1.EditValue

            DiasCom = forma.TxtDiasPCom1.EditValue

            DatFechaCompI = Cl_FuncionesFecha.SumaFecha(forma.DatFinal.EditValue, DateInterval.Day, 1)
            'DatFechaCompF = CalculaFecha(DatFechaCompI, DiasCom, 1, Cl_FuncionesBD.GetEmpresaCampoByte("IntFestivosVacComp"), 0, False)

            DatFechaCompF = Cl_FuncionesFecha.SumaFecha(DatFechaCompI, DateInterval.Day, DiasCom - 1)



            Dim Pano As Integer
            Dim PPeriodo As Integer
            Pano = Cl_VariablesGlobales.AgnoActual
            PPeriodo = Cl_VariablesGlobales.PeriodoActual

            DiasP1D = Ctrl_GeneralNomina.GetDiasVacacionesPeriodo(Pano, PPeriodo, forma.DatInicio.EditValue, forma.DatFinal.EditValue, Dia31Periodo1)
            'si no hay dias disfrutados no suma dias adicionales
            If DiasDis <> 0 Then
                DiasDis += Ctrl_GeneralNomina.DiasAdicionales
            End If

            DiasP1C = Ctrl_GeneralNomina.GetDiasVacacionesPeriodo(Pano, PPeriodo, DatFechaCompI, DatFechaCompF, 0)

            Cl_FuncionesFecha.AumentaPeriodo(Pano, PPeriodo)
            If Cl_FuncionesBD.ValidaCalendario(forma, Pano, PPeriodo, True) = False Then
                Return False
            End If
            DiasP2D = Ctrl_GeneralNomina.GetDiasVacacionesPeriodo(Pano, PPeriodo, forma.DatInicio.EditValue, forma.DatFinal.EditValue, Dia31Periodo2)
            'se valida si la fecha inicial o final del periodo 2 es 31

            DiasP2C = Ctrl_GeneralNomina.GetDiasVacacionesPeriodo(Pano, PPeriodo, DatFechaCompI, DatFechaCompF, 0)

            Cl_FuncionesFecha.AumentaPeriodo(Pano, PPeriodo)

            If Cl_FuncionesBD.ValidaCalendario(forma, Pano, PPeriodo, True) = False Then
                Return False
            End If
            DiasP3D = Ctrl_GeneralNomina.GetDiasVacacionesPeriodo(Pano, PPeriodo, forma.DatInicio.EditValue, forma.DatFinal.EditValue, Dia31Periodo3)
            'se valida si la fecha inicial o final del periodo 3 es 31

            DiasP3C = Ctrl_GeneralNomina.GetDiasVacacionesPeriodo(Pano, PPeriodo, DatFechaCompI, DatFechaCompF, 0)


            If forma.RgTipoLiq.SelectedIndex = 0 Then
                Intbase = intBasico
            Else
                Intbase = intPromedio
            End If

            DiasTot = Cl_FuncionesFecha.DiasEntreFechas(DatFechaCauI, DatFechaCauF, -1)
            DiasAct = Cl_FuncionesFecha.DiasEnAno(Cl_VariablesGlobales.AgnoActual, DatFechaCauI, DatFechaCauF)
            DiasAnt = DiasTot - DiasAct

            If Month(forma.DatInicio.EditValue) <> Month(forma.DatFinal.EditValue) Then
                'If Cl_FuncionesFecha.DiasxMes(Month(DatInicio.EditValue)) = 31 Then
                If Cl_FuncionesFecha.Dia(Cl_FuncionesFecha.UltimaFechaMes(Month(forma.DatInicio.EditValue), False)) = 31 Then
                    If PbytPagaDia31A = 0 Then
                        DiasDis = DiasDis - 1
                    End If
                End If
            Else
                If Cl_FuncionesFecha.Dia(forma.DatFinal.EditValue) = 31 Then
                    If PbytPagaDia31A = 0 Then
                        DiasDis = DiasDis - 1
                    End If
                End If

            End If

            DiasPag = DiasDis + DiasCom
            IntValor = (Intbase / 30) * (DiasPag)
            IntValorAct = (IntValor / DiasTot) * (DiasAct)
            IntValorAnt = (IntValor / DiasTot) * (DiasAnt)
            IntValorDis = (Intbase / 30) * DiasDis
            IntValorCom = (Intbase / 30) * DiasCom
            IntValorPV = (Intbase / 30) * DiasPV
            'se valida si paga el dia 31 para restar 1 dia en caso que dentro de las fechas este el 31
            If PbytPagaDia31A = 0 Then
                IntvalorP1D = Intbase / 30 * (DiasP1D - Dia31Periodo1)
                'se valida si el valor del periodo 1 es cero indicando que es 31 y que no se paga,
                'se coloca en valor 1 para que tome el acumulado correcto en planilla unica.
                If IntvalorP1D = 0 And IntValorDis <> 0 Then
                    IntvalorP1D = 1
                End If
                IntvalorP2D = Intbase / 30 * (DiasP2D - Dia31Periodo2)
                IntvalorP3D = Intbase / 30 * (DiasP3D - Dia31Periodo3)
            Else
                IntvalorP1D = Intbase / 30 * DiasP1D
                IntvalorP2D = Intbase / 30 * DiasP2D
                IntvalorP3D = Intbase / 30 * DiasP3D
            End If

            IntvalorP1C = Intbase / 30 * DiasP1C
            IntvalorP2C = Intbase / 30 * DiasP2C
            IntvalorP3C = Intbase / 30 * DiasP3C

            IntValorPV = (IntValorPV / 15) * (forma.TxtDiasDis.EditValue + forma.TxtDiasCom.EditValue)



            With forma.DgrDetalle.GridView1
                .SetRowCellValue(.FocusedRowHandle, "Dis", forma.TxtDiasDis.EditValue)
                .SetRowCellValue(.FocusedRowHandle, "Com", forma.TxtDiasCom.EditValue)
                .SetRowCellValue(.FocusedRowHandle, "FInicialD", forma.DatInicio.DateTime.Date)
                .SetRowCellValue(.FocusedRowHandle, "FFinalD", forma.DatFinal.DateTime.Date)
                .SetRowCellValue(.FocusedRowHandle, "FRegreso", forma.DatRegr.DateTime.Date)
                .SetRowCellValue(.FocusedRowHandle, "Valor", IntValor)
                .SetRowCellValue(.FocusedRowHandle, "ValorAct", IntValorAct)
                .SetRowCellValue(.FocusedRowHandle, "ValorAnt", IntValorAnt)
                .SetRowCellValue(.FocusedRowHandle, "ValorDis", IntValorDis)
                .SetRowCellValue(.FocusedRowHandle, "ValorCom", IntValorCom)
                .SetRowCellValue(.FocusedRowHandle, "ValorPv", IntValorPV)
                .SetRowCellValue(.FocusedRowHandle, "ValorPD1", IntvalorP1D)
                .SetRowCellValue(.FocusedRowHandle, "ValorPD2", IntvalorP2D)
                .SetRowCellValue(.FocusedRowHandle, "ValorPD3", IntvalorP3D)
                .SetRowCellValue(.FocusedRowHandle, "ValorPC1", IntvalorP1C)
                .SetRowCellValue(.FocusedRowHandle, "ValorPC2", IntvalorP2C)
                .SetRowCellValue(.FocusedRowHandle, "ValorPC3", IntvalorP3C)
                .SetRowCellValue(.FocusedRowHandle, "Base", Intbase)
                .UpdateCurrentRow()


            End With
            'Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function
    Public Sub Grabar()
        Try
            Dim Strsql As String

            Strsql = "Insert Into TblVacacionesDet(StrEmpleado, IntContrato, IntPeriodo, IntSecuencia, DatFechaInicialD, DatFechaFinalD, DatFechaRegreso, IntDiasDisfrutados, IntDiasCompensados, IntValor, IntValorAct, IntValorAnt, IntValorDis, IntValorCom, 
                         IntValorPV, IntValorP1, IntValorP2, IntValorP3, IntValorPC1, IntValorPC2, IntValorPC3, IntBase)"
            Strsql += "Select StrEmpleado, IntContrato, IntPeriodo, " & 10 & ", DatFechaInicialD, DatFechaFinalD, DatFechaRegreso, IntDiasDisfrutados, IntDiasCompensados, IntValor, IntValorAct, IntValorAnt, IntValorDis, IntValorCom, 
                         IntValorPV, IntValorP1, IntValorP2, IntValorP3, IntValorPC1, IntValorPC2, IntValorPC3, IntBase" & vbCrLf
            Strsql += "From TmpVacacionesMasiva"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Catch ex As Exception
            Throw ex
        End Try



    End Sub


    Public Sub Anular(ByVal pstrEmpleado As String, ByVal intContrato As Integer, ByVal intPeriodo As Integer)
        Dim Strsql As String
        Try

            Strsql = " delete  TblVacacionesDet " & vbCrLf
            Strsql += " Where StrEmpleado = '" & pstrEmpleado & "'" & vbCrLf
            Strsql += " and IntContrato = " & intContrato & vbCrLf
            Strsql += " and IntPeriodo = " & intPeriodo & vbCrLf
            Strsql += " and IntPeriodo = " & intPeriodo & vbCrLf
            Strsql += " and IntSecuencia = 10" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)




        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub

    Public Sub EliminarTmpVacaciones()
        Dim Strsql As String
        Try

            Strsql = " DELETE  TmpVacacionesMasiva " & vbCrLf

            Cl_Funciones.EjecutaInstruccion(Strsql, 1)




        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub



    ''' <summary>
    ''' Carga las vacaciones como novedades del periodo
    ''' </summary>
    ''' <param name="pStrEmpleado">Anticipadas</param>
    ''' <param name="PAnticipadas">Anticipadas</param>
    ''' <param name="Opcion">1=Cargar en Nómina;2=Cargar Vaciones</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function CargarNomina(ByVal pStrEmpleado As String, ByVal PAnticipadas As Byte, ByVal Opcion As Integer, ByVal Periodo_Emp As Integer) As Boolean
        CargarNomina = False

        If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, True) = False Then
            Exit Function
        End If
        AnoActual = Cl_VariablesGlobales.AgnoActual
        PeriodoActual = Cl_VariablesGlobales.PeriodoActual
        GstrConceptoVacaciones = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoVacaciones")
        GstrConceptoVacacionesCom = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoVacacionesCom")
        GstrConceptoVacacionesAnt = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoVacacionesAnt")
        GstrConceptoPrivac = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoPriVac")
        GIntCargaVac = Cl_FuncionesBD.GetEmpresaCampoString("IntCargaVac")
        DatFechaIPeriodo = Cl_FuncionesBD.GetCalendarioNomCampoDate(AnoActual, Periodo, "DatFechaInicial")
        DatFechaFPeriodo = Cl_FuncionesBD.GetCalendarioNomCampoDate(AnoActual, Periodo, "DatFechaFinal")

        'With forma.DgrDetalle.GridView1
        '    Periodo = .GetRowCellValue(.FocusedRowHandle, "Periodo")

        'End With
		'caso 694224 - Se agrega que envie el periodo por cada empleado, con la funcion anterior estaba quedando con el que tenia seleccionado
		Periodo = Periodo_Emp

        Secuencia = 10



        If Opcion = 1 Then
            If Cl_FuncionesBD.ValidaFechaPeriodo(forma, forma.DatInicio.EditValue, False) = False Then
                Cl_FuncionesForms.MensajeCritico("Fecha de inicio de Vacaciones no Pertenece al Periodo Actual")
                Return False
            End If

            ''se captura la fecha inicial y final de las vacaciones para el periodo 1
            DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual, forma.DatInicio.EditValue, forma.DatFinal.EditValue, 0)
            DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual, DatFechaInicial, forma.DatFinal.EditValue, 1)


            If CargarVacDis(pStrEmpleado, AnoActual, Cl_VariablesGlobales.PeriodoActual, 1, PAnticipadas, DatFechaInicial, DatFechaFinal) = True Then
                Select Case Cl_VariablesGlobales.PeriodoActual
                    ''Valida si el periodo 2 de vacaciones es del siguiente año
                    Case Cl_VariablesGlobales.PeriodosAno1
                        ''se captura la fecha inicial y final de las vacaciones para el periodo 2
                        DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual + 1, 1, forma.DatInicio.EditValue, forma.DatFinal.EditValue, 0)
                        DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual + 1, 1, DatFechaInicial, forma.DatFinal.EditValue, 1)

                        If CargarVacDis(pStrEmpleado, Cl_VariablesGlobales.AgnoActual + 1, 1, 2, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                            ''se captura la fecha inicial y final de las vacaciones para el periodo 3
                            DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual + 1, 2, forma.DatInicio.EditValue, forma.DatFinal.EditValue, 0)
                            DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual + 1, 2, DatFechaInicial, forma.DatFinal.EditValue, 1)
                            If CargarVacDis(pStrEmpleado, Cl_VariablesGlobales.AgnoActual + 1, 2, 3, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                            End If
                        End If
                        ''Valida si el periodo 2 de vacaciones es el penultimo periodo del año
                    Case Cl_VariablesGlobales.PeriodosAno1 - 1
                        ''se captura la fecha inicial y final de las vacaciones para el periodo 2
                        DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 1, forma.DatInicio.EditValue, forma.DatFinal.EditValue, 0)
                        DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 1, DatFechaInicial, forma.DatFinal.EditValue, 1)
                        If CargarVacDis(pStrEmpleado, AnoActual, Cl_VariablesGlobales.PeriodoActual + 1, 2, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                            ''se captura la fecha inicial y final de las vacaciones para el periodo 3 cuando pasa de año
                            DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual + 1, 1, forma.DatInicio.EditValue, forma.DatFinal.EditValue, 0)
                            DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual + 1, 1, DatFechaInicial, forma.DatFinal.EditValue, 1)
                            If CargarVacDis(pStrEmpleado, AnoActual + 1, 1, 3, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                            End If
                        End If


                    Case Else

                        DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 1, forma.DatInicio.EditValue, forma.DatFinal.EditValue, 0)
                        DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 1, DatFechaInicial, forma.DatFinal.EditValue, 1)

                        If CargarVacDis(pStrEmpleado, Cl_VariablesGlobales.AgnoActual, PeriodoActual + 1, 2, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                            'PeriodoActual = PeriodoActual + 1
                            DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 2, forma.DatInicio.EditValue, forma.DatFinal.EditValue, 0)
                            DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 2, DatFechaInicial, forma.DatFinal.EditValue, 1)
                            If CargarVacDis(pStrEmpleado, AnoActual, PeriodoActual + 2, 3, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                            End If
                            CargarNomina = True
                        End If

                End Select

            End If
        Else
            'Concepto con el que se paga las vacaciones.
            GstrConceptoVacaciones = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoVacaAnticipada")
            Cl_FuncionesFecha.AumentaPeriodo(AnoActual, PeriodoActual)

            ''se captura la fecha inicial y final de las vacaciones para el periodo 1
            DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual, forma.DatInicio.EditValue, forma.DatFinal.EditValue, 0)
            DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual, DatFechaInicial, forma.DatFinal.EditValue, 1)

            If CargarVacDis(pStrEmpleado, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 0, PAnticipadas, DatFechaInicial, DatFechaFinal) = True Then
                'Concepto con el que se distribuye los valores en los otros periodos
                GstrConceptoVacaciones = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoVacaciones")
                PeriodoActual = Cl_VariablesGlobales.PeriodoActual
                Select Case Cl_VariablesGlobales.PeriodoActual
                    ''Valida si el periodo 2 de vacaciones es del siguiente año
                    Case Cl_VariablesGlobales.PeriodosAno1
                        ''se captura la fecha inicial y final de las vacaciones para el periodo 2
                        DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(Cl_VariablesGlobales.AgnoActual + 1, 1, forma.DatInicio.EditValue, forma.DatFinal.EditValue, 0)
                        DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(Cl_VariablesGlobales.AgnoActual + 1, 1, DatFechaInicial, forma.DatFinal.EditValue, 1)

                        If CargarVacDis(pStrEmpleado, Cl_VariablesGlobales.AgnoActual + 1, 1, 1, PAnticipadas, DatFechaInicial, DatFechaFinal, 2) Then
                            ''se captura la fecha inicial y final de las vacaciones para el periodo 3
                            DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(Cl_VariablesGlobales.AgnoActual + 1, 2, forma.DatInicio.EditValue, forma.DatFinal.EditValue, 0)
                            DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(Cl_VariablesGlobales.AgnoActual + 1, 2, DatFechaInicial, forma.DatFinal.EditValue, 1)
                            If CargarVacDis(pStrEmpleado, Cl_VariablesGlobales.AgnoActual + 1, 2, 2, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                                DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(Cl_VariablesGlobales.AgnoActual + 1, 3, forma.DatInicio.EditValue, forma.DatFinal.EditValue, 0)
                                DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(Cl_VariablesGlobales.AgnoActual + 1, 3, DatFechaInicial, forma.DatFinal.EditValue, 1)
                                If CargarVacDis(pStrEmpleado, Cl_VariablesGlobales.AgnoActual + 1, 3, 3, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                                End If
                            End If
                        End If
                        ''Valida si el periodo 2 de vacaciones es el penultimo periodo del año
                    Case Cl_VariablesGlobales.PeriodosAno1 - 1
                        ''se captura la fecha inicial y final de las vacaciones para el periodo 2
                        DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 1, forma.DatInicio.EditValue, forma.DatFinal.EditValue, 0)
                        DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 1, DatFechaInicial, forma.DatFinal.EditValue, 1)
                        If CargarVacDis(pStrEmpleado, AnoActual, Cl_VariablesGlobales.PeriodoActual + 1, 1, PAnticipadas, DatFechaInicial, DatFechaFinal, 2) Then
                            ''se captura la fecha inicial y final de las vacaciones para el periodo 3 cuando pasa de año
                            DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual + 1, 1, forma.DatInicio.EditValue, forma.DatFinal.EditValue, 0)
                            DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual + 1, 1, DatFechaInicial, forma.DatFinal.EditValue, 1)
                            If CargarVacDis(pStrEmpleado, AnoActual + 1, 1, 2, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                                DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual + 1, 1, forma.DatInicio.EditValue, forma.DatFinal.EditValue, 0)
                                DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual + 1, 1, DatFechaInicial, forma.DatFinal.EditValue, 1)
                                If CargarVacDis(pStrEmpleado, AnoActual + 1, 2, 3, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                                End If
                            End If

                        End If


                    Case Else

                        DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 1, forma.DatInicio.EditValue, forma.DatFinal.EditValue, 0)
                        DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 1, DatFechaInicial, forma.DatFinal.EditValue, 1)

                        If forma.DatInicio.EditValue < Cl_FuncionesBD.GetCalendarioNomCampoDate(AnoActual, PeriodoActual + 1, "DatFechaInicial") Or forma.DatInicio.EditValue > Cl_FuncionesBD.GetCalendarioNomCampoDate(AnoActual, PeriodoActual + 1, "DatFechaFinal") Then
                            Cl_FuncionesForms.MensajeCritico("No se realizará la distribución de las vacaciones, debido a que la fecha de liquidación no se encuentra en el siguiente periodo.")
                            Return False
                        End If

                        If CargarVacDis(pStrEmpleado, Cl_VariablesGlobales.AgnoActual, PeriodoActual + 1, 1, PAnticipadas, DatFechaInicial, DatFechaFinal, 2) Then
                            'PeriodoActual = PeriodoActual + 1
                            DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 2, forma.DatInicio.EditValue, forma.DatFinal.EditValue, 0)
                            DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 2, DatFechaInicial, forma.DatFinal.EditValue, 1)
                            If CargarVacDis(pStrEmpleado, AnoActual, PeriodoActual + 2, 2, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                                DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 2, forma.DatInicio.EditValue, forma.DatFinal.EditValue, 0)
                                DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 2, DatFechaInicial, forma.DatFinal.EditValue, 1)
                                If CargarVacDis(pStrEmpleado, AnoActual, PeriodoActual + 3, 3, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                                End If
                            End If
                            CargarNomina = True
                        End If

                End Select

            End If
        End If

        PAnticipadas = 1

        CargarVacCom(pStrEmpleado, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)


        'If CargarVacCom(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 1) = True Then
        'End If


        If CargarPriVac(pStrEmpleado, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, PAnticipadas) = True Then
        End If
        CargarNomina = True

        EliminarVaccionesenCero(pStrEmpleado)

    End Function

    ''' <summary>
    ''' Carga la vacaciones 
    ''' </summary>
    ''' <param name="PAno">Año</param>
    ''' <param name="PPeriodo">Periodo</param>
    ''' <param name="PValor">Valor</param>
    ''' <param name="PAnticipadas1">Anticipadas1</param>
    ''' <param name="PFechaInicial">Fecha Inicial</param>
    ''' <param name="PFechaFinal">Fecha Final</param>
    ''' <param name="Opcion">1=Cargar en Nómina;2=Cargar Vaciones</param>
    ''' <returns>grabado exitoso</returns>
    ''' <remarks></remarks>
    Private Function CargarVacDis(ByVal pStrEmpleado As String, ByVal PAno As Integer, ByVal PPeriodo As Integer, ByVal PValor As Byte, PAnticipadas1 As Byte, ByVal PFechaInicial As Date, ByVal PFechaFinal As Date, Optional ByVal Opcion As Integer = 1) As Boolean
        Dim Strsql As String
        Dim insertar As Boolean = False
        Dim valorP As Integer = 0
        Dim Horas As Integer = 0

        If Cl_FuncionesBD.ValidaCalendario(forma, PAno, PPeriodo, True) = False Then
            Return False
        End If
        '407405 con la funcion Cl_FuncionesBD.GetVacacionesDetCampoInteger
        'Valida si tiene el parametro de Vacaciones Aticipadas Activa y valida si en los perirodos tienen valores
        'para crear la novedad de lo contrario si el no tiene valor no crea la novedad.
        If PAnticipadas1 = 1 Then
            Select Case PValor
                Case 0, 1
                    valorP = Cl_FuncionesBD.GetVacacionesDetCampoInteger(pStrEmpleado, Periodo, "intValorP1", Secuencia)
                Case 2
                    valorP = Cl_FuncionesBD.GetVacacionesDetCampoInteger(pStrEmpleado, Periodo, "intValorP2", Secuencia)
                Case 3
                    valorP = Cl_FuncionesBD.GetVacacionesDetCampoInteger(pStrEmpleado, Periodo, "intValorP3", Secuencia)
            End Select

            If valorP > 0 Then
                insertar = True
            Else
                insertar = False
            End If

            If GIntCargaVac = 1 Then
                insertar = True
            End If

        Else
            insertar = True
        End If

        Strsql = "delete from tblNovedadesP" & vbCrLf
        Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntAno = " & PAno & vbCrLf
        Strsql += "And IntPeriodo = " & PPeriodo & vbCrLf
        Strsql += "And StrEmpleado = '" & pStrEmpleado & "'" & vbCrLf
        Strsql += "And StrConcepto= '" & GstrConceptoVacaciones & "'" & vbCrLf
        Strsql += "And IntDocumento = " & Periodo & Secuencia & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        If Cl_FuncionesFecha.Dia(PFechaFinal) = 31 Then
            Strsql = "Select (Round((TblVacacionesDet.intValorP" & PValor & " / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,0))-TblEmpleados.IntHorasDia" & vbCrLf
        Else
            Strsql = "Select (Round((TblVacacionesDet.intValorP" & PValor & " / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,0)) " & vbCrLf
        End If
        Strsql += "FROM TblVacacionesDet" & vbCrLf
        Strsql += "INNER JOIN TblEmpleados On TblVacacionesDet.StrEmpleado = TblEmpleados.StrIdEmpleado And TblVacacionesDet.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
        Strsql += "WHERE TblVacacionesDet.StrEmpleado = '" & pStrEmpleado & "'" & vbCrLf
        Strsql += "AND TblVacacionesDet.IntPeriodo= " & Periodo & vbCrLf
        Strsql += "AND TblVacacionesDet.IntSecuencia= " & Secuencia & vbCrLf
        'si no trae ningun valor no se realiza la consulta
        If PValor <> 0 Then
			Try
				Horas = Cl_VariablesGlobales.RetornaSql(Strsql)
			Catch ex As Exception

			End Try
           
            If PAnticipadas1 = 0 And Horas = 0 Then
                Exit Function
            End If
        End If
        'se valida si la cantidad de horas esta en cero y los no esta anticipando para que  no inserte la novedad


        If insertar Then


            'Strsql = "INSERT INTO TblNovedadesP (StrEmpleado,IntContrato,StrConcepto, IntDocumento,StrSucursal,StrCCosto,StrSubCCosto, intValor,  IntAno, IntPeriodo,IntHoras,IntAcu )" & vbCrLf
            Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "," & PAno & vbCrLf
            Strsql += "," & PPeriodo & vbCrLf
            Strsql += ",TblVacacionesDet.StrEmpleado" & vbCrLf
            Strsql += ",TblEmpleados.IntContratoActual" & vbCrLf

            Select Case GIntCargaVac
                Case 0
                    Strsql += ",'" & GstrConceptoVacaciones & "'" & vbCrLf
                Case 1
                    Strsql += ",'" & GstrConceptoVacaciones & "'" & vbCrLf
                    'Strsql += ",'" & GstrConceptoVacacionesAnt & "'" & vbCrLf


            End Select

            'Strsql += ",TblVacacionesDet.IntPeriodo" & vbCrLf
            Strsql += ",Cast(TblVacacionesDet.IntPeriodo as VarChar) + Cast(TblVacacionesDet.IntSecuencia as VarChar)" & vbCrLf
            Strsql += ",0" & vbCrLf
            If Cl_VariablesGlobales.VacacionesEnNomina = 0 Then
                Strsql += ",0" & vbCrLf
            Else
                Strsql += ",1" & vbCrLf
            End If
            Strsql += ",TblEmpleados.StrSucursal" & vbCrLf
            Strsql += ",TblEmpleados.StrCCosto" & vbCrLf
            Strsql += ",TblEmpleados.StrSubCCosto" & vbCrLf
            Select Case PValor
                Case 0
                    Strsql += ",0" & vbCrLf
                    Strsql += ",0" & vbCrLf
                    Select Case GIntCargaVac
                        Case 0
                            If PAnticipadas1 = 1 Then
                                Strsql += ",TblVacacionesDet.intValorDis" & vbCrLf
                            Else
                                Strsql += ",TblVacacionesDet.intValorP1" & vbCrLf
                            End If

                        Case 1
                            If PAnticipadas1 = 1 Then
                                Strsql += ",TblVacacionesDet.intValorAct" & vbCrLf
                            Else
                                Strsql += ",TblVacacionesDet.intValorP1" & vbCrLf
                            End If

                    End Select
                    Strsql += ",0" & vbCrLf
                Case 1
                    'si el valor es 1 se carga las horas en cero ya que es el dia 31 y tiene que no pague el dia 31
                    If valorP = 1 Then
                        Strsql += ",0" & vbCrLf
                        Strsql += ",0" & vbCrLf
                    Else
                        If Cl_FuncionesFecha.Dia(PFechaFinal) = 31 Then
                            Strsql += ",(Round((TblVacacionesDet.intValorP1 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,0))-TblEmpleados.IntHorasDia"
                            Strsql += ",(Round((TblVacacionesDet.intValorP1 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,0))-TblEmpleados.IntHorasDia"
                        Else
                            Strsql += ",Round((TblVacacionesDet.intValorP1 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,0)"
                            Strsql += ",Round((TblVacacionesDet.intValorP1 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,0)"
                        End If
                    End If

                    If Opcion = 1 Then
                        Select Case GIntCargaVac
                            Case 0
                                If PAnticipadas1 = 1 Then
                                    Strsql += ",TblVacacionesDet.intValorDis" & vbCrLf
                                Else
                                    Strsql += ",TblVacacionesDet.intValorP1" & vbCrLf
                                End If

                            Case 1
                                If PAnticipadas1 = 1 Then
                                    Strsql += ",TblVacacionesDet.intValorAct" & vbCrLf
                                Else
                                    Strsql += ",TblVacacionesDet.intValorP1" & vbCrLf
                                End If

                        End Select
                    Else
                        Strsql += ",0" & vbCrLf
                    End If

                    Strsql += ",TblVacacionesDet.intValorP1" & vbCrLf

                Case 2
                    If Cl_FuncionesFecha.Dia(PFechaFinal) = 31 Then
                        Strsql += ",(Round((TblVacacionesDet.intValorP2 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,0))-TblEmpleados.IntHorasDia"
                        Strsql += ",(Round((TblVacacionesDet.intValorP2 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,0))-TblEmpleados.IntHorasDia"
                    Else
                        Strsql += ",Round((TblVacacionesDet.intValorP2 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,0)"
                        Strsql += ",Round((TblVacacionesDet.intValorP2 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,0)"
                    End If

                    If PAnticipadas1 = 1 Then
                        Strsql += ",0" & vbCrLf
                    Else
                        Strsql += ",TblVacacionesDet.intValorP2" & vbCrLf
                    End If
                    Strsql += ",TblVacacionesDet.intValorP2" & vbCrLf

                Case 3
                    If Cl_FuncionesFecha.Dia(PFechaFinal) = 31 Then
                        Strsql += ",(Round((TblVacacionesDet.intValorP3 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,0))-TblEmpleados.IntHorasDia"
                        Strsql += ",(Round((TblVacacionesDet.intValorP3 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,0))-TblEmpleados.IntHorasDia"
                    Else
                        Strsql += ",Round((TblVacacionesDet.intValorP3 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,0)"
                        Strsql += ",Round((TblVacacionesDet.intValorP3 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,0)"
                    End If

                    If PAnticipadas1 = 1 Then
                        Strsql += ",0" & vbCrLf
                    Else
                        Strsql += ",TblVacacionesDet.intValorP3" & vbCrLf
                    End If
                    Strsql += ",TblVacacionesDet.intValorP3" & vbCrLf

            End Select
            Strsql += ",'" & PFechaInicial & "'" & vbCrLf
            Strsql += ",'" & PFechaFinal & "'" & vbCrLf
            Strsql += ",0" & vbCrLf
            Strsql += ",0" & vbCrLf

            Strsql += "FROM TblVacacionesDet" & vbCrLf
            Strsql += "INNER JOIN TblEmpleados on TblVacacionesDet.StrEmpleado = TblEmpleados.StrIdEmpleado And TblVacacionesDet.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
            Strsql += "WHERE TblVacacionesDet.StrEmpleado = '" & pStrEmpleado & "'" & vbCrLf
            Strsql += "AND TblVacacionesDet.IntPeriodo= " & Periodo & vbCrLf
            Strsql += "AND TblVacacionesDet.IntSecuencia= " & Secuencia & vbCrLf
            If Cl_FuncionesBD.TblNovedadesPInsertar(Strsql, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0) = "OK" Then
                CargarVacDis = True
            End If

        End If
    End Function



    Private Function CargarVacCom(ByVal pStrEmpleado As String, ByVal PAno As Integer, ByVal PPeriodo As Integer) As Boolean
        Dim Strsql As String
        Dim Concepto As String = ""
        If Cl_FuncionesBD.ValidaCalendario(forma, PAno, PPeriodo, True) = False Then
            Return False
        End If
        Select Case GIntCargaVac
            Case 0
                Concepto += GstrConceptoVacacionesCom
            Case 1
                Concepto += GstrConceptoVacacionesAnt
        End Select
        Strsql = "delete from tblNovedadesP" & vbCrLf
        Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntAno = " & PAno & vbCrLf
        Strsql += "And IntPeriodo = " & PPeriodo & vbCrLf
        Strsql += "And StrEmpleado = '" & pStrEmpleado & "'" & vbCrLf
        Strsql += "And StrConcepto= '" & Concepto & "'" & vbCrLf
        Strsql += "And IntDocumento = " & Periodo & Secuencia & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "," & PAno & vbCrLf
        Strsql += "," & PPeriodo & vbCrLf
        Strsql += ",TblVacacionesDet.StrEmpleado" & vbCrLf
        Strsql += ",TblEmpleados.IntContratoActual" & vbCrLf
        Strsql += ",'" & Concepto & "'" & vbCrLf
        Strsql += ",Cast(TblVacacionesDet.IntPeriodo as VarChar) + Cast(TblVacacionesDet.IntSecuencia as VarChar)" & vbCrLf
        Strsql += ",0" & vbCrLf
        If Cl_VariablesGlobales.VacacionesEnNomina = 0 Then
            Strsql += ",0" & vbCrLf
        Else
            Strsql += ",1" & vbCrLf
        End If
        Strsql += ",TblEmpleados.StrSucursal" & vbCrLf
        Strsql += ",TblEmpleados.StrCCosto" & vbCrLf
        Strsql += ",TblEmpleados.StrSubCCosto" & vbCrLf
        Strsql += ",Round((TblVacacionesDet.intValorCom / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,0)"
        Strsql += ",Round((TblVacacionesDet.intValorCom / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,0)"
        Select Case GIntCargaVac
            Case 0
                Strsql += ",TblVacacionesDet.intValorCom" & vbCrLf
                Strsql += ",TblVacacionesDet.intValorCom" & vbCrLf
            Case 1
                Strsql += ",TblVacacionesDet.intValorAnt" & vbCrLf
                Strsql += ",0" & vbCrLf
        End Select
        Strsql += ",0" & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += "FROM TblVacacionesDet" & vbCrLf
        Strsql += "INNER JOIN TblEmpleados on TblVacacionesDet.StrEmpleado = TblEmpleados.StrIdEmpleado And TblVacacionesDet.IntContrato = TblEmpleados.IntContratoActual And TblVacacionesDet.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
        Strsql += "WHERE TblVacacionesDet.StrEmpleado = '" & pStrEmpleado & "'" & vbCrLf
        Strsql += "AND TblVacacionesDet.IntPeriodo= " & Periodo & vbCrLf
        Strsql += "AND TblVacacionesDet.IntSecuencia= " & Secuencia & vbCrLf

        If Cl_FuncionesBD.TblNovedadesPInsertar(Strsql, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0) = "OK" Then
            CargarVacCom = True
        End If
    End Function

    Private Function CargarPriVac(ByVal pStrEmpleado As String, ByVal PAno As Integer, ByVal PPeriodo As Integer, PAnticipadas As Byte) As Boolean
        Dim Strsql As String
        If Cl_FuncionesBD.ValidaCalendario(forma, PAno, PPeriodo, True) = False Then
            Return False
        End If
        Strsql = "delete from tblNovedadesP" & vbCrLf
        Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntAno = " & PAno & vbCrLf
        Strsql += "And IntPeriodo = " & PPeriodo & vbCrLf
        Strsql += "And StrEmpleado = '" & pStrEmpleado & "'" & vbCrLf
        Strsql += "And StrConcepto= '" & GstrConceptoPrivac & "'" & vbCrLf
        Strsql += "And IntDocumento = " & Periodo & Secuencia & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)



        Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "," & PAno & vbCrLf
        Strsql += "," & PPeriodo & vbCrLf

        Strsql += ",TblVacacionesDet.StrEmpleado" & vbCrLf
        Strsql += ",TblEmpleados.IntContratoActual" & vbCrLf
        Strsql += ",'" & GstrConceptoPrivac & "'" & vbCrLf

        Strsql += ",Cast(TblVacacionesDet.IntPeriodo as VarChar) + Cast(TblVacacionesDet.IntSecuencia as VarChar)" & vbCrLf
        'Strsql += ",'" & Date.Now & "'" & vbCrLf
        Strsql += ",0" & vbCrLf
        If Cl_VariablesGlobales.VacacionesEnNomina = 0 Then
            Strsql += ",0" & vbCrLf
        Else
            Strsql += ",1" & vbCrLf
        End If

        Strsql += ",TblEmpleados.StrSucursal" & vbCrLf
        Strsql += ",TblEmpleados.StrCCosto" & vbCrLf
        Strsql += ",TblEmpleados.StrSubCCosto" & vbCrLf
        Strsql += ",Round((TblVacacionesDet.intValorPV / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,0)"
        Strsql += ",Round((TblVacacionesDet.intValorPV / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,0)"
        Strsql += ",TblVacacionesDet.intValorPv" & vbCrLf
        Strsql += ",TblVacacionesDet.intValorPV" & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += ",0" & vbCrLf

        Strsql += "FROM TblVacacionesDet" & vbCrLf
        Strsql += "INNER JOIN TblEmpleados on TblVacacionesDet.StrEmpleado = TblEmpleados.StrIdEmpleado And TblVacacionesDet.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
        Strsql += "WHERE TblVacacionesDet.StrEmpleado = '" & pStrEmpleado & "'" & vbCrLf
        Strsql += "AND TblVacacionesDet.IntPeriodo= " & Periodo & vbCrLf
        Strsql += "AND TblVacacionesDet.IntSecuencia= " & Secuencia & vbCrLf
        Strsql += "AND TblEmpleados.IntEmpresaE= " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        If Cl_FuncionesBD.TblNovedadesPInsertar(Strsql, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0) = "OK" Then
            CargarPriVac = True
        End If
    End Function

    ''' <summary>
    ''' Elimina las novedades de vacaciones que fueron cargadas en cero
    ''' </summary>
    ''' <remarks></remarks>
    Sub EliminarVaccionesenCero(ByVal pStrEmpleado As String)
        Dim Strsql As String
        'Elimina los pagos temporales
        Strsql = "Delete TblNovedadesP" & vbCrLf
        Strsql += "From TblNovedadesP" & vbCrLf
        Strsql += "INNER JOIN TblEmpleados  ON TblNovedadesP.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
        Strsql += "Where intEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And intAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And intPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Strsql += "And TblNovedadesP.intContrato = TblEmpleados.IntContratoActual" & vbCrLf
        Strsql += "And intValor = 0" & vbCrLf
        Strsql += "And intorigen = 0 " & vbCrLf
        Strsql += "And intAcu = 0" & vbCrLf
        Strsql += "And intHoras = 0" & vbCrLf
        Strsql += " And TblNovedadesP.strempleado= '" & pStrEmpleado & "'" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)
    End Sub

End Class
