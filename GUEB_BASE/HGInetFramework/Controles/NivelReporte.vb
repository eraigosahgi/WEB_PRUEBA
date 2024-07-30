Option Explicit On
'Option Strict On
Public Class NivelReporte
    Public PbolImprime As Boolean
    Public frm As Object
    Event CambiaNivel(ByVal Sender As System.Object)

    Public Sub ValidarSecciones()
        PbolImprime = False
        If ChkMuestra.Checked = True Then
            PbolImprime = True
        End If
    End Sub



    Private Sub ChkMuestra_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkMuestra.CheckedChanged
        Try
            If ChkMuestra.Checked = True And Me.CboNivel.Text = "" Then
                ChkMuestra.Checked = False
            End If
            Me.ChkSp.Enabled = ChkMuestra.Checked
            Me.ChkRepite.Enabled = ChkMuestra.Checked
            Me.CboBorde.Enabled = ChkMuestra.Checked
            Me.CboOrdenC.Enabled = ChkMuestra.Checked
            Me.ChkAsc.Enabled = ChkMuestra.Checked
            Me.TxtAlto.Enabled = ChkMuestra.Checked
            RaiseEvent CambiaNivel(sender)
        Catch ex As Exception

        End Try


    End Sub

    Public Sub New()

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()
        'Combo.TxtClave.Text = "*"
        Combo.LblNombre.Visible = False
        Me.ChkMuestra.Checked = False

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

    End Sub

    Private Sub CboNivel_Cambia(sender As Object, e As EventArgs) Handles CboNivel.Cambia
        RaiseEvent CambiaNivel(sender)
    End Sub

    Private Sub CboNivel_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CboNivel.KeyDown
        If e.KeyCode = Keys.Delete Then
            CboNivel.Text = Nothing
            ChkMuestra.Checked = False
            Combo.TxtClave.Text = ""
            CboOrdenC.Text = Nothing
            TxtAlto.Text = 15
            RaiseEvent CambiaNivel(sender)
        End If
    End Sub

    Private Sub CboNivel_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboNivel.SelectedIndexChanged
        Try
            frm.Llenarcombo(Me)
        Catch ex As Exception
        End Try
    End Sub


    
End Class
