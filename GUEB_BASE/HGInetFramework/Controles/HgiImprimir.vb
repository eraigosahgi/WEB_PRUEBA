Imports DevExpress.Utils.Menu

Public Class HgiImprimir
    Inherits DevExpress.XtraEditors.DropDownButton
    Public Shared Nmenu As New DXPopupMenu
    Private WithEvents Dx1 As New DXMenuItem
    Private WithEvents Dx2 As New DXMenuItem
    'Event Cambia(ByVal sender As System.Object, ByVal e As EventArgs)
    Event SelOpcion(ByVal IdOpcion As Integer)




    'Private Sub InitializeComponent()
    'Me.SuspendLayout()
    'Me.ResumeLayout(False)
    'MDefecto()
    'End Sub
   
    Private Sub MDefecto1()

        Try



            Nmenu.Items.Clear()



            Me.Text = "Generar"
            Me.Image = FworkHgi.My.Resources.HgiImprimir
            Dx1.Caption = "PDF"
            Dx1.Image = FworkHgi.My.Resources.hgipdf_16
            Dx1.Tag = 2
            Nmenu.Items.Add(Dx1)
            Dx2.Caption = "Mail"
            Dx2.Image = FworkHgi.My.Resources.hgimail_16
            Dx2.Tag = 4
            Nmenu.Items.Add(Dx2)

            Me.LookAndFeel.UseDefaultLookAndFeel = True

            Me.ActAsDropDown = True

            Me.DropDownControl = Nmenu
        Catch ex As Exception

        End Try
        'Me.DropDownArrowStyle = DevExpress.XtraEditors.DropDownArrowStyle.SplitButton

    End Sub



    Private Sub CmdExportar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Me.Click

        RaiseEvent SelOpcion(0)

    End Sub

    Private Sub menu_click(ByVal sender As Object, ByVal e As EventArgs) Handles Dx1.Click
        RaiseEvent SelOpcion(1)

    End Sub
    Private Sub menu_click2(ByVal sender As Object, ByVal e As EventArgs) Handles Dx2.Click
        RaiseEvent SelOpcion(2)
    End Sub



    Public Sub New()
        MDefecto1()
    End Sub
End Class

