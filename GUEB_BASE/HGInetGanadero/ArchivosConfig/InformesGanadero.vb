Public Class InformesGanadero

    Public Shared Function Rinforme(ByVal ninforme As String) As String
        Dim rinf As String = ""
        Select Case UCase(ninforme)
            Case "ANIMALES"
                rinf = My.Application.Info.DirectoryPath & "\Informes\" & "Inf_Animales.frx"
            Case "ANIMALESD"
                rinf = My.Application.Info.DirectoryPath & "\Informes\" & "Inf_Animalesd.frx"
            Case Else
        End Select
        Return rinf
    End Function
End Class
