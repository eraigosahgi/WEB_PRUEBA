Imports FworkHgi
Imports System.Threading
Public Class FrmCambioPeriodo
    Public FuncionesForms As New Cl_FuncionesForms(Me)
    Dim Versiones As New Cl_Versiones(Me)
    Dim comando As New Cl_EjecutarSQL
    Dim LECTOR As BindingSource
    Dim AnoI As Integer
    Dim PeriodoI As Integer
    Dim AnoF As Integer
    Dim PeriodoF As Integer
    Dim StrSqlAnos As String
    Dim UsuarioXPerfil As Boolean
    Dim Trdcartera As Thread
    Dim TrdPedidos As Thread
    Dim cmd As New Cl_EjecutarSQL
    Dim EjecutaProcesos As Boolean = True

    Public Sub New(Optional ByVal UsuarioPerfil As Boolean = False)
        InitializeComponent()
        UsuarioXPerfil = UsuarioPerfil
        HgiCTPerfil.Visible = UsuarioPerfil
    End Sub

    Private Sub FrmLoad(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim StrSql As String
        CboModo.Enabled = False
        If Cl_VariablesGlobales.ModoGral = 2 Then
            CboModo.Enabled = True
        Else

            StrSql = "Update TblUsuarios set IntModoCo = " & Cl_VariablesGlobales.ModoGral & vbCrLf
            StrSql += "FROM TBLUSUARIOS WHERE StrIdUsuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
            StrSql += " "
            Cl_Funciones.EjecutaInstruccion(StrSql, 1)
        End If
        With CboModo.Properties
            .DisplayMember = "Descripcion"
            .ValueMember = "Codigo"
            .DataSource = Cl_Funciones.GetDatosFijos("ModoCon")
            .PopulateColumns()
        End With


        EjecutaProcesos = Cl_FuncionesBD.GetEmpresaCampoByte("IntProcesosAdm")
        If EjecutaProcesos Then
            EjecutaProcesos = Cl_VariablesGlobales.Usuario.Procesos
        End If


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
        StrSql = SqlUsuario("")
        LECTOR = New BindingSource
        LECTOR.DataSource = comando.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
        LECTOR.MoveFirst()
        'Enlazar cada campo al bildingSource
        HgiTextIdEmpleado.DataBindings.Add(New Binding("Text", LECTOR, "StrIdUsuario", True))
        CboEmpresa.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "IntEmpresa", True))
        CboAno.DataBindings.Add(New Binding("Text", LECTOR, "IntAno", True))
        CboPeriodo.DataBindings.Add(New Binding("Text", LECTOR, "IntPeriodo", True))
        CboModo.DataBindings.Add(New Binding("EditValue", LECTOR, "Modo", True))
        TxtValorLetras.DataBindings.Add(New Binding("Text", LECTOR, "Moneda", True))
        ChkIconosMenu.DataBindings.Add(New Binding("checked", LECTOR, "Grafico", True))

        'Llenar el combo de años

        Cl_Funciones.CargarCombo(CboAno, StrSqlAnos)

        Cl_FuncionesForms.CentrarForma(Me)
        AnoI = CboAno.EditValue
        PeriodoI = CboPeriodo.EditValue



    End Sub

    Public Function SqlUsuario(ByVal usuario As String) As String
        Dim StrSql As String

        StrSql = "Select StrIdUsuario"
        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1, 6

                StrSql += ",IntEmpresaAd As IntEmpresa"
                StrSql += ",IntAnoAd As IntAno"
                StrSql += ",IntPeriodoAd As IntPeriodo"

            Case 2

                StrSql += ",IntEmpresaCo As IntEmpresa"
                StrSql += ",IntAnoCo As IntAno"
                StrSql += ",IntPeriodoCo As IntPeriodo"
            Case 3
                StrSql += ",IntEmpresaNo As IntEmpresa"
                StrSql += ",IntAnoNo As IntAno"
                StrSql += ",IntPeriodoNo As IntPeriodo"
            Case 4
                StrSql += ",IntEmpresaPo As IntEmpresa"
                StrSql += ",IntAnoPo As IntAno"
                StrSql += ",IntPeriodoPo As IntPeriodo"

            Case Else
                StrSql = StrSql & ",IntEmpresaAd As IntEmpresa"
                StrSql = StrSql & ",IntAnoAd As IntAno"
                StrSql = StrSql & ",IntPeriodoAd As IntPeriodo"
        End Select
        StrSql = StrSql & ",IntModoCo As Modo"
        StrSql = StrSql & ",Grafico As Grafico"
        StrSql = StrSql & ",StrMoneda As Moneda"
        StrSql = StrSql & " FROM TBLUSUARIOS" & vbCrLf

        If usuario <> "" Then
            StrSql = StrSql & " WHERE StrIdUsuario = '" & usuario & "'"
        ElseIf HgiCTPerfil.TxtClave.Text <> "" Then
            StrSql = StrSql & " inner join TblUsuariosXPerfil on TBLUSUARIOS.StrIdUsuario=TblUsuariosXPerfil.Usuario" & vbCrLf
            StrSql = StrSql & " WHERE TblUsuariosXPerfil.Perfil =" & HgiCTPerfil.TxtClave.Text & vbCrLf
        Else
            StrSql = StrSql & " WHERE StrIdUsuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'"
        End If


        Return StrSql
    End Function




    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
        Try
            Dim result As String = ""
            'Valida si el llamado del formulario es desde Perfiles
            If UsuarioXPerfil Then
                Dim StrSql As String
                comando = New Cl_EjecutarSQL
                Dim dt As DataTable = New DataTable
                Dim i As Integer

                StrSql = SqlUsuario("")
                dt = comando.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

                For i = 0 To dt.Rows.Count - 1
                    dt.Rows(i)("IntPeriodo") = CboPeriodo.Text
                    dt.Rows(i)("IntAno") = CboAno.Text
                    dt.Rows(i)("IntEmpresa") = CboEmpresa.TxtClave.Text
                    dt.Rows(i)("Modo") = CboModo.EditValue
                    dt.Rows(i)("Moneda") = TxtValorLetras.Text
                Next
            End If

            LECTOR.EndEdit()
           

            BtnAceptar.Enabled = False
            If comando.ds.HasChanges Then
                If ValidaDatos() Then

                    'Valida si el llamado del formulario es desde Perfiles
                    If UsuarioXPerfil Then
                        ''se copia toda la información de la tabla en un nuevo DataSet
                        Dim dataset As DataSet = comando.ds.Copy

                        For Each dr As DataRow In dataset.Tables(0).Rows
                            Dim dt As DataTable = New DataTable
                            Dim i As Integer

                            Dim StrSql As String = SqlUsuario(dr.Item(0))
                            dt = comando.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

                            For i = 0 To dt.Rows.Count - 1
                                dt.Rows(i)("IntPeriodo") = CboPeriodo.Text
                                dt.Rows(i)("IntAno") = CboAno.Text
                                dt.Rows(i)("IntEmpresa") = CboEmpresa.TxtClave.Text
                                dt.Rows(i)("Modo") = CboModo.EditValue
                                dt.Rows(i)("Moneda") = TxtValorLetras.Text
                            Next

                            result = comando.ActualizarDatosDataSet2("TB1")
                        Next
                    Else
                        result = comando.ActualizarDatosDataSet2("TB1")
                    End If

                    If result = "OK" Then
                        Cl_VariablesGlobales.AgnoActual = CInt(CboAno.Text)
                        Cl_VariablesGlobales.PeriodoActual = CInt(CboPeriodo.Text)
                        Cl_VariablesGlobales.EmpresaActual = CInt(CboEmpresa.TxtClave.Text)
                        Cl_VariablesGlobales.ModoActual = CInt(CboModo.EditValue)
                        Select Case Cl_VariablesGlobales.IdAplicativo
                            Case 3
                                Cl_VariablesGlobales.MesActual = Cl_FuncionesBD.GetCalendarioNomCampoInteger(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntMes")
                        End Select
                        Versiones.SetParametrosApliacion()
                        'CL_FuncionesAdmin.MostrarEmpresaYPeriodo()
                        'Cl_Versiones.ActivarMenuPpal(Cl_VariablesGlobales.FormaPpal)
                        'Cl_Versiones.MostrarEmpresayPeriodo(Cl_VariablesGlobales.FormaPpal)
                        If EjecutaProcesos Then
                            Procesos()
                        End If
                    Else
                        Cl_FuncionesForms.MensajeError(result)
                        LECTOR.CancelEdit()
                        LECTOR.RemoveCurrent()
                    End If

                    'Se actualiza valor de la UVT cuando se cambia de año
                    If AnoI <> CboAno.Text Then
                        Cl_VariablesGlobales.ValorUVT = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntUVT")
                    End If
                Else
                    If Cl_FuncionesBD.ValidaCalendario(Me, CboAno.Text, CboPeriodo.Text, False) = False Then
                        Dim Barra As New HgiNavegar
                        If Cl_Versiones.ActivarOperacionesBarra(Barra, "ACalendario") = True Or Cl_VariablesGlobales.IdAplicativo = 6 Then
                            If Cl_FuncionesForms.MensajeInterrogacion("El periodo no ha sido creado, desea crearlo ahora?", False) = DialogResult.Yes Then
                                'Cl_VariablesGlobales.AgnoActual = CboAno.Text

                                Select Case Cl_VariablesGlobales.IdAplicativo
                                    Case 1, 2, 4, 6
                                        Cl_Funciones.MostrarMaestro("TblCalendario", CboAno.Text)
                                    Case 3
                                        Cl_Funciones.MostrarMaestro("TblCalendarioNom", CboAno.Text)
                                End Select

                            Else
                                CboPeriodo.Focus()
                            End If
                        Else
                            Cl_FuncionesForms.MensajeAdvertencia("El periodo no ha sido creado")
                        End If

                    End If
                End If
            End If


            Me.Close()
            BtnAceptar.Enabled = True
        Catch ex As Exception
            BtnAceptar.Enabled = True
        End Try
    End Sub
    Public Function ValidaDatos() As Boolean
        ValidaDatos = True
        If Cl_FuncionesBD.ValidaCalendario(Me, CboAno.Text, CboPeriodo.Text, False) = False Then
            ValidaDatos = False
        End If

        If Cl_FuncionesBD.EmpresaValidaApl(Me.CboEmpresa.TxtClave.Text) = 0 Then
            Cl_FuncionesForms.MensajeCritico("Empresa " & CboEmpresa.TxtClave.Text & " No Configurada para el Aplicativo")
            ValidaDatos = False
        End If



    End Function
    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Private Sub Ano_EditValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CboAno.EditValueChanged
        Dim StrSql As String
        StrSql = "Select IntPeriodo " & vbCrLf
        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1, 2, 4, 6
                StrSql += "From TblCalendarioAdm" & vbCrLf
            Case 3
                StrSql += "From TblCalendarioNom" & vbCrLf
            Case Else
                StrSql += "From TblCalendarioAdm" & vbCrLf
        End Select

        StrSql += "Where IntAno = " & CboAno.Text
        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 3
                StrSql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
            Case Else
        End Select
        StrSql += "Group by IntPeriodo" & vbCrLf
        StrSql += "Order by IntPeriodo desc" & vbCrLf
        Cl_Funciones.CargarCombo(CboPeriodo, StrSql)
    End Sub

    Private Sub LabelControl2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LabelControl2.Click

    End Sub
    Private Sub Procesos()
        Dim ProcesoBD As New Cl_FuncionesBD(Me)
        Dim ProcesoInv As New CL_FuncionesInv()
        Dim ProcesoCon As New Cl_FuncionesContables(Me)


        Dim j As Integer
        AnoF = CboAno.EditValue
        PeriodoF = CboPeriodo.EditValue
        If AnoI = AnoF Then
            If PeriodoF > PeriodoI Then
                For j = PeriodoI + 1 To PeriodoF
                    Cl_VariablesGlobales.BarraProgresoMensaje1 = "Periodo " & j & " de " & Cl_VariablesGlobales.AgnoActual
                    Select Case Cl_VariablesGlobales.IdAplicativo
                        Case 1, 4
                            ProcesarCartera(Cl_VariablesGlobales.EmpresaActual, Cl_VariablesGlobales.AgnoActual, j)
                            ProcesarPedidos(Cl_VariablesGlobales.AgnoActual, j)
                            ProcesoInv.GeneraInventario(Cl_VariablesGlobales.AgnoActual, j, "0", 0, 1, 1, 0, Date.Now.Date, "0", 0, 0, False)
                            If Cl_VariablesGlobales.TipoPuntos = 1 Then
                                Cl_FuncionesBD.GeneraPuntos(Cl_VariablesGlobales.EmpresaActual, Cl_VariablesGlobales.AgnoActual, j, 0, "*", False)
                            End If

                        Case 2

                            ProcesoCon.ActualizaMovimiento(Cl_VariablesGlobales.AgnoActual, j, 1, False)
                    End Select



                Next j
            End If
        End If
        ProcesoBD = Nothing
        ProcesoInv = Nothing
        ProcesoCon = Nothing
    End Sub

    Private Sub ProcesarCartera(ByVal PIntEmpresa As Integer, ByVal PintAno As Integer, ByVal PintPeriodo As Integer)
        Dim ProcesoBD As New Cl_FuncionesBD(Me)
        Cl_Versiones.EstablecerConfiguracionRegional()
        Trdcartera = New Thread(DirectCast(Sub() ProcesoBD.GeneraCartera(PIntEmpresa, PintAno, PintPeriodo, 0, False), ThreadStart))
        Trdcartera.IsBackground = True
        Trdcartera.Start()
    End Sub

    Private Sub ProcesarPedidos(ByVal PintAno As Integer, ByVal PintPeriodo As Integer)
        Dim ProcesoBD As New Cl_FuncionesBD(Me)
        Cl_Versiones.EstablecerConfiguracionRegional()
        TrdPedidos = New Thread(DirectCast(Sub() ProcesoBD.GeneraSaldosPedido(0, PintAno, PintPeriodo, 0, 0, False), ThreadStart))
        TrdPedidos.IsBackground = True
        TrdPedidos.Start()
        TrdPedidos.Join()
    End Sub
    Private Sub PanelPpal_Paint(sender As Object, e As PaintEventArgs) Handles PanelPpal.Paint

    End Sub
End Class