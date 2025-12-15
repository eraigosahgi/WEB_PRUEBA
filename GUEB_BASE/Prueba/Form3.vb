Imports System
Imports System.IO.Ports
Imports System.Threading

Public Class Form3
    'Private WithEvents PSerie As New System.IO.Ports.SerialPort
    'Dim WithEvents Pserie As SerialPort = New System.IO.Ports.SerialPort("COM2", 9600, Parity.None, 8, StopBits.One)
    Dim WithEvents Pserie As SerialPort = New System.IO.Ports.SerialPort("COM3", 9600, Parity.Odd, 7, StopBits.One)
    Dim WithEvents StrDato As String
    Public Delegate Sub DelegPuertoSerie()
    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    End Sub

    Public Function AbrirPuertoSerial() As String
        Dim StrLecura As String = ""


        Try
            'PSerie = My.Computer.Ports.OpenSerialPort("COM2")  'Llamar al constructor
            'PSerie.BaudRate = 9600            'Fijar velocidad de comunicaciones
            'PSerie.DataBits = 8                  'Longitud en bits para Byte de datos
            'PSerie.Parity = IO.Ports.Parity.None          'Asignar paridad(enumeracion parity)
            'PSerie.StopBits = 1       'Bits parada despues byte de datos

            Pserie.ReceivedBytesThreshold = 9
            Pserie.Handshake = IO.Ports.Handshake.RequestToSend
            Pserie.Encoding = System.Text.Encoding.ASCII

            'PSerie.ReadTimeout = 1000



            If PSerie.IsOpen Then
                PSerie.Close()
            End If
            PSerie.Open()
            'Try
            '    strDato1 = PSerie.ReadExisting
            'Catch ex As Exception
            '    strDato1 = "Error dato1"
            'End Try
            'escribir(strDato1)

            'PSerie.Close()
            AbrirPuertoSerial = StrLecura
            MessageBox.Show(StrDato)
        Catch ex As Exception
            'PSerie.Close()
            'Cl_Funciones.DesplegarErrorMensaje(ex, "No Es posible Acceder al puerto")
            AbrirPuertoSerial = ""

        End Try

    End Function
    Public Sub EscribirPuertoSerial(PDato As String)
        Try


            'Pserie.WriteLine("S11 " & vbCr & vbCr)
            Pserie.Write(PDato)
            'Thread.Sleep(20)
            'Pserie.Write("S11" & vbCr)
            'Pserie.Write("S334" & vbCr)
            'Pserie.ReadTimeout = 500
            StrDato = Pserie.ReadExisting
            'escribir(StrDato1, False)

        Catch ex As Exception
            'Cl_Funciones.DesplegarError(ex)

        Finally
            If Pserie.IsOpen Then
                '  PSerie.Close()
            End If

        End Try

    End Sub



    Private Sub REC1(ByVal sender As System.Object, ByVal e As System.IO.Ports.SerialDataReceivedEventArgs) ' Handles PSerie.DataReceived

        sender.Text = PSerie.ReadTo(Chr(13))
        MessageBox.Show("pASO")
        Try
            'Observaciones.Text = Observaciones.Text.Replace("S11", "")
            'If TextBox2.Text.Length = 4 Then
            'Label1.Text = "Weight: " & TextBox2.Text / 100
            'End If
        Catch ex As Exception
        End Try
        Try
            'TextBox2.Text = TextBox2.Text.Replace("S08A", "")
        Catch ex As Exception
        End Try
    End Sub

    Public Sub Dato_a_Textobx()
        Try
            escribir(StrDato, True)
        Catch ex As Exception

        End Try

    End Sub



    Public Sub escribir(ByVal palabra As String, PEnter As Boolean)

        If Me.TxtCodigo.InvokeRequired Then
            Dim DelegadoTextBox As New DelegPuertoSerie(AddressOf Dato_a_Textobx)
            Me.Invoke(DelegadoTextBox)
        Else
            If PEnter Then
                palabra += vbCrLf
            End If

            TxtCodigo.AppendText(palabra)

        End If

    End Sub


    Private Sub getWeightButton_Click(sender As Object, e As EventArgs) Handles getWeightButton.Click
        AbrirPuertoSerial()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        EscribirPuertoSerial("S11" & vbCr)
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Pserie.Close()
    End Sub

    Private Sub PSerie_DataReceived(sender As Object, e As IO.Ports.SerialDataReceivedEventArgs) Handles Pserie.DataReceived
        Try
            'StrDato1 = Pserie.ReadTo(Chr(13))
            ' MessageBox.Show(strDato1)
            Try
                StrDato = Pserie.ReadExisting
            Catch ex As Exception
                StrDato = "Error dato1"
            End Try
            'TxtCodigo.AppendText(StrDato1 & vbCrLf)
            escribir(StrDato, True)
            'MessageBox.Show(StrDato1.Text)
            


        Catch ex As Exception
            'Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    
End Class