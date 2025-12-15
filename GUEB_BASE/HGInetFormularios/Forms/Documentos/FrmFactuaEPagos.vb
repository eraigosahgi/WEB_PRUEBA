Option Explicit On
Imports System.Threading
Imports ConexionDatosHGInet
Imports FworkHgi
Imports HGInetControladores
Imports HGInetFeAPI

Public Class FrmFactuaEPagos
    Dim FuncionesBd As New Cl_FuncionesBD(Me)
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    Dim cmdPagosProcesados As New Cl_EjecutarSQL
    Dim cmdEnviados As New Cl_EjecutarSQL
    Dim PorTercero As Byte
    Public Transaccion As String
    Dim Ambiente As Integer = 1
    Public Shared trd As Thread
    ''Public UrlFacturaE As String
    Private CtrlForma As Ctrl_FacturaEPagos
    Dim PstrCampo As String = String.Empty
    Friend WithEvents FormatoBtn As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Friend WithEvents FormatoBtnxml As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Friend WithEvents FormatoBtnAne As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Friend WithEvents FormatoBtnAud As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Public Sub New()

        Try
            Cl_VariablesGlobales.StrUrlProvFacturaE = String.Empty
            InitializeComponent()
            CtrlForma = New Ctrl_FacturaEPagos(Me)



        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try


    End Sub

    Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)

        DatFechaI.EditValue = Cl_VariablesGlobales.FechaInicial
        DatFechaF.EditValue = Cl_VariablesGlobales.FechaFinal
        DatFechaIRecibo.EditValue = Cl_VariablesGlobales.FechaInicial
        DatFechaFRecibo.EditValue = Cl_VariablesGlobales.FechaFinal
        LeerPagos()
        Try
            With CboAmbiente
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.SortColumnIndex = 2
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("FacturacionElectronica")
                .Inicializa1()
            End With
            CboAmbiente.ItemIndex = 1
            With CboEstadoPago
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.SortColumnIndex = 2
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("EstadosProcesoPagosE")
                .Inicializa1()
            End With
            CboEstadoPago.ItemIndex = 2
        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try

    End Sub

    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub
    ''' <summary>
    ''' Consulta los pagos realizados a los documentos seleccionados
    ''' </summary>
    ''' <param name="Foco"></param>
    ''' <remarks></remarks>
    Public Sub ConsultarPagos(ByVal Foco As Boolean)
        Try

            Ctrl_FacturaEPagos.ConsultarpagosFacturaE()

        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try


    End Sub

    Public Sub EnviaCrearPagos()
        Try

            If cmd.ds.Tables("TB2").Rows.Count > 0 Then
                Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Generando recibos de caja ... "

                Dim DtDocSeleccionados As DataTable = New DataTable

                DtDocSeleccionados = cmd.ds.Tables("TB2").Select("Procesar = True").CopyToDataTable

                Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

                Ctrl_FacturaEPagos.CrearRecibosDeCajaFacturaE(DtDocSeleccionados)

                ChkSeleccionar.Text = "Desmarcar Todos"
                ChkSeleccionar.Checked = True
                LeerPagosPendientes()

                Cl_Funciones.PararBarraProgreso()
            Else
                Cl_FuncionesForms.MensajeCritico("No hay pagos pendientes para porcesar")
            End If

        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try


    End Sub
    ''' <summary>
    ''' Marca los registros seleccionados como registros ya procesados
    ''' </summary>
    Public Sub MarcarPorcesado()
        Try

            If cmd.ds.Tables("TB2").Rows.Count > 0 Then
                Cl_VariablesGlobales.BarraProgresoMensaje1 = "... cambiando estado de los registros ... "

                Dim DtDocSeleccionados As DataTable = New DataTable

                DtDocSeleccionados = cmd.ds.Tables("TB2").Select("Procesar = True").CopyToDataTable

                Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

                Ctrl_FacturaEPagos.MarcarRegistrosProcesados(DtDocSeleccionados)

                ChkSeleccionar.Text = "Desmarcar Todos"
                ChkSeleccionar.Checked = True
                LeerPagosPendientes()

                Cl_Funciones.PararBarraProgreso()
            Else
                Cl_FuncionesForms.MensajeCritico("No hay registros pendientes para porcesar")
            End If

        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try
    End Sub
    ''' <summary>
    ''' consulta los pagos realizados independiente del estado
    ''' </summary>
    Public Sub LeerPagos()
        Try

            DgrDatos.DataSource = cmd.SelectSqlDataSet(CtrlForma.SqlPagosDescargadosPlataforma(True, True), "TB2").Tables(0)
            DgrDatos.Formatogrid(False)

            With DgrDatos.GridView1
                .Columns("StrIdRegistro").Visible = False
                .Columns("Transaccion").Visible = False
                .Columns("IntRecibo").Visible = False
                .Columns("Numero").Visible = False
                .Columns("Procesar").Visible = False
                .Columns("Estado").ColumnEdit = Cl_Funciones.GetHgiLookup("EstadoPagosE", 2)
                .Columns("NombreTercero").Width = 150


            End With



        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try

    End Sub
    ''' <summary>
    '''  ''' Obtiene los documentos que ya se enviaron
    ''' </summary>
    Public Sub LeerPagosPendientes()
        Try

            DgrGestion.DataSource = cmd.SelectSqlDataSet(CtrlForma.SqlPagosDescargadosPlataforma(True, False), "TB2").Tables(0)
            DgrGestion.Formatogrid(False)

            With DgrGestion.GridView1
                .Columns("StrIdRegistro").Visible = False
                .Columns("Transaccion").Visible = False
                .Columns("IntRecibo").Visible = False
                .Columns("Numero").Visible = False
                .Columns("IntFormaPago").Visible = False
                .Columns("NombreTercero").Width = 150


            End With



        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try


    End Sub

    Public Sub LeerPagosProcesados()
        Try

            DgrGestionados.DataSource = cmdPagosProcesados.SelectSqlDataSet(CtrlForma.SqlPagosDescargadosPlataforma(False, False), "TB2").Tables(0)
            DgrGestionados.Formatogrid(False)

            With DgrGestionados.GridView1
                .Columns("Procesar").Visible = False
                .Columns("StrIdRegistro").Visible = False
                .Columns("Transaccion").Visible = False
                .Columns("IntFormaPago").Visible = False
                .Columns("NombreTercero").Width = 150

            End With



        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try


    End Sub

    Private Sub DgrDocPendientes_CambiaColumna(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs)
        'DgrDocPendientes.ContextMenuStrip = Nothing
        'With DgrDocPendientes.GridView1
        '    Try
        '        PstrCampo = e.FocusedColumn.FieldName
        '        Select Case PstrCampo
        '            Case "Documento"
        '                DgrDocPendientes.ContextMenuStrip = ContextMenuStrip1()
        '        End Select
        '    Catch ex As Exception
        '        Cl_FuncionesForms.MensajeError(ex.Message)
        '    End Try
        'End With
    End Sub

    Private Sub VerDocumentoToolStripMenu_Click(sender As Object, e As EventArgs) Handles VerDocumentoToolStripMenu.Click
        Dim documento As Long
        Dim TipoTr As Byte
        Try
            'Valida que pestaña esta activa para saber que grid va a utilizar
            'If TAB.TabPages(0).CanFocus = True Then
            '    With DgrDocPendientes.GridView1
            '        Transaccion = .GetRowCellValue(.FocusedRowHandle, "Transaccion")
            '        documento = .GetRowCellValue(.FocusedRowHandle, "Documento")
            '    End With
            'End If
            'If TAB.TabPages(1).CanFocus = True Then
            '    With DgrEnviados.GridView1
            '        Transaccion = .GetRowCellValue(.FocusedRowHandle, "Transaccion")
            '        documento = .GetRowCellValue(.FocusedRowHandle, "Documento")
            '    End With
            'End If


            TipoTr = Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "intCausacion")
            CtrlVerDocumentos.MostrarDocumentosGrid(TipoTr, Transaccion, documento)
        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try

    End Sub

    Private Sub CmdConsulta_Click(sender As Object, e As EventArgs) Handles CmdConsulta.Click
        ConsultarPagos(True)
        LeerPagos()
    End Sub






    Private Sub Tab_SelectedPageChanging(sender As Object, e As DevExpress.XtraTab.TabPageChangingEventArgs) Handles Tab.SelectedPageChanging

        Select Case e.Page().Text
            Case "Consultar"
                LeerPagos()
            Case "Gestionar"
                LeerPagosPendientes()
            Case "Procesados"
                LeerPagosProcesados()
        End Select

    End Sub

    Private Sub ChkSeleccionar_CheckedChanged_1(sender As Object, e As EventArgs) Handles ChkSeleccionar.CheckedChanged
        Dim i As Integer = 0
        Try
            If ChkSeleccionar.Checked = True Then
                ChkSeleccionar.Text = "Desmarcar Todos"
                For i = 0 To cmd.ds.Tables("TB2").Rows.Count - 1
                    cmd.ds.Tables("TB2").Rows(i)("Procesar") = True
                Next
            Else
                ChkSeleccionar.Text = "Marcar Todos"
                For i = 0 To cmd.ds.Tables("TB2").Rows.Count - 1
                    cmd.ds.Tables("TB2").Rows(i)("Procesar") = False
                Next
            End If
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub

    Private Sub CboCrear_Click(sender As Object, e As EventArgs) Handles BtnCrear.Click
        If Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccionPago.TxtClave.Text, "intCausacion") = 2 Then
            EnviaCrearPagos()
        Else
            Cl_FuncionesForms.MensajeCritico("La transaccion seleccionada no es tipo  Pago")
        End If
        LeerPagosPendientes()
    End Sub

    Private Sub TblTransaccionPago_TeclaEnter(Sender As Object) Handles TblTransaccionPago.TeclaEnter
        If Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccionPago.TxtClave.Text, "intCausacion") <> 2 Then
            Cl_FuncionesForms.MensajeCritico("La transaccion seleccionada no es tipo  Pago")
        End If
    End Sub



    Private Sub BtnConsultarRecibos_Click(sender As Object, e As EventArgs) Handles BtnConsultarRecibos.Click


        LeerPagosProcesados()
    End Sub

    Private Sub CboAmbiente_EditValueChanged(sender As Object, e As EventArgs) Handles CboAmbiente.EditValueChanged
        Ambiente = CInt(CboAmbiente.EditValue)
        Cl_VariablesGlobales.StrUrlProvFacturaE = Cl_Funciones.ObtenerUrlPS(2, Ambiente)
        LblRutaFE.Text = String.Format("Ruta FE: {0}", Cl_VariablesGlobales.StrUrlProvFacturaE)
    End Sub

    Private Sub BtnProcesado_Click(sender As Object, e As EventArgs) Handles BtnProcesado.Click
        MarcarPorcesado()
    End Sub
End Class