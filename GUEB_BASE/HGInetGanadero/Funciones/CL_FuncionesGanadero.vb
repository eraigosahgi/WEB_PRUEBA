Option Explicit On
'Imports FastReport
'Imports FastReport.Utils
Imports FworkHgi
Imports Microsoft.VisualBasic

''' <summary>
''' Funciones de Fast-Report
''' </summary>
''' <remarks></remarks>
Public Class CL_FuncionesGanadero
    Dim Vinconsistencias As Integer
    Dim VLogProceso As String = "C:\Log.txt"
    Dim MintDecimalesKCant As Byte = 2
    Dim MintDecimalesKVal As Byte = 4
    Dim MIntCantidadIni As Double
    Dim MIntVrUnitarioIni As Double
    Dim MIntVrTotalIni As Double
    Dim MIntCantidadF As Double
    Dim MIntCantidadE As Double
    Dim MIntCantidadS As Double
    Dim MIntCantidadT As Double
    Dim MintValorF As Double
    Dim MintValorTotalI As Double
    Dim IntTSaldoI As Double  ' 12
    Dim IntTEntradas As Double ' 13
    Dim IntTSalidas As Double ' 14
    Dim IntTSaldoF As Double  ' 15
    Dim Mintorden As Long



    Public Shared Sub ActualizaDatosAnimales()
        Try
            ActualizaEdad()
            ActualizaTipo()
            ActualizaProduccion()
            ActualizaUltimoParto()
            ActualizaUltimoServicio()
            ActualizaLote()


        Catch ex As Exception

        End Try

    End Sub
    Public Shared Sub ActualizaEdad()
        Dim Strsql As String
        Strsql = "UPDATE TblAnimales " & vbCrLf
        'Strsql += Strsql & "Set TblAnimales.edad = " & Math.Round(DateDiff("d", FechaNacimiento, Date.Today) / 30, 2) & vbCrLf
        'Strsql += "Set TblAnimales.edad = " & Math.Round(DateDiff("m", "FechaNacimiento", Date.Today) / 30, 2) & vbCrLf
        Strsql += "Set TblAnimales.edad = DateDiff(m,TblAnimales.FechaNacimiento,'" & Date.Today & "')" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

    End Sub

    Public Shared Sub ActualizaTipo()
        Dim TipoVacas As String = "01"
        Dim TipoNovillasVientre As String = "02"
        Dim TipoHembrasLevante As String = "03"
        Dim TipoCriasHembra As String = "04"




        Dim TipoToros As String = "11"
        Dim TipoMachosCeba As String = "12"
        Dim TipoMachosLevante As String = "13"
        Dim TipoCriasMacho As String = "14"
        Dim EdadCrias As Integer = 6
        Dim EdadLevante As Integer = 20



        Dim Strsql As String


        Strsql = "UPDATE TblAnimales " & vbCrLf
        Strsql += "Set TipoAnimal = '" & TipoCriasHembra & "'" & vbCrLf
        Strsql += "Where Sexo = 2" & vbCrLf
        Strsql += "And edad <= " & EdadCrias & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Strsql = "UPDATE TblAnimales " & vbCrLf
        Strsql += "Set TipoAnimal = '" & TipoHembrasLevante & "'" & vbCrLf
        Strsql += "Where Sexo = 2" & vbCrLf
        Strsql += "And (edad >= " & EdadCrias & " and edad < " & EdadLevante & ")" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Strsql = "UPDATE TblAnimales " & vbCrLf
        Strsql += "Set TipoAnimal = '" & TipoNovillasVientre & "'" & vbCrLf
        Strsql += "Where Sexo = 2"
        Strsql += "And edad >= " & EdadLevante & vbCrLf
        Strsql += "And TipoAnimal <> '" & TipoVacas & "'" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Strsql = "UPDATE TblAnimales " & vbCrLf
        Strsql += "Set TipoAnimal = '" & TipoVacas & "'" & vbCrLf
        Strsql += "Where Sexo = 2" & vbCrLf
        Strsql += "And IdAnimal In (Select  Animal" & vbCrLf
        Strsql += "From TblPartos" & vbCrLf
        Strsql += "where fechaparto Is Not null " & vbCrLf
        Strsql += "Group by Animal)" & vbCrLf

        'Strsql += "And IdAnimal In (Select  Madre From TblAnimales Group by madre)"
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)



        Strsql = "UPDATE TblAnimales " & vbCrLf
        Strsql += "Set TipoAnimal = '" & TipoCriasMacho & "'" & vbCrLf
        Strsql += "Where Sexo = 1"
        Strsql += "And edad <= " & EdadCrias & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Strsql = "UPDATE TblAnimales " & vbCrLf
        Strsql += "Set TipoAnimal = '" & TipoMachosLevante & "'" & vbCrLf
        Strsql += "Where Sexo = 1" & vbCrLf
        Strsql += "And (edad > " & EdadCrias & " and edad <= " & EdadLevante & ")" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Strsql = "UPDATE TblAnimales " & vbCrLf
        Strsql += "Set TipoAnimal = '" & TipoMachosCeba & "'" & vbCrLf
        Strsql += "Where Sexo = 1" & vbCrLf
        Strsql += "And edad > " & EdadLevante & vbCrLf
        Strsql += "And TipoAnimal <> '" & TipoToros & "'" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)
    End Sub
    Public Shared Sub ActualizaLote()
        Dim LoteNinguno As String = "0"
        Dim LoteProduccion As String = "01"
        Dim LoteSecas As String = "02"
        Dim EdadCrias As Integer = 6
        Dim EdadLevante As Integer = 18



        Dim Strsql As String


        Strsql = "UPDATE TblAnimales " & vbCrLf
        Strsql += "Set StrLote = '" & LoteNinguno & "'" & vbCrLf
        Strsql += "Where Sexo = 2" & vbCrLf
        Strsql += "And StrLote <= '" & LoteSecas & "'" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Strsql = "UPDATE TblAnimales " & vbCrLf
        Strsql += "Set StrLote = '" & LoteSecas & "'" & vbCrLf
        Strsql += "Where Sexo = 2" & vbCrLf
        Strsql += "And StrLote <= '" & LoteSecas & "'" & vbCrLf
        Strsql += "And IdAnimal In (Select  Animal" & vbCrLf
        Strsql += "From TblPartos" & vbCrLf
        Strsql += "where fechaparto Is Not null " & vbCrLf
        Strsql += "Group by Animal)" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)


        Strsql = "UPDATE TblAnimales " & vbCrLf
        Strsql += "Set StrLote = '" & LoteProduccion & "'" & vbCrLf
        Strsql += "Where Sexo = 2" & vbCrLf
        Strsql += "And StrLote <= '" & LoteSecas & "'" & vbCrLf
        Strsql += "And IdAnimal In (Select  Animal" & vbCrLf
        Strsql += "From TblPartos" & vbCrLf
        Strsql += "where fechaparto Is Not null " & vbCrLf
        Strsql += "And fechaSecado Is null " & vbCrLf
        Strsql += "Group by Animal)" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)
    End Sub
    Public Shared Sub ActualizaActividad(PFechaInicial As Date, PFechaFinal As Date)
        Cl_FuncionesBD.QryDatosFijos("GanActividades", False)

        Dim Strsql As String
        Dim UActividad As Byte = 0
        Dim SActividad As Byte = 0
        Dim ActNinguna As Byte = 0

        Dim ActServicio As Byte = 1
        Dim ActParto As Byte = 2
        Dim ActPrimerCelo As Byte = 3
        Dim ActRepCelo As Byte = 4
        Dim ActPalpacion As Byte = 5
        Dim ActSincronizacion As Byte = 6
        Dim ActSecado1 As Byte = 7
        Dim ActPreParto As Byte = 8
        Dim ActSinClas As Byte = 9



        Dim Cmd As Cl_EjecutarSQL
        Dim Lector As DataTable
        Dim PAnimal As String

        Dim FUP As Date
        Dim FUS As Date
        Dim FUA As Date
        Dim FSA As Date
        Dim FPP As Date
        Dim FSEC As Date
        Dim FControl As Date
        'PFechaInicial = Date.Now
        'PFechaInicial = "2019-08-30"
        FControl = PFechaInicial
        Dim DW As Integer
        Dim DUA As Integer
        Dim DSA As Integer
        Dim Parida As Boolean
        Dim Servida As Boolean
        Dim Prenada As Boolean

        Strsql = "Select IdAnimal as Animal" & vbCrLf
        Strsql += ",FechaUltimoParto As FUP" & vbCrLf
        Strsql += ",FechaUltimosERVICIO As FUS" & vbCrLf
        Strsql += ",FechaParir As FPP" & vbCrLf
        Strsql += "from TblAnimales" & vbCrLf
        Strsql += "Where Sexo = 2" & vbCrLf
        Strsql += "And Estado = 1" & vbCrLf




        Cmd = New Cl_EjecutarSQL(1)
        Lector = New DataTable
        Lector = Cmd.SelectSql(Strsql)

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            Try


                PAnimal = Lector.Rows(J)("Animal")
                If PAnimal = "065" Then
                    UActividad = UActividad
                End If
                UActividad = 0
                SActividad = 0
                FUA = Nothing
                FUP = Nothing
                FUS = Nothing
                FPP = Nothing
                FSEC = Nothing

                Parida = False
                Servida = False
                Prenada = False

                Try
                    FUP = Lector.Rows(J)("FUP")
                    Parida = True
                Catch ex As Exception
                    FUP = Nothing
                End Try
                Try
                    FUS = Lector.Rows(J)("FUS")
                    Servida = True
                Catch ex As Exception
                    FUS = Nothing
                End Try

                Try
                    FPP = Lector.Rows(J)("FPP")
                    Prenada = True
                Catch ex As Exception
                    FPP = Nothing
                End Try



                Dim I As Integer
                Dim Pr1 As Integer
                SActividad = ActNinguna
                'SActividad = ActSinClas
                If Parida = False And Servida = False Then
                    SActividad = ActNinguna
                End If
                FSA = Date.Now

                Pr1 = 0
                If FUS > FUP Then
                    UActividad = ActServicio
                    FUA = FUS
                    If Prenada Then
                        If Pr1 = 0 Then
                            FControl = Cl_FuncionesFecha.SumaFecha(FUS, DateInterval.Day, (Cl_VariablesGlobalesGanadero.GintDiasGestacion - Cl_VariablesGlobalesGanadero.GintDiasCiclo))
                            If FControl >= PFechaInicial And FControl <= PFechaFinal Then
                                SActividad = ActPreParto
                                FSA = FControl
                            End If
                        End If

                        If Pr1 = 0 Then
                            FControl = Cl_FuncionesFecha.SumaFecha(FUS, DateInterval.Day, Cl_VariablesGlobalesGanadero.GintDiasSecado)
                            If FControl >= PFechaInicial And FControl <= PFechaFinal Then
                                SActividad = ActSecado1
                                FSA = FControl
                            End If
                        End If

                    Else
                        For I = 1 To 3
                            FControl = Cl_FuncionesFecha.SumaFecha(FUS, DateInterval.Day, Cl_VariablesGlobalesGanadero.GintDiasCiclo * I)
                            If FControl >= PFechaInicial And FControl <= PFechaFinal Then
                                SActividad = ActRepCelo
                                FSA = FControl
                                Pr1 = 1
                            End If
                        Next
                        If Pr1 = 0 Then
                            SActividad = ActPalpacion
                            FSA = PFechaInicial
                        End If
                    End If
                End If
                If FUP > FUS Then
                    UActividad = ActServicio
                    FUA = FUP

                    FControl = Cl_FuncionesFecha.SumaFecha(FUP, DateInterval.Day, Cl_VariablesGlobalesGanadero.GintDiasPrimerServicioPostParto)
                    If FControl >= PFechaInicial And FControl <= PFechaFinal Then
                        SActividad = ActPrimerCelo
                        FSA = FControl
                    End If

                    FControl = Cl_FuncionesFecha.SumaFecha(FUP, DateInterval.Day, Cl_VariablesGlobalesGanadero.GintDiasPrimerServicioPostParto * 2)
                    If FControl >= PFechaInicial And FControl <= PFechaFinal Then
                        SActividad = ActPrimerCelo
                        FSA = FControl
                    End If

                    FControl = PFechaInicial
                    DW = Cl_FuncionesFecha.DiasEntreFechas(FUP, FControl, 0)
                    Select Case DW

                        Case > Cl_VariablesGlobalesGanadero.GintDiasPrimerServicioPostParto * 2
                            SActividad = ActSincronizacion
                            FSA = FControl
                        Case > Cl_VariablesGlobalesGanadero.GintDiasPrimerServicioPostParto
                            SActividad = ActPrimerCelo
                            FSA = FControl
                    End Select

                    'SActividad = ActNinguna
                    'FSA = FControl


                End If





                FControl = PFechaInicial
                DUA = Cl_FuncionesFecha.DiasEntreFechas(FUA, FControl, 0)
                DSA = Cl_FuncionesFecha.DiasEntreFechas(FSA, FControl, 0)
                Strsql = "UPDATE TblAnimales " & vbCrLf
                Strsql += "Set UActividad = " & UActividad & vbCrLf
                Strsql += ",SActividad = " & SActividad & vbCrLf
                Strsql += ",FechaUActividad = '" & FUA & "'" & vbCrLf
                Strsql += ",FechaSActividad = '" & FSA & "'" & vbCrLf
                Strsql += ",DiasUActividad = " & DUA & vbCrLf
                Strsql += ",DiasSActividad = " & DSA & vbCrLf
                Strsql += "Where IdAnimal  = '" & PAnimal & "'" & vbCrLf
                Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Catch ex As Exception

            End Try

        Next J






    End Sub
    Public Shared Sub ActualizaProduccion()
        Dim Strsql As String
        Strsql = "UPDATE TblProduccion " & vbCrLf
        Strsql += "Set TblProduccion.Parto = [TblPartos].[Parto]" & vbCrLf
        Strsql += ",TblProduccion.DiaLactancia = tblproduccion.Fecha - TblPartos.FechaParto" & vbCrLf
        Strsql += "From TblPartos INNER JOIN TblProduccion On TblPartos.Animal = TblProduccion.Animal" & vbCrLf
        Strsql += "WHERE TblProduccion.Fecha >= TblPartos.FechaParto" & vbCrLf
        Strsql += "And TblPartos.FechaSecado Is null" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Strsql = "UPDATE TblProduccion "
        Strsql += "Set TblProduccion.Parto = [TblPartos].[Parto]" & vbCrLf
        Strsql += ",TblProduccion.DiaLactancia = tblproduccion.Fecha - TblPartos.FechaParto" & vbCrLf
        Strsql += "From TblPartos INNER JOIN TblProduccion On TblPartos.Animal = TblProduccion.Animal" & vbCrLf
        Strsql += "WHERE TblProduccion.Fecha >= TblPartos.FechaParto" & vbCrLf
        Strsql += "And TblProduccion.Fecha <= TblPartos.FechaSecado " & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

    End Sub
    Public Shared Sub ActualizaUltimoParto()
        Dim Cmd As Cl_EjecutarSQL
        Dim Lector As DataTable
        Dim Strsql As String
        Dim PAnimal As String
        Dim Pfecha As Date
        Strsql = "Select Animal" & vbCrLf
        Strsql += ",Max(Parto) As Parto" & vbCrLf
        Strsql += ",Max(FechaParto) As Fecha " & vbCrLf
        Strsql += "from TblPartos" & vbCrLf
        Strsql += "where(FechaParto Is Not null)" & vbCrLf
        Strsql += "group by Animal" & vbCrLf


        

        Cmd = New Cl_EjecutarSQL(1)
        Lector = New DataTable
        Lector = Cmd.SelectSql(Strsql)

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            Try


                PAnimal = Lector.Rows(J)("Animal")
                Pfecha = Lector.Rows(J)("Fecha")

                Strsql = "Update TblAnimales"
                Strsql = Strsql & " Set FechaUltimoParto = '" & Pfecha & "'"
                Strsql = Strsql & ",DiasUltimoParto = " & Math.Round(DateDiff("d", Pfecha, Date.Today), 0)
                Strsql = Strsql & " Where IdAnimal = '" & PAnimal & "'"
                Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Catch ex As Exception

            End Try

        Next J


    End Sub
    Public Shared Sub ActualizaUltimoServicio()
        Dim Cmd As Cl_EjecutarSQL
        Dim Lector As DataTable
        Dim Strsql As String
        Dim PAnimal As String
        Dim PResultado As Byte
        Dim PDias As Integer
        'Dim Pfecha As Date


        Dim Pfecha As Nullable(Of Date)
        Dim PfechaPP As Nullable(Of Date)
        Strsql = "select Animal,Max(Parto) as Parto,Max(Servicio) as Servicio,Max(FechaServicio) as Fecha " & vbCrLf
        Strsql += "From TblServicios" & vbCrLf
        Strsql += "Group by Animal" & vbCrLf


        Strsql = "select tblservicios.Animal" & vbCrLf
        Strsql += ",TblServicios.FechaServicio as Fecha" & vbCrLf
        Strsql += ",TblServicios.Resultado as Resultado" & vbCrLf
        Strsql += "From TblServicios" & vbCrLf
        Strsql += "inner join (Select Animal, Max(Parto) as Parto From TblServicios Group By Animal) as Partos" & vbCrLf
        Strsql += "on TblServicios.Animal = Partos.Animal And TblServicios.parto = Partos.parto" & vbCrLf
        Strsql += "inner join (Select Animal, Parto,Max(Servicio) as Servicio From TblServicios Group By Animal,Parto) as Servicios" & vbCrLf
        Strsql += "on TblServicios.Animal = servicios.Animal And TblServicios.parto = Servicios.parto and TblServicios.Servicio = Servicios.Servicio" & vbCrLf
        Strsql += "order by TblServicios.animal,tblservicios.parto,TblServicios.Servicio" & vbCrLf


        Cmd = New Cl_EjecutarSQL(1)
        Lector = New DataTable
        Lector = Cmd.SelectSql(Strsql)

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            Try
                PAnimal = Lector.Rows(J)("Animal")
                If PAnimal = "151" Then
                    PAnimal = PAnimal
                End If
                Try
                    Pfecha = Lector.Rows(J)("Fecha")
                Catch ex As Exception

                End Try
                If GetAnimalCampoDate(PAnimal, "FechaUltimoParto") < Pfecha Then
                    PDias = Math.Round(DateDiff("d", Pfecha, Date.Today), 0)
                    PResultado = Lector.Rows(J)("Resultado")
                    If PResultado = 0 Then
                        PfechaPP = Nothing
                    Else
                        PfechaPP = Cl_FuncionesFecha.SumaFecha(Pfecha, DateInterval.Day, Cl_VariablesGlobalesGanadero.GintDiasGestacion)
                    End If
                Else
                    Pfecha = Nothing
                    PfechaPP = Nothing
                    PDias = 0

                End If
                




                Strsql = "Update TblAnimales" & vbCrLf
                Strsql += "Set DiasUltimoServicio = " & PDias & vbCrLf
                'Strsql += ",FechaUltimoServicio = '" & Pfecha & "'" & vbCrLf
                If Pfecha Is Nothing Then
                    Strsql += ",FechaUltimoServicio = null" & vbCrLf
                Else
                    Strsql += ",FechaUltimoServicio = '" & Pfecha & "'" & vbCrLf
                End If

                If PfechaPP Is Nothing Then
                    Strsql += ",FechaParir = null" & vbCrLf
                Else
                    Strsql += ",FechaParir = '" & PfechaPP & "'" & vbCrLf
                End If

                Strsql += "Where IdAnimal = '" & PAnimal & "'" & vbCrLf
                Try
                    Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)
                Catch ex As Exception

                End Try
            Catch ex As Exception

            End Try


        Next J


    End Sub
    Public Shared Function GetAnimalCampoDate(PAnimal As String, PCampo As String) As Date

        Dim Strsql As String
        Strsql = "SELECT " & PCampo & " "
        Strsql += "FROM TblAnimales "
        Strsql += "where IdAnimal = '" & PAnimal & "'"
        Try
            Return Cl_VariablesGlobales.RetornaSql(Strsql)
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
End Class
