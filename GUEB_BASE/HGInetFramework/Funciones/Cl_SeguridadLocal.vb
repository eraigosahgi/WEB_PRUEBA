Imports System.Text
Imports VB = Microsoft.VisualBasic

''' <summary>
''' Clase con funciones de seguridad
''' </summary>
''' <remarks></remarks>

Public Class Cl_SeguridadLocal


    ''' <summary>
    ''' Función  para desencriptar una cadena de texto
    ''' </summary>
	''' <param name="Pass">Cadena a desencriptar</param>
	''' <relation>Utilidades</relation>
    ''' <returns>cadena desencriptada</returns>
    ''' <remarks></remarks>
    Public Shared Function DesEncripta(ByVal Pass As String) As String
        Dim Clave As String, i As Integer, Pass2 As String
        Dim CAR As String, Codigo As String
        Dim j As Integer
        Clave = "%*&/@#$A"
        'Clave = "@#$A"
        Pass2 = ""
        j = 1
        For i = 1 To Len(Pass) Step 2
            CAR = Mid(Pass, i, 2)
            Codigo = Mid(Clave, ((j - 1) Mod Len(Clave)) + 1, 1)
            Pass2 = Pass2 & Chr(Asc(Codigo) Xor Val("&h" + CAR))
            j = j + 1
        Next i
        Return Pass2
    End Function




End Class
