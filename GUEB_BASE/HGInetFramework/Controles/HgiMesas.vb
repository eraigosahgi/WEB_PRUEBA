Public Class HgiMesas
    Dim Forma As Form

    Public Sub NombreEncabezado(ByVal Nombre As String)
        LblNombre.Text = Nombre
    End Sub
    Public Sub IndicadorMesa(ByVal Color As Color)
        LblMarca.BackColor = Color
    End Sub
End Class
