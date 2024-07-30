'Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs

Public Class FrmPVacaciones
    Inherits DevExpress.XtraEditors.XtraForm
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim FuncionesBD As New Cl_FuncionesBD(Me)
    Dim CmdVacacionesCau As Cl_EjecutarSQL
    Dim CmdVacacionesDis As Cl_EjecutarSQL
    Dim GstrConceptoVacaciones As String
    Dim GstrConceptoVacacionesCom As String
    Dim GstrConceptoVacacionesAnt As String
    Dim GstrConceptoPrivac As String
    Dim GIntCargaVac As Integer
    Dim Contrato As Byte
    Dim Periodo As Integer
    Dim Secuencia As Integer
    Dim SalarioMinimo As Double
    Dim ValorPv As Double
    Dim PbytCuentaDia31 As Byte
    Dim PbytPagaDia31A As Byte
    Dim DatFechaCompI As Date
    Dim DatFechaCompF As Date
    Dim DatFechaCauI As Date
    Dim DatFechaCauF As Date
    Dim DatFechaInicial As Date
    Dim DatFechaFinal As Date
    Dim DatFechaIPeriodo As Date
    Dim DatFechaFPeriodo As Date
    Dim AnoActual As Integer
    Dim PeriodoActual As Integer
    Dim IntVacAnticipadas As Byte
    Dim Regresadomingo As Integer
    Public SabadosFestivos As Boolean = False
    Public Sub New()
        InitializeComponent()
    End Sub


    Private Sub FrmMControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        'DatFechaAF.EditValue = Year(Date.Now) & "-" & Month(Date.Now) & "-01"
        DatFechaAF.EditValue = Cl_VariablesGlobales.AgnoActual & "-" & Cl_VariablesGlobales.MesActual & "-01"
        'DatFechaAI.EditValue = Cl_FuncionesFecha.SumaFecha(DatFechaAF.DateTime.Date, DateInterval.Year, -1)
        DatFechaAF.EditValue = Cl_FuncionesFecha.SumaFecha(DatFechaAF.DateTime.Date, DateInterval.Day, -1)
        PbytCuentaDia31 = Cl_FuncionesBD.GetEmpresaCampoByte("IntCuentaDia31Vac")
        PbytPagaDia31A = Cl_FuncionesBD.GetEmpresaCampoByte("IntPagaDia31Vac")
        CmdCargarValor.Visible = Cl_FuncionesBD.GetEmpresaCampoByte("IntVacOtroPeriodo")
        IntVacAnticipadas = Cl_FuncionesBD.GetEmpresaCampoByte("intVacAnticipadas")




    End Sub






    Private Sub CmdLiquidar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdLiquidar.Click
        If Liquidar() Then
            '    LeerDatos()
        End If



    End Sub

    Private Sub CmdCargar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCargar.Click
        If Cargar(IntVacAnticipadas, 1) = True Then
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
        End If
    End Sub
    ''' <summary>
    ''' Carga las vacaciones como novedades del periodo
    ''' </summary>
    ''' <param name="PAnticipadas">Anticipadas</param>
    ''' <param name="Opcion">1=Cargar en Nómina;2=Cargar Vaciones</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function Cargar(ByVal PAnticipadas As Byte, ByVal Opcion As Integer) As Boolean
        Cargar = False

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

        With DgrVacacionesCau1.GridView1
            Periodo = .GetRowCellValue(.FocusedRowHandle, "Periodo")

        End With
        With DgrVacacionesDis.GridView1
            Secuencia = .GetRowCellValue(.FocusedRowHandle, "Id")

        End With

        If Opcion = 1 Then
            If Cl_FuncionesBD.ValidaFechaPeriodo(Me, DatInicio.EditValue, False) = False Then
                Cl_FuncionesForms.MensajeCritico("Fecha de inicio de Vacaciones no Pertenece al Periodo Actual")
                Return False
            End If

            ''se captura la fecha inicial y final de las vacaciones para el periodo 1
            DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual, DatInicio.EditValue, DatFinal.EditValue, 0)
            DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual, DatFechaInicial, DatFinal.EditValue, 1)


            If CargarVacDis(AnoActual, Cl_VariablesGlobales.PeriodoActual, 1, PAnticipadas, DatFechaInicial, DatFechaFinal) = True Then
                Select Case Cl_VariablesGlobales.PeriodoActual
                    ''Valida si el periodo 2 de vacaciones es del siguiente año
                    Case Cl_VariablesGlobales.PeriodosAno1
                        ''se captura la fecha inicial y final de las vacaciones para el periodo 2
                        DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual + 1, 1, DatInicio.EditValue, DatFinal.EditValue, 0)
                        DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual + 1, 1, DatFechaInicial, DatFinal.EditValue, 1)

                        If CargarVacDis(Cl_VariablesGlobales.AgnoActual + 1, 1, 2, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                            ''se captura la fecha inicial y final de las vacaciones para el periodo 3
                            DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual + 1, 2, DatInicio.EditValue, DatFinal.EditValue, 0)
                            DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual + 1, 2, DatFechaInicial, DatFinal.EditValue, 1)
                            If CargarVacDis(Cl_VariablesGlobales.AgnoActual + 1, 2, 3, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                            End If
                        End If
                        ''Valida si el periodo 2 de vacaciones es el penultimo periodo del año
                    Case Cl_VariablesGlobales.PeriodosAno1 - 1
                        ''se captura la fecha inicial y final de las vacaciones para el periodo 2
                        DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 1, DatInicio.EditValue, DatFinal.EditValue, 0)
                        DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 1, DatFechaInicial, DatFinal.EditValue, 1)
                        If CargarVacDis(AnoActual, Cl_VariablesGlobales.PeriodoActual + 1, 2, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                            ''se captura la fecha inicial y final de las vacaciones para el periodo 3 cuando pasa de año
                            DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual + 1, 1, DatInicio.EditValue, DatFinal.EditValue, 0)
                            DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual + 1, 1, DatFechaInicial, DatFinal.EditValue, 1)
                            If CargarVacDis(AnoActual + 1, 1, 3, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                            End If
                        End If


                    Case Else

                        DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 1, DatInicio.EditValue, DatFinal.EditValue, 0)
                        DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 1, DatFechaInicial, DatFinal.EditValue, 1)

                        If CargarVacDis(Cl_VariablesGlobales.AgnoActual, PeriodoActual + 1,2, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                            'PeriodoActual = PeriodoActual + 1
                            DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 2, DatInicio.EditValue, DatFinal.EditValue, 0)
                            DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 2, DatFechaInicial, DatFinal.EditValue, 1)
                            If CargarVacDis(AnoActual, PeriodoActual + 2, 3, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                            End If
                            Cargar = True
                        End If

                End Select

            End If
        Else
            'Concepto con el que se paga las vacaciones.
            GstrConceptoVacaciones = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoVacaAnticipada")
            Cl_FuncionesFecha.AumentaPeriodo(AnoActual, PeriodoActual)

            ''se captura la fecha inicial y final de las vacaciones para el periodo 1
            DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual, DatInicio.EditValue, DatFinal.EditValue, 0)
            DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual, DatFechaInicial, DatFinal.EditValue, 1)

            If CargarVacDis(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 0, PAnticipadas, DatFechaInicial, DatFechaFinal) = True Then
                'Concepto con el que se distribuye los valores en los otros periodos
                GstrConceptoVacaciones = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoVacaciones")
                PeriodoActual = Cl_VariablesGlobales.PeriodoActual
                Select Case Cl_VariablesGlobales.PeriodoActual
                    ''Valida si el periodo 2 de vacaciones es del siguiente año
                    Case Cl_VariablesGlobales.PeriodosAno1
                        ''se captura la fecha inicial y final de las vacaciones para el periodo 2
                        DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(Cl_VariablesGlobales.AgnoActual + 1, 1, DatInicio.EditValue, DatFinal.EditValue, 0)
                        DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(Cl_VariablesGlobales.AgnoActual + 1, 1, DatFechaInicial, DatFinal.EditValue, 1)

                        If CargarVacDis(Cl_VariablesGlobales.AgnoActual + 1, 1, 1, PAnticipadas, DatFechaInicial, DatFechaFinal, 2) Then
                            ''se captura la fecha inicial y final de las vacaciones para el periodo 3
                            DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(Cl_VariablesGlobales.AgnoActual + 1, 2, DatInicio.EditValue, DatFinal.EditValue, 0)
                            DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(Cl_VariablesGlobales.AgnoActual + 1, 2, DatFechaInicial, DatFinal.EditValue, 1)
                            If CargarVacDis(Cl_VariablesGlobales.AgnoActual + 1, 2, 2, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                                DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(Cl_VariablesGlobales.AgnoActual + 1, 3, DatInicio.EditValue, DatFinal.EditValue, 0)
                                DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(Cl_VariablesGlobales.AgnoActual + 1, 3, DatFechaInicial, DatFinal.EditValue, 1)
                                If CargarVacDis(Cl_VariablesGlobales.AgnoActual + 1, 3, 3, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                                End If
                            End If
                        End If
                        ''Valida si el periodo 2 de vacaciones es el penultimo periodo del año
                    Case Cl_VariablesGlobales.PeriodosAno1 - 1
                        ''se captura la fecha inicial y final de las vacaciones para el periodo 2
                        DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 1, DatInicio.EditValue, DatFinal.EditValue, 0)
                        DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 1, DatFechaInicial, DatFinal.EditValue, 1)
                        If CargarVacDis(AnoActual, Cl_VariablesGlobales.PeriodoActual + 1, 1, PAnticipadas, DatFechaInicial, DatFechaFinal, 2) Then
                            ''se captura la fecha inicial y final de las vacaciones para el periodo 3 cuando pasa de año
                            DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual + 1, 1, DatInicio.EditValue, DatFinal.EditValue, 0)
                            DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual + 1, 1, DatFechaInicial, DatFinal.EditValue, 1)
                            If CargarVacDis(AnoActual + 1, 1, 2, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                                DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual + 1, 1, DatInicio.EditValue, DatFinal.EditValue, 0)
                                DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual + 1, 1, DatFechaInicial, DatFinal.EditValue, 1)
                                If CargarVacDis(AnoActual + 1, 2, 3, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                                End If
                            End If

                        End If


                    Case Else

                        DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 1, DatInicio.EditValue, DatFinal.EditValue, 0)
                        DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 1, DatFechaInicial, DatFinal.EditValue, 1)

                        If DatInicio.EditValue < Cl_FuncionesBD.GetCalendarioNomCampoDate(AnoActual, PeriodoActual + 1, "DatFechaInicial") Or DatInicio.EditValue > Cl_FuncionesBD.GetCalendarioNomCampoDate(AnoActual, PeriodoActual + 1, "DatFechaFinal") Then
                            Cl_FuncionesForms.MensajeCritico("No se realizará la distribución de las vacaciones, debido a que la fecha de liquidación no se encuentra en el siguiente periodo.")
                            Return False
                        End If

                        If CargarVacDis(Cl_VariablesGlobales.AgnoActual, PeriodoActual + 1, 1, PAnticipadas, DatFechaInicial, DatFechaFinal, 2) Then
                            'PeriodoActual = PeriodoActual + 1
                            DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 2, DatInicio.EditValue, DatFinal.EditValue, 0)
                            DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 2, DatFechaInicial, DatFinal.EditValue, 1)
                            If CargarVacDis(AnoActual, PeriodoActual + 2, 2, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                                DatFechaInicial = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 2, DatInicio.EditValue, DatFinal.EditValue, 0)
                                DatFechaFinal = Ctrl_GeneralNomina.GetFechaVacaciones(AnoActual, PeriodoActual + 2, DatFechaInicial, DatFinal.EditValue, 1)
                                If CargarVacDis(AnoActual, PeriodoActual + 3, 3, PAnticipadas, DatFechaInicial, DatFechaFinal) Then
                                End If
                            End If
                            Cargar = True
                        End If

                End Select

            End If
        End If

        PAnticipadas = 1

        CargarVacCom(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)


        'If CargarVacCom(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 1) = True Then
        'End If


        If CargarPriVac(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, PAnticipadas) = True Then
        End If
        Cargar = True

        EliminarVaccionesenCero()

    End Function

    Private Function CargarPriVac(ByVal PAno As Integer, ByVal PPeriodo As Integer, PAnticipadas As Byte) As Boolean
        Dim Strsql As String
        If Cl_FuncionesBD.ValidaCalendario(Me, PAno, PPeriodo, True) = False Then
            Return False
        End If
        Strsql = "delete from tblNovedadesP" & vbCrLf
        Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntAno = " & PAno & vbCrLf
        Strsql += "And IntPeriodo = " & PPeriodo & vbCrLf
        Strsql += "And StrEmpleado = '" & TblEmpleado.TxtClave.Text & "'" & vbCrLf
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
        Strsql += "WHERE TblVacacionesDet.StrEmpleado = '" & TblEmpleado.TxtClave.Text & "'" & vbCrLf
        Strsql += "AND TblVacacionesDet.IntPeriodo= " & Periodo & vbCrLf
        Strsql += "AND TblVacacionesDet.IntSecuencia= " & Secuencia & vbCrLf
        Strsql += "AND TblEmpleados.IntEmpresaE= " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        If Cl_FuncionesBD.TblNovedadesPInsertar(Strsql, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0) = "OK" Then
            CargarPriVac = True
        End If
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
    Private Function CargarVacDis(ByVal PAno As Integer, ByVal PPeriodo As Integer, ByVal PValor As Byte, PAnticipadas1 As Byte, ByVal PFechaInicial As Date, ByVal PFechaFinal As Date, Optional ByVal Opcion As Integer = 1) As Boolean
        Dim Strsql As String
        Dim insertar As Boolean = False
        Dim valorP As Integer = 0
        Dim Horas As Decimal = 0

        If Cl_FuncionesBD.ValidaCalendario(Me, PAno, PPeriodo, True) = False Then
            Return False
        End If
        '407405 con la funcion Cl_FuncionesBD.GetVacacionesDetCampoInteger
        'Valida si tiene el parametro de Vacaciones Aticipadas Activa y valida si en los perirodos tienen valores
        'para crear la novedad de lo contrario si el no tiene valor no crea la novedad.
        If PAnticipadas1 = 1 Then
            Select Case PValor
                Case 0, 1
                    valorP = Cl_FuncionesBD.GetVacacionesDetCampoInteger(TblEmpleado.TxtClave.Text, Periodo, "intValorP1", Secuencia)
                Case 2
                    valorP = Cl_FuncionesBD.GetVacacionesDetCampoInteger(TblEmpleado.TxtClave.Text, Periodo, "intValorP2", Secuencia)
                Case 3
                    valorP = Cl_FuncionesBD.GetVacacionesDetCampoInteger(TblEmpleado.TxtClave.Text, Periodo, "intValorP3", Secuencia)
            End Select

            If valorP > 0 Then
                insertar = True
            Else
                insertar = False
            End If

            If GIntCargaVac = 1 And Cl_FuncionesFecha.DiasEntreFechas(PFechaInicial, PFechaFinal, 0) >= 0 Then
                insertar = True
            End If

        Else
            insertar = True
        End If

        Strsql = "delete from tblNovedadesP" & vbCrLf
        Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntAno = " & PAno & vbCrLf
        Strsql += "And IntPeriodo = " & PPeriodo & vbCrLf
        Strsql += "And StrEmpleado = '" & TblEmpleado.TxtClave.Text & "'" & vbCrLf
        Strsql += "And StrConcepto= '" & GstrConceptoVacaciones & "'" & vbCrLf
        Strsql += "And IntDocumento = " & Periodo & Secuencia & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        If Cl_FuncionesFecha.Dia(PFechaFinal) = 31 Then
            Strsql = "Select (Round((TblVacacionesDet.intValorP" & PValor & " / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,5))-TblEmpleados.IntHorasDia" & vbCrLf
        Else
            Strsql = "Select (Round((TblVacacionesDet.intValorP" & PValor & " / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,5)) " & vbCrLf
        End If
        Strsql += "FROM TblVacacionesDet" & vbCrLf
        Strsql += "INNER JOIN TblEmpleados On TblVacacionesDet.StrEmpleado = TblEmpleados.StrIdEmpleado And TblVacacionesDet.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
        Strsql += "WHERE TblVacacionesDet.StrEmpleado = '" & TblEmpleado.TxtClave.Text & "'" & vbCrLf
        Strsql += "AND TblVacacionesDet.IntPeriodo= " & Periodo & vbCrLf
        Strsql += "AND TblVacacionesDet.IntSecuencia= " & Secuencia & vbCrLf
        'si no trae ningun valor no se realiza la consulta
        If PValor <> 0 Then
            Horas = Cl_VariablesGlobales.RetornaSql(Strsql)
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
                            Strsql += ",(Round((TblVacacionesDet.intValorP1 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,5))-TblEmpleados.IntHorasDia"
                            Strsql += ",(Round((TblVacacionesDet.intValorP1 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,5))-TblEmpleados.IntHorasDia"
                        Else
                            Strsql += ",Round((TblVacacionesDet.intValorP1 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,5)"
                            Strsql += ",Round((TblVacacionesDet.intValorP1 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,5)"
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
                        Strsql += ",(Round((TblVacacionesDet.intValorP2 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,5))-TblEmpleados.IntHorasDia"
                        Strsql += ",(Round((TblVacacionesDet.intValorP2 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,5))-TblEmpleados.IntHorasDia"
                    Else
                        Strsql += ",Round((TblVacacionesDet.intValorP2 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,5)"
                        Strsql += ",Round((TblVacacionesDet.intValorP2 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,5)"
                    End If

                    If PAnticipadas1 = 1 Then
                        Strsql += ",0" & vbCrLf
                    Else
                        Strsql += ",TblVacacionesDet.intValorP2" & vbCrLf
                    End If
                    Strsql += ",TblVacacionesDet.intValorP2" & vbCrLf

                Case 3
                    If Cl_FuncionesFecha.Dia(PFechaFinal) = 31 Then
                        Strsql += ",(Round((TblVacacionesDet.intValorP3 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,5))-TblEmpleados.IntHorasDia"
                        Strsql += ",(Round((TblVacacionesDet.intValorP3 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,5))-TblEmpleados.IntHorasDia"
                    Else
                        Strsql += ",Round((TblVacacionesDet.intValorP3 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,5)"
                        Strsql += ",Round((TblVacacionesDet.intValorP3 / (TblVacacionesDet.intbase / 30)) * TblEmpleados.IntHorasDia,5)"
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
            Strsql += "WHERE TblVacacionesDet.StrEmpleado = '" & TblEmpleado.TxtClave.Text & "'" & vbCrLf
            Strsql += "AND TblVacacionesDet.IntPeriodo= " & Periodo & vbCrLf
            Strsql += "AND TblVacacionesDet.IntSecuencia= " & Secuencia & vbCrLf
            If Cl_FuncionesBD.TblNovedadesPInsertar(Strsql, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0) = "OK" Then
                CargarVacDis = True
            End If

        End If
    End Function


    Private Function CargarVacCom(ByVal PAno As Integer, ByVal PPeriodo As Integer) As Boolean
        Dim Strsql As String
        Dim Concepto As String = ""
        If Cl_FuncionesBD.ValidaCalendario(Me, PAno, PPeriodo, True) = False Then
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
        Strsql += "And StrEmpleado = '" & TblEmpleado.TxtClave.Text & "'" & vbCrLf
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
        Strsql += "WHERE TblVacacionesDet.StrEmpleado = '" & TblEmpleado.TxtClave.Text & "'" & vbCrLf
        Strsql += "AND TblVacacionesDet.IntPeriodo= " & Periodo & vbCrLf
        Strsql += "AND TblVacacionesDet.IntSecuencia= " & Secuencia & vbCrLf

        If Cl_FuncionesBD.TblNovedadesPInsertar(Strsql, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0) = "OK" Then
            CargarVacCom = True
        End If
    End Function

    Private Function Liquidar() As Boolean
        If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, True) = False Then
            Return False
        End If
        If LiquidacionVacaciones() Then
            CmdVacacionesDis.GrabarGrid()
            'MostrarVacacionesDis()
            Return True
        Else
            Return False

        End If

    End Function

    Private Sub TblEmpleado_TeclaEnter(ByVal Sender As Object) Handles TblEmpleado.TeclaEnter
        Cl_FuncionesBD.CreaVacaciones(TblEmpleado.TxtClave.Text, Cl_FuncionesBD.GetEmpleadoContratoCampoDate(TblEmpleado.TxtClave.Text, Cl_FuncionesBD.GetEmpleadoCampoInteger(TblEmpleado.TxtClave.Text, "IntcontratoActual"), "datFecIngreso"), Cl_VariablesGlobalesNomina.GIntDiasCalendario)
        Ctrl_GeneralNomina.ActualizaVacaciones(TblEmpleado.TxtClave.EditValue)
        LeerDatos()

        'TxtDiasVac1.Text = Cl_FuncionesBD.GetRegimenLabCampoInteger(Cl_FuncionesBD.GetEmpleadoCampoByte(TblEmpleado.TxtClave.Text, "IntRegimen"), "IntDiasVacaciones")

    End Sub
    Private Sub LeerDatos()
        Try

            Cl_Funciones.IniciarBarrarProgreso(" ... Cargando Datos ... ", True, False)

            Contrato = Cl_FuncionesBD.GetEmpleadoCampoByte(TblEmpleado.TxtClave.Text, "IntContratoActual")
            SalarioMinimo = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntSalarioMinimo")


            Dim PbytMeses As Integer
            Dim PDatFechaI As Date
            Dim PDatFechaF As Date
            Dim Pbytdias As Integer

            PbytMeses = TxtMeses.EditValue
            Pbytdias = PbytMeses * 30
            PDatFechaF = DatFechaAF.DateTime
            PDatFechaI = PDatFechaF.AddDays(-Pbytdias)
            ''PDatFechaI = Cl_FuncionesFecha.Restames(PDatFechaF, PbytMeses)

            Ctrl_GeneralNomina.LeerAcumuladosLiquidacion(TblEmpleado, Contrato, False, 0, 1, PDatFechaI, PDatFechaF, True, 1)
            TxtBasico.Text = Cl_FuncionesBD.GetEmpleadoContratoCampoDouble(TblEmpleado.TxtClave.Text, Contrato, "IntSalarioActual")

            If Cl_FuncionesBD.GetEmpresaCampoByte("IntVacPromBasico") Then
                TxtPromedio.EditValue = TxtBasico.Text + Cl_FuncionesBD.GetAcumuladoCampoDouble(TblEmpleado.TxtClave.Text, Contrato, "IntValor3")
            Else
                TxtPromedio.EditValue = Cl_FuncionesBD.GetAcumuladoCampoDouble(TblEmpleado.TxtClave.Text, Contrato, "IntValor3")
            End If

            DatIngreso.EditValue = Cl_FuncionesBD.GetEmpleadoContratoCampoDate(TblEmpleado.TxtClave.Text, Contrato, "DatFecIngreso")
            If CDbl(TxtPromedio.EditValue) < SalarioMinimo Then
                Cl_Funciones.PararBarraProgreso()
                Cl_FuncionesForms.MensajeAdvertencia("Salario promedio inferior al salario minimo")

            End If
            MostrarVacacionesCau()
            DgrVacacionesDis.Left = DgrVacacionesCau1.Left + DgrVacacionesCau1.Width
            MostrarVacacionesDis()
            Cl_Funciones.PararBarraProgreso()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub MostrarVacacionesCau()

        CmdVacacionesCau = New Cl_EjecutarSQL(1)
        Dim Strsql As String
        Try
            Strsql = "select StrEmpleado as Empleado" & vbCrLf
            Strsql += ",IntContrato as Contrato" & vbCrLf
            Strsql += ",IntPeriodo as Periodo" & vbCrLf
            Strsql += ",DatFechaInicial as FInicial" & vbCrLf
            Strsql += ",DatFechaFinal as FFinal" & vbCrLf
            Strsql += ",IntDiasCausados as Cau" & vbCrLf
            Strsql += ",IntDiasLiquidados as Liq" & vbCrLf
            Strsql += ",IntDiasPendientes as Pen" & vbCrLf
            'Strsql += ",IntDiasDisfrutados as Disfrutados" & vbCrLf
            'Strsql += ",IntDiasLAborados as Compensados" & vbCrLf


            Strsql += "From TblVacaciones" & vbCrLf
            Strsql += "where StrEmpleado = '" & TblEmpleado.TxtClave.Text & "'" & vbCrLf
            Strsql += "And IntContrato = " & Cl_FuncionesBD.GetEmpleadoCampoInteger(TblEmpleado.TxtClave.Text, "IntContratoActual") & vbCrLf
            Strsql += "order by IntPeriodo desc" & vbCrLf
            With DgrVacacionesCau1

                .DataSource = Nothing
                .DataSource = CmdVacacionesCau.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
                CmdVacacionesCau.ds.Tables(0).Columns("Empleado").DefaultValue = TblEmpleado.TxtClave.Text
                CmdVacacionesCau.ds.Tables(0).Columns("Contrato").DefaultValue = Contrato

                .GridView1.Columns("Empleado").Visible = False
                .GridView1.Columns("Contrato").Visible = False


                DgrVacacionesCau1.Formatogrid(False)
                DgrVacacionesCau1.AltoAnchoGrid(333, 333, 10)
                'DgrVacacionesCau.GridView1.Columns("Cantidad").DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoCantidadPh

                .GridView1.Columns("Periodo").DisplayFormat.FormatString = ""
                .GridView1.Columns("Periodo").Width = 50
                .GridView1.Columns("Cau").Width = 30
                .GridView1.Columns("Liq").Width = 30
                .GridView1.Columns("Pen").Width = 30
                '.GridView1.Columns("Disfrutados").Width = 70
                '.GridView1.Columns("Compensados").Width = 70

            End With








        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try

    End Sub
    Private Sub MostrarVacacionesDis()
        Dim Empleado As String
        Dim Contrato As Integer
        Dim Periodo As Integer
        With DgrVacacionesCau1.GridView1
            Try
                Empleado = .GetRowCellValue(.FocusedRowHandle, "Empleado")
            Catch ex As Exception
                Empleado = ""
            End Try
            Try
                Contrato = .GetRowCellValue(.FocusedRowHandle, "Contrato")
            Catch ex As Exception
                Contrato = 0
            End Try
            Try
                Periodo = .GetRowCellValue(.FocusedRowHandle, "Periodo")
            Catch ex As Exception
                Contrato = 0
            End Try
            DatFechaCauI = .GetRowCellValue(.FocusedRowHandle, "FInicial")
            DatFechaCauF = .GetRowCellValue(.FocusedRowHandle, "FFinal")

        End With


        CmdVacacionesDis = New Cl_EjecutarSQL(1)
        Dim Strsql As String
        Try
            Strsql = "select StrEmpleado as Empleado" & vbCrLf
            Strsql += ",IntContrato as Contrato" & vbCrLf
            Strsql += ",IntPeriodo as Periodo" & vbCrLf
            Strsql += ",IntSecuencia as Id" & vbCrLf
            Strsql += ",DatFechaInicialD as FInicialD" & vbCrLf
            Strsql += ",DatFechaFinalD as FFinalD" & vbCrLf
            Strsql += ",DatFechaRegreso as FRegreso" & vbCrLf
            Strsql += ",IntDiasDisfrutados as Dis" & vbCrLf
            Strsql += ",IntDiasCompensados as Com" & vbCrLf
            Strsql += ",IntValor as Valor" & vbCrLf
            Strsql += ",IntValorAct as ValorAct" & vbCrLf
            Strsql += ",IntValorAnt as ValorAnt" & vbCrLf
            Strsql += ",IntValorDis as ValorDis" & vbCrLf
            Strsql += ",IntValorCom as ValorCom" & vbCrLf
            Strsql += ",IntValorPV as ValorPv" & vbCrLf
            Strsql += ",IntValorP1 as ValorPD1" & vbCrLf
            Strsql += ",IntValorP2 as ValorPD2" & vbCrLf
            Strsql += ",IntValorP3 as ValorPD3" & vbCrLf
            Strsql += ",IntValorPC1 as ValorPC1" & vbCrLf
            Strsql += ",IntValorPC2 as ValorPC2" & vbCrLf
            Strsql += ",IntValorPC3 as ValorPC3" & vbCrLf
            Strsql += ",IntBase as Base" & vbCrLf


            Strsql += "From TblVacacionesDet" & vbCrLf
            Strsql += "where StrEmpleado = '" & Empleado & "'" & vbCrLf
            Strsql += "And IntContrato = " & Contrato & vbCrLf
            Strsql += "And IntPeriodo = " & Periodo & vbCrLf
            Strsql += "order by IntSecuencia asc"
            DgrVacacionesDis.DataSource = Nothing
            DgrVacacionesDis.DataSource = CmdVacacionesDis.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
            CmdVacacionesDis.ds.Tables(0).Columns("Empleado").DefaultValue = Empleado
            CmdVacacionesDis.ds.Tables(0).Columns("Contrato").DefaultValue = Contrato
            CmdVacacionesDis.ds.Tables(0).Columns("Periodo").DefaultValue = Periodo

            DgrVacacionesDis.GridView1.Columns("Empleado").Visible = False
            DgrVacacionesDis.GridView1.Columns("Contrato").Visible = False
            DgrVacacionesDis.GridView1.Columns("Periodo").Visible = False


            DgrVacacionesDis.Formatogrid(False)
            DgrVacacionesDis.AltoAnchoGrid(635, 635, 10)
            'DgrVacacionesCau.GridView1.Columns("Cantidad").DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoCantidadPh
            With DgrVacacionesDis
                .GridView1.Columns("Id").Width = 20
                '.GridView1.Columns("Causados").Width = 60
                .GridView1.Columns("Dis").Width = 70
                .GridView1.Columns("Dis").DisplayFormat.FormatString = "n"
                .GridView1.Columns("Com").Width = 70
                .GridView1.Columns("Com").DisplayFormat.FormatString = "n"
                '.GridView1.Columns("ValorP1").Visible = False
                '.GridView1.Columns("ValorP2").Visible = False
                '.GridView1.Columns("ValorP3").Visible = False
                .PonerTotalGrid("Dis", 1)
                .PonerTotalGrid("Com", 1)

                .GridView1.MoveLast()
                .GridView1.FocusedColumn = .GridView1.Columns("Id")
                .Focus()
            End With

            MuestraDetalleVacacionesDis()





        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            '    Me.Close()
        End Try

    End Sub

    Private Function LiquidacionVacaciones() As Boolean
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

        Regimen = Cl_FuncionesBD.GetEmpleadoCampoString(TblEmpleado.TxtClave.EditValue, "IntRegimen")
        DiasPV = Cl_FuncionesBD.GetRegimenLabCampoByte(Regimen, "IntDiasPrimaVacaciones")
        PbytPagaDia31A = Cl_FuncionesBD.GetEmpresaCampoByte("IntPagaDia31Vac")



        Try

            If Cl_FuncionesBD.ValidaFechaPeriodo(Me, DatInicio.EditValue, False) = False Then
                Cl_FuncionesForms.MensajeCritico("Fecha de inicio de Vacaciones no Pertenece al Periodo Actual")
                Return False
            End If

            DiasDis = TxtDiasPDis1.EditValue

            DiasCom = TxtDiasPCom1.EditValue

            DatFechaCompI = Cl_FuncionesFecha.SumaFecha(DatFinal.EditValue, DateInterval.Day, 1)
            'DatFechaCompF = CalculaFecha(DatFechaCompI, DiasCom, 1, Cl_FuncionesBD.GetEmpresaCampoByte("IntFestivosVacComp"), 0, False)

            DatFechaCompF = Cl_FuncionesFecha.SumaFecha(DatFechaCompI, DateInterval.Day, DiasCom - 1)



            Dim Pano As Integer
            Dim PPeriodo As Integer
            Pano = Cl_VariablesGlobales.AgnoActual
            PPeriodo = Cl_VariablesGlobales.PeriodoActual

            DiasP1D = Ctrl_GeneralNomina.GetDiasVacacionesPeriodo(Pano, PPeriodo, DatInicio.EditValue, DatFinal.EditValue, Dia31Periodo1)


            DiasP1C = Ctrl_GeneralNomina.GetDiasVacacionesPeriodo(Pano, PPeriodo, DatFechaCompI, DatFechaCompF, 0)

            Cl_FuncionesFecha.AumentaPeriodo(Pano, PPeriodo)
            If Cl_FuncionesBD.ValidaCalendario(Me, Pano, PPeriodo, True) = False Then
                Return False
            End If
            DiasP2D = Ctrl_GeneralNomina.GetDiasVacacionesPeriodo(Pano, PPeriodo, DatInicio.EditValue, DatFinal.EditValue, Dia31Periodo2)

            'si no hay dias disfrutados no suma dias adicionales
            If DiasDis <> 0 Then
                DiasDis += Ctrl_GeneralNomina.DiasAdicionales
            End If

            'se valida si la fecha inicial o final del periodo 2 es 31
            DiasP2C = Ctrl_GeneralNomina.GetDiasVacacionesPeriodo(Pano, PPeriodo, DatFechaCompI, DatFechaCompF, 0)

            Cl_FuncionesFecha.AumentaPeriodo(Pano, PPeriodo)

            If Cl_FuncionesBD.ValidaCalendario(Me, Pano, PPeriodo, True) = False Then
                Return False
            End If
            DiasP3D = Ctrl_GeneralNomina.GetDiasVacacionesPeriodo(Pano, PPeriodo, DatInicio.EditValue, DatFinal.EditValue, Dia31Periodo3)
            'se valida si la fecha inicial o final del periodo 3 es 31

            DiasP3C = Ctrl_GeneralNomina.GetDiasVacacionesPeriodo(Pano, PPeriodo, DatFechaCompI, DatFechaCompF, 0)


            If RgTipoLiq.SelectedIndex = 0 Then
                Intbase = TxtBasico.Text
            Else
                Intbase = TxtPromedio.Text
            End If

            DiasTot = Cl_FuncionesFecha.DiasEntreFechas(DatFechaCauI, DatFechaCauF, -1)
            DiasAct = Cl_FuncionesFecha.DiasEnAno(Cl_VariablesGlobales.AgnoActual, DatFechaCauI, DatFechaCauF)
            DiasAnt = DiasTot - DiasAct


            'DiasPag = DiasDis + DiasCom

            If Month(DatInicio.EditValue) <> Month(DatFinal.EditValue) Then
                'If Cl_FuncionesFecha.DiasxMes(Month(DatInicio.EditValue)) = 31 Then
                If Cl_FuncionesFecha.Dia(Cl_FuncionesFecha.UltimaFechaMes(Month(DatInicio.EditValue), False)) = 31 Then
                    If PbytPagaDia31A = 0 Then
                        DiasDis = DiasDis - 1
                    End If
                End If
            Else
                If Cl_FuncionesFecha.Dia(DatFinal.EditValue) = 31 Then
                    If PbytPagaDia31A = 0 Then
                        DiasDis = DiasDis - 1
                    End If
                End If

            End If

            DiasPag = DiasDis + DiasCom

            'If Cl_FuncionesFecha.Dia(Fecha) <> 31 Then
            '    j = j + 1
            'Else
            '    If PPagaDia31 Then
            '        j = j + 1
            '    End If

            'End If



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

            'TxtValorCom.Text = Format(IntValorCom, "#,###")
            TxtValorDis.EditValue = IntValorDis
            TxtValorCom.EditValue = IntValorCom

            IntValorPV = (IntValorPV / 15) * (TxtDiasDis.EditValue + TxtDiasCom.EditValue)



            With DgrVacacionesDis.GridView1
                .SetRowCellValue(.FocusedRowHandle, "Dis", TxtDiasDis.EditValue)
                .SetRowCellValue(.FocusedRowHandle, "Com", TxtDiasCom.EditValue)
                .SetRowCellValue(.FocusedRowHandle, "FInicialD", DatInicio.DateTime.Date)
                .SetRowCellValue(.FocusedRowHandle, "FFinalD", DatFinal.DateTime.Date)
                .SetRowCellValue(.FocusedRowHandle, "FRegreso", DatRegr.DateTime.Date)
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
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="PFecha"></param>
    ''' <param name="PDias"></param>
    ''' <param name="Pinicia">1 Incluye el dia inicial</param>
    ''' <param name="PFestivos">1 Cuenta Festivos</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function CalculaFecha(ByVal PFecha As Date, ByVal PDias As Integer, ByVal Pinicia As Byte, ByVal PFestivos As Byte, ByVal PResta As Byte, ByVal PFinalFestivo As Boolean, ByVal PCuentaDia31 As Byte, PMensajeInFestivo As Boolean) As Date

        Dim Fecha As Date

        SabadosFestivos = Cl_FuncionesBD.GetRegimenLabCampoBoolean(Cl_FuncionesBD.GetEmpleadoCampoString(TblEmpleado.TxtClave.Text, "IntRegimen"), "BitSabadosFestivos")
        Dim j As Integer
        j = Pinicia
        Fecha = PFecha
        'SabadosFestivos = False

        If PResta = 1 Then
            Fecha = Cl_FuncionesFecha.SumaFecha(Fecha, DateInterval.Day, -1)
        End If
        'PDias = 2





        Do Until j > PDias
            Fecha = Cl_FuncionesFecha.SumaFecha(Fecha, DateInterval.Day, 1)
            If Cl_FuncionesFecha.DiaFestivo(Fecha, SabadosFestivos, False) = False Or PFestivos = 0 Then
                If Cl_FuncionesFecha.Dia(Fecha) <> 31 Then
                    j = j + 1
                Else
                    If PCuentaDia31 Then
                        j = j + 1
                    End If

                End If

            Else
            End If

        Loop
        If PFinalFestivo = False Then
            Do Until Cl_FuncionesFecha.DiaFestivo(Fecha, SabadosFestivos, False) = False
                Fecha = Cl_FuncionesFecha.SumaFecha(Fecha, DateInterval.Day, 1)

            Loop

        End If


        Return Fecha


    End Function





    Private Sub DgrVacacionesDis_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrVacacionesDis.CambiaFila
        MuestraDetalleVacacionesDis()
    End Sub
    Private Sub MuestraDetalleVacacionesDis()

        Try


            Dim Fecha As Date
            With DgrVacacionesDis.GridView1
                Try


                    Fecha = .GetRowCellValue(.FocusedRowHandle, "FInicialD")
                Catch ex As Exception

                End Try




                If Fecha.Year = 1 Then
                    DatInicio.EditValue = Now.Date

                Else
                    DatInicio.EditValue = Fecha
                End If

                DatFinal.EditValue = .GetRowCellValue(.FocusedRowHandle, "FFinalD")
                DatRegr.EditValue = .GetRowCellValue(.FocusedRowHandle, "FRegreso")
                Try
                    TxtValorDis.EditValue = CDbl(.GetRowCellValue(.FocusedRowHandle, "ValorDis"))
                Catch ex As Exception
                    TxtValorDis.EditValue = 0
                End Try
                Try
                    TxtValorCom.EditValue = CDbl(.GetRowCellValue(.FocusedRowHandle, "ValorCom"))
                Catch ex As Exception
                    TxtValorCom.EditValue = 0
                End Try

                Try
                    TxtDiasDis.EditValue = CInt(.GetRowCellValue(.FocusedRowHandle, "Dis"))
                Catch ex As Exception
                    TxtDiasDis.EditValue = 0
                End Try


                Try
                    TxtDiasCom.EditValue = CInt(.GetRowCellValue(.FocusedRowHandle, "Com"))
                Catch ex As Exception
                    TxtDiasCom.EditValue = 0
                End Try
                TxtDiasVac.EditValue = TxtDiasDis.EditValue + TxtDiasCom.EditValue



                'CambiaFechaFinal()

            End With
            'If TxtDiasLaborados.EditValue = 0 Then
            '    TxtDiasLaborados.Text = Cl_FuncionesBD.GetRegimenLabCampoInteger(Cl_FuncionesBD.GetEmpleadoCampoByte(TblEmpleado.TxtClave.Text, "IntRegimen"), "IntDiasVacaciones")
            'End If
            MostrarDiasPDis()
            MostrarDiasPComp()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

    Private Sub DgrVacacionesDis_Guardar(ByVal sender As Object) Handles DgrVacacionesDis.Guardar
        CmdVacacionesDis.GrabarGrid()
    End Sub

    Private Sub CmdImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdImprimir.Click
        Dim Fuente As String = Cl_FuncionesBD.GetEmpresaCampoString("StrFuenteNombre")
        Dim Tamano As Double = Cl_FuncionesBD.GetEmpresaCampoDouble("StrFuenteTamano")
        Dim gr As New GruposReporte
        Try
            ImprimirVacaciones(gr, Fuente, Tamano)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub ImprimirVacaciones(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)

        Dim PNivel As New NivelReporte
        Dim PbolNegrilla As Boolean
        Dim Pborde As Boolean
        Dim StrCampo1 As String = ""
        Dim StrCampo2 As String = ""
        Dim PstrInforme As String = ""
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Me)
        Dim StrSql As String
        Dim VCampos(4) As Cl_VariablesGlobales.CamposInf
        Dim PintAlto As Integer
        Dim PintArr As Integer

        Informe.SetAnchoCampo(VCampos, 1, 300)
        Informe.SetAnchoCampo(VCampos, 2, 300)
        Informe.SetAnchoCampo(VCampos, 4, 800)




        StrSql = SqlVacacionesDis()







        'PstrInforme = Forma.Informe.Titulo.Text '& "   " & Forma.HgiReadioGrupo1.EditValue
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        'PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text

        PstrCaracteristicas = "Año " & Cl_VariablesGlobales.AgnoActual
        PstrInforme = "Pago de Vacaciones"
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        'If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento" Or PGruponivel.Nivel4.CboNivel.Text = "Tipo") Then
        Informe.LlenarArr(VCampos(4), "DATOS GENERALES", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 0
        PGrupoReporte.VUltimo = 1
        PNivel.PbolImprime = True


        PintArr = 15

        Informe.LlenarArr(VCampos(1), "Empleado:", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "EmpleadoNombre", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        PintArr += 15
        Informe.LlenarArr(VCampos(1), "Identificación:", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "Empleado", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        PintArr += 15
        Informe.LlenarArr(VCampos(1), "Vacaciones Causadas Entre:", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "FInicial", PintArr, PintAlto, 1, 2, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        PintArr += 15
        Informe.LlenarArr(VCampos(2), "FFinal", PintArr, PintAlto, 1, 2, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        PintArr += 15
        Informe.LlenarArr(VCampos(1), "Dias Causados:", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DiasCausados", PintArr, PintAlto, 1, 1, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



        PintArr += 15
        'Informe.LlenarArr(VCampos(1), "Salario Actual:", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(2), "SalarioActual", PintArr, PintAlto, 1, 1, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        PintArr += 15
        Informe.LlenarArr(VCampos(1), "Salario Base:", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "Base", PintArr, PintAlto, 1, 1, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        PintArr += 15
        PintArr += 15
        PintArr += 15
        Informe.LlenarArr(VCampos(4), "VACACIONES", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        PintArr += 15
        PintArr += 15
        Informe.LlenarArr(VCampos(1), "Fecha Inicio Vacaciones:", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "FInicialD", PintArr, PintAlto, 1, 2, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        PintArr += 15
        Informe.LlenarArr(VCampos(1), "Fecha Final Vacaciones:", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "FFinalD", PintArr, PintAlto, 1, 2, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        PintArr += 15
        Informe.LlenarArr(VCampos(1), "Fecha Regreso:", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "FRegreso", PintArr, PintAlto, 1, 2, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        PintArr += 15
        Informe.LlenarArr(VCampos(1), "Dias Disfrutados:", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DiasDisfrutados", PintArr, PintAlto, 1, 1, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(5), TxtDiasPDis.Text, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        PintArr += 15
        Informe.LlenarArr(VCampos(1), "Dias Calendario Disfrutados:", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), TxtDiasPDis1.Text, PintArr, PintAlto, 0, 1, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        PintArr += 15
        Informe.LlenarArr(VCampos(1), "Dias Compensados:", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DiasCompensados", PintArr, PintAlto, 1, 1, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        PintArr += 15
        Informe.LlenarArr(VCampos(1), "Dias Calendario Compensados:", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), TxtDiasPCom1.Text, PintArr, PintAlto, 0, 1, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        PintArr += 15
        Informe.LlenarArr(VCampos(1), "Valor Vacaciones:", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "Valor", PintArr, PintAlto, 1, 1, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        If ValorPv > 0 Then
            PintArr += 15
            Informe.LlenarArr(VCampos(1), "Valor Prima Vacaciones:", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), "ValorPV", PintArr, PintAlto, 1, 1, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        End If



        PintArr += 15
        PintArr += 15
        PintArr += 15
        PintArr += 15
        PintArr += 15
        PintArr += 15
        PintArr += 15
        Informe.LlenarArr(VCampos(1), "", PintArr, PintAlto, 2, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        PintArr += 15
        Informe.LlenarArr(VCampos(1), "Firma Empleado", PintArr, PintAlto, 0, 1, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




        Informe.ImprimeSeccionAnt(PGrupoReporte, PGrupoReporte.VUltimo, VCampos, StrCampo1, StrCampo2, PNivel, PbolNegrilla, True)




        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Empleados", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "Base", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        'Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeSimple()
    End Sub
    Public Function SqlVacacionesDis() As String
        Dim Strsql As String
        Dim StrCondicion As String
        Dim Periodo As Integer
        Dim Secuencia As Integer

        With DgrVacacionesDis.GridView1
            Periodo = .GetRowCellValue(.FocusedRowHandle, "Periodo")
        End With
        With DgrVacacionesDis.GridView1
            Secuencia = .GetRowCellValue(.FocusedRowHandle, "Id")
        End With
        With DgrVacacionesDis.GridView1
            ValorPv = .GetRowCellValue(.FocusedRowHandle, "ValorPv")
        End With


        StrCondicion = "Where TblVacacionesDet.StrEmpleado = '" & TblEmpleado.TxtClave.Text & "'" & vbCrLf
        StrCondicion += "And TblVacacionesDet.IntPeriodo = " & Periodo & vbCrLf
        StrCondicion += "And IntSecuencia = " & Secuencia & vbCrLf
        Strsql = "SELECT  TblVacacionesDet.StrEmpleado as Empleado" & vbCrLf
        Strsql += ",TblEmpleados.StrNombre as EmpleadoNombre" & vbCrLf
        Strsql += ",TblVacacionesDet.IntContrato as Contrato" & vbCrLf
        Strsql += ",TblVacacionesDet.IntPeriodo as Periodo" & vbCrLf
        Strsql += ",DatFechaInicial as FInicial" & vbCrLf
        Strsql += ",DatFechaFinal as FFinal" & vbCrLf
        Strsql += ",DatFechaInicialD as FInicialD" & vbCrLf
        Strsql += ",DatFechaFinalD as FFinalD" & vbCrLf
        Strsql += ",DatFechaRegreso as FRegreso" & vbCrLf
        Strsql += ",Sum(IntSalarioActual) as SalarioActual" & vbCrLf
        Strsql += ",Sum(TblVacaciones.IntDiasCausados) as DiasCausados" & vbCrLf
        Strsql += ",Sum(TblVacacionesDet.IntDiasDisfrutados) as DiasDisfrutados" & vbCrLf
        Strsql += ",Sum(TblVacacionesDet.IntDiasCompensados) as DiasCompensados" & vbCrLf
        Strsql += ",Sum(TblVacacionesDet.IntValorDis + TblVacacionesDet.IntValorCom) as Valor" & vbCrLf
        Strsql += ",Sum(TblVacacionesDet.IntValorPv) as ValorPV" & vbCrLf
        'Strsql += ",Sum(TblVacaciones.IntValorLab) as ValorLab" & vbCrLf
        Strsql += ",Sum(TblVacacionesDet.Intbase) as Base" & vbCrLf


        Strsql += "FROM TblVacacionesDet " & vbCrLf
        Strsql += "INNER JOIN TblVacaciones ON TblVacacionesDet.StrEmpleado = TblVacaciones.strEmpleado And TblVacacionesDet.IntContrato = TblVacaciones.IntContrato And TblVacacionesDet.IntPeriodo = TblVacaciones.IntPeriodo " & vbCrLf
        Strsql += "INNER JOIN TblEmpleados ON TblVacacionesDet.StrEmpleado = TblEmpleados.strIdEmpleado AND TblVacacionesDet.Intcontrato = TblEmpleados.IntcontratoActual " & vbCrLf
        Strsql += "INNER JOIN TblEmpleadosContratos ON TblVacacionesDet.StrEmpleado = TblEmpleadosContratos.strEmpleado And TblVacacionesDet.IntContrato = TblEmpleadosContratos.IntContrato " & vbCrLf


        Strsql += StrCondicion & vbCrLf
        Strsql += "GROUP BY TblVacacionesDet.StrEmpleado" & vbCrLf
        Strsql += ",TblEmpleados.StrNombre " & vbCrLf
        Strsql += ",TblVacacionesDet.IntContrato" & vbCrLf
        Strsql += ",TblVacacionesDet.IntPeriodo" & vbCrLf
        Strsql += ",DatFechaInicial" & vbCrLf
        Strsql += ",DatFechaFinal" & vbCrLf
        Strsql += ",DatFechaInicialD" & vbCrLf
        Strsql += ",DatFechaFinalD" & vbCrLf
        Strsql += ",DatFechaRegreso" & vbCrLf




        Return Strsql

    End Function
    ''' <summary>
    ''' Elimina las novedades de vacaciones que fueron cargadas en cero
    ''' </summary>
    ''' <remarks></remarks>
    Sub EliminarVaccionesenCero()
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
        Strsql += " And TblNovedadesP.strempleado= '" & TblEmpleado.TxtClave.Text & "'" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)
    End Sub

    Private Sub PanelPpal_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles PanelPpal.Paint

    End Sub

    Private Sub DatInicio_TeclaEnter(ByVal Sender As Object) Handles DatInicio.TeclaEnter
        CambiaFechaFinal()
    End Sub
    Private Sub CambiaFechaFinal()
        Try
            Dim RestaDias As Byte
            PbytCuentaDia31 = Cl_FuncionesBD.GetEmpresaCampoByte("IntCuentaDia31Vac")
            'TxtDiasDis.Text = TxtDiasVac.EditValue - TxtDiasCom.EditValue
            TxtDiasVac.EditValue = TxtDiasDis.EditValue + TxtDiasCom.EditValue
            RestaDias = 1
            DatRegr.EditValue = CalculaFecha(DatInicio.EditValue, TxtDiasDis.EditValue, 0, 1, RestaDias, False, PbytCuentaDia31, True)
            DatFinal.EditValue = CalculaFecha(DatInicio.EditValue, TxtDiasDis.EditValue, 1, 1, RestaDias, True, PbytCuentaDia31, False)

            MostrarDiasPDis()
            'se valida si esta activo el parametro para pagar el dia festivo en las vacaciones.
            If Cl_FuncionesBD.GetEmpresaCampoInteger("IntFestivoVacaciones") Then
                If Cl_FuncionesFecha.DiaFestivo(Cl_FuncionesFecha.SumaFecha(DatFinal.EditValue, DateInterval.Day, 1), SabadosFestivos, False) Then
                    TxtDiasPDis1.Text = TxtDiasPDis1.Text + 1

					Dim sumadias As Integer = 2

					If Cl_FuncionesFecha.DiaFestivo(Cl_FuncionesFecha.SumaFecha(DatFinal.EditValue, DateInterval.Day, 1), SabadosFestivos, False) = False Then
						DatFinal.EditValue = Cl_FuncionesFecha.SumaFecha(DatFinal.EditValue, DateInterval.Day, 1)
						sumadias = sumadias - 1
					End If
                    
                    'se revisa el siguiente dia por si el final es domingo y el siguiente es lunes festivo
                    If Cl_FuncionesFecha.DiaFestivo(Cl_FuncionesFecha.SumaFecha(DatFinal.EditValue, DateInterval.Day, sumadias), SabadosFestivos, False) Then
                        TxtDiasPDis1.Text = TxtDiasPDis1.Text + 1

						If Cl_FuncionesFecha.DiaFestivo(Cl_FuncionesFecha.SumaFecha(DatFinal.EditValue, DateInterval.Day, sumadias), SabadosFestivos, False) = False Then
							 DatFinal.EditValue = Cl_FuncionesFecha.SumaFecha(DatFinal.EditValue, DateInterval.Day, sumadias)
						End If
                        

                    End If
                End If
            End If


            MostrarDiasPComp()


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub MostrarDiasPVac()
        Try
            TxtDiasPVac.EditValue = Int(TxtDiasPDis1.EditValue) + Int(TxtDiasPCom1.EditValue)
        Catch ex As Exception
            TxtDiasPVac.EditValue = 0
        End Try


    End Sub
    Private Sub MostrarDiasPComp()
        'se pregunta si el parametro general festivos en compensado esta activo de ser asi valida los dias entre las fechas 
        'de no ser asi asigna los mismos dias compensados para ser pagados.
        If Cl_FuncionesBD.GetEmpresaCampoByte("IntFestivosVacComp") Then
            Try
                'DatFechaCompF = CalculaFecha(DatFinal.EditValue, TxtDiasCom.EditValue, 1, Cl_FuncionesBD.GetEmpresaCampoByte("IntFestivosVacComp"), 0, False, PbytCuentaDia31, False)
                DatFechaCompF = CalculaFecha(DatFinal.EditValue, TxtDiasCom.EditValue, 1, Cl_FuncionesBD.GetEmpresaCampoByte("IntFestivosVacComp"), 0, True, PbytCuentaDia31, False)
            Catch ex As Exception

            End Try


            Try
                TxtDiasPCom1.EditValue = Cl_FuncionesFecha.DiasEntreFechas(DatFinal.DateTime.Date, DatFechaCompF, 0)
            Catch ex As Exception
                TxtDiasPCom1.EditValue = 0
            End Try
        Else
            TxtDiasPCom1.EditValue = TxtDiasCom.EditValue
        End If


        MostrarDiasPVac()


        'Dim IntDiasComp As Integer
        'Try
        '    IntDiasComp = Cl_FuncionesFecha.DiasEntreFechas(DatInicio.DateTime.Date, DatFinal.DateTime.Date, 1)


        'Catch ex As Exception
        '    IntDiasComp = 0
        '    CambiaFechaFinal()
        'End Try
        'TxtDiasPCom.Text = IntDiasComp
        'MostrarDiasPVac()


    End Sub
    Private Sub MostrarDiasPDis()
        Dim IntDiasDis As Integer
        Try
            IntDiasDis = Cl_FuncionesFecha.DiasEntreFechas(DatInicio.DateTime.Date, DatFinal.DateTime.Date, 1)

            'IntDiasDis = Cl_FuncionesFecha.DiasEntreFechasMes(DatInicio.DateTime.Date, DatFinal.DateTime.Date, 1)




        Catch ex As Exception
            IntDiasDis = 0
            CambiaFechaFinal()
        End Try
        TxtDiasPDis1.Text = IntDiasDis
        MostrarDiasPVac()


    End Sub

    Private Sub DgrVacacionesCau1_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrVacacionesCau1.CambiaFila
        MostrarVacacionesDis()
    End Sub

    Private Sub CmdNuevo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdNuevo.Click
        Dim IntConsecutivo As Integer
        Dim Empleado As String
        Dim Contrato As Integer
        Dim Periodo As Integer
        Dim Dias As Integer

        With DgrVacacionesCau1.GridView1
            Empleado = .GetRowCellValue(.FocusedRowHandle, "Empleado")
            Contrato = .GetRowCellValue(.FocusedRowHandle, "Contrato")
            Periodo = .GetRowCellValue(.FocusedRowHandle, "Periodo")
            Dias = .GetRowCellValue(.FocusedRowHandle, "Pen")

            DatFechaCauI = .GetRowCellValue(.FocusedRowHandle, "FInicial")
            DatFechaCauF = .GetRowCellValue(.FocusedRowHandle, "FFinal")


        End With
        IntConsecutivo = Cl_FuncionesBD.GetVacacionesDetConsecutivo(Empleado, Contrato, Periodo) + 1
        Dim Strsql As String
        Strsql = "Insert Into TblVacacionesDet(StrEmpleado,IntContrato,IntPeriodo,IntSecuencia,IntDiasDisfrutados)"
        Strsql += "Select '" & Empleado & "'" & vbCrLf
        Strsql += "," & Contrato & vbCrLf
        Strsql += "," & Periodo & vbCrLf
        Strsql += "," & IntConsecutivo & vbCrLf
        Strsql += "," & Dias & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        MostrarVacacionesDis()




    End Sub


    Private Sub DgrVacacionesCau_Guardar(ByVal sender As Object) Handles DgrVacacionesCau1.Guardar
        CmdVacacionesCau.GrabarGrid()
    End Sub



    Private Sub TxtDiasDis_TeclaEnter(ByVal Sender As Object) Handles TxtDiasDis.TeclaEnter
        TxtDiasCom.EditValue = TxtDiasVac.EditValue - TxtDiasDis.EditValue
        CambiaFechaFinal()
    End Sub

    Private Sub TxtDiasCom_TeclaEnter(ByVal Sender As Object) Handles TxtDiasCom.TeclaEnter
        TxtDiasDis.EditValue = TxtDiasVac.EditValue - TxtDiasCom.EditValue
        CambiaFechaFinal()
    End Sub


    Private Sub DatFechaAF_TeclaEnter(Sender As Object) Handles DatFechaAF.TeclaEnter
        LeerDatos()
    End Sub

    Private Sub TxtMeses_TeclaEnter(Sender As Object) Handles TxtMeses.TeclaEnter
        LeerDatos()
    End Sub

    Private Sub CmdCargarValor_Click(sender As Object, e As EventArgs) Handles CmdCargarValor.Click
        If Cargar(IntVacAnticipadas, 2) = True Then
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
        End If
    End Sub
End Class