Imports System.Text
Imports VB = Microsoft.VisualBasic

''' <summary>
''' Clase con funciones de seguridad
''' </summary>
''' <remarks></remarks>

Public Class Cl_Seguridad
    
    ''
    ''' <summary>
    ''' Funcion que encripta una cadena de caracteres
    ''' </summary>
    ''' <param name="Pass">String a convertir</param>
    ''' <returns>Cadena encriptada</returns>
    ''' <remarks></remarks>
    Public Shared Function Encripta(ByVal Pass As String) As String
        Dim Clave As String, i As Integer, Pass2 As String
        Dim CAR As String, Codigo As String
        Clave = "%*&/@#$A"
        'Clave = "@#$A"
        Pass2 = ""
        For i = 1 To Len(Pass)
            CAR = Mid(Pass, i, 1)
            Codigo = Mid(Clave, ((i - 1) Mod Len(Clave)) + 1, 1)
            Pass2 = Pass2 & Right("0" & Hex(Asc(Codigo) Xor Asc(CAR)), 2)
        Next i
        Return Pass2
    End Function
    

    ''' <summary>
    ''' Serial de los programas
    ''' </summary>
    ''' <param name="CodLicencia">Codigo Licencia</param>
    ''' <param name="Identificacion">Nit</param>
    ''' <param name="Programa">Id programa</param>
    ''' <param name="Edicion">Edicion del programa</param>
    ''' <param name="Estaciones">Nro Estaciones lic</param>
    ''' <param name="Accesos">Nro Accesos</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function SerialPrograma(ByVal CodLicencia As String, ByVal Identificacion As String, ByVal Programa As String, ByVal Edicion As String, ByVal Companias As Integer, ByVal Empresas As Integer, ByVal Estaciones As Integer, ByVal Accesos As Integer) As String
        Dim serial As String = ""

        If Identificacion.Length < 6 Then
            Identificacion += "HGINET1234"
        End If
        'serial = Cl_Encriptacion.Encripta(Codigo & Identificacion & Programa & Edicion & Companias & Empresas & Estaciones & Accesos)
        'serial = Cl_Encriptacion.Encripta(Identificacion & Programa & Edicion & Companias & Empresas & Estaciones & Accesos)
        serial = Cl_Encriptacion.Encripta(CodLicencia & Identificacion & Programa & Edicion & Companias & Empresas & Estaciones & Accesos)

        If serial.Length < 25 Then
            serial += "KB14GG58LOP58UYOJHR47OUY598"
        End If
        serial = Left(serial, 25)
        Return serial
    End Function
    

End Class
