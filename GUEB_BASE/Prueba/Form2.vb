Imports FworkHgi

Public Class Form2
    Dim Puerto As Cl_VariablesGlobales.PuertoSerial
    Public WithEvents FuncionesHardware As Cl_FuncionesHardware
    Public Delegate Sub DelegPuertoSerie()
    Dim StrDatoPuerto As String
    Private Sub getWeightButton_Click(sender As Object, e As EventArgs) Handles getWeightButton.Click
        FuncionesHardware.AbrirPuertoSerial()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim StrDato As String
        StrDato = "S08F" & vbCr
        StrDato = "S11" & vbCr
        FuncionesHardware.EscribirPuertoSerial(StrDato)



    End Sub





    Private Sub FuncionesHardware_Faro(sender As Object, e As EventArgs) Handles FuncionesHardware.RecibeDatoPuerto

        Try
            StrDatoPuerto = FuncionesHardware.LeerDato & vbCrLf
            escribir(StrDatoPuerto, True)
        Catch ex As Exception

        End Try

    End Sub


    Public Sub Dato_a_Textobx()
        Try
            escribir(StrDatoPuerto, True)
        Catch ex As Exception
        End Try

    End Sub

    Public Sub escribir(ByVal palabra As String, PEnter As Boolean)
        If Me.TxtCodigo.InvokeRequired Then
            Dim DelegadoTextBox As New DelegPuertoSerie(AddressOf Dato_a_Textobx)
            Me.Invoke(DelegadoTextBox)
        Else
            TxtCodigo.AppendText(palabra)

        End If

    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles Me.Load
        With Puerto
            .Puerto = "Com3"  'Llamar al constructor
            .Bs = 9600            'Fijar velocidad de comunicaciones
            .BDatos = 7                  'Longitud en bits para Byte de datos
            .Paridad = IO.Ports.Parity.Odd           'Asignar paridad(enumeracion parity)
            .BParada = 1       'Bits parada despues byte de datos

        End With
        

        FuncionesHardware = New Cl_FuncionesHardware(Puerto)
    End Sub
End Class