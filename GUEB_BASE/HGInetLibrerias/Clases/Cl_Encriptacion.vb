Imports System
Imports System.Security.Cryptography
Imports System.IO
Imports System.Text
Imports System.Text.Encoding
Imports System.ComponentModel

''' <summary>
''' Clase de Encriptación Rijndael
''' </summary>
''' <remarks></remarks>
Public Class Cl_Encriptacion
    Public Const KeyEncriptacion1 As String = "z25j87lo401r36h9"
    Public Const KeyEncriptacion2 As String = "fedcba9876543210"

    ''' <summary>
    ''' Encripta cualquier texto
    ''' </summary>
    ''' <param name="strMensaje"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>

    Public Shared Function Encripta(ByVal strMensaje As String) As String

        'Crea el objeto con la libreria para encriptar
        Dim objRijndael As Rijndael = Rijndael.Create
        Try


            objRijndael.Mode = CipherMode.CBC
            objRijndael.Padding = PaddingMode.PKCS7

            'Convierte la Clave en ByteArray
            'Dim SecretKey As Byte() = ASCII.GetBytes("01234567890abcde")
            Dim bytSecretKey As Byte() = ASCII.GetBytes(KeyEncriptacion1)
            objRijndael.KeySize = 128
            objRijndael.Key = bytSecretKey

            'Convierte la IV en ByteArray
            'Dim iv As Byte() = ASCII.GetBytes("fedcba9876543210")
            Dim iv As Byte() = ASCII.GetBytes(KeyEncriptacion2)
            objRijndael.BlockSize = 128
            objRijndael.IV = iv

            'Convierte el Mensaje en ByteArray
            Dim encrypted As Byte() = ASCII.GetBytes(strMensaje)

            'Crea la instancia para Encriptador
            Dim encryptor As ICryptoTransform = objRijndael.CreateEncryptor(bytSecretKey, iv)

            'Ejecuta la rutina para Encriptar
            Dim bytresult As Byte() = encryptor.TransformFinalBlock(ASCII.GetBytes(strMensaje), 0, strMensaje.Length)

            'Libera Recursos
            objRijndael.Clear()
            encryptor.Dispose()

            'Retorna los resultados como Hex y como Base64
            'Me.strMensajeHex = BytesToHex(bytresult)
            'Me.strMensajeBin = System.Convert.ToBase64String(bytresult)

            'Retorna el resultado como string
            Encripta = BytesToHex(bytresult)

        Catch ex As Exception
            Encripta = strMensaje
        End Try


        Exit Function
    End Function
    ''' <summary>
    ''' Desencripta
    ''' </summary>
    ''' <param name="strMensajeHex"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function DesEncripta(ByVal strMensajeHex As String) As String

        'Crea el objeto con la libreria para encriptar
        Dim objRijndael As Rijndael = Rijndael.Create
        objRijndael.Mode = CipherMode.CBC
        objRijndael.Padding = PaddingMode.PKCS7

        'Convierte la Clave en ByteArray
        'Dim SecretKey As Byte() = ASCII.GetBytes("01234567890abcde")
        Dim bytSecretKey As Byte() = ASCII.GetBytes(KeyEncriptacion1)
        objRijndael.KeySize = 128
        objRijndael.Key = bytSecretKey

        'Convierte la IV en ByteArray
        'Dim iv As Byte() = ASCII.GetBytes("fedcba9876543210")
        Dim iv As Byte() = ASCII.GetBytes(KeyEncriptacion2)
        objRijndael.BlockSize = 128
        objRijndael.IV = iv

        'Convierte el TextoEncryptado en ByteArray
        Dim bytMensaje As Byte() = HexToBytes(strMensajeHex)

        'Crea la instancia para Desencriptar
        Dim objdecryptor As ICryptoTransform = objRijndael.CreateDecryptor(bytSecretKey, iv)

        'Ejecuta la rutina para Desencriptar
        Dim bytResultado As Byte() = objdecryptor.TransformFinalBlock(bytMensaje, 0, bytMensaje.Length)

        'Libera Recursos
        objRijndael.Clear()
        objdecryptor.Dispose()

        'Retorna el resultado como string
        DesEncripta = ASCII.GetString(bytResultado)

    End Function


    ''' <summary>
    ''' HexToBytes: Convierte una variable tipo String codificada en hexadecimal a un array de Bytes
    ''' </summary>
    ''' <param name="Hex"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Shared Function HexToBytes(ByVal Hex As String) As Byte()
        Dim numBytes As Integer = Hex.Length / 2
        Dim bytes(numBytes - 1) As Byte
        For n As Integer = 0 To numBytes - 1
            Dim hexByte As String = Hex.Substring(n * 2, 2)
            bytes(n) = Integer.Parse(hexByte, Globalization.NumberStyles.HexNumber)
        Next
        Return bytes
    End Function


    ''' <summary>
    ''' BytesToHex: Convierte un array de Bytes a una variable tipo String codificada en hexadecimal
    ''' </summary>
    ''' <param name="bytes"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Shared Function BytesToHex(ByVal bytes() As Byte) As String
        Dim hex As New StringBuilder
        For n As Integer = 0 To bytes.Length - 1
            hex.AppendFormat("{0:X2}", bytes(n))
        Next
        Return hex.ToString
    End Function
End Class
