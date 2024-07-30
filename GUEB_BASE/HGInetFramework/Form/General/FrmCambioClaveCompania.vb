Public Class FrmCambioClaveCompania

    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCancelar.Click
        Me.Close()
    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
        Dim sql As String = ""
        Dim cmd As New Cl_EjecutarSQL
        If HgiTextClave.Text <> "" Then
            sql += "Update Tblruc set" & vbCrLf
            sql += "StrRUC='" & RTrim(HgiTextClave.Text) & "'" & vbCrLf

            cmd.EjecutarSqlOldb(sql)
            Cl_FuncionesForms.MensajeSatisfactorio("La clave ha sido cambiada exitosamente")
            Me.Close()
        End If
    End Sub

    Private Sub FrmCambioClaveCompania_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ConsultarClave()
        Cl_FuncionesForms.CentrarForma(Me)
    End Sub

    Private Sub ConsultarClave()
        Dim sql As String = ""
        Dim cmd As New Cl_EjecutarSQL
        sql += "Select StrRUC From Tblruc" & vbCrLf
        HgiTextClave.Text = cmd.SelectSqlStringOLDB(sql)

    End Sub



End Class