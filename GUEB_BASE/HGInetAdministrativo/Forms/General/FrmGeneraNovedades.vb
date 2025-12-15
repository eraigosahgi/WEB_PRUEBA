Imports FworkHgi
Imports System.IO

Public Class FrmGeneraNovedades
	Private Sub Iniciar(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		Cl_FuncionesForms.CentrarForma(Me)
		DatFecha.EditValue = Date.Now
		TblTiposTercero.TxtClave.Text = "*"

	End Sub

	Private Sub GeneraNovedadesPedidos()

		Dim Strsql As String
		Dim Documento As Integer
		Dim Producto As String
		Dim PstrLote As String
		Dim PIntBodega As String
		Dim PstrTercero1 As String
		Dim PstrDependencia As String

		Dim PintCantidad As Double
		Dim PintPrecio As Double
		Dim PstrSerie As String
		Dim DocRef As String = ""
		Dim PdatFecha As Date = DatFecha.EditValue
		Dim PstrSerie1 As String = ""
		Dim PstrDescipcion As String = ""
		Dim PstrObservaciones As String = ""
		Dim PdatFechaI As Date
		Dim PdatFechaCorte As Date
		Dim PstrVendedor As String
		Dim PorcentajeDescuento As Double
		Try


			Cl_FuncionesBD.ValidaNovedades(2)



			Cl_Funciones.IniciarBarrarProgreso(" ... Generando Novedades ...", True, False)


			Strsql = "SELECT DISTINCT TblSaldoPedidos.IntEmpresa as Empresa" & vbCrLf
			Strsql += ",TblSaldoPedidos.StrTercero as Tercero" & vbCrLf
			Strsql += ",TblSaldoPedidos.StrVinculado as Dependencia" & vbCrLf
			Strsql += ",TblSaldoPedidos.StrDVendedor as Vendedor" & vbCrLf
			Strsql += ",TblSaldoPedidos.IntBodega as Bodega" & vbCrLf
			Strsql += ",TblSaldoPedidos.StrProducto as Producto" & vbCrLf
			Strsql += ",TblSaldoPedidos.StrLote as Lote" & vbCrLf
			'Strsql += ",StrSerie1 as Serie" & vbCrLf
			Strsql += ",TblSaldoPedidos.StrSerie as Serie" & vbCrLf
			Strsql += ",TblSaldoPedidos.IntDocumento as Documento" & vbCrLf
			Strsql += ",TblDocumentos.IntDocRef as DocumentoRef" & vbCrLf
			Strsql += ",TblDocumentos.StrObservaciones as Observaciones" & vbCrLf
			Strsql += ",'0' as DocumentoRef" & vbCrLf
			'Strsql += ",IntDocumentoRef as DocumentoRef" & vbCrLf
			Strsql += ",TblSaldoPedidos.DatFecha as Fecha" & vbCrLf
			Strsql += ",TblSaldoPedidos.DatVence as Vence" & vbCrLf
			If ChkActualizaValorUnitario.Checked Then
				'se valida el valor unitario segun el tipo de tercero
				Strsql += ", CASE" & vbCrLf
				Strsql += "     When  TblTiposTercero.IntPrecio = 1  Then TblProductos.IntPrecio1" & vbCrLf
				Strsql += "     When TblTiposTercero.IntPrecio = 2 THEN TblProductos.IntPrecio2" & vbCrLf
				Strsql += "     When  TblTiposTercero.IntPrecio = 3 Then TblProductos.IntPrecio3 " & vbCrLf
				Strsql += "     When  TblTiposTercero.IntPrecio = 4 THEN TblProductos.IntPrecio4" & vbCrLf
				Strsql += "     When  TblTiposTercero.IntPrecio = 5 Then TblProductos.IntPrecio5 " & vbCrLf
				Strsql += "     When  TblTiposTercero.IntPrecio = 6 THEN TblProductos.IntPrecio6 " & vbCrLf
				Strsql += "     When  TblTiposTercero.IntPrecio = 7 Then TblProductos.IntPrecio7 " & vbCrLf
				Strsql += "     When  TblTiposTercero.IntPrecio = 8 THEN TblProductos.IntPrecio8 " & vbCrLf
				Strsql += "Else TblProductos.IntPrecio1 End  As Valor " & vbCrLf
			Else
				Strsql += ",TblSaldoPedidos.IntValor As Valor" & vbCrLf
			End If
			Strsql += ",TblSaldoPedidos.IntSaldoFinal as SaldoFinal" & vbCrLf
			'Caso # 291385
			Strsql += ",TblDetalleDocumentos.StrSerie1 as serie1" & vbCrLf
			Strsql += ",TblDetalleDocumentos.StrDescripcion1 as descripcion" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntPorDescuento as Descuento" & vbCrLf
			If Cl_VariablesGlobales.PedidoXSerie = True Or Cl_VariablesGlobales.PedidoXSerie1 = False Then


				Strsql += ",TblDetalleDocumentos.DatFecha1 as fechaP" & vbCrLf
			End If
			Strsql += "From QrySaldoPedidos as TblSaldoPedidos" & vbCrLf
			Strsql += "lEFT JOIN TblDocumentos On  TblSaldoPedidos.IntEmpresa = TblDocumentos.IntEmpresa and TblSaldoPedidos.IntTransaccion = TblDocumentos.IntTransaccion  and TblSaldoPedidos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf

			Strsql += "lEFT JOIN tblDetalleDocumentos on tblDetalleDocumentos.IntEmpresa= TblDocumentos.IntEmpresa and tblDetalleDocumentos.IntTransaccion=TblDocumentos.IntTransaccion and tblDetalleDocumentos.intDocumento=TblDocumentos.intdocumento" & vbCrLf
			If Cl_VariablesGlobales.PedidoXSerie = True Then
				Strsql += "And TblDetalleDocumentos.StrSerie = TblSaldoPedidos.StrSerie " & vbCrLf
			End If

			If Cl_VariablesGlobales.PedidoXLote = True Then
				Strsql += "And TblSaldoPedidos.Strlote = TblDetalleDocumentos.StrLote" & vbCrLf
			End If
			Strsql += "AND TblSaldoPedidos.StrProducto = TblDetalleDocumentos.StrProducto" & vbCrLf
			Strsql += " INNER Join tblproductos on TblSaldoPedidos.StrProducto = TblProductos.StrIdProducto " & vbCrLf
			Strsql += " INNER Join TblTerceros On TblSaldoPedidos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
			Strsql += " INNER Join TblTiposTercero On TblTerceros.IntTipoTercero = TblTiposTercero.IntIdTipoTercero" & vbCrLf


			Strsql += "WHERE TblSaldoPedidos.IntEmpresa= " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "AND TblSaldoPedidos.IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "AND TblSaldoPedidos.IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Strsql += Cl_FuncionesBD.GetCondCombo(TblTransaccion, "TblSaldoPedidos.IntTransaccion")
			Strsql += Cl_FuncionesBD.GetCondCombo(TblTercero, "TblSaldoPedidos.StrTercero")
			Strsql += Cl_FuncionesBD.GetCondCombo(TblProducto, "TblSaldoPedidos.StrProducto")
			Strsql += Cl_FuncionesBD.GetCondCombo(TblBodega, "TblSaldoPedidos.IntBodega")
			Strsql += Cl_FuncionesBD.GetCondCombo(TblDependencia, "TblSaldoPedidos.StrVinculado")
			Strsql += "AND TblSaldoPedidos.DatVence <= '" & DatFecha.EditValue & "'" & vbCrLf
			'Strsql += "AND TblSaldoPedidos.IntSaldoFinal <> 0" & vbCrLf
			If Cl_VariablesGlobales.PedidoCargaCeros Then
				Strsql += "And (TblSaldoPedidos.IntSaldoFinal > 0 or (TblSaldoPedidos.IntSaldoFinal = 0 and TblSaldoPedidos.IntSaldoAnterior = 0))" & vbCrLf
			Else
				Strsql += "And TblSaldoPedidos.IntSaldoFinal > 0 " & vbCrLf
			End If
			'Strsql += "order by IntEmpresa,StrTercero,IntBodega,StrProducto,IntDocumento,StrLote,StrSerie1"
			Strsql += "order by TblSaldoPedidos.IntEmpresa,TblSaldoPedidos.StrTercero,TblSaldoPedidos.IntBodega,TblSaldoPedidos.StrProducto,TblSaldoPedidos.IntDocumento,TblSaldoPedidos.StrLote,TblSaldoPedidos.StrSerie"


			Dim Cmd As Cl_EjecutarSQL
			Dim Lector As DataTable
			Cmd = New Cl_EjecutarSQL(1)
			Lector = New DataTable
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
			Dim J As Integer
			For J = 0 To Lector.Rows.Count - 1
				Try


					PstrTercero1 = Lector.Rows(J)("Tercero")
					PstrDependencia = Lector.Rows(J)("Dependencia")
					PstrVendedor = Lector.Rows(J)("Vendedor")
					PIntBodega = Lector.Rows(J)("Bodega")
					Documento = Lector.Rows(J)("Documento")
					Producto = Lector.Rows(J)("Producto")
					PstrLote = Lector.Rows(J)("Lote")
					PstrSerie = Lector.Rows(J)("Serie")
					Try
						PstrSerie1 = Lector.Rows(J)("Serie1")
					Catch ex As Exception
						PstrSerie1 = "0"
					End Try

					If Cl_VariablesGlobales.PedidoXSerie = False Then
						PstrSerie = J
					End If
					If Cl_VariablesGlobales.PedidoXSerie1 Then
						PstrSerie1 = Lector.Rows(J)("Documento")
					End If

					If Cl_VariablesGlobales.PedidoXSerie = True Or Cl_VariablesGlobales.PedidoXSerie1 = False Then
						'If Lector.Rows(J)("serie1").ToString <> "" Then
						'PstrSerie1 = Lector.Rows(J)("serie1")
						'Else
						'PstrSerie1 = ""
						'End If
						If Lector.Rows(J)("FechaP").ToString <> "" Then
							PdatFecha = Lector.Rows(J)("FechaP")
						Else
							PdatFecha = DatFecha.EditValue
						End If

					End If
					If Lector.Rows(J)("descripcion").ToString <> "" Then
						PstrDescipcion = Lector.Rows(J)("descripcion")
					Else
						PstrDescipcion = ""
					End If
					Try
						PstrObservaciones = Lector.Rows(J)("Observaciones")
					Catch ex As Exception
					End Try

					DocRef = Lector.Rows(J)("DocumentoRef")
					'DocRef = Lector.Rows(J)("Documento")

					PdatFechaI = Lector.Rows(J)("Fecha")
					PdatFechaCorte = Lector.Rows(J)("Vence")
					PdatFechaCorte = DatFecha.EditValue
					PintCantidad = Lector.Rows(J)("SaldoFinal")
					PintPrecio = Lector.Rows(J)("Valor")
					PorcentajeDescuento = Lector.Rows(J)("Descuento")

					Call CreaNovedadDocumento(PstrTercero1, PstrDependencia, Documento, Producto, PstrLote, PIntBodega, PstrSerie, PstrSerie1, DocRef, PintCantidad, 1, PintPrecio, 0, 0, PdatFecha, PdatFechaI, PdatFechaCorte, Cl_VariablesGlobales.PedidoXBodega, PstrVendedor, 2, PstrDescipcion, PorcentajeDescuento, 0, PstrObservaciones)
				Catch ex As Exception
					Cl_Funciones.PararBarraProgreso()
					Cl_Funciones.DesplegarError(ex)
				End Try
			Next J


			Strsql = "Update TblNovedadesDocumentos"
			Strsql = Strsql & " set IntEdad = DATEDIFF(day, DatFechai,datfechaf) + 1 "

			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Strsql = " UPDATE TblNovedadesDocumentos "
			Strsql = Strsql & " SET TblNovedadesDocumentos.IntEdad = 1"
			Strsql = Strsql & " From TblProductos INNER JOIN TblNovedadesDocumentos ON TblProductos.StrIdProducto = TblNovedadesDocumentos.StrProducto "

			Strsql = Strsql & " WHERE TblProductos.IntMarcado=1"

			Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			'se valida si se actualiza el valor unitario de la novedad de pedico
			If ChkActualizaValorUnitario.Checked Then

				Cmd = New Cl_EjecutarSQL(1)
				Lector = New DataTable
				Strsql = "Select TblNovedadesDocumentos.StrProducto as producto " & vbCrLf
				Strsql += ", SUM(TblNovedadesDocumentos.IntCantidad) as cantidad " & vbCrLf
				Strsql += " , TblVinculados.IntTipoTercero  as TipoTercero " & vbCrLf
				Strsql += "from TblNovedadesDocumentos" & vbCrLf
				Strsql += "INNER JOIN TblVinculados ON TblNovedadesDocumentos.StrTercero = TblVinculados.StrTercero  and TblNovedadesDocumentos.StrVinculado =TblVinculados.IntIdVinculado " & vbCrLf
				Strsql += "INNER JOIN TblTiposTercero ON TblTiposTercero.IntIdTipoTercero = TblVinculados.IntTipoTercero  " & vbCrLf
				Strsql += " Where IntOrigen=2" & vbCrLf
				Strsql += " And TblTiposTercero.IntAgrupa=1" & vbCrLf
				Strsql += Cl_FuncionesBD.GetCondCombo(TblTercero, "TblNovedadesDocumentos.StrTercero") & vbCrLf
				Strsql += " group by TblNovedadesDocumentos.StrProducto " & vbCrLf
				Strsql += " ,  TblVinculados.IntTipoTercero    " & vbCrLf
				Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
				For J = 0 To Lector.Rows.Count - 1
					Strsql = " UPDATE TblNovedadesDocumentos " & vbCrLf
					Strsql += " SET TblNovedadesDocumentos.IntCantidadAgrupada = " & Lector.Rows(J)("cantidad") & vbCrLf
					Strsql += " From TblNovedadesDocumentos" & vbCrLf
					Strsql += "INNER JOIN TblVinculados ON TblNovedadesDocumentos.StrTercero = TblVinculados.StrTercero  and TblNovedadesDocumentos.StrVinculado =TblVinculados.IntIdVinculado " & vbCrLf
					Strsql += "INNER JOIN TblTiposTercero ON TblTiposTercero.IntIdTipoTercero = TblVinculados.IntTipoTercero  " & vbCrLf
					Strsql += "Where StrProducto = '" & Lector.Rows(J)("producto") & "'" & vbCrLf
					Strsql += "and TblVinculados.IntTipoTercero = '" & Lector.Rows(J)("TipoTercero") & "'" & vbCrLf
					Cl_Funciones.EjecutaInstruccion(Strsql, 1)
				Next

				Lector = New DataTable
				Strsql = "Select TblNovedadesDocumentos.StrTercero as tercero " & vbCrLf
				Strsql += ",TblNovedadesDocumentos.StrVinculado as Vinculado " & vbCrLf
				Strsql += ", TblNovedadesDocumentos.StrProducto As producto " & vbCrLf
				Strsql += ", SUM(TblNovedadesDocumentos.IntCantidad) As cantidad " & vbCrLf
				Strsql += ", TblNovedadesDocumentos.IntCantidadAgrupada As cantidadAgrupada " & vbCrLf
				Strsql += ", TblTiposTercero.IntPrecio As Lista" & vbCrLf
				Strsql += ", TblTiposTercero.IntAgrupa As agrupa" & vbCrLf
				Strsql += "from TblNovedadesDocumentos" & vbCrLf
				Strsql += "INNER JOIN TblVinculados ON TblNovedadesDocumentos.StrTercero = TblVinculados.StrTercero  and TblNovedadesDocumentos.StrVinculado =TblVinculados.IntIdVinculado " & vbCrLf
				Strsql += "INNER JOIN TblTiposTercero ON TblTiposTercero.IntIdTipoTercero = TblVinculados.IntTipoTercero  " & vbCrLf
				Strsql += " Where IntOrigen=2" & vbCrLf
				''Strsql += " And TblTiposTercero.IntListaValor=1" & vbCrLf
				Strsql += Cl_FuncionesBD.GetCondCombo(TblTercero, "TblNovedadesDocumentos.StrTercero") & vbCrLf
				Strsql += " group by TblNovedadesDocumentos.StrTercero" & vbCrLf
				Strsql += " , TblNovedadesDocumentos.StrProducto " & vbCrLf
				Strsql += " , TblNovedadesDocumentos.StrVinculado " & vbCrLf
				Strsql += " ,TblTiposTercero.IntPrecio " & vbCrLf
				Strsql += " ,TblTiposTercero.IntAgrupa " & vbCrLf
				Strsql += " ,TblNovedadesDocumentos.IntCantidadAgrupada " & vbCrLf
				Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
				For J = 0 To Lector.Rows.Count - 1
					Dim lista As Integer = 0
					Dim Valor As Double = 0
					'Trae la lista de precio asignada al tercero  en  la lista de precios del tercero
					lista = Cl_FuncionesBD.GetTerceroProductoCampo(2, Lector.Rows(J)("tercero"), Lector.Rows(J)("producto"), Lector.Rows(J)("Vinculado"))
					'valida si no tiene lista asociada y si no consulta el precio
					If lista = 0 Then
						'trae el precio  asignado  en la lista de precios del tercero
						Valor = Cl_FuncionesBD.GetTerceroProductoCampo(1, Lector.Rows(J)("tercero"), Lector.Rows(J)("producto"), Lector.Rows(J)("Vinculado"))
						' si no encuentra el valor lo busca  en el rango que tiene el producto
						If Valor = 0 Then
							Dim i As Integer = 0
							Dim Cmd1 As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
							Dim Lector1 As DataTable = New DataTable
							Strsql = "Select IntCantidad As CantidadRango" & vbCrLf
							Strsql += ",IntValorUnitario As ValorUnitario" & vbCrLf
							Strsql += "From TblRangosPrecio" & vbCrLf
							Strsql += "Where StrProducto = '" & Lector.Rows(J)("producto") & "'" & vbCrLf
							Strsql += "And IntListaPrecios = " & Lector.Rows(J)("Lista") & vbCrLf
							Lector1 = Cmd1.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
							For i = 0 To Lector1.Rows.Count - 1
								Dim cantida As Double = 0
								If Lector.Rows(J)("agrupa") = 0 Then
									cantida = Lector.Rows(J)("cantidad")
								Else
									cantida = Lector.Rows(J)("cantidadAgrupada")
								End If

								Dim val1 As Double = Lector1.Rows(i)("CantidadRango")

								If i < Lector1.Rows.Count - 1 Then
									Dim val2 As Double = Lector1.Rows(i + 1)("CantidadRango") - 1
									If cantida >= val1 And cantida <= val2 Then
										Valor = Lector1.Rows(i)("ValorUnitario")

									End If
								Else
									If cantida >= Lector1.Rows(i)("CantidadRango") Then
										Valor = Lector1.Rows(i)("ValorUnitario")
									Else
										Valor = Cl_FuncionesBD.GetProductoPrecio(0, Lector.Rows(J)("tercero"), Lector.Rows(J)("producto"), 0, DatFecha.EditValue, Lector.Rows(J)("Vinculado"))
									End If
								End If
								' si no encuentra el valor en el rango de precios se consulta el valor unitario.
								If Valor > 0 Then
									ActualizaValorUnitarioNovedad(Valor, Lector.Rows(J)("tercero"), Lector.Rows(J)("Vinculado"), Lector.Rows(J)("producto"))
									Exit For
								End If
							Next
						Else
							'se actualiza el valor si se encuentra en la lista
							ActualizaValorUnitarioNovedad(Valor, Lector.Rows(J)("tercero"), Lector.Rows(J)("Vinculado"), Lector.Rows(J)("producto"))
						End If
					Else
						'se consulta el valor segun la lista de precios encontrada
						Valor = Cl_FuncionesBD.GetProductoPrecioProducto(Lector.Rows(J)("producto"), lista)
						ActualizaValorUnitarioNovedad(Valor, Lector.Rows(J)("tercero"), Lector.Rows(J)("Vinculado"), Lector.Rows(J)("producto"))
					End If

				Next
				'se hace la consulta para validar el valor minimo a facturar
				Strsql = " Select  novedades.StrTercero, novedades.StrVinculado, novedades.StrProducto from TblNovedadesDocumentos novedades " & vbCrLf
				Strsql += "INNER Join TblVinculados On novedades.StrTercero = TblVinculados.StrTercero  And novedades.StrVinculado =TblVinculados.IntIdVinculado " & vbCrLf
				Strsql += "INNER Join TblTiposTercero ON TblTiposTercero.IntIdTipoTercero = TblVinculados.IntTipoTercero " & vbCrLf
				Strsql += "where IntOrigen = 2 " & vbCrLf
				Strsql += "And TblTiposTercero.IntCantidadMinima <> 0 " & vbCrLf
				Strsql += "group by novedades.StrTercero, novedades.StrVinculado, novedades.StrProducto, TblTiposTercero.IntCantidadMinima " & vbCrLf
				Strsql += "having  sum(IntCantidad) < TblTiposTercero.IntCantidadMinima " & vbCrLf
				Dim Lector2 As DataTable = New DataTable
				Lector2 = Cmd.SelectSqlDataSet(Strsql, "TBL").Tables("TBL")
				For J = 0 To Lector2.Rows.Count - 1
					'realiza la actualizacion del valor unitario en las novedades de documentos
					Strsql = " Update TblNovedadesDocumentos " & vbCrLf
					Strsql += "Set TblNovedadesDocumentos.IntValorUnitario =" & vbCrLf
					Strsql += " (select case when TblNovedadesDocumentos.IntCantidad > 0 then (select TblTiposTercero.IntValorMinimo/sum(TblNovedadesDocumentos.IntCantidad) " & vbCrLf
					Strsql += "From TblNovedadesDocumentos " & vbCrLf
					Strsql += "INNER Join TblVinculados On TblNovedadesDocumentos.StrTercero = TblVinculados.StrTercero  And TblNovedadesDocumentos.StrVinculado =TblVinculados.IntIdVinculado " & vbCrLf
					Strsql += "INNER Join TblTiposTercero On TblTiposTercero.IntIdTipoTercero = TblVinculados.IntTipoTercero  " & vbCrLf
					Strsql += "Where StrProducto = '" & Lector2.Rows(J)("StrProducto") & "'" & vbCrLf
					Strsql += " And TblNovedadesDocumentos.StrTercero = '" & Lector2.Rows(J)("StrTercero") & "'" & vbCrLf
					Strsql += "And StrVinculado = '" & Lector2.Rows(J)("StrVinculado") & "'" & vbCrLf
					Strsql += " group by  TblTiposTercero.IntValorMinimo, tblNovedadesDocumentos.StrTercero, TblTiposTercero.IntIdTipoTercero, tblNovedadesDocumentos.StrProducto) else 0  end) " & vbCrLf
					Strsql += " FROM  TblNovedadesDocumentos " & vbCrLf
					Strsql += "Where StrProducto = '" & Lector2.Rows(J)("StrProducto") & "'" & vbCrLf
					Strsql += "And TblNovedadesDocumentos.StrTercero = '" & Lector2.Rows(J)("StrTercero") & "'" & vbCrLf
					Strsql += "And StrVinculado = '" & Lector2.Rows(J)("StrVinculado") & "'" & vbCrLf

					Cl_Funciones.EjecutaInstruccion(Strsql, 1)
				Next

			End If
			Cl_Funciones.PararBarraProgreso()
			Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
			Cl_Funciones.DesplegarError(ex)
		End Try




	End Sub

	Public Sub ActualizaValorUnitarioNovedad(ByVal Pvalor As Double, ByVal PStrTercero As String, PstrVinculado As String, ByVal Pstrproducto As String)
		Dim Strsql As String
		Strsql = " UPDATE TblNovedadesDocumentos " & vbCrLf
		Strsql += " Set TblNovedadesDocumentos.IntValorUnitario = " & Pvalor & vbCrLf
		Strsql += "Where StrProducto = '" & Pstrproducto & "'" & vbCrLf
		Strsql += "And StrTercero = '" & PStrTercero & "'" & vbCrLf
		Strsql += "And StrVinculado = '" & PstrVinculado & "'" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1)
	End Sub
	Private Sub XGeneraNovedadesPedidos()

		Dim Strsql As String
		Dim Documento As Integer
		Dim Producto As String
		Dim PstrLote As String
		Dim PIntBodega As String
		Dim PstrTercero1 As String
		Dim PstrDependencia As String

		Dim PintCantidad As Double
		Dim PintPrecio As Double
		Dim PstrSerie As String
		Dim DocRef As String = ""
		Dim PdatFecha As Date = DatFecha.EditValue
		Dim PstrSerie1 As String = ""
		Dim PstrDescipcion As String = ""
		Dim PdatFechaI As Date
		Dim PdatFechaCorte As Date
		Dim PstrVendedor As String
		Try



			Cl_FuncionesBD.ValidaNovedades(2)



			Cl_Funciones.IniciarBarrarProgreso(" ... Generando Novedades ...", True, False)


			Strsql = "SELECT DISTINCT TblSaldoPedidos.IntEmpresa as Empresa" & vbCrLf
			Strsql += ",TblSaldoPedidos.StrTercero as Tercero" & vbCrLf
			Strsql += ",TblSaldoPedidos.StrVinculado as Dependencia" & vbCrLf
			Strsql += ",TblSaldoPedidos.StrDVendedor as Vendedor" & vbCrLf
			Strsql += ",TblSaldoPedidos.IntBodega as Bodega" & vbCrLf
			Strsql += ",TblSaldoPedidos.StrProducto as Producto" & vbCrLf
			Strsql += ",TblSaldoPedidos.StrLote as Lote" & vbCrLf
			'Strsql += ",StrSerie1 as Serie" & vbCrLf
			Strsql += ",TblSaldoPedidos.StrSerie as Serie" & vbCrLf
			Strsql += ",TblSaldoPedidos.IntDocumento as Documento" & vbCrLf
			Strsql += ",TblDocumentos.IntDocRef as DocumentoRef" & vbCrLf
			Strsql += ",'0' as DocumentoRef" & vbCrLf
			'Strsql += ",IntDocumentoRef as DocumentoRef" & vbCrLf
			Strsql += ",TblSaldoPedidos.DatFecha as Fecha" & vbCrLf
			Strsql += ",TblSaldoPedidos.DatVence as Vence" & vbCrLf
			Strsql += ",TblSaldoPedidos.IntValor as Valor" & vbCrLf
			Strsql += ",TblSaldoPedidos.IntSaldoFinal as SaldoFinal" & vbCrLf
			'Caso # 291385
			Strsql += ",TblDetalleDocumentos.StrSerie1 as serie1" & vbCrLf
			If Cl_VariablesGlobales.PedidoXSerie = True Then

				Strsql += ",TblDetalleDocumentos.StrDescripcion1 as descripcion" & vbCrLf
				Strsql += ",TblDetalleDocumentos.DatFecha1 as fechaP" & vbCrLf
			End If
			Strsql += "From QrySaldoPedidos as TblSaldoPedidos" & vbCrLf
			Strsql += "lEFT JOIN TblDocumentos On  TblSaldoPedidos.IntEmpresa = TblDocumentos.IntEmpresa and TblSaldoPedidos.IntTransaccion = TblDocumentos.IntTransaccion  and TblSaldoPedidos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf

			Strsql += "lEFT JOIN tblDetalleDocumentos on tblDetalleDocumentos.IntEmpresa= TblDocumentos.IntEmpresa and tblDetalleDocumentos.IntTransaccion=TblDocumentos.IntTransaccion and tblDetalleDocumentos.intDocumento=TblDocumentos.intdocumento" & vbCrLf
			If Cl_VariablesGlobales.PedidoXSerie = True Then
				Strsql += "And TblDetalleDocumentos.StrSerie = TblSaldoPedidos.StrSerie " & vbCrLf
			End If

			Strsql += "WHERE TblSaldoPedidos.IntEmpresa= " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "AND TblSaldoPedidos.IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "AND TblSaldoPedidos.IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Strsql += Cl_FuncionesBD.GetCondCombo(TblTransaccion, "TblSaldoPedidos.IntTransaccion")
			Strsql += Cl_FuncionesBD.GetCondCombo(TblTercero, "TblSaldoPedidos.StrTercero")
			Strsql += Cl_FuncionesBD.GetCondCombo(TblProducto, "TblSaldoPedidos.StrProducto")
			Strsql += Cl_FuncionesBD.GetCondCombo(TblBodega, "TblSaldoPedidos.IntBodega")
			Strsql += "AND TblSaldoPedidos.DatVence <= '" & DatFecha.EditValue & "'" & vbCrLf
			'Strsql += "AND TblSaldoPedidos.IntSaldoFinal <> 0" & vbCrLf
			Strsql += "AND TblSaldoPedidos.IntSaldoFinal > 0" & vbCrLf
			'Strsql += "order by IntEmpresa,StrTercero,IntBodega,StrProducto,IntDocumento,StrLote,StrSerie1"
			Strsql += "order by TblSaldoPedidos.IntEmpresa,TblSaldoPedidos.StrTercero,TblSaldoPedidos.IntBodega,TblSaldoPedidos.StrProducto,TblSaldoPedidos.IntDocumento,TblSaldoPedidos.StrLote,TblSaldoPedidos.StrSerie"


			Dim Cmd As Cl_EjecutarSQL
			Dim Lector As DataTable
			Cmd = New Cl_EjecutarSQL(1)
			Lector = New DataTable
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
			Dim J As Integer
			For J = 0 To Lector.Rows.Count - 1
				Try


					PstrTercero1 = Lector.Rows(J)("Tercero")
					PstrDependencia = Lector.Rows(J)("Dependencia")
					PstrVendedor = Lector.Rows(J)("Vendedor")
					PIntBodega = Lector.Rows(J)("Bodega")
					Documento = Lector.Rows(J)("Documento")
					Producto = Lector.Rows(J)("Producto")
					PstrLote = Lector.Rows(J)("Lote")
					PstrSerie = Lector.Rows(J)("Serie")
					Try
						PstrSerie1 = Lector.Rows(J)("Serie1")
					Catch ex As Exception
						PstrSerie1 = "0"
					End Try

					If Cl_VariablesGlobales.PedidoXSerie = False Then
						PstrSerie = J
					End If
					'segun caso 438858 se quita
					'If Cl_VariablesGlobales.PedidoXSerie1 Then
					'	PstrSerie1 = Lector.Rows(J)("Documento")
					'End If

					If Cl_VariablesGlobales.PedidoXSerie = True Then
						'If Lector.Rows(J)("serie1").ToString <> "" Then
						'PstrSerie1 = Lector.Rows(J)("serie1")
						'Else
						'PstrSerie1 = ""
						'End If
						If Lector.Rows(J)("FechaP").ToString <> "" Then
							PdatFecha = Lector.Rows(J)("FechaP")
						Else
							PdatFecha = DatFecha.EditValue
						End If
						If Lector.Rows(J)("descripcion").ToString <> "" Then
							PstrDescipcion = Lector.Rows(J)("descripcion")
						Else
							PstrDescipcion = ""
						End If
					End If
					DocRef = Lector.Rows(J)("DocumentoRef")
					'DocRef = Lector.Rows(J)("Documento")

					PdatFechaI = Lector.Rows(J)("Fecha")
					PdatFechaCorte = Lector.Rows(J)("Vence")
					PdatFechaCorte = DatFecha.EditValue
					PintCantidad = Lector.Rows(J)("SaldoFinal")
					PintPrecio = Lector.Rows(J)("Valor")

					Call CreaNovedadDocumento(PstrTercero1, PstrDependencia, Documento, Producto, PstrLote, PIntBodega, PstrSerie, PstrSerie1, DocRef, PintCantidad, 1, PintPrecio, 0, 0, PdatFecha, PdatFechaI, PdatFechaCorte, Cl_VariablesGlobales.PedidoXBodega, PstrVendedor, 2, PstrDescipcion, 0, 0, "")
				Catch ex As Exception
					Cl_Funciones.PararBarraProgreso()
					Cl_Funciones.DesplegarError(ex)
				End Try
			Next J


			Strsql = "Update TblNovedadesDocumentos"
			Strsql = Strsql & " set IntEdad = DATEDIFF(day, DatFechai,datfechaf) + 1 "

			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Strsql = " UPDATE TblNovedadesDocumentos "
			Strsql = Strsql & " SET TblNovedadesDocumentos.IntEdad = 1"
			Strsql = Strsql & " From TblProductos INNER JOIN TblNovedadesDocumentos ON TblProductos.StrIdProducto = TblNovedadesDocumentos.StrProducto "

			Strsql = Strsql & " WHERE TblProductos.IntMarcado=1"

			Cl_Funciones.EjecutaInstruccion(Strsql, 1)


			Cl_Funciones.PararBarraProgreso()
			Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Private Sub GeneraNovedadesContratos()

		Dim Strsql As String
		Dim Documento As Integer
		Dim Producto As String
		Dim PstrLote As String
		Dim PIntBodega As String
		Dim PstrTercero As String = ""
		Dim PstrDependencia As String = "0"
		Dim StrCondicion As String
		Dim PintCantidad As Double
		Dim PintFactor As Double
		Dim PintPrecio As Double
		Dim PstrSerie As String
		Dim PstrSerie1 As String
		Dim DocRef As String
		Dim PdatFecha As Date
		Dim PdatFechaI As Date
		Dim PdatFechaF As Date
		Dim PstrVendedor As String
		Dim PstrVendedorExterno As String
		Dim PIntBase As Integer
		Dim PIntPorcentaje As Double
		Dim PstrDetalle As String

		Cl_FuncionesBD.ValidaNovedades(4)
		Cl_Funciones.IniciarBarrarProgreso(" ... Generando Novedades ...... ", True, False)
		Try
			Select Case Intervalo.OptIntervalo.EditValue
				Case "Periodo"
					StrCondicion = "And cast(left(TblReferenciasTercero.datFechaF,11) as datetime) >= '" & Cl_VariablesGlobales.FechaInicial & "'" & vbCrLf
					StrCondicion += "And cast(left(TblReferenciasTercero.datFechaF,11) as datetime) <= '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
				Case Else
					StrCondicion = "And cast(left(TblReferenciasTercero.datFechaF,11) as datetime) >= '" & Intervalo.FechaI.Text & "'" & vbCrLf
					StrCondicion += "And cast(left(TblReferenciasTercero.datFechaF,11) as datetime) <= '" & Intervalo.FechaF.Text & "'" & vbCrLf

			End Select


			Strsql = "  Select TblTerceros.StrIdTercero  as Tercero " & vbCrLf
			Strsql += " ,Min(TblReferenciasTercero.IntDocumento) as Documento" & vbCrLf
			Strsql += " ,  TblReferenciasTercero.StrProducto as Producto" & vbCrLf
			Strsql += " ,Min(TblReferenciasTercero.StrReferencia) as Serie" & vbCrLf
			Strsql += " ,(TblReferenciasTercero.StrCodLic) as Serie1" & vbCrLf
			Strsql += " ,Min(TblReferenciasTercero.IntDocumento) as DocumentoRef" & vbCrLf
			If CboReferenciaMarcada.EditValue = "Marcados" Then
				Strsql += ",(TblReferenciasTercero.IntCantidad) as Factor" & vbCrLf
				Strsql += ",(TblReferenciasTercero.IntMes) as Cantidad" & vbCrLf

			Else
				Strsql += ",(TblReferenciasTercero.IntCantidad) as Cantidad" & vbCrLf
				Strsql += ",1 as Factor" & vbCrLf

			End If
			Strsql += " ,  TblReferenciasTercero.StrVendedor as Vendedor" & vbCrLf
			Strsql += ",TblReferenciasTercero.StrVendedorExterno as VendedorExterno" & vbCrLf

			'[758509] Se agrega para seleccionar el precio correspondiente de acuerdo a la lista de precios
			Strsql += ",CASE WHEN Max(TblReferenciasTercero.IntListaPrecio) = 1 THEN Max(TblProductos.IntPrecio1)" & vbCrLf
			Strsql += "WHEN Max(TblReferenciasTercero.IntListaPrecio) = 2 THEN Max(TblProductos.IntPrecio2)" & vbCrLf
			Strsql += "WHEN Max(TblReferenciasTercero.IntListaPrecio) = 3 THEN Max(TblProductos.IntPrecio3)" & vbCrLf
			Strsql += "WHEN Max(TblReferenciasTercero.IntListaPrecio) = 4 THEN Max(TblProductos.IntPrecio4)" & vbCrLf
			Strsql += "WHEN Max(TblReferenciasTercero.IntListaPrecio) = 5 THEN Max(TblProductos.IntPrecio5)" & vbCrLf
			Strsql += "WHEN Max(TblReferenciasTercero.IntListaPrecio) = 6 THEN Max(TblProductos.IntPrecio6)" & vbCrLf
			Strsql += "WHEN Max(TblReferenciasTercero.IntListaPrecio) = 7 THEN Max(TblProductos.IntPrecio7)" & vbCrLf
			Strsql += "WHEN Max(TblReferenciasTercero.IntListaPrecio) = 8 THEN Max(TblProductos.IntPrecio8)" & vbCrLf
			Strsql += "ELSE Max(TblProductos.IntPrecio1) END AS ValorUnitario" & vbCrLf

			Strsql += ",Min(TblReferenciasTercero.DatFechaI) as FechaI" & vbCrLf
			Strsql += ",Min(TblReferenciasTercero.DatFechaF) as FechaF" & vbCrLf
			Strsql += ",Max(TblReferenciasTercero.IntMes) as Meses" & vbCrLf
			''Strsql += ", max (tblterceros.StrVendedor) as vendedor" & vbCrLf
			Strsql += ",Min(TblReferenciasTercero.StrComentario) as Detalle" & vbCrLf
			If CboReferenciaMarcada.EditValue = "Marcados" Then
				Strsql += ",Min(TblReferenciasTercero.IntPorcentaje) as Porcentaje" & vbCrLf
			Else
				Strsql += ",CASE  WHEN TblReferenciasTercero.IntPorcentaje = 0
                                THEN 0.05000
                          WHEN TblReferenciasTercero.IntPorcentaje = 0.05000
                               THEN 0.10000
                          WHEN TblReferenciasTercero.IntPorcentaje = 0.10000
                                THEN 0.15000
                           ELSE TblReferenciasTercero.IntPorcentaje
                          End AS Porcentaje" & vbCrLf

			End If
			Strsql += ",TblAplicativos.IntNroAccesos As Accesos" & vbCrLf

			Strsql += "  FROM TblReferenciasTercero" & vbCrLf
			Strsql += "INNER JOIN TblTerceros ON TblReferenciasTercero.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
			Strsql += "INNER JOIN TblReferencias ON TblReferenciasTercero.StrReferencia = TblReferencias.StrIdReferencia" & vbCrLf
			Strsql += "INNER JOIN tblproductos on TblReferenciasTercero.StrProducto = TblProductos.StrIdProducto" & vbCrLf
			Strsql += "Left join  TblAplicativos ON TblReferenciasTercero.IntEmpresa = TblAplicativos.IntEmpresa AND TblReferenciasTercero.StrReferencia = TblAplicativos.StrReferencia AND " & vbCrLf
			Strsql += " TblReferenciasTercero.StrTercero = TblAplicativos.StrTercero " & vbCrLf

			If CboReferenciaMarcada.EditValue = "No Marcados" Then
				Strsql += "And TblReferenciasTercero.StrReferencia = TblAplicativos.IntAplicativo" & vbCrLf
			End If

			Strsql += "  And TblReferenciasTercero.StrCodLic = TblAplicativos.StrCod " & vbCrLf
			Strsql += "Where TblReferenciasTercero.StrReferencia <>'0'" & vbCrLf
			Strsql += "And TblTerceros.IntTEstado <> '0'" & vbCrLf
			Strsql += "And TblReferenciasTercero.Intrenovacion = 1" & vbCrLf
			'Strsql += " And TblAplicativos.IntTipo =1" & vbCrLf
			Strsql += Cl_FuncionesBD.GetCondCombo(TblTiposTercero, "TblTerceros.IntTipoTercero")
			Strsql += Cl_FuncionesBD.GetCondCombo(TblReferencia, "TblReferencias.StrIdReferencia")
			Select Case CboReferenciaMarcada.EditValue
				Case "Marcados"
					Strsql += "And TblReferencias.IntMarcado = 1" & vbCrLf
				Case "No Marcados"
					Strsql += "And TblReferencias.IntMarcado = 0" & vbCrLf
			End Select
			Strsql += StrCondicion
			Strsql += "GROUP BY TblReferenciasTercero.IntEmpresa" & vbCrLf
			Strsql += ",TblReferenciasTercero.Intrenovacion" & vbCrLf
			Strsql += ",TblTerceros.StrIdTercero " & vbCrLf
			Strsql += ",TblTerceros.StrNombre " & vbCrLf
			Strsql += ",TblReferencias.StrIdReferencia " & vbCrLf
			Strsql += ",TblReferencias.StrDescripcion " & vbCrLf
			Strsql += ", TblReferenciasTercero.StrProducto" & vbCrLf
			Strsql += ",TblAplicativos.IntNroEstaciones " & vbCrLf
			Strsql += ", TblReferenciasTercero.StrReferencia " & vbCrLf
			Strsql += ", TblReferenciasTercero.IntCantidad " & vbCrLf
			Strsql += ",TblReferenciasTercero.IntMes " & vbCrLf
			Strsql += ",TblReferenciasTercero.StrCodLic " & vbCrLf
			Strsql += ",TblReferenciasTercero.IntPorcentaje " & vbCrLf
			Strsql += ", TblReferenciasTercero.StrVendedor  " & vbCrLf
			Strsql += ", TblReferenciasTercero.StrVendedorExterno " & vbCrLf
			Strsql += ", TblAplicativos.IntNroAccesos " & vbCrLf
			Dim Cmd As Cl_EjecutarSQL
			Dim Lector As DataTable
			Cmd = New Cl_EjecutarSQL(1)
			Lector = New DataTable
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
			Dim J As Integer
			For J = 0 To Lector.Rows.Count - 1

				''Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Novedades de facturación ... " & vbCrLf & "de " & J + 1 & " a " & Lector.Rows.Count - 1


				PstrTercero = Lector.Rows(J)("Tercero")

				PstrVendedor = Lector.Rows(J)("Vendedor")
				PstrVendedorExterno = Lector.Rows(J)("VendedorExterno")
				PIntBodega = "0"
				'si no existe numero de documento se asigna un cero
				Try
					Documento = Lector.Rows(J)("Documento")
				Catch ex As Exception
					Documento = 0
				End Try

				Producto = Lector.Rows(J)("Producto")
				PstrLote = "0"
				PstrSerie = Lector.Rows(J)("Serie")
				PstrSerie1 = Lector.Rows(J)("Serie1")
				DocRef = Lector.Rows(J)("DocumentoRef")
				PdatFecha = Lector.Rows(J)("FechaF")
				PdatFechaI = If(IsDate(DatFechaI.EditValue), DatFechaI.EditValue, Cl_VariablesGlobales.FechaNula)
				PdatFechaF = Cl_FuncionesFecha.SumaFecha(PdatFechaI, 2, Lector.Rows(J)("Meses"))
				PdatFechaF = DateAdd(DateInterval.Day, -1, PdatFechaF)

				PintCantidad = Lector.Rows(J)("Cantidad")
				PintFactor = Lector.Rows(J)("Factor")
				PintPrecio = Lector.Rows(J)("ValorUnitario")
				Try
					PstrDetalle = Lector.Rows(J)("Detalle")
				Catch ex As Exception
					PstrDetalle = ""
				End Try
				Try
					PIntBase = Lector.Rows(J)("Accesos")
				Catch ex As Exception
					PIntBase = 0
				End Try
				Try
					PIntPorcentaje = Lector.Rows(J)("Porcentaje")
				Catch ex As Exception
					PIntPorcentaje = 0
				End Try


				Call CreaNovedadDocumento(PstrTercero, PstrDependencia, Documento, Producto, PstrLote, PIntBodega, PstrSerie, PstrSerie1, DocRef, PintCantidad, PintFactor, PintPrecio, 0, PIntBase, PdatFecha, PdatFechaI, PdatFechaF, Cl_VariablesGlobales.PedidoXBodega, PstrVendedor, 4, PstrDetalle, PIntPorcentaje, 0, "", PstrVendedorExterno)

			Next J
			Cl_Funciones.PararBarraProgreso()
		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
			Cl_FuncionesForms.MensajeCritico(ex.Message & "Tercero : " & PstrTercero)
		End Try


		Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
	End Sub
	''' <summary>
	''' Inserta la información en la tabla de Novedades de documentos
	''' </summary>
	''' <param name="PstrTercero">Tercero</param>
	''' <param name="PstrDependencia">Dependencia</param>
	''' <param name="PintDocumento">Número de Documento</param>
	''' <param name="PstrProducto">Producto</param>
	''' <param name="PIntBodega">Bodega</param>
	''' <param name="PstrSerie">Serie que se encuentra en el detalle del documento</param>
	''' <param name="PstrSerie1">Serie 1 que se encuentra en el detalle del documento</param>
	''' <param name="PstrDocumentoref">Documento Referencia</param>
	''' <param name="PintCantidad">Cantidad</param>
	''' <param name="PintPrecio">Precio</param>
	''' <param name="PintEdad">Edad</param>
	''' <param name="PIntBase">Base</param>
	''' <param name="PdatFecha">Fecha que se encuentra en el detalle del documento</param>
	''' <param name="PdatFechaI">Fecha Inicial</param>
	''' <param name="PdatFechaCorte">fecha Corta</param>
	''' <param name="PintTipo">Tipo</param>
	''' <param name="PstrVendedor">Vendedor</param>
	''' <param name="PIntOrigen">Origen</param>
	''' <param name="PstrDescipcion">Descipcion que se encuentra en el detalle del documento</param>
	''' <remarks></remarks>
	Private Sub CreaNovedadDocumento(ByVal PstrTercero As String, ByVal PstrDependencia As String, ByVal PintDocumento As Long, ByVal PstrProducto As String, ByVal PstrLote As String, ByVal PIntBodega As String, ByVal PstrSerie As String, ByVal PstrSerie1 As String, ByVal PstrDocumentoref As String, ByVal PintCantidad As Double, ByVal PintFactor As Double, ByVal PintPrecio As Double, ByVal PintEdad As Integer, ByVal PIntBase As Double, ByVal PdatFecha As Date, ByVal PdatFechaI As Date, ByVal PdatFechaCorte As Date, ByVal PintTipo As Byte, ByVal PstrVendedor As String, ByVal PIntOrigen As Integer, ByVal PstrDescipcion As String, ByVal PintDescuento As Double, Optional ByVal PstrMoneda As String = "0", Optional ByVal PstrObservaciones As String = "", Optional ByVal PstrVendedorExterno As String = "0")

		Dim Strsql As String
		Try

			' sddsfds f
			Strsql = "INSERT INTO TblNovedadesDocumentos ( Tipo, IntEmpresa, StrTercero, StrVinculado, StrDoc, StrProducto, StrLote, IntCantidad, IntFactor, IntValorUnitario, StrSerie, StrSerie1, StrDocumentoRef, IntEdad, IntBase, DatFecha, DatFechaI, DatFechaF, strvendedor,StrVendedorExterno, StrDescripcion, IntOrigen, StrMoneda, IntDescuento, StrObservaciones)" & vbCrLf
			Strsql += "Select 1" & vbCrLf
			Strsql += "," & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += ",'" & PstrTercero & "'" & vbCrLf
			Strsql += ",'" & PstrDependencia & "'" & vbCrLf
			Strsql += "," & PintDocumento & vbCrLf
			Strsql += ",'" & PstrProducto & "'" & vbCrLf
			Strsql += ",'" & PstrLote & "'" & vbCrLf
			Strsql += "," & PintCantidad & vbCrLf
			Strsql += "," & PintFactor & vbCrLf
			Strsql += "," & PintPrecio & vbCrLf
			Strsql += ",'" & PstrSerie & "'" & vbCrLf
			Strsql += ",'" & PstrSerie1 & "'" & vbCrLf
			Strsql += ",'" & PstrDocumentoref & "'" & vbCrLf
			Strsql += "," & 0 & vbCrLf
			Strsql += "," & PIntBase & vbCrLf
			Strsql += ",'" & PdatFecha & "'" & vbCrLf
			Strsql += ",'" & PdatFechaI & "'" & vbCrLf
			Strsql += ",'" & PdatFechaCorte & "'" & vbCrLf
			Strsql += ",'" & PstrVendedor & "'" & vbCrLf
			Strsql += ",'" & PstrVendedorExterno & "'" & vbCrLf
			Strsql += ",'" & PstrDescipcion & "'" & vbCrLf
			Strsql += "," & PIntOrigen & vbCrLf
			Strsql += ",'" & PstrMoneda & "'" & vbCrLf
			Strsql += ",'" & PintDescuento & "'" & vbCrLf
			Strsql += ",'" & PstrObservaciones & "'" & vbCrLf
			If Cl_Funciones.EjecutaInstruccion(Strsql, 1) <> "OK" Then
				Strsql = Strsql
			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub




	Private Sub CmdGenerarNovPedidos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGenerarNovPedidos.Click
		GeneraNovedadesPedidos()
	End Sub

	Private Sub CmdGenerarNovContratos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGenerarNovContratos.Click
		GeneraNovedadesContratos()
	End Sub

	Private Sub GeneraNovedadesOrdenCompra()

		Dim Strsql As String
		Dim Documento As Integer
		Dim Producto As String
		Dim PstrLote As String
		Dim PIntBodega As String
		Dim PstrTercero1 As String
		Dim PstrDependencia As String

		Dim PintCantidad As Double
		Dim PintPrecio As Double
		Dim PstrSerie As String
		Dim DocRef As String
		Dim PdatFecha As Date
		Dim PdatFechaCorte As Date
		Dim PstrVendedor As String
		Dim novedades As Boolean = False
		Dim PstrMoneda As String
		Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
		Dim Lector As DataTable = New DataTable

		Try

			Cl_FuncionesBD.ValidaNovedades(3)

			Strsql = "SELECT * " & vbCrLf
			Strsql += "From TblMaxMinInf" & vbCrLf
			Strsql = Strsql & "Where StrUsuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
			Strsql += Cl_FuncionesBD.GetCondCombo(OCTblTercero, "StrProveedor")
			Strsql += Cl_FuncionesBD.GetCondCombo(OCTblProducto, "StrProducto")
			Strsql += Cl_FuncionesBD.GetCondCombo(OCTblBodega, "IntBodega")
			Strsql += "And IntReorden > 0" & vbCrLf

			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
			Dim J As Integer
			For J = 0 To Lector.Rows.Count - 1
				Try
					PstrTercero1 = Lector.Rows(J)("StrProveedor")
					PstrDependencia = "0"
					PstrVendedor = "0"

					PIntBodega = Lector.Rows(J)("IntBodega")
					Documento = 0
					Producto = Lector.Rows(J)("StrProducto")
					PstrLote = "0"
					PstrSerie = ""
					PstrSerie = J
					DocRef = "0"
					PdatFecha = DatFecha.EditValue
					PdatFechaCorte = DatFecha.EditValue
					PdatFechaCorte = DatFecha.EditValue
					PintCantidad = Lector.Rows(J)("IntReorden")
					PintPrecio = Lector.Rows(J)("IntPrecioCompra")
					PstrMoneda = Lector.Rows(J)("StrMoneda")

					Call CreaNovedadDocumento(PstrTercero1, PstrDependencia, Documento, Producto, PstrLote, PIntBodega, PstrSerie, 0, DocRef, PintCantidad, 1, PintPrecio, 0, 0, PdatFecha, PdatFecha, PdatFechaCorte, Cl_VariablesGlobales.PedidoXBodega, PstrVendedor, 3, "", 0, PstrMoneda)
					novedades = True
				Catch ex As Exception

					Cl_Funciones.DesplegarError(ex)
				End Try
			Next J
			If novedades Then
				Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
			Else
				Cl_FuncionesForms.MensajeSatisfactorio("No hay novedades a generar.")
			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Private Sub CmdGenerarNovOrdenCompra_Click(sender As Object, e As EventArgs) Handles CmdGenerarNovOrdenCompra.Click
		GeneraNovedadesOrdenCompra()
	End Sub

	Private Sub TblTercero_TeclaEnter(Sender As Object) Handles TblTercero.TeclaEnter
		TblDependencia.CampoClave1 = TblTercero.TxtClave.Text

	End Sub


End Class