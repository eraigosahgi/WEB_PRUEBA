Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Text
Imports System.Threading.Tasks
Imports System.Drawing.Printing
Imports System.Management
Imports System.Windows.Forms
Imports System.IO
Imports LibreriaGlobalHGInet.ObjetosComunes.Licenciamiento

Public Class Cl_Impresoras
	''' <summary>
	''' funcion que obtiene el nombre de la impresora por defecto
	''' </summary>
	''' <returns>nombre de la impresora por defecto</returns>
	''' <remarks></remarks>
	Public Shared Function GetImpresoraPredefinida() As String
		Dim impresora As String = ""
		Dim comboInstalledPrinters As New ComboBox
		Dim printDoc As New PrintDocument

		comboInstalledPrinters.Dock = DockStyle.Top

		Dim i As Integer
		Dim pkInstalledPrinters As String

		For i = 0 To PrinterSettings.InstalledPrinters.Count - 1
			pkInstalledPrinters = PrinterSettings.InstalledPrinters.Item(i)
			comboInstalledPrinters.Items.Add(pkInstalledPrinters)
			If (printDoc.PrinterSettings.IsDefaultPrinter()) Then
				comboInstalledPrinters.Text = printDoc.PrinterSettings.PrinterName
				Exit For
			End If
		Next

		Return comboInstalledPrinters.Text

	End Function
	''' <summary>
	''' Valida si la impreosra predeterminada esta dentro de las permitidas
	''' </summary>
	''' <returns>true si permite imprimir y la impresora esta correcto</returns>
	''' <remarks></remarks>
	Public Shared Function GetPermiteImprimir() As Boolean

		Dim Impresora As String = Cl_Impresoras.GetImpresoraPredefinida()
		Dim wmiSQL As SelectQuery = New SelectQuery("select * from Win32_Printer")
		Dim printers As ManagementObjectCollection = New ManagementObjectSearcher(wmiSQL).[Get]()

		For Each printer As ManagementObject In printers
			Dim nombre As String = String.Empty
			Dim pde As PropertyDataCollection.PropertyDataEnumerator = printer.Properties.GetEnumerator()

			While pde.MoveNext()


				If pde.Current.Value IsNot Nothing Then
					Dim valor As String = CStr(pde.Current.Value.ToString())
					If pde.Current.Name.Contains("Caption") Then
						nombre = valor

					ElseIf pde.Current.Name.Equals("PortName") AndAlso valor.ToLowerInvariant().Contains("usb") Or valor.ToLowerInvariant().Contains("ts") Or valor.ToLowerInvariant().Contains("lpt") Or valor.ToLowerInvariant().Contains("ws") Then
						If nombre = Impresora Then
							Return True
						End If

					End If
				End If
			End While

		Next

		Return False

	End Function


	''' <summary>
	''' retorna la lista de impresoras habilitadas o fisicas
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function GetListaImpresoras() As List(Of String)
		Dim Impresoras As List(Of String) = New List(Of String)

		Dim wmiSQL As SelectQuery = New SelectQuery("select * from Win32_Printer")
		Dim printers As ManagementObjectCollection = New ManagementObjectSearcher(wmiSQL).[Get]()

		For Each printer As ManagementObject In printers
			Dim nombre As String = String.Empty
			Dim pde As PropertyDataCollection.PropertyDataEnumerator = printer.Properties.GetEnumerator()
			Dim agregar As Boolean = False
			While pde.MoveNext()

				If pde.Current.Value IsNot Nothing Then
					Dim valor As String = CStr(pde.Current.Value.ToString())
					If pde.Current.Name.Contains("Caption") Then
						nombre = valor

					ElseIf pde.Current.Name.Equals("PortName") AndAlso valor.ToLowerInvariant().Contains("usb") Or valor.ToLowerInvariant().Contains("ts") Or valor.ToLowerInvariant().Contains("lpt") Or valor.ToLowerInvariant().Contains("ws") Then
						agregar = True

						'If nombre = Impresora Then
						'    Return True
						'End If

					End If
				End If
			End While

			If agregar And Not String.IsNullOrEmpty(nombre) Then
				Impresoras.Add(nombre)
			End If


		Next

		Return Impresoras

	End Function

	''' <summary>
	''' caracteristicas de impresoras instaladas
	''' </summary>
	''' <remarks></remarks>
	Public Shared Sub GetImpresoras()
		Dim VPlano As StreamWriter
		Dim PArchivo As String
		PArchivo = My.Application.Info.DirectoryPath & "\" & "LogImprimir.txt"
		EliminarArchivo(PArchivo)
		VPlano = New StreamWriter(PArchivo, True, System.Text.Encoding.Default)

		Dim wmiSQL As SelectQuery = New SelectQuery("select * from Win32_Printer")
		Dim printers As ManagementObjectCollection = New ManagementObjectSearcher(wmiSQL).[Get]()

		For Each printer As ManagementObject In printers
			Dim nombre As String = String.Empty
			Dim pde As PropertyDataCollection.PropertyDataEnumerator = printer.Properties.GetEnumerator()

			While pde.MoveNext()

				VPlano.WriteLine(String.Format("{0}: {1}", pde.Current.Name, pde.Current.Value))
				VPlano.Flush()
				Debug.Print(String.Format("{0}: {1}", pde.Current.Name, pde.Current.Value))

			End While
			VPlano.WriteLine("------------------------------")
			VPlano.Flush()
		Next

		VPlano.Close()
		VPlano = Nothing
	End Sub

	Public Shared Function EliminarArchivo(ByVal pvstrArchivo As String) As Boolean
		Dim lreturn As Boolean
		lreturn = False
		Try
			'Verificar que la variable no venga vacia
			If Not Len(pvstrArchivo) = 0 Then
				If System.IO.File.Exists(pvstrArchivo) Then
					System.IO.File.Delete(pvstrArchivo)
					lreturn = True
				End If
			End If
			Return lreturn

		Catch ex As Exception
			Return False
		End Try

	End Function




	''' <summary>
	''' Obtiene las impresoras instaladas y retorna una lista de tipo Impresoras
	''' Cada registro contiene Nombre de la impresora y la lista de propiedades
	''' </summary>
	''' <returns></returns>
	Public Shared Function GetInfoImpresoras() As List(Of Impresoras)

		Dim retorno_impresoras As New List(Of Impresoras)

		'	Obtiene las impresoras instaladas.
		Dim consulta_impresoras As SelectQuery = New SelectQuery("select * from Win32_Printer")
		Dim impresoras As ManagementObjectCollection = New ManagementObjectSearcher(consulta_impresoras).[Get]()

		'	Recorre las impresoras obtenidas y constuye el objeto con las propiedades correspondientes
		For Each impresora As ManagementObject In impresoras

			Dim nombre As String = String.Empty

			Dim pde As PropertyDataCollection.PropertyDataEnumerator = impresora.Properties.GetEnumerator()
			Dim propiedades_impresora As List(Of Propiedad) = New List(Of Propiedad)()

			'	Recorre las propiedades de cada impresora.
			While pde.MoveNext()

				If pde.Current.Value IsNot Nothing Then
					Dim valor As String = CStr(pde.Current.Value.ToString())
					If pde.Current.Name.Contains("Caption") Then
						nombre = valor
					End If
				End If

				'	Constuye cada propiedad de la impresora y la añade a la lista de propiedades.
				Dim propiedad As Propiedad = New Propiedad()
				propiedad.Nombre = pde.Current.Name
				propiedad.Valor = String.Format("{0}", pde.Current.Value)

				propiedades_impresora.Add(propiedad)

			End While

			' Añade el registro a la lista de retorno.
			Dim objeto_impresora As Impresoras = New Impresoras()
			objeto_impresora.Nombre = nombre
			objeto_impresora.InfoPropiedades = New List(Of Propiedad)()
			objeto_impresora.InfoPropiedades = propiedades_impresora
			retorno_impresoras.Add(objeto_impresora)

		Next

		Return retorno_impresoras

	End Function


End Class




