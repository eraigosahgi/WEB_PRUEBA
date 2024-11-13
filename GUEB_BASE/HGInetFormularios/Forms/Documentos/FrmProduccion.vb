Option Explicit On
Imports FworkHgi
Imports HGInetControladores
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports System.Windows.Forms
Imports System.Text
Imports System.Drawing
Imports LibreriaValidacionesHGInet
Imports System.IO
Imports LibreriaGlobalHGInet.Funciones
Imports System.Threading
Imports HGIFe
Imports ConexionDatosHGInet

Public Class FrmProduccion
	Inherits DevExpress.XtraEditors.XtraForm
	Public FuncionesBd As New Cl_FuncionesBD(Me)
	Public Funciones As New Cl_Funciones(Me)
	Public Informe As New Cl_Informes(Me)
	Private CtrlForma As Ctrl_Produccion
	Public LectorDoc As BindingSource
	Public CmdDoc As Cl_EjecutarSQL
	Public CMDDocSumaCosto As Cl_EjecutarSQL
	Public CMDDocRestaCosto As Cl_EjecutarSQL
	Public CMDDetSumaCosto As Cl_EjecutarSQL
	Public CMDDetRestaCosto As Cl_EjecutarSQL
	Public DataSetDocumentosSuma As New DataSet()
	Public DataSetDocumentosResta As New DataSet()
	Public Ninforme As String
	Public ControlesActivar(4) As Cl_Versiones.ControlesHgi
	Public PcamposTab0 As Integer
	Public PcamposTab1 As Integer
	Public PcamposTab2 As Integer
	Public Pcampo1Tab0 As Object
	Public Pcampo1Tab1a As Object
	Public Pcampo1Tab2 As Object
	Public LokProducto1 As New HgiLoockup
	Public CambioValor As Boolean
	Public CambioDescuentoFinanciero As Boolean
	Friend CCosto As Object
	'Public IntTipoFormato As Integer
	Dim e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs
	Public Agrego As Boolean
	Public WithEvents FuncionesHardware As New Cl_FuncionesHardware(Cl_VariablesGlobales.PuertoBalanza)
	Public DocumentoG As ConexionDatosHGInet.TblDocumentos = New ConexionDatosHGInet.TblDocumentos()
	Public TransaccionG As ConexionDatosHGInet.TblTransacciones = New ConexionDatosHGInet.TblTransacciones()
	Public Permisos As CL_Permisos = New CL_Permisos()
	Delegate Sub DelegadoPuertoDoc()
	Dim StrDatoPuerto As String
	Dim POpcion As String
	Dim frm As Object = Nothing
	Public TransaccionFacturaE As Boolean
	Public ImprimiendoLote As Boolean = False
	Public TrdCalculavalores As Thread
	Public Shared Form1 As Form
	Public Shared Proceso As New Cl_FuncionesBD(Form1)
	Public Shared trdCargaSaldosPedidos As Thread = New Thread(DirectCast(Sub() Proceso.GeneraSaldosPedido(0, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 0, 0, False), ThreadStart))
	Dim Control As BaseEdit
	Dim DxErrorProvider2 As New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
	Dim GeneroAlerta As Boolean
	Dim EstadoGrids As Boolean
	Dim Espaciado As Integer
	Public Sub New()
		Me.Text = "Documentos"
		InitializeComponent()
		CtrlForma = New Ctrl_Produccion(Me)

	End Sub
	Public Sub New(ByVal PTransaccion As String, ByVal PDocumento As Long)
		Me.Text = "Documentos"
		InitializeComponent()
		CtrlForma = New Ctrl_Produccion(Me)
		DocumentoG.IntDocumento = PDocumento
		DocumentoG.IntTransaccion = PTransaccion

	End Sub

	Private Sub FrmDocumentos_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
		Salir()
	End Sub


	Private Sub FrmMControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

		Dim Navegar As New HgiNavegar
		Try

			Cl_FuncionesForms.CentrarForma(Me)
			Cl_FuncionesForms.RecorreControlesForma(Me, False, 1, Navegar)
			CtrlForma.BolCuotas = False
			TxtDocumento.Text = DocumentoG.IntDocumento
			TblTransaccion.TxtClave.Text = DocumentoG.IntTransaccion
			TblTransaccion.Focus()



			ControlesActivar(0).pcontrol = Me.CmdGrabar
			ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Editar
			ControlesActivar(1).pcontrol = Me.CmdImprimir
			ControlesActivar(1).popcion = Cl_Versiones.AccionFrm.Imprimir
			ControlesActivar(2).pcontrol = Me.CmdImprimirLote
			ControlesActivar(2).popcion = Cl_Versiones.AccionFrm.Imprimir
			ControlesActivar(3).pcontrol = Me.CmdEliminar
			ControlesActivar(3).popcion = Cl_Versiones.AccionFrm.Eliminar
			ControlesActivar(4).pcontrol = Me.CmdAnular
			ControlesActivar(4).popcion = Cl_Versiones.AccionFrm.Anular


			Select Case Cl_VariablesGlobales.IdAplicativo
				Case 1
					Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "10211")
				Case 4
					Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "40211")
				Case Else
					Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "10211")

			End Select

			'Colores por defecto fondos
			PanelDocumento.Appearance.Options.UseBackColor = True
			PanelDocumento.Appearance.BackColor = Cl_VariablesGlobales.ColorFondo1
			PanelDocumento.Appearance.BackColor2 = Cl_VariablesGlobales.ColorFondo2

			PanelBotones.Appearance.Options.UseBackColor = True
			PanelBotones.Appearance.BackColor = Cl_VariablesGlobales.ColorFondo1
			PanelBotones.Appearance.BackColor2 = Cl_VariablesGlobales.ColorFondo2

			'PanelTotales1.Appearance.Options.UseBackColor = True
			'PanelTotales1.Appearance.BackColor = Cl_VariablesGlobales.ColorFondo1
			'PanelTotales1.Appearance.BackColor2 = Cl_VariablesGlobales.ColorFondo2



			'CtrlForma.HabilitarCamposDocumento1(1, False)
			DgrDetalle.Dock = DockStyle.Fill
			DgrCuotas.Dock = DockStyle.Fill
			DgrDetalle.ListaValidacion = ({"Cantidad", "VrUnitario", "Sucursal", "CCosto", "SubCCosto", "Vendedor", "Tercero", "PDes", "VrDes"})

			TxtTotal.BorderStyle = Border3DStyle.Raised
			TxtTotal.Size = New Size(90, 25)

			DgrSuma.ContextMenuStrip = ContextMenuStrip2()
			DgrResta.ContextMenuStrip = ContextMenuStrip3()

			'MessageBox.Show(CmdGestion.Enabled)
			DatFecha.EditValue = Date.Now.Date
			Cl_FuncionesDoc.StrValidaSerie = Cl_FuncionesBD.GetEmpresaCampoString("StrValidaSerie")
			Cl_FuncionesDoc.StrValidaSerie1 = Cl_FuncionesBD.GetEmpresaCampoString("StrValidaSerie1")
			Cl_FuncionesDoc.StrValidaSerie2 = Cl_FuncionesBD.GetEmpresaCampoString("StrValidaSerie2")
			Cl_FuncionesDoc.StrValidaSerie3 = Cl_FuncionesBD.GetEmpresaCampoString("StrValidaSerie3")



			FuncionesHardware.AbrirPuertoSerial()
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)

		End Try


	End Sub

	Private Sub FrmDocumentos_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
		'CtrlForma.guardarDoc()
		'CtrlForma.GuardarDet()
	End Sub

	Public Sub TblTransaccion_CambiaCodigo(ByVal Sender As Object) Handles TblTransaccion.CambiaCodigo
		Try


			Dim Transacciones As String
			Transacciones = Cl_Versiones.PermisosExtras(1, 0, 0)
			If Transacciones <> "NO" Then
				Cl_Versiones.ActivarOpcionesxTransaccion(ControlesActivar, TblTransaccion.TxtClave.Text)
			End If
			CtrlForma.HabilitarCamposDocumento(2, False, True)


		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub


	Public Sub transaccion_TeclaEnter(ByVal Sender As Object) Handles TblTransaccion.TeclaEnter
		Try


			CtrlForma.ValidaTransaccion(True)
			DgrDetalle.MDefecto()
			TxtDocumento.Focus()
			TxtDocumento.SelectAll()



			Cl_VariablesGlobales.TipoTransaccion = Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntTipoDocumentoElectronico")

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Private Sub DgrDetalle_AtualizaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.RowObjectEventArgs) Handles DgrDetalle.ActualizaFila
		Try
			CtrlForma.ActualizaFila(e)

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Private Sub DgrDetalle_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrDetalle.CambiaColumna
		Try

			CtrlForma.CambiaColumna(e)

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
		Try
			CtrlForma.CambiaFila()

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Public Sub ValidarGrid(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrDetalle.ValidatingEditor
		Dim Respuesta1 As Byte = 0
		Dim PStrValor As String
		Dim PstrCampo As String
		Dim PintColumna As Integer
		Dim Mensaje As String = ""

		Dim Valida As Byte = CtrlForma.GbytValidaDescuento

		Try
			'Cl_FuncionesDoc.GStrTransaccion = TblTransaccion.TxtClave.Text
			'Cl_FuncionesDoc.GStrTercero = TblTercero.TxtClave.Text
			'Cl_FuncionesDoc.GStrBodega = TblBodega.TxtClave.Text
			'Cl_FuncionesDoc.GDatFecha = DatFecha.EditValue
			'Cl_FuncionesDoc.GPorDescuento = TxtPorDescuento.EditValue


			Respuesta1 = 0
			Try
				PStrValor = e.Value
			Catch ex As Exception
				PStrValor = Nothing
			End Try

			If PStrValor Is Nothing Then
				Exit Sub
			End If
			PintColumna = DgrDetalle.GridView1.FocusedColumn.AbsoluteIndex
			PstrCampo = DgrDetalle.GridView1.Columns(PintColumna).FieldName
			'Cl_FuncionesDoc.ValidaCampos(DgrDetalle, Campo, Respuesta, Mensaje, PStrValor, False, True, True)


			If PstrCampo.ToLower().Equals("producto") Then
				Dim valor As String
				With DgrDetalle.GridView1
					valor = .ActiveEditor.EditValue()
				End With
				Cl_FuncionesDoc.HabilitaPrecioUnitario(DgrDetalle, CtrlForma.IntValorUnitarioTr, valor)
			End If

			If CtrlForma.MintTipoTransaccion = 20 Then
				If PstrCampo.ToLower().Equals("producto") Or PstrCampo.ToLower().Equals("bodega") Or PstrCampo.ToLower().Equals("lote") Then
					With DgrDetalle.GridView1
						.SetRowCellValue(.FocusedRowHandle, "Cantidad", 0)
					End With

				End If
			End If

			'si se realiza un cambio en la columna cantidad envía el valor que tenía para cálculo de inventario
			If PstrCampo.ToLower().Equals("cantidad") Then
				With DgrDetalle.GridView1
					Cl_FuncionesDoc.IntCantidadAnterior = .ActiveEditor.OldEditValue()
				End With
			End If
			If TransaccionG.IntTipoDocumentoElectronico <> 6 Then
				Cl_FuncionesDoc.ValidaCampos(DgrDetalle, CtrlForma.StrTransaccion, TxtDocumento.Text, TblTercero.TxtClave.Text, TblDependencia1.TxtClave.Text, TblBodega.TxtClave.Text, DatFecha.EditValue, PstrCampo, Respuesta1, Mensaje, PStrValor, True, True, True, 0, TransaccionG, DocumentoG)

			End If

			If Respuesta1 = 1 Then
				With DgrDetalle.GridView1
					.SetColumnError(.FocusedColumn, Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
				End With
			End If
			'se valida la respuesta si es 1 alerta, 2 bloqueo 
			Select Case Respuesta1
				Case 1
					'si es 1 se valida si ya antes genero la alerta para que haga la pausa si ya la genero no la genera nuevamente
					If GeneroAlerta Then
						GeneroAlerta = False
					Else
						e.ErrorText = Mensaje
						e.Valid = False
						GeneroAlerta = True
					End If

				Case 2
					e.ErrorText = Mensaje
					e.Valid = False
			End Select
			DgrDetalle.Valido = e.Valid
			' Ojo Se quita por caso 296396
			'If Respuesta1 = 0 Then
			'e.ErrorText = ""
			'e.Valid = True
			'End If
			DgrDetalle.ActualizoColumna = True
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Private Sub Documento_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TxtDocumento.KeyDown

		Try
			'se valida si el documento esta en blanco para que no se ejecute ningun proceso
			If TxtDocumento.Text = "" Then
				TxtDocumento.Focus()
				Exit Sub
			End If

			If e.KeyCode = Keys.Up Or e.KeyCode = Keys.Down Then

				Dim Doc As Double
				Doc = CType(TxtDocumento.EditValue, Long)
				'Doc = TxtDocumento.EditValue
				If e.KeyCode = Keys.Down Then
					Doc = Doc - 1
					CambioValor = False
				End If
				If e.KeyCode = Keys.Up Then
					Doc = Doc + 1
					CambioValor = False
				End If
				TxtDocumento.Text = CType(Doc, String)
				'TxtDocumento_EditValueChanged.EditValue = Doc
				CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, False)
				'Valida si la transacción maneja Lista de chequeo
				If TransaccionG.IntManLista Then
					CtrlForma.CambiaFila()
				End If
				ActivaTabTransaccon()
				CtrlForma.LoadObjetos(DocumentoG, TransaccionG)
			End If

			Select Case e.KeyCode

				Case Keys.F6
					Dim FrmValidacionDocumento As Form = Nothing
					FrmValidacionDocumento = New FrmValidacionDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue)
					FrmValidacionDocumento.ShowDialog()


				Case Keys.F7
					CtrlForma.ProcesoGrabar(DocumentoG, TransaccionG)
					Dim ruta As Boolean = False
					frm = New FrmFacturaE(ruta, TblTransaccion.TxtClave.Text)
					If ruta = True Then
						frm.MdiParent = Cl_VariablesGlobales.FormaPpal
						frm.Show()
					End If


					'            If Cl_FuncionesForms.MensajeOkCancelar("Está a punto de enviar  a la DIAN  los documentos pendientes por sincronizar.Desea Continuar  con el proceso? ") = Windows.Forms.DialogResult.OK Then
					'	Select Case CtrlForma.FacturacionE()
					'		Case "OK"
					'			Cl_FuncionesForms.MensajeSatisfactorio("Se han sincronizado exitasamente los documentos.")
					'		Case "sindatos"
					'			Cl_FuncionesForms.MensajeSatisfactorio("No se encontraron documentos pendientes para sincronizar.")
					'		Case "Error"
					'			Cl_FuncionesForms.MensajeSatisfactorio("No se Sincronizaron algunos documentos.")
					'	End Select

					'End If
				Case Keys.F8
					If TransaccionG.IntCargarF8 = 0 Then
						Cl_FuncionesForms.MensajeCritico("No Esta Permitido Cargar un Documento")
					Else
						'se valida si el documento ya fue sincronizado a la Dian
						If Cl_FuncionesBD.ValidaModificarDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text) Then
							'se valida si el boton de guardar esta activo
							If CmdGrabar.Enabled Then
								'se valida si  la transaccion maneja ensamble Para no realizar el proceso caso (639907)
								If TransaccionG.IntManEnsamble Then
									'se valida si la transaccion de ensamble controla existencias para que no permita cargar el documento.
									If Cl_FuncionesBD.GetTransaccionCampoInteger(TransaccionG.IntTrEnsamble, "IntControlExistencias") >= 2 Then
										Cl_FuncionesForms.MensajeAdvierte("Las transacciones que manejan ensamble no se pueden cargar con F8")
										Exit Sub
									Else
										CargarDocumento()
									End If


								Else
									CargarDocumento()
								End If

							End If
						Else
							Cl_FuncionesForms.MensajeAdvierte("El documento ya esta sincronizado en la DIAN")
						End If


					End If
				Case Keys.F9
					If CmdGrabar.Enabled And Cl_FuncionesBD.ValidaModificarDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text) Then
						CargarPedido()
					End If
				Case Keys.F11
					RegrabarDocumentos()


				Case Else

			End Select


		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	Public Sub leer(ByVal Sender As Object)
		Documento_TeclaEnter(Sender)
	End Sub

	Public Sub Documento_TeclaEnter(ByVal Sender As Object) Handles TxtDocumento.TeclaEnter
		Try
			'se valida si el numero del documento esta en blanco para que no se ejecute ninguna accion
			If TxtDocumento.Text = "" Then
				TxtDocumento.Focus()
				Exit Sub
			End If
			'Valida primero la configuración de la transacción
			CtrlForma.ValidaTransaccion(False)
			'Carga los datos del documento
			If TxtDocumento.Text = "" Then
				Exit Sub
			Else
				CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
			End If
			ActivaTabTransaccon()

			CtrlForma.LoadObjetos(DocumentoG, TransaccionG)


		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Private Sub Tercero_Cambia(ByVal sender As Object, ByVal e As System.EventArgs) Handles TblTercero.Cambia
		TblDependencia1.TxtClave.Text = "0"
		'se asigna el tercero a la variable global
		Cl_VariablesGlobales.StrTerceroDocumento = TblTercero.TxtClave.Text
		TblDependencia1.CampoClave1 = TblTercero.TxtClave.Text
		'CtrlForma.MuestraTexto()
		Cl_VariablesGlobales.TerceroActual = TblTercero.TxtClave.Text
		'CargaVinculados()

	End Sub

	Private Sub Tercero_TeclaEnter(ByVal Sender As Object) Handles TblTercero.TeclaEnter
		Try

			If Cl_FuncionesBD.GetTerceroCampoByte(TblTercero.TxtClave.Text, "IntActualizaNombre") = 1 Then

				Dim MstrNombre As String
				MstrNombre = InputBox("Nombre del Tercero", "HGInet", Cl_FuncionesBD.GetTerceroCampoString(TblTercero.TxtClave.Text, "StrNombre"))
				Cl_FuncionesBD.SetTerceroCampoString(TblTercero.TxtClave.Text, "StrNombre", MstrNombre)
				TblTercero.CboDatos.Text = MstrNombre
			End If
			CargaVinculados()

			If TransaccionG.IntObservacionTercero = 1 Then
				Observaciones.EditValue = Cl_FuncionesBD.GetTerceroCampoString(TblTercero.TxtClave.Text, "StrOtrosDatos")
			End If



		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Private Sub CmdImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdImprimir.Click
		Try

			CtrlForma.ImprimirDoc(0, "")
			CtrlForma.EstablecerFormatosTransaccion(2)
			CtrlForma.CargaConsecutivo(1)
			'ojo Vuelve a llamar el documento para aplicar los permisos
			CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	Private Sub TxtCuotas_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs)
		Me.TabEncabezado1.SelectedTabPage = Me.TabEncabezado1.TabPages.Item(1)
	End Sub

	'Private Sub xVence_TeclaEnter(ByVal Sender As Object) Handles DatVence.TeclaEnter
	'    Try
	'        TxtPlazo1.Text = DateDiff(DateInterval.Day, DatFecha.DateTime.Date, DatVence.DateTime.Date)
	'    Catch ex As Exception

	'    End Try

	'End Sub

	Private Sub TxtPlazo_TeclaEnter(ByVal Sender As Object)
		FechaVence()

	End Sub

	Private Sub DgrCuotas_Guardar(ByVal sender As Object) Handles DgrCuotas.Guardar
		Cl_FuncionesGenerales.GuardarCuotas(CtrlForma.CmdCuotas)

	End Sub
	Private Sub DgrDetalle_Guardar(ByVal sender As Object) Handles DgrDetalle.Guardar
		Try

			CtrlForma.LoadObjetos(DocumentoG, TransaccionG)
			If CtrlForma.ValidacionGrabar(Cl_FuncionesGenerales.GuardarDet(True, CtrlForma.CmdDet, CtrlForma.PProductoAnt, DocumentoG, TransaccionG, CambioValor, CtrlForma.BolExiste, 0, CtrlForma.CmdCuotas, CtrlForma.IntFormato)) = True Then



			End If

			TxtTotal.Text = DocumentoG.IntTotal
			TxtValorPar1.Text = DocumentoG.IntValorPar1
			TxtValorPar2.Text = DocumentoG.IntValorPar2
			TxtValorPar3.Text = DocumentoG.IntValorPar3
			TxtValorPar4.Text = DocumentoG.IntValorPar4


			With DgrDetalle.GridView1
				Try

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

						Cl_FuncionesGenerales.TrdGeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Producto, TblTransaccion.TxtClave.Text, Me.TxtDocumento.EditValue, 1, DatFecha.EditValue)
						'Dim ProcesoInv As New CL_FuncionesInv()
						'ProcesoInv.KardexDocumento(TblTransaccion.TxtClave.Text, Me.TxtDocumento.EditValue, Me.DatFecha.EditValue, False)
						'ProcesoInv.GeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Producto, 0, 0, 0, 0, Me.DatFecha.EditValue, TblTransaccion.TxtClave.Text, Me.TxtDocumento.EditValue, 0, False)

					End If


				Catch ex As Exception
					Cl_Funciones.DesplegarError(ex)
				End Try
				'End If
			End With
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Private Sub DgrDetalle_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DgrCuotas.KeyDown, DgrCuotas.EditorKeyDown, DgrDetalle.KeyDown, DgrDetalle.EditorKeyDown
		Try
			Cl_VariablesGlobales.StrTransaccionActual = TblTransaccion.TxtClave.Text
			CtrlForma.ValidaTecla(e)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Sub


	Private Sub CmdGrabar_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar.Click
		Try
			'se realiza validacion si la transacion controla existencias
			If (TransaccionG.IntControlExistencias = 2 Or TransaccionG.IntControlExistencias = 3) And (TransaccionG.IntTipoTransaccion = 20 Or TransaccionG.IntTipoTransaccion = 4) Then

				Try

					Control = TblBodega.TxtClave
					DxErrorProvider2.SetError(Control, "")
					DxErrorProvider2.SetIconAlignment(Control, ErrorIconAlignment.BottomRight)

					If Cl_FuncionesBD.GetDocumentoRegistros(TblTransaccion.TxtClave.Text, TxtDocumento.Text) > 0 And DocumentoG.IntBodega <> TblBodega.TxtClave.Text Then
						DxErrorProvider2.SetError(Control, "No se permite cambiar la bodega, el movimiento de la transaccion es salida", ErrorType.Critical)
						Control.Focus()
						Exit Sub
					End If
				Catch ex As Exception

				End Try
				'se valida si existen registros, de ser asi no se permite cambiar la bodega.


			End If

			If CtrlForma.ProcesoGrabar(DocumentoG, TransaccionG) Then

				CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)

				If TransaccionG.IntControlPeriodo Then

					TrdGeneraSaldospedidos()
				End If
			End If
			GC.Collect()
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	Public Shared Sub TrdGeneraSaldospedidos()
		Cl_Versiones.EstablecerConfiguracionRegional()
		If trdCargaSaldosPedidos.ThreadState = Threading.ThreadState.Unstarted Or trdCargaSaldosPedidos.ThreadState = Threading.ThreadState.Aborted Or trdCargaSaldosPedidos.ThreadState = Threading.ThreadState.Stopped Then
			trdCargaSaldosPedidos = New Thread(DirectCast(Sub() Proceso.GeneraSaldosPedido(0, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 0, 0, False), ThreadStart))
			trdCargaSaldosPedidos.IsBackground = True
			trdCargaSaldosPedidos.Start()
		End If


	End Sub

	Private Sub CmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEliminar.Click
		Try
			If CtrlForma.dtCasos.Rows.Count > 0 Then
				Cl_FuncionesForms.MensajeCritico("El documento no se puede eliminar por que tiene un caso asociado.")
				Exit Sub
			End If
			If Cl_FuncionesBD.ValidaModificarDocumento(TblTransaccion.TxtClave.Text, CDbl(TxtDocumento.Text)) Then

				If FuncionesBd.EliminaDocumento(TblTransaccion.TxtClave.Text, CDbl(TxtDocumento.Text), True) Then
					CtrlForma.LeerDetalle(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
					TxtDocumento.Focus()
					TblTransaccion.Focus()
				End If
			Else
				Cl_FuncionesForms.MensajeCritico("Este documento ya fue sincronizado a Facturación Electrónica.")
				CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)

			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub



	Private Sub CargarDocumento()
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

		Try

			If Cl_VariablesGlobales.IdAplicativo < 23 Then
				BTransaccion = TblTransaccion.TxtClave.Text
				BDocumento = TxtDocumento.Text
				Cl_FuncionesForms.CargarDocumento(BTransaccion, BDocumento, 1, "CARGAR DOCUMENTO")
			Else
				BTransaccion = TransaccionG.IntIdTransaccion
				BDocumento = DocumentoG.IntDocumento
			End If

			If BTransaccion <> "" Then
				'se valida si el documento existe
				If Cl_FuncionesBD.ValidaDocumentoExista(TblTransaccion.TxtClave.Text, TxtDocumento.Text) = 0 Then
					If CreaDoc(BTransaccion, BDocumento, False) Then
					End If
				Else
					Cl_FuncionesForms.MensajeAdvierte("Documento ya Existe")
				End If


				'se realiza consulta para validar si en el detalle del documento existen productos inactivos
				Strsql = "Select Count(*) " & vbCrLf
				Strsql += "From TblDetalleDocumentos" & vbCrLf
				Strsql += "Inner Join Tblproductos On TblDetalleDocumentos.strproducto = tblProductos.StrIdProducto" & vbCrLf
				Strsql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				Strsql += "And IntTransaccion = '" & BTransaccion & "'" & vbCrLf
				Strsql += "AND IntDocumento = " & BDocumento & vbCrLf
				Strsql += "AND TblProductos.IntVigente = 0 " & vbCrLf
				Registros = Cl_FuncionesBD.EjecutaInstruccionRetorna1(Strsql, 1, True)
				'si hay productos inactivos se muestra el mensaje indicando que el documento no sera igual.
				If Registros > 0 Then
					Cl_FuncionesForms.MensajeInforma("No es posible cargar todos los productos ya que algunos se encuentran inactivos, por lo que los totales del documento no serán iguales.")

				End If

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
						If TransaccionG.IntIncrementaSerie Then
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
						If TransaccionG.IntTipoTransaccion = 20 Or TransaccionG.IntTipoTransaccion = 4 Then
							ControlExistencias = TransaccionG.IntControlExistencias
							If Cl_FuncionesBD.GetProductoCampoByte(StrProducto, "IntKardex") = 0 Then
								ControlExistencias = 0
							End If
						End If
						'se controla si tiene bloqueo en el inventario
						If ControlExistencias = 2 Then
							'se valida el saldo de inventario para el producto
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
								Cl_FuncionesForms.MensajeCritico(a)
								PbolInserta = False
							End If
						End If

						If (TransaccionG.IntControlExistencias = 3) Then
							Dim Respuesta As Byte
							Dim Pmensaje As String = ""

							Respuesta = Cl_FuncionesDoc.ValidaCantidad(TransaccionG.IntIdTransaccion, TransaccionG.IntMensajeMAx, TransaccionG.IntMensajeMin, TransaccionG.IntTipoTransaccion, TransaccionG.IntControlExistencias, TransaccionG.IntManEnsamble, StrProducto, StrUnidad, StrLote, StrTalla, StrColor, StrBodega, Respuesta, Pmensaje, PrIntCantidad, TransaccionG.IntCantidadMinima, "0")
							If Respuesta <> 0 Then
								Cl_FuncionesForms.MensajeCritico(Pmensaje)
								PbolInserta = False
							End If
						End If

						'se valida si se guarda la linea
						If PbolInserta Then
							Cl_FuncionesDoc.CreaDetalleDocumentos(TblTransaccion.TxtClave.Text, TxtDocumento.Text, StrProducto, StrUnidad, StrLote, StrTalla, StrColor, StrDocRef, PrStrTercero, PrIntCantidad, IntCantidadInv, PrIntvalorU, PrStrSerie, PrStrSerie1, PrStrSerie2, PrStrSerie3, IntFactor, PDatFecha1, PDatFecha2, StrBodega, False, 0, PrPorDescuento, Vinculado, StrVendedor, PstrSucursalDet, PstrCCostoDet, PstrSubCCostoDet, 0, 0, StrDescripcion1, False, 1, Msg, False, Productogratis, ValorBaseImp, ValorReteFuente, StrUbicacion)
						End If



					Catch ex As Exception

					End Try


				Next


				'realiza los procesos del documento
				If Cl_VariablesGlobales.IdAplicativo < 23 Then
					CtrlForma.LoadObjetos(DocumentoG, TransaccionG)
					resultado = Cl_FuncionesGenerales.GrabarProcesosDocumento(DocumentoG, TransaccionG, 0, False, False, True, True, False, 0)
					If resultado.Mensaje = "Documento Grabado correctamente" Then
						Cl_FuncionesForms.MensajeInforma("Detalle Documento Cargado")
					End If
				End If

			End If
			If Cl_VariablesGlobales.IdAplicativo < 23 Then
				CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	Private Sub CargarPedido()
		Dim BTransaccion As String
		Dim BDocumento As Long
		Dim Cargo As Boolean = True
		Try
			BTransaccion = TransaccionG.IntTransaccionPedido

			Dim ValidaPedidos As Boolean = False

			If Cl_VariablesGlobales.IdAplicativo <> 23 Then 'Si es happgi, debe ingresar a cargar estos datos
				BDocumento = Cl_FuncionesBD.GetDocumentoConsecutivo(BTransaccion)
				Cl_FuncionesForms.CargarDocumento(BTransaccion, BDocumento, 1, "CARGAR PEDIDO")
			Else
				BDocumento = CboPedido.Text
			End If

			'Valida si la transaccion de pedidos tiene el parametro de gestion
			If Cl_FuncionesBD.GetTransaccionCampoByte(TransaccionG.IntTransaccionPedido, "IntGestionPedidos") = 1 Then
				'se valida si el pedido tiene gestion en 1, esta activo el parametro de gestion y el tipo de pedido es descarga o cancelacion.
				'para poder descargar el pedido.
				If ValidarPedido(BTransaccion, BDocumento) >= "1" And TransaccionG.IntTipoPedido = 3 Or TransaccionG.IntTipoPedido = 2 Then
					ValidaPedidos = True
				Else
					MsgBox("El Pedido aun no ha sido gestionado", vbOK)
					Cargo = False
				End If
			Else
				ValidaPedidos = True
			End If

			'Validación de documento referencia
			If TransaccionG.IntValidaDocRef = 1 Then
				Dim j As Long
				j = Cl_FuncionesBD.ValidaDocumentoReferencia(BTransaccion, TblTercero.TxtClave.Text, BDocumento, Cl_FuncionesBD.GetDocumentoCampoInteger(BTransaccion, BDocumento, "IntDocRef"))
				If j > 0 Then
					Cl_FuncionesForms.MensajeCritico("Documento Referencia ya existe para este tercero   Nro. " & j)
					ValidaPedidos = False
				End If
			End If

			If ValidaPedidos = True Then
				If BTransaccion <> "" Then
					If CreaDoc(BTransaccion, BDocumento, True) Then
						CboPedido.Text = BDocumento
						If Cl_VariablesGlobales.IdAplicativo = 1 Or Cl_VariablesGlobales.IdAplicativo = 4 Then
							CtrlForma.LoadObjetos(DocumentoG, TransaccionG)
							If CtrlForma.ValidacionGrabar(Cl_FuncionesGenerales.Grabar(True, True, CtrlForma.PProductoAnt, DocumentoG, TransaccionG, CambioValor, CtrlForma.BolExiste, 0, Nothing, CtrlForma.CmdCuotas, False, CtrlForma.IntFormato, Me, TransaccionFacturaE)) = False Then
								Exit Sub
							End If
						End If
						CargarDetallePedido(TblTransaccion.TxtClave.Text, TxtDocumento.Text, BTransaccion, 0)
						'asigna el valor 1 en el campo impresiones de la transacción de pedidos
						Cl_FuncionesBD.SetDocumentoCampoInteger(BTransaccion, BDocumento, "Impresiones", Cl_FuncionesBD.GetDocumentoCampoInteger(BTransaccion, BDocumento, "Impresiones") + 1)
					Else
						Cargo = False
					End If

				End If
			End If
			If Cargo Then


				''Solo debe hacer este proceso para Admin y POS
				If Cl_VariablesGlobales.IdAplicativo = 1 Or Cl_VariablesGlobales.IdAplicativo = 4 Then
					'se captura doc y tr para abrie nuevamente el formulario caso 611095
					Dim docIni As Integer = TxtDocumento.Text
					transaccion_TeclaEnter(Me)
					'se asigna nuevamente el numero al docuemento.
					TxtDocumento.Text = docIni
					Documento_TeclaEnter(Me)

				End If

			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Private Function CreaDoc(ByVal BTransaccion As String, ByVal BDocumento As Long, ByVal BolPedido As Boolean) As Boolean
		Dim StrSql As String
		Dim Fecha As Date
		Dim Vence As Date
		Dim Plazo As Integer
		Dim Msg As String = ""
		Dim Tercero As String


		Try
			Select Case CtrlForma.MBytPlazoDoc1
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
			If TransaccionG.IntEstado = 0 Then
				Cl_FuncionesForms.MensajeCritico("Transaccion Inactiva")
				Creadocumento = False
			End If

			Tercero = Cl_FuncionesBD.GetDocumentoCampoString(BTransaccion, BDocumento, "StrTercero")
			TblTercero.TxtClave.Text = Tercero
			If Cl_FuncionesDoc.ValidarTercero(TblTercero, TblDependencia1, TblTransaccion.TxtClave.Text, DatFecha.EditValue, TryCast(TblTercero.TxtClave, BaseEdit), DxErrorProvider) = 2 Then
				Creadocumento = False
				TblTercero.Focus()
			End If
			'If Cl_FuncionesBD.GetTerceroCampoByte(Tercero, "intTEstado") = 0 Then
			'Cl_FuncionesForms.MensajeCritico("Tercero Inactivo")
			'Creadocumento = False
			'End If



			If Creadocumento = True Then
				If TransaccionG.IntManConsecutivo And TxtDocumento.EditValue = 0 Then
					TxtDocumento.EditValue = Cl_FuncionesBD.GetDocumentoConsecutivo(TransaccionG.IntIdTransaccion) + 1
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
				StrSql += " ,StrTercero,StrDVendedor, IntBodega,IntBodegaDes,IntTurno,IntVinculado,StrTerceroAux,IntDependenciaAux,StrTransportador, StrReferencia , StrReferencia1 ,StrReferencia2 , StrReferencia3 , StrConceptoDocAdicional, StrSucursal , StrCCosto , StrSubCCosto,StrClase,StrMoneda,StrProductoP,StrLoteP,StrLocal,IntTipoDoc,StrTipoEvento,IntCaja,IntCartera,IntCuotas,IntIntervaloCuotas,IntTotalesManual,StrObservaciones,IntValor, InTTotal,IntRetFte,IntRetIva, IntCostoAgregado, IntFletes,IntPorDescuento,DatFecha1,DatFecha2, DatFecha3, DatFecha4"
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

	Private Sub CmdImprimirLote_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdImprimirLote.Click
		Dim Docini As Integer
		Dim DocFin As Integer
		Dim Estado As Boolean = False
		Dim formatotmp As Integer = 0
		Dim NumRep As Byte = 0
		Dim NumCopias As Integer = 0
		Try
			ImprimiendoLote = True
			formatotmp = CtrlForma.IntFormato
			CtrlForma.IntFormato = TransaccionG.IntFormatoFactura
			Docini = CInt(Me.TxtDocumento.Text)
			DocFin = CInt(Me.TxtDocumento.Text)
			Cl_VariablesGlobales.RutaDocumentos = Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos")
			Cl_FuncionesForms.RangoImpresionLote("IMPRESION POR LOTE", True, False, False, "", "", Docini, DocFin, Estado, CtrlForma.IntTipoFormato(NumRep), CtrlForma.Destino(NumRep), CtrlForma.IntFormato, CtrlForma.SolicitarImp(NumRep), Cl_VariablesGlobales.RutaDocumentos, False, "")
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
			CtrlForma.CargaConsecutivo(1)
			'ojo Vuelve a llamar el documento para aplicar los permisos
			CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)

			ImprimiendoLote = False
		Catch ex As Exception
			ImprimiendoLote = False
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Sub
	Private Sub RegrabarDocumentos()
		Dim Docini As Integer
		Dim DocFin As Integer
		Dim Estado As Boolean = False
		Dim Procesos As Boolean = False
		Dim Detalle As Boolean = False
		Dim ReprocesarCompraElectronica As Boolean = False
		Dim I As Long
		Dim NumRep As Byte = 0
		Dim TxtCompraElectronica As String
		Try
			'se valida si es compta electronica
			If TransaccionG.IntTipoDocumentoElectronico = 6 Then
				TxtCompraElectronica = "Reprocesar Doc Electrónico"
			Else
				TxtCompraElectronica = ""
			End If

			Docini = CInt(Me.TxtDocumento.Text)
			DocFin = CInt(Me.TxtDocumento.Text)
			Cl_FuncionesForms.RangoImpresionLote("REGRABAR DOCUMENTOS", False, Procesos, Detalle, "Proceso", "Detalle", Docini, DocFin, Estado, CtrlForma.IntTipoFormato(NumRep), CtrlForma.Destino(NumRep), CtrlForma.IntFormato, CtrlForma.SolicitarImp(NumRep), "", ReprocesarCompraElectronica, TxtCompraElectronica)
			If Docini > 0 Then


				For I = Docini To DocFin

					TxtDocumento.Text = CType(I, String)
					'Application.DoEvents()
					'TxtDocumento.EditValue = i

					CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)

					If Cl_FuncionesBD.ValidaDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text) Then
						If Detalle Then
							ActualizaDetalleDoc()
							'Cl_FuncionesBD.ActualizaDetalleDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, False, CtrlForma.GBolIvaIncluido)
						End If
						CtrlForma.LoadObjetos(DocumentoG, TransaccionG)
						If CtrlForma.ValidacionGrabar(Cl_FuncionesGenerales.Grabar(Procesos, False, CtrlForma.PProductoAnt, DocumentoG, TransaccionG, CambioValor, CtrlForma.BolExiste, 0, CtrlForma.CmdDet, CtrlForma.CmdCuotas, False, CtrlForma.IntFormato, Me, TransaccionFacturaE)) Then
							'    i += 1
						Else

							If Cl_FuncionesForms.MensajeOkCancelar("Documento No Actualizado") = DialogResult.Cancel Then
								I = DocFin
							End If

						End If
					Else

					End If


				Next I
				CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub


	Private Sub EnterFecha() Handles DatFecha.TeclaEnter
		FechaVence()


	End Sub

	Private Sub Pedido_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CboPedido.KeyDown

		Pedido_Compartido_KeyDown(CboPedido.Properties.ReadOnly, TransaccionG.IntTransaccionPedido, CboPedido.Text, e.KeyCode, TransaccionG.IntTipoPedido, TblTransaccion.TxtClave.Text, TxtDocumento.Text, TblTercero.TxtClave.Text, TransaccionFacturaE, TblBodega.TxtClave.Text)

		'sE DEBE ELIMINAR ESTE CODIGO LUEGO DE HACER LAS PRUEBAS COMPLETAS ENTRE CARGA DE PEDIDOS DE HAPPGI Y ERP
		'Dim ValidacionDocumento As Boolean = False
		'Dim Condicion As String
		'If CboPedido.Properties.ReadOnly = False Then
		'	Condicion = "WHERE IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		'	Condicion += "And IntTransaccion = '" & TransaccionG.IntTransaccionPedido & "'" & vbCrLf
		'	Condicion += "And IntDocumento= " & CboPedido.Text
		'	'If e.KeyCode = Keys.F8 Then
		'	'CargarDetallePedido(TblTransaccion.TxtClave.Text, TxtDocumento.Text, Cl_FuncionesBD.GetTransaccionCampoString(TblTransaccion.TxtClave.Text, "intTransaccionPedido"))
		'	'End If

		'	Select Case e.KeyCode
		'		Case Keys.F8

		'			'Valida si la transaccion de pedidos tiene el parametro de gestion
		'			If Cl_FuncionesBD.GetTransaccionCampoByte(TransaccionG.IntTransaccionPedido, "IntGestionPedidos") = 1 Then
		'				'se valida si el pedido tiene gestion en 1, esta activo el parametro de gestion y el tipo de pedido es descarga o cancelacion.
		'				'para poder descargar el pedido.
		'				If ValidarPedido(TransaccionG.IntTransaccionPedido, CboPedido.Text) = "1" And (TransaccionG.IntTipoPedido = 3 Or TransaccionG.IntTipoPedido = 2) Then
		'					ValidacionDocumento = True
		'				Else
		'					MsgBox("El Pedido aun no ha sido gestionado", vbOK)
		'				End If
		'			Else
		'				ValidacionDocumento = True
		'			End If

		'			If ValidacionDocumento = True Then
		'				'se valida si el parametro esta activo que controla descargar pedidos por tercero.
		'				If Cl_VariablesGlobales.PedidosSoloTercero Then
		'					'Se valida que el tercero del pedido sea igual al tercero de documento
		'					If Cl_FuncionesBD.GetCampoTablaString("TblDocumentos", "StrTercero", Condicion) = TblTercero.TxtClave.Text Then

		'						CargarDetallePedido(TblTransaccion.TxtClave.Text, TxtDocumento.Text, TransaccionG.IntTransaccionPedido, 0)
		'						'asigna el valor 1 en el campo impresiones de la transacción de pedidos
		'						Cl_FuncionesBD.SetDocumentoCampoInteger(TransaccionG.IntTransaccionPedido, CboPedido.Text, "Impresiones", Cl_FuncionesBD.GetDocumentoCampoInteger(TransaccionG.IntTransaccionPedido, CboPedido.Text, "Impresiones") + 1)
		'						'actualiza los valores del detalle con el recalculo segun la paramatrizacion de la transaccion
		'						If TransaccionFacturaE Then
		'							ActualizaDetalleDoc()
		'						End If
		'					Else
		'						Cl_FuncionesForms.MensajeAdvertencia("El Pedido no pertenece al tercero.")
		'					End If
		'				Else
		'					CargarDetallePedido(TblTransaccion.TxtClave.Text, TxtDocumento.Text, TransaccionG.IntTransaccionPedido, 0)
		'					'asigna el valor 1 en el campo impresiones de la transacción de pedidos
		'					Cl_FuncionesBD.SetDocumentoCampoInteger(TransaccionG.IntTransaccionPedido, CboPedido.Text, "Impresiones", Cl_FuncionesBD.GetDocumentoCampoInteger(TransaccionG.IntTransaccionPedido, CboPedido.Text, "Impresiones") + 1)
		'					'actualiza los valores del detalle con el recalculo segun la paramatrizacion de la transaccion
		'					If TransaccionFacturaE Then
		'						ActualizaDetalleDoc()
		'					End If
		'				End If


		'			End If

		'		Case Keys.F9
		'			CargarDetallePedido(TblTransaccion.TxtClave.Text, TxtDocumento.Text, TransaccionG.IntTransaccionPedido, 1)


		'		Case Keys.F10

		'			CargarDetallePedido(TblTransaccion.TxtClave.Text, TxtDocumento.Text, TransaccionG.IntTransaccionPedido, 2)

		'		Case Keys.F11
		'			ActualizarDocumentoPedidoDetalle()
		'	End Select


		'End If
	End Sub
	''' <summary>
	''' Evento KeyDown del campo pedido
	''' se pasa a una función ya que se necesita usar desde el ERP y Happgi
	''' </summary>
	''' <param name="CboPedido_ReadOnly">CboPedido.Properties.ReadOnly</param>
	''' <param name="TransaccionG_IntTransaccionPedido">IntTransaccionPedido</param>
	''' <param name="Pedido">Pedido</param>
	''' <param name="KeyCode">KeyCode</param>
	''' <param name="TransaccionG_IntTipoPedido">IntTipoPedido</param>
	''' <param name="Transaccion">Transaccion</param>
	''' <param name="Documento">Documento</param>
	''' <param name="Tercero">Tercero</param>
	''' <param name="TransaccionFacturaE">TransaccionFacturaE</param>
	''' <param name="Bodega">Bodega</param>
	Public Sub Pedido_Compartido_KeyDown(CboPedido_ReadOnly As Boolean, TransaccionG_IntTransaccionPedido As String, Pedido As String, KeyCode As String, TransaccionG_IntTipoPedido As Short, Transaccion As String, Documento As String, Tercero As String, TransaccionFacturaE As Boolean, Bodega As String)

		Dim ValidacionDocumento As Boolean = False
		Dim Condicion As String
		If CboPedido_ReadOnly = False Then
			Condicion = "WHERE IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Condicion += "And IntTransaccion = '" & TransaccionG_IntTransaccionPedido & "'" & vbCrLf
			Condicion += "And IntDocumento= " & Pedido
			'If e.KeyCode = Keys.F8 Then
			'CargarDetallePedido(TblTransaccion.TxtClave.Text, TxtDocumento.Text, Cl_FuncionesBD.GetTransaccionCampoString(TblTransaccion.TxtClave.Text, "intTransaccionPedido"))
			'End If

			If Cl_VariablesGlobales.IdAplicativo = 23 Then 'Si es happgi, debe ingresar a cargar estos datos
				Dim Trn As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", Transaccion)
				'convierte el DataTable al objeto
				TransaccionG = Trn.DataTableToList(Of TblTransacciones)().FirstOrDefault()
				Dim Doc As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentos", Transaccion, Documento)
				'convierte el DataTable al objeto
				DocumentoG = Doc.DataTableToList(Of TblDocumentos)().FirstOrDefault()
				TblTercero.TxtClave.Text = Tercero
				TblTransaccion.TxtClave.Text = Transaccion
				CboPedido.Text = Pedido
				TblBodega.TxtClave.Text = Bodega
				TxtDocumento.Text = Documento
			End If
			'se valida si el documento ya fue sincronizado a la Dian
			If Cl_FuncionesBD.ValidaModificarDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text) Then
				Select Case KeyCode

					Case Keys.F8

						'Valida si la transaccion de pedidos tiene el parametro de gestion
						If Cl_FuncionesBD.GetTransaccionCampoByte(TransaccionG_IntTransaccionPedido, "IntGestionPedidos") = 1 Then
							'se valida si el pedido tiene gestion en 1, esta activo el parametro de gestion y el tipo de pedido es descarga o cancelacion.
							'para poder descargar el pedido.
							If ValidarPedido(TransaccionG_IntTransaccionPedido, Pedido) = "1" And (TransaccionG_IntTipoPedido = 3 Or TransaccionG_IntTipoPedido = 2) Then
								ValidacionDocumento = True
							Else
								MsgBox("El Pedido aun no ha sido gestionado", vbOK)
							End If
						Else
							ValidacionDocumento = True
						End If

						If ValidacionDocumento = True Then
							'se valida si el parametro esta activo que controla descargar pedidos por tercero.
							If Cl_VariablesGlobales.PedidosSoloTercero Then
								'Se valida que el tercero del pedido sea igual al tercero de documento
								If Cl_FuncionesBD.GetCampoTablaString("TblDocumentos", "StrTercero", Condicion) = Tercero Then

									CargarDetallePedido(Transaccion, Documento, TransaccionG_IntTransaccionPedido, 0)
									'asigna el valor 1 en el campo impresiones de la transacción de pedidos
									Cl_FuncionesBD.SetDocumentoCampoInteger(TransaccionG_IntTransaccionPedido, Pedido, "Impresiones", Cl_FuncionesBD.GetDocumentoCampoInteger(TransaccionG_IntTransaccionPedido, Pedido, "Impresiones") + 1)
									'actualiza los valores del detalle con el recalculo segun la paramatrizacion de la transaccion
									If TransaccionFacturaE Then
										If Cl_VariablesGlobales.IdAplicativo <> 23 Then 'Si es happgi,no debe ingresar a este metodo
											ActualizaDetalleDoc()
										End If
									End If
									'se valida si es happgi para que no realice este proceso
									If Cl_VariablesGlobales.IdAplicativo <> 23 Then
										CtrlForma.LeerDetalle(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
									End If
								Else
									Cl_FuncionesForms.MensajeAdvertencia("El Pedido no pertenece al tercero.")
								End If
							Else
								CargarDetallePedido(Transaccion, Documento, TransaccionG_IntTransaccionPedido, 0)
								'asigna el valor 1 en el campo impresiones de la transacción de pedidos
								Cl_FuncionesBD.SetDocumentoCampoInteger(TransaccionG_IntTransaccionPedido, Pedido, "Impresiones", Cl_FuncionesBD.GetDocumentoCampoInteger(TransaccionG_IntTransaccionPedido, Pedido, "Impresiones") + 1)
								'actualiza los valores del detalle con el recalculo segun la paramatrizacion de la transaccion
								If TransaccionFacturaE Then
									'JAFM Validar si es necesario hacer esto aqui con happgi ActualizaDetalleDoc()
								End If
								'se valida si es happgi para que no realice este proceso
								If Cl_VariablesGlobales.IdAplicativo <> 23 Then
									CtrlForma.LeerDetalle(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
								End If

							End If


						End If

					Case Keys.F9
						CargarDetallePedido(Transaccion, Documento, TransaccionG_IntTransaccionPedido, 1)
						'se valida si es happgi para que no realice este proceso
						If Cl_VariablesGlobales.IdAplicativo <> 23 Then
							CtrlForma.LeerDetalle(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
						End If

					Case Keys.F10

						CargarDetallePedido(Transaccion, Documento, TransaccionG_IntTransaccionPedido, 2)
						'se valida si es happgi para que no realice este proceso
						If Cl_VariablesGlobales.IdAplicativo <> 23 Then
							CtrlForma.LeerDetalle(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
						End If
					Case Keys.F11
						ActualizarDocumentoPedidoDetalle()
						'se valida si es happgi para que no realice este proceso
						If Cl_VariablesGlobales.IdAplicativo <> 23 Then
							CtrlForma.LeerDetalle(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
						End If
				End Select

			Else
				If Cl_VariablesGlobales.IdAplicativo <> 23 Then
					Cl_FuncionesForms.MensajeAdvertencia("El documento ya fue sincronizado a la DIAN")
				End If

			End If


		End If

	End Sub

	Private Sub TxtTransRef_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TxtTransRef.KeyDown, DocRef1.KeyDown
		If e.KeyCode = Keys.F5 Then
			DocRef1.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(TxtTransRef.Text) + 1
		End If
	End Sub




	Private Sub ChkIvaIncluido_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
		Try
			If CmdGrabar.Enabled Then
				If e.KeyCode = Keys.F5 Then
					If MsgBox("Esta Seguro de Aplicar iva incluido a todos los productos", vbYesNo) = vbYes Then
						ActualizaDetalleDoc()
						'Cl_FuncionesBD.ActualizaDetalleDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True, CtrlForma.GBolIvaIncluido)
						CtrlForma.LoadObjetos(DocumentoG, TransaccionG)
						CtrlForma.ValidacionGrabar(Cl_FuncionesGenerales.Grabar(False, False, CtrlForma.PProductoAnt, DocumentoG, TransaccionG, CambioValor, CtrlForma.BolExiste, 0, CtrlForma.CmdDet, CtrlForma.CmdCuotas, False, CtrlForma.IntFormato, Me, TransaccionFacturaE))
						CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, True)
					End If
				End If
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub


	Private Sub Campos1_TeclaEnter(ByVal Sender As Object) Handles DocRef1.TeclaEnter, TblTercero.TeclaEnter, TblDependencia1.TeclaEnter, TblClase.TeclaEnter, TxtTransRef.TeclaEnter, DatFecha.TeclaEnter, DatVence.TeclaEnter, TxtTransRef.TeclaEnter, TblBodegaD.TeclaEnter, TblBodega.TeclaEnter, CboPedido.TeclaEnter
		Try
			If Sender.tabindex = PcamposTab0 Then
				CtrlForma.CambiaPagina(1)
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub


	Private Sub Campos3_TeclaEnter(ByVal Sender As Object) Handles TxtCantidadProd.TeclaEnter, TblProductoP.TeclaEnter
		Try
			If Sender.tabindex = PcamposTab2 Then
				CtrlForma.CambiaPagina(3)
			End If

			TblLoteP.CampoClave1 = TblProductoP.TxtClave.Text
			Cl_VariablesGlobales.GStrCampoClave1 = TblProductoP.TxtClave.Text
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Private Sub FechaVence()
		Dim dias As Double
		Try
			dias = 1
		Catch ex As Exception
			dias = 0
		End Try

		Try
			DatVence.Text = DateAdd(DateInterval.Day, dias, DatFecha.DateTime.Date)
		Catch ex As Exception

		End Try
		'DatVence1.EditValue = Cl_FuncionesFecha.SumaFecha(DatFecha.EditValue, DateInterval.Day, TxtPlazo1.EditValue)
	End Sub
	Private Function Plazo(ByVal Fecha As Date, ByVal Vence As Date) As Long

		'TxtPlazo1.Text = DateDiff(DateInterval.Day, DatFecha.DateTime.Date, DatVence.DateTime.Date)
		Try
			Return DateDiff(DateInterval.Day, Fecha.Date, Vence.Date)
		Catch ex As Exception
			Return 0
		End Try

	End Function
	Private Sub CmdAnular_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdAnular.Click
		Try
			CtrlForma.LoadObjetos(DocumentoG, TransaccionG)
			If Cl_FuncionesBD.ValidaModificarDocumento(TblTransaccion.TxtClave.Text, CDbl(TxtDocumento.Text)) Then
				CtrlForma.ValidacionGrabar(Cl_FuncionesGenerales.Grabar(False, False, CtrlForma.PProductoAnt, DocumentoG, TransaccionG, CambioValor, CtrlForma.BolExiste, 0, CtrlForma.CmdDet, CtrlForma.CmdCuotas, False, CtrlForma.IntFormato, Me, TransaccionFacturaE))
				If FuncionesBd.AnulaDocumento(Me, TblTransaccion.TxtClave.Text, CDbl(TxtDocumento.Text), 1, True) Then
					CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, Val(TxtDocumento.Text), True)
					If CtrlForma.ValidacionGrabar(Cl_FuncionesGenerales.Grabar(True, False, CtrlForma.PProductoAnt, DocumentoG, TransaccionG, CambioValor, CtrlForma.BolExiste, 0, CtrlForma.CmdDet, CtrlForma.CmdCuotas, False, CtrlForma.IntFormato, Me, TransaccionFacturaE)) Then
					End If
					'Call Cl_FuncionesBD.AnulaEnsamble(TblTransaccion.TxtClave.Text, CDbl(TxtDocumento.Text))

					CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, Val(TxtDocumento.Text), True)

				End If
			Else
				Cl_FuncionesForms.MensajeCritico("Este documento ya fue sincronizado a Facturación Electrónica.")
				CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)

			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	Private Sub DgrDetalle_NuevaFila(ByVal sender As Object) Handles DgrDetalle.NuevaFila
		Try
			CtrlForma.NuevaFila()

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	Private Sub DgrDetalle_ValidateRow(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs) Handles DgrDetalle.ValidateRow

		CtrlForma.CalculaValores()


	End Sub
	Private Sub Transaccion_RecibeFoco(ByVal sender As Object, ByVal e As System.EventArgs) Handles TblTransaccion.RecibeFoco
		'TxtDocumento.Enabled = False

	End Sub
	''' <summary>
	''' 
	''' </summary>
	''' <param name="PTransaccion"></param>
	''' <param name="PDocumento"></param>
	''' <param name="PTransaccionPed"></param>
	''' <param name="PTipo">0: Pedido Actual,1 Pedidos del Tercero</param>
	''' <remarks></remarks>
	Private Sub CargarDetallePedido(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PTransaccionPed As String, ByVal PTipo As Byte)
		Dim PStrPedido As String
		Dim PintTotalizaPedido1 As Byte
		Dim PrStrTercero As String
		Dim StrProducto As String
		Dim StrLote As String
		Dim StrTalla As String
		Dim StrColor As String
		Dim StrLoteInv As String
		Dim StrTallaInv As String
		Dim StrColorInv As String
		Dim StrBodega As String
		Dim StrBodegaInv As String = "0"
		Dim PrIntCantidad As Double
		Dim PrIntvalorU As Double
		Dim PrPorDescuento As Double
		'Dim Registro As Integer
		Dim PrStrSerie As String
		Dim PrStrSerie1 As String
		Dim PrStrSerie2 As String
		Dim PrStrSerie3 As String
		Dim IntFactor As Single
		Dim PDatFecha1 As Date
		Dim PDatFecha2 As Date
		'Dim PDatFecha1 As Nullable(Of DateTime)
		'Dim PDatFecha2 As Nullable(Of DateTime)
		Dim PbolInserta As Boolean
		Dim a As String = ""
		Dim PstrTransaccion As String
		Dim PintDocumento As Long
		Dim PstrSucursal As String
		Dim PstrCCosto As String
		Dim PstrSubCCosto As String
		Dim PstrSucursalDet As String
		Dim PstrCCostoDet As String
		Dim PstrSubCCostoDet As String

		Dim PintSaldo As Double

		Dim Vinculado As String
		Dim StrVendedor As String
		Dim StrDescripcion1 As String
		Dim StrSql As String
		Dim Msg As String = ""
		Dim StrMonedaProd As String


		Dim StrUnidad As String
		Dim IntCantidadInv As Double
		Dim PbolProductoGratis As Boolean
		Dim PintBase As Double
		Dim IntVrCosto As Decimal = 0

		Try


			Dim BProducto As String
			BProducto = ""
			'Select Case PTipo
			'	Case 0
			'		If Cl_VariablesGlobales.IdAplicativo <> 23 Then
			'			a = MsgBox("Desea Cargar El Pedido", vbYesNo)
			'		End If
			'	Case 1
			'		If Cl_VariablesGlobales.IdAplicativo <> 23 Then
			'			a = MsgBox("Desea Cargar Los Pedidos del Tercero", vbYesNo)
			'		End If
			'	Case 2
			'		Cl_FuncionesForms.CargarTabla("TblProductos", BProducto, "Selección de Producto")
			'		If Len(BProducto) = 0 Then
			'			Exit Sub

			'		End If
			'		If Cl_VariablesGlobales.IdAplicativo <> 23 Then
			'			a = MsgBox("Desea Cargar Los Pedidos del Tercero para el producto", vbYesNo)
			'		End If

			'End Select

			If Cl_VariablesGlobales.IdAplicativo = 23 Then 'Se agrega la condición de happgi para que no tenga que hacer la pregunta cuando viene del erp
				a = 6
			End If

			' PintTotalizaPedido1 = Cl_FuncionesBD.GetEmpresaCampoByte("IntTotalizaPedido")
			PintTotalizaPedido1 = 1

			' Se pode id a los pedidos para poner el orden
			If a = vbYes Then

				'Validación del control de Periodo
				If TransaccionG.IntControlPeriodo = 1 Then
					'Actualiza los pedidos
					Dim i As Integer
					Dim FechaFinal As Date
					FechaFinal = Cl_FuncionesBD.GetDocumentoCampoFecha(PTransaccionPed, CLng(CboPedido.Text), "DatFecha")
					Dim mes = Cl_FuncionesFecha.Mes(FechaFinal) - 1
					For i = mes To Cl_VariablesGlobales.PeriodoActual
						Dim Proceso As New Cl_FuncionesBD(Me)
						Proceso.GeneraSaldosPedido(0, Cl_VariablesGlobales.AgnoActual, i, 0, 0, True)
					Next i
				End If

				PStrPedido = CboPedido.Text
				StrSql = "SELECT TblSaldoPedidos.IntTransaccion as Transaccion" & vbCrLf
				StrSql += ",TblSaldoPedidos.StrTercero as TerceroEnca" & vbCrLf
				StrSql += ",TblSaldoPedidos.StrProducto as Producto" & vbCrLf
				'StrSql += ",TblDetalleDocumentos.IntId as IntId" & vbCrLf

				If Cl_VariablesGlobales.PedidoXLote = True Then
					StrSql += ",TblSaldoPedidos.StrLote As Lote" & vbCrLf
				Else
					StrSql += ", TblDetalleDocumentos.StrLote as Lote" & vbCrLf
				End If

				StrSql += ",TblSaldoPedidos.StrTalla As Talla" & vbCrLf
				StrSql += ",TblSaldoPedidos.StrColor As Color" & vbCrLf
				StrSql += ",TblSaldoPedidos.IntValor As Valor" & vbCrLf
				'StrSql += ",Sum(TblSaldoPedidos.IntSaldoFinal) As Saldo" & vbCrLf
				StrSql += ",(TblSaldoPedidos.IntSaldoFinal) As Saldo" & vbCrLf
				StrSql += ",TblDetalleDocumentos.IntPorDescuento As PorDescuento" & vbCrLf
				StrSql += ",TblSaldoPedidos.StrSerie As Serie" & vbCrLf
				StrSql += ",TblSaldoPedidos.IntDocumento As Documento" & vbCrLf
				StrSql += ",TblSaldoPedidos.IntBodega As Bodega" & vbCrLf
				StrSql += ",TblSaldoPedidos.StrVinculado As Vinculado" & vbCrLf
				'StrSql += ",TblSaldoPedidos.StrDVendedor As Vendedor" & vbCrLf
				StrSql += ",TblDetalleDocumentos.StrVendedor As Vendedor" & vbCrLf
				StrSql += ",TblDetalleDocumentos.StrTercero As Tercero" & vbCrLf
				If Cl_VariablesGlobales.PedidoXSerie1 = True Then
					StrSql += ",TblDetalleDocumentos.StrSerie1 As Serie1" & vbCrLf
				End If
				If CtrlForma.MbytManejaSerie2 = 1 Then
					StrSql += ",TblDetalleDocumentos.StrSerie2 As Serie2" & vbCrLf
				End If
				If CtrlForma.MbytManejaSerie3 = 1 Then
					StrSql += ",TblDetalleDocumentos.StrSerie3 As Serie3" & vbCrLf
				End If
				StrSql += ",TblDetalleDocumentos.IntFactor As Factor" & vbCrLf
				StrSql += ",TblDetalleDocumentos.DatFecha1 As Fecha1" & vbCrLf
				StrSql += ",TblDetalleDocumentos.DatFecha2 As Fecha2" & vbCrLf

				StrSql += ",min(TblDetalleDocumentos.IntId) As IntId" & vbCrLf
				'StrSql += ",isnull(TblDetalleDocumentos.StrDescripcion1,'') as Descripcion1" & vbCrLf
				StrSql += ",Min(TblDetalleDocumentos.StrDescripcion1) as Descripcion1" & vbCrLf
				StrSql += ",TblDetalleDocumentos.StrSucursal as Sucursal" & vbCrLf
				StrSql += ",TblDetalleDocumentos.StrCCosto as CCosto" & vbCrLf
				StrSql += ",TblDetalleDocumentos.StrSubCCosto as SubCCosto" & vbCrLf

				StrSql += ",TblDetalleDocumentos.IntGratis as Gratis" & vbCrLf
				StrSql += ",SUM (TblDetalleDocumentos.IntVlrBaseImpto) as VlrBaseImpto" & vbCrLf
				StrSql += ",TblDetalleDocumentos. StrUnidad as Unidad " & vbCrLf

				StrSql += "From QrySaldoPedidos As TblSaldoPedidos" & vbCrLf
				StrSql += "Left Join TblDetalleDocumentos On TblSaldoPedidos.IntEmpresa = TblDetalleDocumentos.IntEmpresa And TblSaldoPedidos.IntTransaccion = TblDetalleDocumentos.IntTransaccion And TblSaldoPedidos.IntDocumento = TblDetalleDocumentos.IntDocumento And TblSaldoPedidos.StrProducto = TblDetalleDocumentos.StrProducto" & vbCrLf
				If Cl_VariablesGlobales.PedidoXSerie = True Then
					StrSql += "And TblSaldoPedidos.StrSerie = TblDetalleDocumentos.StrSerie" & vbCrLf
				End If
				If Cl_VariablesGlobales.PedidoXLote = True Then
					StrSql += "And TblSaldoPedidos.Strlote = TblDetalleDocumentos.StrLote" & vbCrLf
				End If
				If Cl_VariablesGlobales.PedidoXColor = True Then
					StrSql += "And TblSaldoPedidos.StrColor = TblDetalleDocumentos.StrColor" & vbCrLf
				End If

				If Cl_VariablesGlobales.PedidoXTalla = True Then
					StrSql += "And TblSaldoPedidos.StrTalla = TblDetalleDocumentos.StrTalla" & vbCrLf
				End If

				If Cl_VariablesGlobales.PedidoXVinculado = True Then
					StrSql += "And TblSaldoPedidos.StrVinculado = TblDetalleDocumentos.StrVinculado" & vbCrLf
				End If

				StrSql += "Where TblSaldoPedidos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				Select Case PTipo
					Case 0
						StrSql += "And TblSaldoPedidos.IntDocumento = " & CLng(CboPedido.Text) & vbCrLf
					Case 1
						StrSql += "And TblSaldoPedidos.StrTercero = '" & TblTercero.TxtClave.Text & "'" & vbCrLf
					Case 2
						StrSql += "And TblSaldoPedidos.StrTercero = '" & TblTercero.TxtClave.Text & "'" & vbCrLf
						StrSql += "And TblSaldoPedidos.StrProducto = '" & BProducto & "'" & vbCrLf
				End Select


				StrSql += "And TblSaldoPedidos.IntTransaccion = '" & PTransaccionPed & "'" & vbCrLf
				If Cl_VariablesGlobales.PedidoCargaCeros Then
					StrSql += "And (TblSaldoPedidos.IntSaldoFinal > 0 or (TblSaldoPedidos.IntSaldoFinal = 0 and TblSaldoPedidos.IntSaldoAnterior = 0))" & vbCrLf
				Else
					StrSql += "And TblSaldoPedidos.IntSaldoFinal > 0 " & vbCrLf
				End If

				StrSql += "And TblSaldoPedidos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrSql += "And TblSaldoPedidos.Intperiodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
				StrSql += "GROUP BY TblSaldoPedidos.IntTransaccion" & vbCrLf
				StrSql += ",TblSaldoPedidos.StrTercero" & vbCrLf
				StrSql += ",TblSaldoPedidos.StrProducto" & vbCrLf
				StrSql += ",TblSaldoPedidos.StrLote" & vbCrLf
				StrSql += ",TblSaldoPedidos.StrTalla" & vbCrLf
				StrSql += ",TblSaldoPedidos.StrColor" & vbCrLf
				StrSql += ",TblSaldoPedidos.IntValor" & vbCrLf
				StrSql += ",TblDetalleDocumentos.IntPorDescuento" & vbCrLf
				StrSql += ",TblSaldoPedidos.StrSerie" & vbCrLf
				StrSql += ",TblSaldoPedidos.IntDocumento" & vbCrLf
				StrSql += ",TblSaldoPedidos.IntBodega" & vbCrLf
				StrSql += ",TblSaldoPedidos.StrVinculado" & vbCrLf
				StrSql += ",TblSaldoPedidos.IntSaldoFinal" & vbCrLf
				StrSql += ",TblDetalleDocumentos.StrVendedor" & vbCrLf
				StrSql += ",TblDetalleDocumentos.StrTercero" & vbCrLf
				StrSql += ",TblDetalleDocumentos.IntFactor" & vbCrLf
				StrSql += ",TblDetalleDocumentos.DatFecha1" & vbCrLf
				StrSql += ",TblDetalleDocumentos.DatFecha2" & vbCrLf
				StrSql += ",TblDetalleDocumentos.StrSucursal" & vbCrLf
				StrSql += ",TblDetalleDocumentos.StrCCosto" & vbCrLf
				StrSql += ",TblDetalleDocumentos.StrSubCCosto" & vbCrLf
				StrSql += ",TblDetalleDocumentos.IntGratis " & vbCrLf
				StrSql += ",TblDetalleDocumentos. StrUnidad  " & vbCrLf
				If Cl_VariablesGlobales.PedidoXSerie1 = True Then
					StrSql += ",TblDetalleDocumentos.StrSerie1" & vbCrLf
				End If
				If Cl_VariablesGlobales.PedidoXLote = False Then
					StrSql += ", TblDetalleDocumentos.StrLote " & vbCrLf
				End If

				If CtrlForma.MbytManejaSerie2 = 1 Then
					StrSql += ",TblDetalleDocumentos.StrSerie2" & vbCrLf
				End If

				If CtrlForma.MbytManejaSerie3 = 1 Then
					StrSql += ",TblDetalleDocumentos.StrSerie3" & vbCrLf
				End If


				' StrSql += "ORDER BY TblDetalleDocumentos.IntId" & vbCrLf

				StrSql += "ORDER BY Min(TblDetalleDocumentos.IntId)" & vbCrLf




				Dim Cmd As Cl_EjecutarSQL
				Dim Lector As DataTable
				Dim Valida As Boolean
				Cmd = New Cl_EjecutarSQL(1)
				Lector = New DataTable
				Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
				Dim J As Integer
				If Lector.Rows.Count = 0 Then
					Cl_FuncionesForms.MensajeSatisfactorio("No hay Pedidos Pendientes")
					Exit Sub
				End If
				Cl_Funciones.IniciarBarrarProgreso("Insertando " & Lector.Rows.Count & " registros", True, False)

				For J = 0 To Lector.Rows.Count - 1
					Try
						'se inicia la variable en cero para cada ciclo
						PrIntvalorU = 0

						PstrTransaccion = Lector.Rows(J)("Transaccion")
						Try
							PrStrTercero = Lector.Rows(J)("Tercero")
						Catch ex As Exception
							PrStrTercero = "0"
						End Try

						StrProducto = Lector.Rows(J)("Producto")

						Try
							StrBodega = Lector.Rows(J)("Bodega")
						Catch ex As Exception
							StrBodega = "0"
						End Try

						Try
							StrLote = Lector.Rows(J)("lote")
						Catch ex As Exception
							StrLote = "0"
						End Try

						Try
							StrTalla = Lector.Rows(J)("Talla")
						Catch ex As Exception
							StrTalla = "0"
						End Try

						Try
							StrColor = Lector.Rows(J)("Color")
						Catch ex As Exception
							StrColor = "0"
						End Try


						Try
							IntFactor = Lector.Rows(J)("Factor")
						Catch ex As Exception
							IntFactor = 1
						End Try

						PDatFecha1 = If(IsDate(Lector.Rows(J)("Fecha1")), Lector.Rows(J)("Fecha1"), Cl_VariablesGlobales.FechaNula)
						PDatFecha2 = If(IsDate(Lector.Rows(J)("Fecha2")), Lector.Rows(J)("Fecha2"), Cl_VariablesGlobales.FechaNula)
						PintDocumento = Lector.Rows(J)("Documento")



						PrIntCantidad = Lector.Rows(J)("Saldo")
						Try
							PrPorDescuento = Lector.Rows(J)("PorDescuento")
						Catch ex As Exception
							PrPorDescuento = 0
						End Try

						PrStrSerie = J

						If Cl_VariablesGlobales.PedidoXSerie = True Then
							PrStrSerie = Lector.Rows(J)("Serie")
						End If
						'IntValorUnitarioTr = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntPrecioUnitario")



						Valida = True
						If Cl_FuncionesBD.GetTransaccionCampoByte(TransaccionG.IntTransaccionPedido, "IntGestionPedidos") = 1 Then
							If ValidarPedido(PTransaccionPed, PintDocumento) = "1" And (TransaccionG.IntTipoPedido) = 3 Or (TransaccionG.IntTipoPedido = 2) Then
								Valida = True
							Else
								MsgBox("El Pedido " & PintDocumento & " no ha sido gestionado", vbOK)
								Valida = False
							End If
						End If
						If Valida Then

							PrStrSerie1 = PintDocumento
							If Cl_VariablesGlobales.PedidoXSerie1 = True Then
								PrStrSerie1 = Lector.Rows(J)("Serie1")

							End If

							If CtrlForma.MbytManejaSerie2 = 1 Then
								PrStrSerie2 = Lector.Rows(J)("Serie2")
							Else
								PrStrSerie2 = "0"
							End If

							If CtrlForma.MbytManejaSerie3 = 1 Then
								PrStrSerie3 = Lector.Rows(J)("Serie3")
							Else
								PrStrSerie3 = "0"
							End If


							Vinculado = Lector.Rows(J)("Vinculado")
							Try
								StrVendedor = Lector.Rows(J)("Vendedor")
							Catch ex As Exception
								StrVendedor = "0"
							End Try

							Try
								StrDescripcion1 = CStr(Lector.Rows(J)("Descripcion1"))
							Catch ex As Exception
								StrDescripcion1 = ""
							End Try



							PbolInserta = True
							If Cl_VariablesGlobales.PedidoXBodega Then
								StrBodegaInv = StrBodega
							Else
								StrBodegaInv = TblBodega.TxtClave.Text
							End If
							If Cl_VariablesGlobales.PedidoSoloSaldo = True And (TransaccionG.IntTipoTransaccion = 20 Or TransaccionG.IntTipoTransaccion = 4) Then

								If Cl_VariablesGlobales.PedidoXLote Then
									StrLoteInv = StrLote
								Else
									StrLoteInv = "0"
								End If

								If Cl_VariablesGlobales.PedidoXTalla Then
									StrTallaInv = StrTalla
								Else
									StrTallaInv = "0"
								End If
								If Cl_VariablesGlobales.PedidoXColor Then
									StrColorInv = StrColor
								Else
									StrColorInv = "0"
								End If

								PintSaldo = Cl_FuncionesBD.GetInventarioSaldo(StrProducto, StrLoteInv, StrTallaInv, StrColorInv, StrBodegaInv, "0", Cl_VariablesGlobales.PedidoXLote, Cl_VariablesGlobales.PedidoXTalla, Cl_VariablesGlobales.PedidoXColor, True)

								'
								If (TransaccionG.IntControlExistencias = 3) Then
									Dim Respuesta As Byte
									Dim Pmensaje As String = ""

									Respuesta = Cl_FuncionesDoc.ValidaCantidad(PTransaccion, TransaccionG.IntMensajeMAx, TransaccionG.IntMensajeMin, TransaccionG.IntTipoTransaccion, TransaccionG.IntControlExistencias, TransaccionG.IntManEnsamble, StrProducto, Lector.Rows(J)("Unidad"), StrLoteInv, StrTallaInv, StrColorInv, StrBodegaInv, Respuesta, Pmensaje, PrIntCantidad, TransaccionG.IntCantidadMinima, "0")
									If Respuesta <> 0 Then
										Cl_FuncionesForms.MensajeCritico(Pmensaje)
										PbolInserta = False
									End If
								End If

								'787276 - Se añade condición Or dado que se estaba validando inventario cuando la transacción no tenía  este manejo pero el producto tenia manejo de kardex.
								If Cl_FuncionesBD.GetProductoCampoByte(StrProducto, "IntKardex") = 0 Or TransaccionG.IntControlExistencias = 0 Then
										PintSaldo = PrIntCantidad
									End If
									If PintSaldo < PrIntCantidad Then


										If Cl_VariablesGlobales.PedidoParcial = True And PintSaldo > 0 Then
											PrIntCantidad = PintSaldo
										Else
											a = "Saldo Inexistente para el pedido" & vbCrLf
											a = a & "Producto " & StrProducto & vbCrLf
											a = a & "Saldo    " & PintSaldo & vbCrLf
											a = a & "Pedido   " & PrIntCantidad & vbCrLf
											Cl_FuncionesForms.MensajeCritico(a)
											PbolInserta = False
										End If
									End If
								End If

								PstrSucursal = Cl_FuncionesBD.GetDocumentoCampoString(PstrTransaccion, PintDocumento, "StrSucursal")
							PstrCCosto = Cl_FuncionesBD.GetDocumentoCampoString(PstrTransaccion, PintDocumento, "StrCCosto")
							PstrSubCCosto = Cl_FuncionesBD.GetDocumentoCampoString(PstrTransaccion, PintDocumento, "StrSubCCosto")
							Try
								PstrSucursalDet = Lector.Rows(J)("Sucursal")
							Catch ex As Exception
								PstrSucursalDet = "0"
							End Try

							Try
								PstrCCostoDet = Lector.Rows(J)("CCosto")
							Catch ex As Exception
								PstrCCostoDet = "0"
							End Try

							Try
								PstrSubCCostoDet = Lector.Rows(J)("SubCCosto")
							Catch ex As Exception
								PstrSubCCostoDet = "0"
							End Try

							Try
								StrUnidad = Lector.Rows(J)("Unidad")
							Catch ex As Exception
								StrUnidad = Cl_FuncionesBD.GetDetalleDocumentosCampoString(PstrTransaccion, PintDocumento, StrProducto, "StrUnidad")
							End Try
							IntCantidadInv = PrIntCantidad * Cl_FuncionesBD.GetPresentacionCantidad(StrProducto, StrUnidad)

							Try
								PbolProductoGratis = Lector.Rows(J)("Gratis")
							Catch ex As Exception
								PbolProductoGratis = False
							End Try

							Try
								PintBase = Lector.Rows(J)("VlrBaseImpto")
							Catch ex As Exception
								PintBase = 0
							End Try


							If CtrlForma.GBytCantidadHoras = 1 Then
								PrStrSerie = Cl_FuncionesFecha.CantidadHoras(PrIntCantidad)
							End If

							If PbolInserta = True Then


								Cl_VariablesGlobales.BarraProgresoMensaje1 = "Ingresando registro  " & J & " de" & Lector.Rows.Count & " Registros"

								'se valida si tiene el producto es gratis
								If PbolProductoGratis Then
									IntVrCosto = 0
								Else
									If Cl_VariablesGlobales.IntKardexAutomatico = 1 Then

										'se valida el tipo costeo de la transaccion
										Select Case TransaccionG.IntTipoCosteo
										' Valor Costo
											Case 3
												If IntVrCosto = 0 Then
													IntVrCosto = Cl_FuncionesBD.GetInventarioCosto(StrProducto, StrLote, StrBodegaInv, PstrTransaccion, False) * PrIntCantidad
												End If
										'Costo Doc Referencia
											Case 4
												Try
													IntVrCosto = Cl_FuncionesBD.GetProductoCostoDocumento(DocumentoG.IntTranAux, DocumentoG.IntDocRef, StrProducto) * PrIntCantidad
												Catch ex As Exception
												End Try
												'otro tipo de costeo
											Case Else
												IntVrCosto = Cl_FuncionesBD.GetInventarioCosto(StrProducto, StrLote, StrBodegaInv, TransaccionG.IntIdTransaccion, False) * PrIntCantidad
										End Select
										'se redondea el valor segun los decimales de la transaccion
										IntVrCosto = Decimal.Round(IntVrCosto, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
										'If TransaccionG.IntFactura <> 1 And Gratis Then
										'    IntVrCosto = 0
										'End If
									End If
								End If

								If CtrlForma.IntValorUnitarioTr = 7 Then
									PrIntvalorU = Cl_FuncionesBD.GetInventarioCostoProducto(StrProducto, StrLote, TblBodega.TxtClave.Text)
								Else
									PrIntvalorU = Cl_FuncionesBD.GetDetalleDocumentosCampoDouble(PstrTransaccion, PintDocumento, StrProducto, "IntValorUnitario", Lector.Rows(J)("IntId"))
								End If
								If CtrlForma.GBytMoneda = 1 Then
									StrMonedaProd = Cl_FuncionesBD.GetProductoCampoString(StrProducto, "StrMoneda")
									If StrMonedaProd <> "01" Then
										PrIntvalorU = PrIntvalorU * Cl_FuncionesBD.GetMonedaCambio(StrMonedaProd, DatFecha.DateTime.Date, True, True)
									End If
								End If

								'Insertar detalle 
								Dim insertar As Boolean = True

								'Se agrega ciclo para ingresar detalles si se maneja lotes segun la cantidad pedida y disponibilidad de inv en lotes.
								While insertar = True
									insertar = Cl_FuncionesDoc.CreaDetalleDocumentos(PTransaccion, PDocumento, StrProducto, StrUnidad, StrLote, StrTalla, StrColor, PintDocumento, PrStrTercero, PrIntCantidad, IntCantidadInv, PrIntvalorU, PrStrSerie, PrStrSerie1, PrStrSerie2, PrStrSerie3, IntFactor, PDatFecha1, PDatFecha2, StrBodegaInv, False, 0, PrPorDescuento, Vinculado, StrVendedor, PstrSucursalDet, PstrCCostoDet, PstrSubCCostoDet, 0, IntVrCosto, StrDescripcion1, False, 1, Msg, True, PbolProductoGratis, PintBase)
								End While



							End If

						End If
					Catch ex As Exception
						Cl_Funciones.PararBarraProgreso()
						Cl_Funciones.DesplegarError(ex)
					End Try
				Next J

				'Si es happgi no debe entrar por aqui
				If Cl_VariablesGlobales.IdAplicativo <> 23 Then
					Cl_Funciones.PararBarraProgreso()
					CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)

					Cl_FuncionesBD.ActualizaDetalleDocumento(PTransaccion, PDocumento, False, CtrlForma.GBolIvaIncluido1)
					'MBytPedido = 1
					If PintTotalizaPedido1 = 1 Then
						CtrlForma.LoadObjetos(DocumentoG, TransaccionG)
						If CtrlForma.ValidacionGrabar(Cl_FuncionesGenerales.Grabar(True, False, CtrlForma.PProductoAnt, DocumentoG, TransaccionG, CambioValor, CtrlForma.BolExiste, 0, CtrlForma.CmdDet, CtrlForma.CmdCuotas, False, CtrlForma.IntFormato, Me, TransaccionFacturaE)) Then
							'      CtrlForma.LeerDetalle(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
						End If
						'Documento_TeclaEnter(13)
					End If
					'Actualiza el saldo de inventario para los productos descargados.
					CtrlForma.CalculaValores()
					CboPedido.Text = PStrPedido
				End If

			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Sub ActualizarDocumentoPedidoDetalle()
		Dim StrSql As String = ""

		Try
			If MsgBox("Desea Actualizar el número de  pedido a todo el documento", vbYesNo) = MsgBoxResult.Yes Then
				StrSql = "UPDATE TblDetalleDocumentos Set IntDocRefD = " & CboPedido.Text & vbCrLf
				StrSql += "Where Intempresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += "And  Inttransaccion = '" & DocumentoG.IntTransaccion & "'" & vbCrLf
				StrSql += "And Intdocumento = " & DocumentoG.IntDocumento & vbCrLf
			End If

			If Cl_Funciones.EjecutaInstruccion(StrSql, 1) = "OK" Then
				CtrlForma.LeerDetalle(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
			End If

		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try
	End Sub
	Sub Trcalculavalores()
		Try

			TrdCalculavalores = New Thread(DirectCast(Sub() CtrlForma.CalculaValores(), ThreadStart))
			TrdCalculavalores.CurrentCulture = Application.CurrentCulture.Clone
			TrdCalculavalores.IsBackground = True
			TrdCalculavalores.Start()
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Private Sub CmdAjustar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		HacerAjuste()
	End Sub
	Private Sub HacerAjuste()
		Dim StrSql As String
		Dim Msg As String = ""
		Dim a As String

		Try
			a = MsgBox("Desea Realizar el Ajuste de Inventario", vbYesNo)
			If a = vbYes Then
				StrSql = "Delete From TblDetalleDocumentos" & vbCrLf
				StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += "And IntTransaccion = '" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
				StrSql += "And IntDocumento = " & CLng(TxtDocumento.Text) & vbCrLf
				If Cl_Funciones.EjecutaInstruccion(StrSql, 1) = "OK" Then

					''StrSql = "INSERT INTO TblDetalleDocumentos ( IntEmpresa, IntTransaccion, IntDocumento, StrProducto,StrLote,IntBodega,StrUnidad, IntCantidad,IntCantidadDoc, IntValorUnitario,IntValorTotal,IntSaldoF)"
					'StrSql = "SELECT TblFisicoInf.IntEmpresa"
					'StrSql += ",'" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
					'StrSql += ", " & CLng(TxtDocumento.Text) & vbCrLf
					'StrSql += ",TblFisicoInf.StrProducto" & vbCrLf
					'StrSql += ",TblFisicoInf.StrLote" & vbCrLf
					'StrSql += ",TblFisicoInf.StrTalla" & vbCrLf
					'StrSql += ",TblFisicoInf.StrColor" & vbCrLf
					'StrSql += ",'" & TblBodega.TxtClave.Text & "'" & vbCrLf
					'StrSql += ",'0'" & vbCrLf
					'StrSql += ",'0'" & vbCrLf
					'StrSql += ",'0'" & vbCrLf
					'StrSql += ",'0'" & vbCrLf
					'StrSql += ",abs(TblFisicoInf.IntDiferencia)" & vbCrLf
					'StrSql += ",abs(TblFisicoInf.IntDiferencia)" & vbCrLf
					'StrSql += ",TblProductos.strunidad" & vbCrLf
					'StrSql += ",1" & vbCrLf
					'StrSql += ",TblFisicoInf.IntCosto" & vbCrLf
					'StrSql += ",abs(TblFisicoInf.IntDiferencia) * TblFisicoInf.IntCosto" & vbCrLf
					'StrSql += ",0" & vbCrLf
					'StrSql += ",0" & vbCrLf
					'StrSql += ",0" & vbCrLf
					'StrSql += ",0" & vbCrLf
					'StrSql += ",TblFisicoInf.IntCosto" & vbCrLf
					'StrSql += ",0" & vbCrLf
					'StrSql += ",'0'" & vbCrLf
					'StrSql += ",0" & vbCrLf
					'StrSql += ",0" & vbCrLf
					'StrSql += ",0" & vbCrLf
					'StrSql += ",0" & vbCrLf
					'StrSql += ",0" & vbCrLf
					'StrSql += ",0" & vbCrLf
					'StrSql += ",'" & Date.Now & "'" & vbCrLf
					'StrSql += ",'" & Date.Now & "'" & vbCrLf
					'StrSql += ",'0'" & vbCrLf
					'StrSql += ",'0'" & vbCrLf
					'StrSql += ",'0'" & vbCrLf
					'StrSql += ",'0'" & vbCrLf
					'StrSql += ",'0'" & vbCrLf
					'StrSql += ",'0'" & vbCrLf
					'StrSql += ",'0'" & vbCrLf
					'StrSql += ",'0'" & vbCrLf
					'StrSql += ",'0'" & vbCrLf
					'StrSql += ",'0'" & vbCrLf
					'StrSql += ",TblFisicoInf.StrUbicacion" & vbCrLf
					'StrSql += "FROM TblFisicoInf" & vbCrLf
					'StrSql += "INNER JOIN TblProductos ON TblFisicoInf.StrProducto = TblProductos.StrIdProducto" & vbCrLf
					'StrSql += "WHERE TblFisicoInf.IntBodega = '" & TblBodega.TxtClave.Text & "'" & vbCrLf
					'If TransaccionG.IntTipoTransaccion = 1 Then
					'	StrSql += "and TblFisicoInf.IntDiferencia > 0" & vbCrLf
					'Else
					'	StrSql += "and TblFisicoInf.IntDiferencia < 0" & vbCrLf
					'End If
					''Call Cl_Funciones.EjecutaInstruccion(StrSql, 1)
					'Cl_FuncionesBD.TblDetalleDocumentosInsertar(StrSql, 1, Msg, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)

					Cl_FuncionesBD.CreaDetalleDocumentosAjuste(TblTransaccion.TxtClave.Text, CLng(TxtDocumento.Text), TblBodega.TxtClave.Text, TransaccionG.IntTipoTransaccion, Msg)
					CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, CLng(TxtDocumento.Text), True)
					CtrlForma.LoadObjetos(DocumentoG, TransaccionG)
					CtrlForma.ValidacionGrabar(Cl_FuncionesGenerales.Grabar(False, False, CtrlForma.PProductoAnt, DocumentoG, TransaccionG, CambioValor, CtrlForma.BolExiste, 0, CtrlForma.CmdDet, CtrlForma.CmdCuotas, False, CtrlForma.IntFormato, Me, TransaccionFacturaE))
				End If
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub






	Private Sub Tercero_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles TblTercero.Validating
		Dim TblValidacion As New HgiComboTabla
		Try

			'se valida si la dependencia esta habilitada
			If TblDependencia1.Enabled Then
				'se valida si maneja el bloquedo de dias por dependencia  para enviar el foco del control a la dependencia.
				If Cl_VariablesGlobales.BloqueoDiasXDependencia Then
					TblValidacion = TblDependencia1
				Else
					TblValidacion = TblTercero
				End If
			Else
				TblValidacion = TblTercero
			End If

			Cl_FuncionesDoc.ValidarTercero(TblTercero, TblDependencia1, TblTransaccion.TxtClave.Text, DatFecha.EditValue, TryCast(TblValidacion.TxtClave, BaseEdit), DxErrorProvider)


		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Sub

	Public Sub QuitarAlertas()
		Try
			Cl_FuncionesDoc.QuitarAlertas(TryCast(TblTercero.TxtClave, BaseEdit), DxErrorProvider)
		Catch ex As Exception

		End Try


	End Sub

	Private Sub CmdGestion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		ElaboraPago()
	End Sub
	Private Sub ElaboraPago()
		Dim FormaPago As Byte
		Dim Banco As String
		Dim Concepto
		Dim Strsql As String
		Dim mintTipoRecibo As String
		Dim MintRecibo As Long
		Dim PrIntvalor As Double
		Dim CuentaPCGA As String
		Dim CuentaNIIF As String
		Try

			If Cl_FuncionesBD.ValidaFechaPeriodo(Me, Date.Now.Date, True) = False Then
				Exit Sub
			End If
			If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, True) = False Then
				Exit Sub
			End If
			FormaPago = Cl_FuncionesBD.GetDefectoTabla("TblFormasdePago")
			Banco = Cl_FuncionesBD.GetDefectoTabla("TblBancos")
			Concepto = Cl_FuncionesBD.GetDefectoTabla("TblConceptosPago")
			Try
				mintTipoRecibo = TransaccionG.IntTipoReciboPago
			Catch ex As Exception
				mintTipoRecibo = ""
			End Try

			MintRecibo = Cl_FuncionesBD.GetDocPagosConsecutivo(mintTipoRecibo) + 1
			PrIntvalor = Cl_FuncionesBD.GetCarteraSaldo(TblTransaccion.TxtClave.Text, TxtDocumento.Text, "0", "*", "0", 0, 1)
			'PrIntvalor = Cl_FuncionesBD.GetCarteraSaldo(TblTransaccion.TxtClave.Text, TxtDocumento.Text, 1, "*", "0", 0, 1)

			CuentaPCGA = Cl_FuncionesBD.GetConceptoPagoCampoString(Concepto, "StrCuentaPCGA")
			CuentaNIIF = Cl_FuncionesBD.GetConceptoPagoCampoString(Concepto, "StrCuentaNIIF")


			If PrIntvalor <= 0 Then
				Cl_FuncionesForms.MensajeCritico("Documento sin saldo en cartera")
				Exit Sub
			Else


				Strsql = " INSERT INTO TblDocPagos ( IntEmpresa, IntTipoRecibo, IntRecibo, DatFecha, StrTercero, IntAno, IntPeriodo, DatFechaPago, StrUsuarioGra )"
				Strsql = Strsql & "  SELECT TblDocumentos.IntEmpresa, '" & mintTipoRecibo & "' AS Expr1, " & MintRecibo & " AS Expr2, '" & Date.Now.Date & "', TblDocumentos.StrTercero, " & Cl_VariablesGlobales.AgnoActual & "," & Cl_VariablesGlobales.PeriodoActual & ",'" & Date.Now.Date & "', '" & Cl_VariablesGlobales.Usuario.Nombre & "' as usuario"
				Strsql = Strsql & " From TblDocumentos"
				Strsql = Strsql & " WHERE TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
				Strsql = Strsql & " And TblDocumentos.IntTransaccion = '" & TblTransaccion.TxtClave.Text & "'"
				Strsql = Strsql & " AND TblDocumentos.IntDocumento = " & Me.TxtDocumento.Text
				Cl_Funciones.EjecutaInstruccion(Strsql, 1)

				Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				Strsql += ",'" & mintTipoRecibo & "'" & vbCrLf
				Strsql += "," & MintRecibo & vbCrLf
				Strsql += "," & Cl_FuncionesBD.GetForPagoIdRegistro(mintTipoRecibo, MintRecibo) & vbCrLf
				Strsql += "," & FormaPago & vbCrLf
				Strsql += ",'" & Banco & "'" & vbCrLf
				Strsql += ",0"

				Strsql += "," & PrIntvalor
				Strsql += ",1"

				Cl_FuncionesBD.TblForPagosInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)

				Strsql = "SELECT TblCartera.IntEmpresa" & vbCrLf
				Strsql += ", '" & mintTipoRecibo & "' AS Expr1" & vbCrLf
				Strsql += ", " & MintRecibo & " AS Expr2" & vbCrLf
				Strsql += ",ROW_NUMBER() OVER(ORDER BY TblCartera.IntEmpresa DESC) AS Row" & vbCrLf
				Strsql += ", TblCartera.IntTransaccion" & vbCrLf
				Strsql += ", TblCartera.IntDocumento" & vbCrLf
				Strsql += ", TblCartera.IntCuota" & vbCrLf
				'Strsql += ",'0'" & vbCrLf
				Strsql += ", TblCartera.StrGrupo" & vbCrLf
				Strsql += ", TblCartera.StrTipoCartera" & vbCrLf
				Strsql += ", '" & Concepto & "' AS Expr3" & vbCrLf
				Strsql += ", TblCartera.IntSaldoF" & vbCrLf
				Strsql += ", TblDocumentos.IntDocRef" & vbCrLf
				Strsql += ",tblDocumentos.strtercero" & vbCrLf
				Strsql += ",2" & vbCrLf & vbCrLf
				Strsql += ",'" & CuentaPCGA & "'" & vbCrLf & vbCrLf
				Strsql += ",'" & CuentaNIIF & "'" & vbCrLf & vbCrLf
				Strsql += ",'0'" & vbCrLf
				Strsql += ",'0'" & vbCrLf
				Strsql += ",'0'" & vbCrLf
				Strsql += ",''" & vbCrLf
				Strsql += ",0" & vbCrLf
				Strsql += ",0" & vbCrLf

				Strsql += "From QryCartera as TblCartera" & vbCrLf
				Strsql += "INNER JOIN TblDocumentos on TblCartera.IntEmpresa = TblDocumentos.IntEmpresa and TblCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblCartera.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
				Strsql += "WHERE TblCartera.IntTransaccion = '" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
				Strsql += "AND TblCartera.IntDocumento = " & TxtDocumento.Text & vbCrLf
				Strsql += "AND TblCartera.IntAno= " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				Strsql += "AND TblCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
				Cl_FuncionesBD.TblDetallePagosInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)

				Dim Frm As FrmPagos
				Frm = New FrmPagos(0, "0", 0)
				'Frm.MdiParent = FrmPpalAdmin
				Frm.MdiParent = Cl_VariablesGlobales.FormaPpal
				Frm.Show()

				Frm.TxtDocumento.Enabled = True
				Frm.TblTransaccion.TxtClave.Text = mintTipoRecibo
				Frm.Transaccion_TeclaEnter(Frm.TxtDocumento)



				Frm.TxtDocumento.Text = MintRecibo
				'Frm.Documento.Focus()

				Frm.Documento_TeclaEnter(Frm.TxtDocumento)














				'FrmMPagos.TxtTipoRecibo = mintTipoRecibo
				'FrmMPagos.TxtRecibo = MintRecibo
				'FrmMPagos.TxtRecibo_KeyPress(13)
			End If
		Catch ex As Exception

		End Try

	End Sub



	Private Sub CmdPago_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		ElaboraPago()
	End Sub



	Private Sub DocRef_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles DocRef1.Validating
		Try
			If CtrlForma.ValidaDocRef = False Then
				If DocRef1.EditValue <> 0 Then
					DocRef1.Focus()
				End If
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	Private Sub CargaVinculados()
		Dim Vinculados As Integer
		TblDependencia1.CampoClave1 = TblTercero.TxtClave.Text
		Vinculados = Cl_FuncionesBD.GetTerceroVinculados(TblTercero.TxtClave.Text)
		If Vinculados <> 1 And TblDependencia1.Enabled = True Then
			TblDependencia1.TxtClave.Text = ""
		End If
	End Sub

	Private Sub DgrDetalle_Recalcula(ByVal sender As Object) Handles DgrDetalle.Recalcula
		Try
			CtrlForma.Recalcula(sender)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	''' <summary>
	''' Actualiza los saldo de inventario de cada registros en el documento.
	''' </summary>
	''' <remarks></remarks>
	Public Sub ActualizaDetalleDoc()
		Dim j As Integer
		For j = 0 To DgrDetalle.GridView1.RowCount - 1
			DgrDetalle.GridView1.FocusedRowHandle = j
			CtrlForma.CalculaValores()
			If Cl_FuncionesDoc.StrMensajeDescuento <> "" Then
				Cl_FuncionesForms.MensajeCriticoOk(Cl_FuncionesDoc.StrMensajeDescuento)
			End If
		Next


	End Sub


	Private Sub Salir()
		Try
			FuncionesHardware.CerrarPuertoSerial()
			FuncionesHardware = Nothing

		Catch ex As Exception

		End Try
		If CtrlForma.GIntActualizaConsecutivo = 1 Then

			If Cl_FuncionesBD.RegistrosDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, Cl_VariablesGlobales.EmpresaActual) = 0 Then
				FuncionesBd.EliminaDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, False)
			End If


		End If



	End Sub






	Private Sub TblProducto_Load(ByVal sender As System.Object, ByVal e As System.EventArgs)

	End Sub


	Private Sub CboPedido_TeclaEnter(ByVal Sender As Object) Handles CboPedido.TeclaEnter
		Dim BTransaccion As String
		Dim BDocumento As Long
		Try
			BTransaccion = TransaccionG.IntTransaccionPedido
		Catch ex As Exception
			BTransaccion = ""
		End Try

		BDocumento = CboPedido.EditValue
		FechaVence()


	End Sub
	Private Sub TxtDocumento_EditValueChanged(sender As Object, e As EventArgs) Handles TxtDocumento.EditValueChanged

		Try
			'Deshabilita los controles del documento 
			CtrlForma.HabilitarCamposDocumento(2, False, False)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	''' <summary>
	''' Validación del documento si esta gestionado
	''' </summary>
	''' <param name="BTransaccion">Transacción</param>
	''' <param name="BDocumento">Documento</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function ValidarPedido(ByRef BTransaccion As String, ByRef BDocumento As Long) As String
		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Dim Strsql As String
		Dim resultado As String
		Dim J As Integer
		J = 0
		resultado = 0

		Strsql = "Select IntGestion as Gestion" & vbCrLf
		Strsql += "from TblDocumentos" & vbCrLf
		Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And IntTransaccion = '" & BTransaccion & "'" & vbCrLf
		Strsql += "And IntDocumento = '" & BDocumento & "'" & vbCrLf
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		For J = 0 To Lector.Rows.Count - 1
			Try
				resultado = Lector.Rows(J)("Gestion")
			Catch ex As Exception
				resultado = 0
			End Try
		Next

		Return resultado
	End Function
	Private Sub CmdProductoP_Click(sender As Object, e As EventArgs) Handles CmdProductoP.Click
		CargarComponentes()
	End Sub
	Private Sub CargarComponentes()
		Dim IntCantidadP As Integer = TxtCantidadProd.EditValue
		Try
			' Call CtrlForma.CreaResumenDetalle(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, TblTercero.TxtClave.Text, TblProductoP.TxtClave.Text, 1, 0, 0, TblBodega.TxtClave.Text, 0)
			Cl_FuncionesGenerales.CreaEnsambleDetalle(TblTercero.TxtClave.Text, TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, TblProductoP.TxtClave.Text, IntCantidadP, 0, 0, TblBodega.TxtClave.Text, 1, 0, 0, 0, 1, 1, 1, TblTransaccion.TxtClave.Text)
			CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, True)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Private Sub Dato_a_Textobx()
		Try
			escribir(StrDatoPuerto)
		Catch ex As Exception
		End Try

	End Sub

	Private Sub escribir(ByVal Palabra As String)
		Dim Retorno As String
		Dim RetornoVal As Double
		Dim Lectura As Byte

		Try


			If Me.DgrDetalle.InvokeRequired Then
				Dim DelegadoTextBox As New DelegadoPuertoDoc(AddressOf Dato_a_Textobx)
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

	Private Sub DgrDetalle_CambiaRegistros(sender As Object) Handles DgrDetalle.CambiaRegistros
		'Dim DataRowCount As Integer = DgrDetalle.GridView1.DataRowCount
		'Dim I As Integer
		'For I = 0 To DataRowCount - 1
		'DgrDetalle.GridView1.SetRowCellValue(I, "DocRefD", I + 1)
		'Next

	End Sub
	Private Sub EnterFecha(Sender As Object) Handles DatFecha.TeclaEnter

	End Sub









	Private Sub SaldosPorBodegaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaldosPorBodegaToolStripMenuItem.Click
		Dim Strsql As String
		With DgrDetalle.GridView1
			Strsql = Cl_FuncionesBD.GetSaldosProductos(.GetRowCellValue(.FocusedRowHandle, "Producto"), True)
		End With
		Dim frm As New FrmGrillaAct("Saldo por Bodega", Strsql)
		frm.ShowDialog()
	End Sub

	Private Sub DgrImagenes_Guardar(sender As Object)

		CtrlForma.CmdImagenes.GrabarGrid()

	End Sub


	Private Sub TblProductoP_MostrarMaestro(sender As Object, e As KeyEventArgs) Handles TblProductoP.MostrarMaestro
		Try
			If e.KeyCode = Keys.F11 Then
				CL_FuncionesFormulario.TblProductos_MostrarMaestro(TblProductoP.TxtClave.Text)
			End If
		Catch ex As Exception

		End Try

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


	Private Sub TblTercero_MostrarMaestro(sender As Object, e As KeyEventArgs) Handles TblTercero.MostrarMaestro

		If e.KeyCode = Keys.F11 Then
			CL_FuncionesFormulario.TblTercero_MostrarMaestro(TblTercero.TxtClave.Text)
		End If

	End Sub


	''' <summary>
	''' evento del clic derecho para abrir documentos
	''' </summary>
	''' <param name="sender"></param>
	''' <param name="e"></param>
	Private Sub VerDocumentoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VerDocumentoToolStripMenuItem.Click
		Dim transaccion As String = ""
		Dim documento As Long
		Dim TipoTr As Byte


		Try
			TipoTr = Cl_FuncionesBD.GetTransaccionCampoByte(transaccion, "intCausacion")
		Catch ex As Exception
			TipoTr = ""
		End Try

		CtrlVerDocumentos.MostrarDocumentosGrid(TipoTr, transaccion, documento)
	End Sub



	Private Sub TblDependencia1_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles TblDependencia1.Validating
		Try
			Cl_FuncionesDoc.ValidarTercero(TblTercero, TblDependencia1, TblTransaccion.TxtClave.Text, DatFecha.EditValue, TryCast(TblTercero.TxtClave, BaseEdit), DxErrorProvider, True)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub




	Private Sub DgrAnexos_Guardar(sender As Object)

		CtrlForma.CmdAnexos.GrabarGrid()


	End Sub

	Private Sub TblLoteP_TeclaEnter(Sender As Object) Handles TblLoteP.TeclaEnter
		Dim Lotedoc As String
		Lotedoc = TblLoteP.TxtClave.Text
		If Cl_FuncionesBD.GetLoteCampoString(Lotedoc, TblProductoP.TxtClave.Text, "StrLote") = "" Then
			If MsgBox("Lote No Existe, desea Crearlo ? ", vbYesNo + vbDefaultButton2) = vbYes Then
				Dim Lote As New FrmCreacionLote(TblProductoP.TxtClave.Text, Lotedoc, DatFecha.EditValue)
				Lote.ShowDialog()
				'se asigna cero y luego el lote creado para que crgue la descripcion 
				TblLoteP.TxtClave.Text = 0
				TblLoteP.TxtClave.Text = Lotedoc
			End If

		End If
		Campos3_TeclaEnter(Sender)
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

	Private Sub TblBodega_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles TblBodega.Validating
		'se realiza validacion si la transacion controla existencias
		If (TransaccionG.IntControlExistencias = 2 Or TransaccionG.IntControlExistencias = 3) And (TransaccionG.IntTipoTransaccion = 20 Or TransaccionG.IntTipoTransaccion = 4) Then

			Try

				Control = TblBodega.TxtClave
				DxErrorProvider2.SetError(Control, "")
				DxErrorProvider2.SetIconAlignment(Control, ErrorIconAlignment.BottomRight)

				If Cl_FuncionesBD.GetDocumentoRegistros(TblTransaccion.TxtClave.Text, TxtDocumento.Text) > 0 And DocumentoG.IntBodega <> TblBodega.TxtClave.Text Then
					DxErrorProvider2.SetError(Control, "No se permite cambiar la bodega, el movimiento de la transaccion es salida", ErrorType.Critical)
					Control.Focus()
				End If
			Catch ex As Exception

			End Try
			'se valida si existen registros, de ser asi no se permite cambiar la bodega.


		End If
	End Sub

	Sub ActivaTabTransaccon()
		Try


		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Private Sub DgrExtensiones_Guardar(sender As Object)
		CtrlForma.CmdExtencionesDian.GrabarGrid()
		'' DgrExtensiones.GridView1
	End Sub

	Private Sub LblNumDoc_Click(sender As Object, e As EventArgs) Handles LblNumDoc.Click
		Try
			TxtDocumento.Text = LblNumDoc.Text
		Catch ex As Exception

		End Try
	End Sub

	Private Sub BtnLiquidar_Click(sender As Object, e As EventArgs) Handles BtnLiquidar.Click
		Try
			If CtrlForma.ReecalculaValorUnitario() Then
				Cl_FuncionesForms.MensajeInforma("Proceso Terminado")
			End If
		Catch ex As Exception
			Cl_FuncionesForms.MensajeError(ex.Message)
		End Try
	End Sub
	Private Sub VerDocumentoToolStripMenu_Click(sender As Object, e As EventArgs) Handles VerDocumentoToolStripMenuItem.Click
		Dim transaccion As String
		Dim documento As Long
		Dim TipoTr As Byte

		Try
			With DgrSuma.GridView1
				transaccion = .GetRowCellValue(.FocusedRowHandle, "Tr")
				documento = .GetRowCellValue(.FocusedRowHandle, "Doc")
			End With

			TipoTr = Cl_FuncionesBD.GetTransaccionCampoByte(transaccion, "intCausacion")
			CtrlVerDocumentos.MostrarDocumentosGrid(TipoTr, transaccion, documento)
		Catch ex As Exception

		End Try
	End Sub
	Private Sub VerDocumentoToolStripMenu1_Click(sender As Object, e As EventArgs) Handles VerDocumentoToolStripMenuItem1.Click
		Dim transaccion As String
		Dim documento As Long
		Dim TipoTr As Byte

		Try
			With DgrResta.GridView1
				transaccion = .GetRowCellValue(.FocusedRowHandle, "Tr")
				documento = .GetRowCellValue(.FocusedRowHandle, "Doc")
			End With

			TipoTr = Cl_FuncionesBD.GetTransaccionCampoByte(transaccion, "intCausacion")
			CtrlVerDocumentos.MostrarDocumentosGrid(TipoTr, transaccion, documento)
		Catch ex As Exception

		End Try
	End Sub
End Class