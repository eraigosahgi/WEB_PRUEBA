Public Class HgiCheck
    Inherits DevExpress.XtraEditors.CheckEdit
    Event TeclaEnter(ByVal Sender As System.Object)
    Dim TamanoChk As System.Drawing.Size = New System.Drawing.Size(0, 15)
    Private _Edicion As Integer = 1
    Private _DeshabilitaM As Boolean = True
    Public Property P_Edicion() As Integer
        Get
            Return _Edicion
        End Get
        Set(ByVal Value As Integer)
            _Edicion = Value
            EvaluarEdicion()

        End Set
    End Property
    Public Overridable Property DeshabilitaM() As Boolean
        Get
            Return _DeshabilitaM
        End Get
        Set(ByVal value As Boolean)
            _DeshabilitaM = value
        End Set
    End Property

    Private Sub HgiCheck_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress
        If Asc(e.KeyChar) = Keys.Enter Then
            RaiseEvent TeclaEnter(sender)
            System.Windows.Forms.SendKeys.Send("{tab}")

        End If
    End Sub

    Public Sub New()
        Me.Checked = False
        Me.Properties.AutoHeight = False
        Me.Properties.AutoWidth = True


        'Me.MaximumSize = TamanoChk
        'Me.MinimumSize = TamanoChk
        Me.Size = TamanoChk

        'Me.Height = TamanoChk.Height

        


    End Sub
    Private Sub EvaluarEdicion()

        If Cl_VariablesGlobales.IdEdicion < P_Edicion Then
            Me.Enabled = False
            'Me.ToolTip = "Opción no Permitida para esta Edición"
        End If
    End Sub
End Class
