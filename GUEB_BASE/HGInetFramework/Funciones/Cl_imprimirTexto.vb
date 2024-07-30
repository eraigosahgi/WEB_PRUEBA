Option Explicit On
'Imports System.IO
Public Class Cl_imprimirTexto

	''' <summary>
	''' !!!
	''' </summary>
	''' <remarks></remarks>
	Sub Imprimir()
		Dim objFSO
		Dim objStream
		objFSO = CreateObject("Scripting.FileSystemObject")
		objStream = objFSO.CreateTextFile("LPT1")
		objStream.Write(Chr(27) & "!" & Chr(11))
		objStream.Writeline("Este es un ejemplo de impresion diercta en el puerto lpt1")
		objStream.Writeline("este ejemplo es para impresoras fiscales")
		objStream.Writeline("que tienen navaja de corte y")
		objStream.Writeline("un cajo de donero conectada")
		objStream.Writeline("")
		objStream.Writeline("")
		objStream.Writeline("")
		objStream.Writeline(Chr(27) & "m" & Chr(109)) ' este es un corte de ticket, no completo
		objStream.Writeline(Chr(27) & "p" & Chr(&H0) & Chr(&H64) & Chr(&H64))
		' este abre el cajon del dinero
		objStream = Nothing
		objFSO = Nothing
	End Sub







End Class
