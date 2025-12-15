Imports FworkHgi
Imports HGInetFormularios
Imports System.Threading
Imports DevExpress.XtraReports.UI
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports System.IO
Imports DevExpress.XtraGrid.Views.Grid
Imports LibreriaGlobalHGInet

Public Class FrmConsultaCaso
    'Dim LECTOR As BindingSource
    Public cmd As New Cl_EjecutarSQL
    'Dim LECTORD As BindingSource
    Public cmdD As New Cl_EjecutarSQL
    Public Reporte As XtraReport
    Public Destino As Integer
    Public IntFormato As Integer
    Public FormatoCargado As Boolean = False
    Public trd As Thread
    Public IntTipoFormato As Integer
    Dim BolCerrado As Boolean
    'Dim PintCaso As Long
    Public CtrlForma As New CtrlConsultaCaso(Me)
    Public ControlesActivar(0) As Cl_Versiones.ControlesHgi
    Dim CmdGestion1 As FworkHgi.HgiBoton = New FworkHgi.HgiBoton()

    Private Sub FrmInicio_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        Cl_FuncionesForms.CentrarForma(Me)

        ControlesActivar(0).pcontrol = Me.CmdGestion1
        ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Gestion
        ControlesActivar(0).pOculta = True

        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "10713")
        End Select

        CtrlForma.EstablecerFormato()
        'se valida si permite modificar las fechas
        If Cl_FuncionesBD.GetEmpresaCampoBoolean("IntModFechas") Then
            DatFecha1.Enabled = False
            DatFecha2.Enabled = False
        End If
        Try
            LblFecha1.Text = Cl_VariablesGlobales.CrmDesFecha1
        Catch ex As Exception
            LblFecha1.Text = "Fecha1"
        End Try
        Try
            LblFecha2.Text = Cl_VariablesGlobales.CrmDesFecha2
        Catch ex As Exception
            LblFecha1.Text = "Fecha2"
        End Try
        TblTipo1.TxtClave.Text = Cl_FuncionesBD.GetDefectoTabla("TblTiposEvento")
        TblNivel.TxtClave.Text = Cl_FuncionesBD.GetDefectoTabla("TblNivelEvento")
        TblEstado.TxtClave.Text = Cl_FuncionesBD.GetDefectoTabla("TblEstados")
        CtrlForma.LeerEvento(True, 0)

        DgrEvento1.Focus()
        Tiempo.Interval = Cl_VariablesGlobales.TiempoTareas

    End Sub
    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub
    Private Sub Tercero_TeclaEnter(ByVal Sender As Object) Handles Tercero.TeclaEnter
        Try
            CtrlForma.LeerEvento(True, 0)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub TipoEventoTeclaEnter(ByVal Sender As Object) Handles TblTipo1.TeclaEnter, TblNivel.TeclaEnter, TblEstado.TeclaEnter
        Try
            TblEstado.CampoClave1 = TblTipo1.TxtClave.Text
            CtrlForma.LeerEvento(True, 0)
        Catch ex As Exception

        End Try
    End Sub
    Private Sub DgrEvento_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrEvento1.CambiaFila
        Dim PIntCaso As Integer
        If TxtCaso.EditValue = 0 Then
            PIntCaso = DgrEvento1.GridView1.GetRowCellDisplayText(DgrEvento1.GridView1.FocusedRowHandle, "Caso")
        Else
            PIntCaso = TxtCaso.EditValue
        End If
        MostrarCaso(PIntCaso)
    End Sub
    Private Sub MostrarCaso(ByVal PIntcaso As Integer)
        Try

            If PIntcaso = 0 Then
                Exit Sub

            End If
            With DgrEvento1.GridView1
                TblEnviar.TxtClave.Text = ""
                TxtSolicita.Text = Cl_FuncionesBD.GetEventoCampoString(PIntcaso, "StrSolicito")
                TxtSintoma.Text = Cl_FuncionesBD.GetEventoCampoString(PIntcaso, "StrDescripcion")
                Diagnostico.TxtClave.Text = Cl_FuncionesBD.GetEventoCampoString(PIntcaso, "StrDiagnostico")
                TblArea.TxtClave.Text = Cl_FuncionesBD.GetEventoCampoString(PIntcaso, "StrArea")
                TblCausa.TxtClave.Text = Cl_FuncionesBD.GetEventoCampoString(PIntcaso, "StrCausa")
                Solucion.Text = Cl_FuncionesBD.GetEventoCampoString(PIntcaso, "StrSolucion")
                TblVersion.TxtClave.Text = Cl_FuncionesBD.GetEventoCampoString(PIntcaso, "StrVersion")
                TblTipoC.TxtClave.Text = Cl_FuncionesBD.GetEventoCampoString(PIntcaso, "StrTipoEvento")
                Cl_VariablesGlobales.CRMTipoEvento = TblTipoC.TxtClave.Text
                Try
                    TblEstadoC.TxtClave.Text = Cl_FuncionesBD.GetEventoCampoInteger(PIntcaso, "IntEstado")
                Catch ex As Exception

                End Try
                BolCerrado = False
                If Cl_FuncionesBD.GetEstadoCampoString(TblEstadoC.TxtClave.Text, "IntEditar") = "0" Then
                    BolCerrado = True
                End If

                TblNivelC1.TxtClave.Text = Cl_FuncionesBD.GetEventoCampoByte(PIntcaso, "IntNivel")
                Tercero.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Tercero")
                'LblTelefono.Text = Cl_FuncionesBD.GetEventoCampoString(PIntcaso, "StrSolicito")

                TxtTelefono.Text = "Tel." & Cl_FuncionesBD.GetTerceroCampoString(Tercero.TxtClave.Text, "StrTelefono")
                TxtSolicita.ToolTip = "Tel." & Cl_FuncionesBD.GetTerceroCampoString(Tercero.TxtClave.Text, "StrTelefono")

                Referencia.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Referencia")
                TxtDP.Text = Cl_FuncionesBD.GetDirectoresProyecto(Tercero.TxtClave.Text, Referencia.TxtClave.Text, 0)

                MostrarDirectoresDeProyecto()

                DatFecha1.Text = Cl_FuncionesBD.GetEventoCampoFecha(PIntcaso, "DatFechaProy")
                DatFecha2.Text = Cl_FuncionesBD.GetEventoCampoFecha(PIntcaso, "DatFecha2")
                ChkReqAccion1.Checked = Cl_FuncionesBD.GetEventoCampoByte(PIntcaso, "IntReqAccion")

                TxtAccion.EditValue = Cl_FuncionesBD.GetEventoCampoInteger(PIntcaso, "IntAccion")
                ChkSatisfecho.Checked = Cl_FuncionesBD.GetEventoCampoByte(PIntcaso, "IntSatisfaccion")

                TblUsuarioAsignado.TxtClave.Text = Cl_FuncionesBD.GetEventoCampoString(PIntcaso, "StrUsuarioAsignado")
                If TblUsuarioAsignado.TxtClave.Text = "" Then
                    TblUsuarioAsignado.TxtClave.Text = "admin"
                End If
                CmdActualizaCaso.Enabled = Not BolCerrado
                CmdNuevo.Enabled = Not BolCerrado
                CmdActualizar.Enabled = Not BolCerrado
            End With
            CtrlForma.LeerDetEvento(False, PIntcaso)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub CmdActualizar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdActualizar.Click
        ' se valida la referencia del tercero  para permitir crear caso
        If ValidaReferenciaTercero() = False Then
            Exit Sub

        End If
        ' se valida si el caso esta cerrado para continuar con el porceso.
        If Cl_FuncionesBD.GetEstadoCampoString(Cl_FuncionesBD.GetEventoCampoInteger(TxtCaso.Text, "IntEstado"), "IntEditar") = "0" Then
            Cl_FuncionesForms.MensajeCritico("Caso Esta Cerrado")
            Exit Sub
        End If

        Try
            If Cl_FuncionesBD.GetDetalleEventosSinCerrar(TxtCaso.EditValue) > 0 Then
                CtrlForma.FinalizaActividad(TxtCaso.EditValue)
                If BolCerrado Then
                    Cl_FuncionesForms.MensajeCritico("Caso Esta Cerrado")
                Else
                    CtrlForma.ActualizaCaso1(TxtCaso.EditValue, 0)

                End If
            Else
                CtrlForma.ActualizaCaso1(TxtCaso.EditValue, 1)
            End If

        Catch ex As Exception

        End Try



        CmdNuevo.Focus()
    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdNuevo.Click
        If BolCerrado Then
            Cl_FuncionesForms.MensajeCritico("Caso Esta Cerrado")
        Else

            CtrlForma.IniciaActividad(TxtCaso.EditValue)
        End If
    End Sub

    'Private Sub CmdActualizaCaso_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdActualizaCaso.Click
    '	Try

    '		If BolCerrado Then
    '			Cl_FuncionesForms.MensajeCritico("Caso Esta Cerrado")
    '		Else
    '               CtrlForma.ActualizaCaso1(TxtCaso.EditValue, 1)

    '		End If
    '	Catch ex As Exception

    '	End Try
    'End Sub
    Private Sub DgrDet_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDet.CambiaFila
        With DgrDet.GridView1
            TblActividad.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Act")
            Detalle.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Detalle")
        End With

    End Sub

    Private Sub DgrEvento_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles DgrEvento1.DoubleClick
        TxtCaso.EditValue = DgrEvento1.GridView1.GetRowCellDisplayText(DgrEvento1.GridView1.FocusedRowHandle, "Caso")
        If TxtCaso.EditValue = "" Then
            Exit Sub
        End If
        CtrlForma.TomaCaso(TxtCaso.EditValue)
        MostrarCaso(TxtCaso.EditValue)
    End Sub


    Private Sub Caso_TeclaEnter(ByVal Sender As Object) Handles TxtCaso.TeclaEnter
        If TxtCaso.Text = "" Then
        Else
            CtrlForma.LeerEvento(True, 1)
        End If

    End Sub


    Private Sub DgrEvento_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DgrEvento1.KeyDown, DgrEvento1.EditorKeyDown
        ' se valida si se esta en la columna prioridad
        If DgrEvento1.GridView1.FocusedColumn.FieldName = "Pr" Then
            'se valida si se preciono la tecla +, -  ó  F4
            If (e.KeyCode = 187 Or e.KeyCode = 189) Then
                Dim PValor As Integer
                Dim PstrCaso As String
                With DgrEvento1.GridView1
                    PValor = .GetRowCellValue(.FocusedRowHandle, "Pr")
                End With
                If e.KeyCode = 187 Then
                    PValor = PValor + 1
                End If
                If e.KeyCode = 189 Then
                    PValor = PValor - 1
                End If
                If PValor < 0 Then
                    PValor = 0

                End If



                With DgrEvento1.GridView1
                    PstrCaso = .GetRowCellValue(.FocusedRowHandle, "Caso")
                    .SetRowCellValue(.FocusedRowHandle, "Pr", PValor)
                End With

                CtrlForma.ActualizaPrioridadCaso(PValor, PstrCaso)

            End If
        End If


        If e.KeyData = Keys.F5 Then
            CtrlForma.LeerEvento(True, 0)
        End If


        If e.Shift = False Then
            Select Case e.KeyCode
                Case Keys.L
                    'Valida si no tiene permisos
                    With DgrEvento1.GridView1
                        'Valida si el documento ya se imprimio y no tiene permiso de Gestion
                        If Cl_FuncionesBD.GetDocumentoCampoInteger(.GetRowCellValue(.FocusedRowHandle, "Tr"), .GetRowCellValue(.FocusedRowHandle, "Doc"), "Impresiones") > 0 And CmdGestion1.Tag = False Then
                            Exit Sub
                        End If
                        'Validación de la lista de chequeo
                        If Cl_FuncionesBD.GetTransaccionCampoByte(.GetRowCellValue(.FocusedRowHandle, "Tr"), "IntManLista") Then

                            Dim dt As DataTable = CtrlForma.GetTblDetalleDocumento(.GetRowCellValue(.FocusedRowHandle, "Tr"), .GetRowCellValue(.FocusedRowHandle, "Doc"))
                            If dt.Rows.Count > 0 Then
                                Dim i As Integer
                                For i = 0 To dt.Rows.Count - 1
                                    If Cl_FuncionesBD.GetProductoCampoByte(dt.Rows(i)("StrProducto"), "IntListaChequeo") Then
                                        Dim talla As String = "0"
                                        Dim color As String = "0"
                                        Dim bodega As String = "0"
                                        Dim serie As String = "0"
                                        Dim serie1 As String = "0"

                                        Try
                                            talla = dt.Rows(i)("StrTalla")
                                            color = dt.Rows(i)("StrColor")
                                            bodega = dt.Rows(i)("IntBodega")
                                            serie = dt.Rows(i)("StrSerie")
                                            serie1 = dt.Rows(i)("StrSerie1")
                                        Catch ex As Exception

                                        End Try
                                        Dim Frm As FrmListaChequeo = New FrmListaChequeo(dt.Rows(i)("IntTransaccion").ToString(), dt.Rows(i)("IntDocumento"),
                                                                                         dt.Rows(i)("StrProducto"), dt.Rows(i)("StrLote"), talla, color, bodega,
                                                                                         serie, serie1, False, CmdGestion1, False, False)

                                        Frm.ShowDialog()
                                        Exit For
                                    End If
                                Next


                            End If

                        End If
                    End With
            End Select
        End If

    End Sub

    Private Sub BtnImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImprimir.Click
        CtrlForma.ImprimirCaso(TxtCaso.EditValue)
    End Sub
    Private Sub CmdConsulta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdConsultaSintoma.Click
        CtrlForma.LeerEvento(True, 2)
    End Sub

    Private Sub CmdConsultasolucion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdConsultasolucion.Click
        CtrlForma.LeerEvento(True, 3)
    End Sub

    Private Sub HgiLabel6_Click(sender As Object, e As EventArgs)
        With TxtDP
            Try
                .Text = Cl_FuncionesBD.GetAplicativoCampoString(Tercero.TxtClave.Text, Referencia.TxtClave.Text, "StrDP")
                .Text += " - "
                .Text += Cl_FuncionesBD.GetAplicativoCampoString(Tercero.TxtClave.Text, Referencia.TxtClave.Text, "StrDPS")
            Catch ex As Exception
                .Text = ""

            End Try
        End With


    End Sub

    Private Sub CboTipo_EditValueChanged(sender As Object, e As EventArgs) Handles CboPerfil.EditValueChanged
        Dim fila As DataRowView
        fila = CboPerfil.GetSelectedDataRow
        TxtSolicita.Text = fila.Item(1).ToString
    End Sub

    Private Sub DgrEvento1_CambiaColumna(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrEvento1.CambiaColumna
        Dim PstrCampo As String = ""
        Dim pvalor As Integer

        DgrEvento1.ContextMenuStrip = Nothing
        With DgrEvento1.GridView1
            PstrCampo = e.FocusedColumn.FieldName
            If Cl_VariablesGlobales.MostrarTransDoc Then
                Try

                    Select Case PstrCampo
                        Case "Tr"
                            DgrEvento1.ContextMenuStrip = ContextMenuStrip1()
                            pvalor = .GetRowCellValue(.FocusedRowHandle, "Pr")
                            CtrlForma.ActualizaPrioridadCaso(pvalor, .GetRowCellValue(.FocusedRowHandle, "Caso"))
                    End Select
                Catch ex As Exception

                End Try
            Else
                Try

                    Select Case PstrCampo
                        Case "Tercero"

                            pvalor = .GetRowCellValue(.FocusedRowHandle, "Pr")
                            CtrlForma.ActualizaPrioridadCaso(pvalor, .GetRowCellValue(.FocusedRowHandle, "Caso"))
                    End Select
                Catch ex As Exception

                End Try
            End If



        End With
    End Sub

    Private Sub VerDocumentoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VerDocumentoToolStripMenuItem.Click
        Dim transaccion As String
        Dim documento As Long
        Dim TipoTr As Byte

        With DgrEvento1.GridView1
            transaccion = .GetRowCellValue(.FocusedRowHandle, "Tr")
            documento = .GetRowCellValue(.FocusedRowHandle, "Doc")
        End With

        TipoTr = Cl_FuncionesBD.GetTransaccionCampoByte(transaccion, "intCausacion")
        CtrlVerDocumentos.MostrarDocumentosGrid(TipoTr, transaccion, documento)

    End Sub

    Private Sub DgrEvento1_MostrarMaestro(sender As Object, e As KeyEventArgs) Handles DgrEvento1.MostrarMaestro
        If e.KeyCode = Keys.F11 Then
            CL_FuncionesFormulario.TblTercero_MostrarMaestro(DgrEvento1.GridView1.GetRowCellValue(DgrEvento1.GridView1.FocusedRowHandle, "Tercero"))

        End If
    End Sub



    Private Sub Referencia_CambiaCodigo(Sender As Object)


    End Sub

    Private Sub BtnCrearCaso_Click(sender As Object, e As EventArgs) Handles BtnCrearCaso.Click
        Cl_FuncionesBD.CreaCaso(Detalle.Text, Tercero.TxtClave.Text, TblTipoC.TxtClave.Text, Referencia.TxtClave.Text, TxtSolicita.Text, "0", 0, 0, "", Nothing, TxtCaso.Text, True)
        CtrlForma.LeerEvento(True, 0)
    End Sub

    Public Sub MostrarDirectoresDeProyecto()
        Dim CMDFOR As New Cl_EjecutarSQL
        With CboPerfil
            .Properties.DisplayMember = "Contacto"
            .Properties.ValueMember = "Id"
            .Properties.DataSource = CMDFOR.SelectSql(Cl_FuncionesBD.GetSqlDPNom(Tercero.TxtClave.Text, Referencia.TxtClave.Text, 0))
            .Properties.DropDownRows = 5

        End With
    End Sub

    Private Sub Referencia_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles Referencia.Validating

        ValidaReferenciaTercero()

    End Sub

    Public Function ValidaReferenciaTercero() As Boolean
        Dim StrMsg As String = ""

        Try
            If Cl_FuncionesBD.GetEmpresaCampoByte("IntCasoValidaContrato") = 1 Then
                If Cl_FuncionesBD.TerceroReferenciaValida(Tercero.TxtClave.Text, Referencia.TxtClave.Text, Date.Now.Date) = False Then
                    StrMsg = "Tercero Referencia Invalido"
                    Cl_FuncionesForms.MensajeCritico(StrMsg)
                    DxErrorProvider1.SetError(TryCast(Referencia.TxtClave, BaseEdit), "")
                    DxErrorProvider1.SetIconAlignment(Referencia, ErrorIconAlignment.BottomRight)
                    DxErrorProvider1.SetError(Referencia, StrMsg, ErrorType.Critical)
                    Referencia.Focus()
                    Return False
                End If
                MostrarDirectoresDeProyecto()
            End If
        Catch ex As Exception

        End Try
        Return True
    End Function

    Private Sub Tiempo_Tick(sender As Object, e As EventArgs) Handles Tiempo.Tick
        CtrlForma.LeerEvento(True, 0)
    End Sub

    Private Sub ChkActualizar_CheckedChanged(sender As Object, e As EventArgs) Handles ChkActualizar.CheckedChanged
        If ChkActualizar.Checked Then
            Tiempo.Enabled = True
        Else
            Tiempo.Enabled = False
        End If
    End Sub




    Private Sub MyGridView_RowStyle(ByVal sender As Object, ByVal e As RowStyleEventArgs)
        Dim quantity As Integer = Convert.ToInt32(DgrEvento1.GridView1.GetRowCellValue(e.RowHandle, "QuantityField"))

        If quantity < 0 Then
            e.Appearance.BackColor = Color.Red
        Else
            e.Appearance.BackColor = Color.LightGreen
        End If

        e.HighPriority = True   'override any other formatting  
    End Sub

    Private Sub DgrEvento1_RowStyle(sender As Object, e As RowStyleEventArgs) Handles DgrEvento1.RowStyle
        'se valida si se cambia la grit de color
        Try
            Dim Estado As Integer
            Dim Prioridad As Integer
            Dim ColorGrid As Integer
            Select Case Cl_VariablesGlobales.CRMColorEstado
                Case 1
                    Estado = Convert.ToInt32(DgrEvento1.GridView1.GetRowCellValue(e.RowHandle, "Estado"))

                    ColorGrid = Cl_FuncionesBD.GetEstadoCampoInteger(Estado, "IntColor")
                    e.Appearance.BackColor = Color.FromArgb(ColorGrid)
                    'Anula cualquier otro formato de la grid
                    e.HighPriority = True
                Case 2
                    Prioridad = Convert.ToInt32(DgrEvento1.GridView1.GetRowCellValue(e.RowHandle, "Pr"))
                    Estado = DgrEvento1.GridView1.GetRowCellValue(e.RowHandle, "Caso")
                    Estado = Convert.ToInt32(DgrEvento1.GridView1.GetRowCellValue(e.RowHandle, "Estado"))
                    ColorGrid = Cl_FuncionesBD.GetTblPrioridadesEventosCampoInteger(Prioridad, "IntColor")
                    e.Appearance.BackColor = Color.FromArgb(ColorGrid)
                    'Anula cualquier otro formato de la grid
                    e.HighPriority = True
            End Select



        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try


    End Sub

    Private Sub TblTipoC_TeclaEnter(Sender As Object) Handles TblTipoC.TeclaEnter
        TblEstadoC.CampoClave1 = TblTipoC.TxtClave.Text
    End Sub

    Private Sub TblEstadoC_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles TblEstadoC.Validating
        TblEstadoC.CampoClave1 = TblTipoC.TxtClave.Text
    End Sub

    Private Sub TblTipo1_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles TblTipo1.Validating
        TblEstadoC.CampoClave1 = TblTipoC.TxtClave.Text

    End Sub


End Class