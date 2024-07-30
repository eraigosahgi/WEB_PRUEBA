
Public Class FrmSonido
    Public Url As String

    

    Private Sub FrmSonido_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        AxWindowsMediaPlayer1.Dispose()
    End Sub

    

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AxWindowsMediaPlayer1.URL = Url

    End Sub

End Class