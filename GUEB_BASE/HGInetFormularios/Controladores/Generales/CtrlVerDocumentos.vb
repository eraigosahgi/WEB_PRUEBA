Imports HGInetFormularios
Imports FworkHgi

Public Class CtrlVerDocumentos

	''' <summary>
	''' Muestra los documentos segun la transacción seleccionada
	''' </summary>
	''' <param name="TipoTransaccion">Tipo Transacción 1:Documentos,2:Pagos,3:Causaciones</param>
	''' <param name="PTransaccion">Código Transacción</param>
	''' <param name="PDocumento">Número Documento</param>
	''' <remarks></remarks>
	Public Shared Sub MostrarDocumentosGrid(ByVal TipoTransaccion As Byte, ByVal PTransaccion As String, ByVal PDocumento As Long)
		Dim Permisos As CL_Permisos = New CL_Permisos()
		Dim permiso As String = String.Empty
		Select Case TipoTransaccion
			Case 1
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "10211")
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "40211")
					Case Else
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "10211")
				End Select

				If CBool(Permisos.Consultar.Tag) = True Then

					permiso = Cl_Funciones.NombrexClave("TblTransacciones", PTransaccion, Nothing, "0", "")

					If permiso <> "" Then
						Dim frm As New FrmDocumentos(PTransaccion, PDocumento)
						frm.MdiParent = Cl_VariablesGlobales.FormaPpal
                        frm.Show()
                        'se envia la tecla enter para hacer lo mismo que se hace en el forms y cargue todos los parametros y validaciones de la transaccion
                        frm.transaccion_TeclaEnter(0)
                        'se asigna al forms el num ero del documento ya que en le proceso anterior de tecla enter es como si se ingresara al forms y se seleccionara la trasnsaccion
                        frm.TxtDocumento.Text = PDocumento
                        'se da la tecla enter en el forms para que cargue el documento.
                        frm.Documento_TeclaEnter(0)
                    Else
						Cl_FuncionesForms.MensajeCritico("Código No existe o no tiene permisos")
					End If

				End If

			Case 2
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "10212")
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "40215")
					Case Else
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "10212")
				End Select

				If CBool(Permisos.Consultar.Tag) = True Then

					permiso = Cl_Funciones.NombrexClave("TblTransacciones", PTransaccion, Nothing, "0", "")

					If permiso <> "" Then
						Dim frm As New FrmPagos(0, "0", 0, PTransaccion, PDocumento)
						frm.MdiParent = Cl_VariablesGlobales.FormaPpal
						frm.Show()
						frm.Transaccion_TeclaEnter(0)
						frm.DocPagosG.IntRecibo = PDocumento
						frm.Documento_TeclaEnter(0)
					Else
						Cl_FuncionesForms.MensajeCritico("Código No existe o no tiene permisos")
					End If

				End If

			Case 3
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "10213")

				If CBool(Permisos.Consultar.Tag) = True Then

					permiso = Cl_Funciones.NombrexClave("TblTransacciones", PTransaccion, Nothing, "0", "")

					If permiso <> "" Then
						Dim frm As New FrmCausaciones(PTransaccion, PDocumento)
						frm.MdiParent = Cl_VariablesGlobales.FormaPpal
                        frm.Show()

                        frm.Transaccion_TeclaEnter(0)
                        frm.Documento.Text = PDocumento
                        frm.MostrarDocumento(PTransaccion, PDocumento, True)
                    Else
						Cl_FuncionesForms.MensajeCritico("Código No existe o no tiene permisos")
					End If

				End If

		End Select
	End Sub

End Class
