Public Class HgiSpn
    Inherits DevExpress.XtraEditors.SpinEdit
    Event TeclaEnter(ByVal Sender As System.Object)

    Private Sub HgiSpn_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress
        If Asc(e.KeyChar) = Keys.Enter Then
            RaiseEvent TeclaEnter(sender)
            System.Windows.Forms.SendKeys.Send("{tab}")

        End If
    End Sub
End Class
