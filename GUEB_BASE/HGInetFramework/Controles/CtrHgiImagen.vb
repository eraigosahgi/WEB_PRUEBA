Public Class CtrHgiImagen
	Dim Forma As Form
	Public EliminarImagen As Boolean = False
	Private Sub CmdCargarImagen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCargarImagen.Click
		PicFoto.LoadImage()

		Try
			'Se agrega validacion de dimensaciones de las imagenes
			Dim validacion_dimensiones As String
			validacion_dimensiones = ValidarDimensionesImagen(PicFoto.Image, 0)
			If validacion_dimensiones <> String.Empty Then

				If Cl_FuncionesForms.MensajeOkCancelar(validacion_dimensiones) = DialogResult.OK Then
					Dim imgbitmap As Bitmap = New Bitmap(PicFoto.Image)
					Dim resizedImage As Image = resizeImage(imgbitmap, New Size(1024, 768))
					PicFoto.Image = resizedImage
				Else
					PicFoto.Image = Nothing
					Exit Sub
				End If
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub


	Public Shared Function resizeImage(ByVal imgToResize As Image, ByVal size As Size) As Image
		Return CType((New Bitmap(imgToResize, size)), Image)
	End Function
	Private Sub CmdEliminarImagen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEliminarImagen.Click
		If Cl_FuncionesForms.MensajeInterrogacion("Esta seguro de Retirar la Imagen?", False) = DialogResult.Yes Then
			PicFoto.EditValue = Nothing
			EliminarImagen = True
		End If
	End Sub


	Private Sub CtrHgiImagen_Resize(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Resize
		PicFoto.Width = Me.Width - 2
		PicFoto.Height = Me.Height - 30
		Me.CmdEliminarImagen.Top = PicFoto.Height + 5
		Me.CmdCargarImagen.Top = CmdEliminarImagen.Top
		Me.CmdVisualizarImagen.Top = CmdEliminarImagen.Top
		PicFoto.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Squeeze

	End Sub

	Private Sub CmdVisualizarImagen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdVisualizarImagen.Click
		Try

			Dim ObjFrmImg As New FrmVImg
			Dim forma As Form = Nothing
			ObjFrmImg.PicImagen.Image = Me.PicFoto.Image
			forma = ObjFrmImg
			forma.MdiParent = Cl_VariablesGlobales.FormaPpal
			forma.Show()




			'Dim Archivo As String
			'Archivo = Cl_VariablesGlobales.Ruta & Cl_VariablesGlobales.Usuario.Usuario
			'Me.PicFoto.Image.Save(Archivo)
			'Cl_FuncionesArchivos.AbrirArchivoNavegador(Archivo, 1)



		Catch ex As Exception
		End Try
	End Sub
	'Validacion para las dimensiones de las imagenes soportadas para HGI SAS
	Public Function ValidarDimensionesImagen(imagen As Image, numero As Integer) As String
        Dim ancho_maximo As Integer = 1200
        Dim ancho_minimo As Integer = 300
        Dim alto_maximo As Integer = 1200
        Dim alto_minimo As Integer = 300
		Try
			Dim dimensiones_requeridas As String = "La imagen debe tener las siguientes dimnensiones " + vbCrLf + " Ancho Máximo: " + ancho_maximo.ToString() + "mpx" + vbCrLf + " Ancho Mínimo: " + ancho_minimo.ToString() + "mpx" + vbCrLf + " Alto Máximo: " + alto_maximo.ToString() + "mpx" + vbCrLf + " Alto Mínimo: " + alto_minimo.ToString() + "mpx"

			Dim pregunta As String = "¿Desea que el sistema la ajuste a las dimensiones requeridas?"

			If imagen.PhysicalDimension.Width > ancho_maximo Then
				Return dimensiones_requeridas + vbCrLf + vbCrLf + " El ancho máximo no cumple con las dimensiones" + vbCrLf + vbCrLf + pregunta
			End If

			If imagen.PhysicalDimension.Width < ancho_minimo Then
				Return dimensiones_requeridas + vbCrLf + vbCrLf + " El ancho mínimo no cumple con las dimensiones" + vbCrLf + vbCrLf + pregunta
			End If

			If imagen.PhysicalDimension.Height > alto_maximo Then
				Return dimensiones_requeridas + vbCrLf + vbCrLf + " El alto máximo no cumple con las dimensiones" + vbCrLf + vbCrLf + pregunta
			End If

			If imagen.PhysicalDimension.Height < alto_minimo Then
				Return dimensiones_requeridas + vbCrLf + vbCrLf + " El alto mínimo no cumple con las dimensiones" + vbCrLf + vbCrLf + pregunta
			End If

			Return ""
		Catch ex As Exception
			Return ""
		End Try

	End Function
End Class
