Imports FworkHgi
Imports DevExpress.XtraReports.UI
Imports System.IO
Imports System.Threading
Imports System.Drawing
Imports HGInetFormularios.FrmProductos

Public Class Ctrl_Productos
	Private Forma As FrmProductos
	Dim StrSQL As String = String.Empty

	Public Sub New(ByVal form As FrmProductos)
		Forma = form
	End Sub

	''' <summary>
	''' Método general para cargar campos
	''' </summary>
	''' <remarks></remarks>
	Public Function EnlazarDatos() As String
		Try
			StrSQL += "SELECT" & vbCrLf
			'
			'Principal
			StrSQL += "StrIdProducto as Codigo" & vbCrLf
			StrSQL += ",StrDescripcion as Descripcion" & vbCrLf
			StrSQL += ",Strauxiliar as CodigoBarras" & vbCrLf
			StrSQL += ",StrCodAlterno as CodAlterno" & vbCrLf
			StrSQL += ",StrProductoPpal as ProductoPpal" & vbCrLf
			StrSQL += ",StrOrden as Orden" & vbCrLf

			'
			'General
			'
			StrSQL += ",StrLinea as Linea" & vbCrLf
			StrSQL += ",StrGrupo as Grupo" & vbCrLf
			StrSQL += ",StrUnidad as UnidadInv" & vbCrLf
			StrSQL += ",StrUndCompra as UnidadCompra" & vbCrLf
			StrSQL += ",IntIva as TarifaIva" & vbCrLf
			StrSQL += ",IntImpuesto1 as Impuesto1" & vbCrLf
			StrSQL += ",IntImpuesto2 as Impuesto2" & vbCrLf
			StrSQL += ",IntRetencion as Retencion" & vbCrLf
			StrSQL += ",StrClase as Clase" & vbCrLf
			StrSQL += ",StrTipo as Tipo" & vbCrLf
			StrSQL += ",IntPorcentaje as Margen" & vbCrLf
			StrSQL += ",IntDescuento as Descuento" & vbCrLf
			StrSQL += ",IntDescuentoMax as DescuentoMax" & vbCrLf
			StrSQL += ",IntKardex as Kardex" & vbCrLf
			StrSQL += ",IntMovil as Movil" & vbCrLf
			StrSQL += ",IntListaChequeo as ListaChequeo" & vbCrLf
			StrSQL += ",IntManLote as ManLote" & vbCrLf
			StrSQL += ",IntMarcado as Marcado" & vbCrLf
			StrSQL += ",IntAIU as AIU" & vbCrLf
			StrSQL += ",IntPuntos as AcumulaPuntos" & vbCrLf
			StrSQL += ",IntIca as RteIca" & vbCrLf
			StrSQL += ",IntActualizaDescripcion as ActualizaDescripcion" & vbCrLf
			StrSQL += ",IntIvaMonofasico as IvaMonofasico" & vbCrLf
			StrSQL += ",IntActualizaPrecio as ActualizaPrecio" & vbCrLf
			StrSQL += ",IntVigente as Vigente" & vbCrLf
			StrSQL += ",IntImpPlastico as ImpPlastico" & vbCrLf
			StrSQL += ",IntProductoExcluido as ProdExcluido" & vbCrLf
			StrSQL += ",IntPrecio1 as Precio1" & vbCrLf
			StrSQL += ",IntPrecio2 as Precio2" & vbCrLf
			StrSQL += ",IntPrecio3 as Precio3" & vbCrLf
			StrSQL += ",IntPrecio4 as Precio4" & vbCrLf
			StrSQL += ",IntPrecio5 as Precio5" & vbCrLf
			StrSQL += ",IntPrecio6 as Precio6" & vbCrLf
			StrSQL += ",IntPrecio7 as Precio7" & vbCrLf
			StrSQL += ",IntPrecio8 as Precio8" & vbCrLf
			StrSQL += ",IntPorDesc1 as PorDesc1" & vbCrLf
			StrSQL += ",IntPorDesc2 as PorDesc2" & vbCrLf
			StrSQL += ",IntPorDesc3 as PorDesc3" & vbCrLf
			StrSQL += ",IntPorDesc4 as PorDesc4" & vbCrLf
			StrSQL += ",IntPorDesc5 as PorDesc5" & vbCrLf
			StrSQL += ",IntPorDesc6 as PorDesc6" & vbCrLf
			StrSQL += ",IntPorDesc7 as PorDesc7" & vbCrLf
			StrSQL += ",IntPorDesc8 as PorDesc8" & vbCrLf
			StrSQL += ",IntPrecioCompra as PrecioCompra" & vbCrLf
			StrSQL += ",IntImpConsumo as ImpConsumo" & vbCrLf
			StrSQL += ",IntCapturaCantidad as CapturaCantidad" & vbCrLf
			StrSQL += ",IntIncentivo as Incentivo" & vbCrLf
			'--------------------
			' Presentación
			'--------------------
			'StrSQL += ",IntDescPromocion as DescPromocion" & vbCrLf
			'StrSQL += ",DatFechaIPromocion as Desde" & vbCrLf
			'StrSQL += ",DatFechaFPromocion as Hasta" & vbCrLf
			StrSQL += ",IntPeso as Peso" & vbCrLf
			StrSQL += ",IntAncho as Ancho" & vbCrLf
			StrSQL += ",IntAlto as Alto" & vbCrLf
			StrSQL += ",IntLargo as Largo" & vbCrLf
			StrSQL += ",IntEmbalajeIndividual as EmbalajeIndividual" & vbCrLf
			StrSQL += ", StrMoneda As Moneda" & vbCrLf
			StrSQL += ", StrProveedor As Proveedor" & vbCrLf
			'StrSQL += ", IntCompuesto As CodigoCompuesto" & vbCrLf
			StrSQL += ", IntControl As Control" & vbCrLf
			'SQL += ", IntUltimoCosto As UltimoCosto" & vbCrLf
			'parametros
			StrSQL += ", StrParam1 As Dato1" & vbCrLf
			StrSQL += ", StrParam2 As Dato2" & vbCrLf
			StrSQL += ", StrParam3 As Dato3" & vbCrLf
			StrSQL += ", StrParam4 As Dato4" & vbCrLf
			StrSQL += ", StrParam5 As Dato5" & vbCrLf
			StrSQL += ", StrParam6 As Dato6" & vbCrLf
			StrSQL += ", StrParam7 As Dato7" & vbCrLf
			StrSQL += ", StrParam8 As Dato8" & vbCrLf
			StrSQL += ", StrParam9 As Dato9" & vbCrLf
			StrSQL += ", StrPParametro1 As Parametro1" & vbCrLf
			StrSQL += ", StrPParametro2 As Parametro2" & vbCrLf
			StrSQL += ", StrPParametro3 As Parametro3" & vbCrLf
			StrSQL += ", StrPParametro4 As Parametro4" & vbCrLf
			StrSQL += ", StrPParametro5 As Parametro5" & vbCrLf
			StrSQL += ", StrPParametro6 As Parametro6" & vbCrLf
			StrSQL += ", StrConceptoPago As ConceptoPago" & vbCrLf


			' SQL += ", IntCoeficiente As Coeficiente" & vbCrLf

			'--------------------
			' E-Commerce
			'--------------------
			StrSQL += ", StrDescripcionCorta As DescCorta" & vbCrLf
			StrSQL += ", DatFechaIProdHab As DesdeProdHab" & vbCrLf
			StrSQL += ", DatFechaFProdHab As HastaProdHab" & vbCrLf
			StrSQL += ", DatFechaIProdNuevo As DesdeProdNuevo" & vbCrLf
			StrSQL += ", DatFechaFProdNuevo As HastaProdNuevo" & vbCrLf
			StrSQL += ", IntHabilitar As HabilitarMensaje" & vbCrLf
			StrSQL += ", IntHabilitarProd As HabilitarProducto" & vbCrLf
			StrSQL += ", IntBajoPedido As BajoPedido" & vbCrLf
			StrSQL += ", IntMostrarPedido As MostrarPedido" & vbCrLf
			StrSQL += ", IntVisibilidad As Visibilidad" & vbCrLf
			StrSQL += ", IntMaximos As Maximos" & vbCrLf
			StrSQL += ", IntMinimos As Minimos" & vbCrLf
			StrSQL += ", DatFechaAct As FechaAct" & vbCrLf
			StrSQL += ", StrDescripcionUrlEcomerce as DescripcionUrlEcomerce" & vbCrLf
			StrSQL += ", IntPorcentajeProduccion AS PorcentajeProduccion " & vbCrLf
			StrSQL += "FROM TblProductos" & vbCrLf

			'Validar si hay permisos por perfil o usuario por Lineas.
			Dim PLineas As String = "NO"
			If Cl_VariablesGlobales.IdEdicion = 3 Then
				PLineas = Cl_Versiones.PermisosExtras(5, 0, 0)
			End If
			If PLineas <> "NO" Then
				StrSQL += "Where StrLinea IN(" & PLineas & ")" & vbCrLf
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Forma.Close()
		End Try
		Return StrSQL
	End Function

	Public Sub GetPresentacion()
		Try
			With Forma.DgrPresentacion
				If Forma.HgiText1.Text <> "" Then
					StrSQL = "SELECT" & vbCrLf
					StrSQL += "StrProducto as Producto" & vbCrLf
					StrSQL += ",StrUnidad as Unidad" & vbCrLf
					StrSQL += ",IntCantidad as Cantidad" & vbCrLf
					StrSQL += ",IntPrecio1 as Precio1" & vbCrLf
					StrSQL += ",IntPrecio2 as Precio2" & vbCrLf
					StrSQL += ",IntPrecio3 as Precio3" & vbCrLf
					StrSQL += ",IntPrecio4 as Precio4" & vbCrLf
					StrSQL += ",IntPrecio5 as Precio5" & vbCrLf
					StrSQL += ",IntPrecio6 as Precio6" & vbCrLf
					StrSQL += ",IntPrecio7 as Precio7" & vbCrLf
					StrSQL += ",IntPrecio8 as Precio8" & vbCrLf

					StrSQL += "From TblPresentacion" & vbCrLf
					StrSQL += "WHERE StrProducto ='" & Forma.HgiText1.Text & "'"
					.DataSource = Nothing
					.DataSource = Forma.CmdPresentacion.SelectSqlDataSet(StrSQL, "TB1").Tables("TB1")
					Forma.CmdPresentacion.ds.Tables(0).Columns("Producto").DefaultValue = Forma.HgiText1.Text
					.GridView1.Columns("Producto").Visible = False
					.GridView1.Columns("Unidad").Tag = "TblUnidades"
					Forma.DgrPresentacion.Formatogrid(False)
					Forma.DgrPresentacion.AltoAnchoGrid(800, 800, 4)
				End If
			End With
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Forma.Close()
		End Try
	End Sub
	Public Sub GetMaxMin()
		Try
			With Forma.DgrMAxMin
				If Forma.HgiText1.Text <> "" Then
					StrSQL = "SELECT" & vbCrLf
					StrSQL += "StrProducto as Producto" & vbCrLf
					StrSQL += ",IntBodega as Bodega" & vbCrLf
					StrSQL += ",StrUbicacion as Ubicacion" & vbCrLf
					StrSQL += ",IntMaximo as Máximo" & vbCrLf
					StrSQL += ",IntMinimo as Mínimo" & vbCrLf
					StrSQL += "From TblMaximoMinimo" & vbCrLf
					StrSQL += "WHERE StrProducto ='" & Forma.HgiText1.Text & "'"
					.DataSource = Nothing
					.DataSource = Forma.CmdMaxMin.SelectSqlDataSet(StrSQL, "TB1").Tables("TB1")
					Forma.CmdMaxMin.ds.Tables("TB1").Columns("Producto").DefaultValue = Forma.HgiText1.Text
					If Cl_VariablesGlobales.IdEdicion = 2 Then
						.GridView1.Columns("Ubicacion").Visible = False
					End If

					.GridView1.Columns("Producto").Visible = False
					.GridView1.Columns("Bodega").Tag = "TblBodegas"
					.GridView1.Columns("Ubicacion").Tag = "TblUbicaciones"
					Forma.DgrMAxMin.Formatogrid(False)
					Forma.DgrMAxMin.AltoAnchoGrid(800, 800, 4)
				End If
			End With
			Forma.DgrMAxMin.PonerFormatoColumna("Máximo", Cl_VariablesGlobales.RepFormatoCalculadoraC)
			Forma.DgrMAxMin.PonerFormatoColumna("Mínimo", Cl_VariablesGlobales.RepFormatoCalculadoraC)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Forma.Close()
		End Try
	End Sub
	Public Sub GetLotes()
		Try
			With Forma.DgrLotes
				If Forma.HgiText1.Text <> "" Then
					StrSQL = "SELECT" & vbCrLf
					StrSQL += "StrProducto as Producto" & vbCrLf
					StrSQL += ",StrLote as Lote" & vbCrLf
					StrSQL += ",StrTalla as Talla" & vbCrLf
					StrSQL += ",StrColor as Color" & vbCrLf
					StrSQL += ",IntPrecio as Precio" & vbCrLf
					StrSQL += ",IntEstado as Estado" & vbCrLf
					StrSQL += ",IntOrden as Orden" & vbCrLf
					StrSQL += ",DatProduccion as Produccion" & vbCrLf
					StrSQL += ",IntDescuentoMax as DescMaximo" & vbCrLf
					StrSQL += ",StrEAN as EAN" & vbCrLf
					StrSQL += ",StrSKU as SKU" & vbCrLf
					StrSQL += ",DatVencimiento as Vence" & vbCrLf
					StrSQL += ",StrUbicacion as Ubicacion" & vbCrLf
					StrSQL += ",StrUltUbicacion as UltUbicacion" & vbCrLf
					StrSQL += ",IntPeso as Peso" & vbCrLf
					StrSQL += ",IntFactor as Factor" & vbCrLf
					StrSQL += ",StrUsuarioUbico as Usuario" & vbCrLf
					StrSQL += ",IntDias as Dias" & vbCrLf
					StrSQL += ",IntCotizacion as Cotizacion" & vbCrLf
					StrSQL += ",IntProceso as Proceso" & vbCrLf
					StrSQL += "From TblLotes" & vbCrLf
					StrSQL += "WHERE StrProducto ='" & Forma.HgiText1.Text & "'"
					.DataSource = Nothing
					.DataSource = Forma.CmdLotes.SelectSqlDataSet(StrSQL, "TB1").Tables("TB1")
					Forma.CmdLotes.ds.Tables("TB1").Columns("Producto").DefaultValue = Forma.HgiText1.Text
					Forma.CmdLotes.ds.Tables("TB1").Columns("Lote").DefaultValue = "0"
					Forma.CmdLotes.ds.Tables("TB1").Columns("Talla").DefaultValue = "0"
					Forma.CmdLotes.ds.Tables("TB1").Columns("Color").DefaultValue = "0"
					Forma.CmdLotes.ds.Tables("TB1").Columns("Precio").DefaultValue = "0"
					Forma.CmdLotes.ds.Tables("TB1").Columns("Orden").DefaultValue = "0"
					Forma.CmdLotes.ds.Tables("TB1").Columns("Estado").DefaultValue = "1"
					Forma.CmdLotes.ds.Tables("TB1").Columns("DescMaximo").DefaultValue = "0"
					Forma.CmdLotes.ds.Tables("TB1").Columns("Dias").DefaultValue = "0"
					Forma.CmdLotes.ds.Tables("TB1").Columns("Cotizacion").DefaultValue = "0"
					Forma.CmdLotes.ds.Tables("TB1").Columns("Proceso").DefaultValue = "0"
					Forma.CmdLotes.ds.Tables("TB1").Columns("Vence").DefaultValue = DateTime.Now
					Forma.CmdLotes.ds.Tables("TB1").Columns("Produccion").DefaultValue = DateTime.Now
					.GridView1.Columns("Producto").Visible = False
					.GridView1.Columns("Vence").Visible = CBool(Cl_FuncionesBD.GetEmpresaCampoByte("IntFechaLote"))
					.GridView1.Columns("Ubicacion").Visible = Cl_VariablesGlobales.BolUbicacion
					.GridView1.Columns("UltUbicacion").Visible = Cl_VariablesGlobales.BolLoteUltUbicacion
					.GridView1.Columns("UltUbicacion").OptionsColumn.AllowFocus = False
					.GridView1.Columns("Ubicacion").Tag = "TblUbicaciones"
					.GridView1.Columns("Talla").Visible = Cl_VariablesGlobales.SaldoXTalla
					.GridView1.Columns("Talla").Tag = "TblTallas"
					.GridView1.Columns("Color").Visible = Cl_VariablesGlobales.SaldoXColor
					.GridView1.Columns("Color").Tag = "TblColores"
					.GridView1.Columns("Factor").Visible = Cl_VariablesGlobales.BolFactor
					.GridView1.Columns("Peso").Visible = Cl_VariablesGlobales.BolLotePeso
					.GridView1.Columns("Lote").Visible = Cl_VariablesGlobales.SaldoXLote
					.GridView1.Columns("Usuario").Visible = Cl_VariablesGlobales.BolLoteUsuario
					.GridView1.Columns("Usuario").OptionsColumn.AllowFocus = False
					.GridView1.Columns("Dias").Visible = Cl_VariablesGlobales.BolDiasLote
					.GridView1.Columns("Cotizacion").Visible = Cl_VariablesGlobales.BolDiasLote
					.GridView1.Columns("Proceso").Visible = Cl_VariablesGlobales.BolDiasLote
					Forma.DgrLotes.Formatogrid(False)
					Forma.DgrLotes.AltoAnchoGrid(800, 800, 6)
					Forma.DgrLotes.PonerFormatoColumna("Factor", Cl_VariablesGlobales.RepFormatoCalculadoraC)
					Forma.DgrLotes.PonerFormatoColumna("DescMaximo", Cl_VariablesGlobales.RepFormatoPorcentaje2)
					Forma.DgrLotes.PonerFormatoColumna("Peso", Cl_VariablesGlobales.RepFormatoCantidad)
					Forma.DgrLotes.PonerFormatoColumna("Precio", Cl_VariablesGlobales.RePFormatoValorDet)
				End If
			End With
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Forma.Close()
		End Try

	End Sub
	Public Sub GetSaldos()

		Try
			With Forma.DgrSaldos
				If Forma.HgiText1.Text <> "" Then

					'[754947] Se agrega para consultar los saldos desde el maestro de productos.
					StrSQL = Cl_FuncionesBD.GetSaldosProductosMaestro(Forma.HgiText1.Text)

					.DataSource = Nothing

					'753829 - si genera error que lo llene como antes lo hacia.
					Try
						.DataSource = Forma.CmdSaldos.SelectSqlDataSet(StrSQL, "TB1").Tables("TB1").Select("Producto ='" & Forma.HgiText1.Text & "'").CopyToDataTable
					Catch ex As Exception
						StrSQL = Cl_FuncionesBD.GetSaldosProductos(Forma.HgiText1.Text, False)
						.DataSource = Forma.CmdSaldos.SelectSqlDataSet(StrSQL, "TB1").Tables("TB1")
					End Try

					Forma.CmdSaldos.ds.Tables(0).Columns("Producto").DefaultValue = Forma.HgiText1.Text
					.GridView1.Columns("Producto").Visible = False
					.GridView1.Columns("Bodega").Tag = "TblBodegas"
					'.GridView1.Columns("Saldo").DisplayFormat
					.GridView1.Columns("Costo").Visible = Forma.TxtCosto.P_Muestra
					.GridView1.OptionsMenu.EnableColumnMenu = Forma.TxtCosto.P_Muestra
					Forma.DgrSaldos.Formatogrid(False)
					Forma.DgrSaldos.PonerFormatoColumna("Saldo", Cl_VariablesGlobales.RepFormatoCantidad)
					Forma.DgrSaldos.PonerFormatoColumna("Costo", Cl_VariablesGlobales.RePFormatoValorTot)

				End If
			End With
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Forma.Close()
		End Try

	End Sub
	Public Sub GetEntradas()
		Try
			With Forma.DgrEntradas
				If Forma.HgiText1.Text <> "" Then
					Dim Ptransacciones As String
					Ptransacciones = Cl_Versiones.PermisosExtras(1, 0, 0)
					StrSQL = "SELECT TblDetalleDocumentos.IntTransaccion as Tr" & vbCrLf
					StrSQL += ", TblTransacciones.StrDescripcion as Descripcion" & vbCrLf
					StrSQL += ", TblDetalleDocumentos.IntDocumento as Doc" & vbCrLf
					StrSQL += ", TblDocumentos.DatFecha as Fecha" & vbCrLf
					StrSQL += ", TblTerceros.StrIdTercero as Tercero" & vbCrLf
					StrSQL += ", TblTerceros.StrNombre as Nombre" & vbCrLf
					StrSQL += ", TblDetalleDocumentos.IntCantidadDoc as Cantidad" & vbCrLf
					StrSQL += ", TblDetalleDocumentos.IntVAlorUnitario as Valor" & vbCrLf
					StrSQL += ", TblDetalleDocumentos.IntValorCosto / TblDetalleDocumentos.IntCantidadDoc as Costo" & vbCrLf
					StrSQL += ", TblDetalleDocumentos.strserie as Serie" & vbCrLf
					StrSQL += ", TblDetalleDocumentos.strLote as Lote" & vbCrLf
					StrSQL += ",TblDetalleDocumentos.StrProducto as Producto" & vbCrLf
					StrSQL += "FROM TblDetalleDocumentos " & vbCrLf
					StrSQL += "INNER JOIN TblDocumentos  ON TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento AND TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion AND TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa" & vbCrLf
					StrSQL += "INNER JOIN TblTerceros  ON  TblTerceros.StrIdTercero = TblDocumentos.StrTercero" & vbCrLf
					StrSQL += "INNER JOIN TblTransacciones ON TblTransacciones.IntEmpresa = TblDocumentos.IntEmpresa AND TblTransacciones.IntIdTransaccion = TblDocumentos.IntTransaccion " & vbCrLf
					StrSQL += "Where TblDetalleDocumentos.StrProducto = '" & Forma.HgiText1.Text & "'" & vbCrLf
					StrSQL += "And TblTransacciones.IntVisible = 1  " & vbCrLf
					StrSQL += "And TblTransacciones.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					StrSQL += "And TblTransacciones.IntTipoTransaccion = 1  " & vbCrLf
					If Ptransacciones <> "NO" Then
						StrSQL += "And IntIdTransaccion IN(" & Ptransacciones & ")" & vbCrLf
					End If
					StrSQL += "And TblDetalleDocumentos.IntCantidadDoc <> 0 " & vbCrLf
					StrSQL += "ORDER BY TblDocumentos.DatFecha desc, TblDocumentos.DatFechaGra desc" & vbCrLf


					.DataSource = Nothing
					.DataSource = Forma.CmdEntradas.SelectSqlDataSet(StrSQL, "TB1").Tables("TB1")
					'CmdEntradas.ds.Tables(0).Columns("Producto").DefaultValue = HgiText1.Text
					.GridView1.Columns("Producto").Visible = False
					.GridView1.Columns("Valor").Visible = Forma.TxtCosto.P_Muestra
					'.GridView1.Columns("Valor").DisplayFormat.FormatString = TxtCosto.Properties.PasswordChar
					.GridView1.Columns("Costo").Visible = Forma.TxtCosto.P_Muestra
					.GridView1.OptionsMenu.EnableColumnMenu = Forma.TxtCosto.P_Muestra

					Forma.DgrEntradas.Formatogrid(False)
					.PonerFormatoColumna("Cantidad", Cl_VariablesGlobales.RepFormatoCalculadoraC)
					.PonerFormatoColumna("Valor", Cl_VariablesGlobales.RepFormatoCalculadoraV)
					.PonerFormatoColumna("Costo", Cl_VariablesGlobales.RepFormatoCalculadoraV)
					Forma.DgrEntradas.AltoAnchoGrid(800, 800, 4)

					Forma.TxtValorUltimaEntrada.Text = Forma.DgrEntradas.GridView1.GetRowCellValue(0, "Valor")


				End If


			End With



		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Forma.Close()
		End Try

	End Sub
	Public Sub GetSalidas()
		Try
			With Forma.DgrSalidas
				If Forma.HgiText1.Text <> "" Then

					Dim Ptransacciones As String
					Ptransacciones = Cl_Versiones.PermisosExtras(1, 0, 0)

					StrSQL = "SELECT TblDetalleDocumentos.IntTransaccion as Tr" & vbCrLf
					StrSQL += ", TblTransacciones.StrDescripcion as Descripcion" & vbCrLf
					StrSQL += ",TblDetalleDocumentos.IntDocumento as Doc" & vbCrLf
					StrSQL += ",TblDocumentos.DatFecha as Fecha" & vbCrLf
					StrSQL += ",TblTerceros.StrIdTercero as Tercero" & vbCrLf
					StrSQL += ",TblTerceros.StrNombre as Nombre" & vbCrLf
					StrSQL += ",TblDetalleDocumentos.IntCantidadDoc as Cantidad" & vbCrLf
					StrSQL += ",TblDetalleDocumentos.IntValorUnitario as Valor" & vbCrLf
					StrSQL += ",TblDetalleDocumentos.IntValorCosto / TblDetalleDocumentos.IntCantidadDoc as Costo" & vbCrLf
					'StrSQL += ",cast(TblDetalleDocumentos.IntValorCosto / TblDetalleDocumentos.IntCantidadDoc as numeric(17,5)) as Costo"
					StrSQL += ",TblDetalleDocumentos.strserie as Serie" & vbCrLf
					StrSQL += ", TblDetalleDocumentos.strLote as Lote" & vbCrLf
					StrSQL += ",TblDetalleDocumentos.StrProducto as Producto" & vbCrLf
					StrSQL += "FROM TblDetalleDocumentos " & vbCrLf
					StrSQL += "INNER JOIN TblDocumentos  ON TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento AND TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion AND TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa" & vbCrLf
					StrSQL += "INNER JOIN TblTerceros  ON  TblTerceros.StrIdTercero = TblDocumentos.StrTercero" & vbCrLf
					StrSQL += "INNER JOIN TblTransacciones ON TblTransacciones.IntEmpresa = TblDocumentos.IntEmpresa AND TblTransacciones.IntIdTransaccion = TblDocumentos.IntTransaccion " & vbCrLf
					StrSQL += "Where TblDetalleDocumentos.StrProducto = '" & Forma.HgiText1.Text & "'" & vbCrLf
					StrSQL += "And TblTransacciones.IntVisible = 1  " & vbCrLf
					StrSQL += "And TblTransacciones.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					StrSQL += "And TblTransacciones.IntTipoTransaccion in(4,20)  " & vbCrLf
					StrSQL += "And TblDetalleDocumentos.IntCantidadDoc <> 0 " & vbCrLf

					If Ptransacciones <> "NO" Then
						StrSQL += "And IntIdTransaccion IN(" & Ptransacciones & ")" & vbCrLf
					End If

					If Forma.IntDocConsultaXUsuario = 1 Then
						StrSQL += "And TblDocumentos.StrDVendedor = '" & Forma.StrVendedor & "'" & vbCrLf
					End If
					'SQL += "and TblDetalleDocumentos.IntValorCosto <> 0 " & vbCrLf
					StrSQL += "ORDER BY TblDocumentos.DatFecha DESC" & vbCrLf


					.DataSource = Nothing
					.DataSource = Forma.CmdSalidas.SelectSqlDataSet(StrSQL, "TB1").Tables("TB1")
					'CmdEntradas.ds.Tables(0).Columns("Producto").DefaultValue = HgiText1.Text

					.GridView1.Columns("Producto").Visible = False
					.GridView1.Columns("Costo").Visible = Forma.TxtCosto.P_Muestra


					Forma.DgrSalidas.Formatogrid(False)
					.PonerFormatoColumna("Cantidad", Cl_VariablesGlobales.RepFormatoCalculadoraC)
					.PonerFormatoColumna("Valor", Cl_VariablesGlobales.RepFormatoCalculadoraV)
					.PonerFormatoColumna("Costo", Cl_VariablesGlobales.RepFormatoCalculadoraV)
					Forma.DgrSalidas.AltoAnchoGrid(800, 800, 4)
					.GridView1.OptionsMenu.EnableColumnMenu = Forma.TxtCosto.P_Muestra

				End If

			End With

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Forma.Close()
		End Try

	End Sub
	''' <summary>
	''' Carga las equivalencias o productos para E-Commerce
	''' </summary>
	''' <param name="Proceso">Proceso de ejecución</param>
	''' <remarks></remarks>
	Public Sub GetEquivalentes(ByRef Proceso As Integer)
		Try
			StrSQL = ""
			If Forma.HgiText1.Text <> "" Then
				If Not Forma.TxtControl.Text <> "" Then
					Forma.TxtControl.Text = "0"
				End If
				StrSQL = "SELECT" & vbCrLf
				StrSQL += "StrProducto as Producto," & vbCrLf
				StrSQL += "StrEquivalente as Equivalente" & vbCrLf
				StrSQL += ",IntProceso as Proceso" & vbCrLf
				StrSQL += "From TblProductosEquivalentes" & vbCrLf
				StrSQL += "WHERE StrProducto ='" & Forma.HgiText1.Text & "'" & vbCrLf
				StrSQL += "AND IntProceso =" & Proceso & vbCrLf

				Select Case Proceso
					Case 0
						With Forma.DgrEquivalentes

							.DataSource = Nothing
							.DataSource = Forma.CMDEquivalentes.SelectSqlDataSet(StrSQL, "TB1").Tables("TB1")
							Forma.CMDEquivalentes.ds.Tables(0).Columns("Producto").DefaultValue = Forma.HgiText1.Text
							Forma.CMDEquivalentes.ds.Tables(0).Columns("Proceso").DefaultValue = Proceso
							.GridView1.Columns("Producto").Visible = False
							.GridView1.Columns("Proceso").Visible = False
							Forma.DgrEquivalentes.Formatogrid(False)
							'.GridView1.Columns("Equivalente").Tag = "TblProductos"
							.GridView1.Columns("Equivalente").Width = 100
							.GridView1.Columns("Equivalente").Caption = "Equivalente"
							Forma.DgrEquivalentes.AltoAnchoGrid(150, 150, 4)
						End With
					Case 1
						With Forma.DgrProductoRelacionado

							.DataSource = Nothing
							.DataSource = Forma.CMDProductoRelacionado.SelectSqlDataSet(StrSQL, "TB1").Tables("TB1")
							Forma.CMDProductoRelacionado.ds.Tables(0).Columns("Producto").DefaultValue = Forma.HgiText1.Text
							Forma.CMDProductoRelacionado.ds.Tables(0).Columns("Proceso").DefaultValue = Proceso
							.GridView1.Columns("Producto").Visible = False
							.GridView1.Columns("Proceso").Visible = False
							.GridView1.Columns("Equivalente").Tag = "TblProductos"
							Forma.DgrProductoRelacionado.Formatogrid(False)
							.GridView1.Columns("Equivalente").Width = 150
							.GridView1.Columns("Equivalente").Caption = "Productos Relacionados"
							Forma.DgrProductoRelacionado.AltoAnchoGrid(200, 200, 4)
						End With
					Case 2
						With Forma.DgrProductosRentables

							.DataSource = Nothing
							.DataSource = Forma.CMDProductoMasRentables.SelectSqlDataSet(StrSQL, "TB1").Tables("TB1")
							Forma.CMDProductoMasRentables.ds.Tables(0).Columns("Producto").DefaultValue = Forma.HgiText1.Text
							Forma.CMDProductoMasRentables.ds.Tables(0).Columns("Proceso").DefaultValue = Proceso
							.GridView1.Columns("Producto").Visible = False
							.GridView1.Columns("Proceso").Visible = False
							.GridView1.Columns("Equivalente").Tag = "TblProductos"
							Forma.DgrProductosRentables.Formatogrid(False)
							.GridView1.Columns("Equivalente").Width = 150
							.GridView1.Columns("Equivalente").Caption = "Productos más Rentables"
							Forma.DgrProductosRentables.AltoAnchoGrid(200, 200, 4)
						End With
					Case 3
						With Forma.DgrVentaCruzada

							.DataSource = Nothing
							.DataSource = Forma.CMDProductoVentaCruzada.SelectSqlDataSet(StrSQL, "TB1").Tables("TB1")
							Forma.CMDProductoVentaCruzada.ds.Tables(0).Columns("Producto").DefaultValue = Forma.HgiText1.Text
							Forma.CMDProductoVentaCruzada.ds.Tables(0).Columns("Proceso").DefaultValue = Proceso
							.GridView1.Columns("Producto").Visible = False
							.GridView1.Columns("Proceso").Visible = False
							.GridView1.Columns("Equivalente").Tag = "TblProductos"
							Forma.DgrVentaCruzada.Formatogrid(False)
							.GridView1.Columns("Equivalente").Width = 150
							.GridView1.Columns("Equivalente").Caption = "Productos Ventas Cruzadas"
							Forma.DgrVentaCruzada.AltoAnchoGrid(200, 200, 4)
						End With
					Case Else

				End Select


			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Forma.Close()
		End Try
	End Sub
	''' <summary>
	''' Carga las imagenes asociadas al producto
	''' </summary>
	''' <remarks></remarks>
	Public Sub GetImagenes()
		Dim Sql As String = ""
		Forma.CmdImagenes = New Cl_EjecutarSQL()
		Try

			If Forma.HgiText1.Text <> "" Then
				Sql = Cl_FuncionesBD.GetSqlTblImagenes(Forma.HgiText1.Text, 1, "TblProductos")

				With Forma.DgrImagenes
					.DataSource = Nothing
					.DataSource = Forma.CmdImagenes.SelectSqlDataSet(Sql, "TB1").Tables("TB1")
					Forma.CmdImagenes.ds.Tables(0).Columns("CodigoProducto").DefaultValue = Forma.HgiText1.Text
					Forma.CmdImagenes.ds.Tables(0).Columns("Tabla").DefaultValue = "TblProductos"
					Forma.CmdImagenes.ds.Tables(0).Columns("FechaAct").DefaultValue = Date.Now()
					.GridView1.Columns("CodigoProducto").Visible = False
					.GridView1.Columns("Tabla").Visible = False
					.GridView1.Columns("Imagen").Visible = False
					.GridView1.Columns("FechaAct").Visible = False
					.GridView1.Columns("Archivo").Width = 200
					Forma.DgrImagenes.AltoAnchoGrid(500, 500, 14)
					.PonerFormatoColumna("Archivo", Forma.FormatoBtn)
					Forma.DgrImagenes.Formatogrid(False)
				End With
				Forma.DgrImagenes.Focus()
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Forma.Close()
		End Try
	End Sub
	Public Sub ImprimirProducto(ByVal PProduto As String, ByVal PIntFormato As Integer, ByVal PStrlote As String, ByVal PStrTalla As String, ByVal PstrColor As String)
		Dim Tabla As New HgiComboTabla
		Tabla.Tabla = "TblProductos"
		Tabla.TxtClave.Text = PProduto

		If Forma.IntFormato <> PIntFormato Then
			Forma.IntFormato = PIntFormato
			EstablecerFormatoImpresion()
		End If
		'Verificar que el formato este cargado si no esperar a que se carge
		Forma.Destino = Cl_FuncionesBD.GetFormatoCampoInteger(Forma.IntFormato, "IntDestino")
		Do While Forma.FormatoCargado = False
		Loop
		Dim Informe As New Cl_Informes(Forma)
		Try
			Informe.ImprimeDato(GetSqlImprimeProducto(Tabla, PStrlote, PStrTalla, PstrColor), Forma.Reporte, Forma.Destino, PIntFormato)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	Public Function GetSqlImprimeProducto(ByVal PProducto As HgiComboTabla, ByVal PStrlote As String, ByVal PStrTalla As String, ByVal PstrColor As String) As String

		Try
			Return Cl_FuncionesBD.GetSqlProducto(PProducto, "", PStrlote, PStrTalla, PstrColor)

		Catch ex As Exception
			Return ""
		End Try
	End Function
	Public Sub EstablecerFormatoImpresion(Optional ByVal FormatoDestinoRuta As Boolean = True)


		'Dim IntFormato As Integer
		Dim Pformato As Byte()
		Forma.Reporte = New XtraReport

		Try


			If FormatoDestinoRuta Then
				'Destino
				Forma.Destino = Cl_FuncionesBD.GetFormatoCampoInteger(Forma.IntFormato, "IntDestino")



				'Separa Doc
				' SeparaDoc = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitSeparaDoc")


			End If

			'Informe Ppal
			Pformato = Cl_FuncionesBD.GetFormatoCampoArrByte(Forma.IntFormato, "ByteFormato")

			'IntTipoFormato1 = 2

			'Crar memory strem a partir de array de bytes
			Dim Pstrem1 As New MemoryStream(Pformato)
			Forma.Reporte.LoadLayout(Pstrem1)


			'Terminar hilo
			Forma.trd.Abort()
		Catch ex As ArgumentNullException
			Forma.FormatoCargado = True
		Catch ex As ThreadAbortException
			Forma.FormatoCargado = True

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Public Sub EstablecerFormato(Optional ByVal FormatoDestinoRuta As Boolean = True)
		Forma.FormatoCargado = False
		Forma.trd = New Thread(AddressOf EstablecerFormatoImpresion)
		Forma.trd.IsBackground = True
		Forma.trd.Start()
	End Sub
	''' <summary>
	''' Carga las imagenes asociadas al producto
	''' </summary>
	''' <remarks></remarks>
	Public Sub GetArbolCategoria()
		Dim Sql As String = ""
		Try
			'CmdArbolCategoria = New Cl_EjecutarSQL(1)
			If Forma.HgiText1.Text <> "" Then
				Sql += "SELECT" & vbCrLf
				Sql += "TblCategoriasProd.StrDescripcion as descripcion" & vbCrLf
				Sql += ",TblCategoriasProd.StrIdCategoriaPadre as categoriapadre" & vbCrLf
				Sql += ",TblCategoriasProd.StrIdCategoria as idcategoria" & vbCrLf
				Sql += ",StrProducto as producto" & vbCrLf
				Sql += ",StrCategoria as categoria" & vbCrLf
				Sql += ",IntValor as asociado" & vbCrLf
				Sql += "From TblProductosXCategoria" & vbCrLf
				Sql += "Inner Join TblCategoriasProd on TblCategoriasProd.StrIdCategoria = TblProductosXCategoria.StrCategoria" & vbCrLf
				Sql += "Where StrProducto = '" & Forma.HgiText1.Text & "'" & vbCrLf
				Sql += "And IntEstado = 1" & vbCrLf
				' Sql += "And TblCategoriasProd.StrIdCategoria in (select Distinct StrIdCategoriaPadre from TblCategoriasProd)" & vbCrLf
				Sql += "Order by StrIdCategoria" & vbCrLf

				Forma.ArbolCategorias.DataSource = Nothing
				Forma.ArbolCategorias.DataSource = Forma.CmdArbolCategoria1.SelectSqlDataSet(Sql, "tb1").Tables("tb1")
				Forma.CmdArbolCategoria1.ds.Tables("tb1").Columns("producto").DefaultValue = Forma.HgiText1.Text

				'Formato de las columnas
				With Forma.ArbolCategorias
					.Columns("producto").Visible = False
					.Columns("categoria").Visible = False
					.Columns("descripcion").OptionsColumn.AllowEdit = False
					.Columns("descripcion").Caption = "Categorías"
					.Columns("asociado").ColumnEdit = Forma.RepositoryItemCheckEdit1
					.Columns("asociado").Caption = "Activo"

					.Focus()
					.BestFitColumns()
					.ExpandAll()
				End With


			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Forma.Close()
		End Try
	End Sub
	''' <summary>
	''' Graba la imagenes del producto.
	''' </summary>
	''' <remarks></remarks>
	Public Sub CreaImagenProducto()

		If Forma.dtImagen.Rows.Count = 0 Then
			Dim drG As DataRow = Forma.dtImagen.NewRow
			' Le Asignamos un valor a la columna
			drG.Item("Empresa") = Cl_VariablesGlobales.EmpresaActual
			drG.Item("Tabla") = "TblProductos"
			drG.Item("CodigoProducto") = Forma.HgiText1.Text
			drG.Item("Descripcion") = "Encabezado"
			drG.Item("Orden") = 0
			drG.Item("Archivo") = ""
			drG.Item("Imagen") = Cl_FuncionesBD.Imagen_Bytes(Forma.HgiImagen.PicFoto.Image)
			drG.Item("FechaAct") = Date.Now
			' Añadimos la fila al objeto DataTable
			Forma.dtImagen.Rows.Add(drG)
		Else
			Forma.dtImagen.Rows(0)("Imagen") = Cl_FuncionesBD.Imagen_Bytes(Forma.HgiImagen.PicFoto.Image)
			Forma.dtImagen.Rows(0)("FechaAct") = Date.Now
		End If

		Forma.CmdImgEncabezado.GrabarGrid()

	End Sub
	''' <summary>
	''' Carga las actividades asociadas al producto
	''' </summary>
	''' <remarks></remarks>
	Public Sub GetActividad()
		Dim Sql As String = ""
		Forma.CmdActividad = New Cl_EjecutarSQL()
		Try

			If Forma.HgiText1.Text <> "" Then
				Sql += "SELECT" & vbCrLf
				Sql += "StrProducto as CodigoProducto" & vbCrLf
				Sql += ",IntDias as Dias" & vbCrLf
				Sql += ",StrActividad as Actividad" & vbCrLf
				Sql += ",StrObservaciones as Observaciones" & vbCrLf
				Sql += "From TblProdActividad" & vbCrLf
				Sql += "Where StrProducto = '" & Forma.HgiText1.Text & "'"
				With Forma.DgrActividad
					.DataSource = Nothing
					.DataSource = Forma.CmdActividad.SelectSqlDataSet(Sql, "TB1").Tables("TB1")
					Forma.CmdActividad.ds.Tables(0).Columns("CodigoProducto").DefaultValue = Forma.HgiText1.Text
					.GridView1.Columns("CodigoProducto").Visible = False
					.GridView1.Columns("Actividad").Tag = "TblActividadesCaso"
					.GridView1.Columns("Observaciones").Width = 250

				End With
				Forma.DgrActividad.Focus()

			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Forma.Close()
		End Try
	End Sub
	Public Sub GuardarPresentacion()
		Try
			Forma.CmdPresentacion.GrabarGrid()
		Catch ex As Exception

		End Try

	End Sub
	Public Sub GuardarMaxMin()
		Try
			Forma.CmdMaxMin.GrabarGrid()
		Catch ex As Exception

		End Try

	End Sub
	Public Sub GuardarLotes()
		Try
			Forma.CmdLotes.GrabarGrid()
		Catch ex As Exception

		End Try

	End Sub
	Public Sub GuardarEquivalentes()
		Try
			Forma.CMDEquivalentes.GrabarGrid()
		Catch ex As Exception

		End Try

	End Sub
	''' <summary>
	''' Guarda los campos de  precios
	''' </summary>
	''' <remarks></remarks>
	Public Sub GuardarProveedores()
		Try
			Forma.CmdProveedores.GrabarGrid()
		Catch ex As Exception

		End Try

	End Sub


	Public Sub GuardarGridActividad()
		Try
			Forma.CmdActividad.GrabarGrid()
		Catch ex As Exception

		End Try

	End Sub
	''' <summary>
	''' Graba los registros de las imagenes ingresadas en la grid.
	''' </summary>
	''' <remarks></remarks>
	Private Sub GuardarImagenes()
		Try
			Forma.CmdImagenes.GrabarGrid()
		Catch ex As Exception

		End Try

	End Sub

	''' <summary>
	''' Guarda los campos seleccionados en el árbol
	''' </summary>
	''' <remarks></remarks>
	Private Sub GuardarArbolCategoria()
		Try
			Forma.CmdArbolCategoria1.ActualizarDatosVariasTablas()
		Catch ex As Exception

		End Try

	End Sub
	''' <summary>
	''' Graba los registros de las grid que estan ubicadas en la pestaña de E-Commerce
	''' </summary>
	''' <remarks></remarks>
	Private Sub GuardarGridECommerce()
		Try
			Forma.CMDProductoRelacionado.GrabarGrid()
			Forma.CMDProductoMasRentables.GrabarGrid()
			Forma.CMDProductoVentaCruzada.GrabarGrid()
		Catch ex As Exception

		End Try

	End Sub
	''' <summary>
	''' Guarda las lista de precios
	''' </summary>
	''' <remarks></remarks>
	Public Sub GuardarListaPrecios()
		Try
			Forma.CmdRangoPrecio.GrabarGrid()
		Catch ex As Exception

		End Try

	End Sub
	Public Sub GrabarGrillas()

		Try
			GuardarPresentacion()
		Catch ex As Exception
		End Try
		Try
			GuardarEquivalentes()
		Catch ex As Exception
		End Try
		Try
			GuardarMaxMin()
		Catch ex As Exception
		End Try
		Try
			GuardarLotes()
		Catch ex As Exception
		End Try
		Try
			GuardarImagenes()
		Catch ex As Exception
		End Try
		Try
			CreaImagenProducto()
		Catch ex As Exception
		End Try
		Try
			GuardarArbolCategoria()
		Catch ex As Exception
		End Try
		Try
			GuardarGridECommerce()
		Catch ex As Exception
		End Try
		Try
			GuardarGridActividad()
		Catch ex As Exception
		End Try
		Try
			GuardarProveedores()
		Catch ex As Exception
		End Try
		Try
			GuardarListaPrecios()
		Catch ex As Exception
		End Try


	End Sub
	Public Sub CambiaPrecio1()
		Dim precio As Double = 0
		If Forma.IntActualizaPrecio1 = 1 Then
			If Forma.ChkKardex.Checked Then
				'actualiza la tabla de costos
				Dim Bodega As New HgiComboTabla
				Bodega.TxtClave.Text = "*"
				Cl_FuncionesBD.QryTmpProductos(Bodega, Forma.HgiText1.Text)
				precio = Cl_FuncionesBD.ActualizaPrecio1(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Forma.HgiText1.Text, CDbl(Forma.TxtMargen.EditValue))
				Forma.TxtPrecio1.EditValue = Cl_Funciones.RedondearValorProductos(precio)
			End If
		End If
	End Sub

	Public Sub CalculaPrecios(IntPrecio1 As Double, ByRef IntPrecio2 As Double, ByRef IntPrecio3 As Double, ByRef IntPrecio4 As Double, ByRef IntPrecio5 As Double, ByRef IntPrecio6 As Double, ByRef IntPrecio7 As Double, ByRef IntPrecio8 As Double)
		If Forma.IntActualizaConPrecio1 = 1 Then


			If Forma.IntPorPrecio2 <> 0 Then
				IntPrecio2 = Cl_Funciones.RedondearValorProductos(IntPrecio1 * (1 + Forma.IntPorPrecio2))
			End If
			If Forma.IntPorPrecio3 <> 0 Then
				IntPrecio3 = Cl_Funciones.RedondearValorProductos(IntPrecio1 * (1 + Forma.IntPorPrecio3))
			End If
			If Forma.IntPorPrecio4 <> 0 Then
				IntPrecio4 = Cl_Funciones.RedondearValorProductos(IntPrecio1 * (1 + Forma.IntPorPrecio4))
			End If
			If Forma.IntPorPrecio5 <> 0 Then
				IntPrecio5 = Cl_Funciones.RedondearValorProductos(IntPrecio1 * (1 + Forma.IntPorPrecio5))
			End If
			If Forma.IntPorPrecio6 <> 0 Then
				IntPrecio6 = Cl_Funciones.RedondearValorProductos(IntPrecio1 * (1 + Forma.IntPorPrecio6))
			End If
			If Forma.IntPorPrecio7 <> 0 Then
				IntPrecio7 = Cl_Funciones.RedondearValorProductos(IntPrecio1 * (1 + Forma.IntPorPrecio7))
			End If
			If Forma.IntPorPrecio8 <> 0 Then
				IntPrecio8 = Cl_Funciones.RedondearValorProductos(IntPrecio1 * (1 + Forma.IntPorPrecio8))
			End If

		End If
	End Sub
	''' <summary>
	''' muestra las extenciones de los tipos de archivos a consultar.
	''' </summary>
	''' <param name="Archivo"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function BuscarArchivo(ByVal Archivo As String) As String

		Dim StrArchivos As String
		StrArchivos = "Archivos jpg (*bmp;*.jpg;*.jpeg;*.gif;*.png)|*BPM;*.JPG;*.JPEG;*.GIF;*.PNG|Todos los archivos (*.*)|*.*"
		Try
			With Forma
				.OpenFileDialog1.FileName = ""
				.OpenFileDialog1.Filter = StrArchivos
				.OpenFileDialog1.ShowDialog()
				Archivo = .OpenFileDialog1.FileName


			End With
		Catch ex As Exception

		End Try
		Return Archivo
	End Function
	''' <summary>
	''' Activa las diferentes opciones dependiendo del nivel
	''' </summary>
	''' <param name="Nodo">valor de tipo TreeListNode</param>
	''' <param name="Columna">Columna</param>
	''' <remarks></remarks>
	Public Sub ActivarOpciones(ByRef Nodo As DevExpress.XtraTreeList.Nodes.TreeListNode, ByVal Columna As String)
		Try
			Dim i As Integer = 0

			Cl_Funciones.IniciarBarrarProgreso(" ... Modificando Opciones ... ", True, False)
			If (Nodo.GetValue(Columna)) Then
				Nodo.ParentNode.SetValue(Columna, Nodo.GetValue(Columna))
				ActivarOpciones(Nodo.ParentNode, Columna)
			Else
				If Nodo.Nodes.Count > 0 Then
					For i = 0 To Nodo.Nodes.Count - 1
						ActivarNodos(Nodo.Nodes.Item(i), Columna)
					Next
				End If

			End If
			Cl_Funciones.PararBarraProgreso()
		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
		End Try
	End Sub
	''' <summary>
	''' Activa cada nodo en particular
	''' </summary>
	''' <param name="Nodo">valor de tipo TreeListNode</param>
	''' <param name="Columna">Columna</param>
	''' <remarks></remarks>
	Public Sub ActivarNodos(ByRef Nodo As DevExpress.XtraTreeList.Nodes.TreeListNode, ByVal Columna As String)
		Dim i As Integer = 0
		If Nodo.Nodes.Count > 0 Then
			Nodo.SetValue(Columna, Nodo.ParentNode.GetValue(Columna))
			If Nodo.ParentNode.GetValue(Columna) Then
				Nodo.SetValue("asociado", True)
			End If
			For i = 0 To Nodo.Nodes.Count - 1
				ActivarNodos(Nodo.Nodes.Item(i), Columna)
			Next
		Else
			Nodo.SetValue(Columna, Nodo.ParentNode.GetValue(Columna))
			If Nodo.ParentNode.GetValue(Columna) Then
				Nodo.SetValue("asociado", True)
			End If
		End If
	End Sub
	Public Sub MostrarMovimientos()

		Cl_FuncionesForms.CursorEspera(Forma)
		'[763661] Se quita para que no cargue los saldos cuando tiene el check cargar activado.
		'GetSaldos()
		GetEntradas()
		GetSalidas()
		Cl_FuncionesForms.CursorNoEspera(Forma)
	End Sub
	''' <summary>
	''' Muestra una imagen en el visor tomando la ruta física o un Array de Byte
	''' </summary>
	''' <remarks></remarks>
	Public Sub VisualizarImagen()
		Dim Archivo As String
		Dim imagen As Byte()
		Try
			With Forma.DgrImagenes.GridView1
				Archivo = .GetRowCellValue(.FocusedRowHandle, "Archivo")
			End With
		Catch ex As Exception
			Archivo = ""
		End Try

		Try
			Forma.HgiImagenes.PicFoto.Image = Image.FromFile(Archivo)
		Catch ex As Exception
			Try
				With Forma.DgrImagenes.GridView1
					imagen = .GetRowCellValue(.FocusedRowHandle, "Imagen")
				End With
				Forma.HgiImagenes.PicFoto.Image = Cl_FuncionesBD.Bytes_Imagen(imagen)
			Catch ex1 As Exception

			End Try

		End Try


	End Sub
	Public Sub Dato_a_Textobx()
		Try
			escribir(Forma.StrDatoPuerto)
		Catch ex As Exception
		End Try

	End Sub

	Public Sub escribir(ByVal palabra As String)
		Dim Retorno As String
		'If Me.TxtCodigo.InvokeRequired Then
		'    Dim DelegadoTextBox As New DelegPuertoSerie(AddressOf Dato_a_Textobx)
		'    Me.Invoke(DelegadoTextBox)
		'Else
		'    TxtCodigo.AppendText(palabra)

		'End If

		Try


			If Forma.TxtEan.InvokeRequired Then
				Dim DelegadoTextBox As New DelegadoPuertoPr(AddressOf Dato_a_Textobx)
				Forma.Invoke(DelegadoTextBox)
			Else


				If Cl_FuncionesTexto.BuscaCaracter(palabra, Cl_VariablesGlobales.PuertoBalanza.ComandoLector) Then

					palabra = Cl_FuncionesTexto.ReemplazaCaracter(palabra, Cl_VariablesGlobales.PuertoBalanza.ComandoLector, "")
					Retorno = LTrim(RTrim(palabra))
					Forma.TxtEan.Text = palabra

				End If




			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)

		End Try

	End Sub

	Public Sub GetProveedores()
		Dim StrSql As String
		'Dim Dgr As HgiGrid = DgrPreciosTer1
		Forma.CmdProveedores = New Cl_EjecutarSQL(1)
		Try
			StrSql = "Select StrTercero as Tercero" & vbCrLf
			StrSql += ",IntOrden as Orden" & vbCrLf
			StrSql += ",StrLinea as Linea" & vbCrLf
			StrSql += ",StrGrupo as Grupo" & vbCrLf
			StrSql += ",StrProducto as Producto" & vbCrLf
			StrSql += ",StrVinculado as Vinculado" & vbCrLf
			StrSql += ",IntPrecio as Precio" & vbCrLf
			StrSql += ",IntLista as Lista" & vbCrLf
			StrSql += ",IntDescuento as Porcentaje" & vbCrLf
			StrSql += ",StrMoneda as Moneda" & vbCrLf
			StrSql += ",StrRefTercero as RefTercero" & vbCrLf
			StrSql += "From TblProductosTercero" & vbCrLf
			StrSql += "Where StrProducto = '" & Forma.HgiText1.Text & "'" & vbCrLf
			StrSql += "Order By StrProducto Desc" & vbCrLf
			With Forma.DgrProveedores

				.DataSource = Forma.CmdProveedores.SelectSqlDataSet(StrSql, "TB1").Tables(0)
				Forma.CmdProveedores.ds.Tables(0).Columns("Producto").DefaultValue = Forma.HgiText1.Text
				Forma.CmdProveedores.ds.Tables(0).Columns("Linea").DefaultValue = "*"
				Forma.CmdProveedores.ds.Tables(0).Columns("Grupo").DefaultValue = "*"
				Forma.DgrProveedores.Formatogrid(False)
				.GridView1.Columns("Linea").Visible = False
				.GridView1.Columns("Lista").Visible = False
				.GridView1.Columns("Producto").Visible = False
				.GridView1.Columns("Porcentaje").Visible = False
				.GridView1.Columns("Grupo").Visible = False
				.GridView1.Columns("Vinculado").Visible = False
				.GridView1.Columns("Tercero").Tag = "TblTerceros"
				.GridView1.Columns("Moneda").Tag = "TblMonedas"
				Forma.DgrProveedores.AltoAnchoGrid(600, 600, 10)
				.PonerFormatoColumna("Porcentaje", Cl_VariablesGlobales.RepFormatoPorcentaje2)
			End With


		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	''' <summary>
	''' Carga la imagen principal asociadas al producto
	''' </summary>
	''' <remarks></remarks>
	Public Sub GetImagenesEncabezado()
		Dim Sql As String = ""
		Try

			If Forma.HgiText1.Text <> "" Then
				Sql = Cl_FuncionesBD.GetSqlTblImagenes(Forma.HgiText1.Text, 0, "TblProductos")

				Forma.dtImagen = Forma.CmdImgEncabezado.SelectSqlDataSet(Sql, "TB1").Tables("TB1")
				If Forma.dtImagen.Rows.Count > 0 Then
					If Forma.dtImagen.Rows(0)("Imagen").ToString() <> Nothing Then
						Forma.HgiImagen.PicFoto.Image = Cl_FuncionesBD.Bytes_Imagen(CType(Forma.dtImagen.Rows(0)("Imagen"), Byte()))
					Else
						Forma.HgiImagen.PicFoto.Image = Nothing
					End If
				Else
					Forma.HgiImagen.PicFoto.Image = Nothing
				End If


			End If
		Catch ex As Exception
			Forma.Close()
		End Try
	End Sub

	Public Sub TxtEan_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs)
		Dim Cantidad As Integer
		Dim StrSql As String
		If Len(Forma.TxtEan.Text) > 0 And Forma.TxtEan.Properties.ReadOnly = False Then



			StrSql = "select COUNT(stridproducto)" & vbCrLf
			StrSql += "from TblProductos" & vbCrLf
			StrSql += "Where StrIdProducto <> '" & Forma.HgiText1.Text & "'" & vbCrLf
			StrSql += "And Strauxiliar = '" & Forma.TxtEan.Text & "'" & vbCrLf

			Try
				Cantidad = Cl_VariablesGlobales.RetornaSql(StrSql)
			Catch ex As Exception
				Cantidad = 0
			End Try
			If Cantidad > 0 Then
				Cl_FuncionesBD.MostrarEanProductos(Forma.TxtEan.Text)
				'TxtEan.Focus()
			End If
		End If
	End Sub
	Public Sub PonerLabels(ByRef LblDato As HgiLabel, ByRef TxtDato As HgiText, ByVal i As Integer)
		Dim Vancho As Integer
		Vancho = Cl_FuncionesBD.GetEmpresaCampoInteger("IntParam" & i & "ProductoAncho")
		If Vancho > 320 Then
			Vancho = 320
		End If
		If Vancho > 0 Then
			'LblDato.Text = Cl_FuncionesBD.GetEmpresaCampoString("StrParam" & i & "Producto")
			TxtDato.Width = Vancho
		Else
			LblDato.Visible = False
			TxtDato.Visible = False
		End If
	End Sub
	Public Sub GetListaPrecios()
		Dim StrSql As String
		'Dim Dgr As HgiGrid = DgrPreciosTer1
		Forma.CmdRangoPrecio = New Cl_EjecutarSQL(1)
		Try
			StrSql = "Select StrProducto as Producto" & vbCrLf
			StrSql += ",IntListaPrecios as ListaPrecio" & vbCrLf
			StrSql += ",IntCantidad as CantidadInicial" & vbCrLf
			StrSql += ",IntValorUnitario as ValorUnitario" & vbCrLf
			StrSql += "From TblRangosPrecio" & vbCrLf
			StrSql += "Where StrProducto = '" & Forma.HgiText1.Text & "'" & vbCrLf
			With Forma.DgrListaPrecios

				.DataSource = Forma.CmdRangoPrecio.SelectSqlDataSet(StrSql, "TB1").Tables(0)
				Forma.CmdRangoPrecio.ds.Tables(0).Columns("Producto").DefaultValue = Forma.HgiText1.Text
				.GridView1.Columns("Producto").Visible = False
				.GridView1.Columns("ListaPrecio").ColumnEdit = Cl_Funciones.GetHgiLookup("ListaPrecios", 2)
				Forma.DgrListaPrecios.AltoAnchoGrid(700, 700, 12)
			End With
			Forma.DgrListaPrecios.PonerFormatoColumna("CantidadInicial", Cl_VariablesGlobales.RepFormatoCantidad)
			Forma.DgrListaPrecios.GridView1.Columns("CantidadInicial").Width = 100
			Forma.DgrListaPrecios.PonerFormatoColumna("ValorUnitario", Cl_VariablesGlobales.RepFormatoPrecio1)

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	''' <summary>
	''' Actualiza la fecha de movil cuando se  modifica el check de viegente o el de movil.
	''' </summary>
	Public Sub ActualizaFechaMovil()
		Dim strsql As String = ""
		strsql = "Update TblProductos" & vbCrLf
		strsql += "Set DatFechaActMovil = '" & Date.Now & "'" & vbCrLf
		strsql += "Where StrIdProducto = '" & Forma.HgiText1.Text & "'" & vbCrLf

		Cl_Funciones.EjecutaInstruccion(strsql, 1)
	End Sub
End Class
