Option Explicit On
'Option Strict On
Imports FworkHgi
Imports DevExpress.Data
Imports DevExpress.XtraGrid
Imports System.Xml
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports System.Drawing
Imports HGInetControladores
Imports ConexionDatosHGInet

Public Class FrmCausaciones
	Public FuncionesBd As New Cl_FuncionesBD(Me)
	Public Funciones As New Cl_Funciones(Me)
	'Dim LECTORDetalle1 As BindingSource
	Dim CmdDetalle As New Cl_EjecutarSQL
	Dim CtrlForma As New CtrlCausaciones
	Dim GstrBodegaDef As String
	Public ControlesActivar(6) As Cl_Versiones.ControlesHgi
	Public DocumentoG As ConexionDatosHGInet.TblDocumentos = New ConexionDatosHGInet.TblDocumentos()
	Public TransaccionG As ConexionDatosHGInet.TblTransacciones = New ConexionDatosHGInet.TblTransacciones()
	'Public LokCuenta As New HgiLoockup
	'Public LokTercero As New HgiLoockup
	Dim BolCalculaImpuestos As Boolean
	Dim IntClaseEnDetalle As Byte
	Public ValidaDocRef As Boolean
	Public LokNaturaleza As New HgiLoockup
	Public GIntActualizaConsecutivo As Byte
	Public EstadoTr As Byte
	Public InterfazContable As Boolean = True
	Dim CtrlTransaccion As String = ""
	Dim CtrlDocumento As Integer = 0
	Dim frm As Object = Nothing
	Dim POpcion As String
	Public BolValidacionDato0 As Boolean = False
	Public Structure CamposInf1
		Dim Campo As String
		Dim Objeto As String
		Dim Izquierda As Integer
		Dim Ancho As Integer
	End Structure

	Private Sub FrmInicio_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		CtrlForma.forma = Me
		Dim Navegar As New HgiNavegar
		Cl_FuncionesForms.RecorreControlesForma(Me, False, 1, Navegar)
		Cl_FuncionesForms.CentrarForma(Me)
		ControlesActivar(0).pcontrol = Me.CmdGrabar
		ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Editar
		ControlesActivar(1).pcontrol = Me.CmdImprimir
		ControlesActivar(1).popcion = Cl_Versiones.AccionFrm.Imprimir

		ControlesActivar(2).pcontrol = Me.CmdImprimir
		ControlesActivar(2).popcion = Cl_Versiones.AccionFrm.Imprimir

		ControlesActivar(3).pcontrol = Me.CmdEliminar
		ControlesActivar(3).popcion = Cl_Versiones.AccionFrm.Eliminar
		ControlesActivar(4).pcontrol = Me.CmdAnular
		ControlesActivar(4).popcion = Cl_Versiones.AccionFrm.Anular
		ControlesActivar(5).pcontrol = Me.CmdGestion
		ControlesActivar(5).popcion = Cl_Versiones.AccionFrm.Gestion
		ControlesActivar(5).pOculta = True
		ControlesActivar(6).pcontrol = Me.CmdImportar
		ControlesActivar(6).popcion = Cl_Versiones.AccionFrm.Editar

		Select Case Cl_VariablesGlobales.IdAplicativo
			Case 1
				Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "10213")
			Case Else
				Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "10213")

		End Select

		'LokCuenta = Cl_Funciones.GetHgiLookup("TblPlanContable")
		'LokTercero = Cl_Funciones.GetHgiLookup("TblTerceros")
		LokNaturaleza = Cl_Funciones.GetHgiLookup("Naturaleza")
		BolCalculaImpuestos = Cl_FuncionesBD.GetEmpresaCampoBoolean("CausacionImpuestos")
		IntClaseEnDetalle = Cl_FuncionesBD.GetEmpresaCampoByte("IntCausacionClaseEnDetalle")

		'Colores por defecto fondos
		PanelTotalesDoc.Appearance.Options.UseBackColor = True
		PanelTotalesDoc.Appearance.BackColor = CType(Cl_VariablesGlobales.ColorFondo1, Color)
		PanelTotalesDoc.Appearance.BackColor2 = Cl_VariablesGlobales.ColorFondo2

		PanelBotones.Appearance.Options.UseBackColor = True
		PanelBotones.Appearance.BackColor = Cl_VariablesGlobales.ColorFondo1
		PanelBotones.Appearance.BackColor2 = Cl_VariablesGlobales.ColorFondo2

		PanelControl2.Appearance.Options.UseBackColor = True
		PanelControl2.Appearance.BackColor = Cl_VariablesGlobales.ColorFondo1
		PanelControl2.Appearance.BackColor2 = Cl_VariablesGlobales.ColorFondo2

		PanelTotales1.Appearance.Options.UseBackColor = True
		PanelTotales1.Appearance.BackColor = Cl_VariablesGlobales.ColorFondo1
		PanelTotales1.Appearance.BackColor2 = Cl_VariablesGlobales.ColorFondo2

		Transaccion.TxtClave.Text = CtrlTransaccion
		Documento.Text = CtrlDocumento
	End Sub
	Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		Me.Close()
	End Sub
	Public Sub LeerDocumento(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PFoco As Boolean)
		Dim VActivar As Boolean = True
		LbLTituloTransaccion.Text = Transaccion.CboDatos.Text
		Try
			'se valida el estado del usaurio para saber si se continua con el proceso
			If Cl_Versiones.VerificarEstadoUsuario(Cl_VariablesGlobales.FormaPpal, "MDocumentos") Then


				CtrlForma.HabilitarCamposDocumento(2, False)
				If Cl_FuncionesBD.ValidaDocumento(PTransaccion, PDocumento) Then
					MostrarDocumento(PTransaccion, PDocumento, PFoco)
					VActivar = True
					If Cl_FuncionesBD.GetDocumentoCampoInteger(PTransaccion, PDocumento, "Impresiones") > 0 Then
						VActivar = False
					End If
					If EstadoTr = 0 Then
						VActivar = False
					End If

					'If Cl_FuncionesBD.GetDocumentoImpresiones(PTransaccion, PDocumento) > 0 Then
					'VActivar = False
					'End If
					'If CmdGestion.Tag = True Then
					'VActivar = True
					'End If
					If CBool(CmdGestion.Tag) = True Then
						VActivar = True
					End If

					If Cl_FuncionesBD.ValidaDocumentoPeriodo(PTransaccion, PDocumento, False) = False Then
						VActivar = False
					End If

					If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, False) = False Then
						VActivar = False
					End If
					CtrlForma.HabilitarCamposDocumento(2, VActivar)
				Else
					If CtrlForma.ValidaConsecutivoDocumento(True) Then

						'MostrarDocumento(PTransaccion, PDocumento, PFoco)
						MostrarDetalle(PTransaccion, PDocumento, False)
						MostrarTotales()
						LimpiarDatos()
						'TblTercero.Focus()
						VActivar = True
						TblParametro1.TxtClave.Text = "0"
						TblSucursal.TxtClave.Text = "0"
						TblCCosto.TxtClave.Text = "0"
						TblSubCCosto.TxtClave.Text = "0"
					Else
						TblTercero.TxtClave.Text = "0"
						TblParametro1.TxtClave.Text = "0"
						TblSucursal.TxtClave.Text = "0"
						TblCCosto.TxtClave.Text = "0"
						TblSubCCosto.TxtClave.Text = "0"
						Documento.Focus()
					End If
				End If
				CtrlForma.HabilitarCamposDocumento(2, VActivar)
				Me.Refresh()

			Else
				Global.System.Windows.Forms.Application.Exit()
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Public Sub MostrarDocumento(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PFoco As Boolean)
		Dim TransaccionG As TblTransacciones = New TblTransacciones
		Dim DocumentoG As TblDocumentos = New TblDocumentos

		Try
			Cl_FuncionesBD.GetTblTransaccion_TblDocumento(TransaccionG, DocumentoG, PTransaccion, PDocumento)
		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try


		Try
			Documento.Text = DocumentoG.IntDocumento
			TblTercero.TxtClave.Text = DocumentoG.StrTercero
			TblClase.TxtClave.Text = DocumentoG.StrClase
			DatFecha.EditValue = DocumentoG.DatFecha
			DatVence.EditValue = DocumentoG.DatVencimiento
			Try
				TxtObservaciones.Text = DocumentoG.StrObservaciones
			Catch ex As Exception
				TxtObservaciones.Text = ""
			End Try
			TxtDocRef1.Text = DocumentoG.IntDocRef
			TblParametro1.TxtClave.Text = DocumentoG.StrParametroDoc
			TblSucursal.TxtClave.Text = DocumentoG.StrSucursal
			TblCCosto.TxtClave.Text = DocumentoG.StrCCosto
			TblSubCCosto.TxtClave.Text = DocumentoG.StrSubCCosto

			MostrarDetalle(PTransaccion, PDocumento, PFoco)

			TxtSubTotal.Text = DocumentoG.IntSubtotal
			TxtIva.Text = DocumentoG.IntIva
			TxtTotal.Text = DocumentoG.IntTotal
			TxtRetFte1.Text = DocumentoG.IntRetFte
			TxtRetIva.Text = DocumentoG.IntRetIva
			TxtRetCree.Text = DocumentoG.IntRetCree
			TxtRetIca.Text = DocumentoG.IntRetIca
			TxtNeto.Text = DocumentoG.IntNeto
			TxtValorPar1.Text = DocumentoG.IntValorPar1
			TxtValorPar2.Text = DocumentoG.IntValorPar2
			TxtBase.Text = DocumentoG.IntOtrosCobros

			If DocumentoG.IntEstado = 2 Then
				LblAnulado.Visible = True
			Else
				LblAnulado.Visible = False
			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Private Sub MostrarDetalle(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PFoco As Boolean)
		Dim StrSql As String
		Dim StrCondicion As String = ""
		StrSql = "Select IntEmpresa As Empresa"
		StrSql += ",IntTransaccion As Transaccion"
		StrSql += ",IntDocumento As Documento"
		StrSql += ",IntRegistro As IdRegistro"
		If Cl_VariablesGlobales.ModoActual = 1 Then
			StrSql += ",StrCuentaNIIF As Cuenta"
			StrSql += ",StrCuentaPCGA As " & Cl_VariablesGlobales.TitCuentaAux
		Else
			StrSql += ",StrCuentaPCGA As Cuenta"
			StrSql += ",StrCuentaNIIF As " & Cl_VariablesGlobales.TitCuentaAux


		End If

		StrSql += ",StrDetalle As Detalle"
		StrSql += ",IntNaturaleza As N"
		StrSql += ",StrTercero As Tercero"
		StrSql += ",StrTercero2 As Tercero2"
		StrSql += ",StrReferencia As Referencia"
		StrSql += ",StrSucursal As Sucursal"
		StrSql += ",StrCCosto As CCosto"
		StrSql += ",StrSubCCosto As SubCCosto"
		StrSql += ",StrActivo As Activo"
		StrSql += ",IntValor As Valor"
		StrSql += ",IntBase As Base"
		StrSql += ",IntBase2 As Base2"
		StrSql += ",IntTRet As Ret"
		StrSql += ",IntTIva As Iva"
		StrSql += ",IntVrRet As VrRet"
		StrSql += ",IntVrIva As VrIva" & vbCrLf
		StrSql += ",IntVrRIva As VrRIva" & vbCrLf
		StrSql += ",IntVrRIca As VrRetIca" & vbCrLf
		StrSql += "From TblDetalleDocumentosGastos" & vbCrLf
		StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrSql += "And IntTransaccion = '" & PTransaccion & "'" & vbCrLf
		StrSql += "And IntDocumento = " & PDocumento & vbCrLf
		StrSql += "Order by IntRegistro" & vbCrLf

		With CmdDetalle


			DgrDetalle.DataSource = .SelectSqlDataSet(StrSql, "TB1").Tables(0)
			.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
			.ds.Tables(0).Columns("Transaccion").DefaultValue = PTransaccion
			.ds.Tables(0).Columns("Documento").DefaultValue = PDocumento
			.ds.Tables(0).Columns("N").DefaultValue = Cl_FuncionesBD.GetTransaccionNaturaleza(Transaccion.TxtClave.Text, True)
			.ds.Tables(0).Columns("Tercero").DefaultValue = TblTercero.TxtClave.Text
			.ds.Tables(0).Columns("Tercero2").DefaultValue = "0"

			If IntClaseEnDetalle = 1 Then
				.ds.Tables(0).Columns("Detalle").DefaultValue = TblClase.CboDatos.Text
			End If

			'.ds.Tables(0).Columns("Sucursal").DefaultValue = 0
			'.ds.Tables(0).Columns("CCosto").DefaultValue = 0
			'.ds.Tables(0).Columns("SubCCosto").DefaultValue = 0
			.ds.Tables(0).Columns("Sucursal").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblSucursales")
			.ds.Tables(0).Columns("CCosto").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblCCosto")
			.ds.Tables(0).Columns("SubCCosto").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblSubCCosto")
			.ds.Tables(0).Columns("Valor").DefaultValue = 0
			.ds.Tables(0).Columns("Base").DefaultValue = 0
			.ds.Tables(0).Columns("Base2").DefaultValue = 0
			.ds.Tables(0).Columns("Activo").DefaultValue = 0
			.ds.Tables(0).Columns("Referencia").DefaultValue = 0
			.ds.Tables(0).Columns("Iva").DefaultValue = 0
			.ds.Tables(0).Columns("VrIva").DefaultValue = 0
			.ds.Tables(0).Columns("Ret").DefaultValue = 0
			.ds.Tables(0).Columns("VrRet").DefaultValue = 0
			.ds.Tables(0).Columns("VrRIva").DefaultValue = 0
			.ds.Tables(0).Columns("VrRetIca").DefaultValue = 0
		End With

		'DgrDetalle.GridView1.Columns("Cuenta").ColumnEdit = LokCuenta
		'DgrDetalle.GridView1.Columns("Tercero").ColumnEdit = LokTercero
		DgrDetalle.GridView1.Columns("N").ColumnEdit = LokNaturaleza

		FormatoGridDetalle()
		If PFoco Then
			DgrDetalle.GridView1.FocusedColumn = DgrDetalle.GridView1.Columns("Cuenta")
			DgrDetalle.Focus()

		End If
		DgrDetalle.Refresh()

	End Sub

	Public Sub FormatoGridDetalle()
		Try
			With DgrDetalle.GridView1

				.OptionsView.ShowFooter = True
				.Columns("Empresa").Visible = False
				.Columns("Transaccion").Visible = False
				.Columns("Documento").Visible = False
				.Columns("IdRegistro").Visible = False
				.Columns("Ret").Visible = BolCalculaImpuestos
				.Columns("Iva").Visible = BolCalculaImpuestos
				.Columns("VrIva").Visible = BolCalculaImpuestos
				.Columns("VrRet").Visible = BolCalculaImpuestos
				.Columns("VrRetIca").Visible = Cl_FuncionesBD.GetEmpresaCampoBoolean("IntReteIcaDetalle")

				.Columns("VrRIva").Visible = BolCalculaImpuestos
				.Columns("Cuenta").Tag = Cl_VariablesGlobales.PlanContable
				.Columns(Cl_VariablesGlobales.TitCuentaAux).Tag = Cl_VariablesGlobales.PlanContableAux


				.Columns("Tercero").Tag = "TblTerceros"
				.Columns("Tercero2").Tag = "TblTerceros"
				.Columns("Tercero2").Visible = Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion.TxtClave.Text, "IntTercero2Detalle")

				.Columns("Sucursal").Tag = "TblSucursales"
				.Columns("CCosto").Tag = "TblCCosto"
				.Columns("SubCCosto").Tag = "TblSubCCosto"
				.Columns("Activo").Tag = "TblConActivos"
				.Columns("Ret").Tag = "TblRetencionFte"
				.Columns("Iva").Tag = "TblIvas"

				DgrDetalle.SetOpcionesDocumento()
				DgrDetalle.Formatogrid(False)
				DgrDetalle.PonerFormatoColumna("Valor", Cl_VariablesGlobales.RePFormatoValorDet)
				DgrDetalle.PonerFormatoColumna("Base", Cl_VariablesGlobales.RePFormatoValorDet)
				DgrDetalle.PonerFormatoColumna("Base2", Cl_VariablesGlobales.RePFormatoValorDet)
				'.BestFitColumns()
				.Columns("Detalle").Width = 170
				.Columns("Ret").Width = 50
				.Columns("Iva").Width = 50
				.Columns("VrRetIca").Width = 50

				.Columns("Ret").DisplayFormat.FormatString = ""
				.Columns("Iva").DisplayFormat.FormatString = ""
				If Cl_VariablesGlobales.ModoGral <> 2 Then
					.Columns(Cl_VariablesGlobales.TitCuentaAux).Visible = False

				End If


				DgrDetalle.AltoAnchoGrid(400, 400, 6)


				DgrDetalle.PonerTotalGrid("Valor", 1)


			End With
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	Private Sub Transaccion_GotFocus(sender As Object, e As EventArgs) Handles Transaccion.GotFocus
		If Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion.TxtClave.Text, "intCausacion") <> 3 Then
			Cl_FuncionesForms.MensajeCritico("Transacción Inválida")
			Transaccion.Focus()
			Exit Sub
		End If
	End Sub






	Private Sub Transaccion_RecibeFoco(ByVal sender As Object, ByVal e As System.EventArgs) Handles Transaccion.RecibeFoco
		Documento.Enabled = True


	End Sub

	Public Sub Transaccion_TeclaEnter(ByVal Sender As Object) Handles Transaccion.TeclaEnter
		Try



			'If Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion.TxtClave.Text, "intCausacion") <> 3 Then
			'    Cl_FuncionesForms.MensajeCritico("Transacción Inválida")
			'    Transaccion.Focus()
			'    Exit Sub
			'End If

			Dim Transacciones As String
			Transacciones = Cl_Versiones.PermisosExtras(1, 0, 0)
			If Transacciones <> "NO" Then
				Cl_Versiones.ActivarOpcionesxTransaccion(ControlesActivar, Transaccion.TxtClave.Text)
			End If



			CtrlForma.EstablecerFormato()
			GstrBodegaDef = Cl_FuncionesBD.GetTransaccionCampoString(Transaccion.TxtClave.Text, "StrBodegaDef")
			ValidaDocRef = Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion.TxtClave.Text, "IntValidaDocRef")
			GIntActualizaConsecutivo = Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion.TxtClave.Text, "IntActualizaConsecutivo")
			CmdImportar.Visible = Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion.TxtClave.Text, "IntImportar")
			EstadoTr = Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion.TxtClave.Text, "IntEstado")
			'Documento.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(Transaccion.TxtClave.Text) + 1
			CtrlForma.CargaConsecutivo()
			CmdImprimirLote.Visible = Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion.TxtClave.Text, "IntImpresionLote")
			Documento.Focus()
			Documento.SelectAll()

		Catch ex As Exception
		End Try
	End Sub

	Private Sub Documento_LostFocus(sender As Object, e As EventArgs) Handles Documento.LostFocus

	End Sub

	Private Sub Documento_TeclaEnter(ByVal Sender As Object) Handles Documento.TeclaEnter
		Try
			LeerDocumento(Transaccion.TxtClave.Text, Documento.Text, True)
		Catch ex As Exception

		End Try
	End Sub


	Private Sub DgrDetallePago_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrDetalle.CambiaColumna



		CtrlForma.CambiaColumnaDetalle(e)

	End Sub

	Public Sub GuardarDetalle()
		CmdDetalle.GrabarGrid()

	End Sub

	Private Sub Documento_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Documento.KeyDown
		If e.KeyCode = Keys.Up Or e.KeyCode = Keys.Down Then
			Try
				Dim Doc As Double
				Doc = CType(Documento.Text, Long)
				If e.KeyCode = Keys.Down Then
					Doc = Doc - 1
				End If
				If e.KeyCode = Keys.Up Then
					Doc = Doc + 1
				End If
				Documento.Text = CType(Doc, String)
				LeerDocumento(Transaccion.TxtClave.Text, Documento.Text, False)
			Catch ex As Exception
			End Try
		End If
		If e.KeyCode = Keys.F8 Then
			If Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion.TxtClave.Text, "IntCargarF8") = 0 Then
				Cl_FuncionesForms.MensajeCritico("No Esta Permitido Cargar un Documento")
			Else
				Cargar()
			End If

		End If
	End Sub

	Private Sub LimpiarDatos()

		TblTercero.TxtClave.Text = Nothing
		TblClase.TxtClave.Text = Nothing
		TxtDocRef1.Text = 0
		DatFecha.EditValue = Date.Now.Date
		DatVence.EditValue = Date.Now.Date
		TxtObservaciones.Text = ""
		TblParametro1.TxtClave.Text = Nothing

	End Sub

	'Private Sub EliminarDoc()
	'    Dim Strsql As Stringva
	'    If MessageBox.Show(Cl_VariablesGlobales.FormaActual,"Esta seguro de eliminar El Documento", "HgiNet", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = Windows.Forms.DialogResult.Yes Then
	'        Strsql = "Delete From Tbldocumentos"
	'        Strsql = Strsql & " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
	'        Strsql = Strsql & " And IntTransaccion = '" & Transaccion.TxtClave.Text & "'"
	'        Strsql = Strsql & " And IntDocumento =" & Documento.Text
	'        Cl_Funciones.EjecutaInstruccion(StrSql, 1)
	'    End If
	'End Sub
	Public Sub MostrarTotales()

		Dim TransaccionG As TblTransacciones = New TblTransacciones
		Dim DocumentoG As TblDocumentos = New TblDocumentos

		Try
			Cl_FuncionesBD.GetTblTransaccion_TblDocumento(TransaccionG, DocumentoG, Transaccion.TxtClave.Text, Documento.Text)
		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try

		Try

			If DocumentoG Is Nothing Then
				DocumentoG = New TblDocumentos
			End If

			TxtSubTotal.Text = DocumentoG.IntSubtotal
			TxtIva.Text = DocumentoG.IntIva
			TxtTotal.Text = DocumentoG.IntTotal
			TxtRetFte1.Text = DocumentoG.IntRetFte
			TxtRetIva.Text = DocumentoG.IntRetIva
			TxtRetCree.Text = DocumentoG.IntRetCree
			TxtRetIca.Text = DocumentoG.IntRetIca
			TxtNeto.Text = DocumentoG.IntNeto
			TxtBase.Text = DocumentoG.IntOtrosCobros
			TxtValorPar1.Text = DocumentoG.IntValorPar1
			TxtValorPar2.Text = DocumentoG.IntValorPar2
			''TxtBase.Text = Cl_FuncionesBD.GetDetalledocumentosGastosBaseCalc(Transaccion.TxtClave.Text, Documento.Text)
		Catch ex As Exception

		End Try

	End Sub
	Private Sub DgrDetalle_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DgrDetalle.KeyDown, DgrDetalle.EditorKeyDown
		If e.KeyCode = Keys.F2 Then
			CtrlForma.Grabar()
		End If

		If e.KeyCode = Keys.F3 Then
			CtrlForma.Grabar()
			Documento.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(Transaccion.TxtClave.Text) + 1
			Documento.Focus()

		End If
	End Sub
	Public Sub Validar(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrDetalle.ValidatingEditor
		Dim Respuesta As Boolean = True
		Dim PStrValor As String
		Dim PstrCampo As String
		Dim PintColumna As Integer
		Dim NoPermiteCero As Boolean = Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion.TxtClave.Text, "IntNoPermite0") 'forma.TransaccionG.IntNoPermite0
		Dim Mensaje As String = ""



		Try
			Respuesta = True
			PStrValor = e.Value
			If PStrValor Is Nothing Then
				Exit Sub
			End If
			PintColumna = DgrDetalle.GridView1.FocusedColumn.AbsoluteIndex
			PstrCampo = LCase(DgrDetalle.GridView1.Columns(PintColumna).FieldName)


			Select Case PstrCampo
				Case "cuenta"

					If Cl_FuncionesBD.ValidaCuentaNivel(PStrValor, False, Mensaje, False, False) = False Then
						Respuesta = False
					Else
						Respuesta = True

						With DgrDetalle.GridView1
							'.SetRowCellValue(.FocusedRowHandle, PstrCampo, 0)
							.SetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux, "0")
							If Cl_VariablesGlobales.ModoGral = 2 Then
								.SetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux, Cl_FuncionesBD.GetPlanContableCampoString(PStrValor, "StrCuentaEQ", Cl_VariablesGlobales.ModoActual))
							End If

						End With


					End If
				Case LCase(Cl_VariablesGlobales.TitCuentaAux)
					If Cl_FuncionesBD.ValidaCuentaNivel(PStrValor, False, Mensaje, True, False) = False Then
						Respuesta = False
						With DgrDetalle.GridView1
							.SetRowCellValue(.FocusedRowHandle, PstrCampo, 0)
						End With
					End If
				Case "valor"
					With DgrDetalle.GridView1

						Dim VBase As Double
						Try
							'VBase = Cl_FuncionesBD.BaseCuenta(.GetRowCellDisplayText(.FocusedRowHandle, "Cuenta"), .GetRowCellDisplayText(.FocusedRowHandle, "Valor"))
							VBase = Cl_FuncionesBD.BaseCuenta(.GetRowCellDisplayText(.FocusedRowHandle, "Cuenta"), CDbl(PStrValor))
						Catch ex As Exception
							VBase = 0
						End Try
						.SetRowCellValue(.FocusedRowHandle, "Base", VBase)


						.SetRowCellValue(.FocusedRowHandle, "VrRet", 0)
						.SetRowCellValue(.FocusedRowHandle, "VrIva", 0)
						.SetRowCellValue(.FocusedRowHandle, "VrRIva", 0)
					End With
				Case "base"
					If Cl_FuncionesBD.GetEmpresaCampoByte("IntActualizaValorConBase") = 1 Then

						With DgrDetalle.GridView1
							Dim VValor As Double
							Try
								'VValor = Cl_FuncionesBD.ValorCuenta(.GetRowCellDisplayText(.FocusedRowHandle, "Cuenta"), .GetRowCellDisplayText(.FocusedRowHandle, "Base"))
								VValor = Cl_FuncionesBD.ValorCuenta(.GetRowCellDisplayText(.FocusedRowHandle, "Cuenta"), CDbl(PStrValor))
							Catch ex As Exception
								VValor = 0
							End Try
							.SetRowCellValue(.FocusedRowHandle, "Valor", VValor)
						End With
					End If
				Case "ret"
					With DgrDetalle.GridView1
						.SetRowCellValue(.FocusedRowHandle, "VrRet", 0)
						.SetRowCellValue(.FocusedRowHandle, "VrRIva", 0)
					End With

				Case "iva"
					With DgrDetalle.GridView1
						.SetRowCellValue(.FocusedRowHandle, "VrIva", 0)
						.SetRowCellValue(.FocusedRowHandle, "VrRIva", 0)
					End With

				Case "sucursal"
					If NoPermiteCero Then

						If PStrValor = "0" Then
							Respuesta = False
							Mensaje = "Este campo no puede estar en 0"
						End If
					End If

				Case "ccosto"
					If NoPermiteCero Then

						If PStrValor = "0" Then
							Respuesta = False
							Mensaje = "Este campo no puede estar en 0"
						End If
					End If

				Case "subccosto"
					If NoPermiteCero Then

						If PStrValor = "0" Then
							Respuesta = False
							Mensaje = "Este campo no puede estar en 0"
						End If
					End If
					''If Cl_FuncionesBD.ValidaCuentaNivel(PStrValor, False, Mensaje, False, False) = False Then
					''    Respuesta = False
					''Else
					''    Respuesta = True

					''    With DgrDetalle.GridView1
					''        '.SetRowCellValue(.FocusedRowHandle, PstrCampo, 0)
					''        .SetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux, "0")
					''        If Cl_VariablesGlobales.ModoGral = 2 Then
					''            .SetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux, Cl_FuncionesBD.GetPlanContableCampoString(PStrValor, "StrCuentaEQ", Cl_VariablesGlobales.ModoActual))
					''        End If

					''    End With


					'End If



			End Select









			If Respuesta = False Then
				'e.ErrorText = " El campo " & DgrDetalle.GridView1.Columns(PintColumna).Caption & " " & PstrCondicion
				e.ErrorText = Mensaje
				e.Valid = False
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub


	Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
		CtrlForma.CambiaFilaDetalle(e)
		CtrlForma.MostrarTbl()
		'GuardarDetalle()
		'Dim c As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs = New DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs(DgrDetalle.GridView1.FocusedColumn, DgrDetalle.GridView1.FocusedColumn)
		'CtrlForma.CambiaColumnaDetalle(c)
	End Sub

	Private Sub CmdGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar.Click
		If CtrlForma.Grabar() Then
			LeerDocumento(Transaccion.TxtClave.Text, DocumentoG.IntDocumento, True)
		End If
	End Sub

	Private Sub CmdElimina_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEliminar.Click
		FuncionesBd.EliminaDocumento(Transaccion.TxtClave.Text, Documento.Text, True)
		LeerDocumento(Transaccion.TxtClave.Text, Documento.Text, True)
		Documento.Focus()
	End Sub

	Private Sub CmdImprime_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdImprimir.Click
		Try
			CtrlForma.ImprimirCausacion(0)
			CtrlForma.CargaConsecutivo(1)
			LeerDocumento(Transaccion.TxtClave.Text, Documento.Text, True)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub


	Private Sub TxtDocRef_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
		DxErrorProvider1.SetError(sender, "")

	End Sub

	Private Sub TxtDocRef_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs)
		Dim BolValidar As Boolean
		'Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, True)
		BolValidar = True
		DxErrorProvider1.SetError(sender, "")
		DxErrorProvider1.SetIconAlignment(sender, ErrorIconAlignment.BottomRight)

		If ValidaDocRef Then
			Dim j As Long
			j = Cl_FuncionesBD.ValidaDocumentoReferencia(Transaccion.TxtClave.Text, TblTercero.TxtClave.Text, Documento.Text, TxtDocRef1.EditValue)
			If j > 0 Then
				DxErrorProvider1.SetError(sender, ("Documento Referencia ya existe para este tercero   Nro. " & j), ErrorType.Warning)
				'sender.Focus()
				BolValidar = True

			End If
		End If



		'If Cl_FuncionesTexto.EstallenoCampo(sender.Text) = False Then
		'    DxErrorProvider1.SetError(sender, "El campo no puede estar vacio", ErrorType.Critical)
		'    sender.Focus()
		'    BolValidar = False
		'    Exit Sub

		'End If
	End Sub


	Private Sub CmdAnular_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdAnular.Click
		If FuncionesBd.AnulaDocumento(Me, Transaccion.TxtClave.Text, CDbl(Documento.Text), 3, True) Then
			LeerDocumento(Transaccion.TxtClave.Text, CDbl(Documento.Text), True)
		End If
	End Sub
	Private Sub Cargar()
		Dim Strsql As String
		Dim BTransaccion As String
		Dim BDocumento As Long
		Dim Msg As String = ""
		BTransaccion = Transaccion.TxtClave.Text
		BDocumento = Me.Documento.Text



		Cl_FuncionesForms.CargarDocumento(BTransaccion, BDocumento, 3, "CARGAR DOCUMENTO")
		If BTransaccion <> "" Then
			'Strsql = "INSERT INTO TblDetalleDocumentosGastos(IntEmpresa, IntTransaccion, IntDocumento,IntRegistro, StrCuentaPCGA, StrCuentaNIIF,StrCCosto,StrTercero,StrReferencia, IntBase,IntBase2, IntValor,IntTret,IntVRret,IntNaturaleza,StrDetalle)" & vbCrLf
			Strsql = "Select IntEmpresa" & vbCrLf
			Strsql += ",'" & Transaccion.TxtClave.Text & "'" & vbCrLf
			Strsql += ", " & CLng(Documento.Text) & vbCrLf
			Strsql += ",IntRegistro,StrCuentaPCGA,StrCuentaNIIF,StrDetalle,IntNaturaleza, StrTercero,StrReferencia,StrSucursal,StrCCosto,StrSubCCosto, IntValor,IntBase,IntBase2, IntTret,IntVRret" & vbCrLf
			Strsql += "From TblDetalleDocumentosGastos" & vbCrLf
			Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And IntTransaccion = '" & BTransaccion & "'" & vbCrLf
			Strsql += "AND IntDocumento = " & BDocumento & vbCrLf

			If Cl_FuncionesBD.TblDetalleDocumentosGastosInsertar(Strsql, True, Msg, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1) = True Then
				MsgBox("Documento Cargado")
				LeerDocumento(Transaccion.TxtClave.Text, Documento.Text, True)
			End If


		End If
	End Sub
	Private Sub FechaVence()
		Dim dias As Double
		Try
			dias = Cl_FuncionesBD.GetTerceroCampoInteger(TblTercero.TxtClave.Text, "IntPlazo")
		Catch ex As Exception
			dias = 0
		End Try

		Try
			DatVence.Text = DateAdd(DateInterval.Day, dias, DatFecha.DateTime.Date)
		Catch ex As Exception

		End Try
	End Sub


	Private Sub DatFecha_TeclaEnter(ByVal Sender As Object) Handles DatFecha.TeclaEnter
		FechaVence()
	End Sub
	Private Sub DgrDetalle_Guardar(ByVal sender As Object) Handles DgrDetalle.Guardar
		GuardarDetalle()
	End Sub


	Private Sub Transaccion_Load(sender As Object, e As EventArgs) Handles Transaccion.Load

	End Sub

	Private Sub Documento_EditValueChanged(sender As Object, e As EventArgs) Handles Documento.EditValueChanged

		Try
			'Deshabilita los controles del documento 
			CtrlForma.HabilitarCamposDocumento(2, False)
		Catch ex As Exception
			'Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	Private Sub Documento_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles Documento.Validating
		'If CtrlForma.ValidaConsecutivoDocumento(True) = False Then
		'Documento.Focus()
		'End If
	End Sub

	Private Sub Transaccion_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles Transaccion.Validating
		If Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion.TxtClave.Text, "intCausacion") <> 3 Then
			Cl_FuncionesForms.MensajeCritico("Transacción Inválida")
			Transaccion.Focus()
			Exit Sub
		End If
	End Sub

	Private Sub CmdImportar_Click(sender As Object, e As EventArgs) Handles CmdImportar.Click
		Funciones.LeerDeExcel("TblDetalleDocumentosGastos", Transaccion.TxtClave.Text, Documento.Text, 0, False)

		LeerDocumento(Transaccion.TxtClave.Text, Documento.Text, True)
	End Sub

	Private Sub CmdImprimirLote_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdImprimirLote.Click


		Dim Docini As Integer
		Dim DocFin As Integer
		Dim Estado As Boolean = False
		Dim formatotmp As Integer = 0
		Try
			formatotmp = CtrlForma.IntFormato
			Docini = CInt(Me.Documento.Text)
			DocFin = CInt(Me.Documento.Text)
			CtrlForma.Destino = 0
			Cl_VariablesGlobales.RutaDocumentos = Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos")
			Cl_FuncionesForms.RangoImpresionLote("IMPRESION POR LOTE", True, False, False, "", "", Docini, DocFin, Estado, CtrlForma.IntTipoFormato, CtrlForma.Destino, CtrlForma.IntFormato, CtrlForma.SolicitarImp, Cl_VariablesGlobales.RutaDocumentos, False, "", CtrlForma.EnvAnexo, Transaccion.TxtClave.Text)
			If Estado Then
				If formatotmp <> CtrlForma.IntFormato Then
					CtrlForma.EstablecerFormatoImpresion(False)

				End If
				CtrlForma.ImprimirDocLote(CInt(Docini), CInt(DocFin), CtrlForma.EnvAnexo)
			End If
			LeerDocumento(Transaccion.TxtClave.Text, Documento.Text, True)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	Public Sub New()
		InitializeComponent()

	End Sub
	Public Sub New(ByVal PTransaccion As String, ByVal PDocumento As Long)
		InitializeComponent()
		CtrlTransaccion = PTransaccion
		CtrlDocumento = PDocumento

	End Sub

	Private Sub TblTercero_MostrarMaestro(sender As Object, e As KeyEventArgs)
		If e.KeyCode = Keys.F11 Then
			CL_FuncionesFormulario.TblTercero_MostrarMaestro(TblTercero.TxtClave.Text)
		End If
	End Sub

	Private Sub DgrDetalle_MostrarMaestro(sender As Object, e As KeyEventArgs) Handles DgrDetalle.MostrarMaestro
		Dim PstrCampo As String = ""
		Dim PTercero As String = ""


		With DgrDetalle.GridView1
			Try
				PstrCampo = .FocusedColumn.FieldName
			Catch ex As Exception

			End Try

			Try
				PTercero = .GetRowCellValue(.FocusedRowHandle, "Tercero")
			Catch ex As Exception
				PTercero = ""
			End Try
		End With

		Select Case LCase(PstrCampo)
			Case "tercero"
				If e.KeyCode = Keys.F11 Then
					CL_FuncionesFormulario.TblTercero_MostrarMaestro(TblTercero.TxtClave.Text)
				End If
		End Select
	End Sub

	Private Sub DgrAnexos_Guardar(sender As Object) Handles DgrAnexos.Guardar

		CtrlForma.CmdAnexos.GrabarGrid()

	End Sub

	Private Sub TblTercero_MostrarMaestro_1(sender As Object, e As KeyEventArgs) Handles TblTercero.MostrarMaestro
		If e.KeyCode = Keys.F11 Then
			CL_FuncionesFormulario.TblTercero_MostrarMaestro(TblTercero.TxtClave.Text)
		End If
	End Sub

	Private Sub LblNumDoc_Click(sender As Object, e As EventArgs) Handles LblNumDoc.Click
		Try
			Documento.Text = LblNumDoc.Text
		Catch ex As Exception

		End Try
	End Sub

	Private Sub DgrDetalle_Leave(sender As Object, e As EventArgs) Handles DgrDetalle.Leave
		Dim camposAValidar() As String = {"Sucursal", "CCosto", "SubCCosto"}
		Dim NoPermite0 As Boolean = Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion.TxtClave.Text, "IntNoPermite0")
		Dim campo As String
		Dim RespuestaDato0 As Boolean

		Try
			With DgrDetalle.GridView1

				campo = .FocusedColumn.FieldName

				If NoPermite0 = False Or Not camposAValidar.Contains(campo) Then
					Exit Sub
				End If

				RespuestaDato0 = validaDato0(campo, CStr(.GetRowCellValue(.FocusedRowHandle, campo)), True)

				If RespuestaDato0 = False Then
					BolValidacionDato0 = False
					DgrDetalle.Select()
					.FocusedColumn = .Columns(campo)
					.ShowEditor()
				End If
			End With

		Catch ex As Exception

		End Try
	End Sub
	Public Function validaDato0(ByRef VCampo As String, ByVal Valor As String, Optional alerta As Boolean = False)

		With DgrDetalle.GridView1

			If Valor = "0" Then
				BolValidacionDato0 = True
				.FocusedColumn = .Columns(VCampo)
				.SetColumnError(.Columns(VCampo), "Este campo no puede ser 0", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical)

				If alerta = True Then
					Cl_FuncionesForms.MensajeCritico("Campo " & VCampo & " no puede estar en 0." & vbCrLf & "Validar por favor.")
				End If

				.ShowEditor()
				Return False
			End If

			.SetColumnError(.Columns(VCampo), String.Empty)
			Return True

		End With
	End Function

	Private Sub FrmCausaciones_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
		Dim campo As String
		Try
			With DgrDetalle.GridView1

				campo = .FocusedColumn.FieldName

				'No permite cerrar el formulario si los campos Sucursal, CCosto o SubCCosto estan en 0
				If validaDato0(campo, CStr(.GetRowCellValue(.FocusedRowHandle, campo)), True) = False And Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion.TxtClave.Text, "IntNoPermite0") Then
					e.Cancel = True
					.FocusedColumn = .Columns(DgrDetalle.GridView1.FocusedColumn.FieldName)
					BolValidacionDato0 = False
					.ShowEditor()
				End If
			End With
		Catch ex As Exception

		End Try
	End Sub
End Class