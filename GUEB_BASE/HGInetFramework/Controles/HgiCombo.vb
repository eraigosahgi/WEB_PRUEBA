Imports FworkHgi

''' <summary>
''' Hgi TextBox Texbox personalizado
''' </summary>
''' <remarks></remarks>
Public Class HgiCombo
    Inherits DevExpress.XtraEditors.ComboBoxEdit
    Event Cambia(ByVal sender As System.Object, ByVal e As EventArgs)
    Event TeclaEnter(ByVal Sender As System.Object)



#Region "Variables"
    Private ObjDefecto As Byte = 0
    Private soloMayu As Boolean = False
    Private nNumeros As Boolean = False
    Private nDecimales As Boolean = False
    Private sLetras As Boolean = False
    Private lnLetNum As Boolean = False
    Private _BorderColor As Color
    Private Const WM_PAINT As Integer = &HF
    Private IamON As Boolean
    Private _ActivarBuscar As Boolean
    ''' <summary>
    ''' Array para los dígitos válidos 
    ''' </summary>
    ''' <remarks></remarks>
    Protected digitos() As Char
    ''' <summary>
    ''' Tipo de datos
    ''' </summary>
    ''' <remarks></remarks>
    Private _tipoDato As TipoDatos

    ''' <summary>
    ''' Los tipos de datos válidos para el control 
    ''' </summary>
    ''' <remarks></remarks>
    Public Enum TipoDatos
        Letras      'Solo Letras 
        Doble       'Números decimales con notación científica 
        Moneda      'Números decimales 
        Entero      'Números enteros 
        Hexadecimal 'Números hexadecimales 
        Octal       'Números octales 
        Binario     'Números binarios 
        Let_Num     'De todo
    End Enum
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


#End Region
#Region "Constructores"
    ''' <summary>
    ''' Constructor inicial
    ''' </summary>
    ''' <remarks></remarks>
    Sub New()

        


    End Sub
#End Region
#Region "Propiedades"
    ''' <summary>
    ''' Tipo de dato
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Overridable Property TipoDato() As TipoDatos
        Get
            Return _tipoDato
        End Get
        Set(ByVal value As TipoDatos)
            ' cambiar el array para que solo acepte los valores indicados 
            Dim s As String
            _tipoDato = value
            Select Case _tipoDato
                Case TipoDatos.Binario
                    s = "01"
                Case TipoDatos.Entero
                    s = "0123456789"
                Case TipoDatos.Hexadecimal
                    s = "0123456789ABCDEFabcdef"
                Case TipoDatos.Moneda
                    s = "0123456789-+,."
                Case TipoDatos.Octal
                    s = "01234567"
                Case TipoDatos.Letras
                    s = "ABCDEFGHIJKLMNOPQRSTUVWXYZÑñabcdefghijklmnopqrstuvwxyz áéíóú"
                Case TipoDatos.Let_Num
                    s = "ABCDEFGHIJKLMNOPQRSTUVWXYZÑñabcdefghijklmnopqrstuvwxyzáéíóú0123456789,.;()/¿?¡!""%&{}[] -_:*+@"
                Case Else
                    s = "0123456789-+,Ee"
            End Select
            digitos = (s & ChrW(8) & ChrW(13)).ToCharArray
        End Set
    End Property
    Public Property P_Defecto() As Byte
        Get
            Return ObjDefecto
        End Get
        Set(ByVal Value As Byte)
            ObjDefecto = Value
            Mdefecto()
        End Set

    End Property

#End Region
#Region "Métodos"
    Public Sub Mdefecto()
        'If ObjDefecto = 1 Then
        Me.Properties.Appearance.Font = Cl_VariablesGlobales.FuenteGral
        Me.Font = Cl_VariablesGlobales.FuenteGral
        Me.MinimumSize = Cl_VariablesGlobales.Tamano
        Me.Height = Cl_VariablesGlobales.Tamano.Height
        Me.Properties.Appearance.BackColor = Cl_VariablesGlobales.ColorFActivo
        Me.Properties.Appearance.ForeColor = Cl_VariablesGlobales.ColorTActivo
        Me.Properties.AppearanceReadOnly.BackColor = Cl_VariablesGlobales.ColorFSoloLectura
        Me.Properties.AppearanceReadOnly.ForeColor = Cl_VariablesGlobales.ColorTSoloLectura
        Me.Properties.AppearanceFocused.BackColor = Cl_VariablesGlobales.ColorFFoco
        Me.Properties.AppearanceFocused.ForeColor = Cl_VariablesGlobales.ColorTFoco
        Me.Properties.AppearanceDisabled.BackColor = Cl_VariablesGlobales.ColorFInactivo
        Me.Properties.AppearanceDisabled.ForeColor = Cl_VariablesGlobales.ColorTInactivo
        Me.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        'Me.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Default
        Me.EnterMoveNextControl = True
        Me.Properties.AutoComplete = True

        'End If

    End Sub
#End Region
#Region "Eventos"
    Private Sub HgiCombo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress
        If Asc(e.KeyChar) = Keys.Enter Then
            RaiseEvent TeclaEnter(sender)
        End If
    End Sub
    Private Sub HgiComboBox_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.SelectedIndexChanged
        RaiseEvent Cambia(Me, New EventArgs)
    End Sub
    Private Sub EvaluarEdicion()

        If Cl_VariablesGlobales.IdEdicion < P_Edicion Then
            Me.Enabled = False
            'Me.ToolTip = "Opción no Permitida para esta Edición"
        End If
    End Sub

#End Region

    

End Class
