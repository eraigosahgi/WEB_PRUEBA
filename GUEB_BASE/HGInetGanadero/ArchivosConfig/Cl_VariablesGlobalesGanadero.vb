Imports FworkHgi
Imports System.Data.SqlClient
''' <summary>
''' CLASE GENERAL PARA LAS VARIABLES GLOBALES
''' </summary>
''' <remarks></remarks>

Public Class Cl_VariablesGlobalesGanadero
    Public Const GstrNombreAplicacion As String = "Hgi Ganadero"
    Public Const GstrArchivoDatos As String = "Nomina.dat"
    Public Const ArchivoDeRegistro As String = "\Hgi.ini"
    Public GStrConexion As String = My.Application.Info.DirectoryPath
    Public Const GintDiasGestacion As Integer = 283
    Public Const GintDiasLactancia As Integer = 305
    Public Const GintDiasPrimerServicioPostParto As Integer = 45
    Public Const GintDiasSecado As Integer = 223
    Public Const GintDiasCiclo As Integer = 21

    ''' <summary>
    ''' Archivo(.ini) de registro de la aplicación.
    ''' </summary>
    ''' <returns>Ruta completa del archivo</returns>
    ''' <remarks></remarks>
    Public Function RutaArchivoDeRegistro() As String
        Return My.Application.Info.DirectoryPath & ArchivoDeRegistro
    End Function
















End Class
