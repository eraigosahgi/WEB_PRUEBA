Imports FworkHgi
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports System.Windows.Forms
Imports HGInetControladores
Imports ConexionDatosHGInet
Imports HGIFe

Public Class FrmDocumentosPos
	Inherits DevExpress.XtraEditors.XtraForm
	Public FuncionesBd As New Cl_FuncionesBD(Me)
	Public FuncionesPos As New CL_FuncionesPOS(Me)
	Public Informe As New Cl_Informes(Me)
	Public CtrlForma As Ctrl_DocumentosPos
	Public Ninforme As String
	Public ControlesActivar(5) As Cl_Versiones.ControlesHgi
	'Public turno1 As Integer = 0
	'Public idcaja As String = ""
	Dim plazoTercero As Integer = 0
	Public CambioValor As Boolean
	Public Permisos As CL_Permisos = New CL_Permisos()
	Dim e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs
	Public Agrego As Boolean
	Public WithEvents FuncionesHardware As New Cl_FuncionesHardware(Cl_VariablesGlobales.PuertoBalanza)
	Delegate Sub DelegadoPuertoPos()
	Dim StrDatoPuerto As String
	Public PDocumentoG As TblDocumentos = New TblDocumentos()
	Public PTransaccionG As TblTransacciones = New TblTransacciones()
	Public TransaccionFacturaE As Boolean
	Public PermitePagoPOS As Boolean = True
	Public ImprimiendoLote As Boolean = False
	Public ElimanandoDocumento As Boolean = False
	Public BolValidaFila As Boolean = False

	Public Sub New(ByVal PStrcaja As String, ByVal PIntTurno As Integer, ByVal Pstrtransaccion As String)
		'turno1 = pturno
		'idcaja = pidcaja
		InitializeComponent()
		CtrlForma = New Ctrl_DocumentosPos(Me)
		CtrlForma.StrCaja = PStrcaja
		CtrlForma.Intturno = PIntTurno
		CtrlForma.StrTransaccioninicial = Pstrtransaccion
	End Sub

	Private Sub FrmPtoVenta_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

		Try
			With DgrDetalle.GridView1
				If .FocusedColumn.FieldName = "Cantidad" Then
					If validarFila(1, CStr(.GetRowCellValue(.FocusedRowHandle, "Cantidad")), False) = False Then
						e.Cancel = True
						Exit Sub
					End If
				End If
			End With
		Catch ex As Exception

		End Try

		'[735933] 
		If Cl_VariablesGlobales.Usuario.UsuarioIni <> "" Then
			Cl_VariablesGlobales.Usuario.Nombre = Cl_VariablesGlobales.Usuario.Nombre.Replace(String.Format(" - (Cambió a: {0})", Cl_VariablesGlobales.Usuario.Usuario), "")
			Cl_VariablesGlobales.Usuario.Usuario = Cl_VariablesGlobales.Usuario.UsuarioIni
			Cl_VariablesGlobales.Usuario.UsuarioIni = ""
			Cl_Versiones.ActulizaPantalla()
		End If

		FuncionesPos.RegistrarOperacionSalidaCaja(CtrlForma.StrCaja, CtrlForma.Intturno)
		Salir()


	End Sub

	Private Sub FrmCaja_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		CtrlForma.LoadFormulario()
		TblTransaccion.TxtClave.Text = CtrlForma.StrTransaccioninicial
		TblTransaccion.Focus()
		TxtNeto.Width = 0
		FuncionesHardware.AbrirPuertoSerial()
		LblCaja.Text = "CAJA NRO: " & CtrlForma.StrCaja
		LblUsuario.Text = " USUARIO:  " & Cl_VariablesGlobales.Usuario.Nombre

	End Sub

#Region "Eventos Encabezado del Documento"

	Private Sub Transaccion_TeclaEnter(ByVal Sender As Object) Handles TblTransaccion.TeclaEnter
		Dim BolVisible As Boolean
		Try
			TxtDocumento.Enabled = True
			CtrlForma.ValidaTransaccion(True)
			DgrDetalle.MDefecto()
			TxtDocumento.Enabled = True
			TxtDocumento.Focus()
			TxtDocumento.SelectAll()
			DgrDetalle.Enabled = True
			Cl_VariablesGlobales.TipoTransaccion = Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntTipoDocumentoElectronico")

			BolVisible = IIf(PTransaccionG.IntTipoDocumentoElectronico = 2 Or PTransaccionG.IntTipoDocumentoElectronico = 3 Or PTransaccionG.IntTipoDocumentoElectronico = 8 Or PTransaccionG.IntTipoDocumentoElectronico = 9 Or PTransaccionG.IntTipoDocumentoElectronico = 11, True, False)

			'Se activan los campos para nota credito electronica
			TxtConceptosDIAN.Enabled = BolVisible
			TxtConceptosDIAN.Visible = BolVisible
			DocRef1.Visible = BolVisible
			TxtTransRef.Visible = BolVisible
			LblDocRef.Visible = BolVisible
			LblTrRef.Visible = BolVisible

			If PTransaccionG.IntControlUVT <> 0 Then
				BtnConvertirDoc.Visible = True
				BtnConvertirDoc.Enabled = False
			Else
				BtnConvertirDoc.Visible = False
			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	Private Sub Transaccion_RecibeFoco(ByVal sender As Object, ByVal e As System.EventArgs) Handles TblTransaccion.RecibeFoco
		TxtDocumento.Enabled = False
	End Sub


	'Private Sub Documento_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TxtDocumento.KeyDown
	'    If e.KeyCode = Keys.Up Or e.KeyCode = Keys.Down Then
	'        Try
	'            Dim Doc As Double
	'            Doc = CType(TxtDocumento.Text, Long)
	'            If e.KeyCode = Keys.Down Then
	'                Doc = Doc - 1
	'            End If
	'            If e.KeyCode = Keys.Up Then
	'                Doc = Doc + 1
	'            End If
	'            TxtDocumento1.Text = CType(Doc, String)
	'            CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento1.Text, False)
	'        Catch ex As Exception
	'        End Try
	'    End If
	'    If e.KeyCode = Keys.F8 Then

	'    End If
	'End Sub
#End Region

#Region "Eventos GridView-Detalle Documento"





	Private Sub GridView1_FocusedColumnChanged(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs)
		CtrlForma.CambiaColumna(e)
	End Sub

	'Private Sub GridView1_FocusedRowChanged(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles GridView1.FocusedRowChanged
	' CtrlForma.CambiaFila()
	'Dim c As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs = New DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs(GridView1.FocusedColumn, GridView1.FocusedColumn)
	'CtrlForma.CambiaColumna(c)
	'End Sub



	'Private Sub GridView1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles GridView1.KeyDown, Me.KeyDown
	'      Dim VTabla As String
	'      Dim PintCol As Integer = GridView1.FocusedRowHandle

	'        With GridView1
	'            Dim Pcampo As String
	'            If e.KeyCode = Keys.Delete And .OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True Then                '
	'                Dim Msg As String

	'                    If .SelectedRowsCount >= 1 Then
	'                        Msg = " Esta seguro de Eliminar la Fila Seleccionada?"
	'                    Else
	'                        Msg = " Esta seguro de Eliminar las " & .SelectedRowsCount & " Filas Seleccionadas?"
	'                    End If
	'                    If MessageBox.Show(Msg, "HGI", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) = DialogResult.Yes Then
	'                        .DeleteSelectedRows()
	'                        CtrlForma.CalculaValores()
	'                   End If

	'            End If
	'            If e.KeyCode = Keys.F4 Then
	'                PintCol = .FocusedColumn.AbsoluteIndex
	'                Pcampo = .FocusedColumn.FieldName
	'                Cl_VariablesGlobales.GStrDatoCombo = ""
	'                VTabla = .Columns(PintCol).Tag
	'                If VTabla <> "" Then
	'                    Cl_Funciones.LlamarFrmCombo(VTabla, "D", "", "", "", 0)
	'                Else
	'                    VTabla = ""
	'                End If
	'                Try
	'                    If Cl_VariablesGlobales.GStrDatoCombo <> "" Then
	'                        If Len(.GetRowCellValue(.FocusedRowHandle, .Columns.Item(0))) = 0 Then
	'                            .AddNewRow()
	'                        End If
	'                        .SetRowCellValue(.FocusedRowHandle, Pcampo, Cl_VariablesGlobales.GStrDatoCombo)
	'                    End If
	'                Catch ex As Exception
	'                    .SetRowCellValue(.FocusedRowHandle, Pcampo, Cl_VariablesGlobales.GStrDatoCombo)
	'                End Try
	'            End If
	'        End With

	'        Dim Valor As String = ""
	'        With Me.GridView1
	'            Try
	'                Valor = .GetRowCellValue(.FocusedRowHandle, .FocusedColumn)
	'            Catch ex As Exception
	'            End Try
	'        End With
	'    End Sub


	Private Sub GridView1_ValidatingEditor(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs)
		Dim VRespuesta As Boolean = True
		Dim VValor As String
		Dim VCampo As String
		Dim VColumna As Integer
		Dim VTabla As String
		Try
			VValor = e.Value.ToString
			VColumna = DgrDetalle.GridView1.FocusedColumn.AbsoluteIndex
			VCampo = DgrDetalle.GridView1.Columns(VColumna).FieldName
			VTabla = DgrDetalle.GridView1.Columns(VColumna).Tag
			VRespuesta = Cl_Funciones.ValidaRegistro(VTabla, VCampo, VValor, "", False, Cl_VariablesGlobales.BytPermiteDatoCeroDoc)
			If VValor = "*" Or VValor = "=" Then
				VRespuesta = True
			End If

			If VRespuesta = False Then
				e.Valid = False
			End If

		Catch ex As Exception
		End Try
	End Sub



#End Region

