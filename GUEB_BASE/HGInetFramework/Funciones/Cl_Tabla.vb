Public Class Cl_Tabla

    Private m_ID1 As String
    Private m_Name As String
    Private m_Valor As Integer

	''' <summary>
	''' Obtiene o asigna un código
	''' </summary>
	''' <value>Código</value>
	''' <relation>Utilidades</relation>
	''' <returns>Código</returns>
	''' <remarks></remarks>
    Public Property Codigo() As String
        Get
            Return m_ID1
        End Get
        Set(ByVal Value As String)
            m_ID1 = Value
        End Set
    End Property

	''' <summary>
	''' Obtiene o asigna una descripción
	''' </summary>
	''' <value>Descripción</value>
	''' <relation>Utilidades</relation>
	''' <returns>Descripción</returns>
	''' <remarks></remarks>
    Public Property Descripcion() As String
        Get
            Return m_Name
        End Get
        Set(ByVal Value As String)
            m_Name = Value
        End Set
    End Property

	''' <summary>
	''' Obtiene o asigna un valor
	''' </summary>
	''' <value>Valor</value>
	''' <relation>Utilidades</relation>
	''' <returns>Valor</returns>
	''' <remarks></remarks>
    Public Property Valor() As Integer
        Get
            Return m_Valor
        End Get
        Set(ByVal Value As Integer)
            m_Valor = Value
        End Set
	End Property

	''' <summary>
	''' Constructor de la clase
	''' </summary>
	''' <param name="ai_ID">Id</param>
	''' <param name="ai_Name">Nombre</param>
	''' <param name="ai_Valor">Valor</param>
	''' <relation>Utilidades</relation>
	''' <remarks></remarks>
    Sub New(ByVal ai_ID As String, ByVal ai_Name As String, ByVal ai_Valor As Integer)
        m_ID1 = ai_ID
        m_Name = ai_Name
        m_Valor = ai_Valor
    End Sub


End Class
