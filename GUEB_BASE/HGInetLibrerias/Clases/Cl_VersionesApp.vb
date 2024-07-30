Public Class Cl_VersionesApp

	''' <summary>
	''' Calcula el serial de activación de la estación
	''' </summary>
	''' <param name="Pin">Pin de la estación</param>
	''' <param name="CodLicencia">Código Licencia</param>
	''' <param name="Identificacion"></param>
	''' <param name="Programa"></param>
	''' <param name="Edicion">Edición estación</param>
	''' <param name="Companias"></param>
	''' <param name="Empresas"></param>
	''' <param name="Estaciones">Número de estaciones</param>
	''' <param name="Accesos"></param>
	''' <returns></returns>
	Public Shared Function SerialEstacion(ByVal Pin As String, ByVal CodLicencia As String, ByVal Identificacion As String, ByVal Programa As String, ByVal Edicion As String, ByVal Companias As Integer, ByVal Empresas As Integer, ByVal Estaciones As Integer, ByVal Accesos As Integer) As String
		Dim serial As String = ""
		Dim serialfinal As String = ""
		Dim i As Integer = 0
		Dim StrSerialApl

		StrSerialApl = Pin & CodLicencia & Identificacion & Programa & Edicion & Companias & Empresas & Estaciones & Accesos

		serial = Cl_Encriptacion.Encripta(StrSerialApl)

		If serial.Length < 6 Then
			serial += "2010HGI"
		End If
		serialfinal = Right(serial, 3)
		serial = Left(serial, 3)
		serialfinal = serialfinal & serial
		Return serialfinal
	End Function

End Class
