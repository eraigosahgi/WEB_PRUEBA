Imports FworkHgi
Imports System.Array
Imports System.IO

Public Class FrmPhNovedades
	Dim Comando As New Cl_EjecutarSQL
	Dim Lector As BindingSource
	Dim Strsql As String
	Dim cmd As New Cl_EjecutarSQL



	Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		Cl_FuncionesForms.CentrarForma(Me)

		With CboOrigen
			.Properties.DisplayMember = "Descripcion"
			.Properties.ValueMember = "Codigo"
			.Properties.DataSource = Cl_Funciones.GetDatosFijos("OrigenProcesoFacturacion")
			.Inicializa1()

		End With
		LeerDetalle(True)

	End Sub



	Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		Me.Close()
	End Sub

	Public Sub LeerDetalle(ByVal Foco As Boolean)
		Try
			Dim StrSql As String
			StrSql = "Select IntEmpresa as Empresa" & vbCrLf
			StrSql += ",Tipo as Tipo" & vbCrLf
			StrSql += ",StrTercero as Tercero" & vbCrLf
			StrSql += ",StrVinculado as Dependencia" & vbCrLf
			StrSql += ", StrVendedor as Vendedor " & vbCrLf
			StrSql += ", StrVendedorExterno as VendedorExterno " & vbCrLf
			StrSql += ",StrDoc as Local" & vbCrLf
			StrSql += ",StrProducto as Producto" & vbCrLf
			StrSql += ",StrLote as '" & Cl_VariablesGlobales.DesLote & "'" & vbCrLf
			StrSql += ",StrSerie as '" & Cl_VariablesGlobales.Serie & "'" & vbCrLf
			StrSql += ",StrSerie1 as '" & Cl_VariablesGlobales.Serie1 & "'" & vbCrLf
			StrSql += ",StrDocumentoRef as DocRef" & vbCrLf
			StrSql += ",IntOrigen as Origen" & vbCrLf
			StrSql += ",IntCantidad as Cantidad" & vbCrLf
			StrSql += ",IntFactor as Factor" & vbCrLf
			StrSql += ",IntValorUnitario as Valor" & vbCrLf
			StrSql += ",IntDescuento as Descuento" & vbCrLf
			StrSql += ",(IntCantidad*IntValorUnitario ) -(IntCantidad*IntValorUnitario * IntDescuento) as Total" & vbCrLf
			StrSql += ",StrMoneda as Moneda" & vbCrLf
			StrSql += ",IntBase as Base" & vbCrLf
			StrSql += ",IntEdad as Edad" & vbCrLf
			StrSql += ",DatFecha as Fecha" & vbCrLf
			StrSql += ",DatFechaI as FechaI" & vbCrLf
			StrSql += ",DatFechaF as FechaF" & vbCrLf
			StrSql += ",StrDescripcion as Descripcion" & vbCrLf
			StrSql += "From tblnovedadesDocumentos" & vbCrLf
			StrSql += "WHERE IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And IntOrigen =" & CboOrigen.EditValue & vbCrLf
			StrSql += "order by StrDoc" & vbCrLf



			DgrDetalle1.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
			cmd.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
			cmd.ds.Tables(0).Columns("Origen").DefaultValue = CboOrigen.EditValue
			DgrDetalle1.GridView1.Columns("Empresa").Visible = False
			DgrDetalle1.GridView1.Columns("Origen").Visible = False
			DgrDetalle1.PonerTotalGrid("Valor", 1)
			DgrDetalle1.PonerTotalGrid("Total", 1)
			DgrDetalle1.Formatogrid(False)
			DgrDetalle1.AltoAnchoGrid(1265, 650, 15)
			DgrDetalle1.GridView1.Columns("Tercero").Tag = "TblTerceros,ProductosTercero"

			DgrDetalle1.GridView1.Columns("VendedorExterno").Tag = "TblTerceros"
			DgrDetalle1.GridView1.Columns("VendedorExterno").Caption = "Ven Externo"
			DgrDetalle1.GridView1.Columns("VendedorExterno").Width = 70
			DgrDetalle1.GridView1.Columns("VendedorExterno").ToolTip = "Vendedor Externo"
			DgrDetalle1.GridView1.Columns("VendedorExterno").Visible = False

			If CboOrigen.EditValue = 4 Then
				DgrDetalle1.GridView1.Columns("VendedorExterno").Visible = True
			End If


			DgrDetalle1.GridView1.Columns("Producto").Tag = "TblProductos"
			DgrDetalle1.PonerFormatoColumna("Cantidad", Cl_VariablesGlobales.RepFormatoCantidad)
			DgrDetalle1.PonerFormatoColumna("Valor", Cl_VariablesGlobales.RePFormatoValorTot)
			DgrDetalle1.PonerFormatoColumna("Total", Cl_VariablesGlobales.RePFormatoValorTot)
			DgrDetalle1.PonerFormatoColumna("Base", Cl_VariablesGlobales.RePFormatoValorTot)
			DgrDetalle1.PonerFormatoColumna("Descuento", Cl_VariablesGlobales.RepFormatoPorcentaje2)

			''valido si la selecion o el tipo es contratos para ocultar algunas columnas
			If CboOrigen.EditValue = 4 Then
				DgrDetalle1.GridView1.Columns("Dependencia").Visible = False
				DgrDetalle1.GridView1.Columns("Local").Visible = False
				DgrDetalle1.GridView1.Columns("Edad").Visible = False
				DgrDetalle1.GridView1.Columns("Moneda").Visible = False
				DgrDetalle1.GridView1.Columns(Cl_VariablesGlobales.DesLote).Visible = False
				DgrDetalle1.GridView1.Columns(Cl_VariablesGlobales.Serie).Visible = False
				DgrDetalle1.GridView1.Columns(Cl_VariablesGlobales.Serie1).Visible = False
				If CboOrigen.EditValue = 4 Then
					DgrDetalle1.GridView1.Columns("Factor").Caption = "Usuarios"
				Else
					DgrDetalle1.GridView1.Columns("Factor").Caption = "Factor"
				End If

			Else

				DgrDetalle1.GridView1.Columns("Local").Tag = "TblLocales"
				If Cl_VariablesGlobales.SaldoXLote Then
					DgrDetalle1.GridView1.Columns(Cl_VariablesGlobales.DesLote).Visible = True
				Else
					DgrDetalle1.GridView1.Columns(Cl_VariablesGlobales.DesLote).Visible = False
				End If
				DgrDetalle1.GridView1.Columns("Descuento").Visible = False

				If Cl_VariablesGlobales.IntPersonalizacion <> Cl_VariablesGlobales._IntPersonalizacion.PH Then
					DgrDetalle1.GridView1.Columns("Local").Caption = "Doc"


				End If

				If Cl_VariablesGlobales._IntPersonalizacion.PH And CboOrigen.EditValue = 2 Then
					DgrDetalle1.GridView1.Columns("Local").Caption = "Doc"
				End If


				If Foco = True Then
					DgrDetalle1.Focus()
				End If
			End If

		Catch ex As NullReferenceException

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Sub



	Private Sub Producto_Load(ByVal sender As System.Object, ByVal e As System.EventArgs)

	End Sub

	Private Sub Producto_TeclaEnter(ByVal Sender As Object)
		LeerDetalle(True)
	End Sub



	Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle1.CambiaFila
		Try
			MostrarTbl()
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

	Private Sub BtnActualizar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnActualizar.Click
		LeerDetalle(True)
	End Sub

	Private Sub BtnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
		Eliminar()
	End Sub
	Private Sub Eliminar()
		Strsql = "Delete" & vbCrLf
		Strsql += "From TblNovedadesDocumentos" & vbCrLf
		Strsql += "Where IntOrigen =" & CboOrigen.EditValue & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1)
		LeerDetalle(True)
	End Sub
	Private Sub DgrDetalle_ValidatingEditor(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrDetalle1.ValidatingEditor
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
			PintColumna = DgrDetalle1.GridView1.FocusedColumn.AbsoluteIndex
			Campo = LCase(DgrDetalle1.GridView1.Columns(PintColumna).FieldName)
			ValidaCampos(Campo, Respuesta, Mensaje, PStrValor, False, True)
			If Respuesta = 1 Then
				With DgrDetalle1.GridView1
					.SetColumnError(.FocusedColumn, Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
				End With
			End If
			If Respuesta = 2 Then
				e.ErrorText = Mensaje
				e.Valid = False
			End If
			DgrDetalle1.ActualizoColumna = True
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Public Function ValidaCampos(ByRef PstrCampo As String, ByRef Respuesta As Byte, ByRef PMensaje As String, ByRef PValor As String, ByVal PactivarError As Boolean, ByVal PValid As Boolean)
		Dim Producto As String = ""
		Dim Lote As String = ""
		Dim Valida As Boolean
		Dim Val1 As Double
		Dim Val2 As Double
		Valida = False
		'PValid = True
		Try
			With DgrDetalle1.GridView1
				Try
					Producto = .GetRowCellValue(.FocusedRowHandle, "Producto")
				Catch ex As Exception

				End Try
			End With

			Select Case LCase(PstrCampo)
				Case "producto"
					With DgrDetalle1.GridView1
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

									'Cl_FuncionesForms.SetVrDefectoGrid(forma.DgrDetalle, "VrUnitario", ProductoVrUnitario(forma.Tercero.TxtClave.Text, Producto, "0", forma.Bodega.TxtClave.Text, forma.DatFecha.DateTime.Date), True, True)




								End If
							End If
						End If

					End With







				Case "serie"
					Try
						Val1 = PValor
					Catch ex As Exception
						Val1 = 0
					End Try
					With DgrDetalle1.GridView1
						Try
							Val2 = .GetRowCellValue(.FocusedRowHandle, "DocRef")
						Catch ex As Exception
							Val2 = 0
						End Try

					End With


					CalculaCantidad(Val1, Val2)
				Case "docref"
					Try
						Val2 = PValor
					Catch ex As Exception
						Val2 = 0
					End Try

					With DgrDetalle1.GridView1
						Try
							Val1 = .GetRowCellValue(.FocusedRowHandle, "Serie")
						Catch ex As Exception
							Val1 = 0
						End Try


					End With
					CalculaCantidad(Val1, Val2)

			End Select
			With DgrDetalle1.GridView1
				If Len(Producto) = 0 Then
					.FocusedColumn = .Columns("Producto")
					Valida = False
					Return Valida
					Exit Function

				End If
			End With
			If PactivarError Then
				With DgrDetalle1.GridView1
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
	Private Sub CalculaCantidad(ByVal PVal1 As Double, ByVal PVal2 As Double)
		Dim Cantidad As Double
		If ChkRecalcula.Checked Then
			With DgrDetalle1.GridView1


				Cantidad = PVal1 - PVal2
				.SetRowCellValue(.FocusedRowHandle, "Cantidad", Cantidad)
			End With


		End If
	End Sub

	Private Sub PanelPpal_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles PanelPpal.Paint

	End Sub

	Private Sub CboOrigen_EditValueChanged(sender As Object, e As EventArgs) Handles CboOrigen.EditValueChanged
		LeerDetalle(True)
		Select Case CboOrigen.EditValue
			Case "4"
				BtnGeneraContratos.Visible = True
			Case Else
				BtnGeneraContratos.Visible = False
		End Select
	End Sub

	Public Sub MostrarTbl()

		With DgrDetalle1.GridView1
			TblMoneda.TxtClave.Text = CStr(.GetRowCellValue(.FocusedRowHandle, "Moneda"))
			TblTerceroDet.TxtClave.Text = CStr(.GetRowCellValue(.FocusedRowHandle, "Tercero"))
			TblProducto.TxtClave.Text = CStr(.GetRowCellValue(.FocusedRowHandle, "Producto"))
		End With
	End Sub


	Private Sub DgrDetalle1_CambiaColumna(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrDetalle1.CambiaColumna
		Dim dt As DataTable = New DataTable()

		With DgrDetalle1.GridView1

			If e.PrevFocusedColumn.FieldName = "Tercero" Then

				dt = GetTblProductosXTercero(.GetRowCellValue(.FocusedRowHandle, "Tercero"), .GetRowCellValue(.FocusedRowHandle, "Producto"))

				If dt.Rows.Count >= 1 Then
					Dim total As String = .GetRowCellValue(.FocusedRowHandle, "Cantidad") * dt.Rows(0)("Precio")
					.SetRowCellValue(.FocusedRowHandle, "Valor", dt.Rows(0)("Precio"))
					.SetRowCellValue(.FocusedRowHandle, "Moneda", dt.Rows(0)("Moneda"))
					.SetRowCellValue(.FocusedRowHandle, "Total", total)
				End If
			End If
		End With

	End Sub
	Public Function GetTblProductosXTercero(ByVal PTercero As String, ByVal PProducto As String) As DataTable
		Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
		Dim dt As DataTable = New DataTable()
		Dim StrSql As String

		StrSql = "Select StrTercero as Tercero" & vbCrLf
		StrSql += ",IntPrecio as Precio" & vbCrLf
		StrSql += ",StrMoneda as Moneda" & vbCrLf
		StrSql += "From TblProductosTercero" & vbCrLf
		StrSql += "Where StrTercero = '" & PTercero & "'" & vbCrLf
		StrSql += "And StrProducto= '" & PProducto & "'" & vbCrLf

		dt = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

		Return dt
	End Function

	Private Sub CboOrigen_TeclaEnter(Sender As Object) Handles CboOrigen.TeclaEnter
		LeerDetalle(True)
	End Sub

	Private Sub BtnGeneraContratos_Click(sender As Object, e As EventArgs) Handles BtnGeneraContratos.Click
		If Cl_FuncionesBD.CrearContratosReferencias() Then
			Cl_FuncionesForms.MensajeInforma("Contratos Genreados")
		Else
			Cl_FuncionesForms.MensajeInforma("No se generaron los contratos")
		End If
	End Sub
End Class