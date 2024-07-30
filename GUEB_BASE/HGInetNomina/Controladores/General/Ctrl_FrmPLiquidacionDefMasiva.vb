Imports FworkHgi
Public Class Ctrl_FrmPLiquidacionDefMasiva

    Private forma As FrmPLiquidacionDefMasiva
    Private cmd As Cl_EjecutarSQL
    Public Strsql As String
    Public Shared StrCondicion As String = ""
    Dim DatIFechaUAno As Date
    Dim DatFFechaUAno As Date
    Public IntAuxTTeAnoAnterior As Integer = Cl_FuncionesBD.GetAnoCampoDouble((Cl_VariablesGlobales.AgnoActual - 1), "IntSubTransporte")

    Public a As String
    Public Sub New(ByVal form As FrmPLiquidacionDefMasiva)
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
                .GridView1.Columns("TipoContrato").Visible = False
                .GridView1.Columns("VenceContrato").Visible = False
                .GridView1.Columns("DatInicioAno").Visible = False
                .GridView1.Columns("DatFecRetiro").Visible = False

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
        Try

            StrCondicion = Cl_FuncionesBD.GetCondCombo(forma.TblSucursal, "TblEmpleados.StrSucursal")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblCCosto, "TblEmpleados.StrCCosto")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblSubCCosto, "TblEmpleados.StrSubCCosto")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblEmpleados, "TblEmpleados.StrIdEmpleado")

            Strsql = "SELECT StrEmpleado as Empleado   
                        ,IntContrato as Contrato
                        ,IntTipoContrato as TipoContrato   
                        , datFecIngreso  as FechaIngreso 
                        , DatVenceContrato as VenceContrato 
                        , DatInicioAno
                        , IntSalarioActual as salario
                        , DatFecRetiro 
                                             
                        , IntLiqAuxTransporte as AuxTrasporte
                        , IntdiasLaborados  as DiasLaborados
                        , IntdiasSemestre  as DiasSemestre 
                        , IntdiasIndemnizacion as DiasIndemnizacion
                        , IntdiasAno   as DiasAno
                        , IntdiasUltimoAno as DiasUltimoAno
                        , IntdiasVacaciones as DiasVacaciones
                        , IntBaseCesantias as BaseCesantias
                        , IntBaseVacaciones as BaseVacaciones
                        , IntBasePrima as BasePrima
                        , IntBaseCesantiasAnt as BaseCesantiasAnt
                                             
                        , IntLiqCesantias as Cesantias
                        , IntLiqIntCesantias as InteresesCesantias
                        , IntLiqVacaciones as Vacaciones
                        , IntLiqPrima as Prima
                        , IntLiqIndemnizacion as Indemnizacion 
                                                                    
                        , IntLiqCesantiasAnt as CesantiasAnt
                         , IntLiqIntCesantiasAnt as InteresesCesantiasAnt
                        
                        , IntLiqPago as Pago
                   FROM  TMPLiquidacionEmpleados as Liquidacion
                    Inner Join TblEmpleados on  Liquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado And Liquidacion.IntContrato = TblEmpleados.IntContratoActual " & vbCrLf
            Strsql += " WHERE(StrEmpleado = StrEmpleado)" & vbCrLf
            Strsql += StrCondicion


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

            Strsql = "Delete From TMPLiquidacionEmpleados"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "INSERT INTO TMPLiquidacionEmpleados  ( StrEmpleado, IntContrato, IntTipoContrato, datFecIngreso, DatVenceContrato, IntSalarioActual) "
            Strsql += "SELECT  StrEmpleado, IntContrato, IntTipoContrato, datFecIngreso, DatVenceContrato, IntSalarioActual
                    FROM  tblempleadoscontratos contrato
                    Inner join TblEmpleados on  contrato.StrEmpleado = TblEmpleados.StrIdEmpleado and contrato.IntContrato = TblEmpleados.IntContratoActual
                  WHERE TblEmpleados.IntEstado = 1" & vbCrLf
            Strsql += " AND TblEmpleados.IntEmpresaE = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += StrCondicion
            If Cl_Funciones.EjecutaInstruccion(Strsql, 1) = "OK" Then
                Strsql = "update TMPLiquidacionEmpleados  set TMPLiquidacionEmpleados.IntLiqAuxTransporte = (select TblAnos.IntSubTransporte from TblAnos where tblAnos.IntIdAno= " & Cl_VariablesGlobales.AgnoActual & ")" & vbCrLf
                Strsql += " From  TMPLiquidacionEmpleados contrato
                    Inner join TblEmpleados on  contrato.StrEmpleado = TblEmpleados.StrIdEmpleado and contrato.IntContrato = TblEmpleados.IntContratoActual
                    WHERE TblEmpleados.IntEstado = 1
                    AND TblEmpleados.IntPagaTransporte = 1" & vbCrLf
                Strsql += " AND TblEmpleados.IntEmpresaE = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Strsql += StrCondicion

                If Cl_Funciones.EjecutaInstruccion(Strsql, 1) = "OK" Then
                    Return True
                Else
                    Return False
                End If
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Function

    Public Sub calculadias(PstrEmpleado As String, PIntContrato As Integer, PIntTipoContrato As Integer, PIntSalarioactual As Double, ByVal DatFechaIngreso As Date, ByVal DatFecRetiro As Date, ByRef PDias As Short, ByRef PDiasAno As Integer, ByRef PDiasVacaciones As Integer, ByRef PDiasSem As Integer, ByRef PintDiasIndemnizacion As Integer)
        On Error Resume Next
        Dim TipoContrato As Byte
        Dim MintDiasVac As Integer
        Dim SuperaSalario As Byte
        Dim MintDiasUltAno As Integer
        Dim StrSql As String = ""


        DatIFechaUAno = DatFechaIngreso
        DatFFechaUAno = Year(DatFecRetiro) - 1 & "-12-31"

        If Year(DatFechaIngreso) < (Year(DatFecRetiro) - 1) Then
            DatIFechaUAno = Year(DatFecRetiro) - 1 & "-01-01"

        End If

        MintDiasUltAno = Cl_FuncionesFecha.DiasEntreFechasMes(DatIFechaUAno, DatFFechaUAno, 0)
        If MintDiasUltAno < 0 Then
            MintDiasUltAno = 0
        End If

        PDias = Cl_FuncionesFecha.DiasEntreFechasMes(DatFechaIngreso, DatFecRetiro, 1)
        PDiasAno = DiasAno(DatFecRetiro, DatFechaIngreso)
        MintDiasVac = Cl_FuncionesFecha.DiasEntreFechasMes(DatFechaIngreso, DatFecRetiro, 1) - (Cl_FuncionesBD.GetVacacionesDiasDisFrutados(PstrEmpleado, PIntContrato) * 360 / 15)
        If MintDiasVac < 0 Then
            MintDiasVac = 0
        End If

        PDiasVacaciones = MintDiasVac
        PDiasSem = DiasSem(DatFechaIngreso, DatFecRetiro)


        'Segun el Articulo 63 valida si el empleado gana un salario mayor o igual a 10 salarios minimos
        If PIntSalarioactual >= (Cl_VariablesGlobalesNomina.GintSalarioMinimo * 10) Then
            SuperaSalario = 1
        Else
            SuperaSalario = 0
        End If
        Select Case PIntTipoContrato
            Case 1, 4
                PintDiasIndemnizacion = Math.Round(DiasLiquidaindemnizacionCTI(SuperaSalario, PDias))
            Case 2
                PintDiasIndemnizacion = Math.Round(DiasLiquidaindemnizacionCTF(PstrEmpleado, PIntContrato, DatFecRetiro))
        End Select

        StrSql = "Update TMPLiquidacionEmpleados " & vbCrLf
        StrSql += "set IntdiasLaborados = " & PDias & vbCrLf
        StrSql += " ,IntdiasSemestre = " & PDiasSem & vbCrLf
        StrSql += " ,IntdiasIndemnizacion = " & PintDiasIndemnizacion & vbCrLf
        StrSql += ", IntdiasAno = " & PDiasAno & vbCrLf
        StrSql += ", IntdiasUltimoAno=" & MintDiasUltAno & vbCrLf
        StrSql += " ,IntdiasVacaciones = " & MintDiasVac & vbCrLf
        StrSql += " Where strempleado = '" & PstrEmpleado & "'" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(StrSql, 1)

    End Sub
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
    ''' <summary>
    ''' calcula los acumulados del empleado para el porceso de liquidacion
    ''' </summary>
    ''' <param name="pstrempleado">identificacion del empleado</param>
    ''' <param name="Pintcontrato">numero de contrato</param>
    ''' <param name="PintBasico">salario basico</param>
    ''' <param name="PIntAuxTransporte">auxilio de trasnsporte</param>
    ''' <param name="PintDiasUltimoAno">dias laborados en el año anterior</param>
    ''' <param name="DatFechaAcumulados">Fecha de acumulados</param>
    ''' <param name="PDatFechaIngreso">Fecha de ingreso</param>
    ''' <param name="PDatFecRetiro">Fecha de retiro</param>
    Public Sub CargaAcumulados(ByVal pstrempleado As String, ByVal Pintcontrato As Integer, ByVal PintBasico As Double, ByVal PIntAuxTransporte As Double, ByVal PintDiasUltimoAno As Integer, ByVal DatFechaAcumulados As Date, ByVal PDatFechaIngreso As Date, ByVal PDatFecRetiro As Date)
        Try
            Dim IntPromedioCesantias As Double = 0
            Dim IntPromedioCesantiasAnt As Double = 0
            Dim IntPromedioVacaciones As Double = 0
            Dim IntPromedioPrima As Double = 0
            'se convierte el empleado en un combotabla
            Dim CboEmpleado As New HgiComboTabla
            CboEmpleado.TxtClave.Text = pstrempleado



            'se calcula el valor del acumulado para cesantias
            IntPromedioCesantias = DatosCesantias(CboEmpleado, Pintcontrato, PIntAuxTransporte, DatFechaAcumulados, PDatFechaIngreso)
            If PintDiasUltimoAno > 0 Then
                'se calcula el valor del acumulado para cesantias año anterior
                IntPromedioCesantiasAnt = DatosCesantiasAnt(CboEmpleado, Pintcontrato, PDatFecRetiro, PDatFechaIngreso)
            End If
            'se calcula el acumulado para vacaciones
            IntPromedioVacaciones = DatosVacaciones(CboEmpleado, Pintcontrato, PintBasico, DatFechaAcumulados, PDatFechaIngreso)

            IntPromedioPrima = DatosPrima(CboEmpleado, Pintcontrato, PIntAuxTransporte, DatFechaAcumulados, PDatFechaIngreso)

            'Se actualiza los acumulados del empleado
            Strsql = "Update TMPLiquidacionEmpleados " & vbCrLf
            Strsql += "set IntBaseCesantias = " & IntPromedioCesantias & vbCrLf
            Strsql += " ,IntBaseCesantiasAnt = " & IntPromedioCesantiasAnt & vbCrLf
            Strsql += " ,IntBaseVacaciones = " & IntPromedioVacaciones & vbCrLf
            Strsql += " ,IntBasePrima = " & IntPromedioPrima & vbCrLf
            Strsql += " Where strempleado = '" & pstrempleado & "'" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Catch ex As Exception

            Cl_Funciones.DesplegarError(ex)

        End Try
    End Sub
    ''' <summary>
    ''' calcula la base para el calculo de las cesantias en la liquidacion definitiva
    ''' </summary>
    ''' <param name="pstrempleado">numero de identificacion del empelado</param>
    ''' <param name="Pintcontrato">número de contrato</param>
    ''' <param name="PIntAuxTransporte">valor del auxilio de transporte</param>
    ''' <param name="DatFechaAcumulados">fecha para el calculo del acumulado</param>
    ''' <param name="PDatFechaIngreso">fecha de ingreso del empleado</param>
    ''' <returns></returns>
    Public Function DatosCesantias(ByVal pstrempleado As HgiComboTabla, ByVal Pintcontrato As Integer, ByVal PIntAuxTransporte As Double, ByVal DatFechaAcumulados As Date, ByVal PDatFechaIngreso As Date) As Double
        Dim PDatFechaI As Date
        Dim PDatFechaF As Date
        Dim PbytMeses As Integer
        Dim DiasTrabajo As Integer
        Dim IntPromedioCes As Integer
        Dim Dias As Integer

        Try
            Dias = DiasAno(DatFechaAcumulados, PDatFechaIngreso)

            PbytMeses = Cl_FuncionesValores.RedondearABase(Dias / 30, 1, 2)
            If PbytMeses = 0 Then
                PbytMeses = 1
            End If

            PDatFechaF = DatFechaAcumulados
            PDatFechaI = Cl_FuncionesFecha.Restames(PDatFechaF, PbytMeses)

            ''Valida que la fecha inicial de las cesantias no sea inferior al 31 de Diciembre
            If PDatFechaI <= Year(PDatFechaI) & "-12-31" Then
                PDatFechaI = Year(PDatFechaF) & "-01-01"
            End If

            DiasTrabajo = Cl_FuncionesFecha.DiasEntreFechas(PDatFechaIngreso, PDatFechaF, 1)
            If (PbytMeses * 30) > DiasTrabajo Then

                PDatFechaI = PDatFechaIngreso
            End If

            Ctrl_GeneralNomina.LeerAcumuladosLiquidacion(pstrempleado, Pintcontrato, False, 0, 1, PDatFechaI, PDatFechaF, True, 1)


            IntPromedioCes = Cl_FuncionesBD.GetAcumuladoCampoDouble(pstrempleado.TxtClave.Text, Pintcontrato, "IntValor1")
            If IntPromedioCes < Cl_VariablesGlobalesNomina.GintSalarioMinimo Then

                IntPromedioCes = Cl_VariablesGlobalesNomina.GintSalarioMinimo

            End If
            If Cl_FuncionesBD.GetEmpresaCampoByte("IntCesantiasAuxTte") Then
                IntPromedioCes = IntPromedioCes + PIntAuxTransporte
            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
        Return IntPromedioCes
    End Function
    ''' <summary>
    ''' calcula la base de las cesantias del año anterior
    ''' </summary>
    ''' <param name="PstrEmpleado">numero de identificacion del empelado</param>
    ''' <param name="Pintcontrato">número de contrato</param>
    ''' <param name="DatFecRetiro">Fecha de ingreso del empelado</param>
    ''' <param name="DatFechaIngreso">Fecha de retiro del empleado</param>
    ''' <returns></returns>
    Private Function DatosCesantiasAnt(ByVal PstrEmpleado As HgiComboTabla, ByVal Pintcontrato As Integer, ByVal DatFecRetiro As Date, ByVal DatFechaIngreso As Date) As Double

        Dim IntPromedioCesesantiasAnt As Double
        Dim PDatFechaI As Date
        Dim PDatFechaF As Date
        Dim PbytMeses As Integer
        Dim Pmes As Integer
        Dim PAno As Integer


        Try

            PAno = DatFecRetiro.Year - 1
            PDatFechaF = PAno & "-12-31"

            PbytMeses = 11
            If PbytMeses < 0 Then
                PbytMeses = 0
            End If

            Pmes = PDatFechaF.Month - PbytMeses
            PDatFechaI = PAno & "-" & Pmes & "-01"
            If PDatFechaI < DatFechaIngreso Then
                PDatFechaI = DatFechaIngreso
            End If



            Ctrl_GeneralNomina.LeerAcumuladosLiquidacion(PstrEmpleado, Pintcontrato, False, 0, 1, PDatFechaI, PDatFechaF, True, 1)
            IntPromedioCesesantiasAnt = Cl_FuncionesBD.GetAcumuladoCampoDouble(PstrEmpleado.TxtClave.Text, Pintcontrato, "IntValor1")

            If IntPromedioCesesantiasAnt < Cl_VariablesGlobalesNomina.GintSalarioMinimo Then

                IntPromedioCesesantiasAnt = Cl_VariablesGlobalesNomina.GintSalarioMinimo
            End If

            If Cl_FuncionesBD.GetEmpresaCampoByte("IntCesantiasAuxTte") Then
                IntPromedioCesesantiasAnt = IntPromedioCesesantiasAnt + IntAuxTTeAnoAnterior
            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
        Return IntPromedioCesesantiasAnt

    End Function
    ''' <summary>
    ''' Calcula la base para el calculo de vacaciones
    ''' </summary>
    ''' <param name="PstrEmpleado">numero de identificacion del empelado</param>
    ''' <param name="Pintcontrato">número de contrato</param>
    ''' <param name="PintBasico">salario basico del empleado</param>
    ''' <param name="DatFechaAcumulados">fecha para el calculo de acumulados</param>
    ''' <param name="PDatFechaIngreso">fecha de ingreso</param>
    ''' <returns></returns>
    Private Function DatosVacaciones(ByVal PstrEmpleado As HgiComboTabla, ByVal Pintcontrato As Integer, ByVal PintBasico As Double, ByVal DatFechaAcumulados As Date, ByVal PDatFechaIngreso As Date) As Double
        Dim PDatFechaI As Date
        Dim PDatFechaF As Date
        Dim PbytMeses As Integer
        Dim IntPromedioVacaciones As Double


        Try

            Dim DiasTrabajo As Integer
            PbytMeses = Cl_FuncionesFecha.MesesEntreFechas(PDatFechaIngreso, DatFechaAcumulados, False)
            If PbytMeses = 0 Then
                PbytMeses = 1
            End If
            If PbytMeses > 12 Then
                PbytMeses = 12
            End If

            PDatFechaF = DatFechaAcumulados
            'se obtiene la fecha inicial para los acumulados
            PDatFechaI = Cl_FuncionesFecha.Restames(PDatFechaF, PbytMeses)

            'Valida que la fecha inicial de las vacaciones no termine en 31 del mes
            If (PDatFechaI.Day) = "31" Then
                PDatFechaI = Cl_FuncionesFecha.SumaFecha(Year(PDatFechaI) & "-" & Month(PDatFechaI) & "- 01", 2, 1)
            End If

            DiasTrabajo = Cl_FuncionesFecha.DiasEntreFechas(PDatFechaIngreso, PDatFechaF, 1)
            If (PbytMeses * 30) > DiasTrabajo Then

                PDatFechaI = PDatFechaIngreso
            End If


            Ctrl_GeneralNomina.LeerAcumuladosLiquidacion(PstrEmpleado, Pintcontrato, False, 0, 1, PDatFechaI, PDatFechaF, True, 1)

            If Cl_FuncionesBD.GetEmpresaCampoByte("IntVacPromBasico") Then
                IntPromedioVacaciones = PintBasico + Cl_FuncionesBD.GetAcumuladoCampoDouble(PstrEmpleado.TxtClave.Text, Pintcontrato, "IntValor6")
            Else
                IntPromedioVacaciones = Cl_FuncionesBD.GetAcumuladoCampoDouble(PstrEmpleado.TxtClave.Text, Pintcontrato, "IntValor6")
            End If

            If IntPromedioVacaciones < Cl_VariablesGlobalesNomina.GintSalarioMinimo Then

                IntPromedioVacaciones = Cl_VariablesGlobalesNomina.GintSalarioMinimo

            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Return 0
        End Try

        Return IntPromedioVacaciones
    End Function

    ''' <summary>
    ''' calcula la base para la liquidacion de la prima en el porceso de liquidacion definitiva
    ''' </summary>
    ''' <param name="PstrEmpleado">número de identificacion del empelado</param>
    ''' <param name="Pintcontrato">número de contrato</param>
    ''' <param name="PIntAuxTransporte">valor del auxilio de transporte</param>
    ''' <param name="DatFechaAcumulados">fecha para el calculo de los acumulados</param>
    ''' <param name="PDatFechaIngreso">fecha de ingreso del empleado</param>
    ''' <returns></returns>
    Private Function DatosPrima(ByVal PstrEmpleado As HgiComboTabla, ByVal Pintcontrato As Integer, ByVal PIntAuxTransporte As Double, ByVal DatFechaAcumulados As Date, ByVal PDatFechaIngreso As Date) As Double

        Dim PDatFechaI As Date
        Dim PDatFechaF As Date
        Dim IntMeses As Integer
        Dim DiasPrima As Integer
        Dim IntPromedioPrima As Double = 0

        Try
            Dim DiasTrabajo As Integer

            DiasPrima = DiasSem(PDatFechaIngreso, DatFechaAcumulados)

            IntMeses = Cl_FuncionesValores.RedondearABase(DiasPrima / 30, 1, 2)
            If IntMeses = 0 Then
                IntMeses = 1
            End If

            PDatFechaF = DatFechaAcumulados
            PDatFechaI = Cl_FuncionesFecha.Restames(PDatFechaF, IntMeses)
            ''valida si esta liquidando de prima es del segundo periodo y asigna la fecha inicial en el mes 07 dia 01 en el caso que sea inferior al mes de 07
            If Month(PDatFechaF) >= 7 Then
                If Month(PDatFechaI) <= 7 Then
                    PDatFechaI = Year(PDatFechaI) & "-07-01"
                End If
            End If
            If Month(PDatFechaF) <= 6 Then
                If Year(PDatFechaI) <= Year(PDatFechaF) Then
                    PDatFechaI = Year(PDatFechaF) & "-01-01"
                End If
            End If

            DiasTrabajo = Cl_FuncionesFecha.DiasEntreFechas(PDatFechaIngreso, PDatFechaF, 1)
            If (IntMeses * 30) > DiasTrabajo Then

                PDatFechaI = PDatFechaIngreso
            End If

            Ctrl_GeneralNomina.LeerAcumuladosLiquidacion(PstrEmpleado, Pintcontrato, False, 0, 1, PDatFechaI, PDatFechaF, True, 1)



            IntPromedioPrima = Cl_FuncionesBD.GetAcumuladoCampoDouble(PstrEmpleado.TxtClave.Text, Pintcontrato, "IntValor2")
            If IntPromedioPrima < Cl_VariablesGlobalesNomina.GintSalarioMinimo Then
                IntPromedioPrima = Cl_VariablesGlobalesNomina.GintSalarioMinimo

            End If

            If Cl_FuncionesBD.GetEmpresaCampoByte("IntPrimaAuxTte") Then
                IntPromedioPrima = IntPromedioPrima + PIntAuxTransporte
            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

        Return IntPromedioPrima
    End Function

    Public Sub Liquidar(ByVal PstrEmpleado As String, ByVal Pintcontrato As Integer, ByVal PIntBasico As Integer, ByVal PIntAuxilioTransporte As Integer, ByVal PDatFechaRetiro As Date, ByVal PintPromedioPrima As Integer, ByVal PIntDiasPrima As Integer, ByVal PBolLiquidaPrima As Boolean, ByVal PintPromedioCes As Integer, ByVal PIntDiasCes As Integer, ByVal PintPromedioVac As Integer, ByVal PIntdiasVacaciones As Integer, ByVal PintPromedioCesAnt As Integer, ByVal PintDiasAnoAnterior As Integer, ByVal PBolLiquidaCesantiasAnt As Boolean, ByVal BolLiquidaIndemnizacion As Boolean, ByVal IndexTipoLiquida As Byte, ByVal PintDiasIndemnizacion As Integer)
        Dim MintTotal As Double
        Dim TipoCotizante As String
        Dim Regimen As String
        Dim MintBasicoAnt As Double
        Dim StrCesantias As String
        Dim PIntValorCesantias As Integer = 0
        Dim StrIntCesantias As String
        Dim PIntValorInteresesCesantias, PintValorCesantiasAnterior, PintValorInteresCesantiasAnt, PintValorPrima, PintValorVacaciones As Integer
        Dim StrCesantiasAnt As String
        Dim StrIntCesantiasAnt As String
        Dim StrPrima As String
        Dim StrVacaciones As String
        Dim PIntDiasCesAnt As Integer = 0
        Dim PintBaseCes As Integer = 0
        Dim PintBaseCesAnt As Integer = 0
        Dim PintBasePrima As Integer = 0
        Dim PintBaseVaciones As Integer = 0
        Dim PintValorIndemnizacion As Integer = 0

        If PstrEmpleado = 71363079 Then
            PstrEmpleado = PstrEmpleado
        End If
        Try

            TipoCotizante = Cl_FuncionesBD.GetEmpleadoContratoCampoString(PstrEmpleado, Pintcontrato, "StrTipoCotizante")

            Regimen = Cl_FuncionesBD.GetEmpleadoCampoString(PstrEmpleado, "IntRegimen")

            If BolLiquidaIndemnizacion Then
                PintValorIndemnizacion = Liquidaindemnizacion(PstrEmpleado, PIntBasico, PintPromedioVac, IndexTipoLiquida, PintDiasIndemnizacion)
            End If

