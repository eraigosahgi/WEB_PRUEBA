Imports FworkHgi
Imports HGIFe
Imports ConexionDatosHGInet
Public Class Ctrl_Picking
	Public Shared Forma As FrmPicking
	Public Sub New(ByVal form As FrmPicking)
		Forma = form
	End Sub


	Public Function SqlPendientes(ByVal Ptransaccion As HgiComboTabla) As String
		Dim StrSql As String = String.Empty
		Try

			StrSql = "SELECT 
                    TblPedidos.IntTransaccion as Transaccion
                    , TblPedidos.IntDocumento as Documento
                    , TblPedidos.Strtercero as  Proveedor
                    ,TblTerceros.StrNombre as Nombre
                    ,TblPedidos.DatFecha
                    ,TblPedidos.DatVence
                     FROM QrySaldoPedidos TblPedidos
                    INNER JOIN tblterceros On  TblPedidos.StrTercero = TblTerceros.StrIdTercero
                    INNER JOIN TblDocumentos doc ON TblPedidos.intEmpresa = doc.IntEmpresa and TblPedidos.IntTransaccion = doc.IntTransaccion
													and TblPedidos.IntDocumento = doc.IntDocumento
                    INNER JOIN TblTransacciones Tr ON doc.IntEmpresa = Tr.IntEmpresa and doc.IntTransaccion = Tr.IntIdTransaccion " & vbCrLf

			StrSql += "WHERE TblPedidos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += " And TblPedidos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			StrSql += " And TblPedidos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			StrSql += " And TblPedidos.IntTransaccion = '" & Ptransaccion.TxtClave.Text & "'" & vbCrLf
			StrSql += " and doc.IntGestion >= 2"
			StrSql += " And IntSaldoFinal > 0 "
			StrSql += "  And tr.IntTipoPedido= 1 " & vbCrLf

			StrSql += "  group by TblPedidos.IntTransaccion  
			, TblPedidos.IntDocumento 
			, TblPedidos.Strtercero 
			,TblTerceros.StrNombre 
			,TblPedidos.DatFecha
			,TblPedidos.DatVence " & vbCrLf

		Catch ex As Exception

		End Try
		Return StrSql

	End Function


	Public Function CambiarEstadoOrdenCompra(ByVal DtOrdenCompra As DataTable) As Boolean
		Dim StrSql As String = String.Empty
		Dim i As Integer
		Try
			For i = 0 To DtOrdenCompra.Rows.Count - 1
				StrSql = "Update TblDocumentos Set  IntGestion = 3 " & vbCrLf
				StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += "AND Inttransaccion  = '" & DtOrdenCompra.Rows(i)("Transaccion") & "'" & vbCrLf
				StrSql += "AND IntDocumento  = '" & DtOrdenCompra.Rows(i)("Documento") & "'" & vbCrLf
				Cl_Funciones.EjecutaInstruccion(StrSql, 0)

			Next
		Catch ex As Exception
			Return False
		End Try
		Return True
	End Function

	''' <summary>
	''' 
	''' </summary>
	''' <param name="PTransaccion"></param>
	''' <param name="PDocumento"></param>
	''' <param name="PTransaccionPed"></param>
	''' <remarks></remarks>
	Public Sub CargarDetallePedido(ByVal PTransaccion As TblTransacciones, ByVal PDocumento As Long, ByVal PTransaccionPed As String, ByVal PDocumentoPedido As Long)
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
		Dim StrUbicacion As String
		Dim StrBodegaDocumento As String
		Dim StrBodega As String
		Dim StrBodegaInv As String = "0"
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
		Dim PstrTransaccion As String
		Dim PintDocumento As Long
		Dim PstrSucursalDet As String
		Dim PstrCCostoDet As String
		Dim PstrSubCCostoDet As String
		Dim Vinculado As String
		Dim StrVendedor As String
		Dim StrDescripcion1 As String
		Dim StrSql As String
		Dim Msg As String = ""
		Dim PintSaldo As Double


		Dim StrUnidad As String
		Dim IntCantidadInv As Double
		Dim PbolProductoGratis As Boolean
		Dim PintBase As Double


		Try

			Dim BProducto As String
			BProducto = ""


			StrBodegaDocumento = Cl_FuncionesBD.GetDocumentoCampoString(PTransaccion.IntIdTransaccion, PDocumento, "IntBodega")


			PintTotalizaPedido1 = 1

			'Se quita proceso para que genere la informacion a lo que este cargado en el periodo que se esta haciendo
			'Validación del control de Periodo
			'If PTransaccion.IntControlPeriodo = 1 Then
			'    'Actualiza los pedidos
			'    Dim i As Integer
			'    Dim FechaFinal As Date
			'    FechaFinal = Cl_FuncionesBD.GetDocumentoCampoFecha(PTransaccionPed, PDocumentoPedido, "DatFecha")
			'    Dim mes = Cl_FuncionesFecha.Mes(FechaFinal) - 1
			'    For i = mes To Cl_VariablesGlobales.PeriodoActual
			'        Dim Proceso As New Cl_FuncionesBD(Forma)
			'        Proceso.GeneraSaldosPedido(0, Cl_VariablesGlobales.AgnoActual, i, 0, 0, True)
			'    Next i
			'End If

			PStrPedido = PDocumentoPedido
			StrSql = "SELECT TblSaldoPedidos.IntTransaccion as Transaccion" & vbCrLf
			StrSql += ",TblSaldoPedidos.StrTercero as TerceroEnca" & vbCrLf
			StrSql += ",TblSaldoPedidos.StrProducto as Producto" & vbCrLf
			StrSql += ",TblDetalleDocumentos.IntId as IntId" & vbCrLf

			If Cl_VariablesGlobales.PedidoXLote = True Then
				StrSql += ",TblSaldoPedidos.StrLote As Lote" & vbCrLf
			Else
				StrSql += ", TblDetalleDocumentos.StrLote as Lote" & vbCrLf
			End If

			StrSql += ",TblSaldoPedidos.StrTalla As Talla" & vbCrLf

			If Cl_VariablesGlobales.PedidoXColor = True Then
				StrSql += ",TblSaldoPedidos.StrColor As Color" & vbCrLf
			Else
				StrSql += ",TblDetalleDocumentos.StrColor As Color" & vbCrLf
			End If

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
			If PTransaccion.IntManSerie2 = 1 Then
				StrSql += ",TblDetalleDocumentos.StrSerie2 As Serie2" & vbCrLf
			End If
			If PTransaccion.IntManSerie3 = 1 Then
				StrSql += ",TblDetalleDocumentos.StrSerie3 As Serie3" & vbCrLf
			End If
			StrSql += ",TblDetalleDocumentos.IntFactor As Factor" & vbCrLf
			StrSql += ",TblDetalleDocumentos.DatFecha1 As Fecha1" & vbCrLf
			StrSql += ",TblDetalleDocumentos.DatFecha2 As Fecha2" & vbCrLf

			'StrSql += ",Max(TblDetalleDocumentos.IntId) As IntId" & vbCrLf
			'StrSql += ",isnull(TblDetalleDocumentos.StrDescripcion1,'') as Descripcion1" & vbCrLf
			StrSql += ",Min(TblDetalleDocumentos.StrDescripcion1) as Descripcion1" & vbCrLf
			StrSql += ",TblDetalleDocumentos.StrSucursal as Sucursal" & vbCrLf
			StrSql += ",TblDetalleDocumentos.StrCCosto as CCosto" & vbCrLf
			StrSql += ",TblDetalleDocumentos.StrSubCCosto as SubCCosto" & vbCrLf

			StrSql += ",TblDetalleDocumentos.IntGratis as Gratis" & vbCrLf
			StrSql += ",SUM (TblDetalleDocumentos.IntVlrBaseImpto) as VlrBaseImpto" & vbCrLf
			StrSql += ",TblDetalleDocumentos. StrUnidad as Unidad " & vbCrLf
			StrSql += " , ubi.StrUbicacion AS Ubicacion " & vbCrLf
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
			StrSql += "Left Join TblMaximoMinimo ubi On ubi.StrProducto = TblSaldoPedidos.StrProducto  And  ubi.IntBodega= " & "'" & StrBodegaDocumento & "'" & vbCrLf

			StrSql += "Where TblSaldoPedidos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

			StrSql += "And TblSaldoPedidos.IntDocumento = " & PDocumentoPedido & vbCrLf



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
			If Cl_VariablesGlobales.PedidoXColor = True Then
				StrSql += ",TblSaldoPedidos.StrColor" & vbCrLf
			Else
				StrSql += ",TblDetalleDocumentos.StrColor" & vbCrLf
			End If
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

			If PTransaccion.IntManSerie2 = 1 Then
				StrSql += ",TblDetalleDocumentos.StrSerie2" & vbCrLf
			End If

			If PTransaccion.IntManSerie2 = 1 Then
				StrSql += ",TblDetalleDocumentos.StrSerie3" & vbCrLf
			End If

			StrSql += ",TblDetalleDocumentos.IntId" & vbCrLf
			StrSql += " , ubi.StrUbicacion " & vbCrLf

			StrSql += "ORDER BY ubi.StrUbicacion" & vbCrLf

			'StrSql += "ORDER BY Max(TblDetalleDocumentos.IntId)" & vbCrLf


			Dim Cmd As Cl_EjecutarSQL
			Dim Lector As DataTable

			Cmd = New Cl_EjecutarSQL(1)
			Lector = New DataTable
			Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
			Dim J As Integer
			If Lector.Rows.Count = 0 Then
				Cl_FuncionesForms.MensajeSatisfactorio("No hay Pedidos Pendientes")
			End If


			For J = 0 To Lector.Rows.Count - 1
				Try


					PstrTransaccion = Lector.Rows(J)("Transaccion")
					Try
						PrStrTercero = Lector.Rows(J)("Tercero")
					Catch ex As Exception
						PrStrTercero = "0"
					End Try

					StrProducto = Lector.Rows(J)("Producto")
					StrBodega = Lector.Rows(J)("Bodega")
					StrLote = Lector.Rows(J)("lote")
					StrTalla = Lector.Rows(J)("Talla")
					StrColor = Lector.Rows(J)("Color")
					Try
						StrUbicacion = Lector.Rows(J)("Ubicacion")
					Catch ex As Exception
						StrUbicacion = "0"
					End Try

					Try
						IntFactor = Lector.Rows(J)("Factor")
					Catch ex As Exception
						IntFactor = 1
					End Try

					PDatFecha1 = If(IsDate(Lector.Rows(J)("Fecha1")), Lector.Rows(J)("Fecha1"), Cl_VariablesGlobales.FechaNula)
					PDatFecha2 = If(IsDate(Lector.Rows(J)("Fecha2")), Lector.Rows(J)("Fecha2"), Cl_VariablesGlobales.FechaNula)
					PintDocumento = Lector.Rows(J)("Documento")

					PrIntvalorU = Cl_FuncionesBD.GetDetalleDocumentosCampoDouble(PstrTransaccion, PintDocumento, StrProducto, "IntValorUnitario", Lector.Rows(J)("IntId"))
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


					If PTransaccion.IntPrecioUnitario = 7 Then
						PrIntvalorU = Cl_FuncionesBD.GetInventarioCostoProducto(StrProducto, StrLote, StrBodegaDocumento)
					End If


					PrStrSerie1 = PintDocumento
					If Cl_VariablesGlobales.PedidoXSerie1 = True Then
						PrStrSerie1 = Lector.Rows(J)("Serie1")

					End If

					If PTransaccion.IntManSerie2 = 1 Then
						PrStrSerie2 = Lector.Rows(J)("Serie2")
					Else
						PrStrSerie2 = "0"
					End If

					If PTransaccion.IntManSerie3 = 1 Then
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
						StrBodegaInv = StrBodegaDocumento
					End If
					If Cl_VariablesGlobales.PedidoSoloSaldo = True And (PTransaccion.IntTipoTransaccion = 20 Or PTransaccion.IntTipoTransaccion = 4) Then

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

						PintSaldo = Cl_FuncionesBD.GetInventarioSaldo(StrProducto, StrLoteInv, StrTallaInv, StrColorInv, StrBodegaInv, StrUbicacion, Cl_VariablesGlobales.PedidoXLote, Cl_VariablesGlobales.PedidoXTalla, Cl_VariablesGlobales.PedidoXColor, True)

						If Cl_FuncionesBD.GetProductoCampoByte(StrProducto, "IntKardex") = 0 Then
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


					If PbolInserta = True Then


						'Insertar detalle 
						Dim insertar As Boolean = True

						'Se agrega ciclo para ingresar detalles si se maneja lotes segun la cantidad pedida y disponibilidad de inv en lotes.
						While insertar = True
							insertar = CreaDetalleDocumentos(PTransaccion.IntIdTransaccion, PDocumento, StrProducto, StrUnidad, StrLote, StrTalla, StrColor, PintDocumento, PrStrTercero, PrIntCantidad, IntCantidadInv, PrIntvalorU, PrStrSerie, PrStrSerie1, PrStrSerie2, PrStrSerie3, IntFactor, PDatFecha1, PDatFecha2, StrBodegaInv, False, 0, PrPorDescuento, Vinculado, StrVendedor, PstrSucursalDet, PstrCCostoDet, PstrSubCCostoDet, 0, 0, StrDescripcion1, False, 1, Msg, PbolProductoGratis, PintBase, StrUbicacion)
						End While



					End If


				Catch ex As Exception
					Cl_Funciones.DesplegarError(ex)
				End Try
			Next J

			Cl_FuncionesBD.ActualizaDetalleDocumento(PTransaccion.IntIdTransaccion, PDocumento, False, PTransaccion.IntIvaIncluido)


		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub


	Public Function CreaDetalleDocumentos(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PProducto As String, ByVal PStrUnidad As String, ByVal PLote As String, ByVal PTalla As String, ByVal PColor As String, ByVal PstrDocRefD As String, ByVal PstrTercero1 As String, ByVal PintCantidad As Double, ByVal PintCantidadInv As Double, ByVal PintPrecio1 As Double, ByVal PstrSerie As String, ByVal PstrSerie1 As String, ByVal PstrSerie2 As String, ByVal PstrSerie3 As String, ByVal PintFactor As Double, ByVal PDatFecha1 As Date, ByVal PDatFecha2 As Date, ByVal PstrBodega As String, ByVal PDescuentoTercero As Boolean, ByVal PDescuentoU As Double, ByVal PPorDescuento As Double, ByVal PStrDependencia As String, ByVal PVendedor As String, ByVal PSucursal As String, ByVal PCCosto As String, ByVal PSubCCosto As String, ByVal PTipo As Byte, ByVal PintValorCosto As Double, ByVal PDescripcion1 As String, ByVal PActualizaPrecio0 As Boolean, ByVal PMensaje As Byte, ByRef PmensajeRet As String, ByVal PGratis As Boolean, ByVal PValorBaseImpuesto As Double, ByVal PstrUbicacion As String) As Boolean
		Dim Strsql As String
		Dim MIntIva As Double
		Dim MIntImpuesto1A As Double
		Dim MIntImpuesto2A As Double
		Dim MintVrTotal As Double
		'Dim mstrUnidad1 As String
		Dim GintFactor1 As Double
		Dim PintSaldo As Double
		Dim ControlExistencias As Byte
		Dim MintPorDescuento As Double
		Dim MintValDescuento As Double
		Dim DecimalesDetTr As Byte
		Dim PintVUSaldoF As Double
		Dim TransaccionG As TblTransacciones
		Dim RestaValor As Double
		Dim IntFactorW As Decimal = 1
		Dim Cmd As Cl_EjecutarSQL
		Dim Lector As DataTable = New DataTable()


		'obtiene la información de la transacción
		Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", PTransaccion)

		'convierte el DataTable al objeto
		TransaccionG = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

		DecimalesDetTr = TransaccionG.IntDecimalesDet
		Try

			If Cl_FuncionesBD.GetProductoCampoByte(PProducto, "IntVigente") = 0 Then
				Return False
				Exit Function
			End If

			If TransaccionG.IntTipoTransaccion = 20 Or TransaccionG.IntTipoTransaccion = 4 Then
				ControlExistencias = TransaccionG.IntControlExistencias
				If Cl_FuncionesBD.GetProductoCampoByte(PProducto, "IntKardex") = 0 Then
					ControlExistencias = 0
				End If
			End If


			'Se valida si ya se ingreso informacion con las condiciones dadas
			If Cl_FuncionesBD.GetDetalleDocumentosCampoString(PTransaccion, PDocumento, PProducto, "IntCantidad", Cl_VariablesGlobales.PedidoXBodega, PstrBodega) <> 0 And PLote = "0" And Cl_VariablesGlobales.PedidoXTalla = False And Cl_VariablesGlobales.PedidoXColor = False And Cl_VariablesGlobales.PedidoXVinculado = False Then
				'Se valida si es el mismo pedido para que reste la cantidad y descargar el restante
				If Cl_FuncionesBD.GetDetalleDocumentosCampoString(PTransaccion, PDocumento, PProducto, "IntDocRefD") = PstrDocRefD Then
					'se valida si maneja pedido por serie.
					If Cl_VariablesGlobales.PedidoXSerie = False Then
						PintCantidad = PintCantidad - Cl_FuncionesBD.GetDetalleDocumentosCampoString(PTransaccion, PDocumento, PProducto, "Sum(IntCantidad)")
					End If

				End If
			End If


			If TransaccionG.IntManFactor = 1 Then

				GintFactor1 = PintFactor
			Else
				GintFactor1 = 1
			End If

			If TransaccionG.IntNoCantidadFactor = 1 Then
				IntFactorW = 1
			Else
				IntFactorW = PintFactor
			End If
			'se valida si se controla existencia
			If ControlExistencias = 2 Then


				Strsql = "SELECT QrySaldosInvCant.StrProducto as Producto" & vbCrLf
				Strsql += ",QrySaldosInvCant.StrLote as Lote" & vbCrLf
				Strsql += ",QrySaldosInvCant.StrUbicacion as Ubicacion" & vbCrLf
				Strsql += ",QrySaldosInvCant.IntCantidadFinal as Cantidad" & vbCrLf
				Strsql += ",TblLotes.DatProduccion as Fecha_Produccion" & vbCrLf
				Strsql += ",TblLotes.DatVencimiento as Fecha_Vencimiento" & vbCrLf
				Strsql += "From QrySaldosInvCant" & vbCrLf
				Strsql += "inner join TblLotes on QrySaldosInvCant.StrProducto = TblLotes.StrProducto and QrySaldosInvCant.StrLote = TblLotes.StrLote" & vbCrLf
				Strsql += "Where QrySaldosInvCant.intempresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				Strsql += "And QrySaldosInvCant.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				Strsql += "And QrySaldosInvCant.Intperiodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
				Strsql += "And QrySaldosInvCant.StrProducto = '" & PProducto & "'" & vbCrLf
				Strsql += "And QrySaldosInvCant.intbodega = '" & PstrBodega & "'" & vbCrLf
				If PLote <> "0" Then
					Strsql += "And QrySaldosInvCant.Strlote = '" & PLote & "'" & vbCrLf
				End If
				Strsql += "And QrySaldosInvCant.StrTalla = '" & PTalla & "'" & vbCrLf
				Strsql += "And QrySaldosInvCant.StrColor = '" & PColor & "'" & vbCrLf
				Strsql += "And QrySaldosInvCant.StrUbicacion = '" & PstrUbicacion & "'" & vbCrLf
				Strsql += "And QrySaldosInvCant.IntCantidadFinal > 0" & vbCrLf
				'Segun opcion ordena los lotes para descargar el proximo a vencer o el primero que se hizo
				If Cl_FuncionesBD.GetEmpresaCampoInteger("IntFechaLote") = 1 Then
					Strsql += "order by TblLotes.DatVencimiento" & vbCrLf
				Else
					Strsql += "order by TblLotes.DatProduccion" & vbCrLf
				End If

				Cmd = New Cl_EjecutarSQL(1)
				Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
				Try
					PintSaldo = Lector.Compute("Sum(Cantidad)", "Producto = Producto")
				Catch ex As Exception
					PintSaldo = 0
				End Try
				'se valida si el saldo  es mayor a cero , para salir de la funcion ya que  no tendria saldo
				If PintSaldo >= 0 Then
					If PintCantidad > PintSaldo Then
						PintCantidad = PintSaldo
					End If
				Else
					PintCantidad = 0
					Return False
					Exit Function
				End If

			End If


			'Si se lleno el datatable es por que maneja lotes y se va empezar a descontar
			If Lector IsNot Nothing And Lector.Rows.Count > 0 Then

				Dim cantidad_lote As Double

				'Se asigna la cantidad segun el orden de los lotes
				If PintCantidad >= Lector.Rows(0)("Cantidad") Then
					cantidad_lote = Lector.Rows(0)("Cantidad")
				Else
					cantidad_lote = PintCantidad
				End If
				PintCantidad -= cantidad_lote
				PintCantidadInv = cantidad_lote

				If TransaccionG.IntNoCantidadFactor = 1 Then
					MintVrTotal = cantidad_lote * PintPrecio1
				Else

					MintVrTotal = cantidad_lote * PintPrecio1 * GintFactor1
				End If

				Cl_FuncionesDoc.CalculaValorTotalDetalle(TransaccionG.IntIvaIncluido, TransaccionG, PstrTercero1, PProducto, 0, MIntImpuesto1A, RestaValor, TransaccionG.IntFactorFactor, cantidad_lote, cantidad_lote, PintPrecio1, MintVrTotal, IntFactorW, PintFactor, PStrUnidad, TransaccionG.IntValidaCantidadFactor, TransaccionG.IntDecimalesDet)

				If PDescuentoTercero Then
					MintPorDescuento = Cl_FuncionesBD.GetTerceroCampoDouble(PstrTercero1, "IntDescuento")

					MintValDescuento = MintVrTotal * MintPorDescuento
				Else
					If PDescuentoU > 0 Then
						MintValDescuento = PDescuentoU * cantidad_lote
						If MintVrTotal = 0 Then
							MintPorDescuento = 0
						Else
							MintPorDescuento = MintValDescuento / (MintVrTotal)
						End If
					Else
						MintPorDescuento = PPorDescuento
					End If

					MintValDescuento = Math.Round(MintVrTotal * MintPorDescuento, DecimalesDetTr)

				End If

				If Cl_FuncionesBD.GetTransaccionIva(PTransaccion, PstrTercero1) = 1 Then

					If TransaccionG.IntIvaIncluido = 1 Then

						MIntIva = (MintVrTotal - MintValDescuento) * Cl_FuncionesBD.ProductoIva(PProducto, PstrTercero1)
					Else
						MIntIva = (MintVrTotal - MintValDescuento) * Cl_FuncionesBD.ProductoIva(PProducto, PstrTercero1)
					End If

				Else
					MIntIva = 0
				End If
				MIntIva = Math.Round(MIntIva, DecimalesDetTr)


				If TransaccionG.IntManImpuesto1 = 1 Then
					MIntImpuesto1A = (MintVrTotal - MintValDescuento) * Cl_FuncionesBD.ProductoImpuesto1(PProducto)
					MIntImpuesto1A = MIntImpuesto1A + (cantidad_lote * Cl_FuncionesBD.GetProductoCampoDouble(PProducto, "intimpConsumo"))
				Else
					MIntImpuesto1A = 0
				End If
				MIntImpuesto1A = Math.Round(MIntImpuesto1A, DecimalesDetTr)

				'se valida si la transaccion tiene o maneja impuesto saludable
				If TransaccionG.IntManImpuesto2 = 1 Then
					MIntImpuesto2A = (MintVrTotal - MintValDescuento) * Cl_FuncionesBD.ProductoImpuesto2(PProducto)
					'MIntImpuesto2A = MIntImpuesto1A + (PintCantidad * Cl_FuncionesBD.GetProductoCampoDouble(PProducto, "intimpConsumo")) * PintValorMoneda
				Else
					MIntImpuesto2A = 0
				End If

				MIntImpuesto2A = Math.Round(MIntImpuesto1A, DecimalesDetTr)


				MintVrTotal = Math.Round(MintVrTotal, DecimalesDetTr)

				PValorBaseImpuesto = Decimal.Round(MintVrTotal, DecimalesDetTr, MidpointRounding.AwayFromZero) - Decimal.Round(MintValDescuento, DecimalesDetTr, MidpointRounding.AwayFromZero) + 0.00D
				'Proceso para el producto que es gratis y no debe sumar a los totales
				If TransaccionG.IntGratis > 0 And PGratis Then
					MintVrTotal = Decimal.Round(0, DecimalesDetTr, MidpointRounding.AwayFromZero) + 0.00D
				End If



				PintVUSaldoF = PintPrecio1

				Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				Strsql += ",'" & PTransaccion & "'" & vbCrLf
				Strsql += "," & PDocumento & vbCrLf
				Strsql += ",'" & PProducto & "' " & vbCrLf
				Strsql += ",'" & Lector.Rows(0)("lote") & "' " & vbCrLf
				Strsql += ",'" & PTalla & "' " & vbCrLf
				Strsql += ",'" & PColor & "' " & vbCrLf
				Strsql += ",'" & PstrBodega & "' " & vbCrLf
				Strsql += ",'" & PstrSerie & "'" & vbCrLf
				Strsql += ",'" & PstrSerie1 & "'" & vbCrLf
				Strsql += ",'" & PstrSerie2 & "'" & vbCrLf
				Strsql += ",'" & PstrSerie3 & "'" & vbCrLf
				Strsql += "," & cantidad_lote & vbCrLf
				Strsql += "," & PintCantidadInv & vbCrLf
				Strsql += ",'" & PStrUnidad & "'" & vbCrLf
				Strsql += "," & GintFactor1 & vbCrLf
				Strsql += "," & PintPrecio1 & vbCrLf
				Strsql += "," & MintVrTotal & vbCrLf
				Strsql += "," & MintPorDescuento & vbCrLf
				Strsql += "," & MintValDescuento & vbCrLf
				Strsql += "," & MIntIva & vbCrLf
				Strsql += "," & MIntImpuesto1A & vbCrLf
				Strsql += "," & MIntImpuesto2A & vbCrLf
				Strsql += "," & PintValorCosto & vbCrLf
				Strsql += "," & PintPrecio1 & vbCrLf
				Strsql += ",'" & PstrDocRefD & "' " & vbCrLf
				Strsql += "," & 0 & vbCrLf
				Strsql += "," & 0 & vbCrLf
				Strsql += "," & 0 & vbCrLf
				Strsql += "," & 0 & vbCrLf
				Strsql += "," & 0 & vbCrLf
				Strsql += "," & PintVUSaldoF & vbCrLf
				If PDatFecha1 = Cl_VariablesGlobales.FechaNula Then
					Strsql += ",Null" & vbCrLf
				Else
					Strsql += ",'" & PDatFecha1 & "'" & vbCrLf
				End If
				If PDatFecha2 = Cl_VariablesGlobales.FechaNula Then
					Strsql += ",Null" & vbCrLf
				Else
					Strsql += ",'" & PDatFecha2 & "'" & vbCrLf
				End If

				'Strsql += ",'" & PDatFecha1 & "'" & vbCrLf
				'Strsql += ",'" & PDatFecha2 & "'" & vbCrLf
				Strsql += ",'" & PSucursal & "'" & vbCrLf
				Strsql += ",'" & PCCosto & "'" & vbCrLf
				Strsql += ",'" & PSubCCosto & "'" & vbCrLf
				Strsql += ",'" & PDescripcion1 & "'" & vbCrLf
				Strsql += ",'" & PstrTercero1 & "'" & vbCrLf
				Strsql += ",'" & PStrDependencia & "'" & vbCrLf
				Strsql += ",'" & PVendedor & "'" & vbCrLf
				Strsql += "," & PTipo & vbCrLf
				Strsql += ",'" & PGratis & "'" & vbCrLf
				Strsql += ",'" & PValorBaseImpuesto & "'" & vbCrLf
				Strsql += ",'" & Lector.Rows(0)("Ubicacion") & "' " & vbCrLf
				Strsql += "," & 0 & vbCrLf

				Dim respuesta As Boolean
				respuesta = Cl_FuncionesBD.TblDetalleDocumentosInsertar(Strsql, PMensaje, PmensajeRet, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)

				'Se valida si con lo que se ingreso ya termina segun lo pedido
				If PintCantidad <> 0 And respuesta = True Then
					Return True
				Else
					Return False
				End If
			Else

				If TransaccionG.IntNoCantidadFactor = 1 Then
					MintVrTotal = PintCantidad * PintPrecio1
				Else

					MintVrTotal = PintCantidad * PintPrecio1 * GintFactor1
				End If

				Cl_FuncionesDoc.CalculaValorTotalDetalle(TransaccionG.IntIvaIncluido, TransaccionG, PstrTercero1, PProducto, 0, MIntImpuesto1A, RestaValor, TransaccionG.IntFactorFactor, PintCantidadInv, PintCantidad, PintPrecio1, MintVrTotal, IntFactorW, PintFactor, PStrUnidad, TransaccionG.IntValidaCantidadFactor, TransaccionG.IntDecimalesDet)

				If PDescuentoTercero Then
					MintPorDescuento = Cl_FuncionesBD.GetTerceroCampoDouble(PstrTercero1, "IntDescuento")

					MintValDescuento = MintVrTotal * MintPorDescuento
				Else
					If PDescuentoU > 0 Then
						MintValDescuento = PDescuentoU * PintCantidad
						If MintVrTotal = 0 Then
							MintPorDescuento = 0
						Else
							MintPorDescuento = MintValDescuento / (MintVrTotal)
						End If
					Else
						MintPorDescuento = PPorDescuento
					End If

					'MintValDescuento1 = (PintCantidad * PintPrecio1 * GintFactor) * MintPorDescuento
					MintValDescuento = Math.Round(MintVrTotal * MintPorDescuento, DecimalesDetTr)


				End If



				If Cl_FuncionesBD.GetTransaccionIva(PTransaccion, PstrTercero1) = 1 Then

					If TransaccionG.IntIvaIncluido = 1 Then

						MIntIva = (MintVrTotal - MintValDescuento) * Cl_FuncionesBD.ProductoIva(PProducto, PstrTercero1)
					Else
						MIntIva = (MintVrTotal - MintValDescuento) * Cl_FuncionesBD.ProductoIva(PProducto, PstrTercero1)
					End If

				Else
					MIntIva = 0
				End If
				MIntIva = Math.Round(MIntIva, DecimalesDetTr)


				If TransaccionG.IntManImpuesto1 = 1 Then
					MIntImpuesto1A = (MintVrTotal - MintValDescuento) * Cl_FuncionesBD.ProductoImpuesto1(PProducto)
					MIntImpuesto1A = MIntImpuesto1A + (PintCantidad * Cl_FuncionesBD.GetProductoCampoDouble(PProducto, "intimpConsumo"))
				Else
					MIntImpuesto1A = 0
				End If
				MIntImpuesto1A = Math.Round(MIntImpuesto1A, DecimalesDetTr)

				'se valida si la transaccion tiene o maneja impuesto saludable
				If TransaccionG.IntManImpuesto2 = 1 Then
					MIntImpuesto2A = (MintVrTotal - MintValDescuento) * Cl_FuncionesBD.ProductoImpuesto2(PProducto)
					'MIntImpuesto2A = MIntImpuesto1A + (PintCantidad * Cl_FuncionesBD.GetProductoCampoDouble(PProducto, "intimpConsumo")) * PintValorMoneda
				Else
					MIntImpuesto2A = 0
				End If

				MIntImpuesto2A = Math.Round(MIntImpuesto2A, DecimalesDetTr)

				'mstrUnidad1 = Cl_FuncionesBD.GetProductoCampoString(PProducto, "strUnidad")
				'MintVrTotal = Round((PintCantidad * PintPrecio * GintFactor), GintDecimalesAdm)


				MintVrTotal = Math.Round(MintVrTotal, DecimalesDetTr)

				PValorBaseImpuesto = Decimal.Round(MintVrTotal, DecimalesDetTr, MidpointRounding.AwayFromZero) - Decimal.Round(MintValDescuento, DecimalesDetTr, MidpointRounding.AwayFromZero) + 0.00D
				'Proceso para el producto que es gratis y no debe sumar a los totales
				If TransaccionG.IntGratis > 0 And PGratis Then
					MintVrTotal = Decimal.Round(0, DecimalesDetTr, MidpointRounding.AwayFromZero) + 0.00D
				End If

				PintVUSaldoF = PintPrecio1


				Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				Strsql += ",'" & PTransaccion & "'" & vbCrLf
				Strsql += "," & PDocumento & vbCrLf
				Strsql += ",'" & PProducto & "' " & vbCrLf
				Strsql += ",'" & PLote & "' " & vbCrLf
				Strsql += ",'" & PTalla & "' " & vbCrLf
				Strsql += ",'" & PColor & "' " & vbCrLf
				Strsql += ",'" & PstrBodega & "' " & vbCrLf
				Strsql += ",'" & PstrSerie & "'" & vbCrLf
				Strsql += ",'" & PstrSerie1 & "'" & vbCrLf
				Strsql += ",'" & PstrSerie2 & "'" & vbCrLf
				Strsql += ",'" & PstrSerie3 & "'" & vbCrLf
				Strsql += "," & PintCantidad & vbCrLf
				Strsql += "," & PintCantidadInv & vbCrLf
				Strsql += ",'" & PStrUnidad & "'" & vbCrLf
				Strsql += "," & GintFactor1 & vbCrLf
				Strsql += "," & PintPrecio1 & vbCrLf
				Strsql += "," & MintVrTotal & vbCrLf
				Strsql += "," & MintPorDescuento & vbCrLf
				Strsql += "," & MintValDescuento & vbCrLf
				Strsql += "," & MIntIva & vbCrLf
				Strsql += "," & MIntImpuesto1A & vbCrLf
				Strsql += "," & MIntImpuesto2A & vbCrLf
				Strsql += "," & PintValorCosto & vbCrLf
				Strsql += "," & PintPrecio1 & vbCrLf
				Strsql += ",'" & PstrDocRefD & "' " & vbCrLf
				Strsql += "," & 0 & vbCrLf
				Strsql += "," & 0 & vbCrLf
				Strsql += "," & 0 & vbCrLf
				Strsql += "," & 0 & vbCrLf
				Strsql += "," & 0 & vbCrLf
				Strsql += "," & PintVUSaldoF & vbCrLf
				If PDatFecha1 = Cl_VariablesGlobales.FechaNula Then
					Strsql += ",Null" & vbCrLf
				Else
					Strsql += ",'" & PDatFecha1 & "'" & vbCrLf
				End If
				If PDatFecha2 = Cl_VariablesGlobales.FechaNula Then
					Strsql += ",Null" & vbCrLf
				Else
					Strsql += ",'" & PDatFecha2 & "'" & vbCrLf
				End If

				Strsql += ",'" & PSucursal & "'" & vbCrLf
				Strsql += ",'" & PCCosto & "'" & vbCrLf
				Strsql += ",'" & PSubCCosto & "'" & vbCrLf
				Strsql += ",'" & PDescripcion1 & "'" & vbCrLf
				Strsql += ",'" & PstrTercero1 & "'" & vbCrLf
				Strsql += ",'" & PStrDependencia & "'" & vbCrLf
				Strsql += ",'" & PVendedor & "'" & vbCrLf
				Strsql += "," & PTipo & vbCrLf
				Strsql += ",'" & PGratis & "'" & vbCrLf
				Strsql += "," & PValorBaseImpuesto & vbCrLf
				Strsql += ",'" & PstrUbicacion & "'" & vbCrLf
				Strsql += "," & 0 & vbCrLf

				Cl_FuncionesBD.TblDetalleDocumentosInsertar(Strsql, PMensaje, PmensajeRet, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)
				Return False

			End If




		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Return False
		End Try


	End Function

	''' <summary>
	''' actualiza la ubicacion en el detalle del documento
	''' </summary>
	''' <param name="PTransaccion">codigo de la transaccion</param>
	''' <param name="PDocumento">numero de documento</param>
	Public Sub ActualizaUbicacionProducto(ByVal PTransaccion As String, ByVal PDocumento As Long)
		Dim Strsql As String = ""
		Try
			Strsql = "Update TblDetalleDocumentos" & vbCrLf
			Strsql += "Set TbldetalleDocumentos.StrUbicacion = M.StrUbicacion " & vbCrLf
			Strsql += "From TbldetalleDocumentos Det  " & vbCrLf
			Strsql += " INNER JOIN TblProductos P On P.StrIdProducto = Det.StrProducto " & vbCrLf
			Strsql += "INNER JOIN TblMaximoMinimo M On M.StrProducto = det.StrProducto And M.IntBodega = Det.IntBodega " & vbCrLf
			Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And IntTransaccion = '" & PTransaccion & "'" & vbCrLf
			Strsql += "And IntDocumento = " & PDocumento & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)


		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try

	End Sub

End Class
