Public Class FrmMensajeError
    Public StrError As String = ""
    Private Sub FrmMensajeError_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        HgiMemoText1.Text = StrError
    End Sub
    Private Sub BtnCopiarPortapapeles_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCopiarPortapapeles.Click
        If HgiMemoText1.SelectionLength = 0 Then
            HgiMemoText1.SelectAll()
        End If
        ' Copiamos la selección en el portapapeles
        HgiMemoText1.Copy()
        Cl_FuncionesForms.MensajeSatisfactorio("El error ha sido copiado satisfactoriamente al portapapeles")
    End Sub

    Private Sub Aceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Aceptar.Click
		Me.Close()
		Me.Dispose()
	End Sub

    Private Sub CmdFinalizar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdFinalizar.Click
        Me.Close()
        Cl_VariablesGlobales.FormaPpal.Close()
    End Sub
End Class