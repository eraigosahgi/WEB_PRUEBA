Imports System.Management

Public NotInheritable Class WMIService
	Implements IDisposable
	''' <summary>
	''' ???
	''' </summary>
	''' <param name="path"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
    Public Shared Function GetInstance(ByVal path As String) As WMIService
        If String.IsNullOrEmpty(path) Then
            Return New WMIService("//./root/cimv2")
        Else
            Return New WMIService(path)
        End If
    End Function
    '
    Private scopeCore As ManagementScope
    Private queryCacheCore As Dictionary(Of String, ManagementObjectCollection)
	Private connectedCore As Boolean = False
	''' <summary>
	''' ???
	''' </summary>
	''' <param name="path"></param>
	''' <relation></relation>
	''' <remarks></remarks>
    Private Sub New(ByVal path As String)
        queryCacheCore = New Dictionary(Of String, ManagementObjectCollection)()
        Dim options As New ConnectionOptions()
        options.Impersonation = ImpersonationLevel.Impersonate
        options.Authentication = AuthenticationLevel.Packet
        Me.scopeCore = New ManagementScope(path, options)
        Try
            Scope.Connect()
            connectedCore = Scope.IsConnected
        Catch
            connectedCore = False
        End Try
	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <relation></relation>
	''' <remarks></remarks>
    Public Sub Dispose() Implements IDisposable.Dispose
        connectedCore = False
        If queryCacheCore IsNot Nothing Then
            For Each pair As KeyValuePair(Of String, ManagementObjectCollection) In queryCacheCore
                If pair.Value IsNot Nothing Then
                    pair.Value.Dispose()
                End If
            Next pair
            queryCacheCore.Clear()
            queryCacheCore = Nothing
        End If
        scopeCore = Nothing
	End Sub

	''' <summary>
	''' Obtiene el core de la conexión
	''' </summary>
	''' <value>True o False</value>
	''' <returns>True o False</returns>
	''' <relation>Utilidades</relation>
	''' <remarks></remarks>
    Public ReadOnly Property Connected() As Boolean
        Get
            Return connectedCore
        End Get
	End Property

	''' <summary>
	''' ???
	''' </summary>
	''' <value></value>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
    Public ReadOnly Property Scope() As ManagementScope
        Get
            Return scopeCore
        End Get
	End Property

	''' <summary>
	''' ???
	''' </summary>
	''' <value></value>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
    Private ReadOnly Property QueryCache() As Dictionary(Of String, ManagementObjectCollection)
        Get
            Return queryCacheCore
        End Get
	End Property

	''' <summary>
	''' ???
	''' </summary>
	''' <param name="queryString"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
    Private Function GetManagementObjectCollection(ByVal queryString As String) As ManagementObjectCollection
        Dim result As ManagementObjectCollection = Nothing
        Dim query As New ObjectQuery(queryString)
        Using searcher As New ManagementObjectSearcher(Scope, query)
            result = searcher.Get()
        End Using
        Return result
	End Function

	''' <summary>
	''' ???
	''' </summary>
	''' <param name="queryString"></param>
	''' <param name="allowQueryCaching"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
    Public Function GetObjectCollection(ByVal queryString As String, ByVal allowQueryCaching As Boolean) As ManagementObjectCollection
        Dim result As ManagementObjectCollection = Nothing
        If allowQueryCaching Then
            QueryCache.TryGetValue(queryString, result)
        End If
        If result Is Nothing Then
            result = GetManagementObjectCollection(queryString)
            If allowQueryCaching Then
                If QueryCache.ContainsKey(queryString) Then
                    QueryCache(queryString) = result
                Else
                    QueryCache.Add(queryString, result)
                End If
            End If
        End If
        Return result
	End Function

	''' <summary>
	''' ???
	''' </summary>
	''' <param name="queryString"></param>
	''' <param name="allowQueryCaching"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
    Public Function GetObjects(ByVal queryString As String, ByVal allowQueryCaching As Boolean) As ManagementObject()
        Dim result(-1) As ManagementObject
        Dim collection As ManagementObjectCollection = GetObjectCollection(queryString, allowQueryCaching)
        If collection IsNot Nothing Then
            result = New ManagementObject(collection.Count - 1) {}
            collection.CopyTo(result, 0)
        End If
        Return result
    End Function
End Class






