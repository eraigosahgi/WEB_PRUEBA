Option Explicit On
Imports System.Threading
Imports ConexionDatosHGInet
Imports FworkHgi


Public Class FrmOrdenCompra


    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    Dim cmdEnviados As New Cl_EjecutarSQL
    Dim PorTercero As Byte
    Public Shared trd As Thread
    Private CtrlForma As Ctrl_OrdenCompra
    Dim PstrCampo As String = ""

    Public Sub New(ByVal PintProceso As Integer)

        InitializeComponent()
        CtrlForma = New Ctrl_OrdenCompra(Me)
        CtrlForma.Proceso = PintProceso


    End Sub

    Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Cl_FuncionesForms.CentrarForma(Me)
        Dim Boton1 As New DevExpress.XtraEditors.Controls.EditorButton

        Try
            Select Case CtrlForma.Proceso
                Case = 0
                    Me.Text = "Aprobar Documentos"
                    CmdGenerar.Text = "Aprobar"
                Case = 1
                    CmdGenerar.Text = "Pasar A Ubicar"
                Case 2
                    Me.Text = "Pedidos"
                    CmdGenerar.Text = "Autorizar Picking"
            End Select


        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try

    End Sub

    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub
    ''' <summary>
    ''' Obtiene los documentos pendientes por enviar.
    ''' </summary>
    ''' <param name="Foco"></param>
    ''' <remarks></remarks>
    Public Sub LeerOrdenesPendientes(ByVal Foco As Boolean)

        Try



            DgrDetalle.DataSource = cmd.SelectSqlDataSet(CtrlForma.SqlPendientes(TblTransacion.TxtClave.Text, CtrlForma.Proceso), "TB1").Tables(0)
            'cmd.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual

            DgrDetalle.Formatogrid(False)

            DgrDetalle.GridView1.Columns("VrDocumento").Width = 100
            DgrDetalle.GridView1.Columns("Nombre").Width = 250



        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try


    End Sub


    Private Sub TblTransaccion_TeclaEnter(Sender As Object) Handles TblTransacion.TeclaEnter
        Try
            'se hace validacion si el proceso que se esta ejecutando es el de gestionar documentos para validar si la transaccion maneja gestion
            If CtrlForma.Proceso = 0 Then
                If Cl_FuncionesBD.GetTransaccionCampoInteger(TblTransacion.TxtClave.Text, "IntGestionPedidos") = 0 Then
                    Cl_FuncionesForms.MensajeInforma("La transacción no tiene habilitado gestión")
                    Exit Sub
                End If
            End If
                LeerOrdenesPendientes(True)



        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try




    End Sub

    Private Sub ChkSeleccionar_CheckedChanged(sender As Object, e As EventArgs) Handles ChkSeleccionar.CheckedChanged
        Dim i As Integer = 0
        If ChkSeleccionar.Checked = True Then
            ChkSeleccionar.Text = "Desmarcar Todos"
            For i = 0 To cmd.ds.Tables("TB1").Rows.Count - 1
                cmd.ds.Tables("TB1").Rows(i)("Autorizar") = True
            Next
        Else
            ChkSeleccionar.Text = "Marcar Todos"
            For i = 0 To cmd.ds.Tables("TB1").Rows.Count - 1
                cmd.ds.Tables("TB1").Rows(i)("Autorizar") = False
            Next
        End If
    End Sub

    Private Sub CmdGenerar_Click(sender As Object, e As EventArgs) Handles CmdGenerar.Click
        If cmd.ds.Tables("TB1").Rows.Count > 0 Then
            Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Cambiando de estado a los documentos ... "

            Dim DtDocSeleccionados As DataTable = New DataTable

            DtDocSeleccionados = cmd.ds.Tables("TB1").Select("Autorizar = True").CopyToDataTable

            Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

            CtrlForma.CambiarEstadoOrdenCompra(DtDocSeleccionados, CtrlForma.Proceso)
            LeerOrdenesPendientes(True)
            ChkSeleccionar.Text = "Marcar Todos"
            ChkSeleccionar.Checked = False

            Cl_Funciones.PararBarraProgreso()
        Else
            Cl_FuncionesForms.MensajeCritico("No hay documentos para procesar")
        End If
    End Sub

    Private Sub VerDocumentoToolStripMenu_Click(sender As Object, e As EventArgs) Handles VerDocumentoToolStripMenu.Click
        Dim transaccion As String
        Dim documento As Long
        Dim TipoTr As Byte

        With DgrDetalle.GridView1
            transaccion = .GetRowCellValue(.FocusedRowHandle, "Transaccion")
            documento = .GetRowCellValue(.FocusedRowHandle, "Documento")
        End With

        TipoTr = Cl_FuncionesBD.GetTransaccionCampoByte(transaccion, "intCausacion")
        CtrlVerDocumentos.MostrarDocumentosGrid(TipoTr, transaccion, documento)
    End Sub

    Private Sub DgrDetalle_CambiaColumna(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrDetalle.CambiaColumna
        DgrDetalle.ContextMenuStrip = Nothing
        With DgrDetalle.GridView1
            Try
                PstrCampo = e.FocusedColumn.FieldName
                Select Case PstrCampo
                    Case "Transaccion"
                        DgrDetalle.ContextMenuStrip = ContextMenuStrip1()
                End Select
            Catch ex As Exception

            End Try
        End With
    End Sub
End Class