Imports FworkHgi
Imports System.Drawing
Imports ConexionDatosHGInet
Imports DevExpress.XtraGrid

Public Class FrmValidacionDocumento
    Public Funciones As New Cl_Funciones(Me)
    Public FuncionesForms As New Cl_FuncionesForms(Me)
    Dim Strsql As String
    Dim Cmd As New Cl_EjecutarSQL
    Dim LECTOR As New BindingSource
    Dim LECTOR2 As New BindingSource
    Public ControlesActivar(1) As Cl_Versiones.ControlesHgi
    Dim mensaje As String = ""
    Dim Pausado As Boolean
    Dim Transaccion As String
    Dim Documento As Long
    Dim PTransaccionG As TblTransacciones
    Dim PDocumentosG As TblDocumentos

    Public Sub New(ByVal PTransaccion As String, ByVal PDocumento As Long)
        InitializeComponent()
        Transaccion = PTransaccion
        Documento = PDocumento

    End Sub

    Private Sub FrmValidacionDocumento_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        IngresarRegistros()
        LeerDetalle(False)
        Cl_FuncionesForms.CentrarForma(Me)


    End Sub

    Public Sub LeerDetalle(ByVal Validacion As Boolean)
        Try

            Strsql = "Select IntEmpresa as Empresa " & vbCrLf
            Strsql += ", IntTransaccion as Transaccion " & vbCrLf
            Strsql += ", IntDocumento as Documento " & vbCrLf
            Strsql += ", StrProducto as Producto " & vbCrLf
            If Validacion Then
                Strsql += ", IntCantidadDoc as CantidadDoc " & vbCrLf
                Strsql += ", IntCantidad as Cantidad " & vbCrLf
                Strsql += ", IntDiferencia as Diferencia " & vbCrLf
            Else
                Strsql += ", IntCantidad as Cantidad " & vbCrLf
            End If

            Strsql += "From  TblDetDocumentoValidacion " & vbCrLf
            Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntTransaccion = '" & Transaccion & "'" & vbCrLf
            Strsql += "And IntDocumento = " & Documento & vbCrLf


            Cmd = New Cl_EjecutarSQL()


            If Validacion Then
                LECTOR2.DataSource = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
                DgrDetalle.Visible = False
                DgrValidacion.Visible = True
                DgrValidacion.DataSource = LECTOR2.DataSource
                With DgrValidacion.GridView1
                    .Columns("Empresa").Visible = False
                    .Columns("Transaccion").Visible = False
                    .Columns("Documento").Visible = False

                    DgrValidacion.Formatogrid(False)
                    DgrValidacion.PonerFormatoColumna("Cantidad", Cl_VariablesGlobales.RepFormatoCantidad)
                    .Columns("Cantidad").Width = 100
                    DgrValidacion.PonerFormatoColumna("CantidadDoc", Cl_VariablesGlobales.RepFormatoCantidad)
                    .Columns("CantidadDoc").Width = 100
                    DgrValidacion.PonerFormatoColumna("Diferencia", Cl_VariablesGlobales.RepFormatoCantidad)
                    .Columns("Diferencia").Width = 100
                    .Columns("Producto").Width = 200

                End With

            Else
                LECTOR.DataSource = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
                DgrDetalle.Visible = True
                DgrValidacion.Visible = False
                DgrDetalle.DataSource = LECTOR.DataSource
                With DgrDetalle.GridView1
                    .Columns("Empresa").Visible = False
                    .Columns("Transaccion").Visible = False
                    .Columns("Documento").Visible = False
                    .Columns("Producto").OptionsColumn.AllowFocus = False

                    .Columns("Cantidad").OptionsColumn.AllowFocus = False
                    DgrDetalle.Formatogrid(False)
                    DgrDetalle.PonerFormatoColumna("Cantidad", Cl_VariablesGlobales.RepFormatoCantidad)
                    .Columns("Cantidad").Width = 100
                    .Columns("Producto").Width = 200

                End With

            End If



        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            'Me.Close()
        End Try
    End Sub

    Private Sub IngresarRegistros()
        Dim Strsql As String = ""
        Try
            Strsql = "INSERT INTO TblDetDocumentoValidacion ([IntEmpresa] , [IntTransaccion], [IntDocumento], [StrProducto], [IntCantidad], [IntCantidadDoc], IntId)"
            Strsql += " SELECT  d.Intempresa " & vbCrLf
            Strsql += ", d.Inttransaccion" & vbCrLf
            Strsql += ", d.Intdocumento" & vbCrLf
            Strsql += ", d.strProducto " & vbCrLf
            Strsql += ", 0" & vbCrLf
            Strsql += ", SUM (d.IntCantidad) As Cantidad" & vbCrLf
            Strsql += ",Min(d.IntId) " & vbCrLf
            Strsql += " From TblDetalleDocumentos d " & vbCrLf
            Strsql += " Left Join TblDetDocumentoValidacion v On d.intempresa = v.intempresa And d.IntTransaccion = v.IntTransaccion
                                       And d.IntDocumento = v.IntDocumento  And d.StrProducto = v.StrProducto " & vbCrLf
            Strsql += " Where d.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And d.IntTransaccion ='" & Transaccion & "'" & vbCrLf
            Strsql += "And d.IntDocumento = " & Documento & vbCrLf
            Strsql += "and v.StrProducto is null " & vbCrLf
            Strsql += " GROUP BY d.Intempresa 
                            , d.Inttransaccion
                            , d.Intdocumento
                            , d.strProducto
                            order by Min(d.IntId)" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub



    Private Sub TblProductos_TeclaEnter(Sender As Object) Handles TblProductos.TeclaEnter
        Try
            If TblProductos.TxtClave.Text <> "*" And TblProductos.TxtClave.Text <> "" Then
                Cl_FuncionesBD.CrearRegistroValidacionDetDocumento(Transaccion, Documento, TblProductos.TxtClave.Text)
                LeerDetalle(False)
                TblProductos.TxtClave.Text = ""
                TblProductos.Focus()
            Else
                LeerDetalle(False)
            End If


        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Sub


    Private Sub MuestraProducto()
        Try
            If DgrDetalle.Visible Then
                With DgrDetalle.GridView1
                    Me.TblProducto.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Producto")
                End With
            Else
                With DgrValidacion.GridView1
                    Me.TblProducto.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Producto")
                End With
            End If


        Catch ex As Exception

        End Try
    End Sub

    Private Sub DgrDetalle_CambiaFila(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
        MuestraProducto()
    End Sub

    Private Sub BtnValidar_Click(sender As Object, e As EventArgs) Handles BtnValidar.Click
        Cl_FuncionesBD.ProcesoDiferenciasValidacionDetDocumento(Transaccion, Documento)
        LeerDetalle(True)
    End Sub

    Private Sub DgrValidacion_CambiaFila(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrValidacion.CambiaFila
        MuestraProducto()
    End Sub

    Private Sub DgrDetalle_EliminaFila(sender As Object, e As DevExpress.Data.RowDeletedEventArgs) Handles DgrDetalle.EliminaFila
        Cmd.GrabarGrid()
    End Sub

    Private Sub DgrDetalle_RowStyle(sender As Object, e As DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs) Handles DgrDetalle.RowStyle
        Try
            Dim Cantidad As Integer = DgrDetalle.GridView1.GetRowCellValue(e.RowHandle, "Cantidad")
            Dim Producto As String = DgrDetalle.GridView1.GetRowCellValue(e.RowHandle, "Producto")
            If Cantidad > 0 Then
                e.Appearance.BackColor = Color.LightGreen

            End If

            e.HighPriority = True   'override any other formatting  
        Catch ex As Exception
            Cl_FuncionesForms.MensajeInforma(ex.Message)
        End Try

    End Sub

    Private Sub DgrValidacion_RowStyle(sender As Object, e As Views.Grid.RowStyleEventArgs) Handles DgrValidacion.RowStyle
        Try
            Dim Diferencia As Integer = DgrValidacion.GridView1.GetRowCellValue(e.RowHandle, "Diferencia")
            Dim Cantidad As Integer = DgrDetalle.GridView1.GetRowCellValue(e.RowHandle, "Cantidad")
            Dim Producto As String = DgrValidacion.GridView1.GetRowCellValue(e.RowHandle, "Producto")

            Select Case Diferencia
                Case < 0
                    e.Appearance.BackColor = Color.Red
                Case = 0
                    If Cantidad > 0 Then
                        e.Appearance.BackColor = Color.LightGreen

                    End If
                Case > 0
                    e.Appearance.BackColor = Color.Red

            End Select


            e.HighPriority = True   'override any other formatting  
        Catch ex As Exception
            Cl_FuncionesForms.MensajeInforma(ex.Message)
        End Try
    End Sub

End Class