#Region "Eventos Botones"
	Private Sub CmdSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdSalir.Click

		'[735933]
		If Cl_VariablesGlobales.Usuario.UsuarioIni <> "" Then
			Cl_VariablesGlobales.Usuario.Nombre = Cl_VariablesGlobales.Usuario.Nombre.Replace(String.Format(" - (Cambió a: {0})", Cl_VariablesGlobales.Usuario.Usuario), "")
			Cl_VariablesGlobales.Usuario.Usuario = Cl_VariablesGlobales.Usuario.UsuarioIni
			Cl_VariablesGlobales.Usuario.UsuarioIni = ""
			Cl_Versiones.ActulizaPantalla()
		End If

		Salir()
		Me.Close()

	End Sub

	Private Sub CmdImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdImprimir.Click
		Try

			If TxtNeto.Text = 0 And Cl_FuncionesBD.GetDocumentoCampoInteger(TblTransaccion.TxtClave.Text, TxtDocumento.Text, "IntEstado") <> 2 Then
				Cl_FuncionesForms.MensajeAdvertencia("El total del documento no puede ser 0")
				Exit Sub
			End If

			CtrlForma.ImprimirDoc(0, "")
			CtrlForma.EstablecerFormatosTransaccion(2)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Private Sub CmdGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar.Click
		Dim nuevoDocumento As Double

		Try
			If Cl_FuncionesBD.ValidaConsecutivoDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, nuevoDocumento) = False Then
				If Cl_FuncionesBD.GetEmpresaCampoBoolean("IntTempxUsuario") And Cl_VariablesGlobales.IdAplicativo = 4 Then
					TblTransaccion.Focus()
				Else
					TxtDocumento.Focus()
					TxtDocumento.Text = nuevoDocumento
				End If

				Exit Sub

			End If

			If Cl_FuncionesBD.GetTerceroCampoInteger(TblTercero.TxtClave.Text, "IntTEstado") = 0 Then
				Cl_FuncionesForms.MensajeCritico("No se puede grabar el documento. " & vbCrLf & vbCrLf & "El Tercero " & TblTercero.TxtClave.Text & " esta inactivo.")
				Exit Sub
			End If

			CtrlForma.Grabar(True, False)
			CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
			If PTransaccionG.IntPuntoVenta = 1 And PTransaccionG.IntControlUVT > 0 Then
				Dim Mensaje As String = String.Empty
				Dim Respuesta As Integer = 0
				Cl_FuncionesDoc.ValidaTopeUVT(PTransaccionG.IntIdTransaccion, TxtDocumento.Text, Mensaje, Respuesta)

				If Respuesta = 1 Then
					Cl_FuncionesForms.MensajeCritico(Mensaje)
				ElseIf Respuesta = 2 Then
					Cl_FuncionesForms.MensajeCritico(Mensaje)
					CmdImprimir.Enabled = False
					CmdPago.Enabled = False
					PermitePagoPOS = False
				End If

				If Respuesta = 0 And PermitePagoPOS = False Then
					CmdImprimir.Enabled = True
					CmdPago.Enabled = True
					PermitePagoPOS = True
				End If

			End If

			'If Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntIngresoTicket") And Cl_FuncionesBD.GetDetalledocumentosRegistros(PTransaccionG.IntIdTransaccion, PDocumentoG.IntDocumento, "") = 0 Then
			'    System.Windows.Forms.SendKeys.Send("{F1}")
			'End If
			CmdImprimirLote.Visible = PTransaccionG.IntImpresionLote
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Private Sub CmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEliminar.Click
		CtrlForma.Eliminar()
		CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
		CtrlForma.CmdDet.ds = New DataSet()
		DgrDetalle.DataSource = New DataTable()
		CtrlForma.LoadFormulario()
	End Sub
	Private Sub CmdRetiro_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdRetiro.Click
		CtrlForma.RetiroParcialCaja()
	End Sub
	Private Sub CmdCerrarCaja_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCerrarCaja.Click
		CtrlForma.CierreCaja()
	End Sub
	Private Sub CmdEstadoCaja_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEstadoCaja1.Click
		CtrlForma.EstadoCaja()
	End Sub

	Private Sub CmdPago_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdPago.Click
		Try
			If TxtNeto.Text = 0 Then
				Cl_FuncionesForms.MensajeAdvertencia("El total del documento no puede ser 0")
				Exit Sub
			End If

			If CmdGrabar.Enabled Then
				'709436 - Si presenta inconsistencia al grabado no permite generar el pago
				If CtrlForma.Grabar(True, False) Then
					CtrlForma.PagoDocumento()
				End If
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

