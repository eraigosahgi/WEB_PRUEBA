Imports FworkHgi
Imports System.Xml
Imports DevExpress.XtraEditors

Public Class HgiLblTxt
    Inherits System.Windows.Forms.UserControl
    Private _titulo1 As String = "Default" 'Nombre del lbl'
    Private objDefecto As Byte = 0
    'Private _pOpcion As String = "Default"



    Public Property titulo() As String
        Get
            titulo = _titulo1
        End Get
        Set(ByVal Value As String)
            _titulo1 = Value
            Lbl.Text = Value
        End Set
    End Property
    Public Property P_Defecto() As Byte
        Get
            Return objDefecto
        End Get
        Set(ByVal Value As Byte)
            objDefecto = Value
            Txt.P_Defecto = Value
            Mdefecto()
        End Set
    End Property
    
    Public Sub New()
        ' Llamada necesaria para el Diseñador de Windows Forms.

        InitializeComponent()
        'Txt.P_Defecto = 1
        
        Me.Txt.Left = 72
        
    End Sub
    Private Sub HgiLblTxt_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'Me.Lbl.Text = _titulo1


        'Me.Txt.TipoDato = _titulo
        
    End Sub

    Private Sub HgiLblTxt_Resize(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Resize
        'Txt.Left = Lbl.Left + TxtClave.Width + 1
        Txt.Width = Me.Width - Lbl.Width - 5
    End Sub
    Public Overridable Sub Mdefecto()
        Try
            If objDefecto = 1 Then
                Txt.Mdefecto()
                Me.Font = Cl_VariablesGlobales.FuenteGral
                Me.MinimumSize = Cl_VariablesGlobales.Tamano
                Me.Height = Cl_VariablesGlobales.Tamano.Height


                Me.Txt.Font = Cl_VariablesGlobales.FuenteGral
                Me.Txt.MinimumSize = Cl_VariablesGlobales.Tamano
                Me.Txt.Height = Cl_VariablesGlobales.Tamano.Height

                Me.Lbl.Font = Cl_VariablesGlobales.FuenteGral
                Me.Lbl.MinimumSize = Cl_VariablesGlobales.Tamano
                Me.Lbl.Height = Cl_VariablesGlobales.Tamano.Height
            End If

        Catch ex As Exception

        End Try
    End Sub
End Class
