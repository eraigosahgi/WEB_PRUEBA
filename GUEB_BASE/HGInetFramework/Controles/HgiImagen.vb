Public Class HgiImagen
    Inherits DevExpress.XtraEditors.PictureEdit
    Private _Edicion As Integer = 1
    Public Property P_Edicion() As Integer
        Get
            Return _Edicion
        End Get
        Set(ByVal Value As Integer)
            _Edicion = Value
            EvaluarEdicion()

        End Set
    End Property



    Public Sub New()
    



    End Sub
    Private Sub EvaluarEdicion()

        If Cl_VariablesGlobales.IdEdicion < P_Edicion Then
            Me.Enabled = False
            'Me.ToolTip = "Opción no Permitida para esta Edición"
        End If
    End Sub
End Class
