Imports FworkHgi
Imports System.Data.SqlClient
''' <summary>
''' CLASE GENERAL PARA LAS VARIABLES GLOBALES
''' </summary>
''' <remarks></remarks>

Public Class Cl_VariablesGlobalesRegistro
    'Variables Globales de Mantenimiento
    ''' <summary>
    ''' Nombre de la aplicación
    ''' </summary>
    ''' <remarks>hola como estas</remarks>
    Public Const GstrNombreAplicacion1 As String = "Hgi Registro de Compañias"
    Public Shared IdCompania As String = ""
    Public Shared DatosLicReg As New Cl_VariablesGlobales.LicenciaHgiNet
End Class
