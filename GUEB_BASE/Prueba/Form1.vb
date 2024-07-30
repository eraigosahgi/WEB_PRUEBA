Imports System.IO
Imports System.Net



Public Class Form1
    Private Sub ConsultaSaldo()
        Dim request As HttpWebRequest
        Dim response As HttpWebResponse = Nothing
        Dim sr As StreamReader
        Dim Url As String
        Dim Cliente As String
        Dim Api As String

        Url = "https://api.hablame.co/saldo/consulta/"
        Cliente = "10011131"
        Api = "WYXkG4MCCziBWJy7eJ6xZLnWHxyNQ4"
        ' Create the web request  
        request = DirectCast(WebRequest.Create(Url & "?cliente=" & Cliente & "&api=" & Api), HttpWebRequest)
        ' Get response  
        response = DirectCast(request.GetResponse(), HttpWebResponse)
        sr = New StreamReader(response.GetResponseStream())
        Dim SDelimitador As String = ","
        Dim AEncabezado() As String = {"Resultado", "ResuladoT", "Cliente", "Saldo", "Credito", "Bloqueo"}
        Dim Campo As String = ""
        Dim PosSaldo As Byte = 0
        Dim StrDato As String
        Dim saldo As String
        For i As Integer = 0 To UBound(AEncabezado)
            Campo = AEncabezado(i)
            Select Case Campo
                Case "Saldo"
                    PosSaldo = i
                Case Else
            End Select
        Next
        Dim aDatos() As String ' vector para el cvs   

        Do While (sr.Peek >= 0)
            aDatos = sr.ReadLine.Split(SDelimitador)
            StrDato = aDatos(PosSaldo).ToString
            saldo = Mid(StrDato, InStr(StrDato, ":") + 2, 10)
            Label1.Text = Mid(saldo, 1, InStrRev(saldo, ".") - 1)

        Loop
        sr.Close() ' cierra el streamReader   
    End Sub
    Private Sub Envio()
        Dim request As HttpWebRequest
        Dim response As HttpWebResponse = Nothing
        Dim sr As StreamReader
        Dim Url As String
        Dim Cliente As String
        Dim Api As String
        Dim Numero As String
        Dim Mensaje As String
        Dim Referencia As String
        Url = "https://api.hablame.co/sms/envio/"
        Cliente = "10011131"
        Api = "WYXkG4MCCziBWJy7eJ6xZLnWHxyNQ4"
        'Numero = "3136469239,3136469247"
        Numero = "3136469239"
        Mensaje = "Tercera Prueba"
        Referencia = "Compañia de prueba"
        Mensaje = Txt1.Text
        ' Create the web request  
        request = DirectCast(WebRequest.Create(Url & "?cliente=" & Cliente & "&api=" & Api & "&numero=" & Numero & "&sms=" & Mensaje & "&referencia=" & Referencia), HttpWebRequest)
        ' Get response  
        response = DirectCast(request.GetResponse(), HttpWebResponse)
        sr = New StreamReader(response.GetResponseStream())
        Dim SDelimitador As String = ","
        Dim AEncabezado() As String = {"Resultado", "ResuladoT", "Cliente", "Saldo", "Credito", "Bloqueo", "precio_sms"}
        Dim Campo As String = ""
        Dim PosSaldo As Byte = 0
        Dim StrDato As String
        Dim saldo As String
        For i As Integer = 0 To UBound(AEncabezado)
            Campo = AEncabezado(i)
            Select Case Campo
                Case "precio_sms"
                    PosSaldo = i
                Case Else
            End Select
        Next
        Dim aDatos() As String ' vector para el cvs   
        Try

        
        Do While (sr.Peek >= 0)
            aDatos = sr.ReadLine.Split(SDelimitador)
            StrDato = aDatos(PosSaldo).ToString
            saldo = Mid(StrDato, InStr(StrDato, ":") + 2, 10)
            Label1.Text = Mid(saldo, 1, InStrRev(saldo, ".") - 1)

            Loop
        Catch ex As Exception

        End Try
        sr.Close() ' cierra el streamReader   
    End Sub

    Private Sub getWeightButton_Click(sender As Object, e As EventArgs) Handles getWeightButton.Click
        Envio()
    End Sub
End Class