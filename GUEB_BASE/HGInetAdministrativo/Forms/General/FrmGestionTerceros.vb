Imports FworkHgi
Imports System.Array
Imports System.IO
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraScheduler
Imports HGInetFormularios
Imports LibreriaGlobalHGInet.ObjetosComunes.Mensajeria
Imports LibreriaGlobalHGInet.HgiNet.Controladores

Public Class FrmGestionTerceros
    'Dim comando As New Cl_EjecutarSQL
    'Dim LECTOR As BindingSource
    'Dim Strsql As String
    Dim CmdDocumentos As New Cl_EjecutarSQL
    Dim CmdGestionDoc As New Cl_EjecutarSQL
    Dim CmdCartera As New Cl_EjecutarSQL
    Dim CmdEmails As New Cl_EjecutarSQL
    Dim transaccion As String = ""
    Dim documento As Long
    Dim TipoTr As Byte
    Dim PstrCampo As String = ""
    Public TxtCosto As New HgiText
    'Dim look As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit

    'Public ControlesActivar(1) As Cl_Versiones.ControlesHgi
    Dim StrOpcion As String



    Private Sub Frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        'ControlesActivar(0).pcontrol = Me.CmdEliminar
        'ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Eliminar
        'ControlesActivar(1).pcontrol = Me.BtnCargar
        'ControlesActivar(1).popcion = Cl_Versiones.AccionFrm.Editar

        Cl_Versiones.ActivarOpcionesxCampo(CObj(TxtCosto), "1011501")

        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1
                StrOpcion = "10722"

            Case Else
                StrOpcion = "10722"


        End Select
        'Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, StrOpcion)
        Cl_FuncionesForms.CentrarForma(Me)
    End Sub






    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub


    Private Sub Tbl_TeclaEnter(ByVal Sender As Object) Handles TblTerceros.TeclaEnter
        Try
            LeerDocumentos()
            LeerCartera()
            If ChkTraza.Checked Then
                LeerEmailsEnviados()
            End If

        Catch
        End Try
    End Sub
    Private Sub Datos()
        Dim frm As New FrmConsultaTercero(TblTerceros.TxtClave.Text)
        frm.ShowDialog()
    End Sub
    Public Sub LeerDocumentos()
        Dim StrSql As String = ""

        Try
            StrSql = " SELECT TblDocumentos.IntEmpresa as Empresa" & vbCrLf
            StrSql += ",TblDocumentos.IntTransaccion as Transaccion" & vbCrLf
            StrSql += ",TblDocumentos.IntDocumento as Documento" & vbCrLf
            StrSql += ",TblDocumentos.IntDocRef as DocRef"
            StrSql += ",TblDocumentos.DatFecha as Fecha" & vbCrLf
            StrSql += ",TblDocumentos.IntSubtotal as Valor"
            StrSql += ",TblDocumentos.IntIva as Iva"
            StrSql += ",TblDocumentos.IntTotal as Total" & vbCrLf

            StrSql += "FROM TblDocumentos" & vbCrLf
            StrSql += "INNER JOIN TblTransacciones on TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa And TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
            StrSql += "Where StrTercero = '" & TblTerceros.TxtClave.Text & "'" & vbCrLf
            StrSql += " and   TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            If ChkFacturas1.Checked Then
                StrSql += " And TblTransacciones.IntFactura = 1" & vbCrLf
            End If
            StrSql += "Order by TblDocumentos.DatFecha Desc" & vbCrLf

            CmdDocumentos = New Cl_EjecutarSQL()
            DgrDocumentos.DataSource = CmdDocumentos.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

            With DgrDocumentos.GridView1
                CmdDocumentos.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
                .Columns("Empresa").Visible = False
                DgrDocumentos.Formatogrid(False)
                DgrDocumentos.AltoAnchoGrid(900, 900, 7)


            End With

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
        GetDatosDocumento()
    End Sub
    Public Sub LeerCartera()
        Dim StrSql As String = ""
        Dim BolCuotaVis As Boolean = False
        Dim CuotaTexto As String = ""
        Dim BolGrupoVis As Boolean = False
        Dim GrupoTexto As String = ""

        Try

            Dim TipoCartera As Byte = Cl_FuncionesBD.GetEmpresaCampoInteger("IntCalculaCartera")

            Select Case TipoCartera
                Case 1
                    BolCuotaVis = True
                    CuotaTexto = "Cuota"
                Case 2
                    BolGrupoVis = True
                    GrupoTexto = "Grupo"
                    BolCuotaVis = True
                    CuotaTexto = "Tipo"
                Case 3
                    BolCuotaVis = True
                    CuotaTexto = "Tipo"
            End Select

            CmdCartera = New Cl_EjecutarSQL()
            StrSql = Cl_FuncionesBD.GetCartera(TblTerceros.TxtClave.Text, "0", "0", 0, 1)

            DgrCartera.DataSource = CmdCartera.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            With DgrCartera.GridView1
                .OptionsView.ShowFooter = True
                CmdCartera.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
                .Columns("Inmueble").Visible = False
                .Columns("Empresa").Visible = False
                If Cl_VariablesGlobales.IntPersonalizacion = Cl_VariablesGlobales._IntPersonalizacion.PH Then
                    .Columns("Inmueble").Visible = True
                End If
                .Columns("Tc").Width = 30
                .Columns("Cuota").Caption = CuotaTexto
                .Columns("Cuota").Visible = BolCuotaVis
                .Columns("Grupo").Caption = GrupoTexto
                .Columns("Grupo").Visible = BolGrupoVis
                .Columns("Tc").Visible = TipoCartera
                DgrCartera.Formatogrid(False)

                DgrCartera.AltoAnchoGrid(900, 900, 7)

            End With
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Public Sub GetGestionDoc(PTransaccion As String, PDocumento As Long)
        Dim StrSql As String = ""

        Try

            StrSql = "Select " & vbCrLf
            StrSql += "IntEmpresa As Empresa" & vbCrLf
            StrSql += ",IntTransaccion As Transaccion" & vbCrLf
            StrSql += ",IntDocumento As Documento" & vbCrLf
            StrSql += ",DatFecha As Fecha" & vbCrLf
            StrSql += ",StrUsuario As Usuario" & vbCrLf
            StrSql += ",StrDetalle As Detalle" & vbCrLf
            StrSql += ",IntCodigoCita As CodigoCita" & vbCrLf
            StrSql += "FROM TblDocumentosGestion" & vbCrLf
            StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And IntTransaccion = '" & PTransaccion & "'" & vbCrLf
            StrSql += "And IntDocumento = " & PDocumento & vbCrLf
            StrSql += "Order by DatFecha desc" & vbCrLf


            CmdGestionDoc = New Cl_EjecutarSQL()
            'LeerProductosComando(cmd)
            DgrGestionDoc.DataSource = CmdGestionDoc.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")


            'cmd.ds.Tables("TB1").Columns("ProductoE").DefaultValue = TblProducto.TxtClave.Text
            With DgrGestionDoc.GridView1
                CmdGestionDoc.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
                CmdGestionDoc.ds.Tables("TB1").Columns("Transaccion").DefaultValue = PTransaccion
                CmdGestionDoc.ds.Tables("TB1").Columns("Documento").DefaultValue = PDocumento
                CmdGestionDoc.ds.Tables("TB1").Columns("Usuario").DefaultValue = Cl_VariablesGlobales.Usuario.Usuario
                .Columns("Empresa").Visible = False
                .Columns("CodigoCita").Visible = False
                .Columns("Transaccion").Visible = False
                .Columns("Documento").Visible = False
                .Columns("Fecha").OptionsColumn.AllowFocus = False
                .Columns("Usuario").OptionsColumn.AllowFocus = False
                .Columns("Fecha").DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
                .Columns("Fecha").DisplayFormat.FormatString = "yy/MM/dd hh:mm"



                DgrGestionDoc.Formatogrid(False)
                DgrGestionDoc.AltoAnchoGrid(800, 900, 8)
                .Columns("Fecha").Width = 100
                .Columns("Usuario").Width = 70
                .Columns("Detalle").Width = 570
                .OptionsView.RowAutoHeight = True

            End With
            DgrGestionDoc.SetPermisosGrid(StrOpcion)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Public Sub LeerEmailsEnviados()
        Dim StrSql As String = ""

        Try

            StrSql = "Select Id as Id" & vbCrLf
            StrSql += ",DatFecha as Fecha" & vbCrLf
            StrSql += ",StrUsuario as Usuario" & vbCrLf
            StrSql += ",IntEnvio as Envio" & vbCrLf
            StrSql += ",StrTercero as Tercero" & vbCrLf
            StrSql += ",StrMail as Mail" & vbCrLf
            StrSql += ",StrAsunto as Asunto" & vbCrLf
            StrSql += ",StrAdjunto as Adjunto" & vbCrLf
            StrSql += ",StrEstacion as Estacion" & vbCrLf
            StrSql += ",IntAplicativo as Aplicativo" & vbCrLf
            StrSql += ",StrResultado as Resultado" & vbCrLf
            StrSql += ",StrIdServidor as IdServidor" & vbCrLf
            StrSql += "FROM TblCorreosEnviados" & vbCrLf
            StrSql += "WHERE StrTercero='" & TblTerceros.TxtClave.Text & "'" & vbCrLf
            StrSql += " ORDER BY DatFecha  DESC " & vbCrLf

            CmdEmails = New Cl_EjecutarSQL()
            'LeerProductosComando(cmd)
            DgrEmails.DataSource = CmdEmails.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")


            'cmd.ds.Tables("TB1").Columns("ProductoE").DefaultValue = TblProducto.TxtClave.Text
            With DgrEmails.GridView1
                .Columns("Id").Visible = False
                .Columns("Tercero").Visible = False
                .Columns("Envio").Visible = False
                .Columns("Fecha").DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
                .Columns("Fecha").DisplayFormat.FormatString = "yyyy/MM/dd hh:mm"
                .Columns("Fecha").Width = 100
                .Columns("Mail").Width = 150
                .Columns("Asunto").Width = 200
                .Columns("Resultado").Width = 250


                'DgrEmails.Formatogrid(False)
                DgrEmails.AltoAnchoGrid(900, 900, 8)


            End With
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub




    Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrGestionDoc.CambiaFila

        CmdGestionDoc.GrabarGrid()

    End Sub

    Private Sub TblTerceros_Load(sender As Object, e As EventArgs) Handles TblTerceros.Load

    End Sub

    Private Sub DgrDocumentos_CambiaFila(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDocumentos.CambiaFila
        GetDatosDocumento()
    End Sub
    Private Sub GetDatosCartera()
        Dim Transaccion As String
        Dim Documento As Long
        With DgrCartera.GridView1
            'Segun caso 405833
            Transaccion = CType(.GetRowCellValue(.FocusedRowHandle, "Tr"), String)
            Documento = CType(.GetRowCellValue(.FocusedRowHandle, "Doc"), Long)

        End With
        GetGestionDoc(Transaccion, Documento)
        GetProductos(Transaccion, Documento)
        GetPagos(Transaccion, Documento)

    End Sub
    Private Sub GetDatosDocumento()
        Dim Transaccion As String
        Dim Documento As Long
        With DgrDocumentos.GridView1
            Transaccion = CType(.GetRowCellValue(.FocusedRowHandle, "Transaccion"), String)
            Documento = CType(.GetRowCellValue(.FocusedRowHandle, "Documento"), Long)

        End With
        GetGestionDoc(Transaccion, Documento)
        GetProductos(Transaccion, Documento)
        GetPagos(Transaccion, Documento)

    End Sub

    Private Sub ChkFacturas_CheckedChanged(sender As Object, e As EventArgs) Handles ChkFacturas1.CheckedChanged
        LeerDocumentos()
        LeerCartera()
    End Sub

    Private Sub DgrGestionDoc_NuevaFila(sender As Object) Handles DgrGestionDoc.NuevaFila
        DgrGestionDoc.SetVrDefectoGrid("Fecha", Date.Now, True, True, False)
    End Sub


    Private Sub CmdHistorico_Click(sender As Object, e As EventArgs) Handles CmdHistorico.Click
        Datos()
    End Sub
    Public Sub GetProductos(ByVal PTransaccion As String, ByVal PDocumento As Long)
        Dim StrSql As String
        Dim CmdDet As New Cl_EjecutarSQL()
        Dim Dgr As HgiGrid = DgrProductos1

        Try

            StrSql = Cl_FuncionesBD.GetSqlTblDetalleDocumentosXProductos(PTransaccion, PDocumento)

            Dgr.DataSource = CmdDet.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            Dgr.GridView1.Columns("Costo").Visible = TxtCosto.P_Muestra
            Dgr.GridView1.OptionsMenu.EnableColumnMenu = TxtCosto.P_Muestra
            Dgr.Formatogrid(False)
            Dgr.PonerFormatoColumna("Cantidad", Cl_VariablesGlobales.RepFormatoCalculadoraC)
            Dgr.AltoAnchoGrid(700, 700, 4)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub
    Public Sub GetPagos(ByVal PTransaccion As String, ByVal PDocumento As Long)
        Dim StrSql As String
        Dim CmdDet As New Cl_EjecutarSQL()
        Dim Dgr As HgiGrid = DgrPagos

        Try
            StrSql = Cl_FuncionesBD.GetSqlTblDetallePagos(PTransaccion, PDocumento)


            Dgr.DataSource = CmdDet.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            Dgr.Formatogrid(False)
            Dgr.GridView1.Columns("Documento").DisplayFormat.FormatString = "#"
            Dgr.AltoAnchoGrid(600, 600, 5)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

    Private Sub DgrCartera_CambiaFila(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrCartera.CambiaFila
        GetDatosCartera()
    End Sub

    Private Sub AgendaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AgendaToolStripMenuItem.Click
        Dim codCita As Integer

        Try
            With DgrGestionDoc.GridView1
                Try
                    codCita = .GetRowCellValue(.FocusedRowHandle, "CodigoCita")
                Catch ex As Exception
                    codCita = 0
                End Try
            End With

            If codCita = 0 Then

                Dim control As SchedulerControl = New SchedulerControl()
                control.Storage = New SchedulerStorage()
                Dim apt As Appointment = control.Storage.CreateAppointment(AppointmentType.Normal)
                apt.Location = TblTerceros.TxtClave.Text
                apt.Start = DateTime.Now()
                Dim openRecurrenceForm As Boolean = True

                Dim f As FrmCita = New FrmCita(control, apt, openRecurrenceForm, True, True, "GestionTercero", False)
                f.ShowDialog()

                If f.Agendar = True Then
                    With DgrGestionDoc.GridView1

                        Try
                            .SetRowCellValue(.FocusedRowHandle, "CodigoCita", Cl_FuncionesBD.GetCita1Consecutivo())
                        Catch ex As Exception

                        End Try
                    End With
                End If
            Else
                Cl_FuncionesForms.MensajeInforma("ya se encuentra asignada una cita para esta actividad")
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub HgiTab1_Click(sender As Object, e As EventArgs) Handles HgiTab1.Click

        Select Case HgiTab1.SelectedTabPage().Text
            Case "Cartera"
                ChkFacturas1.Visible = False
            Case Else
                ChkFacturas1.Visible = True
        End Select

        'If HgiTab1.SelectedTabPage().Text = "Cartera" Then
        '    ChkFacturas1.Visible = False
        'Else
        '    ChkFacturas1.Visible = True
        'End If
    End Sub

    Private Sub DgrDocumentos_CambiaColumna(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrDocumentos.CambiaColumna

        DgrDocumentos.ContextMenuStrip = Nothing
        With DgrDocumentos.GridView1
            Try
                PstrCampo = e.FocusedColumn.FieldName
                Select Case PstrCampo
                    Case "Transaccion"
                        DgrDocumentos.ContextMenuStrip = ContextMenuStrip2()
                End Select
            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)
            End Try
        End With
    End Sub

    Private Sub VerDocumentoToolStripMenu_Click(sender As Object, e As EventArgs) Handles VerDocumentoToolStripMenu.Click
        Try
            'Valida que pestaña esta activa para saber que grid va a utilizar
            If HgiTab1.TabPages(0).CanFocus = True Then
                With DgrDocumentos.GridView1
                    transaccion = .GetRowCellValue(.FocusedRowHandle, "Transaccion")
                    documento = .GetRowCellValue(.FocusedRowHandle, "Documento")
                End With
            End If
            If HgiTab1.TabPages(1).CanFocus = True Then
                With DgrCartera.GridView1
                    transaccion = .GetRowCellValue(.FocusedRowHandle, "Tr")
                    documento = .GetRowCellValue(.FocusedRowHandle, "Doc")
                End With
            End If


            TipoTr = Cl_FuncionesBD.GetTransaccionCampoByte(transaccion, "intCausacion")
            CtrlVerDocumentos.MostrarDocumentosGrid(TipoTr, transaccion, documento)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub

    Private Sub DgrCartera_CambiaColumna(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrCartera.CambiaColumna

        DgrCartera.ContextMenuStrip = Nothing
        With DgrCartera.GridView1
            Try
                PstrCampo = e.FocusedColumn.FieldName
                Select Case PstrCampo
                    Case "Tr"
                        DgrCartera.ContextMenuStrip = ContextMenuStrip2()
                End Select
            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)
            End Try
        End With
    End Sub

    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem1.Click
        With DgrPagos.GridView1
            transaccion = .GetRowCellValue(.FocusedRowHandle, "Transaccion")
            documento = .GetRowCellValue(.FocusedRowHandle, "Documento")
        End With


        TipoTr = Cl_FuncionesBD.GetTransaccionCampoByte(transaccion, "intCausacion")
        CtrlVerDocumentos.MostrarDocumentosGrid(TipoTr, transaccion, documento)
    End Sub

    Private Sub DgrPagos_CambiaColumna(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrPagos.CambiaColumna

        DgrPagos.ContextMenuStrip = Nothing
        With DgrPagos.GridView1
            Try
                PstrCampo = e.FocusedColumn.FieldName
                Select Case PstrCampo
                    Case "Transaccion"
                        DgrPagos.ContextMenuStrip = ContextMenuStrip3()
                End Select
            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)
            End Try
        End With
    End Sub

    Private Sub HgiTab1_SelectedPageChanging(sender As Object, e As DevExpress.XtraTab.TabPageChangingEventArgs) Handles HgiTab1.SelectedPageChanging
        'Segun caso 405833
        Select Case e.Page().Text
            Case "Emails"
                HgiTabGeneral.TabPages(0).PageVisible = False
                HgiTabGeneral.TabPages(1).PageVisible = False
                HgiTabGeneral.TabPages(2).PageVisible = False
                HgiTabGeneral.TabPages(3).PageVisible = True
                ChkFacturas1.Visible = False
                GetTrazaEmail()
            Case "Cartera"
                HgiTabGeneral.TabPages(0).PageVisible = True
                HgiTabGeneral.TabPages(1).PageVisible = True
                HgiTabGeneral.TabPages(2).PageVisible = True
                HgiTabGeneral.TabPages(3).PageVisible = False
                GetDatosCartera()
            Case "Documentos"
                HgiTabGeneral.TabPages(0).PageVisible = True
                HgiTabGeneral.TabPages(1).PageVisible = True
                HgiTabGeneral.TabPages(2).PageVisible = True
                HgiTabGeneral.TabPages(3).PageVisible = False
                ChkFacturas1.Visible = True
                GetDatosDocumento()
        End Select

    End Sub

    Private Sub DgrEmails_CambiaFila(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrEmails.CambiaFila
        GetTrazaEmail()
    End Sub
    ''' <summary>
    ''' Metodo que consulta el servicio para traer los eventos de un email enviado
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GetTrazaEmail()
        Dim StriDServidor As String = ""
        Dim EPHostEnvio As String = ""
        Dim EPCuenta As String = ""
        Dim Msg As String = ""
        Dim Dt As DataTable = New DataTable()
        Dim MensajeEstado As MensajeResumen
        Dim EstadoMensajeSeguimiento As List(Of MensajeSeguimiento)
        Dim DTEmail As DataTable = New DataTable()
        Dim j As Integer
        Try
            'se consulta los parametros del correo suministrados por hgi
            Dt = Cl_FuncionesBD.GetParametrosCorreoHGI()
            'se valida si hay registros
            If Dt.Rows.Count > 0 Then
                If Dt.Rows(0)("IntPuertoEnvio") <> 100 Then
                    Exit Sub
                End If
                EPCuenta = Dt.Rows(0)("StrCuentaEnvio")
                EPHostEnvio = Dt.Rows(0)("StrHostEnvio")
            Else
                Cl_FuncionesForms.MensajeInforma("No se encuentró ninguna cuenta configurada")
            End If

            With DgrEmails.GridView1
                Try
                    StriDServidor = CType(.GetRowCellValue(.FocusedRowHandle, "IdServidor"), String)
                Catch ex As Exception
                    Cl_FuncionesForms.MensajeInforma("No se tiene el Id del Email para la consulta")
                End Try
                If StriDServidor = "" Then
                    Cl_FuncionesForms.MensajeInforma("No se tiene el Id del Email para la consulta")
                    Exit Sub
                End If
            End With

            MensajeEstado = Ctl_CloudMensajeria.Obtener(EPHostEnvio, EPCuenta, Cl_VariablesGlobales.IdNitEmpresa, StriDServidor)
            EstadoMensajeSeguimiento = MensajeEstado.Seguimiento
            DTEmail.Columns.Add("Fecha", Type.GetType("System.DateTime"))
            DTEmail.Columns.Add("Evento", Type.GetType("System.String"))

            For j = 0 To EstadoMensajeSeguimiento.Count - 1
                Try
                    Dim NuevaFila As DataRow = DTEmail.NewRow
                    DTEmail.Rows.Add(NuevaFila)
                    DTEmail.Rows(j)("Fecha") = EstadoMensajeSeguimiento(j).FechaEvento
                    DTEmail.Rows(j)("Evento") = EstadoMensajeSeguimiento(j).TipoEvento
                Catch ex As Exception

                End Try
            Next
            DgrTrazaEmails.DataSource = DTEmail
            DgrTrazaEmails.GridView1.Columns("Fecha").DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
            DgrTrazaEmails.GridView1.Columns("Fecha").DisplayFormat.FormatString = "yyyy/MM/dd hh:mm"
            DgrTrazaEmails.GridView1.Columns("Fecha").Width = 100
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Sub

    Private Sub TblTerceros_MostrarMaestro(sender As Object, e As KeyEventArgs) Handles TblTerceros.MostrarMaestro
        Try
            If e.KeyCode = Keys.F11 Then
                CL_FuncionesFormulario.TblTercero_MostrarMaestro(TblTerceros.TxtClave.Text)
            End If
        Catch ex As Exception

        End Try
    End Sub


    Private Sub ChkTraza_CheckedChanged(sender As Object, e As EventArgs) Handles ChkTraza.CheckedChanged
        If ChkTraza.Checked Then
            LeerEmailsEnviados()
        End If
    End Sub
End Class