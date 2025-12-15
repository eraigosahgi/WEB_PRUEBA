Public Class FrmVImg
    Public Archivo As String
    Private Sub FrmPdf_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
    
        Catch ex As Exception
        End Try
    End Sub

    Private Sub PicImagen_DoubleClick(sender As Object, e As EventArgs) Handles PicImagen.DoubleClick

        PicImagen.Image.RotateFlip(RotateFlipType.Rotate90FlipNone)
        PicImagen.Refresh()



    End Sub

    Private Sub PicImagen_EditValueChanged(sender As Object, e As EventArgs) Handles PicImagen.EditValueChanged

    End Sub
End Class