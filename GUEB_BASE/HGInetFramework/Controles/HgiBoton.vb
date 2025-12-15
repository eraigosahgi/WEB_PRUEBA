Public Class HgiBoton
    Inherits DevExpress.XtraEditors.SimpleButton
    Private _Oculta As Boolean = False
    Private _DeshabilitaM As Boolean = True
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
    Public Overridable Property Oculta() As Boolean
        Get
            Return _Oculta
        End Get
        Set(ByVal value As Boolean)
            _Oculta = value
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

    Private Sub InitializeComponent()
        Me.SuspendLayout()
        Me.ResumeLayout(False)

    End Sub
    Sub New()
        'MDefecto()
    End Sub
    Public Function EvaluarEdicion() As Boolean
        EvaluarEdicion = True
        If Cl_VariablesGlobales.IdEdicion < P_Edicion Then
            EvaluarEdicion = False
        End If
        Me.Enabled = EvaluarEdicion


    End Function
End Class

