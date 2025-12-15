
Public Class HgiUrl
    Inherits Label
    Dim _Direccion As String
    
    Public Sub New()
        Me.TextAlign = ContentAlignment.BottomLeft
        Me.AutoSize = False
        Me.Font = Cl_VariablesGlobales.FuenteGral
        'Me.MinimumSize = Cl_VariablesGlobales.Tamano
        'Me.Height = Cl_VariablesGlobales.Tamano.Height
    End Sub

    Public Overridable Property Direccion() As String
        Get
            Return _Direccion
        End Get
        Set(ByVal value As String)
            _Direccion = value

        End Set
    End Property

    Private Sub HgiUrl_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Click
        Dim frmnav As New FrmNavegador
        Try
            Dim Forma As Form
            frmnav.HgiTextDireccion.Text = Direccion
            frmnav.dir = frmnav.HgiTextDireccion.Text
            Forma = frmnav
            Forma.MdiParent = Cl_VariablesGlobales.FormaPpal
            Forma.Show()


        Catch ex As Exception

        End Try
    End Sub

    Private Sub HgiUrl_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.MouseLeave
        Me.ForeColor = Color.Black
    End Sub
    

    Private Sub HgiUrl_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Me.MouseMove
        Me.ForeColor = Color.Blue
    End Sub
End Class
