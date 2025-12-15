Public Class HgiTab
    Inherits DevExpress.XtraTab.XtraTabControl


    Sub New()
        'DevExpress.UserSkins.OfficeSkins.Register()
        'DevExpress.UserSkins.BonusSkins.Register()
        'Cl_Versiones.OpcionesdeInicio()
        'Cl_Versiones.EstablecerConfiguracionRegional()
        'Cl_Versiones.EstablecerFormatos()



        Me.LookAndFeel.Style = DevExpress.LookAndFeel.UserLookAndFeel.Default.Style
        Me.LookAndFeel.SkinName = DevExpress.LookAndFeel.UserLookAndFeel.Default.SkinName
        Me.LookAndFeel.UseDefaultLookAndFeel = False
        Me.LookAndFeel.UseWindowsXPTheme = False
        Me.TabStop = False






    End Sub
    Private Sub EvaluarEdicion()
        Dim Valor As Integer = -1
        Dim j As Integer
        For j = 0 To TabPages.Count - 1
            Try
                If TabPages(j).Tag Is Nothing Then
                    TabPages(j).Tag = -1
                End If
                Valor = TabPages(j).Tag
            Catch ex As Exception
                Valor = -1
            End Try


            If Cl_VariablesGlobales.IdEdicion < Valor Then
                '       tab1 = TabPages(j)
                TabPages(j).PageEnabled = False
            Else
                TabPages(j).PageEnabled = True



            End If
        Next

    End Sub

    

    Private Sub HgiTab_HandleCreated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.HandleCreated
        EvaluarEdicion()
    End Sub

    
End Class
