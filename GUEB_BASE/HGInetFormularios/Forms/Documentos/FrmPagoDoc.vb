Option Strict On
Option Explicit On
Imports FworkHgi
Imports HGInetControladores
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports HgiCrmPuntos.PuntosColombia
Imports HgiCrmPuntos.Enumerables

Public Class FrmPagoDoc

	Inherits DevExpress.XtraEditors.XtraForm
	Dim FuncionesForms As New Cl_FuncionesForms(Me)
	Dim FuncionesBd As New Cl_FuncionesBD(Me)
	Dim FuncionesPos As New CL_FuncionesPOS(Me)
	Private CtrlForma As Ctrl_Documentos
	'Se crea para puntos Colombia
	Public DtPC As DataTable = New DataTable()
	Public cmdPC As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
	Public CambiaUsuario As Boolean = False

#Region "Variables Básicas"
	Public CmdPago As Cl_EjecutarSQL
	Dim cmdCartera As New Cl_EjecutarSQL
	'Public StrSql As String
	Public dtcajas As DataTable
	Public IdCaja As String
	Public Transaccion As String
	Public Doc As Integer
	Public Total As Double = 0
	Public Estado As Boolean = False
	Public Pago As Double = 0
	Public Cambio As Double = 0
	Public Tercero As String
	Dim Puntos As Double
	Dim AplicaA As Byte
	Dim DescargaCartera As Boolean = False
	Dim DocCartera As String
	Dim TrCartera As String
	Dim ValorCartera As Double
	Dim PFila As Integer
	Public mintTipoRecibo As String = ""
	Public MintRecibo As Long = 0
	Dim Concepto As String
	Dim CuentaPCGA As String
	Dim CuentaNIIF As String
	Dim TotalPago As Double
	Dim cuota As String
	Dim TipoCartera As String
	Dim Cuotapago As Integer
	Dim grupo As String
	Public IntCopias As Double = 0
	'Dim Origen As Byte
