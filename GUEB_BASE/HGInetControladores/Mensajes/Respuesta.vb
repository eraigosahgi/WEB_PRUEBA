
''' <summary>
''' Clase para respuestas de funciones de HGInet
''' </summary>
''' <remarks></remarks>
Public Class Respuesta



#Region "Propiedades"

	Private _codigo As CodigoRespuesta
	Private _mensaje As String
    Private _excepcion As Exception
	Private _idrespuesta As List(Of String)

	''' <summary>
	''' Código de la respuesta
	''' </summary>
	Public Property Codigo As CodigoRespuesta
		Get
			Return _codigo
		End Get
		Set(ByVal valor As CodigoRespuesta)
			_codigo = valor
		End Set
	End Property

	''' <summary>
	''' Mensaje de la respuesta
	''' </summary>
	Public Property Mensaje As String
		Get
			Return _mensaje
		End Get
		Set(ByVal valor As String)
			_mensaje = valor
		End Set
	End Property

	''' <summary>
	''' Excepción de la respuesta
	''' </summary>
	Public Property Excepcion As Exception
		Get
			Return _excepcion
		End Get
		Set(ByVal valor As Exception)
			_excepcion = valor
		End Set
    End Property

    ''' <summary>
    ''' Mensaje de la respuesta
    ''' </summary>
	Public Property IdRespuesta As List(Of String)
		Get
			Return _idrespuesta
		End Get
		Set(ByVal valor As List(Of String))
			_idrespuesta = valor
		End Set
	End Property

#End Region

	''' <summary>
	''' Constructor vacío
	''' </summary>
	''' <remarks></remarks>
	Public Sub New()

	End Sub

	''' <summary>
	''' Constructor de respuesta para una Excepción
	''' </summary>
	''' <param name="_codigo">código de respuesta</param>
	''' <param name="_excepcion">excepción</param>
	''' <remarks></remarks>
	Public Sub New(ByVal _codigo As CodigoRespuesta, ByVal _excepcion As Exception)

		Codigo = _codigo

		If _excepcion IsNot Nothing Then

			If _excepcion.InnerException Is Nothing Then
				Mensaje = String.Format("{0} ---- InnerException:{1}", _excepcion.Message, _excepcion.InnerException.Message)
			Else
				Mensaje = _excepcion.Message
			End If

			Excepcion = _excepcion
		End If

	End Sub

End Class
