Imports FworkHgi
Imports System.Data.SqlClient
''' <summary>
''' CLASE GENERAL PARA LAS VARIABLES GLOBALES
''' </summary>
''' <remarks></remarks>

Public Class Cl_VariablesGlobalesNomina
    'Variables Globales de Mantenimiento

    ''' <summary>
    ''' Nombre de la aplicación
    ''' </summary>
    ''' <remarks>hola como estas</remarks>
    Public Const GstrNombreAplicacion As String = "HGINET Nómina"

    ''' <summary>
    ''' Archivo de datos en version Access
    ''' </summary>
    ''' <remarks></remarks>
    Public Const GstrArchivoDatos As String = "Nomina.dat"

    ''' <summary>
    ''' Archivo del registro de la Aplicación
    ''' </summary>
    ''' <remarks></remarks>
    Public Const ArchivoDeRegistro As String = "\hgi.ini"
    ''' <summary>
    ''' Año de la version
    ''' </summary>
    ''' <remarks>año de la versión</remarks>
    Public Const GintAnoVer As Integer = 2009


    Public GStrConexion As String = My.Application.Info.DirectoryPath

    Public Shared GIntDiasCalendario As Short

    Public Shared GStrConceptoBasico As String
    Public Shared GStrConceptoPrima As String
    Public Shared GStrConceptoIntCesantias As String
    Public Shared GStrConceptoVacaciones2 As String
    'Public Shared GStrConceptoVacacionesDef As String
    Public Shared gIntMes As Integer
    Public Shared GintSalarioMinimo As Double
    Public Shared NroSalariosTope1 As Integer = 25
    

    ''' <summary>
    ''' Archivo(.ini) de registro de la aplicación.
    ''' </summary>
    ''' <returns>Ruta completa del archivo</returns>
    ''' <remarks></remarks>

    Public Function RutaArchivoDeRegistro() As String
        Return My.Application.Info.DirectoryPath & ArchivoDeRegistro
    End Function






End Class
