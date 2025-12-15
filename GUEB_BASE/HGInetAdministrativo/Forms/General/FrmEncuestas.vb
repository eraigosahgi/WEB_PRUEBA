Imports FworkHgi
Imports System.Array
Imports System.IO

Public Class FrmEncuestas
    Dim LECTOR As BindingSource
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    Public Sub New()

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

    End Sub
   
    Private Sub CmdGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar.Click
        Grabar()
    End Sub

    Private Sub Grabar()
        Dim Strsql As String
        Strsql = "Insert Into TblEncuestas(IntEncuesta,IntTipoEncuesta,StrDescripcion)" & vbCrLf
        Strsql += "Select " & vbCrLf
        Strsql += TxtEncuesta.Text & vbCrLf
        Strsql += "," & TblTipoEncuesta.TxtClave.Text & vbCrLf
        Strsql += ",'" & TxtDescripcion.Text & "'" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(StrSql, 0)

        Strsql = "Update TblEncuestas" & vbCrLf
        Strsql += "Set IntTipoEncuesta = " & TblTipoEncuesta.TxtClave.Text & vbCrLf
        Strsql += ",StrDescripcion ='" & TxtDescripcion.Text & "'" & vbCrLf
        Strsql += "Where IntEncuesta = " & TxtEncuesta.Text & vbCrLf
        Cl_Funciones.EjecutaInstruccion(StrSql, 1)




        SSTab1.SelectedTabPageIndex = 1
        TxtNro.Focus()

    End Sub

    Private Sub FrmEncuestas_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Cl_FuncionesForms.CentrarForma(Me)
    End Sub

    Private Sub TxtEncuesta_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TxtEncuesta.EditValueChanged
        leerEncuesta()
    End Sub
    Private Sub LeerEncuesta()
    
        Dim StrSql As String
        Try
            StrSql = "SELECT IntEncuesta as Encuesta" & vbCrLf
            StrSql += ",IntTipoEncuesta as TipoEncuesta" & vbCrLf
            StrSql += ",StrDescripcion as Descripcion" & vbCrLf
            StrSql += "FROM TblEncuestas" & vbCrLf
            StrSql += "Where IntEncuesta = " & CInt(TxtEncuesta.EditValue) & vbCrLf

            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As DataTable

            Cmd = New Cl_EjecutarSQL(1)
            Lector = New DataTable
            Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

            Dim J As Integer

            If Lector.Rows.Count > 0 Then
                TblTipoEncuesta.TxtClave.Text = Lector.Rows(J)("TipoEncuesta")
                TxtDescripcion.Text = Lector.Rows(J)("Descripcion")
            Else
                TblTipoEncuesta.TxtClave.Text = ""
                TxtDescripcion.Text = ""
                TxtDescripcion.Focus()




            End If
            


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

End Class