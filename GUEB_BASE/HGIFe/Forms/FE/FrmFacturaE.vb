Option Explicit On
Imports System.Threading
Imports System.Windows.Forms
Imports ConexionDatosHGInet
Imports FworkHgi
Imports HGInetFeAPI
Imports HGInetFormularios

Public Class FrmFacturaE
	Dim FuncionesBd As New Cl_FuncionesBD(Me)
	Dim FuncionesForms As New Cl_FuncionesForms(Me)
	Dim Strsql As String
	Dim cmd As New Cl_EjecutarSQL
	Dim cmdEnviados As New Cl_EjecutarSQL
	Dim cmdDescarga As New Cl_EjecutarSQL
	Dim PorTercero As Byte
	Public Transaccion As String
	Public Shared trd As Thread
	''Public UrlFacturaE As String
	Private CtrlForma As Ctrl_FacturaE
	Dim PstrCampo As String = String.Empty
	Friend WithEvents FormatoBtn As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
	Friend WithEvents FormatoBtnxml As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
	Friend WithEvents FormatoBtnAne As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
	Friend WithEvents FormatoBtnAud As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
	Public Sub New(ByRef ruta As Boolean, Optional ByVal PTransaccion As String = "")
		Try
			Cl_VariablesGlobales.StrUrlProvFacturaE = String.Empty
			InitializeComponent()
			CtrlForma = New Ctrl_FacturaE(Me)
			Transaccion = PTransaccion

			If (Not String.IsNullOrEmpty(Transaccion)) Then

				TblTransaccion.TxtClave.Text = Transaccion
				'Se envia evento que ya tiene toda la logica para que se haga en una sola parte
				TblTransaccion_TeclaEnter(TblTransaccion.TxtClave.Text)

				If Cl_VariablesGlobales.StrUrlProvFacturaE = "" Then
					ruta = False
				Else
					ruta = True
					LblRutaFE.Text = String.Format("Ruta FE: {0}", Cl_VariablesGlobales.StrUrlProvFacturaE)
					LblRutaFE2.Text = LblRutaFE.Text
				End If
			Else
				ruta = True
				LblRutaFE.Visible = False
			End If


		Catch ex As Exception
			Cl_FuncionesForms.MensajeError(ex.Message)
		End Try


	End Sub

	Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		Cl_FuncionesForms.CentrarForma(Me)
		Dim Boton1 As New DevExpress.XtraEditors.Controls.EditorButton
		FormatoBtn = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
		FormatoBtn.Buttons.Add(Boton1)
		FormatoBtn.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		FormatoBtn.Buttons.Item(0).Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.OK
		FormatoBtn.Buttons.Item(0).ToolTip = "Visualizar Archivo"
		FormatoBtn.Buttons.Item(0).Visible = True

		FormatoBtnxml = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
		FormatoBtnxml.Buttons.Add(Boton1)
		FormatoBtnxml.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		FormatoBtnxml.Buttons.Item(0).Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.OK
		FormatoBtnxml.Buttons.Item(0).ToolTip = "Visualizar Archivo"
		FormatoBtnxml.Buttons.Item(0).Visible = True

		FormatoBtnAne = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
		FormatoBtnAne.Buttons.Add(Boton1)
		FormatoBtnAne.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		FormatoBtnAne.Buttons.Item(0).Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.OK
		FormatoBtnAne.Buttons.Item(0).ToolTip = "Descargar Archivo"
		FormatoBtnAne.Buttons.Item(0).Visible = True

		FormatoBtnAud = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
		FormatoBtnAud.Buttons.Add(Boton1)
		FormatoBtnAud.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		FormatoBtnAud.Buttons.Item(0).Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.OK
		FormatoBtnAud.Buttons.Item(0).ToolTip = "Visualizar Archivo"
		FormatoBtnAud.Buttons.Item(0).Visible = True

		DatFechaI.EditValue = Cl_VariablesGlobales.FechaInicial
		DatFechaF.EditValue = Cl_VariablesGlobales.FechaFinal
		Try


			If Transaccion <> Nothing Then
				TblTransaccion.TxtClave.Text = Transaccion
				LeerDocPendientes(True)
				LeerDocEnviados(False)
			End If

		Catch ex As Exception
			Cl_FuncionesForms.MensajeError(ex.Message)
		End Try

		Try



			'With CboTipoDoc1
			'	.Properties.DisplayMember = "Descripcion"
			'	.Properties.ValueMember = "Codigo"
			'	.Properties.SortColumnIndex = 0
			'	.Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoDocumentoElectronico")
			'	.Inicializa1()
			'End With

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		Me.Close()
	End Sub
	''' <summary>
	''' Obtiene los documentos pendientes por enviar.
	''' </summary>
	''' <param name="Foco"></param>
	''' <remarks></remarks>
	Public Sub LeerDocPendientes(ByVal Foco As Boolean)
		Try



			LblRutaFE.Text = String.Format("Ruta FE: {0}", Cl_VariablesGlobales.StrUrlProvFacturaE)
			DgrDocPendientes.DataSource = cmd.SelectSqlDataSet(CtrlForma.SqlFacturaE(TblTransaccion.TxtClave.Text, 1), "TB1").Tables(0)
			cmd.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
			DgrDocPendientes.Formatogrid(False)

			DgrDocPendientes.GridView1.Columns("Empresa").Visible = False
			DgrDocPendientes.GridView1.Columns("Transaccion").Visible = False
			DgrDocPendientes.GridView1.Columns("IdSeguridad").Visible = False
			DgrDocPendientes.GridView1.Columns("RutaPDF").Visible = False

			DgrDocPendientes.GridView1.Columns("Enviar").Width = 50
			DgrDocPendientes.GridView1.Columns("Mensaje").Width = 450
			DgrDocPendientes.AltoAnchoGrid(550, 550, 10)

			If Foco = True Then
				DgrDocPendientes.Focus()
			End If

		Catch ex As Exception
			Cl_FuncionesForms.MensajeError(ex.Message)
		End Try


	End Sub
	''' <summary>
	''' Obtiene los documentos que ya se enviaron
	''' </summary>
	''' <param name="Foco"></param>
	''' <remarks></remarks>
	Public Sub LeerDocEnviados(ByVal Foco As Boolean)
		Try

			DgrEnviados.DataSource = cmdEnviados.SelectSqlDataSet(CtrlForma.SqlFacturaE(TblTransaccion.TxtClave.Text, 0), "TB1").Tables(0)
			cmdEnviados.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual

			With DgrEnviados.GridView1
				.Columns("Empresa").Visible = False
				.Columns("ProcesoCod").Visible = False
				.Columns("Proceso").Visible = False
				.Columns("Transaccion").Visible = False
				.Columns("IdSeguridad").Visible = False
				.Columns("FacturaEGuid").Visible = False
				.Columns("ProcesoFinalizado").Visible = False
				.Columns("Mensaje").Visible = False
				.Columns("Estado").ColumnEdit = Cl_Funciones.GetHgiLookup("EstadofacturaE", 2)
				.Columns("AceptacionAdquiriente").ColumnEdit = Cl_Funciones.GetHgiLookup("AceptacionAdquiriente", 2)
				If (Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntManejaAnexos") = 0) Then
					.Columns("RutaAnexo").Visible = False
				Else
					.Columns("RutaAnexo").Visible = True
				End If

			End With
			DgrEnviados.PonerFormatoColumna("RutaPDF", FormatoBtn)
			DgrEnviados.PonerFormatoColumna("RutaXML", FormatoBtnxml)
			DgrEnviados.PonerFormatoColumna("RutaAnexo", FormatoBtnAne)
			DgrEnviados.PonerFormatoColumna("RutaAuditoria", FormatoBtnAud)

			DgrEnviados.GridView1.Columns("Enviar").Width = 50
			DgrEnviados.GridView1.Columns("NombreAdquiriente").Width = 200
			DgrEnviados.GridView1.Columns("Observación").Width = 200
			DgrEnviados.GridView1.Columns("Enviar").Visible = False
			'DgrEnviados.AltoAnchoGrid(550, 550, 10)

			If ChkPendientes.Checked = True Then
				DgrEnviados.GridView1.Columns("Enviar").Visible = False
				BtnMarcarPendientes.Visible = False
				ChkDesmarcarEnviados.Visible = False
			End If

			If Foco = True Then
				DgrEnviados.Focus()
			End If

		Catch ex As Exception
			Cl_FuncionesForms.MensajeError(ex.Message)
		End Try


	End Sub

	Private Sub TblTransaccion_TeclaEnter(Sender As Object) Handles TblTransaccion.TeclaEnter
		Try

			Ctrl_FacturaE.CargarParametrosEnvio(TblTransaccion.TxtClave.Text)

			LblRutaFE.Visible = True
			LblRutaFE.Text = String.Format("Ruta FE: {0}", Cl_VariablesGlobales.StrUrlProvFacturaE)
			LblRutaFE2.Text = LblRutaFE.Text

			LeerDocPendientes(True)
			LeerDocEnviados(False)

			'End If
		Catch ex As Exception
			Cl_FuncionesForms.MensajeError(ex.Message)
		End Try




	End Sub

	Private Sub CmdGenerar_Click(sender As Object, e As EventArgs) Handles CmdGenerar.Click
		If cmd.ds.Tables("TB1").Rows.Count > 0 Then
			Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Generando Proceso de Facturación Electrónica ... "

			Dim DtDocSeleccionados As DataTable = New DataTable

			DtDocSeleccionados = cmd.ds.Tables("TB1").Select("Enviar = True").CopyToDataTable

			'***Validacion que documentos son del periodo para hacer el Envio a la plataforma
			Dim PDatFechaI As Date
			Dim PDatFechaF As Date

			PDatFechaI = CDate(Cl_VariablesGlobales.AgnoActual & "-" & Cl_VariablesGlobales.PeriodoActual & "-01")
			PDatFechaF = CDate(Cl_VariablesGlobales.AgnoActual & "-" & Cl_VariablesGlobales.PeriodoActual & "-" & Cl_FuncionesFecha.DiasRealesMes(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual))

			Dim query_fecha As String = String.Empty
			query_fecha = "Fecha_Doc " & ">= " & "'" & PDatFechaI & "'" & " And" & " Fecha_Doc" & " <= " & "'" & PDatFechaF & "'"

			Dim DtDocSeleccionadosPeriodo As DataTable = New DataTable

			Try
				DtDocSeleccionadosPeriodo = DtDocSeleccionados.Select(query_fecha).CopyToDataTable
			Catch ex As Exception
				Cl_FuncionesForms.MensajeCritico("No hay documentos para Enviar que sean del Periodo actual")
				Exit Sub
			End Try


			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

			Ctrl_FacturaE.EnviarFacturaE(DtDocSeleccionadosPeriodo, TblTransaccion.TxtClave.Text)
			LeerDocPendientes(True)

			'***Validacion que documentos no son del periodo para hacer agregar mensaje visible al usuario
			If DtDocSeleccionados.Rows.Count <> DtDocSeleccionadosPeriodo.Rows.Count

				For i = 0 To DgrDocPendientes.DataSource.Rows.Count - 1
					If DgrDocPendientes.DataSource.Rows(i)("Fecha_Doc") < PDatFechaI Or DgrDocPendientes.DataSource.Rows(i)("Fecha_Doc") > PDatFechaF
						DgrDocPendientes.DataSource.Rows(i)("Mensaje") = "Documento No pertenece al Periodo Actual para ser enviado a Plataforma de Factura Electrónica"
						DgrDocPendientes.DataSource.Rows(i)("Enviar") = False
					End If
				Next

			End If

			ChkSeleccionar.Text = "Desmarcar Todos"
			ChkSeleccionar.Checked = True
			LeerDocEnviados(False)

			Cl_Funciones.PararBarraProgreso()
		Else
			Cl_FuncionesForms.MensajeCritico("No hay documentos para Enviar")
		End If
	End Sub

	Private Sub ChkSeleccionar_CheckedChanged(sender As Object, e As EventArgs) Handles ChkSeleccionar.CheckedChanged
		Dim i As Integer = 0
		If ChkSeleccionar.Checked = True Then
			ChkSeleccionar.Text = "Desmarcar Todos"
			For i = 0 To cmd.ds.Tables("TB1").Rows.Count - 1
				cmd.ds.Tables("TB1").Rows(i)("Enviar") = True
			Next
		Else
			ChkSeleccionar.Text = "Marcar Todos"
			For i = 0 To cmd.ds.Tables("TB1").Rows.Count - 1
				cmd.ds.Tables("TB1").Rows(i)("Enviar") = False
			Next
		End If

	End Sub

	Private Sub CmdActualizar_Click(sender As Object, e As EventArgs) Handles CmdActualizar.Click
		Try
			ActualizarDocumentos()
		Catch ex As Exception
			Cl_FuncionesForms.MensajeError(ex.Message)
		End Try
	End Sub



	''' <summary>
	''' Ejecuta los servicios de consulta de FE, validando si la cantidad de documentos es mayor a 100 para entonces envia paquetes.
	''' </summary>
	Public Sub ActualizarDocumentos()
		Try

			Dim NDocumentos As Integer = 100
			CmdActualizar.Enabled = False
			Dim DtDocAConsultar As New DataTable
			Dim DtPaquete As New DataTable

			If cmdEnviados.ds.Tables("TB1").Rows.Count > 0 Then
				Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Actualizando el Estado de los Documentos Enviandos a la DIAN ... "
				Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

				If cmdEnviados.ds.Tables("TB1").Select("ProcesoCod <> 90 and ProcesoCod <> 99").Count > 0 Then
					DtDocAConsultar = cmdEnviados.ds.Tables("TB1").Select("ProcesoCod <> 90 and ProcesoCod <> 99").CopyToDataTable
					'Se valida si luego del filtro hay documentos para consultar en FE
					If DtDocAConsultar.Rows.Count > 0 Then
						'Se valida si el numero de documentos a consultar luego del filtro, supera el numero de documentos fijado para el tope
						If DtDocAConsultar.Rows.Count < NDocumentos Then
							'Se envia el lote completo de documentos ya que no supera el numero maximo de consulta
							Ctrl_FacturaE.ActualizaEstado(DtDocAConsultar, TblTransaccion.TxtClave.Text)
						Else
							'Se clona el datatable de paquete para que puede recivir el import del datarow
							DtPaquete = cmdEnviados.ds.Tables("TB1").Clone
							Dim row As DataRow
							'Se itera la lista de resitros del datatable para ir armando los paquetes
							For Each row In DtDocAConsultar.Rows
								DtPaquete.ImportRow(row)
								If DtPaquete.Rows.Count >= NDocumentos Then
									'Se envia paquetes de segun la cantidad de documentos de la variable NDocumentos
									Ctrl_FacturaE.ActualizaEstado(DtPaquete, TblTransaccion.TxtClave.Text)
									DtPaquete.Rows.Clear()
								End If
							Next row
							'Se pregunta si quedo algun remanente de pendiente por actualizar
							If DtPaquete.Rows.Count > 0 Then
								Ctrl_FacturaE.ActualizaEstado(DtPaquete, TblTransaccion.TxtClave.Text)
								DtPaquete.Rows.Clear()
							End If

						End If
					Else
						'Si luego del filtro no existen documentos en estado 100 o 200, entonces se notifica que no hay documentos para Actualizar
						Cl_FuncionesForms.MensajeCritico("No hay documentos para Actualizar")
					End If
					'Ctrl_FacturaE.ActualizaEstado(cmdEnviados.ds.Tables("TB1"))
				Else
					'Si luego del filtro no existen documentos en estado 100 o 200, entonces se notifica que no hay documentos para Actualizar
					Cl_FuncionesForms.MensajeCritico("No hay documentos para Actualizar")
				End If
				LeerDocEnviados(False)
				Cl_Funciones.PararBarraProgreso()
			Else
				Cl_FuncionesForms.MensajeCritico("No hay documentos para Actualizar")
			End If

			'Se habilita el botón nuevamente
			CmdActualizar.Enabled = True
		Catch ex As Exception
			'Si ocurre un error, se habilita nuevamente el botón
			CmdActualizar.Enabled = True
			Cl_FuncionesForms.MensajeError(ex.Message)
		End Try
	End Sub

	Private Sub DgrDocPendientes_CambiaColumna(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrDocPendientes.CambiaColumna
		DgrDocPendientes.ContextMenuStrip = Nothing
		With DgrDocPendientes.GridView1
			Try
				PstrCampo = e.FocusedColumn.FieldName
				Select Case PstrCampo
					Case "Documento"
						DgrDocPendientes.ContextMenuStrip = ContextMenuStrip1()
				End Select
			Catch ex As Exception
				Cl_FuncionesForms.MensajeError(ex.Message)
			End Try
		End With
	End Sub

	Private Sub VerDocumentoToolStripMenu_Click(sender As Object, e As EventArgs) Handles VerDocumentoToolStripMenu.Click
		Dim documento As Long
		Dim TipoTr As Byte
		Try
			'Valida que pestaña esta activa para saber que grid va a utilizar
			If Tab.TabPages(0).CanFocus = True Then
				With DgrDocPendientes.GridView1
					Transaccion = .GetRowCellValue(.FocusedRowHandle, "Transaccion")
					documento = .GetRowCellValue(.FocusedRowHandle, "Documento")
				End With
			End If
			If Tab.TabPages(1).CanFocus = True Then
				With DgrEnviados.GridView1
					Transaccion = .GetRowCellValue(.FocusedRowHandle, "Transaccion")
					documento = .GetRowCellValue(.FocusedRowHandle, "Documento")
				End With
			End If


			TipoTr = Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "intCausacion")
			CtrlVerDocumentos.MostrarDocumentosGrid(TipoTr, Transaccion, documento)
		Catch ex As Exception
			Cl_FuncionesForms.MensajeError(ex.Message)
		End Try

	End Sub

	Private Sub DgrEnviados_CambiaColumna(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrEnviados.CambiaColumna
		DgrEnviados.ContextMenuStrip = Nothing
		With DgrEnviados.GridView1
			Try
				PstrCampo = e.FocusedColumn.FieldName
				Select Case PstrCampo
					Case "Documento"
						DgrEnviados.ContextMenuStrip = ContextMenuStrip1()
				End Select
			Catch ex As Exception
				Cl_FuncionesForms.MensajeError(ex.Message)
			End Try
		End With
	End Sub

	Private Sub Buscar(ByVal sender As System.Object, ByVal e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs) Handles FormatoBtn.ButtonClick
		Dim Archivo As String
		Try
			With DgrEnviados.GridView1
				Archivo = .GetRowCellValue(.FocusedRowHandle, "RutaPDF")
			End With
		Catch ex As Exception
			Archivo = ""
		End Try
		Try
			Cl_FuncionesArchivos.AbrirArchivoNavegador(Archivo, 0)
		Catch ex As Exception

		End Try
	End Sub
	Private Sub Buscarxml(ByVal sender As System.Object, ByVal e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs) Handles FormatoBtnxml.ButtonClick
		Dim Archivo As String
		Try
			With DgrEnviados.GridView1
				Archivo = .GetRowCellValue(.FocusedRowHandle, "RutaXML")
			End With
		Catch ex As Exception
			Archivo = ""
		End Try
		Try
			Cl_FuncionesArchivos.AbrirArchivoNavegador(Archivo, 0)
		Catch ex As Exception

		End Try
	End Sub
	Private Sub BuscarAnexo(ByVal sender As System.Object, ByVal e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs) Handles FormatoBtnAne.ButtonClick
		Dim Archivo As String
		Try
			With DgrEnviados.GridView1
				Archivo = .GetRowCellValue(.FocusedRowHandle, "RutaAnexo")
			End With
		Catch ex As Exception
			Archivo = ""
		End Try
		Try
			Cl_FuncionesArchivos.AbrirArchivoNavegador(Archivo, 0)
		Catch ex As Exception

		End Try
	End Sub

	Private Sub BuscarAud(ByVal sender As System.Object, ByVal e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs) Handles FormatoBtnAud.ButtonClick
		Dim Archivo As String
		Try
			With DgrEnviados.GridView1
				Archivo = .GetRowCellValue(.FocusedRowHandle, "RutaAuditoria")
			End With
		Catch ex As Exception
			Archivo = ""
		End Try
		Try
			Cl_FuncionesArchivos.AbrirArchivoNavegador(Archivo, 0)
		Catch ex As Exception

		End Try
	End Sub


	Private Sub CmdConsulta_Click(sender As Object, e As EventArgs) Handles CmdConsulta.Click
		LeerDocEnviados(False)
	End Sub

	Private Sub ChkLog_CheckedChanged(sender As Object, e As EventArgs) Handles ChkLog.CheckedChanged
		CtrlForma.ValidaCrearLog()
	End Sub

	Private Sub BtnMarcaEnviado_Click(sender As Object, e As EventArgs) Handles BtnMarcaEnviado.Click
		Try
			Dim a As String
			a = "Esta seguro de actualizar el estado de los documentos?." & vbCrLf
			a += "Este proceso no se puede revertir " & vbCrLf
			If Cl_FuncionesForms.MensajeOkCancelar(a) = vbOK Then

				If cmd.ds.Tables("TB1").Rows.Count > 0 Then
					Dim DtDocSeleccionados As DataTable = New DataTable
					Try
						DtDocSeleccionados = cmd.ds.Tables("TB1").Select("Enviar = True").CopyToDataTable
					Catch ex As Exception
						Cl_FuncionesForms.MensajeInforma("No se ha Seleccioando ningun registro")
						Exit Sub
					End Try


					Ctrl_FacturaE.MarcarComoEnviadas(DtDocSeleccionados, TblTransaccion.TxtClave.Text)

					ChkSeleccionar.Text = "Desmarcar Todos"
					ChkSeleccionar.Checked = True
					LeerDocEnviados(False)
					LeerDocPendientes(True)
					Cl_FuncionesForms.MensajeSatisfactorio("Proceso Terminado")
				End If

			End If

		Catch ex As Exception
			Cl_FuncionesForms.MensajeError(ex.Message)
		End Try

	End Sub

	Private Sub ChkPendientes_CheckedChanged(sender As Object, e As EventArgs) Handles ChkPendientes.CheckedChanged
		Dim i As Integer = 0

		If BtnMarcarPendientes.Visible = False Then

			DgrEnviados.GridView1.Columns("Enviar").Visible = True
			BtnMarcarPendientes.Visible = True
			ChkDesmarcarEnviados.Visible = True

			For i = 0 To cmdEnviados.ds.Tables("TB1").Rows.Count - 1
				cmdEnviados.ds.Tables("TB1").Rows(i)("Enviar") = False
			Next
			DgrEnviados.GridView1.Columns("Enviar").OptionsColumn.ImmediateUpdateRowPosition = True
		Else
			DgrEnviados.GridView1.Columns("Enviar").Visible = False
			BtnMarcarPendientes.Visible = False
			ChkDesmarcarEnviados.Visible = False
		End If
	End Sub

	Private Sub ChkDemarcarEnviados_CheckedChanged(sender As Object, e As EventArgs) Handles ChkDesmarcarEnviados.CheckedChanged
		Dim i As Integer = 0
		If ChkDesmarcarEnviados.Checked = True Then
			ChkDesmarcarEnviados.Text = "Desmarcar Todos"
			For i = 0 To cmdEnviados.ds.Tables("TB1").Rows.Count - 1
				cmdEnviados.ds.Tables("TB1").Rows(i)("Enviar") = True
			Next
		Else
			ChkDesmarcarEnviados.Text = "Seleccionar Todos"
			For i = 0 To cmdEnviados.ds.Tables("TB1").Rows.Count - 1
				cmdEnviados.ds.Tables("TB1").Rows(i)("Enviar") = False
			Next
		End If
	End Sub

	Private Sub BtnMarcarPendientes_Click(sender As Object, e As EventArgs) Handles BtnMarcarPendientes.Click
		Try
			Dim StrMensaje As String

			StrMensaje = "Esta seguro de actualizar el estado de los documentos?." & vbCrLf

			If Cl_FuncionesForms.MensajeOkCancelar(StrMensaje) = vbOK Then

				If cmdEnviados.ds.Tables("TB1").Rows.Count > 0 Then
					Dim DtDocSeleccionados As DataTable = New DataTable
					Try
						DtDocSeleccionados = cmdEnviados.ds.Tables("TB1").Select("Enviar = True").CopyToDataTable
					Catch ex As Exception
						Cl_FuncionesForms.MensajeInforma("No se ha Seleccioando ningun registro")
						Exit Sub
					End Try


					Ctrl_FacturaE.MarcarComoPendientes(DtDocSeleccionados, TblTransaccion.TxtClave.Text)

					ChkPendientes.Checked = False
					LeerDocEnviados(True)
					LeerDocPendientes(False)
					Cl_FuncionesForms.MensajeSatisfactorio("Proceso Terminado")
				End If

			End If

		Catch ex As Exception
			Cl_FuncionesForms.MensajeError(ex.Message)
		End Try
	End Sub

	Private Sub DgrEnviados_Click(sender As Object, e As EventArgs) Handles DgrEnviados.Click
		If PstrCampo = "Enviar" Then
			If cmdEnviados.ds.Tables("TB1").Rows(DgrEnviados.GridView1.FocusedRowHandle)("Enviar") = False Then
				DgrEnviados.GridView1.SetRowCellValue(DgrEnviados.GridView1.FocusedRowHandle, "Enviar", True)
			Else
				DgrEnviados.GridView1.SetRowCellValue(DgrEnviados.GridView1.FocusedRowHandle, "Enviar", False)
			End If
		End If
	End Sub

	Private Sub DgrDocPendientes_Click(sender As Object, e As EventArgs) Handles DgrDocPendientes.Click
		If PstrCampo = "Enviar" Then
			If cmd.ds.Tables("TB1").Rows(DgrDocPendientes.GridView1.FocusedRowHandle)("Enviar") = False Then
				DgrDocPendientes.GridView1.SetRowCellValue(DgrDocPendientes.GridView1.FocusedRowHandle, "Enviar", True)
			Else
				DgrDocPendientes.GridView1.SetRowCellValue(DgrDocPendientes.GridView1.FocusedRowHandle, "Enviar", False)
			End If
		End If
	End Sub

	Private Sub Tab_SelectedPageChanged(sender As Object, e As DevExpress.XtraTab.TabPageChangedEventArgs) Handles Tab.SelectedPageChanged
		PstrCampo = "Enviar"
		Try
			If e.Page.Name = "TabConsulta" Then
				ChkPendientes.Checked = False
				ChkDesmarcarEnviados.Visible = False
				BtnMarcarPendientes.Visible = False
				DgrEnviados.GridView1.Columns("Enviar").Visible = False
			End If

			If e.Page.Name = "TabDescargaFacturas" Then
				RadioGroupMarca.EditValue = 0
				If HgiTextCantidad.Text = ""
				   HgiTextCantidad.Text = "1"
				End If
				
			End If
		Catch ex As Exception
		End Try
	End Sub

	Private Sub CmdConsultaDesc_Click(sender As Object, e As EventArgs) Handles CmdConsultaDesc.Click
		'Obtengo la ruta de Facturación Electronica y coloco Versión 2 porque es adquiriente
		Dim Tipodoc As String = ""
		Dim PDatFechaI As Date
		Dim PDatFechaF As Date
		Dim ProcesadoERP As Integer


		Try

			'SerialFE = Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE")
			'If SerialFE = "" Then
			'    Cl_FuncionesForms.MensajeCritico("La empresa no tiene configurada facturación electrónica")
			'    Exit Sub
			'End If
			'Cl_VariablesGlobales.StrUrlProvFacturaE = Cl_Funciones.ObtenerUrlPS(3, Ambiente)
			'LblRutaFE = String.Format("Ruta FE: {0}", Cl_VariablesGlobales.StrUrlProvFacturaE)
			If String.IsNullOrEmpty(Cl_VariablesGlobales.StrUrlProvFacturaE) Then
				Cl_FuncionesForms.MensajeCritico("La empresa no tiene configurada facturación electrónica")
				Exit Sub
			Else
				Dim frm As New FrmConsultaDocFE(Tipodoc, PDatFechaI, PDatFechaF, ProcesadoERP, LblRutaFE2.Text)
				frm.LblTitulo.Text = "Descargar Documento Facturador"
				Dim resp As DialogResult = frm.ShowDialog
				If resp = DialogResult.OK Then
					Tipodoc = frm.Tipo
					PDatFechaI = frm.PDatFechaI
					PDatFechaF = frm.PDatFechaF
					Dim Dias As Integer = Cl_FuncionesFecha.DiasEntreFechas(PDatFechaI, PDatFechaF, 1)
					If Dias > 31 Then
						Cl_FuncionesForms.MensajeInforma("Las fechas superan el mes permitido para consulta")
						Exit Sub
					End If
					'se valida si la fecha del documento pertenece al periodo
					If Cl_FuncionesBD.ValidaFechaPeriodo(Me, PDatFechaI, False) = False Then
						Cl_FuncionesForms.MensajeCritico("Las fechas de consulta no pertenecen al periodo")
						Exit Sub
					End If
					ProcesadoERP = frm.ProcesadoERP
					If Tipodoc <> Nothing Or Tipodoc <> "" Then
						'se inica barra de mensaje indicando que se esta consultando los documentos
						Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Consultando los documentos ... "
						Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)
						'se envia al proceso para que consulte los documentos que se realizaron como adquiriente en plataforma de FE
						Ctrl_FacturaE.ObtenerDocumentosFacturador(PDatFechaI, PDatFechaF, Tipodoc)
						LeerDocDescargados(True)
						'se consulta los documentos que ya se gestionaron.
						'GestionarDocumentos()
						'CboTipoDoc1.EditValue = Tipodoc
						'se para la barra de proceso y se muestra mensaje de  finalizado.
						Cl_Funciones.PararBarraProgreso()

					Else
						Cl_Funciones.PararBarraProgreso()
						Cl_FuncionesForms.MensajeCritico("Debe seleccionar el Tipo de Documento")


					End If
				End If


			End If
		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try
	End Sub

	Public Sub LeerDocDescargados(ByVal Foco As Boolean)
		Try
			
			DgrGestionDesc.DataSource = cmdDescarga.SelectSqlDataSet(CtrlForma.SqlTmpFacturaE(TblTransaccion.TxtClave.Text, 0), "TB1").Tables(0)
			cmdDescarga.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual

			With DgrGestionDesc.GridView1
				.Columns("Empresa").Visible = False
				.Columns("ProcesoCod").Visible = False
				.Columns("Proceso").Visible = False
				'.Columns("Transaccion").Visible = False
				.Columns("IdSeguridad").Visible = False
				.Columns("FacturaEGuid").Visible = False
				.Columns("ProcesoFinalizado").Visible = False
				.Columns("Mensaje").Visible = False
				.Columns("EstadoFacturaE").Visible = False
				.Columns("Transaccion").Visible = False
				.Columns("Estado").ColumnEdit = Cl_Funciones.GetHgiLookup("EstadofacturaE", 2)
				.Columns("AceptacionAdquiriente").ColumnEdit = Cl_Funciones.GetHgiLookup("AceptacionAdquiriente", 2)
				If (Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntManejaAnexos") = 0) Then
					.Columns("RutaAnexo").Visible = False
				Else
					.Columns("RutaAnexo").Visible = True
				End If

				If (Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntTipoDocumentoElectronico") <> 3) Then
					.Columns("Observación").Visible = False
				Else
					.Columns("Observación").Visible = True
				End If

			End With
			DgrGestionDesc.PonerFormatoColumna("RutaPDF", FormatoBtn)
			DgrGestionDesc.PonerFormatoColumna("RutaXML", FormatoBtnxml)
			DgrGestionDesc.PonerFormatoColumna("RutaAnexo", FormatoBtnAne)
			DgrGestionDesc.PonerFormatoColumna("RutaAuditoria", FormatoBtnAud)

			DgrGestionDesc.GridView1.Columns("Enviar").Width = 50
			'DgrGestionDesc.GridView1.Columns("NombreAdquiriente").Width = 200
			DgrGestionDesc.GridView1.Columns("Observación").Width = 200
			DgrGestionDesc.GridView1.Columns("Enviar").Visible = True
			'DgrEnviados.AltoAnchoGrid(550, 550, 10)

			'If ChkPendientes.Checked = True Then
			'	DgrEnviados.GridView1.Columns("Enviar").Visible = False
			'	BtnMarcarPendientes.Visible = False
			'	ChkDesmarcarEnviados.Visible = False
			'End If

			If Foco = True Then
				DgrGestionDesc.Focus()
			End If

		Catch ex As Exception
			Cl_FuncionesForms.MensajeError(ex.Message)
		End Try


	End Sub

	Private Sub ChkSeleccionarConsultados_CheckedChanged(sender As Object, e As EventArgs) Handles ChkSeleccionarConsultados.CheckedChanged
		Dim i As Integer = 0
		Dim Cant_registros = cmdDescarga.ds.Tables("TB1").Rows.Count
		If RadioGroupMarca.EditValue = 1
			Cant_registros = HgiTextCantidad.EditValue
		End If
		If ChkSeleccionarConsultados.Checked = True Then
			ChkSeleccionarConsultados.Text = "Desmarcar Todos"
			For i = 0 To Cant_registros - 1
				cmdDescarga.ds.Tables("TB1").Rows(i)("Enviar") = True
			Next
		Else
			ChkSeleccionarConsultados.Text = "Marcar Todos"
			For i = 0 To Cant_registros - 1
				cmdDescarga.ds.Tables("TB1").Rows(i)("Enviar") = False
			Next
		End If
	End Sub

	Private Sub DgrGestionDesc_Click(sender As Object, e As EventArgs) Handles DgrGestionDesc.Click
		If PstrCampo = "Enviar" Then
			If cmdDescarga.ds.Tables("TB1").Rows(DgrGestionDesc.GridView1.FocusedRowHandle)("Enviar") = False Then
				DgrGestionDesc.GridView1.SetRowCellValue(DgrGestionDesc.GridView1.FocusedRowHandle, "Enviar", True)
			Else
				DgrGestionDesc.GridView1.SetRowCellValue(DgrGestionDesc.GridView1.FocusedRowHandle, "Enviar", False)
			End If
		End If
	End Sub

	Private Sub CmdConvertirDoc_Click(sender As Object, e As EventArgs) Handles CmdConvertirDoc.Click
		Try
            
            If String.IsNullOrEmpty(Cl_VariablesGlobales.StrUrlProvFacturaE) Then
                Cl_FuncionesForms.MensajeCritico("La empresa no tiene configurada facturación electrónica")
                Exit Sub
            Else
                If TblTransaccion.TxtClave.Text <> "" Then
                    'se inica barra de mensaje indicando que se esta consultando los documentos
                    Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Creando Documentos ... "
                    Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)
                    Dim DtDocSeleccionados As DataTable = New DataTable
                    Try

                        DtDocSeleccionados = cmdDescarga.ds.Tables("TB1").Select("Enviar = True").CopyToDataTable
                    Catch ex As Exception
                        Cl_Funciones.PararBarraProgreso()
                        'se valida si el mensaje es cuando no se han seleccioando datos, sino muestra la excepcion
                        If ex.HResult = -2146233079 Then
                            Cl_FuncionesForms.MensajeInforma("No se selecionó ningun documento")
                        Else
                            Cl_FuncionesForms.MensajeCritico(ex.Message)
                        End If

                        Exit Sub
                    End Try

                    Ctrl_FacturaE.CrearDocumento(DtDocSeleccionados, TblTransaccion.TxtClave.Text, True)

					'se pasa la informacion a la tbl real
					StrSql = "Insert into TblFacturaE" & vbCrLf
					StrSql += "Select * from TMPTablaFacturaE" & vbCrLf
					Strsql += "WHERE IntEmpresa = '" & Cl_VariablesGlobales.EmpresaActual & "'" & vbCrLf
					Strsql += "AND IntEstadoFacturaE = 1" & vbCrLf

					Cl_Funciones.EjecutaInstruccion(StrSql, 1)

					'Se eliminar la Tbl temporal
					Cl_FuncionesBD.EliminaRegistrosFacturaETMP()
                    
					ChkSeleccionarConsultados.Text = "Marcar Todos"
					ChkSeleccionarConsultados.Checked = False
					LeerDocDescargados(False)
                    'se para la barra de proceso y se muestra mensaje de  finalizado.
                    Cl_Funciones.PararBarraProgreso()
                    Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
                Else
                    Cl_Funciones.PararBarraProgreso()
                    Cl_FuncionesForms.MensajeCritico("Debe seleccionar la transacción")
                    TblTransaccion.Focus()
                End If
            End If
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
	End Sub

	Private Sub RadioGroupMarca_SelectedIndexChanged(sender As Object, e As EventArgs) Handles RadioGroupMarca.SelectedIndexChanged
		If RadioGroupMarca.EditValue = 0
			HgiTextCantidad.Visible = False
			LblCant.Visible = False
		Else
			HgiTextCantidad.Visible = True
			LblCant.Visible = True
		End If
	End Sub
End Class