#End Region

	''' <summary>
	''' Constructor
	''' </summary>
	''' <param name="ptransaccion"></param>
	''' <param name="pdoc"></param>
	''' <param name="pvalor"></param>
	''' <remarks></remarks>
	Public Sub New(ByVal ptransaccion As String, ByVal pdoc As Integer, ByVal Pvalor As Double, ByVal ptercero As String)

		' Llamada necesaria para el Diseñador de Windows Forms.
		InitializeComponent()

		' Agregue cualquier inicialización después de la llamada a InitializeComponent().
		Transaccion = ptransaccion
		Doc = pdoc
		Total = Pvalor
		Tercero = ptercero
		mintTipoRecibo = Cl_FuncionesBD.GetTransaccionCampoString(ptransaccion, "IntTipoReciboPago")
		MintRecibo = CLng(Doc)
		'Total = Math.Round(Pvalor, 0)
		'Origen = 1
	End Sub
	''' <summary>
	''' Load del formulario
	''' </summary>
	''' <param name="sender"></param>
	''' <param name="e"></param>
	''' <remarks></remarks>
	Private Sub FrmPagoDoc_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

		'Asignamos el valor a pagar
		'DigitalGauge1.Text = Format(Total, Cl_VariablesGlobales.FormatoValorAD)
		CL_FuncionesPOS.MostrarGauge(DgValor, Total, True)
		'DigitalGauge1a.Text = Format(Total, "#,###.00")
		'DigitalGauge1.Text = Total.ToString
		'DigitalGauge1.Text = FuncionesPOS.formatoNumero(DigitalGauge1.Text)
		DgrPago.ListaValidacion = ({"Banco", "FormaPago"})
		DgrCartera.ListaValidacion = ({"Anticipo"})
		CmdPago = New Cl_EjecutarSQL(1)
		AplicaA = Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "IntTipoPago")
		MostrarCartera(Tercero, "0")

		Select Case Cl_VariablesGlobales.TipoPuntos
			Case 0
				BtnConPuntos.Visible = False
			Case 2
				'If Ctrl_Documentos.TerceroTienePuntosColombia = True Then
				Ctrl_Documentos.TransaccionManejaPuntosColombia = Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "intManejaPuntos")
				If Ctrl_Documentos.TransaccionManejaPuntosColombia = 1 Then
					'Ctrl_Documentos.TerceroPuntosColombia = Tercero
					Cl_VariablesGlobales.TerceroActual = Tercero
					Cl_FuncionesGenerales.ValidaterceroPuntosColombia(Ctrl_Documentos.TerceroPuntosColombia, Ctrl_Documentos.TerceroTienePuntosColombia, Ctrl_Documentos.PinRedimirPuntosColombia, Ctrl_Documentos.TransaccionManejaPuntosColombia, Ctrl_Documentos.TipoDocumentoPuntosColombia, Ctrl_Documentos.DocumentoConsecutivoActual, Transaccion, Ctrl_Documentos.PuntosColombiaDisponible, Ctrl_Documentos.PlataDisponiblePuntosColombia, Ctrl_Documentos.OperacionesPC, Ctrl_Documentos.TokenPuntosColombia, Ctrl_Documentos.ValorPuntosColombia, False)
					If Ctrl_Documentos.OperacionesPC.Redimir = True Then
						BtnConPuntos.Text = "PUNTOS COLOMBIA"
						Try
							'Puntos Colombia
							'Valida si el documento tiene alguna transacción exitosa de de redencion o acumulación para entonces Bloquear el Documento
							Dim DtTransaccionPC As DataTable = New DataTable()
							'El parametro TipoTransaccion es para que pueda buscar tanto las transacciones de redención, como las de acumulación y asi cancelar ambas, en caso de que las tenga.
							'cuando esta en cero, busca todas.
							DtTransaccionPC = Cl_FuncionesBD.ObtenerTransaccionPC(CInt(Transaccion), Doc, String.Format("{0},{1}", TipoTransaccion.Redencion.GetHashCode(), TipoTransaccion.Acumulacion.GetHashCode), 1)
							If DtTransaccionPC.Rows.Count() > 0 Then
								BtnAceptar.Enabled = False
								BtnConPuntos.Enabled = False
								BtnImprime2.Enabled = False
								BtnNoImprime.Enabled = False
								BtnAplicarAnticipo.Enabled = False
								DgrPago.Enabled = False
							Else
								BtnAceptar.Enabled = True
								BtnConPuntos.Enabled = True
								BtnImprime2.Enabled = True
								BtnNoImprime.Enabled = True
								BtnAplicarAnticipo.Enabled = True
								DgrPago.Enabled = True
							End If
						Catch ex As Exception

						End Try
					Else
						BtnConPuntos.Visible = False
					End If
				Else
					Ctrl_Documentos.OperacionesPC.Acumular = False
					Ctrl_Documentos.OperacionesPC.Redimir = False
					Ctrl_Documentos.OperacionesPC.AnularAcumulacion = False
					Ctrl_Documentos.OperacionesPC.AnularRedencion = False
					BtnConPuntos.Visible = False
				End If
		End Select

		With DgrPago
			Me.Focus()
		End With
		LeerDetallePago()
	End Sub



	Private Sub LeerDetallePago()
		Try
			With DgrPago
				Try

					.DataSource = CmdPago.SelectSqlDataSet(Cl_FuncionesBD.GetSqlDetallePago(Transaccion, Doc), "TB1").Tables("TB1")
					CmdPago.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
					CmdPago.ds.Tables("TB1").Columns("Transaccion").DefaultValue = Transaccion
					CmdPago.ds.Tables("TB1").Columns("Documento").DefaultValue = Doc
					CmdPago.ds.Tables("TB1").Columns("FormaPago").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblFormasDePAgo")
					CmdPago.ds.Tables("TB1").Columns("DocRef").DefaultValue = 0

					If Cl_VariablesGlobales.MostrarBanco Then
						CmdPago.ds.Tables("TB1").Columns("Banco").DefaultValue = Cl_FuncionesBD.GetBancoFpago(CInt(Cl_FuncionesBD.GetDefectoTabla("TblFormasDePAgo")))
					Else
						CmdPago.ds.Tables("TB1").Columns("Banco").DefaultValue = 0

					End If

					.GridView1.Columns("IdRegistro").Visible = False
					.GridView1.Columns("Empresa").Visible = False
					.GridView1.Columns("Transaccion").Visible = False
					.GridView1.Columns("Documento").Visible = False
					.GridView1.Columns("Puntos").Visible = False
					.GridView1.Columns("Transref").Visible = False
					.GridView1.Columns("Banco").Visible = Cl_VariablesGlobales.MostrarBanco


					'.GridView1.Columns("FormaPago").ColumnEdit = Cl_Funciones.GetHgiLookup("TblFormasdePago", 2)
					.GridView1.Columns("FormaPago").Tag = "TblFormasdePago"
					.GridView1.Columns("Banco").Tag = "TblBancos"
					'.GridView1.Columns("Denominacion").ColumnEdit = Cl_Funciones.GetHgiLookup("TblDenominaciones", 2)
					'.GridView1.Columns("Valor").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
					'.GridView1.Columns("Valor").DisplayFormat.FormatString = "n"
					.GridView1.Columns("Observaciones").ColumnEdit = Cl_VariablesGlobales.FmtMemo

					DgrPago.PonerFormatoColumna("Valor", Cl_VariablesGlobales.RePFormatoValorTot)
					DgrPago.PonerTotalGrid("Valor", 1)
					DgrPago.GridView1.OptionsView.ShowFooter = False

					DgrPago.SetOpcionesDocumento()
					DgrPago.Formatogrid(False)
					.GridView1.Columns("FormaPago").Width = 100
					.GridView1.Columns("Banco").Width = 100
					'    .GridView1.Columns("Denominacion").Width = 150
					.GridView1.Columns("DocRef").Width = 100
					.GridView1.Columns("Observaciones").Width = 100
					.GridView1.Columns("Valor").Width = 100
					DgrPago.AltoAnchoGrid(390, 390, 4)


					.Focus()
					.GridView1.Focus()
					.GridView1.FocusedColumn() = .GridView1.Columns("Valor")
					.GridView1.MoveLast()

					'System.Windows.Forms.Application.DoEvents()
					'SendKeys.Send("{TAB}")
					'SendKeys.Send("{DOWN}")


				Catch ex As Exception

				End Try


			End With
			ActualizarTotal()
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Me.Close()
		End Try
	End Sub


	Public Sub MostrarCartera(ByVal PTercero As String, ByVal PDependencia As String)
		Dim StrSql As String
		Dim StrCondicion As String = ""
		StrSql = Cl_FuncionesBD.GetCartera(PTercero, PDependencia, Transaccion, AplicaA, 2)

		DgrCartera.DataSource = cmdCartera.SelectSqlDataSet(StrSql, "TB1").Tables(0)
		With DgrCartera.GridView1
			''.OptionsView.ShowFooter = True
			.Columns("Inmueble").Visible = False
			.Columns("Empresa").Visible = False
			If Cl_VariablesGlobales.IntPersonalizacion = Cl_VariablesGlobales._IntPersonalizacion.PH Then
				.Columns("Inmueble").Visible = True

			End If

			.Columns("Cuota").Visible = False
			.Columns("Grupo").Visible = False
			.Columns("Tc").Visible = False
			.Columns("Edad").Visible = False
			.Columns("DocRef").Visible = False
			.Columns("Referencia").Visible = False
			.Columns("Fecha").Visible = False
			.Columns("Doc").DisplayFormat.FormatString = ""
			'.Columns("Valor").
			.Columns("Aplicar").ColumnEdit = Cl_VariablesGlobales.RePFormatoValorTot
			DgrCartera.AltoAnchoGrid(390, 400, 4)
			'coloca los totales
			DgrCartera.PonerTotalGrid("Valor", 1)
			DgrCartera.PonerTotalGrid("Aplicar", 1)
			''deshabilita la edicion de las siguientes columnas
			.Columns("Tr").OptionsColumn.AllowFocus = False
			.Columns("Des").OptionsColumn.AllowFocus = False
			.Columns("Doc").OptionsColumn.AllowFocus = False
			.Columns("Valor").OptionsColumn.AllowFocus = False

			.FocusedColumn() = .Columns("Aplicar")
			.MoveLast()
			DgrCartera.Formatogrid(False)
		End With

	End Sub



	''' <summary>
	''' Actualiza los totales del formulario
	''' </summary>
	''' <remarks></remarks>
	Private Sub ActualizarTotal()
		Dim IntCantidad As Double
		Dim IntVrUnitario As Double
		Dim IntValor As Double
		Dim Total As Double = 0

		Try
			With DgrPago.GridView1
				Try
					IntCantidad = CDbl(.GetRowCellValue(.FocusedRowHandle, "Cant"))
				Catch ex As Exception
					IntCantidad = 0
				End Try
				TrCartera = .GetRowCellValue(.FocusedRowHandle, "Transref").ToString()
				DocCartera = .GetRowCellValue(.FocusedRowHandle, "DocRef").ToString()
				ValorCartera = CDbl(.GetRowCellValue(.FocusedRowHandle, "Valor"))
				IntVrUnitario = CDbl(.GetRowCellValue(.FocusedRowHandle, "VrUnitario"))
				'Cuotapago = CDbl(.GetRowCellValue(.FocusedRowHandle, "IdRegistro"))
				'Se cambia a que la cuota sea la misma que la que esta en Cartera
				Cuotapago = CInt(cuota)
				'IntVrTotal = IntCantidad * IntVrUnitario
				'.SetRowCellValue(.FocusedRowHandle, "Total", IntVrTotal)
			End With
		Catch ex As Exception
			DgrPago.GridView1.SetRowCellValue(DgrPago.GridView1.FocusedRowHandle, "Cant", 0)
			DgrPago.GridView1.SetRowCellValue(DgrPago.GridView1.FocusedRowHandle, "VrUnitario", 0)
			DgrPago.GridView1.SetRowCellValue(DgrPago.GridView1.FocusedRowHandle, "Valor", IntValor)
		End Try

		Total = CDbl(DgValor.Text)

		Pago = CDbl(DgrPago.GridView1.Columns("Valor").SummaryItem.SummaryValue)
		Cambio = Pago - Total
		'Se asigna el cambio a la variable global para poder restar el cambio a la forma de pago efectivo al momento de reportar la acumulación con Puntos Colombia
		Ctrl_Documentos.CambioPuntosColombia = Cambio
		'DigitalGauge2.Text = Format(Pago, "#,###.00")
		'DigitalGauge2.Text = Pago.ToString
		CL_FuncionesPOS.MostrarGauge(DgPago, Pago, True)
		'DigitalGauge2.Text = FuncionesPOS.formatoNumero(DigitalGauge2.Text)

		'DigitalGauge3.Text = Format(Cambio, "#,###.00")
		'DigitalGauge3.Text = Cambio.ToString
		CL_FuncionesPOS.MostrarGauge(DgCambio, Cambio, True)
		'DigitalGauge3.Text = FuncionesPOS.formatoNumero(Cambio.ToString)
	End Sub

	Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click

		Grabar(True)

		'AcumularPC()
		IntCopias = 1
	End Sub
	Private Sub Grabar(ByVal PEstado As Boolean)
		Try

			Dim Strsql As String
			Dim PPuntos As Double = 0
			Dim PPuntos1 As Double = 0
			Dim ManejoPuntos As Double = Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "intManejaPuntos")

			If Cambio < 0 Then
				'If MessageBox.Show(Cl_VariablesGlobales.FormaActual, "El documento no ha sido cancelado en su totalidad desea guardar este saldo negativo", "HGInet", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) = Windows.Forms.DialogResult.Yes Then
				'End If
				Cl_FuncionesForms.MensajeAdvertencia("El documento no ha sido cancelado en su totalidad")
				If PEstado = False Then
					Me.Close()
				End If
				Exit Sub

			Else
			End If
			If ManejoPuntos = 1 Or ManejoPuntos = 2 Then
				If CmdPago.ds.Tables("TB1").Rows.Count() > 0 Then
					Dim Puntos As Double
					Dim IntBase As Double
					Dim GintPuntos1 As Integer = 1

					Dim j As Integer
					For j = 0 To CmdPago.ds.Tables("TB1").Rows.Count() - 1

						'Se hace validación de tipo de puntos ya que con puntos colombia el valor de los puntos no esta en base de datos
						'El valor llega al consultar el balance el tercero
						Select Case Cl_VariablesGlobales.TipoPuntos
							Case 1

								Try
									Puntos = Cl_FuncionesBD.GetPuntosFPagoCampo(CDbl(CmdPago.ds.Tables("TB1").Rows(j)("FormaPago")))

								Catch ex As Exception
									Puntos = 0
								End Try

								'Obtiene el valor base para el calculo de los puntos
								IntBase = Cl_FuncionesBD.GetPuntosXFPagoValorTotal(CDbl(CmdPago.ds.Tables("TB1").Rows(j)("FormaPago")))
								If IntBase > 0 Then
									If CDbl(CmdPago.ds.Tables("TB1").Rows(j)("Valor")) >= IntBase Then
										PPuntos = (CDbl(CmdPago.ds.Tables("TB1").Rows(j)("Valor")) * Puntos) / IntBase
										PPuntos = Math.Round(PPuntos, 0, MidpointRounding.AwayFromZero)
									Else
										PPuntos = 0
									End If
								Else
									PPuntos = 0
								End If
							Case 2
								'El valor de puntos colombia se almacena en la variable ValorPuntosColombia de variables globales
								'ya que este valor viene en el balance del tercero
								Puntos = Ctrl_Documentos.ValorPuntosColombia
								'Aqui se debe validar si realmente este bien que se coloque un enumerable para indicar el tipo de pago puntos
								If CDbl(CmdPago.ds.Tables("TB1").Rows(j)("FormaPago")) = 11 Then
									PPuntos = (CDbl(CmdPago.ds.Tables("TB1").Rows(j)("Valor")) / Puntos)
									PPuntos = Math.Round(PPuntos, 0, MidpointRounding.AwayFromZero)
								Else
									PPuntos = 0
								End If


						End Select


						If ManejoPuntos = 1 Then 'Suma puntos
							PPuntos1 += PPuntos
						ElseIf ManejoPuntos = 2 Then 'Resta puntos
							PPuntos1 += PPuntos * -1
						End If

					Next

				End If
			End If
			CmdPago.GrabarGrid()
			'Siempre crea el documento auxiliar a si el documento tenga consecutivo al imprimir o al grabar.
			If Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "intGenDocumentoCar") = 1 Then
				Cl_FuncionesGenerales.CreaCredito(Transaccion, Doc, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)
			End If

			Strsql = "Update TblDocumentos" & vbCrLf
			Strsql += "Set intCambio =" & Cambio & vbCrLf
			Strsql += ",intPago =" & Pago & vbCrLf
			If Cl_VariablesGlobales.IdAplicativo = 4 Then
				If ManejoPuntos = 1 Then
					Strsql += ",intPuntos =  intPuntos + " & PPuntos1 & vbCrLf
				End If
			Else
				'se valida si maneja puntos
				If ManejoPuntos = 1 Then
					If Cl_FuncionesBD.GetDocumentoCampoByte(Transaccion, Doc, "IntCartera") = 1 Then
						Strsql += ",intPuntos =  " & PPuntos1 & vbCrLf
					Else
						Strsql += ",intPuntos =  intPuntos + " & PPuntos1 & vbCrLf

					End If


				End If
			End If

			Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And IntTransaccion = '" & Transaccion & "'" & vbCrLf
			Strsql += "And IntDocumento = " & Doc & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			'Se agrega validacion que el valor del detalle en pago sea igual al que se va a ingresar.
			Dim total_pagoDet As Double
			total_pagoDet = Cl_FuncionesBD.GetPagoTotalDetalle(mintTipoRecibo, MintRecibo)
			If TotalPago <> total_pagoDet Then
				TotalPago = total_pagoDet
			End If

			If TotalPago <> 0 Then
				GrabarDetalle("0", "0", TotalPago * -1, 1, "0")
			End If

			'[735933]
			If PEstado = True Then
				cerrarSesion()
			End If

			Estado = PEstado
			Me.Close()

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Private Sub HgiBtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiBtnCancelar.Click
		Grabar(False)

	End Sub
	Private Sub Salir()
		Me.Close()
	End Sub

	Private Sub DgrPago_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrPago.CambiaColumna
		Dim Respuesta As Byte
		Dim PMensaje As String = ""
		Dim strcampo As String = ""
		Dim FPago As Integer
		ActualizarTotal()

		With DgrPago.GridView1
			Try
				strcampo = e.PrevFocusedColumn.FieldName
				'Si la columna es forma de pago, se asigna el banco asociado a la Forma de pago
				If strcampo = "FormaPago" Then
					FPago = CInt(.GetRowCellValue(.FocusedRowHandle, "FormaPago"))
					.SetRowCellValue(.FocusedRowHandle, "Banco", Cl_FuncionesBD.GetBancoFpago(FPago))
				End If
			Catch ex As Exception

			End Try

		End With
		With DgrPago.GridView1
			Select Case Respuesta
				Case 0
					DgrPago.MostrarMensaje(.Columns(strcampo), "", ErrorType.None)
				Case 1
					DgrPago.MostrarMensaje(.Columns(strcampo), PMensaje, ErrorType.Warning)
				Case 2
					DgrPago.MostrarMensaje(.Columns(strcampo), PMensaje, ErrorType.Critical)
			End Select
		End With
	End Sub

	Private Sub DgrPago_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrPago.CambiaFila
		Dim Fpago As String
		ActualizarTotal()

		Fpago = DgrPago.GridView1.GetRowCellValue(DgrPago.GridView1.FocusedRowHandle, "FormaPago").ToString

		If Cl_FuncionesBD.GetFPagoCampoString(Fpago, "IntConsulta") = "0" Then
			Cl_FuncionesForms.MensajeCritico("Forma de pago " & Fpago & "(" & Cl_FuncionesBD.GetFPagoCampoString(Fpago, "StrDescripcion") & ") esta inactiva")
			DgrPago.GridView1.SetRowCellValue(DgrPago.GridView1.FocusedRowHandle, "FormaPago", 0)
		End If

		If DescargaCartera = True Then
			With DgrPago.GridView1
				Try
					ElaboraPago(Transaccion, TrCartera, DocCartera, (ValorCartera * -1))
				Catch ex As Exception

				End Try
			End With
			DescargaCartera = False
			'MostrarCartera(Tercero, "0")
		End If




	End Sub

	Private Sub DgrPago_Guardar(ByVal sender As Object) Handles DgrPago.Guardar
		'709433	- Si presenta inconsistencia al grabar el detalle del pago se inhabilitan los botones
		If CmdPago.GrabarGrid() = False Then
			BtnAceptar.Enabled = False
			BtnImprime2.Enabled = False
			BtnNoImprime.Enabled = False
		Else
			If BtnAceptar.Enabled = False Or BtnImprime2.Enabled = False Or BtnNoImprime.Enabled = False Then
				BtnAceptar.Enabled = True
				BtnImprime2.Enabled = True
				BtnNoImprime.Enabled = True
			End If
		End If
	End Sub

	Private Sub DgrPago_Salir(ByVal sender As Object) Handles DgrPago.Salir

		Salir()
	End Sub

	Private Sub DgrPago_TeclaFuncion1(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DgrPago.TeclaFuncion

		If e.KeyCode = Keys.F3 Then
			BtnAceptar.Focus()
		End If

		If e.KeyCode = Keys.F8 Then
			Dim Val As Double
			Dim FPago As Object
			Dim FPagoDefecto As Object = Cl_FuncionesBD.GetDefectoTabla("TblFormasDePAgo")


			Val = Math.Abs(CDbl(Cambio.ToString))
			If Val > 0 Then
				With DgrPago.GridView1
					FPago = .GetRowCellValue(.FocusedRowHandle, "FormaPago")

					If (DgrPago.GridView1.RowCount = 1 And Not .FocusedColumn.FieldName = "FormaPago") Then
						If IsNothing(FPago) Then
							.AddNewRow()
							.FocusedRowHandle = .FocusedRowHandle
						End If
					End If

					If IsNothing(FPago) Then
						.SetRowCellValue(.FocusedRowHandle, "FormaPago", FPagoDefecto)
					End If
					.SetRowCellValue(.FocusedRowHandle, "Valor", Val)
				End With
			End If
			DgrPago.GridView1.ShowEditor()
			BtnAceptar.Focus()
		End If
	End Sub


	Private Sub DgrPago_ValidateRow(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs) Handles DgrPago.ValidateRow
		ActualizarTotal()
	End Sub

	Private Sub GaugeControl1_Click(sender As Object, e As EventArgs)

	End Sub

	Private Sub BtnConPuntos_Click(sender As Object, e As EventArgs) Handles BtnConPuntos.Click
		Dim FrmPuntos As New FrmRedimirPuntos(Transaccion, Doc, Tercero)
		FrmPuntos.ShowDialog(Me)

		If FrmPuntos.PuntosRedim = True Then
			LeerDetallePago()
		End If

	End Sub


	Private Sub DgrCartera_DoubleClick(sender As Object, e As EventArgs) Handles DgrCartera.DoubleClick

		Try
			With DgrCartera.GridView1
				PFila = .FocusedRowHandle
				.SetRowCellValue(.FocusedRowHandle, "Aplicar", CDbl(DgrCartera.GridView1.GetRowCellDisplayText(PFila, "Valor")) * -1)
				.Focus()
				.FocusedColumn = .Columns("Aplicar")
				SendKeys.Send("{TAB}")
			End With
			'                  
		Catch ex As Exception

		End Try

		'Try


		'	With DgrCartera.GridView1
		'		PFila = .FocusedRowHandle
		'		cuota = .GetRowCellDisplayText(PFila, "Cuota")
		'		grupo = .GetRowCellDisplayText(PFila, "Grupo")
		'          End With
		'          If cuota <> "" Then
		'              DgrPago.GridView1.AddNewRow()
		'              With DgrPago.GridView1
		'                  '.SetRowCellValue(.FocusedRowHandle, "IdRegistro", 1)
		'                  .SetRowCellValue(.FocusedRowHandle, "Empresa", Cl_VariablesGlobales.EmpresaActual)
		'                  .SetRowCellValue(.FocusedRowHandle, "Transaccion", Transaccion)
		'                  .SetRowCellValue(.FocusedRowHandle, "Documento", Doc)
		'                  .SetRowCellValue(.FocusedRowHandle, "FormaPago", Cl_FuncionesBD.GetTransaccionCampoString(DgrCartera.GridView1.GetRowCellDisplayText(PFila, "Tr"), "StrFPAnticiposDef"))
		'                  .SetRowCellValue(.FocusedRowHandle, "Puntos", 0)
		'                  .SetRowCellValue(.FocusedRowHandle, "DocRef", DgrCartera.GridView1.GetRowCellDisplayText(PFila, "Doc"))
		'                  .SetRowCellValue(.FocusedRowHandle, "Transref", DgrCartera.GridView1.GetRowCellDisplayText(PFila, "Tr"))
		'                  .SetRowCellValue(.FocusedRowHandle, "Valor", CDbl(DgrCartera.GridView1.GetRowCellDisplayText(PFila, "Valor")) * -1)
		'              End With

		'              CmdPago.GrabarGrid()
		'              DgrPago.GridView1.AddNewRow()
		'              LeerDetallePago()
		'              DescargaCartera = True
		'          Else
		'              DescargaCartera = False
		'          End If

		'      Catch ex As Exception
		'          Cl_Funciones.DesplegarError(ex)
		'          DescargaCartera = False
		'End Try



	End Sub
	Private Sub ElaboraPago(ByVal PTransaccionFactura As String, ByVal PTransaccionCartera As String, ByVal PDocumento As String, ByVal PValor As Double)


		Dim Strsql As String


		Try

			Concepto = Cl_FuncionesBD.GetDefectoTabla("TblConceptosPago")
			TotalPago += PValor
			CuentaPCGA = Cl_FuncionesBD.GetConceptoPagoCampoString(Concepto, "StrCuentaPCGA")
			CuentaNIIF = Cl_FuncionesBD.GetConceptoPagoCampoString(Concepto, "StrCuentaNIIF")
			mintTipoRecibo = Cl_FuncionesBD.GetTransaccionCampoString(PTransaccionFactura, "IntTipoReciboPago")
			MintRecibo = CLng(Doc)

			If Cl_FuncionesBD.GetDocPagosCampoInteger(mintTipoRecibo, MintRecibo, "IntRecibo") = 0 Then
				Strsql = " INSERT INTO TblDocPagos ( IntEmpresa, IntTipoRecibo, IntRecibo, DatFecha, StrTercero, IntAno, IntPeriodo, DatFechaPago, StrUsuarioGra )"
				Strsql += "  SELECT TblDocumentos.IntEmpresa, '" & mintTipoRecibo & "' AS Expr1, " & MintRecibo & " AS Expr2, TblDocumentos.DatFecha, TblDocumentos.StrTercero, TblDocumentos.IntAno, TblDocumentos.IntPeriodo, TblDocumentos.DatFecha, '" & Cl_VariablesGlobales.Usuario.Nombre & "' as usuario"
				Strsql += " From TblDocumentos"
				Strsql += " WHERE TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
				Strsql += " And TblDocumentos.IntTransaccion = '" & Transaccion & "'"
				Strsql += " AND TblDocumentos.IntDocumento = " & Doc
				Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			End If
			'se consulta el tipo de pago asociado al al documento para realziar el detalle del pago con este tipo.
			Dim TipocarteraRegistro As String = Cl_FuncionesBD.GetCarteraTipoCartera(PTransaccionCartera, CInt(PDocumento))
			GrabarDetalle(PTransaccionCartera, PDocumento, PValor, Cuotapago, TipocarteraRegistro)


		Catch ex As Exception

		End Try

	End Sub

	Private Sub DgrPago_EliminaFila(sender As Object, e As DevExpress.Data.RowDeletedEventArgs) Handles DgrPago.EliminaFila
		Dim Strsql As String = ""
		Dim i As Integer
		Dim DetallePago As New Cl_EjecutarSQL

		CmdPago.GrabarGrid()

		Try
			If mintTipoRecibo = "" Then
				mintTipoRecibo = Cl_FuncionesBD.GetTransaccionCampoString(TrCartera, "IntTipoReciboPago")

			End If
			If DgrPago.GridView1.RowCount() = 1 Then
				FuncionesBd.EliminaDocumentoPago(mintTipoRecibo, MintRecibo, False, "", 0)
				TotalPago = 0
			Else
				'se valida si el numero del recibo de pago es cero si es cero se asigna el numero de documento
				If MintRecibo = 0 Then
					MintRecibo = Doc
				End If
				Strsql = "Select * from TblDetallePagos" & vbCrLf
				Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				Strsql += "And IntTipoRecibo = '" & mintTipoRecibo & "'" & vbCrLf
				Strsql += "And IntRecibo =" & MintRecibo & vbCrLf

				Dim cmdDetalle As New Cl_EjecutarSQL

				Dim dt As DataTable = cmdDetalle.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
				If dt.Rows.Count > 0 Then
					Dim dtpagos As DataTable = DetallePago.SelectSqlDataSet(Cl_FuncionesBD.GetSqlDetallePago(Transaccion, Doc), "TB1").Tables("TB1")

					For i = 0 To dt.Rows.Count - 1

						'Valida si el registro que esta en el documento de pago se tiene en la grid de pago
						If CDbl(dt.Rows(i)("IntDocumento")) = CDbl(DocCartera) Then
							Strsql = "Delete From TblDetallePagos" & vbCrLf
							Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
							Strsql += "And IntTipoRecibo = '" & mintTipoRecibo & "'" & vbCrLf
							Strsql += "And IntRecibo =" & MintRecibo & vbCrLf
							Strsql += "And IntDocumento =" & dt.Rows(i)("IntDocumento").ToString() & vbCrLf
							Strsql += "And IntTransaccion = '" & dt.Rows(i)("IntTransaccion").ToString() & "'" & vbCrLf

							If Cl_Funciones.EjecutaInstruccion(Strsql, 1) = "OK" Then
								TotalPago -= CDbl(dt.Rows(i)("IntPago"))
							End If
							'Se agrega validacion para que elimine el item en valor contrario en el pago
						ElseIf CDbl(dt.Rows(i)("IntDocumento")) = 0 And CDbl(dt.Rows(i)("IntTransaccion")) = 0 Then
							Strsql = "Delete From TblDetallePagos" & vbCrLf
							Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
							Strsql += "And IntTipoRecibo = '" & mintTipoRecibo & "'" & vbCrLf
							Strsql += "And IntRecibo =" & MintRecibo & vbCrLf
							Strsql += "And IntDocumento =" & dt.Rows(i)("IntDocumento").ToString() & vbCrLf
							Strsql += "And IntTransaccion = '" & dt.Rows(i)("IntTransaccion").ToString() & "'" & vbCrLf

							If Cl_Funciones.EjecutaInstruccion(Strsql, 1) = "OK" Then
								TotalPago -= CDbl(dt.Rows(i)("IntPago"))
							End If


						End If

					Next
				End If

			End If
			MostrarCartera(Tercero, "0")


		Catch ex As Exception

		End Try



	End Sub
	''' <summary>
	''' Graba el detalle en el documento de pagos
	''' </summary>
	''' <param name="PTransaccion">Transaccion</param>
	''' <param name="PDocumento">Documento</param>
	''' <param name="PValor">Valor</param>
	''' <remarks></remarks>
	Private Sub GrabarDetalle(ByVal PTransaccion As String, ByVal PDocumento As String, ByVal PValor As Double, ByVal PCuota As Double, ByVal PTipocartera As String)
		Dim Strsql As String
		'se hace validacion si el grupo o el concepto estan en blanco para hacer asignar cero.
		'esto es cuando se abre el formualrio y se da cancelar que no carga estos parametros
		If grupo = Nothing Then
			grupo = "0"
		End If

		If Concepto = Nothing Then
			Concepto = "0"
		End If
		If CuentaPCGA = Nothing Then
			CuentaPCGA = "0"
		End If
		If CuentaNIIF = Nothing Then
			CuentaNIIF = "0"
		End If
		Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += ", '" & mintTipoRecibo & "' AS Expr1" & vbCrLf
		Strsql += ", " & MintRecibo & " AS Expr2" & vbCrLf
		Strsql += "," & Cl_FuncionesBD.GetDetallePagoIdRegistro(mintTipoRecibo, MintRecibo) & " AS Row" & vbCrLf
		Strsql += ",'" & PTransaccion & "'" & vbCrLf
		Strsql += "," & PDocumento & vbCrLf
		Strsql += ", " & PCuota & vbCrLf
		Strsql += ", '" & grupo & "'" & vbCrLf
		Strsql += ", '" & PTipocartera & "'" & vbCrLf
		Strsql += ", '" & Concepto & "' AS Expr3" & vbCrLf
		Strsql += "," & PValor & vbCrLf
		Strsql += "," & PDocumento & vbCrLf
		Strsql += ",'" & Tercero & "'" & vbCrLf
		Strsql += ",2" & vbCrLf & vbCrLf
		Strsql += ",'" & CuentaPCGA & "'" & vbCrLf & vbCrLf
		Strsql += ",'" & CuentaNIIF & "'" & vbCrLf & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",''" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf

		Cl_FuncionesBD.TblDetallePagosInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)
	End Sub

	Private Sub BtnNoImprime_Click(sender As Object, e As EventArgs) Handles BtnNoImprime.Click
		Grabar(True)
		IntCopias = 0
	End Sub

	Private Sub BtnImprime2_Click(sender As Object, e As EventArgs) Handles BtnImprime2.Click
		Grabar(True)
		IntCopias = 2
	End Sub

	'Private Sub DgrCartera_EditorKeyDown(sender As Object, e As KeyEventArgs) Handles DgrCartera.EditorKeyDown
	'    Dim vr1 As Double
	'    Dim vr2 As Double
	'    Try
	'        With DgrCartera.GridView1
	'            vr1 = CDbl(.GetRowCellDisplayText(PFila, "Aplicar"))
	'            vr2 = CDbl(.GetRowCellDisplayText(PFila, "Valor")) * -1
	'            If vr1 > vr2 Then
	'                .SetRowCellValue(.FocusedRowHandle, "Aplicar", vr2)
	'            End If
	'        End With
	'    Catch ex As Exception

	'    End Try
	'End Sub

	Private Sub DgrCartera_KeyDown(sender As Object, e As KeyEventArgs) Handles DgrCartera.KeyDown

		Dim vr1 As Double
		Dim vr2 As Double
		Try
			With DgrCartera.GridView1
				vr1 = CDbl(.GetRowCellDisplayText(PFila, "Aplicar"))
				vr2 = CDbl(.GetRowCellDisplayText(PFila, "Valor")) * -1
				If vr1 > vr2 Then
					.SetRowCellValue(.FocusedRowHandle, "Aplicar", vr2)
				End If
			End With
		Catch ex As Exception

		End Try
		'Dim j As Integer
		'For j = 0 To DgrDetalle.GridView1.RowCount - 1

		'Next
	End Sub

	Private Sub DgrCartera_ValidatingEditor(sender As Object, e As Controls.BaseContainerValidateEditorEventArgs) Handles DgrCartera.ValidatingEditor
		Dim vr1 As Double
		Dim vr2 As Double
		Dim Respuesta As Byte = 0
		Dim Mensaje As String = ""
		Try
			With DgrCartera.GridView1
				PFila = .FocusedRowHandle
				vr1 = CDbl(.ActiveEditor.EditValue)
				vr2 = CDbl(.GetRowCellDisplayText(PFila, "Valor")) * -1
				If vr1 > vr2 Then
					Respuesta = 2
					Mensaje = " Valor valor supera el anticipo"
				End If


			End With
			'valida si se genero error en el valor del anticipo
			If Respuesta = 2 Then
				e.ErrorText = Mensaje
				e.Valid = False
			End If
			DgrCartera.Valido = e.Valid
		Catch ex As Exception

		End Try
	End Sub

	Private Sub BtnAplicarAnticipo_Click(sender As Object, e As EventArgs) Handles BtnAplicarAnticipo.Click
		Dim j As Integer
		Dim Anticipo As Double
		Dim DocRef As String
		Dim Tr As String
		For j = 0 To DgrCartera.GridView1.RowCount - 2
			DgrCartera.GridView1.FocusedRowHandle = j
			PFila = DgrCartera.GridView1.FocusedRowHandle

			Try
				'se capura el valor del anticipo
				Try
					Anticipo = CDbl(DgrCartera.GridView1.GetRowCellDisplayText(PFila, "Aplicar"))
				Catch ex As Exception
					Anticipo = 0
				End Try
				'valida si el valor a aplicar es mayor a un peso
				If Anticipo >= 1 Then

					With DgrCartera.GridView1
						cuota = .GetRowCellDisplayText(PFila, "Cuota")
						TipoCartera = .GetRowCellDisplayText(PFila, "Tc")
						grupo = .GetRowCellDisplayText(PFila, "Grupo")
						DocRef = DgrCartera.GridView1.GetRowCellDisplayText(PFila, "Doc")
						Tr = DgrCartera.GridView1.GetRowCellDisplayText(PFila, "Tr")
					End With
					If cuota <> "" Then
						DgrPago.GridView1.AddNewRow()
						With DgrPago.GridView1
							'.SetRowCellValue(.FocusedRowHandle, "IdRegistro", 1)
							.SetRowCellValue(.FocusedRowHandle, "Empresa", Cl_VariablesGlobales.EmpresaActual)
							.SetRowCellValue(.FocusedRowHandle, "Transaccion", Transaccion)
							.SetRowCellValue(.FocusedRowHandle, "Documento", Doc)
							.SetRowCellValue(.FocusedRowHandle, "FormaPago", Cl_FuncionesBD.GetTransaccionCampoString(Tr, "StrFPAnticiposDef"))
							.SetRowCellValue(.FocusedRowHandle, "Puntos", 0)
							.SetRowCellValue(.FocusedRowHandle, "DocRef", DocRef)
							.SetRowCellValue(.FocusedRowHandle, "Transref", Tr)
							.SetRowCellValue(.FocusedRowHandle, "Valor", Anticipo)
						End With

						CmdPago.GrabarGrid()
						DescargaCartera = True
						If DgrCartera.GridView1.RowCount - 1 = j Then
							DgrPago.GridView1.AddNewRow()
							LeerDetallePago()
						End If
					Else
						DescargaCartera = False
					End If
				End If
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
				DescargaCartera = False
			End Try
		Next
		DgrPago.GridView1.AddNewRow()
		LeerDetallePago()
		MostrarCartera(Tercero, "0")
	End Sub
	Sub cerrarSesion()
		If Cl_VariablesGlobales.Usuario.UsuarioIni <> "" Then
			Cl_VariablesGlobales.Usuario.Nombre = Cl_VariablesGlobales.Usuario.Nombre.Replace(String.Format(" - (Cambió a: {0})", Cl_VariablesGlobales.Usuario.Usuario), "")
			Cl_VariablesGlobales.Usuario.Usuario = Cl_VariablesGlobales.Usuario.UsuarioIni
			Cl_VariablesGlobales.Usuario.UsuarioIni = ""

			Cl_Versiones.ActulizaPantalla()
			CambiaUsuario = True
		End If
	End Sub

	Private Sub DgrPago_Click(sender As Object, e As EventArgs) Handles DgrPago.Click
		Dim foco As String = DgrPago.GridView1.FocusedColumn.FieldName

		If foco = "FormaPago" Or foco = "Banco" Then
			DgrPago.GridView1.ShowEditor()
		End If
	End Sub
End Class