#Region "liquidacion de cesantias"

            If PBolLiquidaCesantiasAnt Then

                PIntDiasCesAnt = PintDiasAnoAnterior
            End If

            If IndexTipoLiquida = 0 Then
                MintBasicoAnt = Cl_FuncionesBD.GetSalarioEmpleado(PstrEmpleado, Cl_VariablesGlobales.AgnoActual - 1, Cl_FuncionesBD.GetEmpresaCampoInteger("IntPeriodosNom"))
                If Cl_FuncionesBD.GetEmpleadoCampoByte(PstrEmpleado, "IntPagaTransporte") = 1 Then
                    If PIntBasico >= (Cl_VariablesGlobalesNomina.GintSalarioMinimo * 2) Then
                        PintBaseCes = PIntBasico
                    Else
                        PintBaseCes = PIntBasico + PIntAuxilioTransporte
                    End If

                    If MintBasicoAnt > 0 Then

                        PintBaseCesAnt = MintBasicoAnt + MintBasicoAnt
                    Else
                        PintBaseCesAnt = PintBaseCes

                    End If

                Else
                    PintBaseCes = PIntBasico
                    If MintBasicoAnt > 0 Then
                        PintBaseCesAnt = MintBasicoAnt
                    Else

                        PintBaseCesAnt = PIntBasico

                    End If

                End If
            Else
                PintBaseCes = PintPromedioCes
                PintBaseCesAnt = PintPromedioCesAnt
            End If


            If Cl_FuncionesBD.GetRegimenLabCampoByte(Regimen, "IntCesantias") = 0 Then
                PintBaseCes = 0
                PintBaseCesAnt = 0
            End If
            If TipoCotizante = 12 Or TipoCotizante = 19 Then
                PintBaseCes = 0
                PintBaseCesAnt = 0
            End If
            If Cl_FuncionesBD.GetEmpleadoCampoByte(PstrEmpleado, "IntSalarioIntegral") = 1 Then
                PintBaseCes = 0
                PintBaseCesAnt = 0
                PintBasePrima = 0

            End If


            PIntValorCesantias = (PintBaseCes / 30) * (PIntDiasCes / 360) * Cl_FuncionesBD.GetRegimenLabCampoInteger(Cl_FuncionesBD.GetEmpleadoCampoString(PstrEmpleado, "IntRegimen"), "IntDiasCesantias")
            PIntValorCesantias = PIntValorCesantias - Cl_FuncionesBD.GetAnticipoCesantias(PDatFechaRetiro.Year, PstrEmpleado, Pintcontrato, "intValor")
            StrCesantias = "= " & Format(PintBaseCes, "#,###") & " / 30 * (" & PIntDiasCes & " / 360) * " & Cl_FuncionesBD.GetRegimenLabCampoInteger(Cl_FuncionesBD.GetEmpleadoCampoString(PstrEmpleado, "IntRegimen"), "IntDiasCesantias")

            'TxtCesantiasAnt.Text = Format(PintBaseCesAnt * PIntDiasCesAnt1 / 360, "#,###")

            PintValorCesantiasAnterior = (PintBaseCesAnt / 30) * (PIntDiasCesAnt / 360) * Cl_FuncionesBD.GetRegimenLabCampoInteger(Cl_FuncionesBD.GetEmpleadoCampoString(PstrEmpleado, "IntRegimen"), "IntDiasCesantias")
            PintValorCesantiasAnterior = PintValorCesantiasAnterior - Cl_FuncionesBD.GetAnticipoCesantias((PDatFechaRetiro.Year - 1), PstrEmpleado, Pintcontrato, "intValor")
            StrCesantiasAnt = "= " & Format(PintBaseCesAnt, "#,###") & " / 30 * (" & PIntDiasCesAnt & " / 360) * " & Cl_FuncionesBD.GetRegimenLabCampoInteger(Cl_FuncionesBD.GetEmpleadoCampoString(PstrEmpleado, "IntRegimen"), "IntDiasCesantias")

            If PBolLiquidaCesantiasAnt = False Then
                PintValorCesantiasAnterior = 0
                StrCesantiasAnt = ""
            End If
            PIntValorInteresesCesantias = PIntValorCesantias * 0.12 * PIntDiasCes / 360
            Try
                PIntValorInteresesCesantias = PIntValorInteresesCesantias - Cl_FuncionesBD.GetAnticipoCesantias(PDatFechaRetiro.Year, PstrEmpleado, Pintcontrato, "IntIntereses")
            Catch ex As Exception
                PIntValorInteresesCesantias = 0
            End Try

            StrIntCesantias = "= " & Format(PIntValorCesantias, "#,###") & " * 0.12 * (" & PIntDiasCes & " / 360)"

            PintValorInteresCesantiasAnt = (PintValorCesantiasAnterior) * 0.12 * PIntDiasCesAnt / 360
            PintValorInteresCesantiasAnt = Format(CInt(PintValorInteresCesantiasAnt)) - Cl_FuncionesBD.GetAnticipoCesantias((PDatFechaRetiro.Year - 1), PstrEmpleado, Pintcontrato, "IntIntereses")
            StrIntCesantiasAnt = "= " & (PintValorCesantiasAnterior) & " * 0.12 * (" & PIntDiasCesAnt & " / 360)"
            If PBolLiquidaCesantiasAnt = False Then
                PintValorInteresCesantiasAnt = 0
                StrIntCesantiasAnt = ""
            End If

