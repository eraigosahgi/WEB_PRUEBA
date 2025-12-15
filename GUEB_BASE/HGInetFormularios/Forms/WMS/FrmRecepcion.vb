Option Explicit On
Imports System.Threading
Imports ConexionDatosHGInet
Imports FworkHgi
Imports HGIFe


Public Class FrmRecepcion


    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    Dim cmdEnviados As New Cl_EjecutarSQL
    Dim PorTercero As Byte
    Public Shared trd As Thread
    Private CtrlForma As Ctrl_Recepcion
    Dim PstrCampo As String = ""
    Public Shared TransaccionG As ConexionDatosHGInet.TblTransacciones = New ConexionDatosHGInet.TblTransacciones()


    Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Cl_FuncionesForms.CentrarForma(Me)
        Dim Boton1 As New DevExpress.XtraEditors.Controls.EditorButton



        Try

            CtrlForma = New Ctrl_Recepcion(Me)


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



            DgrDetalle.DataSource = cmd.SelectSqlDataSet(CtrlForma.SqlPendientes(TblTransacion), "TB1").Tables(0)
            'cmd.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual

            DgrDetalle.Formatogrid(False)


            If Foco = True Then

            End If

        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try


    End Sub


    Private Sub TblTransaccion_TeclaEnter(Sender As Object) Handles TblTransacion.TeclaEnter
        Try


            LeerOrdenesPendientes(True)



        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try




    End Sub



    Private Sub CmdGenerar_Click(sender As Object, e As EventArgs)
        If cmd.ds.Tables("TB1").Rows.Count > 0 Then
            Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Cambiando de estado las Ordenes de Compra ... "

            Dim DtDocSeleccionados As DataTable = New DataTable

            DtDocSeleccionados = cmd.ds.Tables("TB1").Select("Autorizar = True").CopyToDataTable

            Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

            CtrlForma.CambiarEstadoOrdenCompra(DtDocSeleccionados)
            LeerOrdenesPendientes(True)


            Cl_Funciones.PararBarraProgreso()
        Else
            Cl_FuncionesForms.MensajeCritico("No hay documentos para Enviar")
        End If
    End Sub

    Private Sub VerDocumentoToolStripMenu_Click(sender As Object, e As EventArgs) Handles VerDocumentoToolStripMenu.Click
        Dim transaccion As String
        Dim documento As Long

        Try

            With DgrDetalle.GridView1
                transaccion = .GetRowCellValue(.FocusedRowHandle, "Transaccion")
                documento = .GetRowCellValue(.FocusedRowHandle, "Documento")
            End With

            CargarPedido(transaccion, documento)
            'TipoTr = Cl_FuncionesBD.GetTransaccionCampoByte(transaccion, "intCausacion")
            'CtrlVerDocumentos.MostrarDocumentosGrid(TipoTr, transaccion, documento)
            LeerOrdenesPendientes(True)
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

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

    Private Sub CargarPedido(ByVal Ptransaccion As String, ByVal PintDocumento As Long)
        Dim BTransaccion As String
        Dim DocumentoNuevo As String = 0
        Dim TipoTr As Byte
        Dim Cargo As Boolean = True

        Try
            BTransaccion = Cl_FuncionesBD.GetTransaccionCampoString(Ptransaccion, "IntTransaccionPedido")

            Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", BTransaccion)
            If Transaccion.Rows.Count = 0 Then

                Cl_FuncionesForms.MensajeCritico("Transaccion invalida")

                Exit Sub
            End If
            'convierte el DataTable al objeto
            TransaccionG = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()


            If BTransaccion <> "" And BTransaccion <> "0" Then
                If Cl_FuncionesDoc.CreaDoc(Ptransaccion, PintDocumento, True, TransaccionG, DocumentoNuevo, DxErrorProvider) Then



                    CtrlForma.CargarDetallePedido(TransaccionG, DocumentoNuevo, Ptransaccion, PintDocumento)
                    'asigna el valor 1 en el campo impresiones de la transacción de pedidos
                    Cl_FuncionesBD.SetDocumentoCampoInteger(Ptransaccion, PintDocumento, "Impresiones", Cl_FuncionesBD.GetDocumentoCampoInteger(Ptransaccion, PintDocumento, "Impresiones") + 1)
                Else
                    Cargo = False
                End If


            End If


            TipoTr = Cl_FuncionesBD.GetTransaccionCampoByte(BTransaccion, "intCausacion")
            CtrlVerDocumentos.MostrarDocumentosGrid(TipoTr, BTransaccion, DocumentoNuevo)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
End Class