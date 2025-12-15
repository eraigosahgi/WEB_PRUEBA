Imports System.IO.Ports
Imports System.Threading
Public Class Cl_FuncionesHardware
    'Public Shared WithEvents Pserie As SerialPort = New System.IO.Ports.SerialPort("COM3", 9600, Parity.Odd, 7, StopBits.One)
    Public Shared WithEvents Pserie As SerialPort
    Private Shared StrDato As String
    Private Shared Leyo As Boolean
    Public Shared Event RecibeDatoPuerto As EventHandler
    Dim Forma As Form
    
    Public Function AbrirPuertoSerial() As Boolean
        Try
            AbrirPuertoSerial = False
            Pserie.ReceivedBytesThreshold = 9
            Pserie.Handshake = IO.Ports.Handshake.RequestToSend
            Pserie.Encoding = System.Text.Encoding.ASCII

            'PSerie.ReadTimeout = 1000
            If Pserie.IsOpen Then
                Pserie.Close()
            End If
            If Cl_VariablesGlobales.PuertoBalanza.TipoPuerto = Cl_VariablesGlobales._TipoPuerto.DataLogic Then
                Pserie.Open()
            End If


            AbrirPuertoSerial = True
         Catch ex As Exception
            
        End Try
        If AbrirPuertoSerial = False Then
            Cl_FuncionesForms.MensajeCritico("No Fue posible Abrir el puero serial " & Pserie.PortName)
        End If
    End Function
    Public Function LeerDato() As String
        'Do Until Leyo
        'Loop
        Return StrDato

    End Function
    Public Function CerrarPuertoSerial() As Boolean


        Try


            If Pserie.IsOpen Then
                Pserie.Close()
            End If
            Return True
        Catch ex As Exception
            'PSerie.Close()
            'Cl_Funciones.DesplegarErrorMensaje(ex, "No Es posible Acceder al puerto")
            Return False
        End Try

    End Function
    Public Sub EscribirPuertoSerial(PDato As String)
        Try
            'Pserie.Write("S334" & vbCr)
            Pserie.Write(PDato)

            Pserie.ReadExisting()

        Catch ex As Exception
            'Cl_Funciones.DesplegarError(ex)


        End Try

    End Sub







    Public Shared Sub PSerie_DataReceived(sender As Object, e As IO.Ports.SerialDataReceivedEventArgs) Handles Pserie.DataReceived
        Try
            'StrDato = Pserie.ReadTo(Chr(13))
            Try
                ' StrDato = Pserie.ReadTo(Chr(13))
                StrDato = Pserie.ReadExisting
                StrDato = Cl_FuncionesTexto.ReemplazaCaracter(StrDato, Chr(13), "")
                'StrDato = Pserie.ReadLine
            Catch ex As Exception
                StrDato = "Error dato1"
            End Try

            'Leyo = True
            RaiseEvent RecibeDatoPuerto(sender, e)

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Public Sub New(Puerto As Cl_VariablesGlobales.PuertoSerial)
		'  Pserie = New System.IO.Ports.SerialPort("COM3", 9600, Parity.Odd, 7, StopBits.One)
		If Puerto.Puerto IsNot Nothing Then
			Pserie = New System.IO.Ports.SerialPort(Puerto.Puerto, Puerto.Bs, Puerto.Paridad, Puerto.BDatos, Puerto.BParada)
		End If
	End Sub
End Class