#End Region





	Private Sub HgiText1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TxtDocumento.KeyDown
		Dim Doc As Double

		Try
			If e.KeyCode = Keys.Up Or e.KeyCode = Keys.Down Then
				'CtrlForma.EstablecerFormato(0, True)
				Doc = CType(TxtDocumento.Text, Long)
				'Se valida que no se este eliminando el documento al oprimir la tecla enter en el documento
				If ElimanandoDocumento = False Then

					If e.KeyCode = Keys.Down Then
						Doc = Doc - 1
						CambioValor = False
					End If
					ElimanandoDocumento = False
				End If
				If e.KeyCode = Keys.Up Then
					Doc = Doc + 1
					CambioValor = False
				End If
				TxtDocumento.Text = CType(Doc, String)
				CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, False)
			End If
			'Proceso para  cargar documentos
			Select Case e.KeyCode
				Case Keys.F8
					If PTransaccionG.IntCargarF8 = 0 Then
						Cl_FuncionesForms.MensajeCritico("No Esta Permitido Cargar un Documento")
					Else
						Cl_Funciones.IniciarBarrarProgreso("Cargando Datos", True, False)
						'se valida si el documento ya fue sincronizado a la Dian
						If Cl_FuncionesBD.ValidaModificarDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text) Then
							'se valida si el boton de guardar esta activo
							If CmdGrabar.Enabled Then
								'se valida si  la transaccion maneja ensamble Para no realizar el proceso caso (639907)
								If PTransaccionG.IntManEnsamble Then
									'se valida si la transaccion de ensamble controla existencias para que no permita cargar el documento.
									Cl_Funciones.IniciarBarrarProgreso("[•] Procesando Documento", True, False)
									If Cl_FuncionesBD.GetTransaccionCampoInteger(PTransaccionG.IntTrEnsamble, "IntControlExistencias") >= 2 Then
										Cl_FuncionesForms.MensajeAdvierte("Las transacciones que manejan ensamble no se pueden cargar con F8")
										Exit Sub
									End If


								Else
									CargarDocumento(False)
								End If

							End If
						Else
							Cl_Funciones.PararBarraProgreso()
							Cl_FuncionesForms.MensajeAdvierte("El documento ya esta sincronizado en la DIAN")
						End If


					End If
					Cl_Funciones.PararBarraProgreso()
			End Select

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)

		End Try

	End Sub


	Public Sub CargarDocumento(ByVal ConvertirFE As Boolean)
		Dim Strsql As String
		Dim BTransaccion As String
		Dim BDocumento As Long
		Dim Registros As Double
		Dim Msg As String = ""
		Dim ValidacionDocumento As Boolean = False
		Dim PrStrTercero As String
		Dim StrProducto As String
		Dim StrLote As String
		Dim StrTalla As String
		Dim StrColor As String
		Dim StrUbicacion As String
		Dim StrBodega As String
		Dim PrIntCantidad As Double
		Dim PrIntvalorU As Double
		Dim PrPorDescuento As Double
		Dim PrStrSerie As String
		Dim PrStrSerie1 As String
		Dim PrStrSerie2 As String
		Dim PrStrSerie3 As String
		Dim IntFactor As Single
		Dim PDatFecha1 As Date
		Dim PDatFecha2 As Date
		Dim PbolInserta As Boolean
		Dim a As String = ""
		Dim StrDocRef As String
		Dim PintDocumento As Long
		Dim PstrSucursalDet As String
		Dim PstrCCostoDet As String
		Dim PstrSubCCostoDet As String
		Dim PintSaldo As Double
		Dim Vinculado As String
		Dim StrVendedor As String
		Dim StrDescripcion1 As String
		Dim StrUnidad As String
		Dim IntCantidadInv As Double
		Dim ControlExistencias As Byte
		Dim resultado As Respuesta
		Dim Productogratis As Boolean
		Dim ValorBaseImp As Double
		Dim ValorReteFuente As Double
		Dim IniciarBarraCarga As Boolean

		Try

			If Cl_VariablesGlobales.IdAplicativo < 23 And ConvertirFE = False Then
				BTransaccion = TblTransaccion.TxtClave.Text
				BDocumento = TxtDocumento.Text
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.CargarDocumento(BTransaccion, BDocumento, 1, "CARGAR DOCUMENTO")
			Else
				BTransaccion = PTransaccionG.IntIdTransaccion
				BDocumento = PDocumentoG.IntDocumento
			End If

			If BTransaccion <> "" Then
				'se valida si el documento existe
				Cl_Funciones.IniciarBarrarProgreso("[I] Copiando Documento", True, False)
				If Cl_FuncionesBD.ValidaDocumentoExista(TblTransaccion.TxtClave.Text, TxtDocumento.Text) = 0 Then
					CtrlForma.ProcesoConvertirFE = ConvertirFE
					Cl_Funciones.IniciarBarrarProgreso("[II] Copiando Documento", True, False)
					If CreaDoc(BTransaccion, BDocumento, False) Then
					End If
				Else
					Cl_Funciones.PararBarraProgreso()
					If ConvertirFE = False Then
						Cl_FuncionesForms.MensajeAdvierte("Documento ya Existe")
					Else
						'Throw New ApplicationException(String.Format("El Documento {0} en la Transacción {1} ya existe",TxtDocumento.Text,TblTransaccion.TxtClave.Text))
						Cl_FuncionesForms.MensajeCritico(String.Format("No fue Posible la conversion a Factura Electrónica, El Documento {0} en la Transacción {1} ya existe", TxtDocumento.Text, TblTransaccion.TxtClave.Text))
						Exit Sub
					End If
				End If

				Cl_Funciones.IniciarBarrarProgreso("[III] Copiando Documento", True, False)
				'se realiza consulta para validar si en el detalle del documento existen productos inactivos
				Strsql = "select Count(*) " & vbCrLf
				Strsql += "From TblDetalleDocumentos" & vbCrLf
				Strsql += "Inner Join Tblproductos on TblDetalleDocumentos.strproducto = tblProductos.StrIdProducto" & vbCrLf
				Strsql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				Strsql += "And IntTransaccion = '" & BTransaccion & "'" & vbCrLf
				Strsql += "AND IntDocumento = " & BDocumento & vbCrLf
				Strsql += "AND TblProductos.IntVigente = 0 " & vbCrLf
				Registros = Cl_FuncionesBD.EjecutaInstruccionRetorna1(Strsql, 1, True)
				'si hay productos inactivos se muestra el mensaje indicando que el documento no sera igual.
				If Registros > 0 Then
					Cl_Funciones.PararBarraProgreso()
					Cl_FuncionesForms.MensajeInforma("No es posible cargar todos los productos ya que algunos se encuentran inactivos, por lo que los totales del documento no serán iguales.")

				End If

				Cl_Funciones.IniciarBarrarProgreso("[IV] Copiando Documento", True, False)
				Strsql = "Select IntEmpresa" & vbCrLf
				Strsql += ",'" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
				Strsql += "," & CLng(TxtDocumento.Text) & vbCrLf
				Strsql += ",StrProducto,StrLote,StrTalla,StrColor,StrUbicacion,IntBodega,StrSerie,StrSerie1,StrSerie2,StrSerie3,IntCantidadDoc,IntCantidad,TblDetalleDocumentos.StrUnidad,IntFactor,IntValorUnitario,IntValorTotal,IntPorDescuento, IntDocRefD, DatFecha1,Datfecha2,StrSucursal,StrCCosto,StrSubCCosto,TblDetalleDocumentos.StrDescripcion1 as DetalleDoc,StrTercero,StrVinculado,StrVendedor,IntTipo,IntGratis,IntVlrBaseImpto, IntReteFte" & vbCrLf
				Strsql += "From TblDetalleDocumentos" & vbCrLf
				Strsql += "Inner Join Tblproductos on TblDetalleDocumentos.strproducto = tblProductos.StrIdProducto" & vbCrLf
				Strsql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				Strsql += "And IntTransaccion = '" & BTransaccion & "'" & vbCrLf
				Strsql += "AND IntDocumento = " & BDocumento & vbCrLf
				Strsql += "AND TblProductos.IntVigente = 1 " & vbCrLf
				Strsql += "Order by  IntId" & vbCrLf



				Dim Cmd As Cl_EjecutarSQL
				Dim Lector As DataTable
				Cmd = New Cl_EjecutarSQL(1)
				Lector = New DataTable
				Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
				Dim J As Integer
				If Lector.Rows.Count = 0 Then
					Cl_Funciones.PararBarraProgreso()
					Cl_FuncionesForms.MensajeSatisfactorio("El documento no tiene detalle")
				End If
				For J = 0 To Lector.Rows.Count - 1
					PbolInserta = True
					Try
						PintDocumento = TxtDocumento.Text
						StrProducto = Lector.Rows(J)("StrProducto")
						StrLote = Lector.Rows(J)("StrLote")
						StrTalla = Lector.Rows(J)("StrTalla")
						StrColor = Lector.Rows(J)("StrColor")
						StrUbicacion = Lector.Rows(J)("StrUbicacion")
						StrBodega = Lector.Rows(J)("IntBodega")
						IntFactor = Lector.Rows(J)("IntFactor")
						If PTransaccionG.IntIncrementaSerie Then
							PrStrSerie = Cl_FuncionesBD.GetDocumentoRegistros(TblTransaccion.TxtClave.Text, CLng(TxtDocumento.Text)) + 1
						Else
							PrStrSerie = Lector.Rows(J)("StrSerie")
						End If

						PrStrSerie1 = Lector.Rows(J)("StrSerie1")
						PrStrSerie2 = Lector.Rows(J)("StrSerie2")
						PrStrSerie3 = Lector.Rows(J)("StrSerie3")
						PrIntCantidad = Lector.Rows(J)("IntCantidadDoc")
						IntCantidadInv = Lector.Rows(J)("IntCantidad")
						StrUnidad = Lector.Rows(J)("StrUnidad")
						IntFactor = Lector.Rows(J)("IntFactor")
						PrIntvalorU = Lector.Rows(J)("IntValorUnitario")
						PrPorDescuento = Lector.Rows(J)("IntPorDescuento")
						StrDocRef = Lector.Rows(J)("IntDocRefD")
						PDatFecha1 = If(IsDate(Lector.Rows(J)("DatFecha1")), Lector.Rows(J)("DatFecha1"), Cl_VariablesGlobales.FechaNula)
						PDatFecha2 = If(IsDate(Lector.Rows(J)("DatFecha2")), Lector.Rows(J)("DatFecha2"), Cl_VariablesGlobales.FechaNula)
						PstrSucursalDet = Lector.Rows(J)("StrSucursal")
						PstrCCostoDet = Lector.Rows(J)("StrCCosto")
						PstrSubCCostoDet = Lector.Rows(J)("StrSubCCosto")
						Productogratis = Lector.Rows(J)("IntGratis")
						ValorBaseImp = Lector.Rows(J)("IntVlrBaseImpto")
						ValorReteFuente = Lector.Rows(J)("IntReteFte")
						Try
							PrStrTercero = Lector.Rows(J)("StrTercero")
						Catch ex As Exception
							PrStrTercero = ""
						End Try
						Vinculado = Lector.Rows(J)("StrVinculado")
						Try
							StrVendedor = Lector.Rows(J)("StrVendedor")
						Catch ex As Exception
							StrVendedor = ""
						End Try

						Try
							StrDescripcion1 = CStr(Lector.Rows(J)("DetalleDoc"))
						Catch ex As Exception
							StrDescripcion1 = ""
						End Try
						'se valida si la transaccion es salida o traslado
						If PTransaccionG.IntTipoTransaccion = 20 Or PTransaccionG.IntTipoTransaccion = 4 Then
							ControlExistencias = PTransaccionG.IntControlExistencias
							If Cl_FuncionesBD.GetProductoCampoByte(StrProducto, "IntKardex") = 0 Then
								ControlExistencias = 0
							End If
						End If

						'se controla si tiene bloqueo en el inventario
						If ControlExistencias = 2 And ConvertirFE = False Then
							'se valida el saldo de inventario para el producto
							Cl_Funciones.IniciarBarrarProgreso("[VI] Copiando Documento", True, False)
							PintSaldo = Cl_FuncionesBD.GetInventarioSaldo(StrProducto, StrLote, StrTalla, StrColor, StrBodega, "0", True, True, True, True)
							'se valida si el producto na maneja kardex
							If Cl_FuncionesBD.GetProductoCampoByte(StrProducto, "IntKardex") = 0 Then
								PintSaldo = PrIntCantidad
							End If
							If PintSaldo < PrIntCantidad Then
								a = "Saldo Inexistente para :" & vbCrLf
								a = a & "Producto " & StrProducto & vbCrLf
								a = a & "Saldo    " & PintSaldo & vbCrLf
								a = a & "Cantidad a insertar  " & PrIntCantidad & vbCrLf
								Cl_Funciones.PararBarraProgreso()
								Cl_FuncionesForms.MensajeCritico(a)
								PbolInserta = False
								IniciarBarraCarga = True
							End If
						End If

						If J = 0 Or IniciarBarraCarga = True Then
							Cl_Funciones.IniciarBarrarProgreso("[VII] Copiando Documento", True, False)
							IniciarBarraCarga = False
						End If

						'se valida si se guarda la linea
						If PbolInserta Then
							Cl_FuncionesDoc.CreaDetalleDocumentos(TblTransaccion.TxtClave.Text, TxtDocumento.Text, StrProducto, StrUnidad, StrLote, StrTalla, StrColor, StrDocRef, PrStrTercero, PrIntCantidad, IntCantidadInv, PrIntvalorU, PrStrSerie, PrStrSerie1, PrStrSerie2, PrStrSerie3, IntFactor, PDatFecha1, PDatFecha2, StrBodega, False, 0, PrPorDescuento, Vinculado, StrVendedor, PstrSucursalDet, PstrCCostoDet, PstrSubCCostoDet, 0, 0, StrDescripcion1, False, 1, Msg, False, Productogratis, ValorBaseImp, ValorReteFuente, StrUbicacion, ConvertirFE)

						End If



					Catch ex As Exception

					End Try


				Next

				'Se borra los detalles y el documento original POS
				If ConvertirFE = True Then
					Cl_Funciones.IniciarBarrarProgreso("[VIII] Copiando Documento", True, False)

					FuncionesBd.EliminaDocumento(BTransaccion, BDocumento, False)

					'Se obtiene el documento Creado
					PDocumentoG = New TblDocumentos
					Dim Doc As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentos", TblTransaccion.TxtClave.Text, TxtDocumento.Text)
					'convierte el DataTable al objeto
					PDocumentoG = Doc.DataTableToList(Of TblDocumentos)().FirstOrDefault()
					resultado = Cl_FuncionesGenerales.GrabarProcesosDocumento(PDocumentoG, PTransaccionG, 0, False, False, True, True, False, 0)

				End If

				'realiza los procesos del documento
				If Cl_VariablesGlobales.IdAplicativo < 23 And ConvertirFE = False Then
					Cl_Funciones.IniciarBarrarProgreso("[IX] Copiando Documento", True, False)
					CtrlForma.LoadObjetos(PDocumentoG, PTransaccionG)
					resultado = Cl_FuncionesGenerales.GrabarProcesosDocumento(PDocumentoG, PTransaccionG, 0, False, False, True, True, False, 0)
					If resultado.Mensaje = "Documento Grabado correctamente" Then
						Cl_Funciones.PararBarraProgreso()
						Cl_FuncionesForms.MensajeInforma("Detalle Documento Cargado")
					End If
				End If

			End If
			If Cl_VariablesGlobales.IdAplicativo < 23 And ConvertirFE = False Then
				Cl_Funciones.IniciarBarrarProgreso("[X] Finalizando...", True, False)
				CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
			End If
			Cl_Funciones.PararBarraProgreso()
		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
			If ConvertirFE = False Then
				Cl_Funciones.DesplegarError(ex)
			Else
				Throw ex
			End If

		End Try

	End Sub


	Private Function CreaDoc(ByVal BTransaccion As String, ByVal BDocumento As Long, ByVal BolPedido As Boolean) As Boolean
		Dim StrSql As String
		Dim Fecha As Date
		Dim Vence As Date
		Dim Plazo As Integer
		Dim Msg As String = ""
		Dim Tercero As String
		Dim partes() As String
		Dim Caja As String

		'[767498] Se agrega para que cuando se cargue un documento, guarde la caja actual.
		If LblCaja.Text <> String.Empty Or Not LblCaja.Text.Contains(":") Then
			partes = LblCaja.Text.Split(":"c)
			Caja = "'" & partes(1).Trim() & "'"
		Else
			Caja = "IntCaja"
		End If

		Try
			Select Case PTransaccionG.IntPlazoDoc
				Case 0
					Plazo = Cl_FuncionesBD.GetTerceroCampoInteger(Cl_FuncionesBD.GetDocumentoCampoString(BTransaccion, BDocumento, "StrTercero"), "IntPlazo")
				Case 1
					Plazo = Cl_FuncionesBD.GetDocumentoPlazo(BTransaccion, BDocumento)
				Case 2
					Plazo = 0
				Case Else
					Plazo = 0

			End Select



			Dim Creadocumento As Boolean
			If Cl_FuncionesBD.ValidaFechaPeriodo(Me, Date.Now.Date, False) = False Then
				Fecha = Cl_VariablesGlobales.FechaFinal
				Vence = Cl_VariablesGlobales.FechaFinal
			Else
				Fecha = Date.Now.Date
				Vence = Date.Now.Date
			End If
			Vence = Cl_FuncionesFecha.SumaFecha(Fecha, DateInterval.Day, Plazo)
			Creadocumento = True
			If PTransaccionG.IntEstado = 0 Then
				Cl_FuncionesForms.MensajeCritico("Transaccion Inactiva")
				Creadocumento = False
			End If

			Tercero = Cl_FuncionesBD.GetDocumentoCampoString(BTransaccion, BDocumento, "StrTercero")
			TblTercero.TxtClave.Text = Tercero
			Dim TblDependencia1 As New HgiComboTabla
			If Cl_FuncionesDoc.ValidarTercero(TblTercero, TblDependencia1, TblTransaccion.TxtClave.Text, DatFecha.EditValue, TryCast(TblTercero.TxtClave, BaseEdit), DxErrorProvider1) = 2 Then
				Creadocumento = False
				TblTercero.Focus()
			End If
			'If Cl_FuncionesBD.GetTerceroCampoByte(Tercero, "intTEstado") = 0 Then
			'Cl_FuncionesForms.MensajeCritico("Tercero Inactivo")
			'Creadocumento = False
			'End If



			If Creadocumento = True Then
				If PTransaccionG.IntManConsecutivo And TxtDocumento.EditValue = 0 Then
					TxtDocumento.EditValue = Cl_FuncionesBD.GetDocumentoConsecutivo(PTransaccionG.IntIdTransaccion) + 1
				End If

				StrSql = "Select IntEmpresa" & vbCrLf
				StrSql += ",'" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
				StrSql += "," & CLng(TxtDocumento.Text) & vbCrLf
				StrSql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrSql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
				StrSql += ",'" & Fecha.ToString(LibreriaGlobalHGInet.Funciones.Fecha.formato_fecha_hginet) & "'"
				StrSql += ",'" & Vence.ToString(LibreriaGlobalHGInet.Funciones.Fecha.formato_fecha_hginet) & "'"
				StrSql += ",'" & Plazo & "'"
				StrSql += ",StrFormaDePagoDian ,IntTranAux,IntDocRef, " & vbCrLf
				'Se valida si es llamado desde la creacion del pedido para que tome el numero del pedido
				If BolPedido Then
					StrSql += BDocumento & vbCrLf
				Else
					StrSql += "IntPedido" & vbCrLf
				End If
				StrSql += " ,StrTercero,StrDVendedor, IntBodega,IntBodegaDes,IntTurno,IntVinculado,StrTerceroAux,IntDependenciaAux,StrTransportador, StrReferencia , StrReferencia1 ,StrReferencia2 , StrReferencia3 , StrConceptoDocAdicional, StrSucursal , StrCCosto , StrSubCCosto,StrClase,StrMoneda,StrProductoP,StrLoteP,StrLocal,IntTipoDoc,StrTipoEvento," & Caja & ",IntCartera,IntCuotas,IntIntervaloCuotas,IntTotalesManual,StrObservaciones,IntValor, InTTotal,IntRetFte,IntRetIva, IntCostoAgregado, IntFletes,IntPorDescuento,DatFecha1,DatFecha2, DatFecha3, DatFecha4"
				StrSql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
				StrSql += ",'" & Date.Now.ToString(LibreriaGlobalHGInet.Funciones.Fecha.formato_fecha_hora) & "'" & vbCrLf
				StrSql += ",IntValorPar1" & vbCrLf
				StrSql += ",IntValorPar2" & vbCrLf
				StrSql += ",IntValorPar3" & vbCrLf
				StrSql += ",IntValorPar4" & vbCrLf
				StrSql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrSql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
				StrSql += ",StrParametroDoc" & vbCrLf
				StrSql += ",IntConceptoNotasDian" & vbCrLf
				StrSql += ",'" & 0 & "'" & vbCrLf
				StrSql += ",'" & 0 & "'" & vbCrLf
				StrSql += ",'" & 0 & "'" & vbCrLf
				StrSql += "From TblDocumentos" & vbCrLf
				StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += "And IntTransaccion = '" & BTransaccion & "'" & vbCrLf
				StrSql += "AND IntDocumento = " & BDocumento & vbCrLf


				'Creadocumento = Cl_FuncionesBD.TblDocumentosInsertar(StrSql, 1, Msg, Cl_VariablesGlobales.EmpresaActual, BTransaccion, BDocumento, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)
				Creadocumento = Cl_FuncionesBD.TblDocumentosInsertar(StrSql, 1, Msg, False, Cl_VariablesGlobales.EmpresaActual, TblTransaccion.TxtClave.EditValue, TxtDocumento.EditValue, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)
				Try
					Dim CmdDescuento = New Cl_EjecutarSQL()
					Dim dt As DataTable = New DataTable()
					Dim i As Integer
					StrSql = Cl_FuncionesBD.GetTblDescuentoFin(BTransaccion, BDocumento)
					dt = CmdDescuento.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

					If dt.Rows.Count > 0 Then
						For i = 0 To dt.Rows.Count - 1
							dt.Rows(i)("Fecha") = Cl_FuncionesFecha.SumaFecha(DatFecha.EditValue, DateInterval.Day, dt.Rows(i)("Dias"))
							Cl_FuncionesBD.CreaDescuentoFin(TblTransaccion.TxtClave.Text, CLng(TxtDocumento.Text), dt.Rows(i)("Fecha"), dt.Rows(i)("DescFin"), dt.Rows(i)("Cpto"), dt.Rows(i)("Dias"))
						Next
					End If
				Catch ex As Exception

				End Try
				If Creadocumento Then
					StrSql = "Update TblDocumentos" & vbCrLf
					StrSql += "Set DatVencimiento = DatFecha + TblTerceros.intPlazo" & vbCrLf
					StrSql += ",StrPlazo =  TblTerceros.intPlazo" & vbCrLf
					StrSql += "From TblDocumentos " & vbCrLf
					StrSql += "Inner Join TblTerceros On TblDocumentos.strtercero = tblTerceros.StrIdTercero" & vbCrLf
					StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					StrSql += "And IntTransaccion = '" & TblTransaccion.TxtClave.EditValue & "'" & vbCrLf
					StrSql += "AND IntDocumento = " & TxtDocumento.EditValue & vbCrLf
					StrSql += "And TblTerceros.intPlazo >0" & vbCrLf
					' Cl_Funciones.EjecutaInstruccion(StrSql, 1)

					CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
				Else
					CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
				End If

			End If
			Return Creadocumento
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Function

	Public Sub HgiText1_TeclaEnter(ByVal Sender As Object) Handles TxtDocumento.TeclaEnter
		Try
			CtrlForma.ValidaTransaccion(False)
			TxtDocumento.Enabled = True
			If PTransaccionG.IntPuntoVenta = True Then
				TxtDocumento.Focus()
				TxtDocumento.SelectAll()
			End If
			CtrlForma.EstablecerFormato(0, True)
			CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)

			'[737274] - Se agrega para eliminar el documento cuando no tiene nada en el detalle
			Dim TempxUsuario As Boolean = True

			If CmdGrabar.Enabled = True Then
				'Si maneja Temporales x Usuario se valida que el temporal si este asociado al usuario
				If CtrlForma.EmpresaG.intTempxUsuario Then
					TempxUsuario = Cl_FuncionesBD.ValidaTemporalxUsuario(TxtDocumento.EditValue, Cl_VariablesGlobales.Usuario.Usuario)
				End If
				'Se valida si el documento es temporal
				If Cl_FuncionesBD.GetPendienteDocumento(TxtDocumento.Text) = True Then
					'Se valida que el documento exista y que la tr no maneje CreaEncabezadoDoc
					If Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntCreaEncabezadoDoc") = False And Cl_FuncionesBD.ValidaDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text) Then
						'Se valida si el documento tiene registros en el detalle
						If Cl_FuncionesBD.RegistrosDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, Cl_VariablesGlobales.EmpresaActual) = 0 And TempxUsuario = True Then
							FuncionesBd.EliminaDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, False)
							TxtDocumento.Focus()
							ElimanandoDocumento = True
							System.Windows.Forms.SendKeys.Send("{ENTER}")
							Exit Sub
						End If
					End If
				End If
			End If

			TxtDocumento.Enabled = True
			DatFecha.Enabled = CmdGrabar.Enabled
			'Habilita impresión por lote
			CmdImprimirLote.Visible = PTransaccionG.IntImpresionLote
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Private Sub DgrDetalle_AtualizaFila(sender As Object, e As RowObjectEventArgs) Handles DgrDetalle.ActualizaFila
		If DgrDetalle.Valido = True Then
			CtrlForma.ActualizaFila(e)
		End If
	End Sub

	Private Sub DgrDetalle_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrDetalle.CambiaColumna
		CtrlForma.CambiaColumna(e)
	End Sub

	Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
		Try
			'Esta validacion se hace para que no se haga un bucle infinito cuando se cambia de fila desde el metodo de validarfila
			If BolValidaFila = True Then
				Exit Sub
			End If

			'Se valida el campo cantidad
			validarFila(1, DgrDetalle.GridView1.GetRowCellValue(e.PrevFocusedRowHandle, "Cantidad"), False, e)

			CtrlForma.CambiaFila()
			If PTransaccionG.IntPuntoVenta = 1 And PTransaccionG.IntControlUVT > 0 Then
				Dim Mensaje As String = String.Empty
				Dim Respuesta As Integer = 0
				Cl_FuncionesDoc.ValidaTopeUVT(PTransaccionG.IntIdTransaccion, TxtDocumento.Text, Mensaje, Respuesta, TxtSubTotal.Text)

				Select Case Respuesta
					Case 0
						BtnConvertirDoc.Enabled = False
					Case 1
						Cl_FuncionesForms.MensajeCritico(Mensaje)
						BtnConvertirDoc.Enabled = True
					Case 2
						Cl_FuncionesForms.MensajeCritico(Mensaje)
						CmdImprimir.Enabled = False
						CmdPago.Enabled = False
						PermitePagoPOS = False
						BtnConvertirDoc.Enabled = True
				End Select

				If Respuesta = 0 And PermitePagoPOS = False Then
					CmdImprimir.Enabled = True
					CmdPago.Enabled = True
					PermitePagoPOS = True
				End If

				If BtnConvertirDoc.Enabled = True And CmdGrabar.Enabled = False Then
					BtnConvertirDoc.Enabled = False
				End If
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub


	Private Sub DgrDetalle_Guardar(ByVal sender As Object) Handles DgrDetalle.Guardar
		Try
			CtrlForma.Grabar(False, True)
			CtrlForma.GuardarDet()
			With DgrDetalle.GridView1
				Dim Producto As String
				DgrDetalle.Refresh()
				With DgrDetalle.GridView1
					Try
						Producto = .GetRowCellValue(.FocusedRowHandle, "Producto")
					Catch ex As Exception
						Producto = ""
					End Try



				End With
				If Cl_VariablesGlobales.IntKardexAutomatico = 1 Then
					Dim ProcesoInv As New CL_FuncionesInv()
					ProcesoInv.GeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Producto, 1, 0, 0, 0, Me.DatFecha.EditValue, TblTransaccion.TxtClave.Text, Me.TxtDocumento.EditValue, 0, False)

				End If

			End With
		Catch ex As Exception

			Cl_Funciones.DesplegarError(ex)
		End Try
		'End If


	End Sub



	Private Sub DgrDetalle_TeclaFuncion(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DgrDetalle.TeclaFuncion, DgrDetalle.KeyDown, DgrDetalle.EditorKeyDown
		Try
			CtrlForma.ValidaTecla(e)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	Public Sub ValidarGrid(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrDetalle.ValidatingEditor
		Dim Respuesta As Byte = 0
		Dim PStrValor As String
		Dim Campo As String
		Dim PintColumna As Integer
		Dim Mensaje As String = ""

		Try
			'Cl_FuncionesDoc.GStrTransaccion = TblTransaccion.TxtClave.Text
			'Cl_FuncionesDoc.GStrTercero = TblTercero.TxtClave.Text
			'Cl_FuncionesDoc.GStrBodega = TblBodega.TxtClave.Text
			'Cl_FuncionesDoc.GDatFecha = DatFecha.EditValue
			'Cl_FuncionesDoc.GPorDescuento = TxtPorDescuento.EditValue


			Respuesta = 0
			PStrValor = e.Value
			If PStrValor Is Nothing Then
				Exit Sub
			End If
			PintColumna = DgrDetalle.GridView1.FocusedColumn.AbsoluteIndex
			Campo = DgrDetalle.GridView1.Columns(PintColumna).FieldName

			'si se realiza un cambio en las columnas, cambia la cantidad a cero
			If Campo.ToLower().Equals("producto") Or Campo.ToLower().Equals("bodega") Or Campo.ToLower().Equals("lote") Then

				With DgrDetalle.GridView1
					.SetRowCellValue(.FocusedRowHandle, "Cantidad", 0)
				End With

			End If

			'si se realiza un cambio en la columna cantidad envía el valor que tenía para cálculo de inventario
			If Campo.ToLower().Equals("cantidad") Then
				With DgrDetalle.GridView1
					Cl_FuncionesDoc.IntCantidadAnterior = .ActiveEditor.OldEditValue()
				End With
				Dim IntCantidad As Double = CDbl(DgrDetalle.GridView1.GetRowCellValue(DgrDetalle.GridView1.FocusedRowHandle, "Cantidad"))
				If IntCantidad <> CDbl(PStrValor) Then

					With DgrDetalle.GridView1
						.SetRowCellValue(.FocusedRowHandle, "Cantidad", CDbl(PStrValor))
					End With
				End If
			End If

			Cl_FuncionesDoc.ValidaCampos(DgrDetalle, CtrlForma.StrTransaccion, TxtDocumento.Text, TblTercero.TxtClave.Text, "0", TblBodega.TxtClave.Text, DatFecha.EditValue, Campo, Respuesta, Mensaje, PStrValor, False, True, True, TxtPorDescuento.EditValue, PTransaccionG, PDocumentoG)
			If Respuesta = 1 Then
				With DgrDetalle.GridView1
					.SetColumnError(.FocusedColumn, Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
				End With
			End If
			If Respuesta = 2 Then
				e.ErrorText = Mensaje
				e.Valid = False


			End If
			DgrDetalle.Valido = e.Valid
			'With DgrDetalle.GridView1
			'.SetRowCellValue(.FocusedRowHandle, Campo, PStrValor)
			'End With
			'CtrlForma.CalculaLosValores()
			DgrDetalle.ActualizoColumna = True
			'Se agrega validacion para que no haga calculos cuando aun no se tiene cantidad en el detalle
			'caso - 704583
			'
			'Se comenta esta sección del código para que en el POS no calcule 2 veces los valores por cada cambio de columna
			'Caso - [767478]
			'
			'Dim calcula_val As Boolean = True
			'If Campo.ToLower().Equals("producto") Or Campo.ToLowerInvariant().Equals("lote") Then
			'	calcula_val = False
			'ElseIf Campo.ToLower().Equals("cantidad") Then

			'	If PStrValor = 0 Or DgrDetalle.Valido = False Then
			'		calcula_val = False
			'	End If
			'End If
			'If calcula_val = True Then
			'	'CtrlForma.CalculaValores(CtrlForma.MBytManejaEnsamble)
			'End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Private Sub CmdCongelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCongelar.Click

	End Sub



	Private Sub CmdAbrirCajon_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdAbrirCajon.Click
		Cl_FuncionesBD.AbrirCajon(False)
	End Sub

	Private Sub TblTercero_Cambia(ByVal sender As Object, ByVal e As System.EventArgs) Handles TblTercero.Cambia, TblTercero.Cambia
		Cl_VariablesGlobales.TerceroActual = TblTercero.TxtClave.Text
	End Sub



	Private Sub TblTercero1_TeclaEnter(ByVal Sender As Object) Handles TblTercero.TeclaEnter

		'Obtiene el plazo del tercero.
		plazoTercero = Cl_FuncionesBD.GetTerceroCampoInteger(TblTercero.TxtClave.Text, "IntPlazo")

		If Cl_FuncionesBD.GetTerceroCampoByte(TblTercero.TxtClave.Text, "IntActualizaNombre") = 1 Then
			Dim MstrNombre As String
			MstrNombre = InputBox("Nombre del Tercero", "HGInet", Cl_FuncionesBD.GetTerceroCampoString(TblTercero.TxtClave.Text, "StrNombre"))
			Cl_FuncionesBD.SetTerceroCampoString(TblTercero.TxtClave.Text, "StrNombre", MstrNombre)
			TblTercero.CboDatos.Text = MstrNombre
		End If
		If CtrlForma.MbytVendedorUsr = 1 Then

			TblVendedor1.TxtClave.Text = Cl_VariablesGlobales.Usuario.Vendedor
		Else


			TblVendedor1.TxtClave.Text = Cl_FuncionesBD.GetTerceroVendedor(TblTercero.TxtClave.Text)
			TblVendedor1.TxtClave.SelectAll()
		End If


		If CtrlForma.GBytDescuento = 1 Then
			TxtPorDescuento.Text = Cl_FuncionesBD.GetTerceroCampoDouble(TblTercero.TxtClave.Text, "IntDescuento")
		End If

		Select Case PTransaccionG.IntPlazoDoc
			Case 0, 1
				FechaVence()
		End Select


	End Sub

	''' <summary>
	''' Calcula fecha de vencimiento de acuerdo al plazo del tercero.
	''' </summary>
	''' <relation>Utilidades</relation>
	''' <remarks></remarks>
	Private Sub FechaVence()
		Dim dias As Double
		Try
			dias = CType(plazoTercero, Double)
		Catch ex As Exception
			dias = 0
		End Try

		Try
			DatVence.Text = DateAdd(DateInterval.Day, dias, DatFecha.DateTime.Date)
		Catch ex As Exception

		End Try
	End Sub

	Private Sub ChkCartera_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkCartera.CheckedChanged
		Dim Dias As Integer
		Try


			Dias = Cl_FuncionesBD.GetTerceroCampoInteger(TblTercero.TxtClave.Text, "IntPlazo")
			DatVence.Visible = ChkCartera.Checked
			LblVence.Visible = ChkCartera.Checked

			If ChkCartera.Checked Then
				DatVence.EditValue = DateAdd(DateInterval.Day, Dias, DatFecha.EditValue)
			Else
				DatVence.EditValue = DatFecha.EditValue

			End If
		Catch ex As Exception

		End Try
	End Sub



	Private Sub DgrDetalle_Recalcula(ByVal sender As Object) Handles DgrDetalle.Recalcula
		CtrlForma.Recalcula(sender)
	End Sub

	Private Sub DgrDetalle_ValidateRow(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs) Handles DgrDetalle.ValidateRow

		If DgrDetalle.Valido = True Then

			CtrlForma.CalculaValores(CtrlForma.MBytManejaEnsamble)
		Else
			'e.Row(16)c
			'.SetRowCellValue(.FocusedRowHandle, "CantidadInv", 0)
			Dim PstrCampo As String = ""
			Dim PintColumna As Integer
			Try

				With DgrDetalle.GridView1
					PintColumna = .FocusedColumn.AbsoluteIndex
					PstrCampo = .Columns(PintColumna).FieldName

					If PstrCampo = "Cantidad" Then
						Exit Sub
					End If

					.SetRowCellValue(.FocusedRowHandle, "Cantidad", 0)
				End With

			Catch ex As Exception

			End Try
		End If
	End Sub
	Private Sub Salir()
		Try
			FuncionesHardware.CerrarPuertoSerial()
			FuncionesHardware = Nothing
		Catch ex As Exception

		End Try

		FuncionesPos.RegistrarOperacionSalidaCaja(CtrlForma.StrCaja, CtrlForma.Intturno)
		If TxtValor.EditValue = 0 Then
			If Cl_FuncionesBD.RegistrosDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, Cl_VariablesGlobales.EmpresaActual) = 0 Then
				FuncionesBd.EliminaDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, False)
			End If

		End If


	End Sub

	Private Sub CmdAnular_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdAnular.Click
		Try
			CtrlForma.Grabar(False, False)
			If FuncionesBd.AnulaDocumento(Me, TblTransaccion.TxtClave.Text, CDbl(TxtDocumento.Text), 1, True) Then
				CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, Val(TxtDocumento.Text), True)
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub



	Private Sub DgrDetalle_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DgrDetalle.Click


	End Sub

	Private Sub TblTercero_Load(sender As Object, e As EventArgs) Handles TblTercero.Load

	End Sub

	Private Sub TblTercero_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles TblTercero.Validating
		Dim TblDependencia As HgiComboTabla = New HgiComboTabla()
		TblDependencia.TxtClave.Text = "0"
		Cl_FuncionesDoc.ValidarTercero(TblTercero, TblDependencia, TblTransaccion.TxtClave.Text, DatFecha.EditValue, TryCast(TblTercero.TxtClave, BaseEdit), DxErrorProvider1)
	End Sub


	Private Sub Panel4_Paint(sender As Object, e As PaintEventArgs) Handles Panel4.Paint

	End Sub

	Private Sub TblBodega_Cambia(sender As Object, e As EventArgs) Handles TblBodega.Cambia
		Cl_VariablesGlobales.BodegaActual = TblBodega.TxtClave.Text
	End Sub

	Private Sub CmdRecaudos_Click(sender As Object, e As EventArgs) Handles CmdRecaudos.Click
		CtrlForma.Recaudos()
	End Sub

	Private Sub Dato_a_Textobx()
		Try
			escribir(StrDatoPuerto)
		Catch ex As Exception
		End Try

	End Sub
	Private Sub FuncionesHardware_RecibeDatoPuerto(sender As Object, e As EventArgs) Handles FuncionesHardware.RecibeDatoPuerto

		Try

			StrDatoPuerto = FuncionesHardware.LeerDato
			If DgrDetalle.SoloLecturaW = False Then
				escribir(StrDatoPuerto)
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Private Sub escribir(ByVal Palabra As String)
		Dim Retorno As String
		Dim RetornoVal As Double
		Dim Lectura As Byte

		Try


			If Me.DgrDetalle.InvokeRequired Then
				Dim DelegadoTextBox As New DelegadoPuertoPos(AddressOf Dato_a_Textobx)
				Me.Invoke(DelegadoTextBox)
			Else
				If Cl_FuncionesTexto.BuscaCaracter(Palabra, Cl_VariablesGlobales.PuertoBalanza.ComandoPesa) Then
					Lectura = 1
					Palabra = Cl_FuncionesTexto.ReemplazaCaracter(Palabra, Cl_VariablesGlobales.PuertoBalanza.ComandoPesa, "")
					Retorno = LTrim(RTrim(Palabra))

				Else
					Lectura = 0
					Palabra = Cl_FuncionesTexto.ReemplazaCaracter(Palabra, Cl_VariablesGlobales.PuertoBalanza.ComandoLector, "")
					Retorno = LTrim(RTrim(Palabra))

				End If

				With DgrDetalle.GridView1
					If .IsNewItemRow(.FocusedRowHandle) And Lectura = 0 Then
						If Agrego = False Then
							.AddNewRow()
							Agrego = True
						End If
					End If
					If Lectura = 1 Then
						RetornoVal = CtrlForma.GintSignoCantidad * CDbl(Retorno) / Cl_VariablesGlobales.PuertoBalanza.FactorPuerto
						'FuncionesHardware.EscribirPuertoSerial("S334" & vbCr)


						.SetRowCellValue(.FocusedRowHandle, "Cantidad", RetornoVal)
						System.Windows.Forms.SendKeys.Send("{ENTER}")
					Else
						.SetRowCellValue(.FocusedRowHandle, "Producto", Retorno)
						e = New DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs(Retorno)
						DgrDetalle.Validar(DgrDetalle.GridView1, e)
						If DgrDetalle.Valido Then
							System.Windows.Forms.SendKeys.Send("{ENTER}")
							System.Windows.Forms.SendKeys.Send("{ENTER}")
							Agrego = False
							'StrDato = "S334" & vbCr
							'FuncionesHardware.EscribirPuertoSerial1(StrDato)
						Else
							'Agrego = True
							'StrDato = "S339" & vbCr

							FuncionesHardware.EscribirPuertoSerial("S334" & vbCr)


						End If
					End If



				End With

			End If
		Catch ex As Exception
			'Cl_Funciones.DesplegarError(ex)

		End Try

	End Sub

	Private Sub TxtPorDescuento_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtPorDescuento.KeyDown
		If e.KeyCode = Keys.F5 Then
			If CmdGrabar.Enabled Then
				RecalculaDescuento(True)
			End If

		End If
		If e.KeyCode = Keys.F6 Then
			If CmdGrabar.Enabled Then
				RecalculaValorDescuento()
			End If
		End If

	End Sub

	Private Sub RecalculaDescuento(PMensaje As Boolean)
		Dim Strsql As String
		Dim BolEjecuta As Boolean
		Try
			BolEjecuta = False
			If PMensaje Then
				If CtrlForma.GbytValidaDescuento = 0 Then
					If MsgBox("Esta Seguro de Recalcular descuento a todos los productos", vbYesNo) = vbYes Then
						BolEjecuta = True
					End If
				Else
					Cl_FuncionesForms.MensajeCritico("El Parametro 'Valida descuento' de la transacción, no Permite el recálculo del descuento")
				End If
			Else
				BolEjecuta = True
			End If
			If BolEjecuta Then
				Strsql = "Update TblDetalleDocumentos" & vbCrLf
				Strsql += "Set IntPorDescuento = " & TxtPorDescuento.EditValue & vbCrLf
				Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				Strsql += "And IntTransaccion = '" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
				Strsql += "And IntDocumento = " & Val(TxtDocumento.Text) & vbCrLf
				Cl_Funciones.EjecutaInstruccion(Strsql, 1)
				CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, True)
				ActualizaDetalleDoc()
				CtrlForma.Grabar(False, False)
				CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, True)
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	Private Sub RecalculaValorDescuento()
		Dim IntValor As Double
		Dim IntTotalDocumento As Double = DgTotal.Text
		Dim Pordescuento As Double


		Try
			IntValor = CDbl(InputBox("Valor Descuento", "HGInet", 0))
			If IntValor >= 0 Then
				If MsgBox("Esta Seguro de Recalcular El Valor Del Descuento", vbYesNo) = vbYes Then
					Pordescuento = IntValor / IntTotalDocumento
					TxtPorDescuento.Text = Pordescuento
					RecalculaDescuento(False)
				End If
			Else
				Cl_FuncionesForms.MensajeCritico("Valor No Permitido")
			End If
		Catch ex As Exception

		End Try
	End Sub
	Sub ActualizaDetalleDoc()
		'CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
		Dim j As Integer
		For j = 0 To DgrDetalle.GridView1.RowCount - 1
			DgrDetalle.GridView1.FocusedRowHandle = j
			CtrlForma.CalculaValores(0)
			If Cl_FuncionesDoc.StrMensajeDescuento <> "" Then
				Cl_FuncionesForms.MensajeCriticoOk(Cl_FuncionesDoc.StrMensajeDescuento)
			End If
		Next


	End Sub

	Private Sub TblTercero_MostrarMaestro(sender As Object, e As KeyEventArgs) Handles TblTercero.MostrarMaestro
		If e.KeyCode = Keys.F11 Then
			Cl_VariablesGlobales.BolMuestraTerceroF11 = True
			CL_FuncionesFormulario.TblTercero_MostrarMaestro(TblTercero.TxtClave.Text)
			Cl_VariablesGlobales.BolMuestraTerceroF11 = False
		End If
	End Sub

	Private Sub DgrDetalle_MostrarMaestro(sender As Object, e As KeyEventArgs) Handles DgrDetalle.MostrarMaestro
		Dim PstrCampo As String = ""
		Dim PProducto As String = ""


		With DgrDetalle.GridView1
			Try
				PstrCampo = .FocusedColumn.FieldName
			Catch ex As Exception

			End Try

			Try
				PProducto = .GetRowCellValue(.FocusedRowHandle, "Producto")
			Catch ex As Exception
				PProducto = ""
			End Try
		End With

		Select Case LCase(PstrCampo)
			Case "producto"
				If e.KeyCode = Keys.F11 Then
					CL_FuncionesFormulario.TblProductos_MostrarMaestro(PProducto)
				End If
		End Select
	End Sub

	Public Sub TxtValorPar1_TeclaEnter()
		Dim respuesta As Boolean = False
		Dim valorOriginal As String = TxtValorPar1.Text
		Dim PorValor1 As Double
		Dim PValorPar1 As Double

		respuesta = Cl_FuncionesDoc.ValidarPorcentajeValor1(TblTransaccion.TxtClave.Text, TxtSubTotal.Text, TxtValorPar1.Text)

		If respuesta Then
			PorValor1 = Cl_FuncionesBD.GetTransaccionCampoDouble(TblTransaccion.TxtClave.Text, "IntPorValParametro1")
			Cl_FuncionesForms.MensajeCritico("El Valor ingresado sobrepasa el " & (PorValor1 * 100) & "% como porcentaje máximo permitido")
			PValorPar1 = TxtSubTotal.Text * PorValor1
			PValorPar1 = Math.Round(PValorPar1, Cl_VariablesGlobales.DecimalesValorAdmTot)
			TxtValorPar1.Text = PValorPar1
		End If

	End Sub

	Private Sub CmdComanda_Click(sender As Object, e As EventArgs) Handles CmdComanda.Click
		Try
			CtrlForma.EstablecerFormatosTransaccion(2, True)
			CtrlForma.EstablecerFormato(0, True)
			Cl_FuncionesForms.MensajeSatisfactorio("Se imprimió la Comanda satisfactoriamente")
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Private Sub TxtValorPar1_TeclaEnter_1(Sender As Object) Handles TxtValorPar1.TeclaEnter
		CambioValor = True
		TxtValorPar1_TeclaEnter()
		CtrlForma.Grabar(False, True)
	End Sub

	Private Sub LblNumDoc_Click(sender As Object, e As EventArgs) Handles LblNumDoc.Click
		Try
			TxtDocumento.Text = LblNumDoc.Text
			CtrlForma.HabilitarBotones(1, False)
			CmdDIAN.Enabled = False
			TxtDocumento.Focus()
		Catch ex As Exception

		End Try
	End Sub

	Private Sub CmdDIAN_Click(sender As Object, e As EventArgs) Handles CmdDIAN.Click
		Dim error_envio As Boolean = False
		Try
			'se envia el documento a grabar antes de ser enviado
			If CtrlForma.Grabar(True, False) Then
				'se envia al proceso de envio a la Dian.
				Cl_FuncionesGenerales.EnvioDocumentoDian(PTransaccionG, PDocumentoG, error_envio)
			End If

		Catch ex As Exception
			If ex.Message.Equals("La conversión del tipo 'DBNull' en el tipo 'String' no es válida.") Then
				Cl_FuncionesForms.MensajeCritico("Documento no enviado.")
			Else
				Cl_FuncionesForms.MensajeCritico(ex.Message)
			End If
			error_envio = True
		End Try
		HgiText1_TeclaEnter(0)

		If CtrlForma.ProcesoConvertirFE = True And error_envio = False Then
			Me.Close()
		End If
	End Sub

	Private Sub TblTransaccion_Leave(sender As Object, e As EventArgs) Handles TblTransaccion.Leave
		CtrlForma.HabilitarBotones(1, False)
	End Sub
	Private Sub DocRef1_KeyDown(sender As Object, e As KeyEventArgs) Handles DocRef1.KeyDown
		If e.KeyCode = Keys.F5 Then
			DocRef1.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(TxtTransRef.Text) + 1
		End If
	End Sub

	Private Sub DocRef1_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles DocRef1.Validating
		If CtrlForma.ValidaDocRef = False Then
			If DocRef1.EditValue <> 0 Then
				DocRef1.Focus()
			End If
		End If
	End Sub

	Private Sub TxtTransRef_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtTransRef.KeyDown
		If e.KeyCode = Keys.F5 Then
			DocRef1.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(TxtTransRef.Text) + 1
		End If

		If e.KeyCode = Keys.F4 Then
			Cl_Funciones.LlamarFrmCombo1a("TblTransaccionesDoc", "D", "", "", "", 0, 0)
			TxtTransRef.Text = 0

			If Cl_VariablesGlobales.GStrDatoCombo <> 0 Then
				TxtTransRef.Text = Cl_VariablesGlobales.GStrDatoCombo
				SendKeys.Send("{ENTER}")
			End If

		End If
	End Sub

	Private Sub TblVendedor1_Cambia(sender As Object, e As EventArgs) Handles TblVendedor1.Cambia
		Dim arrTexto() As String = LblCaja.Text.Split(":"c)
		TblVendedor1.CampoClave1 = arrTexto(1).Trim()
	End Sub
	Private Sub TblVendedor1_Enter(sender As Object, e As EventArgs) Handles TblVendedor1.Enter
		TblVendedor1.CampoDes = TblTransaccion.TxtClave.Text
	End Sub

	Private Sub TblVendedor1_Leave(sender As Object, e As EventArgs) Handles TblVendedor1.Leave
		Dim arrTexto() As String = LblCaja.Text.Split(":"c)

		If CType(Cl_FuncionesBD.GetTransaccionCampoInteger(TblTransaccion.TxtClave.Text, "IntVendedorPorCaja"), Boolean) = True Then
			If Cl_FuncionesBD.GetVendedorCaja(arrTexto(1).Trim(), TblVendedor1.TxtClave.Text) = Nothing Then
				Cl_FuncionesForms.MensajeCritico("Vendedor no asignado a la caja actual")
				TblVendedor1.TxtClave.Focus()
				TblVendedor1.TxtClave.Text = String.Empty
			End If
		End If
		TblVendedor1.CampoDes = ""
	End Sub

	Private Sub TblVendedor1_TeclaEnter(Sender As Object) Handles TblVendedor1.TeclaEnter
	End Sub

	Private Sub DatFecha_EditValueChanged(sender As Object, e As EventArgs) Handles DatFecha.EditValueChanged

		'711359 cuando cambian el valor de la fecha se hace cambio en la de vencimiento
		If PTransaccionG.IntPlazoDoc = 1 Then
			'Obtiene el plazo del tercero.
			plazoTercero = Cl_FuncionesBD.GetTerceroCampoInteger(TblTercero.TxtClave.Text, "IntPlazo")
			FechaVence()
		Else
			DatVence.EditValue = DatFecha.EditValue
		End If


	End Sub
	Private Sub BtnConvertirDoc_Click(sender As Object, e As EventArgs) Handles BtnConvertirDoc.Click
		Dim arrTexto() As String = LblCaja.Text.Split(":"c)

		CtrlForma.ProcesoConvertirFE = True

		Dim FrmConvertir As New FrmConvertirFE("", arrTexto(1).Trim(), CtrlForma.Intturno, Me.MdiParent, TxtDocumento.Text, TblTransaccion.TxtClave.Text)

		Dim Doc_origen As String = TxtDocumento.Text
		FrmConvertir.TblTransaccionFE.CampoClave1 = "#FE"
		FrmConvertir.FormOrigen = 1

		'Creacion del nuevo documento en BD y eliminacion del archivo original
		Try
			If PTransaccionG.StrTransaccionDef <> "0" Then
				FrmConvertir.TblTransaccionFE.TxtClave.Text = PTransaccionG.StrTransaccionDef
				FrmConvertir.CrearDocumento()
				If FrmConvertir.CerrarForm = True Then
					Exit Sub
				End If
			Else

				FrmConvertir.ShowDialog()

				If FrmConvertir.CerrarForm = True Then
					FrmConvertir.CerrarForm = False
					Exit Sub
				End If

			End If
		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(String.Format("No fue Posible la conversion del documento, Detalle - {0}", ex.Message))
			Exit Sub
		End Try

		'Se actualiza el formulario para poner de nuevo la info o llenarla manualmente
		CtrlForma.LoadFormulario()

		If PTransaccionG.IntCreaEncabezadoDoc = 1 Then

			If PTransaccionG.IntActualizaConsecutivo = False Then
				If PTransaccionG.IntManConsecutivo Then
					TxtDocumento.Text = CType(Cl_FuncionesBD.GetDocumentoConsecutivo(TblTransaccion.TxtClave.Text), String) + 1
				End If

			End If

			'Generar nuevo doc
			Dim StrVendedorDef As String = "0"
			'se valida si el vendedor es del usuario o toma el defecto de la tabla.
			If PTransaccionG.IntVendedorUsuario Then
				StrVendedorDef = Cl_VariablesGlobales.Usuario.Vendedor
			Else
				StrVendedorDef = Cl_FuncionesBD.GetTerceroVendedor(PTransaccionG.StrTerceroDef)
			End If

			Cl_FuncionesBD.CreaDocumento(0, 1, TblTransaccion.TxtClave.Text, TxtDocumento.Text, DatFecha.Text, DatVence.Text, PTransaccionG.StrFormaDePagoDef, "0", 0, 0, PTransaccionG.StrTerceroDef, "0", StrVendedorDef, 0, "0", "0", "0", "0", "0", PTransaccionG.StrSucursalesDef, PTransaccionG.StrCCostoDef, PTransaccionG.StrSubCCostoDef, "0", "0", "0", PTransaccionG.StrBodegaDef, PTransaccionG.StrBodegaDDef, 0, PTransaccionG.IntDefaultCartera, 1, 1, "", "0", Date.Now.Date, Date.Now.Date, PTransaccionG.StrClaseDef, "0", "0", "0", 0, Date.Now.Date, 0, "0", 0, 0, 0, 0, TxtPorDescuento.EditValue, 0, Cl_VariablesGlobales.NroEstacion, 0, 0, 0, 0, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, "0", Date.Now)

			CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, Val(TxtDocumento.Text), True)
		Else
			'CtrlForma.CargaConsecutivo()
			Transaccion_TeclaEnter(0)
			'Si el consecutivo que usa es diferente al que tenia antes de hacer la conversion le pone el mismo
			If Doc_origen <> TxtDocumento.Text Then
				TxtDocumento.Text = Doc_origen
			End If
			DgrDetalle.Enabled = False
			TxtDocumento.Enabled = True
			HgiText1_TeclaEnter(0)
			TxtDocumento.Focus()
		End If

		'Se abre el formulario con el documento convertido: 0 - Documento, 1 - POS
		If FrmConvertir.FormOrigen = 1 Then
			Dim FrmDocPos2 As New FrmDocumentosPos(arrTexto(1).Trim(), CtrlForma.Intturno, TblTransaccion.TxtClave.Text)
			FrmDocPos2.Show()

			FrmDocPos2.MdiParent = Cl_VariablesGlobales.FormaPpal 'FormPadre
			FrmDocPos2.TblTransaccion.TxtClave.Text = FrmConvertir.TblTransaccionFE.TxtClave.Text 'TblTransaccion.TxtClave.Text
			FrmDocPos2.TxtDocumento.Text = FrmConvertir.Documento.ToString()
			FrmDocPos2.HgiText1_TeclaEnter(0)
			FrmDocPos2.CtrlForma.ProcesoConvertirFE = True

			Dim Doc As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentos", FrmConvertir.TblTransaccionFE.TxtClave.Text, CInt(FrmConvertir.Documento))
			'convierte el DataTable al objeto
			FrmDocPos2.PDocumentoG = Doc.DataTableToList(Of TblDocumentos)().FirstOrDefault()
			FrmDocPos2.CtrlForma.LoadObjetos(FrmDocPos2.PDocumentoG, FrmDocPos2.PTransaccionG)
			'FrmDocPos2.CtrlForma.LeerDocumento(FrmConvertir.TblTransaccionFE.TxtClave.Text, CInt(FrmConvertir.Documento), True)
			FrmDocPos2.HgiText1_TeclaEnter(0)
			FrmDocPos2.CtrlForma.HabilitarBotones(2, True)

		Else
			Dim FrmDoc As New FrmDocumentos(FrmConvertir.TblTransaccionFE.TxtClave.Text, CLng(FrmConvertir.Documento))
			FrmDoc.Show()

			FrmDoc.MdiParent = Cl_VariablesGlobales.FormaPpal 'FormPadre
			FrmDoc.TblTransaccion.TxtClave.Text = FrmConvertir.TblTransaccionFE.TxtClave.Text 'TblTransaccion.TxtClave.Text
			FrmDoc.TxtDocumento.Text = FrmConvertir.Documento.ToString()
			FrmDoc.transaccion_TeclaEnter(0)
			FrmDoc.TxtDocumento.Text = FrmConvertir.Documento.ToString()
			FrmDoc.Documento_TeclaEnter(0)

			FrmDoc.CtrlForma.ProcesoConvertirFE = True

			FrmDoc.CtrlForma.LoadObjetos(FrmDoc.DocumentoG, FrmDoc.TransaccionG)
			FrmDoc.Documento_TeclaEnter(0)

		End If



	End Sub

	Private Sub TxtDocumento_EditValueChanged(sender As Object, e As EventArgs) Handles TxtDocumento.EditValueChanged
		Try
			CtrlForma.HabilitarBotones(1, False)
			BtnConvertirDoc.Enabled = CmdGrabar.Enabled
			CmdDIAN.Enabled = False
		Catch ex As Exception
		End Try
	End Sub

	Private Sub DgrDetalle_EditorKeyPress(sender As Object, e As KeyPressEventArgs) Handles DgrDetalle.EditorKeyPress
		Dim PstrCampo As String = ""
		Dim PintColumna As Integer
		Dim tecla As String = ""
		Try

			With DgrDetalle.GridView1
				PintColumna = .FocusedColumn.AbsoluteIndex
				PstrCampo = .Columns(PintColumna).FieldName
			End With

		Catch ex As Exception

		End Try

		If e.KeyChar = " " Then
			Select Case LCase(PstrCampo)
				Case "detalle", "fecha1", "fecha2", "Producto"
				Case Else
					e.KeyChar = " "
			End Select
		End If
	End Sub
	Private Sub TxtDocumento_KeyUp(sender As Object, e As KeyEventArgs) Handles TxtDocumento.KeyUp
		If e.KeyCode = Keys.Up Or e.KeyCode = Keys.Down Then
			DatFecha.Enabled = CmdGrabar.Enabled
		End If
	End Sub

	Private Sub CmdImprimirLote_Click(sender As Object, e As EventArgs) Handles CmdImprimirLote.Click
		Dim Docini As Integer
		Dim DocFin As Integer
		Dim Estado As Boolean = False
		Dim formatotmp As Integer = 0
		Dim NumRep As Byte = 0
		Dim NumCopias As Integer = 0
		Try
			ImprimiendoLote = True
			formatotmp = CtrlForma.IntFormato
			CtrlForma.IntFormato = PTransaccionG.IntFormatoFactura
			Docini = CInt(Me.TxtDocumento.Text)
			DocFin = CInt(Me.TxtDocumento.Text)
			Cl_VariablesGlobales.RutaDocumentos = Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos")
			Cl_FuncionesForms.RangoImpresionLote("IMPRESION POR LOTE", True, False, False, "", "", Docini, DocFin, Estado, CtrlForma.IntTipoFormato(NumRep), CtrlForma.Destino(NumRep), CtrlForma.IntFormato, CtrlForma.SolicitarImp(NumRep), Cl_VariablesGlobales.RutaDocumentos, False, "", False, TblTransaccion.TxtClave.Text)
			If Estado Then
				If formatotmp <> CtrlForma.IntFormato Then
					CtrlForma.EstablecerFormatoImpresion(NumRep, CtrlForma.IntFormato, False)
				End If

				'Proceso para la impresión de Stikers
				Dim Rows As New ArrayList()
				Dim i As Integer
				' adicina los registros seleccionados a la lista.
				For i = 0 To DgrDetalle.GridView1.SelectedRowsCount() - 1
					If (DgrDetalle.GridView1.GetSelectedRows()(i) >= 0) Then
						Rows.Add(DgrDetalle.GridView1.GetDataRow(DgrDetalle.GridView1.GetSelectedRows()(i)))
					End If
				Next
				' se valida el numero de copias del formato
				Try
					NumCopias = Cl_FuncionesBD.GetFormatoCampoInteger(CtrlForma.IntFormato, "IntNrCopias")
				Catch ex As Exception
					NumCopias = 1
				End Try
				'se valida que minimo tenga una copia 
				If NumCopias = 0 Then
					NumCopias = 1
				End If
				' realiza la impresion en lote  segun el numero de copias del formato
				For i = 0 To NumCopias - 1
					CtrlForma.ImprimirDocLote(NumRep, CInt(Docini), CInt(DocFin), "", Rows, CtrlForma.SolicitarImp(NumRep))
				Next
			End If
			CtrlForma.EstablecerFormato(NumRep, CtrlForma.IntFormato)
			CtrlForma.CargaConsecutivo()
			'ojo Vuelve a llamar el documento para aplicar los permisos
			CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)

			ImprimiendoLote = False
		Catch ex As Exception
			ImprimiendoLote = False
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Private Sub DgrDetalle_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles DgrDetalle.Validating
		Try
			With DgrDetalle.GridView1
				If .FocusedColumn.FieldName = "Cantidad" Then
					If validarFila(1, CStr(.GetRowCellValue(.FocusedRowHandle, "Cantidad")), True) = False Then
						Exit Sub
					End If
				End If
			End With
		Catch ex As Exception
		End Try
	End Sub

	Private Function validarFila(ByVal Tipo As Integer, ByVal valor As String, ByVal MuestraMensaje As Boolean, Optional ByVal fila As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs = Nothing)
		Dim campo As String
		Dim BolAlerta As Boolean = False
		Dim Mensaje As String = String.Empty
		Dim Respuesta As Boolean = True

		Try
			With DgrDetalle.GridView1

				campo = .FocusedColumn.FieldName

				Select Case Tipo
					Case 1
						Dim CantidadMinima As Double = PTransaccionG.IntCantidadMinima

						'Si el foco no esta en cantidad no se hace la validacion
						If campo <> "Cantidad" Then
							Return False
						End If

						'Se valida la cantidad minimia
						If valor < CantidadMinima Then
							'Se hace el cambia del foco a la fila que tenia el foco antes.
							If Not IsNothing(fila) Then
								Dim FilaAnterior As Integer = fila.PrevFocusedRowHandle

								If valor = Nothing Then
									'cuando el foco lo tiene la ultima fila en blanco, se cambia el foco a la ultima fila con contenido
									If fila.PrevFocusedRowHandle = -2147483647 Then
										FilaAnterior = .RowCount - 2
										If .GetRowCellValue(FilaAnterior, "Cantidad") >= CantidadMinima Then
											Return True
										End If
									Else
										Return False
									End If
								End If

								'Esta varaible de clase se pone en True para que no se quede en un ciclo eterno cambiando de fila
								BolValidaFila = True
								.FocusedRowHandle = FilaAnterior
								BolValidaFila = False
							End If

							If valor = Nothing Then
								Return False
							End If

							BolAlerta = True
							.FocusedColumn = .Columns("Cantidad")
							.ShowEditor()
							Mensaje = "La cantidad minima debe ser: " & CantidadMinima
							Respuesta = False
						Else
							MuestraMensaje = False
						End If
				End Select

				If BolAlerta = True Then
					.SetColumnError(.Columns("Cantidad"), Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical)
				Else
					DxErrorProvider1.ClearErrors()
				End If

				If MuestraMensaje Then
					Cl_FuncionesForms.MensajeCritico(Mensaje)
				End If
			End With
			Return Respuesta
		Catch ex As Exception
			Return False
		End Try
	End Function
	Public Sub FrmDocumentosPos_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
		'[735933] Actualiza los datos del formulario 
		LblUsuario.Text = " USUARIO:  " & Cl_VariablesGlobales.Usuario.Nombre
		If Cl_VariablesGlobales.Usuario.UsuarioIni <> "" Then
			CtrlForma.LoadFormulario()
			TblTransaccion.Focus()
		End If
	End Sub
End Class