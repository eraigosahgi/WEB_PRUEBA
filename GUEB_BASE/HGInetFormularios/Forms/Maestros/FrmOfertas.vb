Imports FworkHgi
Imports System.IO

Public Class FrmOfertas
	Dim FuncionesForms As New Cl_FuncionesForms(Me)
	Public CmdOfertas As Cl_EjecutarSQL
	Private Sub Iniciar(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		Cl_FuncionesForms.CentrarForma(Me)
	End Sub
	Private Sub CmdConsultar_Click_1(sender As Object, e As EventArgs) Handles CmdConsultar.Click
		GetOfertas()
	End Sub

	Public Sub GetOfertas()
		Dim StrSql As String
		CmdOfertas = New Cl_EjecutarSQL(1)
		Try
            StrSql = "Select StrBodega as Bodega" & vbCrLf
            StrSql += ",StrLinea as Linea" & vbCrLf
            StrSql += ",StrGrupo as Grupo" & vbCrLf
            StrSql += ",StrClase as Clase" & vbCrLf
            StrSql += ",StrTipo as Tipo " & vbCrLf
            StrSql += ",StrPParametro1 as " & Cl_VariablesGlobales.ProdParametro1 & vbCrLf
            StrSql += ",StrProducto as Producto" & vbCrLf
            StrSql += ",StrDescuento as Descuento" & vbCrLf
			StrSql += ",IntDescuento as Porcentaje" & vbCrLf
			StrSql += ",StrTercero as Tercero" & vbCrLf
			StrSql += ",IntTipoTercero as TipoTercero" & vbCrLf
			StrSql += ",DatFechaI as FechaI" & vbCrLf
			StrSql += ",DatFechaF as FechaF" & vbCrLf
			StrSql += "From TblPromocion" & vbCrLf
			If DatPromocionI.Text <> "" Or DatPromocionF.Text <> "" Then
				StrSql += "Where DatFechaI >= '" & DatPromocionI.Text & "'" & vbCrLf
				StrSql += "And DatFechaF <= '" & DatPromocionF.Text & "'" & vbCrLf
			End If
			StrSql += "Order By DatFechaI,DatFechaF Desc" & vbCrLf
			With DgrOfertas

                .DataSource = CmdOfertas.SelectSqlDataSet(StrSql, "TB1").Tables(0)
                .GridView1.Columns("Bodega").Tag = "TblBodegas"
                .GridView1.Columns("Grupo").Tag = "TblGrupos"
                .GridView1.Columns("Producto").Tag = "TblProductos"
                .GridView1.Columns("Linea").Tag = "TblLineas"
				.GridView1.Columns("Descuento").Tag = "TblDescuentos"
				.GridView1.Columns("Tercero").Tag = "TblTerceros"
                .GridView1.Columns("TipoTercero").Tag = "TblTiposTercero"
                .GridView1.Columns("Clase").Tag = "TblClasesProductos"
                .GridView1.Columns("Tipo").Tag = "TblTipos"
                .GridView1.Columns(Cl_VariablesGlobales.ProdParametro1).Tag = "TblProdParametro1"
                .GridView1.Columns("FechaI").ColumnEdit = Cl_VariablesGlobales.RepFormatoFechaHora
                .GridView1.Columns("FechaF").ColumnEdit = Cl_VariablesGlobales.RepFormatoFechaHora
                .GridView1.Columns("Grupo").Tag = "TblGrupos"
                .PonerFormatoColumna("Porcentaje", Cl_VariablesGlobales.RepFormatoPorcentaje2)
                .Formatogrid(True)
                .GridView1.Columns("FechaI").Width = "130"
                .GridView1.Columns("FechaF").Width = "130"
            End With


        Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	Private Sub GuardarOfertas()
		Try
			CmdOfertas.GrabarGrid()
		Catch ex As Exception

		End Try

	End Sub

	Private Sub DgrOfertas_Guardar(sender As Object) Handles DgrOfertas.Guardar
		GuardarOfertas()
	End Sub

	Private Sub DgrOfertas_CambiaColumna(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrOfertas.CambiaColumna
		Dim PstrCampoAnt As String = ""
		Dim PstrCampo As String = ""
		Dim Valorcampo As String = ""

		Try
			With DgrOfertas.GridView1
				Try
					PstrCampoAnt = e.PrevFocusedColumn.FieldName
				Catch ex As Exception

				End Try
				Try
					PstrCampo = e.FocusedColumn.FieldName
				Catch ex As Exception

				End Try

				Valorcampo = .GetRowCellValue(.FocusedRowHandle, PstrCampoAnt)

			End With

			Select Case PstrCampo
				Case "Producto"
					With DgrOfertas.GridView1
						TblProducto.TxtClave.Text = CStr(.GetRowCellValue(.FocusedRowHandle, "Producto"))
					End With
				Case "Descuento"
					With DgrOfertas.GridView1
						TblDescuento.TxtClave.Text = CStr(.GetRowCellValue(.FocusedRowHandle, "Descuento"))
					End With
			End Select


			With DgrOfertas.GridView1
				If ValidaCampo(Valorcampo) = False Then
					.FocusedColumn = .Columns(PstrCampoAnt)
					.SetColumnError(DgrOfertas.GridView1.FocusedColumn, "No se permite carateres especiales", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical)
				End If
			End With

			Select Case PstrCampoAnt
				Case "Descuento"
					With DgrOfertas.GridView1
						Dim Descuento As String = CStr(.GetRowCellValue(.FocusedRowHandle, "Descuento"))
						If Descuento <> "*" Then
							Dim valor = Cl_FuncionesBD.GetDescuentoCampoDouble(Descuento, "IntPorDescuento")
							.SetRowCellValue(.FocusedRowHandle, "Porcentaje", valor)
						End If
					End With
			End Select


		Catch ex As Exception

		End Try
	End Sub
	''' <summary>
	''' Valida los caracteres especiales que ingresan en las columnas de la grid
	''' </summary>
	''' <param name="Valor">Valor de la columna</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Function ValidaCampo(ByVal Valor As String) As Boolean
		Dim Simbolo As String

		Simbolo = Microsoft.VisualBasic.Left(Valor, 1)
		Select Case Simbolo
			Case "="
				Return False
			Case "("
				Return False
			Case ")"
				Return False
			Case "-"
				Return False
			Case "."
				Return False
			Case ":"
				Return False
			Case ">"
				Return False
			Case "<"
				Return False
			Case Else
				Return True
		End Select
	End Function
End Class