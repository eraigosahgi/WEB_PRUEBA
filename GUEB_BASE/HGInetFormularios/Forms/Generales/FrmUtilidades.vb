Option Explicit On
'Option Strict On
Imports ConexionDatosHGInet
Imports FworkHgi
Imports HGIFe


Public Class FrmUtilidades
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim FuncionesBD As New Cl_FuncionesBD(Me)
    Private cmd As Cl_EjecutarSQL
    Dim CtrlForma As New CtrlPagos
    Dim Utilidades As New CtrlUtilidades
    Dim StrSqlAnos As String

    Public Sub New()
        InitializeComponent()
    End Sub
    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        CboMUtilidad.Properties.DisplayMember = "Descripcion"
        CboMUtilidad.Properties.ValueMember = "Descripcion"



        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1, 4
                PermisosUtilidades("10631")
               ' CboMUtilidad.Properties.DataSource = Cl_Funciones.GetDatosFijos("UtilidadesAdm")
            Case 2
                CboMUtilidad.Properties.DataSource = Cl_Funciones.GetDatosFijos("UtilidadesCon")
            Case Else
                Me.Close()
        End Select

        CboMUtilidad.EditValue = 1
        CboMUtilidad.Inicializa1()

    End Sub


    Private Sub CmdConsulta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdConsulta.Click
        Select Case CboMUtilidad.Text
            Case "Recorre Archivo"
                RecorreArchivo()
            Case "Cartera Periodos"
                CarteraPeriodos()
            Case "Inventario Periodos"
                InventarioPeriodos()
            Case "Pedidos Periodos"
                PedidosPeriodos()
            Case "Actualiza Periodos"
                ActualizaPeriodos()
            Case "Abrir Periodos"
                AbrirPeriodos()
            Case "Guardar Periodos"
                GuardarPeriodos()
            Case "Bodega Detalle"
                BodegaDetalle()
            'Case "Naturaleza Pagos"
            '    NaturalezaPagos()
            Case "Crea Presentacion"
                FuncionesBD.CreaProdPresentacion(True)
            Case "Crea Lotes"
                FuncionesBD.CreaProdLote(True)
            'Case "Actualiza Lineas"
            '    ActualizaLineas()
            Case "QuitarDV"
                QuitarDv()
            Case "RecalculaDV"
                RecalculaDv()
            'Case "Totaliza Documentos"
            '    TotalizaDocumentos()
            'Case "Cartera Decimales"
            '    CarteraDecimales()
            Case "Quita Espacios"
                QuitaEspacios()
            Case "Productos Sin Espacio"
                ProductosSinEspacio()
            Case "Abrir Cajon"
                AbrirCajon()
            'Case "Actualiza Id tercero"
            '    ActualizaIdTerceros()
            Case "Crea Dependencias"
                FuncionesBD.CreaTerDependencia(True)
            Case "Actualiza Cuenta NIIF"
                ActualizaDocumentos()
            Case "Elimina Documentos"
                EliminaDocumentosContables()
            Case "Elimina Documentos Temporales"
                EliminarDocumentosTemporales()
            Case "Quita Espacios Bodega"
                BodegaSinEspacio()
            Case "Eliminar Documentos Factura E"
                EliminaDocumentosFacturaE()
            Case "Exportar Saldos Iniciales Inventarios"
                GenerarSaldosInventario()
            Case "Exportar Saldos Iniciales CXC"
                GenerarSaldosDeCartera(True)
            Case "Exportar Saldos Iniciales CxP"
                GenerarSaldosDeCartera(False)
            Case "Elimina historico de Movimiento"
                EliminaMovimientoHistorico()
            Case "Eliminar Registros Balanza"
                EliminaRegistroBalanzas()
            Case "Desconectar Usuarios"
                DesconectarUsuarios()
            Case "Crea Cuota Generica"
                If Cl_FuncionesBD.GetEmpresaCampoInteger("IntCalculaCartera") = 1 Then
					CrearCuotaGenerica()  
                Else
                    Cl_FuncionesForms.MensajeCriticoOk("Este utilitario es unicamente para cuando se tiene configurada la cartera por cuotas.")
                End If

            Case Else
                CboMUtilidad.Text = CboMUtilidad.Text


        End Select

    End Sub
    Private Sub CarteraPeriodos(Optional ByVal periodo As String = "0")
        Dim AnoActual As Integer
        Dim PeriodoActual As Integer
        Dim PeriodoDesde As Integer
        'Dim FechaFinal As Date
        Dim j As Integer
        AnoActual = Cl_VariablesGlobales.AgnoActual
        PeriodoActual = Cl_VariablesGlobales.PeriodoActual

        Try


            'PeriodoDesde = InputBox("Periodo Inicial", "Periodo", PeriodoActual)
            PeriodoDesde = periodo
            If periodo = "0" Then
                PeriodoDesde = InputBox("Ingrese el periodo desde el cual se actualizará la cartera", "Periodo", 1)
            End If

            For j = PeriodoDesde To PeriodoActual
                Cl_VariablesGlobales.BarraProgresoMensaje1 = "Periodo " & j & " de " & AnoActual
                '       FechaFinal = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, j, "DatFechaFinal")

                Dim Proceso As New Cl_FuncionesBD(Me)
                Proceso.GeneraCartera(Cl_VariablesGlobales.EmpresaActual, Cl_VariablesGlobales.AgnoActual, j, 0, True)



            Next j
        Catch ex As Exception

        End Try
    End Sub
    Private Sub InventarioPeriodos()
        Dim AnoActual As Integer
        Dim PeriodoActual As Integer
        Dim PeriodoDesde As Integer
        Dim FechaFinal As Date
        Dim j As Integer
        AnoActual = Cl_VariablesGlobales.AgnoActual
        PeriodoActual = Cl_VariablesGlobales.PeriodoActual

        Try


            PeriodoDesde = InputBox("Periodo Inicial", "Periodo", PeriodoActual)

            For j = PeriodoDesde To PeriodoActual
                Cl_VariablesGlobales.BarraProgresoMensaje1 = ""
                Cl_VariablesGlobales.BarraProgresoMensaje2 = "Periodo " & j & " de " & AnoActual
                FechaFinal = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, j, "DatFechaInicial")

                Dim procesoInv As New CL_FuncionesInv()
                procesoInv.GeneraInventario(Cl_VariablesGlobales.AgnoActual, j, "0", 0, 1, 1, 0, FechaFinal, "0", 0, 0, True)


            Next j
        Catch ex As Exception

        End Try
    End Sub
    Private Sub PedidosPeriodos()
        Dim AnoActual As Integer
        Dim PeriodoActual As Integer
        Dim PeriodoDesde As Integer
        Dim FechaFinal As Date
        Dim j As Integer
        AnoActual = Cl_VariablesGlobales.AgnoActual
        PeriodoActual = Cl_VariablesGlobales.PeriodoActual

        Try


            PeriodoDesde = InputBox("Periodo Inicial", "Periodo", PeriodoActual)

            For j = PeriodoDesde To PeriodoActual
                Cl_VariablesGlobales.BarraProgresoMensaje1 = "Periodo " & j & " de " & AnoActual
                FechaFinal = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, j, "DatFechaInicial")

                Dim Proceso As New Cl_FuncionesBD(Me)
                Proceso.GeneraSaldosPedido("0", Cl_VariablesGlobales.AgnoActual, j, 0, 0, True)



            Next j
        Catch ex As Exception

        End Try
    End Sub
    Private Sub ActualizaPeriodos()
        Dim AnoActual As Integer
        Dim PeriodoActual As Integer
        Dim PeriodoDesde As Integer
        Dim j As Integer
        AnoActual = Cl_VariablesGlobales.AgnoActual
        PeriodoActual = Cl_VariablesGlobales.PeriodoActual
        Try


            PeriodoDesde = InputBox("Periodo Inicial", "Periodo", PeriodoActual)

            For j = PeriodoDesde To PeriodoActual
                Cl_VariablesGlobales.BarraProgresoMensaje1 = "Periodo " & j & " de " & AnoActual
                Dim Proceso As New Cl_FuncionesContables(Me)
                Proceso.ActualizaMovimiento(Cl_VariablesGlobales.AgnoActual, j, 1, True)

            Next j
        Catch ex As Exception

        End Try
    End Sub
    Private Sub AbrirPeriodos()
        Dim AnoActual As Integer
        Dim PeriodoActual As Integer
        Dim PeriodoDesde As Integer
        Dim j As Integer
        AnoActual = Cl_VariablesGlobales.AgnoActual
        PeriodoActual = Cl_VariablesGlobales.PeriodoActual
        Try
            PeriodoDesde = InputBox("Periodo Inicial", "Periodo", PeriodoActual)
            For j = PeriodoDesde To PeriodoActual
                Cl_FuncionesBD.SetEstadoAplicacion(AnoActual, j, Cl_VariablesGlobales.IdAplicativo, 0)
            Next j
        Catch ex As Exception
        End Try
        Cl_FuncionesForms.MensajeSatisfactorio("Periodos Abiertos")
    End Sub
    Private Sub GuardarPeriodos()
        Dim AnoActual As Integer
        Dim PeriodoActual As Integer
        Dim PeriodoDesde As Integer
        Dim j As Integer
        AnoActual = Cl_VariablesGlobales.AgnoActual
        PeriodoActual = Cl_VariablesGlobales.PeriodoActual
        Try
            PeriodoDesde = InputBox("Periodo Inicial", "Periodo", PeriodoActual)
            For j = PeriodoDesde To PeriodoActual
                Cl_FuncionesBD.SetEstadoAplicacion(AnoActual, j, Cl_VariablesGlobales.IdAplicativo, 1)
            Next j
        Catch ex As Exception
        End Try
        Cl_FuncionesForms.MensajeSatisfactorio("Periodos Guardados")
    End Sub

    Private Sub RecorreArchivo()

        Dim Strsql As String
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim Tipo As String = ""
        Dim Concepto As String = ""
        Dim Grupo As String = ""
        Dim Local As String = ""
        Strsql = "SELECT * From CxCDocumento"
        Cmd = New Cl_EjecutarSQL(1)
        Lector = New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)
        Try


            Dim J As Integer
            J = 0

            For J = 0 To Lector.Rows.Count - 1
                Try
                    Try
                        Lector.Rows(J)("StrTercero") = Lector.Rows(J)("StrTercero1")
                    Catch ex As Exception

                    End Try

                    Try
                        Tipo = Lector.Rows(J)("Tipo")
                    Catch ex As Exception

                    End Try
                    Try
                        Concepto = Lector.Rows(J)("Concepto")
                    Catch ex As Exception

                    End Try
                    Try
                        Local = Lector.Rows(J)("IntDocRef")
                    Catch ex As Exception
                        Local = "007"
                    End Try
                    If Len(Local) = 1 Then
                        Lector.Rows(J)("IntDocRef") = CStr("00" & Local)
                    End If
                    If Len(Local) = 2 Then
                        Lector.Rows(J)("IntDocRef") = "0" & Local
                    End If

                    Select Case Concepto
                        Case 1
                            Grupo = "110"
                        Case 2
                            Grupo = "140"
                        Case 8
                            Grupo = "120"
                        Case 10
                            Grupo = "130"
                        Case 11, 13, 15, 16, 18
                            Grupo = "111"
                        Case 12, 14, 19
                            Grupo = "131"
                        Case 17
                            Grupo = "121"
                        Case Else
                            Concepto = Concepto
                    End Select
                    Select Case Tipo
                        Case 1
                            Lector.Rows(J)("StrProducto") = Grupo & 1
                        Case 2
                            Lector.Rows(J)("StrProducto") = Grupo & 8
                        Case 3
                            Lector.Rows(J)("StrProducto") = Grupo & 9
                        Case Else
                            Tipo = Tipo

                    End Select
                    Cmd.ActualizarDatosDataSet2("TB1")
                Catch ex As Exception

                End Try




            Next J
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub TotalizaDocumentos()

        Dim Strsql As String
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim Transaccion As String = ""
        Dim Documento As Long
        Dim Fecha As Date
        Strsql = "SELECT IntTransaccion as Transaccion" & vbCrLf
        Strsql += ",IntDocumento as Documento" & vbCrLf
        Strsql += ",DatFecha as Fecha" & vbCrLf
        Strsql += "From TblDocumentos" & vbCrLf
        Cmd = New Cl_EjecutarSQL(1)
        Lector = New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)
        Try


            Dim J As Integer
            J = 0

            For J = 0 To Lector.Rows.Count - 1
                Try
                    Try
                        Transaccion = Lector.Rows(J)("Transaccion")
                        Documento = Lector.Rows(J)("Documento")
                        Fecha = Lector.Rows(J)("Fecha")
                    Catch ex As Exception
                        Cl_Funciones.DesplegarError(ex)
                        'Transaccion = Lector.Rows(J)("Transaccion")
                        'Documento = Lector.Rows(J)("Documento")
                    End Try
                    Cl_FuncionesDoc.TotalizaDocumento(Transaccion, Documento, 0, 0, 1, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)
                    'Dim procesoInv As New CL_FuncionesInv()
                    'procesoInv.KardexDocumento(Transaccion, Documento, Fecha)

                Catch ex As Exception

                End Try




            Next J
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub

    Private Sub QuitarDv()
        Dim StrMsg As String
        Dim Strsql As String
        Dim Strsql1 As String
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim Tercero As String
        Dim TerceroNew As String
        Dim Posicion As Integer

        Strsql = "SELECT StrIdTercero as Tercero" & vbCrLf
        Strsql += ",StrNombre as Nombre" & vbCrLf
        Strsql += "From TblTerceros" & vbCrLf
        Strsql += "Where StrIdTercero like '%-%'"
        Strsql += "Order By StrIdTercero" & vbCrLf
        Strsql1 = Strsql
        StrMsg = "Los Siguientes Registros Poseen Guiones en el Nit del tercero" & vbCrLf
        StrMsg += "Se Intentaran Corregir, los que no sea posibles por problemas de integridad de los datos deberan corregirse manualmente" & vbCrLf
        If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, StrMsg) = False Then
            '    Exit Sub
        End If

        Cmd = New Cl_EjecutarSQL(1)
        Lector = New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)
        Try

            Dim J As Integer
            J = 0
            Cl_VariablesGlobales.BarraProgresoMaximo = Lector.Rows.Count
            Cl_Funciones.IniciarBarrarProgreso("Procesando", True, True)
            For J = 0 To Lector.Rows.Count - 1

                Tercero = Lector.Rows(J)("Tercero")
                Posicion = InStr(Tercero, "-")
                If Posicion > 0 Then
                    Cl_VariablesGlobales.BarraProgresoValor = J
                    Cl_VariablesGlobales.BarraProgresoMensaje2 = J & " Registros de " & Lector.Rows.Count - 1
                    TerceroNew = Mid(Tercero, 1, Posicion - 1)
                    Strsql = "Update TblTerceros" & vbCrLf
                    Strsql += "Set StrIdTercero = '" & TerceroNew & "'" & vbCrLf
                    Strsql += "Where StrIdTercero = '" & Tercero & "'" & vbCrLf
                    StrMsg = Cl_Funciones.EjecutaInstruccion(Strsql, 0)
                    If StrMsg <> "OK" Then
                        'Cl_FuncionesForms.MensajeCritico(Tercero & vbCrLf & StrMsg & vbCrLf)
                    End If
                End If






            Next J
            Cl_Funciones.PararBarraProgreso()
            StrMsg = "Los Siguientes No Pudieron se cambiados" & vbCrLf
            StrMsg += "Favor Cambiarlos  manualmente" & vbCrLf
            If Cl_FuncionesForms.MensajedeInconsistencia(Strsql1, StrMsg) = False Then
                '    Exit Sub
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Cl_Funciones.PararBarraProgreso()
        End Try

    End Sub
    Private Sub RecorreArchivo2()
        Dim StrMsg As String
        Dim Strsql As String
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim Tercero As String
        Dim Identificacion As String
        Dim Dv As Integer
        Dim DvCalculado As Integer
        Dim IntActualizados As Integer

        Strsql = "SELECT StrIdTercero as Tercero" & vbCrLf
        Strsql += ",IntDv as Dv" & vbCrLf
        Strsql += ",IntIdentificacion as Identificacion" & vbCrLf
        Strsql += ",StrNombre as Nombre" & vbCrLf
        Strsql += "From TblTerceros" & vbCrLf
        Strsql += "Where StrIdTercero <> IntIdentificacion" & vbCrLf
        Strsql += "Order By StrIdTercero" & vbCrLf
        'StrMsg = "Los Siguientes Registros Poseen Guiones en el Nit del tercero" & vbCrLf
        'StrMsg += "Se Intentaran Corregir, los que no sea posibles por problemas de integridad de los datos deberan corregirse manualmente" & vbCrLf
        'If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, StrMsg) = False Then
        '    '    Exit Sub
        'End If

        Cmd = New Cl_EjecutarSQL(1)
        Lector = New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)
        Try

            Dim J As Integer
            J = 0
            Cl_VariablesGlobales.BarraProgresoMaximo = Lector.Rows.Count
            Cl_Funciones.IniciarBarrarProgreso("Procesando", True, True)
            For J = 0 To Lector.Rows.Count - 1

                Tercero = Lector.Rows(J)("Tercero")
                Identificacion = Lector.Rows(J)("Identificacion")
                Dv = Lector.Rows(J)("Dv")
                DvCalculado = Cl_FuncionesTexto.Dv(Tercero)
                'If Dv <> DvCalculado Then
                Cl_VariablesGlobales.BarraProgresoValor = J
                IntActualizados = IntActualizados + 1
                Cl_VariablesGlobales.BarraProgresoMensaje2 = " Actualizando " & Tercero
                Strsql = "Update TblTerceros" & vbCrLf
                Strsql += "Set StrIdTercero = '" & Identificacion & "'" & vbCrLf
                Strsql += "Where StrIdTercero = '" & Tercero & "'" & vbCrLf
                StrMsg = Cl_Funciones.EjecutaInstruccion(Strsql, 0)
                If StrMsg <> "OK" Then
                    'Cl_FuncionesForms.MensajeCritico(Tercero & vbCrLf & StrMsg & vbCrLf)
                    Strsql = "Update TblTerceros" & vbCrLf
                    Strsql += "Set StrIdTercero = '" & Identificacion & "'" & vbCrLf
                    Strsql += "Where StrIdTercero = '" & Tercero & "'" & vbCrLf
                    StrMsg = Cl_Funciones.EjecutaInstruccion(Strsql, 0)
                End If
                'End If






            Next J
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeSatisfactorio(IntActualizados & " Registros Actualizados")

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Cl_Funciones.PararBarraProgreso()
        End Try

    End Sub
    Private Sub ActualizaIdTerceros()
        Dim StrMsg As String
        Dim Strsql As String
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim Tercero As String
        Dim Identificacion As String
        Dim Dv As Integer
        Dim DvCalculado As Integer
        Dim IntActualizados As Integer
        Dim IntIgnorados As Integer

        Strsql = "SELECT StrIdTercero as Tercero" & vbCrLf
        Strsql += ",IntDv as Dv" & vbCrLf
        Strsql += ",IntIdentificacion as Identificacion" & vbCrLf
        Strsql += ",StrNombre as Nombre" & vbCrLf
        Strsql += "From TblTerceros" & vbCrLf
        Strsql += "Where StrIdTercero <> IntIdentificacion" & vbCrLf
        Strsql += "Order By StrIdTercero" & vbCrLf
        'StrMsg = "Los Siguientes Registros Poseen Guiones en el Nit del tercero" & vbCrLf
        'StrMsg += "Se Intentaran Corregir, los que no sea posibles por problemas de integridad de los datos deberan corregirse manualmente" & vbCrLf
        'If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, StrMsg) = False Then
        '    '    Exit Sub
        'End If

        Cmd = New Cl_EjecutarSQL(1)
        Lector = New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)
        Try

            Dim J As Integer
            J = 0
            Cl_VariablesGlobales.BarraProgresoMaximo = Lector.Rows.Count
            Cl_Funciones.IniciarBarrarProgreso("Procesando", True, True)
            For J = 0 To Lector.Rows.Count - 1

                Tercero = Lector.Rows(J)("Tercero")
                Identificacion = Lector.Rows(J)("Identificacion")
                Dv = Lector.Rows(J)("Dv")
                DvCalculado = Cl_FuncionesTexto.Dv(Identificacion)
                'If Dv <> DvCalculado Then
                Cl_VariablesGlobales.BarraProgresoValor = J

                Cl_VariablesGlobales.BarraProgresoMensaje2 = " Actualizando " & Tercero
                Strsql = "Update TblTerceros" & vbCrLf
                Strsql += "Set StrIdTercero = '" & Identificacion & "'" & vbCrLf
                Strsql += ",IntDV = " & DvCalculado & vbCrLf
                Strsql += "Where StrIdTercero = '" & Tercero & "'" & vbCrLf
                StrMsg = Cl_Funciones.EjecutaInstruccion(Strsql, 0)
                If StrMsg = "OK" Then
                    IntActualizados = IntActualizados + 1
                Else
                    'Cl_FuncionesForms.MensajeCritico(Tercero & vbCrLf & StrMsg & vbCrLf)
                    Strsql = "Update TblTerceros" & vbCrLf
                    Strsql += "Set StrIdTercero = '" & Identificacion & "'" & vbCrLf
                    Strsql += "Where StrIdTercero = '" & Tercero & "'" & vbCrLf
                    'StrMsg = Cl_Funciones.EjecutaInstruccion(Strsql, 0)
                    IntIgnorados = IntIgnorados + 1
                End If
                'End If






            Next J
            Cl_Funciones.PararBarraProgreso()
            Dim Msg As String
            Msg = IntActualizados & " Registros Actualizados" & vbCrLf
            Msg += IntIgnorados & " Registros Ignorados" & vbCrLf
            Cl_FuncionesForms.MensajeSatisfactorio(Msg)

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Cl_Funciones.PararBarraProgreso()
        End Try

    End Sub
    Private Sub RecalculaDv()
        Dim StrMsg As String
        Dim Strsql As String
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim Tercero As String
        Dim Dv As Integer
        Dim DvCalculado As Integer
        Dim IntActualizados As Integer

        Strsql = "SELECT StrIdTercero as Tercero" & vbCrLf
        Strsql += ",IntDv as Dv" & vbCrLf
        Strsql += ",StrNombre as Nombre" & vbCrLf
        Strsql += "From TblTerceros" & vbCrLf
        Strsql += "Order By StrIdTercero" & vbCrLf
        'StrMsg = "Los Siguientes Registros Poseen Guiones en el Nit del tercero" & vbCrLf
        'StrMsg += "Se Intentaran Corregir, los que no sea posibles por problemas de integridad de los datos deberan corregirse manualmente" & vbCrLf
        'If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, StrMsg) = False Then
        '    '    Exit Sub
        'End If

        Cmd = New Cl_EjecutarSQL(1)
        Lector = New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)
        Try

            Dim J As Integer
            J = 0
            Cl_VariablesGlobales.BarraProgresoMaximo = Lector.Rows.Count
            Cl_Funciones.IniciarBarrarProgreso("Procesando", True, True)
            For J = 0 To Lector.Rows.Count - 1
                Try


                    Tercero = Lector.Rows(J)("Tercero")
                    Try
                        Dv = Lector.Rows(J)("Dv")
                    Catch ex As Exception
                        Dv = 0
                    End Try

                    DvCalculado = Cl_FuncionesTexto.Dv(Tercero)
                    If Dv <> DvCalculado Then
                        Cl_VariablesGlobales.BarraProgresoValor = J
                        IntActualizados = IntActualizados + 1
                        Cl_VariablesGlobales.BarraProgresoMensaje2 = " Actualizando " & Tercero
                        Strsql = "Update TblTerceros" & vbCrLf
                        Strsql += "Set IntDv = " & DvCalculado & vbCrLf
                        Strsql += "Where StrIdTercero = '" & Tercero & "'" & vbCrLf
                        StrMsg = Cl_Funciones.EjecutaInstruccion(Strsql, 1)
                        If StrMsg <> "OK" Then
                            'Cl_FuncionesForms.MensajeCritico(Tercero & vbCrLf & StrMsg & vbCrLf)
                        End If

                    End If
                Catch ex As Exception

                End Try






            Next J
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeSatisfactorio(IntActualizados & " Registros Actualizados")

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Cl_Funciones.PararBarraProgreso()
        End Try

    End Sub
    Private Sub BodegaDetalle()
        Dim Strsql As String
        Strsql = "UPDATE TblDetalleDocumentos" & vbCrLf
        Strsql += "SET TblDetalleDocumentos.IntBodega = TblDocumentos.IntBodega" & vbCrLf
        Strsql += "From TblDocumentos INNER JOIN TblDetalleDocumentos ON (TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento) AND (TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion) AND (TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa) " & vbCrLf

        If Cl_Funciones.EjecutaInstruccion(Strsql, 1) = "OK" Then
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
        End If



    End Sub
    Private Sub CarteraDecimales()
        Dim Strsql As String
        Dim StrSql2 As String
        Dim Registros As Integer
        Dim StrFrom As String
        Try


            StrFrom = "From Tbldetallepagos" & vbCrLf
            StrFrom += "INNER JOIN  QryCartera ON TblDetallePAgos.intEmpresa = QryCartera.intEmpresa And TblDetallePAgos.intTransaccion = QryCartera.intTransaccion And TblDetallePAgos.intDocumento = QryCartera.intDocumento" & vbCrLf
            'StrFrom += "And TblDetallePagos.intCuota = QryCartera.intCuota " & vbCrLf
            StrFrom += "Left JOIN  TblDocPagos ON TblDetallePagos.intEmpresa = TblDocPagos.intEmpresa And TblDetallePagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo And TblDetallePagos.IntRecibo = TblDocPagos.IntRecibo" & vbCrLf
            StrFrom += "Left JOIN  TblConceptosPago ON TblDetallePagos.StrConcepto = TblConceptosPago.StrIdConceptoPago" & vbCrLf


            StrFrom += "Where QryCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrFrom += "And QryCartera.Intano = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrFrom += "and QryCartera.intperiodo =" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            StrFrom += "And abs(QryCartera.intSaldoF) > 0" & vbCrLf
            StrFrom += "And abs(QryCartera.intSaldoF) < 2" & vbCrLf
            StrFrom += "and TblConceptosPago.intCartera =1" & vbCrLf

            'Dim Concepto As String
            StrSql2 = "Select " & vbCrLf
            StrSql2 += "ROW_NUMBER() Over (partition by  Tbldetallepagos.IntEmpresa,Tbldetallepagos.intTransaccion,Tbldetallepagos.IntDocumento" & vbCrLf
            StrSql2 += "ORDER BY Tbldetallepagos.IntEmpresa Asc " & vbCrLf
            StrSql2 += ",Tbldetallepagos.intTransaccion Asc " & vbCrLf
            StrSql2 += ",Tbldetallepagos.IntDocumento Asc " & vbCrLf
            StrSql2 += ")  NroReg" & vbCrLf
            StrSql2 += ",Tbldetallepagos.IntEmpresa" & vbCrLf
            StrSql2 += ",Tbldetallepagos.IntTipoRecibo" & vbCrLf
            StrSql2 += ",Tbldetallepagos.IntRecibo" & vbCrLf
            StrSql2 += ",Tbldetallepagos.IntRegistro" & vbCrLf
            'StrSql2 += ",Tbldetallepagos.intid" & vbCrLf
            StrSql2 += StrFrom
            Cl_FuncionesBD.ActualizaConsulta("QryTmp", StrSql2)



            'Concepto = InputBox("Concepto")


            'Strsql += "And TblDetallePagos.Strconcepto ='" & Concepto & "'" & vbCrLf
            Dim StrMsg As String
            Strsql = "Select  TblDocPagos.IntTipoRecibo as TrPago" & vbCrLf
            Strsql += ",TblDocPagos.IntRecibo as DocPago" & vbCrLf
            Strsql += ",TblDocPagos.IntAno as Ano" & vbCrLf
            Strsql += ",TblDocPagos.IntPeriodo as Periodo" & vbCrLf
            Strsql += ",TblDetallePagos.IntTransaccion as Transaccion" & vbCrLf
            Strsql += ",TblDetallePagos.IntDocumento as Documento" & vbCrLf
            Strsql += ",TblDetallePagos.IntPago as Pago" & vbCrLf
            Strsql += ",QryCartera.intSaldoF as Saldo" & vbCrLf

            Strsql += StrFrom & vbCrLf
            Strsql += "And cast (TblDetallePagos.IntEmpresa as varchar) + cast (Tbldetallepagos.IntTipoRecibo as varchar) + cast (Tbldetallepagos.IntRecibo as varchar) + cast (Tbldetallepagos.IntRegistro as varchar) in (Select cast (TblDetallePagos.IntEmpresa as varchar) +cast ( Tbldetallepagos.IntTipoRecibo  as varchar) + cast (Tbldetallepagos.IntRecibo as nvarchar) + cast (Tbldetallepagos.IntRegistro as varchar) From QryTmp Where NroReg = 1)" & vbCrLf

            StrSql2 += ",Tbldetallepagos.IntEmpresa" & vbCrLf
            StrSql2 += ",Tbldetallepagos.IntTipoRecibo" & vbCrLf
            StrSql2 += ",Tbldetallepagos.IntRecibo" & vbCrLf
            StrSql2 += ",Tbldetallepagos.IntRegistro" & vbCrLf

            Strsql += "order by " & vbCrLf
            Strsql += "TblDocPagos.IntAno" & vbCrLf
            Strsql += ",TblDocPagos.IntPeriodo" & vbCrLf
            Strsql += ",TblDocPagos.DatFecha" & vbCrLf

            StrMsg = "Los Siguientes Registros Van a ser Actualizados" & vbCrLf
            If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, StrMsg) = False Then
                '    Exit Sub
            End If

            Strsql = "Select count(Tbldetallepagos.intpago)" & vbCrLf
            Strsql += StrFrom & vbCrLf
            Strsql += "And cast (TblDetallePagos.IntEmpresa as varchar) + cast (Tbldetallepagos.IntTipoRecibo as varchar) + cast (Tbldetallepagos.IntRecibo as varchar) + cast (Tbldetallepagos.IntRegistro as varchar) in (Select cast (TblDetallePagos.IntEmpresa as varchar) +cast ( Tbldetallepagos.IntTipoRecibo  as varchar) + cast (Tbldetallepagos.IntRecibo as nvarchar) + cast (Tbldetallepagos.IntRegistro as varchar) From QryTmp Where NroReg = 1)" & vbCrLf


            Registros = Cl_VariablesGlobales.RetornaSql(Strsql)

            If Cl_FuncionesForms.MensajeInterrogacion("Procesar " & Registros & " Registros", False) = System.Windows.Forms.DialogResult.Yes Then

                'Exit Sub
                Strsql = "update Tbldetallepagos" & vbCrLf
                Strsql += "Set Tbldetallepagos.intpago = Tbldetallepagos.intPago + QryCartera.intSaldoF" & vbCrLf
                Strsql += StrFrom & vbCrLf
                'Strsql += "And TblDetallePagos.IntId in (Select IntId From QryTmp Where NroReg = 1)" & vbCrLf
                Strsql += "And cast (TblDetallePagos.IntEmpresa as varchar) + cast (Tbldetallepagos.IntTipoRecibo as varchar) + cast (Tbldetallepagos.IntRecibo as varchar) + cast (Tbldetallepagos.IntRegistro as varchar) in (Select cast (TblDetallePagos.IntEmpresa as varchar) +cast ( Tbldetallepagos.IntTipoRecibo  as varchar) + cast (Tbldetallepagos.IntRecibo as nvarchar) + cast (Tbldetallepagos.IntRegistro as varchar) From QryTmp Where NroReg = 1)" & vbCrLf
                If Cl_Funciones.EjecutaInstruccion(Strsql, 1) = "OK" Then
                    Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
                End If
            Else
                Cl_FuncionesForms.MensajeAdvertencia("Proceso Cancelado")
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub NaturalezaPagos()
        Dim Strsql As String
        Strsql = "UPDATE TblForPagos " & vbCrLf
        Strsql += "SET TblForPagos.IntNaturaleza = [TblTiposRecibo].[intTipo]" & vbCrLf
        Strsql += "From TblForPagos INNER JOIN TblTiposRecibo ON (TblForPagos.IntTipoRecibo = TblTiposRecibo.IntidTipoRecibo) AND (TblForPagos.IntEmpresa = TblTiposRecibo.IntEmpresa) " & vbCrLf
        Strsql += "WHERE TblForPagos.IntNaturaleza=0" & vbCrLf
        If Cl_Funciones.EjecutaInstruccion(Strsql, 1) = "OK" Then
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
        End If

    End Sub

    Private Sub QuitaEspacios()
        If MsgBox("Esta seguro de  Quitar espacios Finales al codigo del producto en el detalle de los documentos", vbYesNo) = vbYes Then
            Dim PstrProducto As String
            Dim Strsql As String
            Dim Cmd As Cl_EjecutarSQL
            Dim Lector As DataTable
            Dim cantidad As Integer = 500000
            Strsql = "SELECT Top " & cantidad & " *" & vbCrLf
            'Strsql = "SELECT  *" & vbCrLf
            Strsql += "FROM TblDetalleDocumentos" & vbCrLf
            'Strsql += "WHERE StrProducto LIKE '% %'" & vbCrLf
            Strsql += "WHERE StrProducto LIKE ' %'" & vbCrLf
            Strsql += "or StrProducto LIKE '% '" & vbCrLf

            Cmd = New Cl_EjecutarSQL(1)
            Lector = New DataTable
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)
            Dim J As Integer
            For J = 0 To Lector.Rows.Count - 1
                PstrProducto = Lector.Rows(J)("StrProducto")
                If Trim(PstrProducto) <> PstrProducto Then
                    PstrProducto = Trim(PstrProducto)
                    Lector.Rows(J)("StrProducto") = PstrProducto
                End If

            Next J
            Cmd.ActualizarDatosDataSet2("TB1")

            If Lector.Rows.Count < cantidad Then
                Cl_FuncionesForms.MensajeSatisfactorio(Lector.Rows.Count & " Registros Actualizados ")
            Else
                Cl_FuncionesForms.MensajeSatisfactorio(Lector.Rows.Count & " Registros Actualizados Repetir nuevamente el Proceso")
            End If
            Cmd = Nothing
            Lector = Nothing


        End If
    End Sub
    Private Sub ProductosSinEspacio()
        If MsgBox("Esta seguro de  Quitar espacios al codigo del producto", vbYesNo) = vbYes Then
            Dim PstrProducto As String
            Dim Strsql As String
            Dim Cmd As Cl_EjecutarSQL
            Dim Lector As DataTable
            Dim cantidad As Integer = 500000
            Strsql = "SELECT Top " & cantidad & " *" & vbCrLf
            'Strsql = "SELECT  *" & vbCrLf
            Strsql += "FROM TblProductos" & vbCrLf
            Strsql += "WHERE StrIdProducto LIKE '% %'" & vbCrLf
            'Strsql += "WHERE StrIdProducto LIKE ' %'" & vbCrLf
            'Strsql += "or StrIdProducto LIKE '% '" & vbCrLf

            Cmd = New Cl_EjecutarSQL(1)
            Lector = New DataTable
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)
            Dim J As Integer
            For J = 0 To Lector.Rows.Count - 1
                PstrProducto = Lector.Rows(J)("StrIdProducto")

                'If Trim(PstrProducto) <> PstrProducto Then
                'PstrProducto = Trim(PstrProducto)
                'Lector.Rows(J)("StrIdProducto") = PstrProducto
                'End If

                If Cl_FuncionesTexto.ReemplazaCaracter(PstrProducto, " ", "") <> PstrProducto Then
                    PstrProducto = Cl_FuncionesTexto.ReemplazaCaracter(PstrProducto, " ", "")
                    Lector.Rows(J)("StrIdProducto") = PstrProducto
                End If

            Next J
            Cmd.ActualizarDatosDataSet2("TB1", True)

            If Lector.Rows.Count < cantidad Then
                Cl_FuncionesForms.MensajeSatisfactorio(Lector.Rows.Count & " Registros Actualizados ")
            Else
                Cl_FuncionesForms.MensajeSatisfactorio(Lector.Rows.Count & " Registros Actualizados Repetir nuevamente el Proceso")
            End If
            Cmd = Nothing
            Lector = Nothing


        End If
    End Sub
    ''' <summary>
    ''' Elimana los espacios al final de las bodegas.
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub BodegaSinEspacio()
        If MsgBox("Esta seguro de  Quitar espacios al codigo de la bodega", vbYesNo) = vbYes Then
            Dim PIntBodega As String
            Dim Strsql As String
            Dim Cmd As Cl_EjecutarSQL
            Dim CmdDetalle As Cl_EjecutarSQL
            Dim Lector As DataTable
            Dim LectorDetalle As DataTable
            Dim cantidad As Integer = 500000
            Dim J As Integer
            Dim i As Integer


            Strsql = "SELECT Top " & cantidad & " *" & vbCrLf
            'Strsql = "SELECT  *" & vbCrLf
            Strsql += "FROM TblDocumentos" & vbCrLf
            'Strsql += "WHERE StrProducto LIKE '% %'" & vbCrLf
            Strsql += "WHERE IntBodega LIKE ' %'" & vbCrLf
            Strsql += "or IntBodega LIKE '% '" & vbCrLf

            Cmd = New Cl_EjecutarSQL(1)
            Lector = New DataTable
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            If Lector.Rows.Count > 0 Then
                For J = 0 To Lector.Rows.Count - 1
                    PIntBodega = Lector.Rows(J)("IntBodega")
                    If Trim(PIntBodega) <> PIntBodega Then
                        PIntBodega = Trim(PIntBodega)
                        Lector.Rows(J)("IntBodega") = PIntBodega
                    End If

                Next J
                Cmd.ActualizarDatosDataSet2("TB1", True)
            End If



            Strsql = "SELECT Top " & cantidad & " *" & vbCrLf
            'Strsql = "SELECT  *" & vbCrLf
            Strsql += "FROM TblDetalleDocumentos" & vbCrLf
            'Strsql += "WHERE StrProducto LIKE '% %'" & vbCrLf
            Strsql += "WHERE IntBodega LIKE ' %'" & vbCrLf
            Strsql += "or IntBodega LIKE '% '" & vbCrLf

            CmdDetalle = New Cl_EjecutarSQL(1)
            LectorDetalle = New DataTable
            LectorDetalle = CmdDetalle.SelectSqlDataSet(Strsql, "TB1").Tables(0)
            If LectorDetalle.Rows.Count > 0 Then
                For i = 0 To LectorDetalle.Rows.Count - 1
                    PIntBodega = LectorDetalle.Rows(i)("IntBodega")
                    If Trim(PIntBodega) <> PIntBodega Then
                        PIntBodega = Trim(PIntBodega)
                        LectorDetalle.Rows(i)("IntBodega") = PIntBodega
                    End If

                Next i
                CmdDetalle.ActualizarDatosDataSet2("TB1", True)
            End If


            If Lector.Rows.Count < cantidad And LectorDetalle.Rows.Count < cantidad Then
                Cl_FuncionesForms.MensajeSatisfactorio("Registros Actualizados ")
            Else
                Cl_FuncionesForms.MensajeSatisfactorio("Registros Actualizados Repetir nuevamente el Proceso")
            End If
            Cmd = Nothing
            Lector = Nothing


        End If
    End Sub

    Private Sub ActualizaLineas()
        Dim Strsql As String
        Strsql = "UPDATE TblProductos " & vbCrLf
        Strsql += "SET TblProductos.StrLinea = TblGrupos.Strlinea" & vbCrLf
        Strsql += "From TblGrupos" & vbCrLf
        Strsql += "INNER JOIN TblProductos ON TblGrupos.StrIdGrupo = TblProductos.StrGrupo " & vbCrLf


        If Cl_Funciones.EjecutaInstruccion(Strsql, 1) = "OK" Then
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
        End If


    End Sub

    Private Sub AbrirCajon()
        Cl_FuncionesBD.AbrirCajon(True)

    End Sub


    Private Sub CboMUtilidad_EditValueChanged(sender As Object, e As EventArgs) Handles CboMUtilidad.EditValueChanged
		ChkEliminarTodo.Visible = False
		ChkActualizaCuota.Visible = False
        LblDescripcion.Text = ""
        Select Case CboMUtilidad.Text
            Case "Recorre Archivo"
                LblDescripcion.Text = "Opcion de lectura"
            Case "Cartera Periodos"
                LblDescripcion.Text = "Actualiza la cartera desde un periodo específico"
            Case "Inventario Periodos"
                LblDescripcion.Text = "Actualiza el Inventario desde un periodo específico"
            Case "Pedidos Periodos"
                LblDescripcion.Text = "Actualiza los Pedidos desde un periodo específico"
            Case "Actualiza Periodos"
                LblDescripcion.Text = "Actualiza los movimientos desde un periodo específico"
            Case "Abrir Periodos"
                LblDescripcion.Text = "Abre los periodos Guardados desde un periodo específico"
            Case "Guardar Periodos"
                LblDescripcion.Text = "Guarda los periodos Abiertos desde un periodo específico"
            Case "Bodega Detalle"
                LblDescripcion.Text = "Actualiza la Bodega en el detalle de los productos con la bodega del encabezado"
            Case "Naturaleza Pagos"
                LblDescripcion.Text = "Actualiza la naturaleza del movimiento bancario cuando no la tiene"

            Case "Crea Presentacion"
                LblDescripcion.Text = "Crea Presentación por defecto para los productos"
            Case "Crea Lotes"
                LblDescripcion.Text = "Crea Lote por defecto para los productos"
            Case "Actualiza Lineas"
                LblDescripcion.Text = "Actualiza la linea del producto con la linea del grupo del producto"
            Case "QuitarDV"
                LblDescripcion.Text = "Quita el Digito de Verificación a los terceros"
            Case "RecalculaDV"
                LblDescripcion.Text = "Recalcula el Dígito de Verificacion de los terceros"

            Case "Cartera Decimales"
                LblDescripcion.Text = "Redondea los decimales en la cartera"
            Case "Quita Espacios"
                LblDescripcion.Text = "Quita espacios finales al código del producto en el detalle de los documentos"
            Case "Productos Sin Espacio"
                LblDescripcion.Text = "Quita espacios al código del producto en el maestro de productos"

            Case "Abrir Cajon"
                LblDescripcion.Text = "Abre el Cajón Monedero"
            Case "Actualiza Id tercero"
                LblDescripcion.Text = "Actualiza la Identificación del Tercero Con el Codigo Auxiliar"
            Case "PlanContable"
                LblDescripcion.Text = "Actualiza las cuentas de nivel del plan contable"
            Case "Crea Dependencias"
                LblDescripcion.Text = "Crea Dependencias por defecto para los Terceros"
            Case "Actualiza Cuenta NIIF"
                LblDescripcion.Text = "Actualiza la Cuenta NIIF en los documentos de Pagos o Causaciones"
            Case "Elimina Documentos"
                LblDescripcion.Text = "Elimina un rango de documentos Contables"
            Case "Quita Espacios Bodega"
                LblDescripcion.Text = "Quita espacios al código de la bodega en los documentos"
            Case "Eliminar Documentos Factura E"
                LblDescripcion.Text = "Elimina los documentos pentientes de envio de la tabla Factura E"

            Case "Exportar Saldos Iniciales Inventarios"
                LblDescripcion.Text = "Genera un archivo de Excel con la estructura del detalle documentos " & vbCrLf
                LblDescripcion.Text += "con los saldos de inventario al periodo que se esta generando"

            Case "Exportar Saldos Iniciales CXC"
                LblDescripcion.Text = "Genera un archivo con la estructura del documentos " & vbCrLf
                LblDescripcion.Text += "con los saldos de de las CXC al periodo en que se genere."

            Case "Exportar Saldos Iniciales CXP"
                LblDescripcion.Text = "Genera un archivo con la estructura del documentos " & vbCrLf
                LblDescripcion.Text += "con los saldos de de las CXP al periodo en que se genere."

            Case "Desconectar Usuarios"
                LblDescripcion.Text = "Cambia el estado de los usuarios de activos a Inactivos " & vbCrLf
            Case "Crea Cuota Generica"
                LblDescripcion.Text = "Crea o Actualiza la cuota generica para los documentos que no la tengan" & vbCrLf
            Case Else
                LblDescripcion.Text = CboMUtilidad.Text
        End Select
        If CboMUtilidad.Text = "Elimina historico de Movimiento" Then
            LabelControl2.Visible = True
            CboAno.Visible = True
            CboAno.Text = Cl_VariablesGlobales.AgnoActual
            Select Case Cl_VariablesGlobales.IdAplicativo
                Case 1, 2, 4, 6
                    StrSqlAnos = "Select Intano From TblCalendarioAdm" & vbCrLf
                Case 3
                    StrSqlAnos = "Select Intano From TblCalendarioNom" & vbCrLf
                    StrSqlAnos += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

                Case Else
                    StrSqlAnos = "Select Intano From TblCalendarioAdm" & vbCrLf
            End Select
            StrSqlAnos += "Group by IntAno" & vbCrLf
            StrSqlAnos += "Order by IntAno desc" & vbCrLf
            Cl_Funciones.CargarCombo(CboAno, StrSqlAnos)
        Else
            LabelControl2.Visible = False
            CboAno.Visible = False

        End If

        Select Case CboMUtilidad.Text
            Case "Crea Cuota Generica"
                TblTransaccion.Visible = True
                TblTransaccion.Tabla = "TblTransacciones"
                TblTransaccion.titulo = "Transcción"
                GBFecha.Visible = True
                GBRecomendación.Visible = True
                TblTransaccion.Location = New Drawing.Point(9, 75)
                GBFecha.Location = New Drawing.Point(9, 110)
                GBRecomendación.Location = New Drawing.Point(9, 250)
                'ChkEliminarTodo.Visible = False
				'ChkActualizaCuota.Visible = True
				ChkActualizaCuota.Location = New Drawing.Point(250, 120)
            Case "Eliminar Registros Balanza"
                ChkEliminarTodo.Visible = True
                TblTransaccion.Visible = True
                TblTransaccion.Tabla = "TblBodegas"
                TblTransaccion.titulo = "Bodega"
                TblTransaccion._EsConsulta = True
                TblTransaccion.TxtClave.Text = "*"
                GBFecha.Visible = False
                GBRecomendación.Visible = False
            Case Else
                TblTransaccion.Visible = False
                GBFecha.Visible = False
                GBRecomendación.Visible = False
        End Select


    End Sub
    ''' <summary>
    ''' Actualiza la cuenta NIIF de los documentos de Pagos o Causaciones
    ''' </summary>
    ''' <Relation>Utilidades </Relation>
    ''' <remarks>
    ''' <see>
    '''  Cl_FuncionesForms
    '''  FrmSeleccionDocumentos
    ''' </see>
    ''' </remarks>
    Private Sub ActualizaDocumentos()
        Dim Docini As Long
        Dim DocFin As Long
        Dim Transaccion As String = "0"
        Try
            Dim frm As New FrmSeleccionDocumentos(Transaccion, Docini, DocFin, 3)
            Dim resp As DialogResult = frm.ShowDialog
            If resp = DialogResult.OK Then
                Transaccion = frm.Transaccion
                Docini = frm.DocumentoI
                DocFin = frm.DocumentoF

                Utilidades.GetActualizaDocumentos(Docini, DocFin, Transaccion)

            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub EliminaDocumentosContables()
        Dim Docini As Long
        Dim DocFin As Long
        Dim Comprobante As String = "0"
        Try
            Dim frm As New FrmSeleccionDocumentos(Comprobante, Docini, DocFin, 4)
            Dim resp As DialogResult = frm.ShowDialog
            If resp = DialogResult.OK Then
                Comprobante = frm.Transaccion
                Docini = frm.DocumentoI
                DocFin = frm.DocumentoF

                Utilidades.EliminaDocCon(Comprobante, Docini, DocFin)
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub


    Private Sub EliminarDocumentosTemporales()


        Try
            'se selecciona la transaccion
            If Cl_FuncionesForms.MensajeInterrogacion("Está seguro que desea eliminar todos los documentos temporales ", True) Then
                Utilidades.EliminarDocumentosTemporales()
            End If


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    ''' <summary>
    ''' élimina los documentos que estan en la base de datos y no han sincronizado a la dian en estado cero
    ''' </summary>
    Private Sub EliminaDocumentosFacturaE()
        If Cl_FuncionesForms.MensajeInterrogacion("Está seguro que desea eliminar los documentos que no se han sincronizado a la Dian ", True) Then
            Utilidades.EliminarDocumentosDian()
        End If
    End Sub

    Private Sub GenerarSaldosInventario()


        Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim dialogo As New SaveFileDialog()
        'Dim DgrDetalle As New HgiGrid

        dialogo.Filter = "Archivos Excel(*.xls)|*.xls"
        dialogo.ShowDialog()


        Dim opc As New DevExpress.XtraPrinting.XlsExportOptions
        opc.SheetName = "TblDetalleDocumentos"
        opc.ShowGridLines = False


        Try
            'DgrDetalle.GridView1 = Nothing

            DgrDetalle.DataSource = Cmd.SelectSqlDataSet(Utilidades.SqlsaldoInventario(), "TB1", False).Tables(0)
            DgrDetalle.AltoAnchoGrid(1050, 1050, 10)
            'DgrDetalle.GridView1.MoveLast()

            If dialogo.FileName <> "" Then
                DgrDetalle.GridView1.ExportToXls(dialogo.FileName, opc)
                If Cl_FuncionesForms.MensajeInterrogacion("Los datos se exportarón satisfactoriamente a:" & dialogo.FileName & " desea abrirlo?", False) = DialogResult.Yes Then
                    Cl_FuncionesArchivos.AbrirArchivo(dialogo.FileName)
                End If
            End If
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try



    End Sub

    Private Sub GenerarSaldosDeCartera(ByVal BoolCXC As Boolean)


        Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim dialogo As New SaveFileDialog()
        'Dim DgrDetalle As New HgiGrid

        dialogo.Filter = "Archivos Excel(*.Csv)|*.csv"
        dialogo.ShowDialog()




        Try

            DgrSaldosCartera.DataSource = Cmd.SelectSqlDataSet(Utilidades.SqlSaldosCartera(BoolCXC), "TB1", False).Tables(0)
            DgrSaldosCartera.AltoAnchoGrid(1050, 1050, 10)
            'DgrDetalle.GridView1.MoveLast()

            If dialogo.FileName <> "" Then
                DgrSaldosCartera.GridView1.ExportToCsv(dialogo.FileName)
                If Cl_FuncionesForms.MensajeInterrogacion("Los datos se exportarón satisfactoriamente a:" & dialogo.FileName & " desea abrirlo?", False) = DialogResult.Yes Then
                    Cl_FuncionesArchivos.AbrirArchivo(dialogo.FileName)
                End If
            End If
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Sub

    Private Sub EliminaMovimientoHistorico()
        If Cl_FuncionesForms.MensajeInterrogacion("Esta seguro de eliminar el movimiento, este proceso no se puede revertir, Se procedera a eliminar TODA la información del año seleccionado", False) = DialogResult.No Then
            Exit Sub
        End If
        Utilidades.ProcesoEliminaMovimientoHistorico(CboAno.Text)
    End Sub
    Private Sub EliminaRegistroBalanzas()
        If Cl_FuncionesForms.MensajeInterrogacion("Esta seguro de eliminar los registros de la balanza", False) = DialogResult.No Then
            Exit Sub
        End If
        Utilidades.ProcesoEliminaMovimientoHistorico(TblTransaccion, ChkEliminarTodo.Checked)
        Cl_FuncionesForms.MensajeInforma("Se realizo el porceso")
    End Sub

    Private Sub DesconectarUsuarios()
        If Cl_FuncionesForms.MensajeInterrogacion("Este proceso desconectará todos los usuarios del sistema, ¿Desea Continuar?", False) = DialogResult.No Then
            Exit Sub
        End If
        Utilidades.DesconectarUsuariosAplicativo()
        Cl_FuncionesForms.MensajeInforma("Se realizó el proceso")
    End Sub

    Private Sub CrearCuotaGenerica()
        Utilidades.CrearCuota(TblTransaccion.TxtClave.Text, DatFechaI.Text, DatFechaF.Text, ChkActualizaCuota.Checked)
        CarteraPeriodos("1")
    End Sub

    ''' <summary>
    ''' Permisos informe
    ''' </summary>
    ''' <param name="POpcion">Opción</param>
    ''' <relation>Negocio</relation>
    ''' <returns>??? True</returns>
    ''' <remarks><see>
    '''    Cl_VariablesGlobales
    ''' </see></remarks>
    Function PermisosUtilidades(ByVal POpcion As String) As Boolean
        Dim Strsql As String
        Dim POpcionI As String
        Dim POpcionF As String
        Dim cmd As New Cl_EjecutarSQL
        Dim dt As DataTable

        POpcionI = POpcion
        POpcionF = POpcion & "99999"
        Strsql = "SELECT IdOpcion as Opcion" & vbCrLf
        Strsql += ",Descripcion" & vbCrLf
        Strsql += "FROM TblOpciones" & vbCrLf
        Strsql += "INNER JOIN TblOpcXPerfil ON TblOpciones.IdOpcion = TblOpcXPerfil.Opcion" & vbCrLf
        Strsql += "INNER JOIN TblUsuariosXPerfil ON TblOpcXPerfil.Perfil = TblUsuariosXPerfil.Perfil" & vbCrLf
        Strsql += "WHERE TblUsuariosXPerfil.Usuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
        Strsql += "AND TblOpcXPerfil.Activado=1" & vbCrLf
        Strsql += "And  TblOpciones.OpcionPadre ='" & POpcionI & "'" & vbCrLf
        ' Strsql += "And TblOpciones.IdOpcion<='" & POpcionF & "'" & vbCrLf
        Strsql += "And TblOpciones.Edicion <= " & Cl_VariablesGlobales.IdEdicion & vbCrLf

        Strsql += "UNION" & vbCrLf
        Strsql += "SELECT IdOpcion as Opcion" & vbCrLf
        Strsql += ",Descripcion" & vbCrLf

        Strsql += "FROM TblOpcXUsuario" & vbCrLf
        Strsql += "INNER JOIN TblOpciones ON TblOpcXUsuario.Opcion = TblOpciones.IdOpcion" & vbCrLf
        Strsql += "WHERE Usuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
        Strsql += "AND Activado=1" & vbCrLf
        Strsql += "And TblOpciones.OpcionPadre = '" & POpcionI & "'" & vbCrLf
        'Strsql += "And TblOpciones.IdOpcion<='" & POpcionF & "'" & vbCrLf
        Strsql += "And TblOpciones.Edicion <= " & Cl_VariablesGlobales.IdEdicion & vbCrLf
        Strsql += "Order by Descripcion"
        dt = cmd.SelectSql(Strsql)
        'For j = 0 To dt.Rows.Count - 1
        CboMUtilidad.Properties.DataSource = dt
        'Items.Add(dt.Rows(j).Item("Descripcion"))

        ' Next

        Return True
    End Function

End Class