'Option Strict On
Option Explicit On
Imports FworkHgi
Imports HGInetFormularios
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports System.Threading
Imports DevExpress.XtraReports.UI
Imports System.IO
Imports HGIFe

Public Class FrmPVacacionesMasiva
    Inherits DevExpress.XtraEditors.XtraForm
    Public cmdDetalle As New Cl_EjecutarSQL

    Dim PbytCuentaDia31 As Byte
    Public SabadosFestivos As Boolean = False
    Dim DatFechaCompF As Date

    Private CtrlForma As Ctrl_FrmPVacacionesMasiva
    'impresion

    Public Reporte As XtraReport
    Public Destino As Integer
    Public IntFormato As Integer
    Public FormatoCargado As Boolean = False
    Public trd As Thread
    'Public IntTipoFormato As Integer
    Public SeparaDoc As Boolean
    Public i As Integer
    Dim IntVacAnticipadas As Byte
    Public Permisos As CL_Permisos = New CL_Permisos()
    Public Sub New()
        InitializeComponent()
    End Sub


    Private Sub FrmMControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        CtrlForma = New Ctrl_FrmPVacacionesMasiva(Me)
        EstablecerFormato()
        CtrlForma.LeerDetalleLiquidacion(True)
        IntVacAnticipadas = Cl_FuncionesBD.GetEmpresaCampoByte("intVacAnticipadas")

        Try
            Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "30331")

            CmdLiquidar1.Enabled = CBool(Permisos.Editar.Tag)
            CmdGrabar1.Enabled = CBool(Permisos.Editar.Tag)
            CmdCargarNomina.Enabled = CBool(Permisos.Editar.Tag)

            CmdAnular1.Enabled = CBool(Permisos.Eliminar.Tag)

            If CBool(Permisos.Gestion.Tag) = True Then
                CmdLiquidar1.Enabled = True
                CmdGrabar1.Enabled = True
                CmdCargarNomina.Enabled = True

                CmdAnular1.Enabled = True
            End If

        Catch ex As Exception

        End Try



    End Sub


    Private Sub CmdLiquidar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdLiquidar1.Click

        Dim j As Integer
        If Cl_FuncionesBD.ValidaFechaPeriodo(Me, DatInicio.EditValue, False) = False Then
            Cl_FuncionesForms.MensajeCritico("Fecha de inicio de Vacaciones no Pertenece al Periodo Actual")
            Exit Sub
        End If

        Cl_Funciones.IniciarBarrarProgreso("Grabando las vacaciones ", True, False)
        With DgrDetalle.GridView1
            'se hace validacion por si se ha eliminado algun registro
            If cmdDetalle.ds.Tables("TB1").Rows.Count = .RowCount - 1 Then
                'se hace el recorrido con cada uno de los registro del grid
                Try
                    For j = 0 To .RowCount - 1
                        .FocusedRowHandle = j

                        CtrlForma.LiquidacionVacaciones(.GetRowCellValue(.FocusedRowHandle, "Empleado"), .GetRowCellValue(.FocusedRowHandle, "Basico"), .GetRowCellValue(.FocusedRowHandle, "Promedio"), .GetRowCellValue(.FocusedRowHandle, "FechaInicial"), .GetRowCellValue(.FocusedRowHandle, "FechaFinal"))
                    Next
                    cmdDetalle.GrabarGrid()
                Catch ex As Exception
                    Cl_Funciones.PararBarraProgreso()
                    Cl_FuncionesForms.MensajeCritico(ex.Message)
                End Try
            Else
                Cl_FuncionesForms.MensajeCritico("No se puede realizar el proceso, se ha eliminado algunos registros de la tabla")
            End If



        End With
        'paramos la barra de proceso 
        Cl_Funciones.PararBarraProgreso()
        Cl_FuncionesForms.MensajeInforma("proceso terminado")


        CtrlForma.LeerDetalleLiquidacion(True)
        MostrarBotones(True)



    End Sub



    ''' <summary>
    ''' Evento al presionar el botón Imprimir, Pdf, Mail
    ''' </summary>
    Private Sub HgiImprimir_SelOpcion(ByVal IdOpcion As Integer)
        Select Case IdOpcion
            Case 0
                'ImprimirPlanilla()
            Case 1
                'ImprimirPlanillaLote(IntFormato, 2, "")
            Case 2
                ' ImprimirPlanillaLote(IntFormato, 4, "")
        End Select
    End Sub



    ''' <summary>
    ''' Establece las variables necesarias para generar el formato de impresión
    ''' </summary>
    ''' <param name="FormatoDestinoRuta">???</param>
    ''' <remarks></remarks>
    Public Sub EstablecerFormatoImpresion(Optional ByVal FormatoDestinoRuta As Boolean = True)
        Dim Pformato As Byte()
        Reporte = New DevExpress.XtraReports.UI.XtraReport
        Try
            If FormatoDestinoRuta Then
                IntFormato = Cl_FuncionesBD.GetEmpresaCampoInteger("IntFormatoLiquidacionDef")
            End If
            If FormatoDestinoRuta Then
                SeparaDoc = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitSeparaDoc")
            End If
            Pformato = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato")
            'Crar memory strem a partir de array de bytes
            Dim Pstrem1 As New MemoryStream(Pformato)
            Reporte.LoadLayout(Pstrem1)
            'Terminar hilo
            trd.Abort()
            FormatoCargado = True
        Catch ex As ArgumentNullException
            FormatoCargado = True
        Catch ex As ThreadAbortException
            FormatoCargado = True
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Hilo para establecer el formato de impresión
    ''' </summary>
    ''' <param name="FormatoDestinoRuta">???</param>
    ''' <remarks></remarks>
    Public Sub EstablecerFormato(Optional ByVal FormatoDestinoRuta As Boolean = True)
        FormatoCargado = False
        trd = New Thread(AddressOf EstablecerFormatoImpresion)
        trd.CurrentCulture = Application.CurrentCulture.Clone
        trd.IsBackground = True
        trd.Start()
    End Sub


    Private Sub CmdGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar1.Click
        Try

            With DgrDetalle.GridView1
                If cmdDetalle.ds.Tables("TB1").Rows.Count = .RowCount - 1 Then
                    CtrlForma.Grabar()

                    Ctrl_GeneralNomina.ActualizaVacaciones("*")


                    CtrlForma.LeerDetalleLiquidacion(True)
                    Cl_FuncionesForms.MensajeInforma("proceso terminado")
                Else
                    Cl_FuncionesForms.MensajeCritico("No se puede realizar el proceso, se ha eliminado algunos registros de la tabla")
                End If
            End With

        Catch ex As Exception

        End Try


        MostrarBotones(False)
    End Sub


    Private Sub CmdAnular_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdAnular1.Click
        Dim j As Integer
        Cl_Funciones.IniciarBarrarProgreso("Eliminando liquidacion de vacaciones ", True, False)
        With DgrDetalle.GridView1
            If cmdDetalle.ds.Tables("TB1").Rows.Count = .RowCount - 1 Then
                For j = 0 To .RowCount - 1
                    .FocusedRowHandle = j
                    CtrlForma.Anular(.GetRowCellValue(.FocusedRowHandle, "Empleado"), .GetRowCellValue(.FocusedRowHandle, "Contrato"), .GetRowCellValue(.FocusedRowHandle, "Periodo"))
                Next
                Ctrl_GeneralNomina.ActualizaVacaciones("*")
            Else
                Cl_FuncionesForms.MensajeCritico("No se puede realizar el proceso, se ha eliminado algunos registros de la tabla")
            End If

        End With

        CtrlForma.EliminarTmpVacaciones()

        Cl_Funciones.PararBarraProgreso()
        CtrlForma.LeerDetalleLiquidacion(True)
        Cl_FuncionesForms.MensajeInforma("proceso terminado")

        MostrarBotones(False)
    End Sub

    Private Sub MostrarBotones(ByVal PGrabar1 As Boolean)




    End Sub
    Private Sub CmdCargar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCargarNomina.Click
        If Cargar() = True Then
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
        End If
    End Sub
    Private Function Cargar() As Boolean
        If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, True) = False Then
            Exit Function
        End If
        Cl_Funciones.IniciarBarrarProgreso("Cargando novedades a nomina", True, False)
        Dim IntCargaVac As Integer
        IntCargaVac = Cl_FuncionesBD.GetEmpresaCampoInteger("IntCargaVac")

        'se valida que existan registros en la grit
        If cmdDetalle.ds.Tables("TB1").Rows.Count > 0 Then
            For i = 0 To cmdDetalle.ds.Tables("TB1").Rows.Count - 1
                CtrlForma.CargarNomina(cmdDetalle.ds.Tables("TB1").Rows(i)("Empleado"), IntVacAnticipadas, 1,cmdDetalle.ds.Tables("TB1").Rows(i)("Periodo"))

            Next

        End If

        Cl_Funciones.PararBarraProgreso()

        Return True



    End Function


    Private Sub CmdDatosEmpleado_Click(sender As Object, e As EventArgs)
        Try
            Dim j As Integer


            Cl_Funciones.IniciarBarrarProgreso("Cargando Datos", True, False)
            With DgrDetalle.GridView1
                If cmdDetalle.ds.Tables("TB1").Rows.Count = .RowCount - 1 Then
                    'se hace el recorrido con cada uno de los registro del grid
                    Try
                        For j = 0 To .RowCount - 1
                            .FocusedRowHandle = j
                            ' CtrlForma.CargaAcumulados(.GetRowCellValue(.FocusedRowHandle, "Empleado"), .GetRowCellValue(.FocusedRowHandle, "Contrato"), .GetRowCellValue(.FocusedRowHandle, "salario"), .GetRowCellValue(.FocusedRowHandle, "AuxTrasporte"), .GetRowCellValue(.FocusedRowHandle, "DiasUltimoAno"), DatFechaACumulados.EditValue, .GetRowCellValue(.FocusedRowHandle, "FechaIngreso"), DatFechaRetiro.EditValue)
                        Next
                    Catch ex As Exception
                        Cl_Funciones.PararBarraProgreso()
                        Cl_FuncionesForms.MensajeCritico(ex.Message)
                    End Try
                Else
                    Cl_FuncionesForms.MensajeCritico("No se puede realizar el proceso, se ha eliminado algunos registros de la tabla")
                End If



            End With

            CtrlForma.LeerDetalleLiquidacion(True)
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeSatisfactorio("Los acumulados fueron calculados correctamente.")
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Sub


    Private Sub CmdCargarEmpleados_Click(sender As Object, e As EventArgs) Handles CmdCargarEmpleados.Click
        Try
            If IsNothing(DatFechaAF) Then
                Cl_FuncionesForms.MensajeInforma("No se ha seleccioando fecha para los acumulados")
                Exit Sub
            End If
            Cl_Funciones.IniciarBarrarProgreso("consultando los empleados y calculando acumulados", True, False)
            CtrlForma.CargarEmpleados()
            Cl_Funciones.PararBarraProgreso()
            CtrlForma.LeerDetalleLiquidacion(True)
        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try

    End Sub


    Private Sub DatInicio_TeclaEnter(Sender As Object) Handles DatInicio.TeclaEnter
        CambiaFechaFinal()
    End Sub

    Private Sub CambiaFechaFinal()
        Try
            Dim RestaDias As Byte
            PbytCuentaDia31 = Cl_FuncionesBD.GetEmpresaCampoByte("IntCuentaDia31Vac")
            'TxtDiasDis.Text = TxtDiasVac.EditValue - TxtDiasCom.EditValue
            TxtDiasVac.EditValue = CInt(TxtDiasDis.EditValue) + CInt(TxtDiasCom.EditValue)
            RestaDias = 1
            DatRegr.EditValue = CalculaFecha(DatInicio.EditValue, TxtDiasDis.EditValue, 0, 1, RestaDias, False, PbytCuentaDia31, True)
            DatFinal.EditValue = CalculaFecha(DatInicio.EditValue, TxtDiasDis.EditValue, 1, 1, RestaDias, True, PbytCuentaDia31, False)

            MostrarDiasPDis()
            'se valida si esta activo el parametro para pagar el dia festivo en las vacaciones.
            If Cl_FuncionesBD.GetEmpresaCampoInteger("IntFestivoVacaciones") Then
                If Cl_FuncionesFecha.DiaFestivo(Cl_FuncionesFecha.SumaFecha(DatFinal.EditValue, DateInterval.Day, 1), SabadosFestivos, False) Then
                    TxtDiasPDis1.Text = TxtDiasPDis1.Text + 1

                    DatFinal.EditValue = Cl_FuncionesFecha.SumaFecha(DatFinal.EditValue, DateInterval.Day, 1)
                    'se revisa el siguiente dia por si el final es domingo y el siguiente es lunes festivo
                    If Cl_FuncionesFecha.DiaFestivo(Cl_FuncionesFecha.SumaFecha(DatFinal.EditValue, DateInterval.Day, 1), SabadosFestivos, False) Then
                        TxtDiasPDis1.Text = TxtDiasPDis1.Text + 1

                        DatFinal.EditValue = Cl_FuncionesFecha.SumaFecha(DatFinal.EditValue, DateInterval.Day, 1)

                    End If
                End If
            End If


            MostrarDiasPComp()


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub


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

        SabadosFestivos = 0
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

    End Sub

    Private Sub TxtDiasCom_TeclaEnter(Sender As Object) Handles TxtDiasCom.TeclaEnter
        TxtDiasDis.EditValue = TxtDiasVac.EditValue - TxtDiasCom.EditValue
        CambiaFechaFinal()
    End Sub

    Private Sub TxtDiasDis_TeclaEnter(Sender As Object) Handles TxtDiasDis.TeclaEnter
        TxtDiasCom.EditValue = TxtDiasVac.EditValue - TxtDiasDis.EditValue
        CambiaFechaFinal()
    End Sub


End Class