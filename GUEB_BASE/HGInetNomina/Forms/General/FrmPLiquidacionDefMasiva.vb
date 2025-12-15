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

Public Class FrmPLiquidacionDefMasiva
    Inherits DevExpress.XtraEditors.XtraForm
    Dim FuncionesBd As New Cl_FuncionesBD(Me)
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim CmdVacaciones As Cl_EjecutarSQL
    Public cmdDetalle As New Cl_EjecutarSQL
    Dim PBytContrato As Integer
    Dim PLiquidado As Boolean
    Dim Regimen As String
    Dim MintBasico As Integer
    Dim MintPromedioCes As Integer
    Dim MintPromedioCesAnt As Integer
    Dim MintPromedioPri As Integer
    Dim MintPromedioVac As Integer


    Dim GintSalarioMinimo As Integer
    Dim MintAuxTTe As Integer
    Dim MintAuxTTeAnt As Integer
    Dim a As String
    Dim StrCesantias As String
    Dim StrIntCesantias As String
    Dim StrCesantiasAnt As String
    Dim StrIntCesantiasAnt As String
    Dim StrPrima As String
    Dim StrVacaciones As String
    Dim StrOtrosPagos As String
    Dim StrIndemnizacion As String
    Dim StrDeducciones As String
    'Dim DatFechaSem1 As Date
    'Dim DatFechaAno As Date
    Dim DatIFechaUAno As Date
    Dim DatFFechaUAno As Date
    Dim CmdLiqDef As Cl_EjecutarSQL
    Dim CmdPrestamos As Cl_EjecutarSQL

    Private CtrlForma As Ctrl_FrmPLiquidacionDefMasiva
    'impresion

    Public Reporte As XtraReport
    Public Destino As Integer
    Public IntFormato As Integer
    Public FormatoCargado As Boolean = False
    Public trd As Thread
    'Public IntTipoFormato As Integer
    Public SeparaDoc As Boolean
    Public i As Integer
    Public Permisos As CL_Permisos = New CL_Permisos()
    Public Sub New()
        InitializeComponent()
    End Sub


    Private Sub FrmMControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        CtrlForma = New Ctrl_FrmPLiquidacionDefMasiva(Me)
        EstablecerFormato()
        CtrlForma.LeerDetalleLiquidacion(True)
        Try
            Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "3038")

            CmdLiquidar1.Enabled = CBool(Permisos.Editar.Tag)
            CmdGrabar1.Enabled = CBool(Permisos.Editar.Tag)
            CmdCargarNomina.Enabled = CBool(Permisos.Editar.Tag)
            HgiImprimir.Enabled = CBool(Permisos.Imprimir.Tag)
            CmdAnular1.Enabled = CBool(Permisos.Eliminar.Tag)

            If CBool(Permisos.Gestion.Tag) = True Then
                CmdLiquidar1.Enabled = True
                CmdGrabar1.Enabled = True
                CmdCargarNomina.Enabled = True
                HgiImprimir.Enabled = True
                CmdAnular1.Enabled = True
            End If

        Catch ex As Exception

        End Try



    End Sub


    Private Sub CmdLiquidar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdLiquidar1.Click
        Dim j As Integer
        If DatFechaRetiro.Text = "" Then
            Cl_FuncionesForms.MensajeCritico("La fecha de retiro no debe estar en blanco")
        Else

            With DgrDetalle.GridView1
                'se hace validacion por si se ha eliminado algun registro
                If cmdDetalle.ds.Tables("TB1").Rows.Count = .RowCount - 1 Then
                    'se hace el recorrido con cada uno de los registro del grid
                    Try
                        For j = 0 To .RowCount - 1
                            .FocusedRowHandle = j
                            CtrlForma.CargaAcumulados(.GetRowCellValue(.FocusedRowHandle, "Empleado"), .GetRowCellValue(.FocusedRowHandle, "Contrato"), .GetRowCellValue(.FocusedRowHandle, "salario"), .GetRowCellValue(.FocusedRowHandle, "AuxTrasporte"), .GetRowCellValue(.FocusedRowHandle, "DiasUltimoAno"), DatFechaACumulados.EditValue, .GetRowCellValue(.FocusedRowHandle, "FechaIngreso"), DatFechaRetiro.EditValue)
                            CtrlForma.Liquidar(.GetRowCellValue(.FocusedRowHandle, "Empleado"), .GetRowCellValue(.FocusedRowHandle, "Contrato"), .GetRowCellValue(.FocusedRowHandle, "salario"), .GetRowCellValue(.FocusedRowHandle, "AuxTrasporte"), DatFechaRetiro.EditValue, .GetRowCellValue(.FocusedRowHandle, "BasePrima"), .GetRowCellValue(.FocusedRowHandle, "DiasSemestre"), ChkPrima.Checked, .GetRowCellValue(.FocusedRowHandle, "BaseCesantias"), .GetRowCellValue(.FocusedRowHandle, "DiasAno"), .GetRowCellValue(.FocusedRowHandle, "BaseVacaciones"), .GetRowCellValue(.FocusedRowHandle, "DiasVacaciones"), .GetRowCellValue(.FocusedRowHandle, "BaseCesantiasAnt"), .GetRowCellValue(.FocusedRowHandle, "DiasUltimoAno"), ChkCesantiasAnt.Checked, ChkIndemnizacion.Checked, RgTipoLiq.SelectedIndex, .GetRowCellValue(.FocusedRowHandle, "DiasIndemnizacion"))
                        Next
                    Catch ex As Exception
                        Cl_Funciones.PararBarraProgreso()
                        Cl_FuncionesForms.MensajeCritico(ex.Message)
                    End Try
                Else
                    Cl_FuncionesForms.MensajeCritico("No se puede realizar el proceso, se ha eliminado algunos registros de la tabla")
                End If



            End With
            ''se valida que existan registros en la grit
            'If cmdDetalle.ds.Tables("TB1").Rows.Count > 0 Then
            '    For i = 0 To cmdDetalle.ds.Tables("TB1").Rows.Count - 1
            '        CtrlForma.Liquidar(cmdDetalle.ds.Tables("TB1").Rows(i)("Empleado"), cmdDetalle.ds.Tables("TB1").Rows(i)("Contrato"), cmdDetalle.ds.Tables("TB1").Rows(i)("salario"), cmdDetalle.ds.Tables("TB1").Rows(i)("AuxTrasporte"), DatFechaRetiro.EditValue, cmdDetalle.ds.Tables("TB1").Rows(i)("BasePrima"), cmdDetalle.ds.Tables("TB1").Rows(i)("DiasSemestre"), ChkPrima.Checked, cmdDetalle.ds.Tables("TB1").Rows(i)("BaseCesantias"), cmdDetalle.ds.Tables("TB1").Rows(i)("DiasAno"), cmdDetalle.ds.Tables("TB1").Rows(i)("BaseVacaciones"), cmdDetalle.ds.Tables("TB1").Rows(i)("DiasVacaciones"), cmdDetalle.ds.Tables("TB1").Rows(i)("BaseCesantiasAnt"), cmdDetalle.ds.Tables("TB1").Rows(i)("DiasUltimoAno"), ChkCesantiasAnt.Checked, ChkIndemnizacion.Checked, RgTipoLiq.SelectedIndex, cmdDetalle.ds.Tables("TB1").Rows(i)("DiasIndemnizacion"))
            '    Next

            'End If
            'paramos la barra de proceso 
            Cl_Funciones.PararBarraProgreso()
            CtrlForma.LeerDetalleLiquidacion(True)
            MostrarBotones(True)
        End If


    End Sub



    ''' <summary>
    ''' Evento al presionar el botón Imprimir, Pdf, Mail
    ''' </summary>
    Private Sub HgiImprimir_SelOpcion(ByVal IdOpcion As Integer) Handles HgiImprimir.SelOpcion
        Select Case IdOpcion
            Case 0
                ImprimirPlanilla()
            Case 1
                ImprimirPlanillaLote(IntFormato, 2, "")
            Case 2
                ImprimirPlanillaLote(IntFormato, 4, "")
        End Select
    End Sub

    Private Sub ImprimirPlanilla()
        Dim Destino As Integer
        'Verificar que el formato este cargado si no esperar a que se carge
        EstablecerFormato()
        Do While FormatoCargado = False
        Loop
        Dim ReporteW As New DevExpress.XtraReports.UI.XtraReport
        ReporteW = Reporte
        Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")
        Dim Informe As New Cl_Informes(Me)
        Try
            Informe.ImprimeDocumentoSinSubReporte(IntFormato, GetSqlImprimePlanilla("", False, False), ReporteW, False, 0, Destino, "", "3")
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub ImprimirPlanillaLote(PFormato As Integer, ByVal PDestino As Integer, ByVal PEmpleado As String)

        'Verificar que el formato este cargado si no esperar a que se carge
        EstablecerFormato()
        Do While FormatoCargado = False
        Loop
        Try

            Dim Informe As New Cl_Informes(Me)
            Dim i As Integer = 0
            Dim Ndoc As Integer = 0
            Dim SqlDoc(1) As String
            Dim Empleado As String
            Dim Strsql As String

            Dim ReporteW As New DevExpress.XtraReports.UI.XtraReport
            ReporteW = Reporte

            Select Case PDestino
                Case 2

                    Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Documentos ... " & vbCrLf
                Case 4

                    Strsql = "SELECT Distinct Identificacion, EmpleadoNombre, Mail FROM (" & GetSqlImprimePlanilla("", True, True) & ") T"
                    Cl_FuncionesBD.ValidaEmail(Strsql, 1)
                    Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Mensajes ... " & vbCrLf

            End Select

            Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

            Strsql = GetSqlImprimePlanilla("", True, False)

            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)
            Dim Envio As Integer
            Envio = Cl_FuncionesBD.GetCorreoEnvio
            Dim J As Integer
            J = 0
            Array.Resize(SqlDoc, Lector.Rows.Count)
            For J = 0 To Lector.Rows.Count - 1
                Empleado = CStr(Lector.Rows(J)("Empleado"))
                'SqlDoc(J) = GetSqlImprimePlanilla(Empleado)
                Strsql = GetSqlImprimePlanilla(Empleado, False, False)
                Informe.ImprimeDocumentoSinSubReporte(PFormato, Strsql, ReporteW, True, Envio, PDestino, Empleado, "3")
            Next J
            Cl_Funciones.PararBarraProgreso()

            Informe.FinalizaImpresionLote(PDestino, Envio)

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub

    Public Function GetSqlImprimePlanilla(ByVal PEmpleado As String, ByVal PbolResumen As Boolean, ByVal PBolValidaMail As Boolean) As String

        Try

            Return Cl_FuncionesFormatos.GetSqlLiquidacionDef(TblEmpleados, TblSucursal, TblCCosto, TblSubCCosto, True)

        Catch ex As Exception
            Return ""
        End Try
    End Function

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


            CtrlForma.Grabar(DatFechaRetiro.EditValue, DatUltimaAno.EditValue)

            CtrlForma.LeerDetalleLiquidacion(True)
            Cl_FuncionesForms.MensajeInforma("proceso terminado")
        Catch ex As Exception

        End Try


        MostrarBotones(False)
    End Sub


    Private Sub CmdAnular_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdAnular1.Click
        CtrlForma.Anular()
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

                CtrlForma.CargarValor(1, 0, cmdDetalle.ds.Tables("TB1").Rows(i)("Empleado"), cmdDetalle.ds.Tables("TB1").Rows(i)("DiasAno"), cmdDetalle.ds.Tables("TB1").Rows(i)("DiasVacaciones"))
                CtrlForma.CargarValor(2, 0, cmdDetalle.ds.Tables("TB1").Rows(i)("Empleado"), cmdDetalle.ds.Tables("TB1").Rows(i)("DiasAno"), cmdDetalle.ds.Tables("TB1").Rows(i)("DiasVacaciones"))
                CtrlForma.CargarValor(3, IntCargaVac, cmdDetalle.ds.Tables("TB1").Rows(i)("Empleado"), cmdDetalle.ds.Tables("TB1").Rows(i)("DiasAno"), cmdDetalle.ds.Tables("TB1").Rows(i)("DiasVacaciones"))
                CtrlForma.CargarValor(4, 0, cmdDetalle.ds.Tables("TB1").Rows(i)("Empleado"), cmdDetalle.ds.Tables("TB1").Rows(i)("DiasAno"), cmdDetalle.ds.Tables("TB1").Rows(i)("DiasVacaciones"))
                CtrlForma.CargarValor(5, 0, cmdDetalle.ds.Tables("TB1").Rows(i)("Empleado"), cmdDetalle.ds.Tables("TB1").Rows(i)("DiasAno"), cmdDetalle.ds.Tables("TB1").Rows(i)("DiasVacaciones"))
                CtrlForma.CargarValor(6, 0, cmdDetalle.ds.Tables("TB1").Rows(i)("Empleado"), cmdDetalle.ds.Tables("TB1").Rows(i)("DiasAno"), cmdDetalle.ds.Tables("TB1").Rows(i)("DiasVacaciones"))
                CtrlForma.CargarValor(7, 0, cmdDetalle.ds.Tables("TB1").Rows(i)("Empleado"), cmdDetalle.ds.Tables("TB1").Rows(i)("DiasAno"), cmdDetalle.ds.Tables("TB1").Rows(i)("DiasVacaciones"))
            Next

        End If

        Cl_Funciones.PararBarraProgreso()

        Return True



    End Function


    Private Sub CmdDatosEmpleado_Click(sender As Object, e As EventArgs) Handles CmdAcumulados.Click
        Try
            Dim j As Integer
            If DatFechaACumulados.Text = "" Then
                Cl_FuncionesForms.MensajeCritico("No se ha ingresado fecha para el calculo de acumulados.")
                Exit Sub
            End If

            Cl_Funciones.IniciarBarrarProgreso("Cargando Datos", True, False)
            With DgrDetalle.GridView1
                If cmdDetalle.ds.Tables("TB1").Rows.Count = .RowCount - 1 Then
                    'se hace el recorrido con cada uno de los registro del grid
                    Try
                        For j = 0 To .RowCount - 1
                            .FocusedRowHandle = j
                            CtrlForma.CargaAcumulados(.GetRowCellValue(.FocusedRowHandle, "Empleado"), .GetRowCellValue(.FocusedRowHandle, "Contrato"), .GetRowCellValue(.FocusedRowHandle, "salario"), .GetRowCellValue(.FocusedRowHandle, "AuxTrasporte"), .GetRowCellValue(.FocusedRowHandle, "DiasUltimoAno"), DatFechaACumulados.EditValue, .GetRowCellValue(.FocusedRowHandle, "FechaIngreso"), DatFechaRetiro.EditValue)
                        Next
                    Catch ex As Exception
                        Cl_Funciones.PararBarraProgreso()
                        Cl_FuncionesForms.MensajeCritico(ex.Message)
                    End Try
                Else
                    Cl_FuncionesForms.MensajeCritico("No se puede realizar el proceso, se ha eliminado algunos registros de la tabla")
                End If



            End With
            ''iniciamos la barra de proceso 
            'Cl_Funciones.IniciarBarrarProgreso("Cargando Datos", True, False)
            ''se valida que existan registros en la grit
            'If cmdDetalle.ds.Tables("TB1").Rows.Count > 0 Then
            '    For i = 0 To cmdDetalle.ds.Tables("TB1").Rows.Count - 1
            '        CtrlForma.CargaAcumulados(cmdDetalle.ds.Tables("TB1").Rows(i)("Empleado"), cmdDetalle.ds.Tables("TB1").Rows(i)("Contrato"), cmdDetalle.ds.Tables("TB1").Rows(i)("salario"), cmdDetalle.ds.Tables("TB1").Rows(i)("AuxTrasporte"), cmdDetalle.ds.Tables("TB1").Rows(i)("DiasUltimoAno"), DatFechaACumulados.EditValue, cmdDetalle.ds.Tables("TB1").Rows(i)("FechaIngreso"), DatFechaRetiro.EditValue)
            '    Next

            'End If
            CtrlForma.LeerDetalleLiquidacion(True)
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeSatisfactorio("Los acumulados fueron calculados correctamente.")
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Sub


    Private Sub CmdCargarEmpleados_Click(sender As Object, e As EventArgs) Handles CmdCargarEmpleados.Click
        CtrlForma.CargarEmpleados()
        CtrlForma.LeerDetalleLiquidacion(True)
    End Sub

    Private Sub DatFecRetiro_TeclaEnter_1(Sender As Object) Handles DatFechaRetiro.TeclaEnter
        Dim Mes As Integer
        Try
            If cmdDetalle.ds.Tables("TB1").Rows.Count = DgrDetalle.GridView1.RowCount - 1 Then
                'se valida que la grit tenga datos
                If cmdDetalle.ds.Tables("TB1").Rows.Count > 0 Then
                    'iniciamos la barra de proceso 
                    Cl_Funciones.IniciarBarrarProgreso("Cargando Datos", True, False)
                    'se hace el recorrido de la grit calculando los dias de cada empleado
                    For i = 0 To cmdDetalle.ds.Tables("TB1").Rows.Count - 1
                        CtrlForma.calculadias(cmdDetalle.ds.Tables("TB1").Rows(i)("Empleado"), cmdDetalle.ds.Tables("TB1").Rows(i)("Contrato"), cmdDetalle.ds.Tables("TB1").Rows(i)("TipoContrato"), cmdDetalle.ds.Tables("TB1").Rows(i)("salario"), cmdDetalle.ds.Tables("TB1").Rows(i)("FechaIngreso"), DatFechaRetiro.EditValue, cmdDetalle.ds.Tables("TB1").Rows(i)("DiasLaborados"), cmdDetalle.ds.Tables("TB1").Rows(i)("DiasAno"), cmdDetalle.ds.Tables("TB1").Rows(i)("DiasVacaciones"), cmdDetalle.ds.Tables("TB1").Rows(i)("DiasSemestre"), cmdDetalle.ds.Tables("TB1").Rows(i)("DiasIndemnizacion"))
                    Next
                    Cl_Funciones.PararBarraProgreso()
                    CtrlForma.LeerDetalleLiquidacion(True)

                    Mes = Month(DatFechaRetiro.EditValue) - 1
                    If Mes = 0 Then
                        'Mes = 1
                    End If


                    DatFechaACumulados.Text = Cl_FuncionesFecha.UltimaFechaMes(Mes, True)
                End If
            Else
                Cl_FuncionesForms.MensajeCritico("No se puede realizar el proceso, se ha eliminado algunos registros de la tabla")

            End If
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
        End Try
    End Sub

    Private Sub DgrDetalle_KeyDown(sender As Object, e As KeyEventArgs) Handles DgrDetalle.KeyDown

    End Sub
End Class