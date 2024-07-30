Imports FworkHgi
Imports System.Array
Imports System.IO

Public Class FrmCambioMonedas
    Dim comando As New Cl_EjecutarSQL
    Dim LECTOR As BindingSource
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    Dim DatFecha As Date
    Dim StrTexto As String
    Dim IntDocumento As String
    Dim IntValor As Double
    Dim StrDetalle As String
    Dim IntConsecutivo As Integer = 0
    Dim IntTipo As Integer = 0

    Dim PosFecha As Byte = 0
    Dim PosDocumento As Byte = 0
    Dim PosValor As Byte = 0
    Dim PosDetalle As Byte = 0
    Dim PosTipo As Byte = 0
    Dim PosCD As Byte = 0
    Dim Campo As String = ""



    Private Sub FrmCambioPeriodo_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        


        Cl_FuncionesForms.CentrarForma(Me)
    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    
    Private Sub Moneda_TeclaEnter(ByVal Sender As Object) Handles TblMoneda.TeclaEnter
        Try
            LeerDetalle(False)
        Catch
        End Try
    End Sub
    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
            StrSql = "SELECT StrMoneda as Moneda" & vbCrLf
            StrSql += ",DatFecha as Fecha" & vbCrLf
            StrSql += ",IntCambio as Cambio" & vbCrLf
            StrSql += " FROM TblCambioMonedas" & vbCrLf
            StrSql += " Where StrMoneda = '" & TblMoneda.TxtClave.Text & "'" & vbCrLf
            StrSql += " And DatFecha >= '" & Cl_VariablesGlobales.FechaInicial & "'" & vbCrLf
            StrSql += " And DatFecha <= '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
            StrSql += " order by DatFecha" & vbCrLf
            
            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            With DgrDetalle.GridView1
                cmd.ds.Tables("TB1").Columns("Moneda").DefaultValue = TblMoneda.TxtClave.Text
                .Columns("Moneda").Visible = False

                DgrDetalle.Formatogrid(False)
                DgrDetalle.AltoAnchoGrid(2000, 2000, 15)
                '.Columns("Cambio").DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoValorA
                .Columns("Cambio").DisplayFormat.FormatString = "n2"


            End With
            If Foco = True Then
                DgrDetalle.Focus()
            End If



        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub
    

    Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
        cmd.GrabarGrid()
    End Sub

End Class