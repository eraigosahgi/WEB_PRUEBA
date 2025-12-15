
Public Class HgiLabel
    'Inherits Windows.Forms.Label
    Inherits DevExpress.XtraEditors.LabelControl
    Private objDefecto As Byte = 0
    Private _Edicion As Integer = 1
    Private _TextAlign As System.Drawing.ContentAlignment = ContentAlignment.BottomLeft
    Public Property P_Edicion() As Integer
        Get
            Return _Edicion
        End Get
        Set(ByVal Value As Integer)
            _Edicion = Value
            EvaluarEdicion()

        End Set
    End Property
    Public Property P_Defecto() As Byte
        Get
            Return objDefecto
        End Get
        Set(ByVal Value As Byte)
            objDefecto = Value
            Mdefecto()
        End Set
    End Property
    Public Property TextAlign() As System.Drawing.ContentAlignment
        Get
            Return _TextAlign
        End Get
        Set(ByVal Value As System.Drawing.ContentAlignment)
            _TextAlign = Value


        End Set
    End Property
    Public Sub New()
        Mdefecto()
    End Sub
    Private Sub Mdefecto()
        objDefecto = 0
        If objDefecto = 1 Then
            Me.AutoSize = False
            Me.Font = Cl_VariablesGlobales.FuenteGral
            Me.MinimumSize = Cl_VariablesGlobales.Tamano
            Me.Height = Cl_VariablesGlobales.Tamano.Height
        End If

    End Sub
    Private Sub EvaluarEdicion()

        If Cl_VariablesGlobales.IdEdicion < P_Edicion Then
            Me.Enabled = False
            'Me.ToolTip = "Opción no Permitida para esta Edición"
        End If
    End Sub

    Private Sub InitializeComponent()
        Me.SuspendLayout()
        '
        'HgiLabel
        '
        Me.Size = New System.Drawing.Size(0, 13)
        Me.ResumeLayout(False)

    End Sub
End Class
