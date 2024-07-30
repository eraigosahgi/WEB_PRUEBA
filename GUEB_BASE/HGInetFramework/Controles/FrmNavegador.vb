Public Class FrmNavegador 
    Public dir As String
    Dim Origen As Byte


    Private Sub BtnNavegar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNavegar.Click

        WebBrowser1.Navigate(HgiTextDireccion.Text)
    End Sub

    Private Sub FrmNavegador_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Origen = 1 Then
            If Cl_FuncionesArchivos.ValidarArchivo(dir, True) Then
                WebBrowser1.Navigate(dir)
            End If
        Else
            WebBrowser1.Navigate(dir)
        End If

    End Sub

Private Sub HgiTextDireccion_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles HgiTextDireccion.KeyDown
    If e.KeyCode = Keys.Enter Then
    WebBrowser1.Navigate(HgiTextDireccion.Text)
    End If
    If e.KeyCode = Keys.F5 Then
    WebBrowser1.Refresh()
    End If
End Sub

    Private Sub CmdAtras_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdAtras.Click
        WebBrowser1.GoBack()

    End Sub

    'Public Sub New(POrigen As Byte)
    '    Origen = POrigen
    '    ' Llamada necesaria para el diseñador.
    '    InitializeComponent()
    '    If POrigen = 1 Then
    '        PanelControl1.Visible = False
    '        Me.Text = "Ayuda"


    '    End If

    '    ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

    'End Sub
End Class