Imports FworkHgi
Imports System.Array
Imports System.IO
Imports LibreriaGlobalHGInet.ObjetosComunes.Licenciamiento
Imports Newtonsoft.Json
Imports System.Linq
Imports System.Threading
Imports ConexionDatosHGInet

'Imports LibreriaGlobalHGInet.Peticiones

Public Class FrmIntefazCloud
	Dim comando As New Cl_EjecutarSQL
	Dim LECTOR As BindingSource
	Dim Strsql As String

	Public ruta_servicios As String = String.Empty
    Public respuesta_licencia As RespuestaLicenciaHappgi = New RespuestaLicenciaHappgi()
    Public respuesta_autenticacion As AutenticacionRespuesta = New AutenticacionRespuesta()
	Private _interfaz As CtrlInterfazCloud = New CtrlInterfazCloud(Me)
	Public documentos As DataTable
	Public documentos_pagos As DataTable
	Public documentos_causa As DataTable
	Public detalles As DataTable
	Public pagos As DataTable
	Public DataSetDocumentos As New DataSet()
	Public DataSetDocPagos As New DataSet()
	Public DataSetDocCausa As New DataSet()
	Public TablaEncabezado = New DataTable()
	Public DtDocSeleccionados = New DataTable()
	Public DtDocPagoSeleccionados = New DataTable()
	Public DtDocCauSeleccionados = New DataTable()

	Dim cmd As New Cl_EjecutarSQL
	Dim BolDetalle As String
	Dim StrComprobanteAnt As String
	Dim IntDocumentoAnt As Long


	Dim StrComprobante As String
	Dim IntDocumento As Long
	'Dim IntAno As Integer
	'Dim IntPeriodo As Integer
	Dim DatFecha As Date



	Dim strCuentaNIIF As String
	Dim strCuentaPCGA As String
	Dim strDocRef As String
	Dim strTercero As String
	Dim strTercero2 As String
	Dim strSucursal As String
	Dim strCCosto As String
	Dim strSubCCosto As String
	Dim StrDetalle As String
	Dim intDebito As Double
	Dim intCredito As Double
	Dim intNaturaleza As Byte
	Dim intValor As Double
	Dim IntBase As Double
	Dim IntBase2 As Double
	Dim intOrigen As Byte
	Dim strActivoFijo As String


	Dim PosFecha As Byte = 0
	Dim PosComprobante As Byte = 0
	Dim PosDocumento As Byte = 0
	Dim PosCuentaNIIF As Byte = 0
	Dim PosCuentaPCGA As Byte = 0
	Dim PosDocRef As Byte = 0
	Dim PosTercero As Byte = 0
	Dim PosTercero2 As Byte = 0
	Dim PosSucursal As Byte = 0
	Dim PosCCosto As Byte = 0
	Dim PosSubCCosto As Byte = 0
	Dim PosDetalle As Byte = 0
	Dim PosDebito As Byte = 0
	Dim PosCredito As Byte = 0
	Dim PosValor As Byte = 0
	Dim PosNaturaleza As Byte = 0
	Dim PosBase As Byte = 0
	Dim PosBase2 As Byte = 0
	Dim PosActivo As Byte = 0
	Dim Campo As String = ""
	Dim BolImporto As Boolean
	Public MaestrosDT As New DataTable 'Tabla para cargar los maestros en la grid de actualizacion
	Dim lista_de_maestros As String
	Public actualizar_existentes As Boolean = False
	Public incluir_existentes As Boolean = False
	Friend WithEvents FormatoBtn As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit



	Private Sub Frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

		Dim Boton1 As New DevExpress.XtraEditors.Controls.EditorButton
		FormatoBtn = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
		FormatoBtn.Buttons.Add(Boton1)
		FormatoBtn.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		FormatoBtn.Buttons.Item(0).Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.OK
		FormatoBtn.Buttons.Item(0).ToolTip = "Visualizar Archivo"
		FormatoBtn.Buttons.Item(0).Visible = True

		DatFechaI.EditValue = Cl_VariablesGlobales.FechaInicial
		DatFechaF.EditValue = Cl_VariablesGlobales.FechaFinal
		HgiFechaI.EditValue = Cl_VariablesGlobales.FechaInicial
		HgiFechaF.EditValue = Cl_VariablesGlobales.FechaFinal
		HgiFechaIni.EditValue = Cl_VariablesGlobales.FechaInicial
		HgiFechaFin.EditValue = Cl_VariablesGlobales.FechaFinal
		HgiFechaActualizacion.EditValue = Cl_VariablesGlobales.FechaFinal

		Try

			' Valida la licencia del aplicativo en el registro original de HGI por servicio REST.
			_interfaz.cargarGridMaestros(False)
			_interfaz.ValidacionLicencia()
            LblRutaServicios.Text = String.Format("Ruta Servicios: {0}", respuesta_licencia.IP)
        Catch ex As Exception
			LblRutaServicios.Text = "Ruta Servicios: "
			BtnAutenticar.Enabled = False
			Cl_Funciones.DesplegarError(ex)
		End Try



		Cl_FuncionesForms.CentrarForma(Me)
	End Sub

	Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		Me.Close()
	End Sub

	Private Sub HgiLabel1_Click(sender As Object, e As EventArgs)

	End Sub

	Private Sub CmdExportar_Click(sender As Object, e As EventArgs)

	End Sub

	Private Sub RgrTipo_SelectedIndexChanged(sender As Object, e As EventArgs)

	End Sub

	Private Sub BtnAutenticar_Click(sender As Object, e As EventArgs) Handles BtnAutenticar.Click
		If txtUsuario.Text = "" Then
			Cl_FuncionesForms.MensajeCritico("El Usuario es obligatorio")
			txtUsuario.Focus()
		ElseIf txtClave.Text = "" Then
			Cl_FuncionesForms.MensajeCritico("La Clave es obligatorio")
			txtUsuario.Focus()
		ElseIf String.IsNullOrEmpty(LblRutaServicios.Text) Then
			Cl_FuncionesForms.MensajeCritico("Ruta de Servicios incorrecta")
			txtUsuario.Focus()
		Else

			Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Obteniendo información ... "
			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

			Try

				_interfaz.Autenticar()
				LblResultado.Visible = True
				LblResultado.Text = "Autenticación correcta"
				TabInterfaz.Visible = True
                BtnAutenticar.Enabled = False
                LblResultado.BackColor = Color.Green
                LblResultado.ForeColor = Color.White
                _lblLabels_0.Visible = False
                txtUsuario.Visible = False
                _lblLabels_1.Visible = False
                txtClave.Visible = False
                BtnAutenticar.Visible = False
                SimpleButton1.Visible = False

                LblUsuario.Visible = True
                LblUsuario.Text = "USUARIO: " & txtUsuario.Text
                LblUsuario.Location = New Point(400, 18)
                LblUsuario.ForeColor = Color.White

                Cl_Funciones.PararBarraProgreso()

			Catch ex As Exception
				LblResultado.Visible = True
                LblResultado.Text = "Autenticación incorrecta"
                LblResultado.BackColor = Color.Red
                LblResultado.ForeColor = Color.White
                Cl_Funciones.PararBarraProgreso()
				Cl_Funciones.DesplegarError(ex)
			End Try

		End If
	End Sub

	Private Sub txtUsuario_KeyPress(ByVal eventSender As System.Object, ByVal eventArgs As KeyPressEventArgs) Handles txtUsuario.KeyPress
		Dim KeyAscii As Integer = Asc(eventArgs.KeyChar)
		If KeyAscii = 13 Then
			txtClave.Focus()
		End If
		eventArgs.KeyChar = Chr(KeyAscii)
		If KeyAscii = 0 Then
			eventArgs.Handled = True
		End If
	End Sub

    Private Sub txtClave_KeyPress(sender As Object, e As KeyPressEventArgs)
        Dim KeyAscii As Integer = Asc(e.KeyChar)
        If KeyAscii = 13 Then
            Me.BtnAutenticar.Focus()
            'Me.Autenticar()
        End If
        e.KeyChar = Chr(KeyAscii)
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub

    Private Sub TblTransaccion_Enter(sender As Object, e As EventArgs) Handles TblTransaccion.Enter

	End Sub

	Private Sub CmdConsulta_Click(sender As Object, e As EventArgs) Handles CmdConsulta.Click
		Try
			Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Iniciando Proceso ... "
			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

			If BtnAutenticar.Enabled = True Then
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeError("Autenticar de nuevo y consultar de nuevo los documentos")
				Exit Sub
			End If

			'Valida que documentos no se han actualizado en el cliente para hacer el proceso antes de descargar informacion
			Try
				ValidarDocumentosSincronizados()
			Catch ex As Exception
				If Cl_FuncionesForms.MensajeInterrogacion("No fue posible actualizar documentos ya contabilizados en el cliente. Desea Continuar?", False) = DialogResult.No Then
					Exit Sub
					End
				End If
			End Try

			Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Obteniendo información ... "
			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

			Dim respuesta As Object = _interfaz.ObtenerDocumentos(TblTransaccion.TxtClave.Text, DatFechaI.Text, DatFechaF.Text, TxtDocumento.Text, incluir_existentes, 0)

			If IsDBNull(respuesta) Or respuesta.Equals("") Then
				BtnAutenticar.Enabled = True
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeError("Se Presentó inconsistencia obteniendo la Información, Autenticar de nuevo y consultar de nuevo los documentos")
				Exit Sub
				End
			End If

			Dim datos As String = JsonConvert.SerializeObject(respuesta)
			If Not IsNothing(documentos) Then

				Try
					If (documentos.Rows.Count > 0) Then
						DataSetDocumentos.Relations.Clear()
						DataSetDocumentos.Reset()
						DataSetDocumentos.Tables.Clear()
						documentos.Clear()
					End If
				Catch ex As Exception

				End Try

				Try
					detalles.Clear()
				Catch ex As Exception

				End Try

				Try
					pagos.Clear()
				Catch ex As Exception

				End Try

			End If


            Try
                documentos = JsonConvert.DeserializeObject(Of DataTable)(datos)
            Catch ex As Exception
                'Si hay un pago que no tiene movimiento bancario ó un documento que no tiene pago, se llena uno en blanco	
                If datos.Contains("""pagos"":[]") Then
                    datos = datos.Replace("""pagos"":[]", """pagos"":[{""$type"":""<>f__AnonymousType13`14[[System.Int16, mscorlib],[System.String, mscorlib],[System.Int32, mscorlib],[System.Int32, mscorlib],[System.String, mscorlib],[System.Int16, mscorlib],[System.String, mscorlib],[System.String, mscorlib],[System.String, mscorlib],[System.String, mscorlib],[System.Int32, mscorlib],[System.Decimal, mscorlib],[System.Decimal, mscorlib],[System.Guid, mscorlib]], HGIWebApi"",""IntEmpresa"":0,""IntTipoRecibo"":"""",""IntRecibo"":0,""IntRegistro"":0,""StrDocumento"":"""",""IntForPago"":0,""desc_ForPago"":"""",""StrBanco"":"""",""CuentaPCGA"":"""",""CuentaNIIF"":"""",""IntNaturaleza"":0,""IntValor"":0,""IntSaldo"":0,""IdSeguridad"":""00000000-0000-0000-0000-000000000000""}]")
                End If

                documentos = JsonConvert.DeserializeObject(Of DataTable)(datos)

            End Try

            If IsNothing(documentos) Or IsDBNull(documentos) Or documentos.Rows.Count = 0 Then
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeError("No se obtuvo Información con los filtros seleccionados")
				Exit Sub
				End
			End If

			_interfaz.cargarGridDocumentos(False, 0)

		Catch ex As Exception
			Dim mensaje_error As String = String.Format("Error Consultando Documentos en {0}", LblRutaServicios.Text)

			If ex.InnerException IsNot Nothing Then
				mensaje_error = String.Format("{0}. {1}", mensaje_error, ex.InnerException.Message)
				Cl_FuncionesForms.MensajeError(mensaje_error)
			End If
			Cl_Funciones.PararBarraProgreso()
			Cl_FuncionesForms.MensajeError(String.Format("Inconsistencias en los Documentos consultados. - {0}", ex.Message))

		End Try

		Cl_Funciones.PararBarraProgreso()

	End Sub

	Private Sub ChkTranAct_CheckedChanged(sender As Object, e As EventArgs)
		If (TblTransaccion.Enabled = False) Then
			TblTransaccion.Enabled = True
		Else
			TblTransaccion.Enabled = False
		End If

	End Sub


	Private Sub CmdActualizar_Click(sender As Object, e As EventArgs) Handles CmdActualizar.Click
		Dim Maestros As String = ""

		For i = 0 To MaestrosDT.Rows.Count - 1
			If MaestrosDT.Rows(i)("Actualizar") = True Then
				Maestros += String.Format("{0},", MaestrosDT.Rows(i)("Tabla"))
			End If
		Next

		If String.IsNullOrEmpty(Maestros) Then
			Cl_FuncionesForms.MensajeAdvertencia("Seleccione el maestro a actualizar")
		Else

			Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Actualizando Maestros ... "
			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

			_interfaz.ActualizarMaestros(Maestros, HgiFechaActualizacion.Text)

			Cl_Funciones.PararBarraProgreso()
		End If

	End Sub

	Private Sub ChkSeleccionar_CheckedChanged(sender As Object, e As EventArgs) Handles ChkSeleccionar.CheckedChanged
		Dim i As Integer = 0
		If ChkSeleccionar.Checked = True Then
			ChkSeleccionar.Text = "Desmarcar Todos"
			_interfaz.cargarGridMaestros(True)
		Else
			ChkSeleccionar.Text = "Marcar Todos"
			_interfaz.cargarGridMaestros(False)
		End If
	End Sub

	Private Sub HgiChkActualizarExistentes_CheckedChanged(sender As Object, e As EventArgs) Handles HgiChkActualizarExistentes.CheckedChanged

		If HgiChkActualizarExistentes.Checked = True Then
			actualizar_existentes = True
		Else
			actualizar_existentes = False
		End If
	End Sub

	Private Sub CmdProcesar_Click(sender As Object, e As EventArgs) Handles CmdProcesar.Click

		Dim mostrar_mensaje As Boolean = False
		'Dim DtDocSeleccionados As DataTable = New DataTable
		DtDocSeleccionados = New DataTable()
		Try
			Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Generando Proceso de Contabilización ... "
			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

			'Obtengo los documentos selccionados para contabilizar
			Try
				DtDocSeleccionados = documentos.Clone()
				DtDocSeleccionados.Columns.Add("Contabilizado")
				DtDocSeleccionados.Columns.Add("Resultado")
				'Try
				'	For i As Integer = 0 To TablaEncabezado.Columns.Count - 1
				'		DtDocSeleccionados.Columns.Add(TablaEncabezado.Columns(i).ColumnName)
				'	Next
				'Catch ex As Exception
				'End Try

				Dim j As Integer = 0
				For i As Integer = 0 To TablaEncabezado.Rows.Count - 1
					If TablaEncabezado.Rows(i)("Contabilizar") = True Then
						DtDocSeleccionados.Rows.Add(documentos.Rows(i).ItemArray)
						DtDocSeleccionados.Rows(j)("Contabilizado") = 0
						DtDocSeleccionados.Rows(j)("Resultado") = String.Empty
						j += 1
					End If
				Next

			Catch ex As Exception
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeError("Se genero inconsistencias iniciando proceso de contabilización")
				Exit Sub
			End Try

			If DtDocSeleccionados.Rows.Count = 0 Then
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeError("No seleccionó datos para contabilizar")
				Exit Sub
			End If

			Cl_FuncionesBD.EliminaTablasInterfazTMP()

			Cl_FuncionesBD.CrearTablasInterfazTMP(0)

			'Lleno tablas temporales con la informacion obtenida
			Try
				_interfaz.ActualizarTablasTmp(0)
			Catch ex As Exception
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeError("Se genero inconsistencias creando Tablas para la contabilización")
				Exit Sub
			End Try


			Dim lista_de_documentos As New List(Of Guid) 'Se crea lista de guid para el envio de lista de documentos al servicio de actualización de contabilidad(intgestion =2)

			Try

				Cl_Contabilizacion.ProcesoHappgi_local(DtDocSeleccionados, 0)


				'Actualiza la respuesta el datatable principal
				Dim j As Integer = 0
				For i As Integer = 0 To TablaEncabezado.Rows.Count - 1
					If TablaEncabezado.Rows(i)("Contabilizar") = True Then
						TablaEncabezado.Rows(i)("Contabilizado") = DtDocSeleccionados.Rows(j)("Contabilizado")
						TablaEncabezado.Rows(i)("Resultado") = DtDocSeleccionados.Rows(j)("Resultado")
						If TablaEncabezado.Rows(i)("Contabilizado") = 1 Then
							TablaEncabezado.Rows(i)("Contabilizar") = False
							Try

								lista_de_documentos.Add(Guid.Parse(TablaEncabezado.Rows(i)("IdSeguridad"))) 'Proceso de actualización
							Catch ex As Exception
								Dim datos = ""
							End Try
						End If
						j += 1
					End If
				Next

			Catch ex As Exception
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeError("Inconsistencias generando el proceso de contabilización")
				Exit Sub
			End Try

			Dim Strsql As String
			'Se actualiza la tabla tblcondocumentos con la temportal de TMPInterfazTblDocumentos el Idseguridad
			Strsql = "Update TblConDocumentos" & vbCrLf
			Strsql += "Set IdSeguridad = t2.IdSeguridad" & vbCrLf
			Strsql += "FROM TblConDocumentos t1" & vbCrLf
			Strsql += "INNER JOIN TMPInterfazTblDocumentos t2 ON t1.StrComprobante = t2.IntTransaccion And t1.IntDocumento = t2.IntDocumento And t1.IntEmpresa = t2.Intempresa" & vbCrLf
			Strsql += "Where t1.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And t1.StrComprobante = t2.IntTransaccion" & vbCrLf
			Strsql += "And t1.IntDocumento = t2.IntDocumento" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 0)

			Cl_FuncionesBD.EliminaTablasInterfazTMP()

			'Envia la lista de guid de documentos para actualizar en los servicios del cliente (HAPPGI)
			If lista_de_documentos.Count > 0 Then
				ActalualizarDocumentosContables(lista_de_documentos)
			End If


		Catch ex As Exception
			Cl_FuncionesBD.EliminaTablasInterfazTMP()
		End Try

		Cl_Funciones.PararBarraProgreso()

	End Sub

	''' <summary>
	''' envia la lista documentos al servicio de actualización contable de Happgi
	''' </summary>
	''' <param name="lista_de_documentos">Lista de Guid</param>
	Public Sub ActalualizarDocumentosContables(lista_de_documentos As List(Of Guid))
		Try
			''Proceso de actualización en los servicios del cliente.
			Dim TrdActualizaDocumentoContabilizado = New Thread(DirectCast(Sub() _interfaz.ActualizarDocumentosContabilizados(lista_de_documentos), ThreadStart))
			TrdActualizaDocumentoContabilizado.CurrentCulture = Application.CurrentCulture.Clone
			TrdActualizaDocumentoContabilizado.IsBackground = True
			TrdActualizaDocumentoContabilizado.Start()
		Catch ex As Exception
		End Try
	End Sub





	Private Sub ChkSeleccionarDoc_CheckedChanged(sender As Object, e As EventArgs) Handles ChkSeleccionarDoc.CheckedChanged
		Dim i As Integer = 0
		If ChkSeleccionarDoc.Checked = True Then
			ChkSeleccionarDoc.Text = "Desmarcar Todos"
			For i = 0 To TablaEncabezado.Rows.Count - 1
				TablaEncabezado.Rows(i)("Contabilizar") = True
			Next
		Else
			ChkSeleccionarDoc.Text = "Marcar Todos"
			For i = 0 To TablaEncabezado.Rows.Count - 1
				TablaEncabezado.Rows(i)("Contabilizar") = False
			Next
		End If

	End Sub

	Private Sub ChkIncluirExistentes_CheckedChanged(sender As Object, e As EventArgs) Handles ChkIncluirExistentes.CheckedChanged
		If ChkIncluirExistentes.Checked = True Then
			incluir_existentes = True
		Else
			incluir_existentes = False
		End If
	End Sub


	''' <summary>
	''' Valida si hay documentos sin sincronizar a Happgi
	''' </summary>
	Public Sub ValidarDocumentosSincronizados()
		Try


			Dim cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
			Dim lista_de_documentos As New List(Of Guid)

			Dim Strsql As String

			'Se obtiene si ya hay algun registro que ya este sincronizado
			Strsql = "Select *" & vbCrLf
			Strsql += "FROM TblConDocumentos" & vbCrLf
			Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And IntGestion = 2" & vbCrLf

			Dim registro As DataTable = cmd.SelectSqlDataSet(Strsql, "TB0").Tables("TB0")

			'Si no se encuentra niguno gestion se actualiza todo, esto se hace solo la primera vez
			If registro.Rows.Count = 0 Then
				Strsql = "Update TblConDocumentos" & vbCrLf
				Strsql += "Set IntGestion = 2" & vbCrLf
				Cl_Funciones.EjecutaInstruccion(Strsql, 0)

			End If

			'Se obtiene las transacciones que tienen asociado un comprobante para validar documentos sin sincronizar
			Strsql = "Select StrComprobante" & vbCrLf
			Strsql += "FROM TblTransacciones t1" & vbCrLf
			Strsql += "INNER JOIN TblComprobantes t2 ON t1.StrComprobante = t2.StrIdComprobante" & vbCrLf
			Strsql += "Where t1.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And t1.StrComprobante = t2.StrIdComprobante" & vbCrLf
			Strsql += "And t1.StrComprobante <> '0'" & vbCrLf

			Dim comprobantes As DataTable = New DataTable()

			If TblTransaccion.TxtClave.Text = "*"
				comprobantes = cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
			Else
				comprobantes = Cl_FuncionesBD.GetTabla("TblTransacciones", TblTransaccion.TxtClave.Text)
			End If



			For Each row As DataRow In comprobantes.Rows

				Strsql = "Select IdSeguridad" & vbCrLf
				Strsql += "FROM TblConDocumentos" & vbCrLf
				Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				Strsql += "And StrComprobante = '" & row("StrComprobante") & "'" & vbCrLf
				Strsql += "And IntGestion = 0" & vbCrLf

				cmd = New Cl_EjecutarSQL(1)
				Dim doc As DataTable = cmd.SelectSqlDataSet(Strsql, "TB2").Tables("TB2")

				If doc.Rows.Count > 0 Then

					For i = 0 To doc.Rows.Count - 1
						lista_de_documentos.Add(doc.Rows(i)("IdSeguridad")) 'Proceso de actualización
					Next

				End If

			Next


			If lista_de_documentos.Count > 0
				Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Actualizando documentos ya contabilizados en el cliente... "
				Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)
				'Envia la lista de guid de documentos para actualizar en los servicios del cliente (HAPPGI)
				ActalualizarDocumentosContables(lista_de_documentos)
			End If

		Catch ex As Exception
			Dim exc As String = ex.Message
			Throw ex
		End Try
	End Sub

	Private Sub Buscar(ByVal sender As System.Object, ByVal e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs) Handles FormatoBtn.ButtonClick
		Dim Archivo As String
		Try
			With DgrDocInterfaz.GridView1
				Archivo = .GetRowCellValue(.FocusedRowHandle, "Pdf")
			End With
		Catch ex As Exception
			Archivo = ""
		End Try
		Try
			Cl_FuncionesArchivos.AbrirArchivoNavegador(Archivo, 0)
		Catch ex As Exception

		End Try
	End Sub

	Private Sub CmdConsultaPagos_Click(sender As Object, e As EventArgs) Handles CmdConsultaPagos.Click
		Try
			Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Iniciando Proceso ... "
			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

			If BtnAutenticar.Enabled = True Then
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeError("Autenticar de nuevo y consultar de nuevo los documentos")
				Exit Sub
			End If

			'Valida que documentos no se han actualizado en el cliente para hacer el proceso antes de descargar informacion
			'Try
			'	ValidarDocumentosSincronizados()
			'Catch ex As Exception
			'	If Cl_FuncionesForms.MensajeInterrogacion("No fue posible actualizar documentos ya contabilizados en el cliente. Desea Continuar?", False) = DialogResult.No Then
			'		Exit Sub
			'		End
			'	End If
			'End Try

			Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Obteniendo información ... "
			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

			Dim respuesta As Object = _interfaz.ObtenerDocumentos(TblTransaccionPago.TxtClave.Text, HgiFechaI.Text, HgiFechaF.Text, TxtDocumentoPago.Text, incluir_existentes, 1)

			If IsDBNull(respuesta) Or respuesta.Equals("") Then
				BtnAutenticar.Enabled = True
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeError("Se Presentó inconsistencia obteniendo la Información, Autenticar de nuevo y consultar de nuevo los documentos")
				Exit Sub
				End
			End If

			Dim datos As String = JsonConvert.SerializeObject(respuesta)
			If Not IsNothing(documentos_pagos) Then

				Try
					If (documentos_pagos.Rows.Count > 0) Then
						DataSetDocPagos.Relations.Clear()
						DataSetDocPagos.Reset()
						DataSetDocPagos.Tables.Clear()
						documentos_pagos.Clear()
					End If
				Catch ex As Exception

				End Try

				Try
					detalles.Clear()
				Catch ex As Exception

				End Try

				Try
					pagos.Clear()
				Catch ex As Exception

				End Try

			End If
			Try
				documentos_pagos = JsonConvert.DeserializeObject(Of DataTable)(datos)
			Catch ex As Exception
				'Si hay un pago que no tiene movimiento bancario ó un documento que no tiene pago, se llena uno en blanco	
				If datos.Contains("""pagos"":[]")
					datos = datos.Replace("""pagos"":[]", """pagos"":[{""$type"":""<>f__AnonymousType13`14[[System.Int16, mscorlib],[System.String, mscorlib],[System.Int32, mscorlib],[System.Int32, mscorlib],[System.String, mscorlib],[System.Int16, mscorlib],[System.String, mscorlib],[System.String, mscorlib],[System.String, mscorlib],[System.String, mscorlib],[System.Int32, mscorlib],[System.Decimal, mscorlib],[System.Decimal, mscorlib],[System.Guid, mscorlib]], HGIWebApi"",""IntEmpresa"":0,""IntTipoRecibo"":"""",""IntRecibo"":0,""IntRegistro"":0,""StrDocumento"":"""",""IntForPago"":0,""desc_ForPago"":"""",""StrBanco"":"""",""CuentaPCGA"":"""",""CuentaNIIF"":"""",""IntNaturaleza"":0,""IntValor"":0,""IntSaldo"":0,""IdSeguridad"":""00000000-0000-0000-0000-000000000000""}]")
				End If

				documentos_pagos = JsonConvert.DeserializeObject(Of DataTable)(datos)

			End Try
			

			If IsNothing(documentos_pagos) Or IsDBNull(documentos_pagos) Or documentos_pagos.Rows.Count = 0 Then
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeError("No se obtuvo Información con los filtros seleccionados")
				Exit Sub
				End
			End If

			_interfaz.cargarGridDocumentos(False, 1)

		Catch ex As Exception
			Dim mensaje_error As String = String.Format("Error Consultando Documentos en {0}", LblRutaServicios.Text)

			If ex.InnerException IsNot Nothing Then
				mensaje_error = String.Format("{0}. {1}", mensaje_error, ex.InnerException.Message)
				Cl_FuncionesForms.MensajeError(mensaje_error)
			End If
			Cl_Funciones.PararBarraProgreso()
			Cl_FuncionesForms.MensajeError(String.Format("Inconsistencias en los Documentos consultados. - {0}", ex.Message))

		End Try

		Cl_Funciones.PararBarraProgreso()
	End Sub

	Private Sub ChkSeleccionarDocPago_CheckedChanged(sender As Object, e As EventArgs) Handles ChkSeleccionarDocPago.CheckedChanged
		Dim i As Integer = 0
		If ChkSeleccionarDocPago.Checked = True Then
			ChkSeleccionarDocPago.Text = "Desmarcar Todos"
			For i = 0 To TablaEncabezado.Rows.Count - 1
				TablaEncabezado.Rows(i)("Contabilizar") = True
			Next
		Else
			ChkSeleccionarDocPago.Text = "Marcar Todos"
			For i = 0 To TablaEncabezado.Rows.Count - 1
				TablaEncabezado.Rows(i)("Contabilizar") = False
			Next
		End If
	End Sub

	Private Sub CmdProcesarPagos_Click(sender As Object, e As EventArgs) Handles CmdProcesarPagos.Click

		Dim mostrar_mensaje As Boolean = False
		'Dim DtDocPagoSeleccionados As DataTable = New DataTable
		DtDocPagoSeleccionados = New DataTable()
		Try
			Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Generando Proceso de Contabilización ... "
			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

			'Obtengo los documentos selccionados para contabilizar
			Try
				DtDocPagoSeleccionados = documentos_pagos.Clone()
				DtDocPagoSeleccionados.Columns.Add("Contabilizado")
				DtDocPagoSeleccionados.Columns.Add("Resultado")
				'Try
				'	For i As Integer = 0 To TablaEncabezado.Columns.Count - 1
				'		DtDocSeleccionados.Columns.Add(TablaEncabezado.Columns(i).ColumnName)
				'	Next
				'Catch ex As Exception
				'End Try

				Dim j As Integer = 0
				For i As Integer = 0 To TablaEncabezado.Rows.Count - 1
					If TablaEncabezado.Rows(i)("Contabilizar") = True Then
						DtDocPagoSeleccionados.Rows.Add(documentos_pagos.Rows(i).ItemArray)
						DtDocPagoSeleccionados.Rows(j)("Contabilizado") = 0
						DtDocPagoSeleccionados.Rows(j)("Resultado") = String.Empty
						j += 1
					End If
				Next

			Catch ex As Exception
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeError("Se genero inconsistencias iniciando proceso de contabilización")
				Exit Sub
			End Try

			If DtDocPagoSeleccionados.Rows.Count = 0 Then
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeError("No seleccionó datos para contabilizar")
				Exit Sub
			End If

			Cl_FuncionesBD.EliminaTablasInterfazTMP()

			Cl_FuncionesBD.CrearTablasInterfazTMP(1)

			'Lleno tablas temporales con la informacion obtenida
			Try
				_interfaz.ActualizarTablasTmp(1)
			Catch ex As Exception
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeError("Se genero inconsistencias creando Tablas para la contabilización")
				Exit Sub
			End Try


			Dim lista_de_documentos As New List(Of Guid) 'Se crea lista de guid para el envio de lista de documentos al servicio de actualización de contabilidad(intgestion =2)

			Try

				Cl_Contabilizacion.ProcesoHappgi_local(DtDocPagoSeleccionados, 1)


				'Actualiza la respuesta el datatable principal
				Dim j As Integer = 0
				For i As Integer = 0 To TablaEncabezado.Rows.Count - 1
					If TablaEncabezado.Rows(i)("Contabilizar") = True Then
						TablaEncabezado.Rows(i)("Contabilizado") = DtDocPagoSeleccionados.Rows(j)("Contabilizado")
						TablaEncabezado.Rows(i)("Resultado") = DtDocPagoSeleccionados.Rows(j)("Resultado")
						If TablaEncabezado.Rows(i)("Contabilizado") = 1 Then
							TablaEncabezado.Rows(i)("Contabilizar") = False
							Try

								lista_de_documentos.Add(Guid.Parse(TablaEncabezado.Rows(i)("IdSeguridad"))) 'Proceso de actualización
							Catch ex As Exception
								Dim datos = ""
							End Try
						End If
						j += 1
					End If
				Next

			Catch ex As Exception
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeError("Inconsistencias generando el proceso de contabilización")
				Exit Sub
			End Try

			Dim Strsql As String
			'Se actualiza la tabla tblcondocumentos con la temportal de TMPInterfazTblDocumentos el Idseguridad
			Strsql = "Update TblConDocumentos" & vbCrLf
			Strsql += "Set IdSeguridad = t2.IdSeguridad" & vbCrLf
			Strsql += "FROM TblConDocumentos t1" & vbCrLf
			Strsql += "INNER JOIN TMPInterfazTblDocumentos t2 ON t1.StrComprobante = t2.IntTransaccion And t1.IntDocumento = t2.IntDocumento And t1.IntEmpresa = t2.Intempresa" & vbCrLf
			Strsql += "Where t1.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And t1.StrComprobante = t2.IntTransaccion" & vbCrLf
			Strsql += "And t1.IntDocumento = t2.IntDocumento" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 0)

			Cl_FuncionesBD.EliminaTablasInterfazTMP()

			'Envia la lista de guid de documentos para actualizar en los servicios del cliente (HAPPGI)
			'If lista_de_documentos.Count > 0 Then
			'	ActalualizarDocumentosContables(lista_de_documentos)
			'End If


		Catch ex As Exception
			Cl_FuncionesBD.EliminaTablasInterfazTMP()
		End Try

		Cl_Funciones.PararBarraProgreso()

	End Sub

	Private Sub CmdSincronizarPlanes_Click(sender As Object, e As EventArgs) Handles CmdSincronizarPlanes.Click

		Dim PCGA As List(Of TblPlanContablePCGA) = New List(Of TblPlanContablePCGA)
		Dim NIIF As List(Of TblPlanContableNIIF) = New List(Of TblPlanContableNIIF)

		Dim DataPCGA As DataTable = Cl_FuncionesBD.GetTabla("TblPlanContable", "1")
		Dim DataNIIF As DataTable = Cl_FuncionesBD.GetTabla("TblPlanContable", "2")

		PCGA = DataPCGA.DataTableToList(Of TblPlanContablePCGA)()
		NIIF = DataNIIF.DataTableToList(Of TblPlanContableNIIF)()


		Try
			'_interfaz.EnviarPlanContables(PCGA,NIIF)

			Dim TrdCreaPlanContable = New Thread(Sub() _interfaz.EnviarPlanContables(PCGA, NIIF))
			TrdCreaPlanContable.CurrentCulture = Application.CurrentCulture.Clone
			TrdCreaPlanContable.IsBackground = True
			TrdCreaPlanContable.Start()

			Cl_FuncionesForms.MensajeAdvertencia("Se ha iniciado la creación del plan contable (NIIF y PCGA ); este proceso tardará unos minutos. Por favor pasado un tiempo validar en el aplicativo del cliente los registros creados.")


		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
			Cl_FuncionesForms.MensajeError("Se genero inconsistencias creando Plan Contable en el cliente")
			Exit Sub
		End Try
		


	End Sub

	Private Sub CmdConsultaCausaciones_Click(sender As Object, e As EventArgs) Handles CmdConsultaCausaciones.Click
		
		Try
			Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Iniciando Proceso ... "
			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

			If BtnAutenticar.Enabled = True Then
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeError("Autenticar de nuevo y consultar de nuevo los documentos")
				Exit Sub
			End If

			'Valida que documentos no se han actualizado en el cliente para hacer el proceso antes de descargar informacion
			Try
				ValidarDocumentosSincronizados()
			Catch ex As Exception
				If Cl_FuncionesForms.MensajeInterrogacion("No fue posible actualizar documentos ya contabilizados en el cliente. Desea Continuar?", False) = DialogResult.No Then
					Exit Sub
					End
				End If
			End Try

			Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Obteniendo información ... "
			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

			Dim respuesta As Object = _interfaz.ObtenerDocumentos(TblTransaccionCausacion.TxtClave.Text, HgiFechaIni.Text, HgiFechaFin.Text, TxtDocumentoCausacion.Text, incluir_existentes, 2)

			If IsDBNull(respuesta) Or respuesta.Equals("") Then
				BtnAutenticar.Enabled = True
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeError("Se Presentó inconsistencia obteniendo la Información, Autenticar de nuevo y consultar de nuevo los documentos")
				Exit Sub
				End
			End If

			Dim datos As String = JsonConvert.SerializeObject(respuesta)
			If Not IsNothing(documentos_causa) Then

				Try
					If (documentos_causa.Rows.Count > 0) Then
						DataSetDocCausa.Relations.Clear()
						DataSetDocCausa.Reset()
						DataSetDocCausa.Tables.Clear()
						documentos_causa.Clear()
					End If
				Catch ex As Exception

				End Try

				Try
					detalles.Clear()
				Catch ex As Exception

				End Try

			End If

			Try
				 documentos_causa = JsonConvert.DeserializeObject(Of DataTable)(datos)
			Catch ex As Exception
				'si hay una causacion sin detalles se llena uno en blanco
				If datos.Contains("""detalles"":[]")
					datos = datos.Replace("""detalles"":[]", """detalles"":[{""$type"":""<>f__AnonymousType38`25[[System.Int16, mscorlib],[System.String, mscorlib],[System.Int32, mscorlib],[System.String, mscorlib],[System.String, mscorlib],[System.String, mscorlib],[System.String, mscorlib],[System.String, mscorlib],[System.String, mscorlib],[System.Int32, mscorlib],[System.Decimal, mscorlib],[System.Decimal, mscorlib],[System.Decimal, mscorlib],[System.Int32, mscorlib],[System.Decimal, mscorlib],[System.String, mscorlib],[System.Decimal, mscorlib],[System.String, mscorlib],[System.Decimal, mscorlib],[System.String, mscorlib],[System.String, mscorlib],[System.String, mscorlib],[System.String, mscorlib],[System.String, mscorlib],[System.Guid, mscorlib]], HGIWebApi"",""IntEmpresa"":0,""IntTransaccion"":"""",""IntDocumento"":0,""StrTercero"":"""",""strNombre"":"""",""StrCuentaPCGA"":"""",""StrCuentaNIIF"":"""",""StrReferencia"":"""",""StrDetalle"":"""",""IntNaturaleza"":1,""IntValor"":0,""IntBase"":0,""IntBase2"":0,""IntRegistro"":1,""IntVrIva"":0,""IntTRet"":""0"",""IntVrRet"":0,""IntTRIva"":""0"",""IntVrRIva"":0,""StrActivo"":"""",""StrSucursal"":"""",""StrCcosto"":"""",""StrSubCcosto"":"""",""StrTercero2"":"""",""IdSeguridad"":""00000000-0000-0000-0000-000000000000""}]")
				End If

				documentos_causa = JsonConvert.DeserializeObject(Of DataTable)(datos)

			End Try
			
			If IsNothing(documentos_causa) Or IsDBNull(documentos_causa) Or documentos_causa.Rows.Count = 0 Then
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeError("No se obtuvo Información con los filtros seleccionados")
				Exit Sub
				End
			End If

			_interfaz.cargarGridDocumentos(False, 2)

		Catch ex As Exception
			Dim mensaje_error As String = String.Format("Error Consultando Documentos en {0}", LblRutaServicios.Text)

			If ex.InnerException IsNot Nothing Then
				mensaje_error = String.Format("{0}. {1}", mensaje_error, ex.InnerException.Message)
				Cl_FuncionesForms.MensajeError(mensaje_error)
			End If
			Cl_Funciones.PararBarraProgreso()
			Cl_FuncionesForms.MensajeError(String.Format("Inconsistencias en los Documentos consultados. - {0}", ex.Message))

		End Try

		Cl_Funciones.PararBarraProgreso()

	End Sub

	Private Sub CmdProcesarCausaciones_Click(sender As Object, e As EventArgs) Handles CmdProcesarCausaciones.Click

		Dim mostrar_mensaje As Boolean = False
		'Dim DtDocPagoSeleccionados As DataTable = New DataTable
		DtDocCauSeleccionados = New DataTable()
		Try
			Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Generando Proceso de Contabilización ... "
			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

			'Obtengo los documentos selccionados para contabilizar
			Try
				DtDocCauSeleccionados = documentos_causa.Clone()
				DtDocCauSeleccionados.Columns.Add("Contabilizado")
				DtDocCauSeleccionados.Columns.Add("Resultado")
				'Try
				'	For i As Integer = 0 To TablaEncabezado.Columns.Count - 1
				'		DtDocSeleccionados.Columns.Add(TablaEncabezado.Columns(i).ColumnName)
				'	Next
				'Catch ex As Exception
				'End Try

				Dim j As Integer = 0
				For i As Integer = 0 To TablaEncabezado.Rows.Count - 1
					If TablaEncabezado.Rows(i)("Contabilizar") = True Then
						DtDocCauSeleccionados.Rows.Add(documentos_causa.Rows(i).ItemArray)
						DtDocCauSeleccionados.Rows(j)("Contabilizado") = 0
						DtDocCauSeleccionados.Rows(j)("Resultado") = String.Empty
						j += 1
					End If
				Next

			Catch ex As Exception
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeError("Se genero inconsistencias iniciando proceso de contabilización")
				Exit Sub
			End Try

			If DtDocCauSeleccionados.Rows.Count = 0 Then
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeError("No seleccionó datos para contabilizar")
				Exit Sub
			End If

			Cl_FuncionesBD.EliminaTablasInterfazTMP()

			Cl_FuncionesBD.CrearTablasInterfazTMP(2)

			'Lleno tablas temporales con la informacion obtenida
			Try
				_interfaz.ActualizarTablasTmp(2)
			Catch ex As Exception
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeError("Se genero inconsistencias creando Tablas para la contabilización")
				Exit Sub
			End Try


			Dim lista_de_documentos As New List(Of Guid) 'Se crea lista de guid para el envio de lista de documentos al servicio de actualización de contabilidad(intgestion =2)

			Try

				Cl_Contabilizacion.ProcesoHappgi_local(DtDocCauSeleccionados, 2)


				'Actualiza la respuesta el datatable principal
				Dim j As Integer = 0
				For i As Integer = 0 To TablaEncabezado.Rows.Count - 1
					If TablaEncabezado.Rows(i)("Contabilizar") = True Then
						TablaEncabezado.Rows(i)("Contabilizado") = DtDocCauSeleccionados.Rows(j)("Contabilizado")
						TablaEncabezado.Rows(i)("Resultado") = DtDocCauSeleccionados.Rows(j)("Resultado")
						If TablaEncabezado.Rows(i)("Contabilizado") = 1 Then
							TablaEncabezado.Rows(i)("Contabilizar") = False
							Try

								lista_de_documentos.Add(Guid.Parse(TablaEncabezado.Rows(i)("IdSeguridad"))) 'Proceso de actualización
							Catch ex As Exception
								Dim datos = ""
							End Try
						End If
						j += 1
					End If
				Next

			Catch ex As Exception
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeError("Inconsistencias generando el proceso de contabilización")
				Exit Sub
			End Try

			Dim Strsql As String
			'Se actualiza la tabla tblcondocumentos con la temportal de TMPInterfazTblDocumentos el Idseguridad
			Strsql = "Update TblConDocumentos" & vbCrLf
			Strsql += "Set IdSeguridad = t2.IdSeguridad" & vbCrLf
			Strsql += "FROM TblConDocumentos t1" & vbCrLf
			Strsql += "INNER JOIN TMPInterfazTblDocumentos t2 ON t1.StrComprobante = t2.IntTransaccion And t1.IntDocumento = t2.IntDocumento And t1.IntEmpresa = t2.Intempresa" & vbCrLf
			Strsql += "Where t1.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And t1.StrComprobante = t2.IntTransaccion" & vbCrLf
			Strsql += "And t1.IntDocumento = t2.IntDocumento" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 0)

			Cl_FuncionesBD.EliminaTablasInterfazTMP()

			'Envia la lista de guid de documentos para actualizar en los servicios del cliente (HAPPGI)
			If lista_de_documentos.Count > 0 Then
				ActalualizarDocumentosContables(lista_de_documentos)
			End If


		Catch ex As Exception
			Cl_FuncionesBD.EliminaTablasInterfazTMP()
		End Try

		Cl_Funciones.PararBarraProgreso()

	End Sub

	Private Sub ChkIncluirCauExistentes_CheckedChanged(sender As Object, e As EventArgs) Handles ChkIncluirCauExistentes.CheckedChanged
		If ChkIncluirCauExistentes.Checked = True Then
			incluir_existentes = True
		Else
			incluir_existentes = False
		End If
	End Sub

	Private Sub ChkSeleccionarDocCausacion_CheckedChanged(sender As Object, e As EventArgs) Handles ChkSeleccionarDocCausacion.CheckedChanged
		Dim i As Integer = 0
		If ChkSeleccionarDocCausacion.Checked = True Then
			ChkSeleccionarDocCausacion.Text = "Desmarcar Todos"
			For i = 0 To TablaEncabezado.Rows.Count - 1
				TablaEncabezado.Rows(i)("Contabilizar") = True
			Next
		Else
			ChkSeleccionarDocCausacion.Text = "Marcar Todos"
			For i = 0 To TablaEncabezado.Rows.Count - 1
				TablaEncabezado.Rows(i)("Contabilizar") = False
			Next
		End If
	End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        Cl_FuncionesForms.MostrarContraseña(SimpleButton1, txtClave)
    End Sub
End Class