#End Region

#Region "vacaciones"
            If IndexTipoLiquida = 0 Then
                PintBaseVaciones = PIntBasico
            Else
                PintBaseVaciones = PintPromedioVac

            End If
            If TipoCotizante = 12 Or TipoCotizante = 19 Then
                PintBaseVaciones = 0
            End If

            PintValorVacaciones = PintBaseVaciones / 2 * CInt(PIntdiasVacaciones) / 360
            StrVacaciones = "= (" & Format(PintBaseVaciones, "#,###") & " / 2) * (" & Val(PIntdiasVacaciones) & " / 360)"
#End Region

#Region "liquidacion de prima"
            If PBolLiquidaPrima Then
                If IndexTipoLiquida = 0 Then
                    If PIntAuxilioTransporte > 1 Then
                        If PIntBasico >= (Cl_VariablesGlobalesNomina.GintSalarioMinimo * 2) Then
                            PintBasePrima = PIntBasico
                        Else
                            PintBasePrima = (PIntBasico + PIntAuxilioTransporte)
                        End If

                    Else
                        PintBasePrima = (PIntBasico)
                    End If
                Else
                    PintBasePrima = (PintPromedioPrima)

                End If
            Else
                PintBasePrima = 0
            End If

            If Cl_FuncionesBD.GetRegimenLabCampoByte(Cl_FuncionesBD.GetEmpleadoCampoString(PstrEmpleado, "IntRegimen"), "IntPrimaServicios") = 0 Then
                PintBasePrima = 0
            End If
            If TipoCotizante = 12 Or TipoCotizante = 19 Then
                PintBasePrima = 0
            End If
            PintValorPrima = PintBasePrima / 2 * PIntDiasPrima / 180
            StrPrima = "= (" & Format(PintBasePrima, "#,###") & " / 2) * (" & PIntDiasPrima & " / 180)"
