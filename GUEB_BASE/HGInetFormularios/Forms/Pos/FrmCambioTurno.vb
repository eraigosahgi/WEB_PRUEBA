Imports FworkHgi
Imports System.Array
Imports System.IO
Imports HGInetControladores
Imports ConexionDatosHGInet
Imports HGIFe

Public Class FrmCambioTurno
	Dim FuncionesPos As New CL_FuncionesPOS(Me)
	Dim comando As New Cl_EjecutarSQL
	Public LECTOR As DataTable
	Dim Strsql As String
	Dim cmd As New Cl_EjecutarSQL
	Dim ValInicial As Double
	Dim ValFinal As Double
	Dim ValCalibracion As Double
	Dim ValCantidad As Double
	Dim ValVrUnitario As Double
	Dim Caja As String
	Dim Usuario As String
	Dim Turno As Integer
	Public Documento As TblDocumentos
	Public Transaccion As TblTransacciones

	Event TeclaEnter(ByVal Sender As System.Object)




	Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		Cl_FuncionesForms.CentrarForma(Me)
		'ValidaCaja = Cl_FuncionesForms.SelCaja(Caja, Usuario, Turno)


		DatFecha.EditValue = Date.Now.Date
		LeerDetalle1(True)


	End Sub



	Private Sub Salir()
		Try

			FuncionesPos.RegistrarOperacionSalidaCaja(Caja, 2)

			Me.Close()
		Catch ex As Exception

		End Try

	End Sub
	Public Sub LeerDetalle1(ByVal Foco As Boolean)
		Try
			Dim StrSql As String
			Me.Focus()

			If ValidaCaja() = False Then
				StrSql = "Select IntEmpresa as Empresa" & vbCrLf
				StrSql += ",DatFecha as Fecha" & vbCrLf
				StrSql += ",IntTurno as Turno" & vbCrLf

				StrSql += ",StrCaja as Caja" & vbCrLf
				StrSql += ",IdTurno as IdTurno" & vbCrLf
				StrSql += ",StrDispensador as Disp" & vbCrLf
				StrSql += ",StrProducto as Producto" & vbCrLf

				StrSql += ",StrVendedor as Vendedor" & vbCrLf
				StrSql += ",IntInicial as Inicial" & vbCrLf
				StrSql += ",IntFinal as Final" & vbCrLf
				StrSql += ",IntCalibracion as Calibracion" & vbCrLf
				StrSql += ",IntCantidad as Cantidad" & vbCrLf
				StrSql += ",IntVrUnitario as VrUnitario" & vbCrLf
				StrSql += ",IntVrTotal as VrTotal" & vbCrLf
				StrSql += ",IntCargar as Cargar" & vbCrLf
				StrSql += "From TblCambioTurno" & vbCrLf
				StrSql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += "And DatFecha ='" & DatFecha.EditValue & "'" & vbCrLf
				StrSql += "And IntTurno =" & CInt(TblTurno.TxtClave.EditValue) & vbCrLf
				StrSql += "And StrCaja ='" & CStr(Caja) & "'" & vbCrLf


				DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
				LECTOR = New DataTable
				LECTOR = cmd.SelectSql(StrSql)
				cmd.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
				cmd.ds.Tables(0).Columns("Fecha").DefaultValue = DatFecha.EditValue
				cmd.ds.Tables(0).Columns("Turno").DefaultValue = TblTurno.TxtClave.EditValue
				cmd.ds.Tables(0).Columns("Caja").DefaultValue = Caja
				cmd.ds.Tables(0).Columns("IdTurno").DefaultValue = Turno
				cmd.ds.Tables(0).Columns("Vendedor").DefaultValue = TblVendedor.TxtClave.EditValue
				cmd.ds.Tables(0).Columns("Cargar").DefaultValue = 1
				DgrDetalle.GridView1.Columns("Empresa").Visible = False
				DgrDetalle.GridView1.Columns("Fecha").Visible = False
				DgrDetalle.GridView1.Columns("Turno").Visible = False
				DgrDetalle.GridView1.Columns("Caja").Visible = False
				DgrDetalle.GridView1.Columns("Vendedor").Visible = False
				DgrDetalle.GridView1.Columns("IdTurno").Visible = False
				DgrDetalle.GridView1.Columns("Cargar").Visible = False
				DgrDetalle.PonerTotalGrid("VrTotal", 1)
				DgrDetalle.Formatogrid(False)
				DgrDetalle.AltoAnchoGrid(650, 650, 13)
				DgrDetalle.GridView1.Columns("Caja").Tag = "TblCajas"
				DgrDetalle.GridView1.Columns("Producto").Tag = "TblProductos"
				DgrDetalle.PonerFormatoColumna("Inicial", Cl_VariablesGlobales.RepFormatoCantidad)
				DgrDetalle.PonerFormatoColumna("Final", Cl_VariablesGlobales.RepFormatoCantidad)
				DgrDetalle.PonerFormatoColumna("Calibracion", Cl_VariablesGlobales.RepFormatoCantidad)
				DgrDetalle.PonerFormatoColumna("Cantidad", Cl_VariablesGlobales.RepFormatoCantidad)
				DgrDetalle.PonerFormatoColumna("VrUnitario", Cl_VariablesGlobales.RePFormatoValorTot)
				DgrDetalle.PonerFormatoColumna("VrTotal", Cl_VariablesGlobales.RePFormatoValorTot)

				PoneVendedor()
				If Foco = True Then
					DgrDetalle.Focus()
				End If
			Else
				Cl_FuncionesForms.MensajeCritico("Ya se realizo la liquidación de este turno")
			End If


		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Sub







	Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
		With DgrDetalle.GridView1
			Try
				ValInicial = .GetRowCellValue(.FocusedRowHandle, "Inicial")
			Catch ex As Exception
				ValInicial = 0
			End Try
			Try
				ValFinal = .GetRowCellValue(.FocusedRowHandle, "Final")
			Catch ex As Exception
				ValInicial = 0
			End Try
			Try
				ValCalibracion = .GetRowCellValue(.FocusedRowHandle, "Calibracion")
			Catch ex As Exception
				ValCalibracion = 0
			End Try

			Try
				ValVrUnitario = .GetRowCellValue(.FocusedRowHandle, "VrUnitario")
			Catch ex As Exception
				ValVrUnitario = 0
			End Try

		End With
		Try
			cmd.GrabarGrid()
		Catch ex As Exception

		End Try
	End Sub

	'Private Sub GuardarFacturacion()

	'    Dim str As String
	'    Try
	'        If cmd.ds.HasChanges Then
	'            str = cmd.ActualizarDatosDataSet(cmd.ds, "TB1")
	'            If str = "OK" Then
	'            Else
	'                Cl_FuncionesForms.MensajeCritico( str)
	'            End If
	'        End If
	'    Catch ex As Exception
	'    End Try

	'End Sub

	Private Sub BtnActualizar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdActualizaVendedor.Click
		LeerDetalle1(True)
	End Sub




	Private Sub DgrDetalle_ValidatingEditor(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrDetalle.ValidatingEditor
		Dim Respuesta As Byte = 0
		Dim PStrValor As String
		Dim Campo As String
		Dim PintColumna As Integer
		Dim Mensaje As String = ""

		Try
			Respuesta = 0
			PStrValor = e.Value
			If PStrValor Is Nothing Then
				Exit Sub
			End If
			cmd.ds.Tables(0).Columns("IdTurno").DefaultValue = Turno
			With DgrDetalle.GridView1
				.SetRowCellValue(.FocusedRowHandle, "IdTurno", Turno)
			End With

			PintColumna = DgrDetalle.GridView1.FocusedColumn.AbsoluteIndex
			Campo = LCase(DgrDetalle.GridView1.Columns(PintColumna).FieldName)
			ValidaCampos(Campo, Respuesta, Mensaje, PStrValor, False, True)
			If Respuesta = 1 Then
				With DgrDetalle.GridView1
					.SetColumnError(.FocusedColumn, Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
				End With
			End If
			If Respuesta = 2 Then
				e.ErrorText = Mensaje
				e.Valid = False
			End If
			DgrDetalle.ActualizoColumna = True
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Public Function ValidaCampos(ByRef PstrCampo As String, ByRef Respuesta As Byte, ByRef PMensaje As String, ByRef PValor As String, ByVal PactivarError As Boolean, ByVal PValid As Boolean)
		Dim Producto As String = ""
		Dim Lote As String = ""
		Dim Valida As Boolean





		Valida = False
		'PValid = True
		Try



			With DgrDetalle.GridView1
				Try
					Producto = .GetRowCellValue(.FocusedRowHandle, "Producto")
				Catch ex As Exception

				End Try
			End With

			Select Case LCase(PstrCampo)
				Case "producto"
					With DgrDetalle.GridView1
						If PValid Then
							Respuesta = 0
							If PValor.Length > 0 Then
								Producto = PValor
							Else
								PValor = Producto
							End If
							If PValor.Length = 0 Then
								PValor = PValor
							End If

							If PValid Then



								If Cl_FuncionesBD.GetProductoCampoByte(Producto, "IntVigente") <> 1 Then
									Respuesta = 2
									PMensaje = " Producto Inactivo"
								End If
								If Cl_FuncionesBD.GetProductoValida(Producto) = False Then

									Respuesta = 2
									PMensaje = " Producto No Existe"
								End If

								If Respuesta = 0 Then
									.SetRowCellValue(.FocusedRowHandle, "Producto", Producto)
									.SetRowCellValue(.FocusedRowHandle, "Descripcion", Cl_FuncionesBD.GetProductoCampoString(Producto, "strDescripcion"))
									.SetRowCellValue(.FocusedRowHandle, "VrUnitario", Cl_FuncionesBD.GetProductoCampoDouble(Producto, "IntPrecio1"))

									'Cl_FuncionesForms.SetVrDefectoGrid(forma.DgrDetalle, "VrUnitario", ProductoVrUnitario(forma.Tercero.TxtClave.Text, Producto, "0", forma.Bodega.TxtClave.Text, forma.DatFecha.DateTime.Date), True, True)




								End If
							End If
						End If

					End With






				Case "inicial"
					Try
						ValInicial = PValor
					Catch ex As Exception
						ValInicial = 0
					End Try

				Case "final"
					Try
						ValFinal = PValor
					Catch ex As Exception
						ValFinal = 0
					End Try
				Case "calibracion"
					Try
						ValCalibracion = PValor
					Catch ex As Exception
						ValCalibracion = 0
					End Try
				Case "vrunitario"
					Try
						ValVrUnitario = PValor
					Catch ex As Exception
						ValVrUnitario = 0
					End Try









			End Select
			CalculaValores(LCase(PstrCampo))
			With DgrDetalle.GridView1
				If Len(Producto) = 0 Then
					'.FocusedColumn = .Columns("Producto")
					'Valida = False
					'Return Valida
					'Exit Function

				End If
			End With
			If PactivarError Then
				With DgrDetalle.GridView1
					Select Case Respuesta
						Case 1
							.SetColumnError(.Columns(PstrCampo), PMensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
						Case 2
							.SetColumnError(.Columns(PstrCampo), PMensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical)
					End Select
				End With

			End If
			If PValid = False Then

				Valida = False

			End If

			Return Valida
		Catch ex As Exception
			Return False
		End Try

	End Function



	Private Sub CalculaValores(ByVal PCampo As String)
		'Dim VrUnitario As Double
		Dim VrTotal As Double
		Dim BolInicial As Boolean = True
		Dim BolFinal As Boolean = True
		Dim BolCalibracion As Boolean = True
		Dim BolVrUnitario As Boolean = True
		With DgrDetalle.GridView1
			Select Case PCampo
				Case "inicial"
					BolInicial = False
				Case "final"
					BolFinal = False
				Case "calibracion"
					BolCalibracion = False
				Case "vrunitario"
					BolVrUnitario = False
			End Select
			If BolInicial Then

				Try
					ValInicial = .GetRowCellValue(.FocusedRowHandle, "Inicial")
				Catch ex As Exception
					ValInicial = 0
				End Try
			End If

			If BolFinal Then
				Try
					ValFinal = .GetRowCellValue(.FocusedRowHandle, "Final")
				Catch ex As Exception
					ValInicial = 0
				End Try
			End If

			If BolCalibracion Then
				Try
					ValCalibracion = .GetRowCellValue(.FocusedRowHandle, "Calibracion")
				Catch ex As Exception
					ValCalibracion = 0
				End Try
			End If

			If BolVrUnitario Then
				Try
					ValVrUnitario = .GetRowCellValue(.FocusedRowHandle, "VrUnitario")
				Catch ex As Exception
					ValVrUnitario = 0
				End Try
			End If

			'ValVrUnitario = .GetRowCellValue(.FocusedRowHandle, "VrUnitario")
			'ValCantidad = (ValInicial - ValFinal) - ValCalibracion
			ValCantidad = (ValFinal - ValInicial) - ValCalibracion
			VrTotal = ValCantidad * ValVrUnitario
			.SetRowCellValue(.FocusedRowHandle, "Cantidad", ValCantidad)
			.SetRowCellValue(.FocusedRowHandle, "VrTotal", VrTotal)

		End With


	End Sub


	Public Sub CargarDocumento(ByVal PCaja As String, ByVal PFecha As Date, ByVal PTurno As Integer, ByVal PTitulo As String)


		Dim frm As New FrmSeleccionTurno(PCaja, PFecha, PTurno)
		frm.LblTitulo.Text = PTitulo
		Dim resp As DialogResult = frm.ShowDialog
		If resp = DialogResult.OK Then
			PCaja = frm.TblCaja.TxtClave.Text
			PFecha = frm.DatFecha.EditValue
			PTurno = frm.TblTurno.TxtClave.Text
			Dim StrSql As String
			StrSql = "Insert Into TblCambioTurno(IntEmpresa,DatFecha,IntTurno,StrCaja,StrDispensador,StrProducto,StrVendedor,IntInicial,intVrUnitario,IntCargar)" & vbCrLf
			StrSql += "Select IntEmpresa" & vbCrLf
			StrSql += ",'" & PFecha & "'" & vbCrLf
			StrSql += "," & PTurno & vbCrLf
			StrSql += ",'" & PCaja & "'" & vbCrLf
			StrSql += ",StrDispensador,StrProducto,StrVendedor,IntFinal,intVrUnitario,0" & vbCrLf
			StrSql += "From TblCambioTurno" & vbCrLf
			StrSql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And DatFecha ='" & DatFecha.EditValue & "'" & vbCrLf
			StrSql += "And IntTurno =" & CInt(TblTurno.TxtClave.EditValue) & vbCrLf
			StrSql += "And StrCaja ='" & CStr(Caja) & "'" & vbCrLf


			DatFecha.EditValue = PFecha
			TblTurno.TxtClave.EditValue = PTurno

			Cl_Funciones.EjecutaInstruccion(StrSql, 1)
			LeerDetalle1(True)

		End If
	End Sub

	Private Sub CmdCargar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCargar.Click
		Try
			CargarDocumento(Caja, DatFecha.EditValue, Val(TblTurno.TxtClave.EditValue), "CARGAR TURNO")
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	Private Sub TblTurno_Load(ByVal sender As System.Object, ByVal e As System.EventArgs)

	End Sub

	Private Sub TblTurno_TeclaEnter(ByVal Sender As Object) Handles TblTurno.TeclaEnter



		LeerDetalle1(True)
	End Sub



	Private Sub DatFecha_TeclaEnter(ByVal Sender As Object) Handles DatFecha.TeclaEnter
		If TblTurno.TxtClave.Text <> "" Then
			LeerDetalle1(False)
		End If

	End Sub

	Private Sub CmdActualizaVendedor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdActualizaVendedor.Click
		Dim Strsql As String
		Strsql = "Update TblCambioTurno" & vbCrLf
		Strsql += "Set StrVendedor = '" & TblVendedor.TxtClave.Text & "'" & vbCrLf
		Strsql += "From TblCambioTurno" & vbCrLf
		Strsql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And DatFecha ='" & DatFecha.EditValue & "'" & vbCrLf
		Strsql += "And IntTurno =" & CInt(TblTurno.TxtClave.EditValue) & vbCrLf
		Strsql += "And StrCaja ='" & CStr(Caja) & "'" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1)
	End Sub
	Private Sub PoneVendedor()

		Dim Strsql As String
		Strsql = "Select Top 1 StrVendedor" & vbCrLf
		Strsql += "From TblCambioTurno" & vbCrLf
		Strsql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And DatFecha ='" & DatFecha.EditValue & "'" & vbCrLf
		Strsql += "And IntTurno =" & CInt(TblTurno.TxtClave.EditValue) & vbCrLf
		Strsql += "And StrCaja ='" & CStr(Caja) & "'" & vbCrLf

		Try
			TblVendedor.TxtClave.Text = Cl_VariablesGlobales.RetornaSql(Strsql)
		Catch ex As Exception
			TblVendedor.TxtClave.Text = ""
		End Try

	End Sub





	Public Sub New(PCaja As String, Pusuario As String, Pturno As Integer)


		' Llamada necesaria para el Diseñador de Windows Forms.
		InitializeComponent()
		Caja = PCaja
		Usuario = Pusuario
		Turno = Pturno
		' Agregue cualquier inicialización después de la llamada a InitializeComponent().

	End Sub

	Private Sub CmdAbrir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdAbrir.Click
		Dim FrmAbrirCajas As New FrmAbrirCaja(2)
		FrmAbrirCajas.IdCaja = Caja
		FrmAbrirCajas.Operacion = 0
		FrmAbrirCajas.ShowDialog()
	End Sub


	Private Sub CmdRecaudo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdRecaudo.Click
		Dim FrmAbrirCajas As New FrmAbrirCaja(2, TblTurno.TxtClave.Text, DatFecha.EditValue)
		FrmAbrirCajas.IdCaja = Caja
		FrmAbrirCajas.Operacion = 1
		FrmAbrirCajas.ShowDialog()

	End Sub

	Private Sub CmdCerrarCaja_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCerrarCaja.Click
		Dim FrmAbrirCajas As New FrmAbrirCaja(2, TblTurno.TxtClave.Text, DatFecha.EditValue)
		FrmAbrirCajas.IdCaja = Caja
		FrmAbrirCajas.Operacion = 2
		FrmAbrirCajas.ShowDialog()
		'Se realiza la consuta del estado de la caja para saber si se presiona cerrar o cancelar
		If Cl_FuncionesBD.GetCajaCampoByte(Caja, "IntEstado") = 0 Then
			ActualizaCampo()
			DgrDetalle.Enabled = False
			CmdCargar.Enabled = False
		Else
			DgrDetalle.Enabled = True
			CmdCargar.Enabled = True
		End If

	End Sub


	Private Sub CmdEstadoCaja_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEstadoCaja.Click
		Dim FrmEstadoc As New FrmEstadoCaja(Caja, 2)
		FrmEstadoc.ShowDialog()
	End Sub

	Protected Overrides Sub Finalize()
		MyBase.Finalize()
	End Sub

	Private Sub CmdCrearDocumento_Click(sender As Object, e As EventArgs) Handles CmdCrearDocumento.Click
		Dim StrBodega As String
		Dim j As Integer
		Dim producto As String
		Dim cantidad As Double
		Dim Precio As Double
		Dim PstrUnidad As String
		Dim PIntCantidadInv As Double
		StrBodega = Cl_FuncionesBD.GetTransaccionCampoString(TblTransaccion.TxtClave.Text, "StrBodegaDef")
		Cl_FuncionesForms.CargarTabla("TblBodegas", StrBodega, "Seleccione Bodega")
        If Cl_FuncionesBD.CreaDocumento(1, "", TblTransaccion.TxtClave.Text, TxtDocumento.Text, DatFecha.EditValue, DatFecha.EditValue, "1", "0", "0", "0", Cl_VariablesGlobales.IdNitEmpresa, "0", TblVendedor.TxtClave.Text, "0", "0", "", "", "", "0", "0", "0", "0", "0", "0", "0", StrBodega, "0", TblTurno.TxtClave.Text, 1, 1, 1, "", "0", Date.Now, Date.Now, "0", "0", "0", "0", 0, Date.Now, 0, "0", 0, 0, 0, 0, 0, 0, Caja, 0, 0, 0, 0, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, "0", Date.Now) Then

            For j = 0 To LECTOR.Rows.Count - 1
                Try


                    producto = LECTOR.Rows(j)("Producto")
                    cantidad = LECTOR.Rows(j)("Cantidad")
                    Precio = LECTOR.Rows(j)("VrUnitario")
                    PstrUnidad = Cl_FuncionesBD.GetProductoCampoString(producto, "strUnidad")
                    PIntCantidadInv = cantidad

                    Cl_FuncionesDoc.CreaDetalleDocumentos(TblTransaccion.TxtClave.Text, TxtDocumento.Text, producto, PstrUnidad, "0", "0", "0", "0", "", cantidad, PIntCantidadInv, Precio, j, "0", "0", "0", 1, Date.Now, Date.Now, StrBodega, 0, 0, 0, "0", "0", "0", "0", "0", 0, 0, "", True, 1, "")

                Catch ex As Exception
                    Cl_Funciones.DesplegarError(ex)

                End Try

            Next j
        End If
        LoadObjetos(Documento, Transaccion)
		Cl_FuncionesGenerales.GrabarProcesosDocumento(Documento, Transaccion, False, False, False, True, True, False, Transaccion.IntFormatoFactura)

	End Sub


	Private Sub TblTransaccion_TeclaEnter(Sender As Object) Handles TblTransaccion.TeclaEnter
		TxtDocumento.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(TblTransaccion.TxtClave.Text) + 1
	End Sub
	Public Sub LoadObjetos(ByRef DocumentoG As TblDocumentos, ByRef TransaccionG As TblTransacciones)
		Try
			'obtiene la información de la transacción
			Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", TblTransaccion.TxtClave.Text)

			'convierte el DataTable al objeto
			TransaccionG = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

			'obtiene la información del documento
			Dim Documento As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentos", TblTransaccion.TxtClave.Text, TxtDocumento.Text)

			'convierte el DataTable al objeto
			DocumentoG = Documento.DataTableToList(Of TblDocumentos)().FirstOrDefault()


		Catch ex As Exception
			Throw ex
		End Try

	End Sub

	Private Sub DgrDetalle_CambiaColumna(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrDetalle.CambiaColumna
		Dim PstrCampo As String = ""
		Dim MValor As Byte = 0
		With DgrDetalle.GridView1
			Try
				PstrCampo = e.FocusedColumn.FieldName
			Catch ex As Exception

			End Try
			Try
				MValor = .GetRowCellValue(.FocusedRowHandle, "Cargar")
			Catch ex As Exception

			End Try

			Try
				.Columns("Inicial").OptionsColumn.AllowFocus = MValor
			Catch ex As Exception

			End Try
		End With
	End Sub
	Private Function ValidaCaja() As Boolean
		Dim PEstadoCaja As Boolean = False
		Dim StrSql As String = String.Empty
		Dim cmd1 As New Cl_EjecutarSQL
		Dim dt As New DataTable()

		StrSql = "Select IntCerrado as Cerrado" & vbCrLf
		StrSql += "From TblCambioTurno" & vbCrLf
		StrSql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrSql += "And DatFecha ='" & DatFecha.EditValue & "'" & vbCrLf
		StrSql += "And IntTurno =" & CInt(TblTurno.TxtClave.EditValue) & vbCrLf
		StrSql += "And StrCaja ='" & CStr(Caja) & "'" & vbCrLf

		dt = cmd1.SelectSqlDataSet(StrSql, "TB1").Tables(0)

		If dt.Rows.Count > 0 Then
			PEstadoCaja = dt.Rows(0)("Cerrado")
		End If


		Return PEstadoCaja
	End Function
	Private Sub ActualizaCampo()

		Strsql = "Update TblCambioTurno" & vbCrLf
		Strsql += "Set IntCerrado=1 " & vbCrLf
		Strsql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And DatFecha ='" & DatFecha.EditValue & "'" & vbCrLf
		Strsql += "And IntTurno =" & CInt(TblTurno.TxtClave.EditValue) & vbCrLf
		Strsql += "And StrCaja ='" & CStr(Caja) & "'" & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1)
	End Sub
End Class