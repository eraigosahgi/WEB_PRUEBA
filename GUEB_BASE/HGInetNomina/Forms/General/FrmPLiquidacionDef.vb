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


Public Class FrmPLiquidacionDef
    Inherits DevExpress.XtraEditors.XtraForm
    Dim FuncionesBd As New Cl_FuncionesBD(Me)
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim CmdVacaciones As Cl_EjecutarSQL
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
    Dim DatFechaRetiroCal As Date
    Dim DatIFechaUAno As Date
    Dim DatFFechaUAno As Date
    Dim CmdLiqDef As Cl_EjecutarSQL
    Dim CmdPrestamos As Cl_EjecutarSQL

    'impresion

    Public Reporte As XtraReport
    Public Destino As Integer
    Public IntFormato As Integer
    Public FormatoCargado As Boolean = False
    Public trd As Thread
    'Public IntTipoFormato As Integer
    Public SeparaDoc As Boolean

    Public Sub New()
        InitializeComponent()
    End Sub


    Private Sub FrmMControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        'DatFechaAF1.EditValue = Cl_VariablesGlobales.AgnoActual & "-" & Cl_VariablesGlobales.MesActual & "-01"

        'DatFecRetiro1.EditValue = Now.Date
        'DatUltimaNomina.EditValue = Now.Date
        'TxtOtros.Text = 0
        'TxtDeducciones.Text = 0

        'CambiaMeses()
        'DatFecRetiro1.Text = ""
        EstablecerFormato()


    End Sub







    Private Sub CmdLiquidar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdLiquidar1.Click
        Liquidar()
        MostrarBotones(True)
    End Sub




    Private Sub Liquidar()
        Dim MintTotal As Double
        Dim PIntDiasCes As Integer
        Dim PintBaseCes As Double
        Dim PIntDiasCesAnt As Integer
        Dim PintBaseCesAnt As Double
        Dim PintBaseVac As Double
        Dim PintBasePri As Double
        Dim TipoCotizante As String
        Dim MintBasicoAnt As Double
        Try

            TipoCotizante = Cl_FuncionesBD.GetEmpleadoContratoCampoString(TblEmpleado.TxtClave.Text, TxtContrato.EditValue, "StrTipoCotizante")


            MintPromedioPri = CInt(TxtPromedioPrima.Text)
            MintPromedioCes = CDbl(TxtPromedioCes.Text)
            MintPromedioVac = CInt(TxtPromedioVac.Text)
            MintPromedioCesAnt = CInt(TxtPromedioCesAnt.Text)


            StrIndemnizacion = ""
            'TxtDiasI.Text = 0
            TxtIndemnizacion.Text = 0
            If ChkIndemnizacion.Checked Then
                Liquidaindemnizacion()
            End If
            If ChkSalario.Checked Then
                Liquidasalario()
            Else
                TxtSalarios.Text = 0
            End If
            PIntDiasCes = CDbl(TxtDiasAno.Text)
            PIntDiasCesAnt = 0
            If ChkCesantiasAnt.Checked Then
                PIntDiasCesAnt = TxtDiasUltAno.EditValue - PIntDiasCes
                PIntDiasCesAnt = TxtDiasUltAno.EditValue
            End If

            If RgTipoLiq.SelectedIndex = 0 Then
                MintBasicoAnt = Cl_FuncionesBD.GetSalarioEmpleado(TblEmpleado.TxtClave.Text, Cl_VariablesGlobales.AgnoActual - 1, Cl_FuncionesBD.GetEmpresaCampoInteger("IntPeriodosNom"))
                If Cl_FuncionesBD.GetEmpleadoCampoByte(TblEmpleado.TxtClave.Text, "IntPagaTransporte") = 1 Then
                    If MintBasico > (Cl_VariablesGlobalesNomina.GintSalarioMinimo * 2) Then
                        PintBaseCes = MintBasico
                    Else
                        PintBaseCes = MintBasico + MintAuxTTe
                    End If

                    If MintBasicoAnt > 0 Then

                        PintBaseCesAnt = MintBasicoAnt + MintAuxTTeAnt
                    Else
                        Dim a As String = "El empleado no tiene liquidación en el ultimo periodo del año Anterior" & vbCrLf
                        a = a & "Desea Reajustarlo?" & vbCrLf

                        'Se agrega línea para parar barra de progreso.
                        Cl_Funciones.PararBarraProgreso()

                        If MsgBox(a, vbYesNo) = vbYes Then
                            PintBaseCesAnt = PintBaseCes
                        Else
                            PintBaseCesAnt = 0
                        End If


                    End If

                Else
                    PintBaseCes = MintBasico
                    If MintBasicoAnt > 0 Then
                        PintBaseCesAnt = MintBasicoAnt
                    Else
                        Dim a As String = "El empleado no tiene liquidación en el ultimo periodo del año Anterior" & vbCrLf
                        a = a & "Desea Reajustarlo?" & vbCrLf

                        'Se agrega línea para parar barra de progreso.
                        Cl_Funciones.PararBarraProgreso()

                        If MsgBox(a, vbYesNo) = vbYes Then
                            PintBaseCesAnt = MintBasico
                        Else
                            PintBaseCesAnt = 0
                        End If
                    End If

                End If
            Else
                PintBaseCes = MintPromedioCes
                PintBaseCesAnt = MintPromedioCesAnt
            End If

            If ChkPrima.Checked Then
                If RgTipoLiq.SelectedIndex = 0 Then
                    If Cl_FuncionesBD.GetEmpleadoCampoByte(TblEmpleado.TxtClave.Text, "IntPagaTransporte") = 1 Then
                        If MintBasico > (Cl_VariablesGlobalesNomina.GintSalarioMinimo * 2) Then
                            PintBasePri = MintBasico
                        Else
                            PintBasePri = (MintBasico + MintAuxTTe)
                        End If

                    Else
                        PintBasePri = (MintBasico)
                    End If
                Else
                    PintBasePri = (MintPromedioPri)

                End If
            Else
                PintBasePri = 0
            End If

            If Cl_FuncionesBD.GetRegimenLabCampoByte(Regimen, "IntCesantias") = 0 Then
                PintBaseCes = 0
                PintBaseCesAnt = 0
            End If
            If TipoCotizante = 12 Or TipoCotizante = 19 Then
                PintBaseCes = 0
                PintBaseCesAnt = 0
            End If
            If Cl_FuncionesBD.GetEmpleadoCampoByte(TblEmpleado.TxtClave.Text, "IntSalarioIntegral") = 1 Then
                PintBaseCes = 0
                PintBaseCesAnt = 0
                PintBasePri = 0

            End If

            'Strsql = "UPDATE TblAcumulado SET IntDiasLaborados = (IntDiasF / 360) * tblregimenLab.intdiascesantias" & vbCrLf


            'TxtCesantias.EditValue = PintBaseCes * PIntDiasCes / 360

            TxtCesantias.EditValue = (PintBaseCes / 30) * (PIntDiasCes / 360) * Cl_FuncionesBD.GetRegimenLabCampoInteger(Cl_FuncionesBD.GetEmpleadoCampoString(TblEmpleado.TxtClave.Text, "IntRegimen"), "IntDiasCesantias")
            TxtCesantias.EditValue = TxtCesantias.EditValue - TxtAnticipoCes.EditValue
            StrCesantias = "= " & Format(PintBaseCes, "#,###") & " / 30 * (" & PIntDiasCes & " / 360) * " & Cl_FuncionesBD.GetRegimenLabCampoInteger(Cl_FuncionesBD.GetEmpleadoCampoString(TblEmpleado.TxtClave.Text, "IntRegimen"), "IntDiasCesantias")

            'TxtCesantiasAnt.Text = Format(PintBaseCesAnt * PIntDiasCesAnt1 / 360, "#,###")

            TxtCesantiasAnt.EditValue = (PintBaseCesAnt / 30) * (PIntDiasCesAnt / 360) * Cl_FuncionesBD.GetRegimenLabCampoInteger(Cl_FuncionesBD.GetEmpleadoCampoString(TblEmpleado.TxtClave.Text, "IntRegimen"), "IntDiasCesantias")
            TxtCesantiasAnt.EditValue = TxtCesantiasAnt.EditValue - TxtAnticipoAntCes.EditValue
            StrCesantiasAnt = "= " & Format(PintBaseCesAnt, "#,###") & " / 30 * (" & PIntDiasCesAnt & " / 360) * " & Cl_FuncionesBD.GetRegimenLabCampoInteger(Cl_FuncionesBD.GetEmpleadoCampoString(TblEmpleado.TxtClave.Text, "IntRegimen"), "IntDiasCesantias")
            If ChkCesantiasAnt.Checked = False Then
                TxtCesantiasAnt.EditValue = 0
                StrCesantiasAnt = ""
            End If
            TxtIntereses.Text = Format(TxtCesantias.EditValue * 0.12 * PIntDiasCes / 360, "#,###")
            Try
                TxtIntereses.EditValue = TxtIntereses.EditValue - TxtAnticipoIntCes.EditValue
            Catch ex As Exception
                TxtIntereses.EditValue = 0
            End Try

            StrIntCesantias = "= " & Format(TxtCesantias.EditValue, "#,###") & " * 0.12 * (" & PIntDiasCes & " / 360)"

            TxtInteresesAnt.EditValue = Format(CInt(TxtCesantiasAnt.Text) * 0.12 * PIntDiasCesAnt / 360, "#,###")
            TxtInteresesAnt.EditValue = Format(CInt(TxtInteresesAnt.Text)) - TxtAnticipoAntIntCes.EditValue
            StrIntCesantiasAnt = "= " & Format(CInt(TxtCesantiasAnt.Text), "#,###") & " * 0.12 * (" & PIntDiasCesAnt & " / 360)"
            If ChkIntCesantiasAnt.Checked = False Then
                TxtInteresesAnt.EditValue = 0
                StrIntCesantiasAnt = ""
            End If


            If RgTipoLiq.SelectedIndex = 0 Then
                PintBaseVac = MintBasico
            Else
                PintBaseVac = MintPromedioVac

            End If
            If TipoCotizante = 12 Or TipoCotizante = 19 Then
                PintBaseVac = 0
            End If

            TxtVacaciones.EditValue = PintBaseVac / 2 * CInt(TxtDiasVacaciones.Text) / 360
            StrVacaciones = "= (" & Format(PintBaseVac, "#,###") & " / 2) * (" & TxtDiasVacaciones.Text & " / 360)"

            If Cl_FuncionesBD.GetRegimenLabCampoByte(Cl_FuncionesBD.GetEmpleadoCampoString(TblEmpleado.TxtClave.Text, "IntRegimen"), "IntPrimaServicios") = 0 Then
                PintBasePri = 0
            End If
            If TipoCotizante = 12 Or TipoCotizante = 19 Then
                PintBasePri = 0
            End If
            TxtPrima.Text = Format(PintBasePri / 2 * Val(TxtDiasSem.Text) / 180, "#,###")
            StrPrima = "= (" & Format(PintBasePri, "#,###") & " / 2) * (" & TxtDiasSem.Text & " / 180)"
            TxtSalarios.Text = Format(CInt(TxtSalarios.Text), "#,###")
            TxtIndemnizacion.Text = Format(CDbl(TxtIndemnizacion.Text), "#,###")

            'Se agregan siguientes dos líneas que estaban en Grabar.
            TxtOtros.EditValue = Cl_FuncionesBD.GetLiqDefTotal(TblEmpleado.TxtClave.Text, PBytContrato, 1)
            TxtDeducciones.EditValue = Cl_FuncionesBD.GetLiqDefTotal(TblEmpleado.TxtClave.Text, PBytContrato, 2)

            'Se descomenta línea TxtOtros y se saca CDbl a TxtOtros.Text.
            'TxtOtros.Text = Format(TxtOtros.Text, "#,###")

            'Se saca el CDbl para el TxtDeducciones.Text.
            'TxtDeducciones.Text = Format(TxtDeducciones.Text, "#,###")

            StrOtrosPagos = TxtStrOtrosPagos.Text
            StrDeducciones = TxtStrDeducciones.Text
            MintTotal = TxtCesantias.EditValue + CDbl(TxtIntereses.Text) + CDbl(TxtCesantiasAnt.Text) + TxtInteresesAnt.EditValue + TxtVacaciones.EditValue + CDbl(TxtPrima.Text) + CDbl(TxtSalarios.Text) + CDbl(TxtIndemnizacion.Text) + CDbl(TxtOtros.Text) - CDbl(TxtDeducciones.Text)
            TxtTotal.Text = MintTotal




        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub

    Private Sub TblEmpleado_TeclaEnter(ByVal Sender As Object) Handles TblEmpleado.TeclaEnter
        If Cl_FuncionesBD.GetEmpleadoCampoInteger(TblEmpleado.TxtClave.Text, "IntEmpresaE") <> Cl_VariablesGlobales.EmpresaActual Then
            Cl_FuncionesForms.MensajeInforma("El empleado no pertenece a la empresa actual")
            TblEmpleado.TxtClave.Text = ""
            TblEmpleado.Focus()
        Else
            PBytContrato = Cl_FuncionesBD.GetEmpleadoCampoByte(TblEmpleado.TxtClave.Text, "IntContratoActual")
            TxtContrato.Text = PBytContrato
            DatosEmpleado()
            GetPrestamos()
            GetOtrosPagosYDed()
        End If


    End Sub
    Private Sub TxtContrato_TeclaEnter(ByVal Sender As Object) Handles TxtContrato.TeclaEnter

        DatosEmpleado()

    End Sub

    ''' <summary>
    ''' Evento al presionar el botón Imprimir, Pdf, Mail
    ''' </summary>
    Private Sub HgiImprimir_SelOpcion(ByVal IdOpcion As Integer) Handles CmdImprimir.SelOpcion
        Select Case IdOpcion
            Case 0
                ImprimirPlanilla()
            Case 1
                ImprimirPlanillaLote(IntFormato, 2, TblEmpleado.TxtClave.Text)
            Case 2
                ImprimirPlanillaLote(IntFormato, 4, TblEmpleado.TxtClave.Text)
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
            Dim Tabla1 As New HgiComboTabla
            Tabla1.TxtClave.Text = "*"

            Return Cl_FuncionesFormatos.GetSqlLiquidacionDef(TblEmpleado, Tabla1, Tabla1, Tabla1)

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


    Private Sub DatosEmpleado()
        Try



            Cl_Funciones.IniciarBarrarProgreso("Cargando Datos", True, False)
            TxtBasico.EditValue = 0
            TxtCesantias.EditValue = 0
            TxtIntereses.EditValue = 0
            TxtCesantiasAnt.EditValue = 0
            TxtInteresesAnt.EditValue = 0
            TxtIndemnizacion.EditValue = 0
            TxtOtros.EditValue = 0
            TxtDeducciones.EditValue = 0
            TxtTotal.EditValue = 0
            TxtPrima.EditValue = 0
            TxtVacaciones.EditValue = 0

            TxtPromedioCes.EditValue = 0
            TxtPromedioCesAnt.EditValue = 0
            TxtPromedioPrima.EditValue = 0
            TxtPromedioVac.EditValue = 0
            PBytContrato = CByte(TxtContrato.Text)
            Regimen = Cl_FuncionesBD.GetEmpleadoCampoString(TblEmpleado.TxtClave.Text, "IntRegimen")

            DatFechaIngreso.EditValue = Cl_FuncionesBD.GetEmpleadoContratoCampoDate(TblEmpleado.TxtClave.Text, PBytContrato, "DatFecIngreso")
            MintBasico = Cl_FuncionesBD.GetEmpleadoContratoCampoDouble(TblEmpleado.TxtClave.Text, PBytContrato, "IntSalarioActual")
            TxtBasico.Text = MintBasico
            If Cl_FuncionesBD.GetEmpleadoCampoByte(TblEmpleado.TxtClave.Text, "IntPagaTransporte") = 1 Then
                TxtAuxTransporte.Text = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntSubTransporte")
                MintAuxTTeAnt = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual - 1, "IntSubTransporte")
            Else
                TxtAuxTransporte.Text = 0
            End If
            MintAuxTTe = CDbl(TxtAuxTransporte.Text)


            MostrarBotones(False)
            If PLiquidado Then
                DatosLiquidacion()
            Else
                DatFecRetiro.Focus()
            End If

            'If Cl_FuncionesBD.GetEmpleadoContratoCampoByte(TblEmpleado.TxtClave.Text, PBytContrato, "IntEstado") = 0 Then
            '    PLiquidado = True
            '    DatosLiquidacion()
            'Else
            '    PLiquidado = False
            '    DatFecRetiro.Focus()
            'End If


            Cl_Funciones.PararBarraProgreso()

        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_Funciones.DesplegarError(ex)

        End Try

    End Sub

    Private Sub CargaAcumulados(ByVal PCalculaMeses As Boolean)
        Try



            Cl_Funciones.IniciarBarrarProgreso("Cargando Datos", True, False)
            'calculadias()

            If DatFecRetiro.Text <> "" Then
                DatosCesantias(0)
                If TxtDiasUltAno.EditValue > 0 Then
                    DatosCesantiasAnt(0)
                End If
                DatosVacaciones(0)
                DatosPrima(0)
            End If
            'Después evaluar DatosCesantias, DatosCesantiasAnt, DatosVacaciones y DatosPrima vuelve a iniciar barra de progreso.
            Cl_Funciones.IniciarBarrarProgreso("Cargando Datos", True, False)




            GetOtrosPagosYDed()
            Cl_Funciones.PararBarraProgreso()

        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_Funciones.DesplegarError(ex)

        End Try
    End Sub

    Private Sub GetOtrosPagosYDed()

        CmdLiqDef = New Cl_EjecutarSQL(1)
        Dim Strsql As String
        Try
            Strsql = "select StrEmpleado as Empleado" & vbCrLf
            Strsql += ",IntContrato as Contrato" & vbCrLf
            Strsql += ",StrConcepto as Concepto" & vbCrLf
            Strsql += ",IntDocumento as Documento" & vbCrLf
            Strsql += ",IntValor as Valor" & vbCrLf


            Strsql += "From TblLiqDef" & vbCrLf
            Strsql += "where StrEmpleado = '" & TblEmpleado.TxtClave.Text & "'" & vbCrLf
            Strsql += "And IntContrato = " & TxtContrato.EditValue & vbCrLf
            Strsql += "order by StrConcepto desc"
            With DgrLiqDef

                .DataSource = Nothing
                .DataSource = CmdLiqDef.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
                CmdLiqDef.ds.Tables(0).Columns("Empleado").DefaultValue = TblEmpleado.TxtClave.Text
                CmdLiqDef.ds.Tables(0).Columns("Contrato").DefaultValue = TxtContrato.EditValue

                .GridView1.Columns("Empleado").Visible = False
                .GridView1.Columns("Contrato").Visible = False
                .GridView1.Columns("Concepto").Tag = "TblConceptosNom"


                DgrLiqDef.Formatogrid(False)
                DgrLiqDef.AltoAnchoGrid(333, 333, 4)
                .PonerFormatoColumna("Valor", Cl_VariablesGlobales.RePFormatoValorTot)

                '.GridView1.Columns("Disfrutados").Width = 70
                '.GridView1.Columns("Compensados").Width = 70

            End With
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try

    End Sub
    Private Sub DatosCesantias(ByVal BytRecDias As Byte)
        Try

            Dim PDatFechaI As Date
            Dim PDatFechaF As Date
            Dim PbytMeses As Integer
            Dim DiasTrabajo As Integer

            PbytMeses = TxtMesesCes.EditValue

            PDatFechaF = DatFechaAC.DateTime
            PDatFechaI = Cl_FuncionesFecha.Restames(PDatFechaF, PbytMeses)

            ''Valida que la fecha inicial de las cesantias no sea inferior al 31 de Diciembre
            If PDatFechaI <= Year(PDatFechaI) & "-12-31" Then
                PDatFechaI = Year(PDatFechaF) & "-01-01"
            End If

            DiasTrabajo = Cl_FuncionesFecha.DiasEntreFechas(DatFechaIngreso.EditValue, PDatFechaF, 1)
            If (PbytMeses * 30) > DiasTrabajo Then

                PDatFechaI = Me.DatFechaIngreso.EditValue
            End If

            Ctrl_GeneralNomina.LeerAcumuladosLiquidacion(TblEmpleado, PBytContrato, False, 0, 1, PDatFechaI, PDatFechaF, True, 1)


            MintPromedioCes = Cl_FuncionesBD.GetAcumuladoCampoDouble(TblEmpleado.TxtClave.Text, PBytContrato, "IntValor1")
            If MintPromedioCes < Cl_VariablesGlobalesNomina.GintSalarioMinimo Then
                a = "Acumulado de Cesantias es Inferior al Salario mínimo" & vbCrLf
                a = a & "Desea Reajustarlo?" & vbCrLf

                'Se agrega línea para parar barra de progreso.
                Cl_Funciones.PararBarraProgreso()

                If MsgBox(a, vbYesNo) = vbYes Then
                    MintPromedioCes = Cl_VariablesGlobalesNomina.GintSalarioMinimo
                End If

            End If
            If Cl_FuncionesBD.GetEmpresaCampoByte("IntCesantiasAuxTte") Then
                MintPromedioCes = MintPromedioCes + MintAuxTTe
            End If
            TxtPromedioCes.EditValue = MintPromedioCes
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub

    Private Sub DatosLiquidacion()
        Try


            'If Len(Cl_FuncionesBD.GetEmpleadoContratoCampoDate(TblEmpleado.TxtClave.Text, PBytContrato, "DatFecRetiro")) = 0 Then
            DatFecRetiro.EditValue = Cl_FuncionesBD.GetEmpleadoContratoCampoDate(TblEmpleado.TxtClave.Text, PBytContrato, "DatFecRetiro")
            DatFechaAC.EditValue = DatFecRetiro.EditValue
            'End If
            DatUltimaNomina.EditValue = Cl_FuncionesBD.GetEmpleadoContratoCampoDate(TblEmpleado.TxtClave.Text, PBytContrato, "DatLiqUltimaNomina")
            calculadias(ChkDiasLaborados.Checked)
            TxtCesantias.EditValue = Cl_FuncionesBD.GetEmpleadoContratoCampoDouble(TblEmpleado.TxtClave.Text, PBytContrato, "IntLiqCesantias")
            TxtIntereses.Text = Cl_FuncionesBD.GetEmpleadoContratoCampoDouble(TblEmpleado.TxtClave.Text, PBytContrato, "IntLiqIntCesantias")
            TxtCesantiasAnt.Text = Cl_FuncionesBD.GetEmpleadoContratoCampoDouble(TblEmpleado.TxtClave.Text, PBytContrato, "IntLiqCesantiasAnt")
            TxtInteresesAnt.EditValue = Cl_FuncionesBD.GetEmpleadoContratoCampoDouble(TblEmpleado.TxtClave.Text, PBytContrato, "IntLiqIntCesantiasAnt")


            TxtVacaciones.EditValue = Cl_FuncionesBD.GetEmpleadoContratoCampoDouble(TblEmpleado.TxtClave.Text, PBytContrato, "IntLiqVacaciones")
            TxtPrima.Text = Cl_FuncionesBD.GetEmpleadoContratoCampoDouble(TblEmpleado.TxtClave.Text, PBytContrato, "IntLiqPrima")
            TxtSalarios.Text = Cl_FuncionesBD.GetEmpleadoContratoCampoDouble(TblEmpleado.TxtClave.Text, PBytContrato, "IntLiqSalariosXPagar")
            TxtIndemnizacion.Text = Cl_FuncionesBD.GetEmpleadoContratoCampoDouble(TblEmpleado.TxtClave.Text, PBytContrato, "IntLiqIndemnizacion")
            TxtOtros.Text = Cl_FuncionesBD.GetEmpleadoContratoCampoDouble(TblEmpleado.TxtClave.Text, PBytContrato, "IntLiqOtrosPagos")
            TxtDeducciones.Text = Cl_FuncionesBD.GetEmpleadoContratoCampoDouble(TblEmpleado.TxtClave.Text, PBytContrato, "IntLiqDeducciones")

            TxtStrOtrosPagos.Text = Cl_FuncionesBD.GetEmpleadoContratoCampoString(TblEmpleado.TxtClave.Text, PBytContrato, "StrOtrosPagos")
            TxtStrDeducciones.Text = Cl_FuncionesBD.GetEmpleadoContratoCampoString(TblEmpleado.TxtClave.Text, PBytContrato, "StrDeducciones")

            TxtTotal.Text = Cl_FuncionesBD.GetEmpleadoContratoCampoDouble(TblEmpleado.TxtClave.Text, PBytContrato, "IntLiqPago")
            TxtMotivoRetiro.Text = Cl_FuncionesBD.GetEmpleadoContratoCampoString(TblEmpleado.TxtClave.Text, PBytContrato, "StrMotivoRetiro")
            DatUltimaAno.EditValue = Cl_FuncionesBD.GetEmpleadoContratoCampoDate(TblEmpleado.TxtClave.Text, PBytContrato, "DatInicioAno")
        Catch ex As Exception

        End Try
    End Sub


    Private Sub calculadias(ByVal BolCalDiasSLN As Boolean)
        On Error Resume Next
        Dim TipoContrato As Byte
        Dim MintDiasVac As Integer
        Dim SuperaSalario As Byte
        Dim MintDiasSLN As Integer
        Dim MintDiasUltAno As Integer = 0
        Dim MintDiasUlAnoSLN As Integer = 0
        'Dim MintDias1 As Integer
        'Dim MintDiasNom1 As Integer



        'Dim MintDiasI As Double
        If (DatFecRetiro.DateTime.Date.Day) = "31" Then
            DatFechaRetiroCal = Year(DatFecRetiro.DateTime.Date) & "-" & Month(DatFecRetiro.DateTime.Date) & "- 30"
        Else
            DatFechaRetiroCal = DatFecRetiro.DateTime.Date
        End If

        DatIFechaUAno = DatFechaIngreso.DateTime.Date
        DatFFechaUAno = Year(DatFechaRetiroCal) - 1 & "-12-31"

        If Year(DatFechaIngreso.DateTime.Date) < (Year(DatFechaRetiroCal) - 1) Then
            DatIFechaUAno = Year(DatFechaRetiroCal) - 1 & "-01-01"


        End If


        MintDiasUltAno = Cl_FuncionesFecha.DiasEntreFechasMes(DatIFechaUAno, DatFFechaUAno, 0)
        If MintDiasUltAno < 0 Then
            MintDiasUltAno = 0
        End If


        'TxtDiasAno1.Text = Cl_FuncionesFecha.DiasEntreFechasMes(DatFechaAno1, DatFecRetiro.DateTime.Date, 1)
        If BolCalDiasSLN Then
            ' se consultan los dias generales  de sln del empleado
            MintDiasSLN = Cl_FuncionesBD.GetDiasSlNEmpleado(TblEmpleado.TxtClave.Text, TxtContrato.Text, DatFechaIngreso.DateTime.Date, DatFechaRetiroCal, 0)
            'se consultan los dias de sln en el ultimo año para restarlos 
            MintDiasUlAnoSLN = Cl_FuncionesBD.GetDiasSlNEmpleado(TblEmpleado.TxtClave.Text, TxtContrato.Text, DatFechaIngreso.DateTime.Date, DatFechaRetiroCal, 1)
        End If

        TxtDias.Text = Cl_FuncionesFecha.DiasEntreFechasMes(DatFechaIngreso.DateTime.Date, DatFechaRetiroCal, 1) - MintDiasSLN

        TxtDiasAno.Text = DiasAno(DatFechaRetiroCal) - MintDiasUlAnoSLN
        MintDiasVac = Cl_FuncionesFecha.DiasEntreFechasMes(DatFechaIngreso.DateTime.Date, DatFechaRetiroCal, 1) - (Cl_FuncionesBD.GetVacacionesDiasDisFrutados(TblEmpleado.TxtClave.Text, CInt(TxtContrato.Text)) * 360 / 15) - MintDiasSLN
        If MintDiasVac < 0 Then
            MintDiasVac = 0
        End If

        TxtDiasVacaciones.Text = MintDiasVac


        TxtDiasSem.Text = DiasSem(DatFechaRetiroCal, BolCalDiasSLN)
        TxtDiasUltAno.EditValue = MintDiasUltAno
        TxtDiasNomina.Text = Cl_FuncionesFecha.DiasEntreFechasMes(Me.DatUltimaNomina.DateTime.Date, DatFechaRetiroCal, 0)

        'If PCalculaMeses Then
        'Calculameses()

        'End If
        TipoContrato = Cl_FuncionesBD.GetEmpleadoContratoCampoByte(TblEmpleado.TxtClave.Text, PBytContrato, "IntTipoContrato")
        'Segun el Articulo 63 valida si el empleado gana un salario mayor o igual a 10 salarios minimos
        If MintBasico >= (Cl_VariablesGlobalesNomina.GintSalarioMinimo * 10) Then
            SuperaSalario = 1
        Else
            SuperaSalario = 0
        End If
        Select Case TipoContrato
            Case 1, 4
                TxtDiasI.Text = Math.Round(DiasLiquidaindemnizacionCTI(SuperaSalario))
            Case 2
                TxtDiasI.Text = Math.Round(DiasLiquidaindemnizacionCTF())
        End Select



    End Sub
    Private Function FechaAno(PFecha) As Date
        Dim Fecha As Date
        Fecha = Year(PFecha) & "-01-01"
        If Fecha < DatFechaIngreso.DateTime.Date Then
            Fecha = DatFechaIngreso.DateTime.Date



        End If
        FechaAno = Fecha


    End Function

    Private Function DiasAno(ByVal PFecha As Date) As Integer
        Dim MintDiasAno As Integer
        Dim PFechaAno As Date
        PFechaAno = FechaAno(DatFecRetiro.DateTime.Date)
        MintDiasAno = Cl_FuncionesFecha.DiasEntreFechasMes(PFechaAno, PFecha, 1)
        DiasAno = MintDiasAno
    End Function
    Private Function DiasSem(ByVal PFecha As Date, ByVal BolCalDiasSLN As Boolean) As Integer
        Dim MintDiasSem As Integer
        Dim PFechaSem As Date
        Dim tipo As Integer
        Dim DiasSLNSem As Integer = 0

        If Month(DatFecRetiro.DateTime.Date) > 6 Then
            PFechaSem = Year(DatFecRetiro.DateTime.Date) & "-07-01"
            tipo = 2
        Else
            PFechaSem = Year(DatFecRetiro.DateTime.Date) & "-01-01"
            tipo = 3
        End If
        If PFechaSem < DatFechaIngreso.DateTime.Date Then
            PFechaSem = DatFechaIngreso.DateTime.Date
        End If
        MintDiasSem = Cl_FuncionesFecha.DiasEntreFechasMes(PFechaSem, PFecha, 1)
        If MintDiasSem > 180 Then
            MintDiasSem = MintDiasSem - 180
        End If
        'se valida si tiene el parametro activo para restar los dias de sln del empleado
        If BolCalDiasSLN Then
            DiasSLNSem = Cl_FuncionesBD.GetDiasSlNEmpleado(TblEmpleado.TxtClave.Text, TxtContrato.Text, DatFechaIngreso.DateTime.Date, DatFecRetiro.DateTime.Date, tipo)
        End If

        DiasSem = MintDiasSem - DiasSLNSem

    End Function
    Private Sub Calculameses()
        Dim PbytMesesCal As Byte
        Dim Dias As Integer
        Try
            Dias = DiasAno(DatFechaAC.EditValue)

            PbytMesesCal = Cl_FuncionesValores.RedondearABase(Dias / 30, 1, 2)
            If PbytMesesCal = 0 Then
                PbytMesesCal = 1
            End If
            TxtMesesCes.Text = PbytMesesCal


            PbytMesesCal = Cl_FuncionesFecha.MesesEntreFechas(Me.DatFechaIngreso.EditValue, DatFechaAC.EditValue, False)
            If PbytMesesCal = 0 Then
                PbytMesesCal = 1
            End If
            If PbytMesesCal > 12 Then
                PbytMesesCal = 12
            End If
            TxtMesesVac.Text = PbytMesesCal

            Dias = DiasSem(DatFechaAC.EditValue, ChkDiasLaborados.Checked)

            PbytMesesCal = Cl_FuncionesValores.RedondearABase(Dias / 30, 1, 2)
            If PbytMesesCal = 0 Then
                PbytMesesCal = 1
            End If
            TxtMesesPri.Text = PbytMesesCal

        Catch ex As Exception
            Cl_Funciones.IgnorarError(ex)
        End Try

    End Sub


    Private Sub DatRetiro_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DatFecRetiro.EditValueChanged
        calculadias(ChkDiasLaborados.Checked)

    End Sub

    Private Sub DatUltimaNomina_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DatUltimaNomina.EditValueChanged
        calculadias(ChkDiasLaborados.Checked)
    End Sub
    Private Sub DatosCesantiasAnt(ByVal BytRecDias As Byte)
        Try


            Dim PDatFechaI As Date
            Dim PDatFechaF As Date
            Dim PbytMeses As Integer
            Dim Pmes As Integer
            Dim PAno As Integer

            PAno = DatFecRetiro.DateTime.Year - 1
            PDatFechaF = PAno & "-12-31"

            PbytMeses = TxtMesesCes.EditValue
            'Se modifica con valor por 11 por normatividad para que tome todo el año.
            PbytMeses = 11
            If PbytMeses < 0 Then
                PbytMeses = 0
            End If

            Pmes = PDatFechaF.Month - PbytMeses
            PDatFechaI = PAno & "-" & Pmes & "-01"
            If PDatFechaI < DatFechaIngreso.EditValue Then
                PDatFechaI = DatFechaIngreso.EditValue
            End If
            Ctrl_GeneralNomina.LeerAcumuladosLiquidacion(TblEmpleado, PBytContrato, False, 0, 1, PDatFechaI, PDatFechaF, True, 1)
            MintPromedioCesAnt = Cl_FuncionesBD.GetAcumuladoCampoDouble(TblEmpleado.TxtClave.Text, PBytContrato, "IntValor1")
            If MintPromedioCesAnt < Cl_VariablesGlobalesNomina.GintSalarioMinimo Then
                a = "Acumulado de Cesantias del Año anterior es Inferior al Salario mínimo" & vbCrLf
                a = a & "Desea Reajustarlo?" & vbCrLf

                'Se agrega línea para parar barra de progreso.
                Cl_Funciones.PararBarraProgreso()

                If MsgBox(a, vbYesNo) = vbYes Then
                    MintPromedioCesAnt = Cl_VariablesGlobalesNomina.GintSalarioMinimo
                End If
            End If
            If Cl_FuncionesBD.GetEmpresaCampoByte("IntCesantiasAuxTte") Then
                MintPromedioCesAnt = MintPromedioCesAnt + MintAuxTTeAnt
            End If
            TxtPromedioCesAnt.EditValue = MintPromedioCesAnt
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub DatosPrima(ByVal BytRecDias As Byte)

        Dim PDatFechaI As Date
        Dim PDatFechaF As Date
        Dim PbytMeses As Integer

        Try
            Dim DiasTrabajo As Integer

            PbytMeses = TxtMesesPri.EditValue

            PDatFechaF = DatFechaAC.DateTime
            PDatFechaI = Cl_FuncionesFecha.Restames(PDatFechaF, PbytMeses)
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

            DiasTrabajo = Cl_FuncionesFecha.DiasEntreFechas(DatFechaIngreso.EditValue, PDatFechaF, 1)
            If (PbytMeses * 30) > DiasTrabajo Then

                PDatFechaI = Me.DatFechaIngreso.EditValue
            End If

            Ctrl_GeneralNomina.LeerAcumuladosLiquidacion(TblEmpleado, PBytContrato, False, 0, 1, PDatFechaI, PDatFechaF, True, 1)



            MintPromedioPri = Cl_FuncionesBD.GetAcumuladoCampoDouble(TblEmpleado.TxtClave.Text, PBytContrato, "IntValor2")
            If MintPromedioPri < Cl_VariablesGlobalesNomina.GintSalarioMinimo Then
                a = "Acumulado de Prima es Inferior al Salario mínimo" & vbCrLf
                a = a & "Desea Reajustarlo?" & vbCrLf

                'Se agrega línea para parar barra de progreso.
                Cl_Funciones.PararBarraProgreso()

                If MsgBox(a, vbYesNo) = vbYes Then
                    MintPromedioPri = Cl_VariablesGlobalesNomina.GintSalarioMinimo
                End If
            End If

            If Cl_FuncionesBD.GetEmpresaCampoByte("IntPrimaAuxTte") Then
                MintPromedioPri = MintPromedioPri + MintAuxTTe
            End If

            TxtPromedioPrima.EditValue = MintPromedioPri
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub DatosVacaciones(ByVal BytRecDias As Byte)
        Dim PDatFechaI As Date
        Dim PDatFechaF As Date
        Dim PbytMeses As Integer

        Try

            Dim DiasTrabajo As Integer
            PbytMeses = TxtMesesVac.EditValue
            PDatFechaF = DatFechaAC.DateTime
            'se obtiene la fecha inicial para los acumulados, validadno si es la fecha inicial del contrato o 12 meses antes
            If PbytMeses = 12 Then
                PDatFechaI = Cl_FuncionesFecha.Restames(PDatFechaF, PbytMeses)
            Else
                PDatFechaI = DatFechaIngreso.EditValue
            End If



            'Valida que la fecha inicial de las vacaciones no termine en 31 del mes
            If (PDatFechaI.Day) = "31" Then
                PDatFechaI = Cl_FuncionesFecha.SumaFecha(Year(PDatFechaI) & "-" & Month(PDatFechaI) & "- 01", 2, 1)
            End If

            DiasTrabajo = Cl_FuncionesFecha.DiasEntreFechas(DatFechaIngreso.EditValue, PDatFechaF, 1)
            If (PbytMeses * 30) > DiasTrabajo Then

                PDatFechaI = Me.DatFechaIngreso.EditValue
            End If


            Ctrl_GeneralNomina.LeerAcumuladosLiquidacion(TblEmpleado, PBytContrato, False, 0, 1, PDatFechaI, PDatFechaF, True, 1)

            If Cl_FuncionesBD.GetEmpresaCampoByte("IntVacPromBasico") Then
                MintPromedioVac = TxtBasico.Text + Cl_FuncionesBD.GetAcumuladoCampoDouble(TblEmpleado.TxtClave.Text, PBytContrato, "IntValor6")
            Else
                MintPromedioVac = Cl_FuncionesBD.GetAcumuladoCampoDouble(TblEmpleado.TxtClave.Text, PBytContrato, "IntValor6")
            End If

            If MintPromedioVac < Cl_VariablesGlobalesNomina.GintSalarioMinimo Then
                a = "Acumulado de Vacaciones es Inferior al Salario mínimo" & vbCrLf
                a = a & "Desea Reajustarlo?" & vbCrLf

                'Se agrega línea para parar barra de progreso.
                Cl_Funciones.PararBarraProgreso()

                If MsgBox(a, vbYesNo) = vbYes Then
                    MintPromedioVac = Cl_VariablesGlobalesNomina.GintSalarioMinimo
                End If
            End If
            TxtPromedioVac.EditValue = MintPromedioVac
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub Liquidaindemnizacion()
        'Dim TipoContrato As Byte
        Dim PintBaseIndem As Double
        'Dim MintDiasI1 As Double

        'TipoContrato = Cl_FuncionesBD.GetEmpleadoContratoCampoByte(TblEmpleado.TxtClave.Text, PBytContrato, "IntTipoContrato")
        'Select Case TipoContrato
        '    Case 1
        '        MintDiasI = DiasLiquidaindemnizacionCTI()
        '    Case 2
        '        MintDiasI = DiasLiquidaindemnizacionCTF()
        'End Select

        If RgTipoLiq.SelectedIndex = 0 Then
            PintBaseIndem = MintBasico
        Else
            PintBaseIndem = MintPromedioVac
        End If
        'TxtDiasI1.Text = MintDiasI


        TxtIndemnizacion.Text = PintBaseIndem * CInt(TxtDiasI.Text) / 30
        StrIndemnizacion = "= (" & Format(PintBaseIndem, "#,###") & " / 30) * " & TxtDiasI.Text

    End Sub
    Private Function DiasLiquidaindemnizacionCTF() As Double
        Dim FechaVence As Date
        Dim intDias As Double





        FechaVence = Cl_FuncionesBD.GetEmpleadoContratoCampoDate(TblEmpleado.TxtClave.Text, PBytContrato, "DatVenceContrato")
        intDias = Cl_FuncionesFecha.DiasEntreFechasMes(DatFecRetiro.EditValue, FechaVence, 0)
        Return intDias

    End Function
    ''' <summary>
    ''' Días de indemnización para contrato tipo Indefinido
    ''' </summary>
    ''' <param name="SuperaSalario">Empleado con salario igual o mayor a 10 salarios minimos; 0=menor;1=mayor</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function DiasLiquidaindemnizacionCTI(ByVal SuperaSalario As Byte) As Double
        Dim intDias As Double
        Dim MintDias1 As Double
        Dim MintDias2 As Double
        Dim MintAnos As Double


        Select Case CDbl(TxtDias.Text)
            Case Is <= 360
                If SuperaSalario = 0 Then
                    intDias = 30
                Else
                    intDias = 20
                End If
            Case Else
                MintAnos = TxtDias.EditValue / 360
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
    Private Sub Liquidasalario()
        Dim MintAportes As Double
        Dim MintSalario As Double
        Dim MintBase As Double
        Dim MintPension As Double
        Dim MintSalud As Double
        MintAportes = 0

        MintPension = MintBasico * Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValPensionE") * CInt(TxtDiasNomina.Text) / 30
        MintSalud = MintBasico * Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntValSaludE") * CInt(TxtDiasNomina.Text) / 30
        'If SaludTipoCotizante(EmpleadoTipoCotizante(XMEmpleado.Empleado)) Then
        'MintAportes = MintAportes + MintSalud
        'End If
        'If PensionTipoCotizante(EmpleadoTipoCotizante(XMEmpleado.Empleado)) Then
        'MintAportes = MintAportes + MintPension
        'End If
        MintBase = MintBasico
        If Cl_FuncionesBD.GetEmpleadoCampoByte(TblEmpleado.TxtClave.Text, "IntPagaTransporte") = 1 Then
            MintBase = MintBase + MintAuxTTe
        End If

        MintSalario = MintBase * CDbl(TxtDiasNomina.Text) / 30
        TxtSalarios.Text = Val(MintSalario) - Val(MintAportes)
    End Sub


    Private Sub CmdGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar1.Click
        Grabar()
        MostrarBotones(False)
    End Sub
    Private Sub Grabar()
        Dim PrIntBaseLiq As Double

        Dim Strsql As String
        If RgTipoLiq.SelectedIndex = 0 Then
            If MintBasico >= (Cl_VariablesGlobalesNomina.GintSalarioMinimo * 2) Then
                PrIntBaseLiq = CDbl(TxtBasico.Text)
            Else
                PrIntBaseLiq = CDbl(TxtBasico.Text) + CDbl(TxtAuxTransporte.Text)
            End If
        Else
            PrIntBaseLiq = CDbl(TxtPromedioCes.EditValue)
        End If
        If Cl_FuncionesBD.GetEmpleadoContratoCampoByte(TblEmpleado.TxtClave.Text, PBytContrato, "IntEstado") = 0 Then
            Cl_FuncionesForms.MensajeCritico("Empleado ya Tiene Liquidación definitiva")
            Exit Sub
        End If

        'Se comentan las dos líneas siguientes ya que se pondrán en Liquidar.
        'TxtOtros.EditValue = Cl_FuncionesBD.GetLiqDefTotal(TblEmpleado.TxtClave.Text, PBytContrato, 1)
        'TxtDeducciones.EditValue = Cl_FuncionesBD.GetLiqDefTotal(TblEmpleado.TxtClave.Text, PBytContrato, 2)

        Strsql = "Update TblEmpleados"
        Strsql = Strsql & " Set IntEstado = 0"
        'Strsql = Strsql & ",DatFecRetiro = '" & DatFecRetiro.DateTime.Date & "'"
        'Strsql = Strsql & ",DatLiqUltimaNomina = '" & DatUltimaNomina.DateTime.Date & "'"
        'If Len(TxtMotivoRetiro.Text) > 0 Then
        '    Strsql = Strsql & ",StrMotivoRetiro = '" & TxtMotivoRetiro.Text & "'"
        'End If
        'Strsql = Strsql & ",IntDiasLaborados = " & CDbl(TxtDias.Text)
        'Strsql = Strsql & ",IntLiqAuxTransporte = " & CDbl(TxtAuxTransporte.Text)
        'Strsql = Strsql & ",IntLiqCesantias = " & CDbl(TxtCesantias.Text)
        'Strsql = Strsql & ",IntLiqIntCesantias = " & CDbl(Me.TxtIntereses.Text)
        'Strsql = Strsql & ",IntLiqVacaciones = " & CDbl(TxtVacaciones.Text)
        'Strsql = Strsql & ",IntLiqPrima = " & CDbl(TxtPrima.Text)
        'Strsql = Strsql & ",IntLiqSalariosXPagar = " & CDbl(TxtSalarios.Text)
        'Strsql = Strsql & ",IntLiqIndemnizacion = " & CDbl(TxtIndemnizacion.Text)
        'Strsql = Strsql & ",IntLiqOtrosPagos = " & CDbl(TxtOtros.Text)
        'Strsql = Strsql & ",IntLiqDeducciones = " & CDbl(TxtDeducciones.Text)
        'Strsql = Strsql & ",IntLiqPago = " & CDbl(Me.TxtTotal.Text)
        Strsql = Strsql & " Where StrIdEmpleado = '" & TblEmpleado.TxtClave.Text & "'"
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Strsql = "Update TblEmpleadosContratos"
        Strsql = Strsql & " Set IntEstado = 0"
        If IsNothing(DatFecRetiro.EditValue) Then
        Else
            Strsql = Strsql & ",DatFecRetiro = '" & DatFecRetiro.EditValue & "'"
        End If
        Strsql = Strsql & ",DatLiqUltimaNomina = '" & DatUltimaNomina.DateTime.Date & "'"
        If Len(TxtMotivoRetiro.Text) > 0 Then
            Strsql = Strsql & ",StrMotivoRetiro = '" & TxtMotivoRetiro.Text & "'"
        End If
        Strsql = Strsql & ",IntDiasLaborados = " & CDbl(TxtDias.Text)
        Strsql = Strsql & ",IntLiqAuxTransporte = " & CDbl(TxtAuxTransporte.Text)
        Strsql = Strsql & ",IntLiqCesantias = " & TxtCesantias.EditValue
        Strsql = Strsql & ",IntLiqIntCesantias = " & CDbl(Me.TxtIntereses.Text)
        Strsql = Strsql & ",IntLiqCesantiasAnt = " & CDbl(TxtCesantiasAnt.EditValue)
        Strsql = Strsql & ",IntLiqIntCesantiasAnt = " & CDbl(Me.TxtInteresesAnt.Text)
        Strsql = Strsql & ",IntLiqVacaciones = " & TxtVacaciones.EditValue
        Strsql = Strsql & ",IntLiqPrima = " & CDbl(TxtPrima.Text)
        Strsql = Strsql & ",IntLiqSalariosXPagar = " & CDbl(TxtSalarios.Text)
        Strsql = Strsql & ",IntLiqIndemnizacion = " & CDbl(TxtIndemnizacion.Text)
        Strsql = Strsql & ",IntLiqOtrosPagos = " & CDbl(TxtOtros.Text)
        Strsql = Strsql & ",IntLiqDeducciones = " & CDbl(TxtDeducciones.Text)
        Strsql = Strsql & ",StrOtrosPagos = '" & TxtStrOtrosPagos.Text & "'"
        Strsql = Strsql & ",StrDeducciones = '" & TxtStrDeducciones.Text & "'"
        Strsql = Strsql & ",IntLiqPago = " & CDbl(Me.TxtTotal.Text)
        Strsql = Strsql & ",IntBaseLiquidacion = " & PrIntBaseLiq
        Strsql = Strsql & ",StrLiqCesantias = '" & StrCesantias & "'"
        Strsql = Strsql & ",StrLiqIntCesantias = '" & StrIntCesantias & "'"
        Strsql = Strsql & ",StrLiqCesantiasAnt = '" & StrCesantiasAnt & "'"
        Strsql = Strsql & ",StrLiqIntCesantiasAnt = '" & StrIntCesantiasAnt & "'"
        Strsql = Strsql & ",StrLiqVacaciones = '" & StrVacaciones & "'"
        Strsql = Strsql & ",StrLiqPrima = '" & StrPrima & "'"
        Strsql = Strsql & ",StrLiqIndemnizacion = '" & StrIndemnizacion & "'"
        Strsql = Strsql & ",DatInicioAno = '" & DatUltimaAno.DateTime.Date & "'"
        Strsql = Strsql & " Where StrEmpleado = '" & TblEmpleado.TxtClave.Text & "'"
        Strsql = Strsql & " And IntContrato = " & Val(TxtContrato.Text)

        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

    End Sub

    Private Sub CmdAnular_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdAnular1.Click
        Anular()
        MostrarBotones(False)
    End Sub
    Private Sub Anular()
        Dim Strsql As String
        If Cl_FuncionesBD.GetEmpleadoContratoCampoByte(TblEmpleado.TxtClave.Text, PBytContrato, "IntEstado") = 1 Then
            Cl_FuncionesForms.MensajeCritico("Empleado no Tiene Liquidación definitiva")
            Exit Sub
        End If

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
        Strsql += " Where StrEmpleado = '" & TblEmpleado.TxtClave.Text & "'"
        Strsql += " And IntContrato = " & PBytContrato
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)


        Strsql = "Update TblEmpleados"
        Strsql += " Set IntEstado = 1"
        'Strsql += ",DatFecRetiro = 0"
        'Strsql += ",DatLiqUltimaNomina = 0"
        'Strsql += ",StrMotivoRetiro = ''"
        'Strsql += ",IntDiasLaborados = 0"
        'Strsql += ",IntLiqAuxTransporte = 0"
        'Strsql += ",IntLiqCesantias = 0"
        'Strsql += ",IntLiqIntCesantias = 0"
        'Strsql += ",IntLiqVacaciones = 0"
        'Strsql += ",IntLiqPrima = 0"
        'Strsql += ",IntLiqSalariosXPagar = 0"
        'Strsql += ",IntLiqIndemnizacion = 0"
        'Strsql += ",IntLiqOtrosPagos = 0"
        'Strsql += ",IntLiqDeducciones = 0"
        'Strsql += ",IntLiqPago = 0"
        Strsql += " Where StrIdEmpleado = '" & TblEmpleado.TxtClave.Text & "'"
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

    End Sub
    Private Sub MostrarBotones(ByVal PGrabar1 As Boolean)


        If Cl_FuncionesBD.GetEmpleadoContratoCampoByte(TblEmpleado.TxtClave.Text, PBytContrato, "IntEstado") = 0 Then
            PLiquidado = True
        Else
            PLiquidado = False
        End If
        CmdAcumulados.Enabled = Not PLiquidado

        CmdLiquidar1.Enabled = Not PLiquidado
        CmdAnular1.Enabled = PLiquidado
        CmdImprimir.Enabled = PLiquidado

        'CmdGrabar1.Enabled = PGrabar
        CmdGrabar1.Enabled = Not PLiquidado

    End Sub
    Private Sub CmdCargar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCargar.Click
        If Cargar() = True Then
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
        End If
    End Sub
    Private Function Cargar() As Boolean
        If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, True) = False Then
            Exit Function
        End If
        If Cl_FuncionesBD.ValidaFechaPeriodo(Me, DatFecRetiro.EditValue, False) = False Then
            If Cl_FuncionesForms.MensajeOkCancelar("La Fecha de Liquidación Definitiva no Pertenece al Periodo Actual") = DialogResult.OK Then

            Else

                Exit Function
            End If
        End If
        Dim IntCargaVac As Integer
        IntCargaVac = Cl_FuncionesBD.GetEmpresaCampoInteger("IntCargaVac")
        'IntCargaVac = 0
        CargarValor(1, 0)
        CargarValor(2, 0)

        CargarValor(3, IntCargaVac)


        CargarValor(4, 0)
        CargarValor(5, 0)
        CargarValor(6, 0)
        CargarValor(7, 0)
        CargarConceptos(7)
        Return True



    End Function
    Private Function CargarValor(ByVal PValor As Byte, ByVal PIntCargaVac As Integer) As Boolean
        Dim Strsql As String
        Dim StrValor As String = ""
        Dim StrValorVac As String = ""
        Dim StrConcepto As String = ""
        Dim StrConceptoVac As String = ""
        Dim DatFecha As Date
        Dim Documento As String = ""

        If Cl_FuncionesBD.ValidaCalendario(Me, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, True) = False Then
            Return False
        End If

        Select Case PValor
            Case 1, 6
                StrConcepto = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoCesantias")
            Case 2, 7
                StrConcepto = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoIntCesantias")
            Case 3
                StrConcepto = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoVacacionesDef")
                'StrConceptoVac = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoVacacionesAnt")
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
        Strsql += "And StrEmpleado = '" & TblEmpleado.TxtClave.Text & "'" & vbCrLf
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
            Strsql += "And StrEmpleado = '" & TblEmpleado.TxtClave.Text & "'" & vbCrLf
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
                    IntDiasVac = TxtDiasVacaciones.EditValue
                    'IntDiasAct = TxtDiasUltAno.EditValue
                    IntDiasAct = TxtDiasAno.EditValue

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
        InsertarVac(StrConcepto, Documento, PValor, DatFecha, StrValor, PIntCargaVac)
        If PIntCargaVac = 1 Then
            InsertarVac(StrConceptoVac, 0, PValor, DatFecha, StrValorVac, PIntCargaVac)
        End If
        Return True
    End Function
    Private Function InsertarVac(ByVal PConcepto As String, ByVal PDocumento As String, ByVal PValor As Integer, ByVal PDatFecha As Date, ByVal PstrValor As String, ByVal PintCargarVac As Integer) As Boolean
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

        'Strsql += ",'" & PDatFecha & "'" & vbCrLf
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
        Strsql += "WHERE TblempleadosContratos.StrEmpleado = '" & TblEmpleado.TxtClave.Text & "'" & vbCrLf
        Strsql += "And " & PstrValor & " <> 0" & vbCrLf

        If Cl_FuncionesBD.TblNovedadesPInsertar(Strsql, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0) = "OK" Then
            Return True
        Else
            Return False
        End If

    End Function
    Private Function CargarConceptos(ByVal PValor As Byte) As Boolean
        Dim Strsql As String
        Dim Grabado As String = ""
        If Cl_FuncionesBD.ValidaCalendario(Me, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, True) = False Then
            Return False
        End If

        Dim Cmd As Cl_EjecutarSQL
        Dim Lector As DataTable
        Dim StrEmpleado As String
        Dim IntContrato As Integer
        Dim StrConcepto As String
        Dim IntDocumento As Integer
        Dim IntValor As Double

        Strsql = "SELECT StrEmpleado as  Empleado" & vbCrLf
        Strsql += ",IntContrato as Contrato" & vbCrLf
        Strsql += ",StrConcepto as Concepto" & vbCrLf
        Strsql += ",IntDocumento as Documento" & vbCrLf
        Strsql += ",IntValor as Valor" & vbCrLf
        Strsql += ",StrDetalle as Detalle" & vbCrLf
        Strsql += "FROM TblLiqDef" & vbCrLf
        Strsql += "WHERE StrEmpleado='" & TblEmpleado.TxtClave.Text & "'" & vbCrLf
        Strsql += "And IntContrato=" & TxtContrato.EditValue & vbCrLf


        Cmd = New Cl_EjecutarSQL(1)
        Lector = New DataTable
        Lector = Cmd.SelectSql(Strsql)

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            StrEmpleado = Lector.Rows(J)("Empleado")
            IntContrato = Lector.Rows(J)("Contrato")
            StrConcepto = Lector.Rows(J)("Concepto")
            IntDocumento = Lector.Rows(J)("Documento")
            IntValor = Lector.Rows(J)("Valor")


            Strsql = "delete from tblNovedadesP" & vbCrLf
            Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "And StrEmpleado = '" & StrEmpleado & "'" & vbCrLf
            Strsql += "And StrConcepto= '" & StrConcepto & "'" & vbCrLf
            Strsql += "And IntDocumento = " & IntDocumento & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "SELECT " & vbCrLf
            Strsql += Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += ",'" & StrEmpleado & "'" & vbCrLf
            Strsql += "," & IntContrato & vbCrLf
            Strsql += ",'" & StrConcepto & "'" & vbCrLf
            Strsql += "," & IntDocumento & vbCrLf
            'Strsql += ",'" & DatFecha & "'" & vbCrLf
            Strsql += ",0" & vbCrLf
            Strsql += ",1" & vbCrLf
            Strsql += ",'" & Cl_FuncionesBD.GetEmpleadoCampoString(StrEmpleado, "StrSucursal") & "'" & vbCrLf
            Strsql += ",'" & Cl_FuncionesBD.GetEmpleadoCampoString(StrEmpleado, "StrCCosto") & "'" & vbCrLf
            Strsql += ",'" & Cl_FuncionesBD.GetEmpleadoCampoString(StrEmpleado, "StrSubCCosto") & "'" & vbCrLf
            Strsql += ",0" & vbCrLf
            Strsql += ",0" & vbCrLf
            Strsql += "," & IntValor & vbCrLf
            Strsql += ",0" & vbCrLf
            Strsql += ",0" & vbCrLf
            Strsql += ",0" & vbCrLf
            Strsql += ",4" & vbCrLf
            Strsql += ",0" & vbCrLf
            If Cl_FuncionesBD.TblNovedadesPInsertar(Strsql, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0) = "OK" Then
                Grabado = "OK"
            Else
                Grabado = "Cancelar"
            End If

        Next J

        If Grabado = "OK" Then
            Return True
        Else
            Return False
        End If

    End Function

    Private Sub TblEmpleado_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblEmpleado.Load

    End Sub

    Private Sub DgrLiqDef_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DgrLiqDef.Click

    End Sub

    Private Sub DgrLiqDef_Guardar(ByVal sender As Object) Handles DgrLiqDef.Guardar
        CmdLiqDef.GrabarGrid()
    End Sub

    Private Sub DatFecRetiro_TeclaEnter(ByVal Sender As Object) Handles DatFecRetiro.TeclaEnter
        Dim Mes As Integer
        Dim PAno As Integer

        Mes = Month(DatFecRetiro.EditValue) - 1
        If Mes = 0 Then
            'Mes = 1
        End If


        DatFechaAC.Text = Cl_FuncionesFecha.UltimaFechaMes(Mes, True)

        'Cesantias Año Actual
        TxtAnticipoCes.EditValue = Cl_FuncionesBD.GetAnticipoCesantias(DatFecRetiro.DateTime.Year, TblEmpleado.TxtClave.Text, PBytContrato, "intValor")
        TxtAnticipoIntCes.EditValue = Cl_FuncionesBD.GetAnticipoCesantias(DatFecRetiro.DateTime.Year, TblEmpleado.TxtClave.Text, PBytContrato, "IntIntereses")
        'Cesantias Año Anterior
        PAno = DatFecRetiro.DateTime.Year - 1
        TxtAnticipoAntCes.EditValue = Cl_FuncionesBD.GetAnticipoCesantias(PAno, TblEmpleado.TxtClave.Text, PBytContrato, "intValor")
        TxtAnticipoAntIntCes.EditValue = Cl_FuncionesBD.GetAnticipoCesantias(PAno, TblEmpleado.TxtClave.Text, PBytContrato, "IntIntereses")

    End Sub

    Private Sub CmdDatosEmpleado_Click(sender As Object, e As EventArgs) Handles CmdAcumulados.Click
        CargaAcumulados(False)
    End Sub

    Private Sub DatFechaAF_EditValueChanged(sender As Object, e As EventArgs) Handles DatFechaAC.EditValueChanged
        Calculameses()
    End Sub
    Private Sub GetPrestamos()
        Dim Liquidar As Cl_FuncionesLiquidar = New Cl_FuncionesLiquidar(Me)
        CmdPrestamos = New Cl_EjecutarSQL(1)
        Dim Strsql As String
        Dim dt As DataTable = New DataTable()
        Dim i As Integer = 0

        Try

			Try
				'Caso 691710 Se borra lo que tenga cargado para que sea informacion actualizada.
				Strsql = "delete from TblLiqDef" & vbCrLf
				'Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				Strsql += "Where IntContrato = " & TxtContrato.EditValue & vbCrLf
				Strsql += "And StrEmpleado = '" & TblEmpleado.TxtClave.Text & "'" & vbCrLf
				Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Catch ex As Exception

			End Try

            ''Liquidar.Liquidacion0(TblEmpleado, "", "", )
            Strsql = Cl_FuncionesBD.GetSaldoPrestamos(TblEmpleado.TxtClave.Text)
            Strsql += "order by StrConcepto desc"

            dt = CmdPrestamos.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

            For i = 0 To dt.Rows.Count - 1
                Strsql = "Insert Into TblLiqDef ( StrEmpleado,IntContrato,StrConcepto,IntDocumento,IntValor)" & vbCrLf
                Strsql += "SELECT '" & dt.Rows(i)("Empleado") & "'" & vbCrLf
                Strsql += "," & TxtContrato.EditValue & vbCrLf
                Strsql += ",'" & dt.Rows(i)("Concepto") & "'" & vbCrLf
                Strsql += "," & dt.Rows(i)("Documento") & vbCrLf
                Strsql += "," & dt.Rows(i)("Valor") & vbCrLf
                Cl_Funciones.EjecutaInstruccion(Strsql, 0)
            Next


        Catch ex As Exception
        End Try

    End Sub

    Private Sub ChkDiasLaborados_CheckedChanged(sender As Object, e As EventArgs) Handles ChkDiasLaborados.CheckedChanged
        If ChkDiasLaborados.Checked Then
            calculadias(True)
        Else
            calculadias(False)
        End If

    End Sub
End Class