#End Region


            MintTotal = PIntValorCesantias + PIntValorInteresesCesantias + PintValorCesantiasAnterior + PintValorInteresCesantiasAnt + PintValorVacaciones + PintValorPrima + PintValorIndemnizacion


            'Se actualiza los acumulados del empleado
            Strsql = "Update TMPLiquidacionEmpleados " & vbCrLf
            Strsql += "set IntLiqCesantias = " & PIntValorCesantias & vbCrLf
            Strsql += " ,IntLiqIntCesantias = " & PIntValorInteresesCesantias & vbCrLf
            Strsql += " ,IntLiqVacaciones = " & PintValorVacaciones & vbCrLf
            Strsql += " ,IntLiqPrima = " & PintValorPrima & vbCrLf


            Strsql += " ,StrLiqCesantias = '" & StrCesantias & "'" & vbCrLf
            Strsql += " ,StrLiqIntCesantias = '" & StrIntCesantias & "'" & vbCrLf
            Strsql += " ,StrLiqVacaciones = '" & StrVacaciones & "'" & vbCrLf
            Strsql += " ,StrLiqPrima = '" & StrPrima & "'" & vbCrLf

            Strsql += " ,IntLiqCesantiasAnt = " & PintValorCesantiasAnterior & vbCrLf
            Strsql += " ,IntLiqIntCesantiasAnt = " & PintValorInteresCesantiasAnt & vbCrLf
            Strsql += " ,StrLiqCesantiasAnt = '" & StrCesantiasAnt & "'" & vbCrLf
            Strsql += " ,StrLiqIntCesantiasAnt = '" & StrIntCesantiasAnt & "'" & vbCrLf
            Strsql += " ,IntLiqPago = " & MintTotal & vbCrLf
            Strsql += " Where strempleado = '" & PstrEmpleado & "'" & vbCrLf

            Cl_Funciones.EjecutaInstruccion(Strsql, 1)



        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub


    Public Function Liquidaindemnizacion(ByVal Pstrempleado As String, ByVal PintBasico As Integer, ByVal PintBaseIndemnizacion As Integer, ByVal IndexTipoLiquida As Byte, ByVal PintDiasIndemnizacion As Integer) As Integer
        Dim IntIndemnizacion As Integer = 0
        Dim StrIndemnizacion As String = ""
        Dim PintBaseIndem As Double

        Try
            If IndexTipoLiquida = 0 Then
                PintBaseIndem = PintBasico
            Else
                PintBaseIndem = PintBaseIndemnizacion
            End If

            IntIndemnizacion = PintBaseIndem * CInt(PintDiasIndemnizacion) / 30
            StrIndemnizacion = "= (" & Format(PintBaseIndem, "#,###") & " / 30) * " & PintDiasIndemnizacion

            'Se actualiza los acumulados en la base de datos
            Strsql = "Update TMPLiquidacionEmpleados " & vbCrLf
            Strsql += "set IntLiqIndemnizacion = " & IntIndemnizacion & vbCrLf
            Strsql += " ,StrLiqIndemnizacion = '" & StrIndemnizacion & "'" & vbCrLf
            Strsql += " Where strempleado = '" & Pstrempleado & "'" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

        Return IntIndemnizacion


    End Function

    Public Sub Grabar(ByVal PDatFechaRetiro As Date, ByVal DatFechaUltimaAno As Date)
        Try
            Dim Strsql As String


            Strsql = "Update TblEmpleados" & vbCrLf
            Strsql += " Set IntEstado = 0" & vbCrLf
            Strsql = Strsql & " Where StrIdEmpleado in  (Select strempleado FROM TMPLiquidacionEmpleados) " & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "Update TblEmpleadosContratos"
            Strsql = Strsql & "  SET TblEmpleadosContratos.IntEstado = 0 "
            If IsNothing(PDatFechaRetiro) Then
            Else
                Strsql += ",TblEmpleadosContratos.DatFecRetiro = '" & PDatFechaRetiro & "'" & vbCrLf
            End If

            Strsql += ",TblEmpleadosContratos.IntdiasLaborados = Liq.IntdiasLaborados " & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntLiqAuxTransporte = Liq.IntLiqAuxTransporte" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntLiqCesantias = Liq.IntLiqCesantias" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntLiqIntCesantias = liq.IntLiqIntCesantias " & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntLiqCesantiasAnt= Liq.IntLiqCesantiasAnt" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntLiqIntCesantiasAnt = Liq.IntLiqIntCesantiasAnt" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntLiqVacaciones = liq.IntLiqVacaciones " & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntLiqPrima= liq.IntLiqPrima " & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntLiqIndemnizacion = liq.IntLiqIndemnizacion " & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntLiqPago = liq.IntLiqPago" & vbCrLf
            Strsql += " ,TblEmpleadosContratos.StrLiqCesantias=  liq.StrLiqCesantias" & vbCrLf
            Strsql += " ,TblEmpleadosContratos.StrLiqIntCesantias = liq.StrLiqIntCesantias " & vbCrLf
            Strsql += ",TblEmpleadosContratos.StrLiqCesantiasAnt= liq.StrLiqCesantiasAnt" & vbCrLf
            Strsql += " ,TblEmpleadosContratos.StrLiqIntCesantiasAnt=  liq.StrLiqIntCesantiasAnt " & vbCrLf
            Strsql += ",TblEmpleadosContratos.StrLiqVacaciones = liq.StrLiqVacaciones " & vbCrLf
            Strsql += ",TblEmpleadosContratos.StrLiqPrima = liq.StrLiqPrima " & vbCrLf
            Strsql += ", TblEmpleadosContratos.StrLiqIndemnizacion = liq.StrLiqIndemnizacion " & vbCrLf

            If IsNothing(DatFechaUltimaAno) Then
            Else
                Strsql += ",TblEmpleadosContratos.DatInicioAno = '" & DatFechaUltimaAno & "'"
            End If
            Strsql += " FROM TblEmpleadosContratos Contrato " & vbCrLf
            Strsql += " INNER JOIN TMPLiquidacionEmpleados liq  on Contrato.StrEmpleado = liq.StrEmpleado and Contrato.IntContrato= liq.IntContrato " & vbCrLf

            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        Catch ex As Exception

        End Try



    End Sub


    Public Sub Anular()
        Dim Strsql As String
        Try

            Strsql = "Update TblEmpleadosContratos"
            Strsql += " Set IntEstado = 1"
            Strsql += ",DatFecRetiro = null"
            Strsql += ",DatLiqUltimaNomina = 0"
            Strsql += ",StrMotivoRetiro = ''"
            Strsql += ",IntDiasLaborados = 0"
            Strsql += ",IntLiqAuxTransporte = 0"
            Strsql += ",IntLiqCesantias = 0"
            Strsql += ",IntLiqIntCesantias = 0"
            Strsql += ",IntLiqVacaciones = 0"
            Strsql += ",IntLiqPrima = 0"
            Strsql += ",IntLiqSalariosXPagar = 0"
            Strsql += ",IntLiqIndemnizacion = 0"
            Strsql += ",IntLiqOtrosPagos = 0"
            Strsql += ",IntLiqDeducciones = 0"
            Strsql += ",IntLiqPago = 0"
            Strsql += " Where StrEmpleado  in  (Select strempleado FROM TMPLiquidacionEmpleados) "

            Cl_Funciones.EjecutaInstruccion(Strsql, 1)


            Strsql = "Update TblEmpleados"
            Strsql += " Set IntEstado = 1"
            Strsql += " Where StrIdEmpleado  in  (Select strempleado FROM TMPLiquidacionEmpleados)"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub

    Public Function CargarValor(ByVal PValor As Byte, ByVal PIntCargaVac As Integer, ByVal Pstrempleado As String, ByVal PIntDiasAno As Integer, ByVal Pintdiasvacaciones As Integer) As Boolean
        Dim Strsql As String
        Dim StrValor As String = ""
        Dim StrValorVac As String = ""
        Dim StrConcepto As String = ""
        Dim StrConceptoVac As String = ""
        Dim Documento As String = ""
        Dim forma As New Form

        If Cl_FuncionesBD.ValidaCalendario(forma, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, True) = False Then
            Return False
        End If

        Select Case PValor
            Case 1, 6
                StrConcepto = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoCesantias")
            Case 2, 7
                StrConcepto = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoIntCesantias")
            Case 3
                StrConcepto = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoVacacionesDef")

                StrConceptoVac = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoVacacionesDef")
            Case 4
                StrConcepto = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoPrima")
            Case 5
                StrConcepto = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoIndemnizacion")


            Case Else

        End Select



        Strsql = "delete from tblNovedadesP" & vbCrLf
        Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Strsql += "And StrEmpleado = '" & Pstrempleado & "'" & vbCrLf
        Strsql += "And StrConcepto= '" & StrConcepto & "'" & vbCrLf
        Select Case PValor
            Case 6, 7
                Strsql += "And IntDocumento = " & Cl_VariablesGlobales.AgnoActual - 1 & vbCrLf
                Documento = Cl_VariablesGlobales.AgnoActual - 1 & vbCrLf
            Case Else
                Strsql += "And IntDocumento = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Documento = Cl_VariablesGlobales.AgnoActual & vbCrLf
        End Select


        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        If PIntCargaVac = 1 Then
            Strsql = "delete from tblNovedadesP" & vbCrLf
            Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "And StrEmpleado = '" & Pstrempleado & "'" & vbCrLf
            Strsql += "And StrConcepto= '" & StrConceptoVac & "'" & vbCrLf
            Select Case PValor
                Case 6, 7
                    Strsql += "And IntDocumento = " & Cl_VariablesGlobales.AgnoActual - 1 & vbCrLf
                Case Else
                    Strsql += "And IntDocumento = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            End Select
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        End If


        Select Case PValor
            Case 1
                StrValor = "TblempleadosContratos.intLiqCesantias" & vbCrLf

            Case 2
                StrValor = "TblempleadosContratos.intLiqIntCesantias" & vbCrLf

            Case 3

                If PIntCargaVac = 1 Then
                    Dim IntDiasVac As Integer
                    Dim IntDiasAct As Integer
                    Dim IntDiasAnt1 As Integer
                    IntDiasVac = Pintdiasvacaciones
                    'IntDiasAct = TxtDiasUltAno.EditValue
                    IntDiasAct = PIntDiasAno

                    If IntDiasAct > IntDiasVac Then
                        IntDiasAct = IntDiasVac
                    End If

                    IntDiasAnt1 = IntDiasVac - IntDiasAct
                    If IntDiasAnt1 < 0 Then
                        IntDiasAnt1 = 0

                    End If

                    StrValor = "TblempleadosContratos.intLiqVacaciones * " & (IntDiasAct / IntDiasVac) & vbCrLf
                    StrValorVac = "TblempleadosContratos.intLiqVacaciones * " & (IntDiasAnt1 / IntDiasVac) & vbCrLf
                Else
                    StrValor = "TblempleadosContratos.intLiqVacaciones" & vbCrLf
                End If

            Case 4
                StrValor = "TblempleadosContratos.intLiqPrima" & vbCrLf

            Case 5
                StrValor = "TblempleadosContratos.intLiqIndemnizacion" & vbCrLf

            Case 6
                StrValor = "TblempleadosContratos.intLiqCesantiasAnt" & vbCrLf

            Case 7
                StrValor = "TblempleadosContratos.intLiqIntCesantiasAnt" & vbCrLf


            Case Else


        End Select
        InsertarVac(Pstrempleado, StrConcepto, Documento, PValor, StrValor, PIntCargaVac)
        If PIntCargaVac = 1 Then
            InsertarVac(StrConceptoVac, StrConcepto, 0, PValor, StrValorVac, PIntCargaVac)
        End If
        Return True
    End Function
    Private Function InsertarVac(ByVal PstrEmpleado As String, ByVal PConcepto As String, ByVal PDocumento As String, ByVal PValor As Integer, ByVal PstrValor As String, ByVal PintCargarVac As Integer) As Boolean
        Dim Strsql As String

        Strsql = "SELECT " & vbCrLf
        Strsql += Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Strsql += ",TblEmpleados.StrIdEmpleado" & vbCrLf
        Strsql += ",TblEmpleados.IntContratoActual" & vbCrLf
        Strsql += ",'" & PConcepto & "'" & vbCrLf
        Strsql += "," & PDocumento & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += ",1" & vbCrLf
        Strsql += ",TblEmpleados.StrSucursal" & vbCrLf
        Strsql += ",TblEmpleados.StrCCosto" & vbCrLf
        Strsql += ",TblEmpleados.StrSubCCosto" & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += "," & PstrValor & vbCrLf
        Strsql += "," & PstrValor & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += ",4" & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += "FROM TblempleadosContratos" & vbCrLf
        Strsql += "INNER JOIN TblEmpleados on TblempleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado And TblempleadosContratos.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
        Strsql += "WHERE TblempleadosContratos.StrEmpleado = '" & PstrEmpleado & "'" & vbCrLf
        Strsql += "And " & PstrValor & " <> 0" & vbCrLf

        If Cl_FuncionesBD.TblNovedadesPInsertar(Strsql, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0) = "OK" Then
            Return True
        Else
            Return False
        End If

    End Function
End Class
