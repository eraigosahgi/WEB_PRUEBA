Imports ConexionDatosHGInet
Imports FworkHgi
Imports HGIFe
Imports HgiNetAdministrativo
Imports HGInetControladores
Imports HGInetFormularios
Imports HGInetFormularios.Ctrl_OrdenCompra
Imports Newtonsoft.Json

Public Class Ctrl_Administrativo

	Public Sub ConexionBD(ByVal id_aplicativo As Integer, ByVal nit_compania As String, ByVal empresa As Integer, ByVal agno As Integer, ByVal periodo As Integer, ByVal usuario_hgi As String, ByVal servidor_sql As String, ByVal base_datos As String, ByVal usuario_bd As String, ByVal clave_bd As String, ByVal modo_autenticacion_sql As String)

		Cl_Conexion.Establecer(id_aplicativo, nit_compania, empresa, agno, periodo, usuario_hgi, servidor_sql, base_datos, usuario_bd, clave_bd, modo_autenticacion_sql)

	End Sub

	''' <summary>
	''' Configura las variables globales en el objeto de happgi
	''' </summary>
	''' <param name="id_aplicativo"></param>
	''' <param name="nit_compania"></param>
	''' <param name="empresa"></param>
	''' <param name="agno"></param>
	''' <param name="periodo"></param>
	''' <param name="usuario_hgi"></param>
	''' <param name="servidor_sql"></param>
	''' <param name="base_datos"></param>
	''' <param name="usuario_bd"></param>
	''' <param name="clave_bd"></param>
	''' <param name="modo_autenticacion_sql"></param>
	''' <returns></returns>
	Public Function EstablecerConexion(ByVal id_aplicativo As Integer, ByVal nit_compania As String, ByVal empresa As Integer, ByVal agno As Integer, ByVal periodo As Integer, ByVal usuario_hgi As String, ByVal servidor_sql As String, ByVal base_datos As String, ByVal usuario_bd As String, ByVal clave_bd As String, ByVal modo_autenticacion_sql As String) As ObjVariablesGlobales
		Dim resultado = New ObjVariablesGlobales()
		Dim conexion = New Cl_Conexion()
		Return conexion.EstablecerConexion(id_aplicativo, nit_compania, empresa, agno, periodo, usuario_hgi, servidor_sql, base_datos, usuario_bd, clave_bd, modo_autenticacion_sql)

	End Function


	Public Sub GeneraInventarioPeriodo(ByVal PintAno As Integer, ByVal PintPeriodo As Integer, ByVal PstrProducto As String, ByVal POrigen As Byte, ByVal PintSaldoAnt As Byte, ByVal pbytfecha As Byte, ByVal PdatFecha As Date, ByVal PstrTransaccion As String, ByVal PintDocumento As Long, ByVal PBarra As Boolean, PCostoXLote As Byte, ByVal PintMensaje As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Try

			Cl_VariablesGlobales.AgnoActual = PintAno
			Cl_VariablesGlobales.PeriodoActual = PintPeriodo

			Dim Proceso As New CL_FuncionesInv()

			Dim IntCostoxLote As Byte = Cl_VariablesGlobales.IntCostoxLote

			If Not IsNothing(obj_variables_globales) Then
				IntCostoxLote = obj_variables_globales.IntCostoxLote
			End If

			Proceso.GeneraInventarioPeriodo(PintAno, PintPeriodo, PstrProducto, POrigen, PintSaldoAnt, pbytfecha, PdatFecha, PstrTransaccion, PintDocumento, PBarra, IntCostoxLote, PintMensaje, obj_variables_globales)


		Catch ex As Exception

			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

	End Sub

	''' <summary>
	''' Valida la cantidad de inventario del producto
	''' </summary>
	''' <param name="PTransaccion">codigo transaccion</param>
	''' <param name="GBytMensajeMaximo"></param>
	''' <param name="GBytMensajeMinimo"></param>
	''' <param name="MintTipoTransaccion"></param>
	''' <param name="MintControlExistencias"></param>
	''' <param name="MBytManejaEnsamble"></param>
	''' <param name="PProducto">Codigo de Producto</param>
	''' <param name="PUnidad">Codigo Unidad del Producto</param>
	''' <param name="PLote">Codigo Lote del producto</param>
	''' <param name="PTalla">Codigo Talla del producto</param>
	''' <param name="PColor">Codigo Color del Producto</param>
	''' <param name="PBodega">Codigo Bodega del documento</param>
	''' <param name="PCantidad">Cantidad digitada del producto</param>
	''' <param name="PCantidadMinima">Cantidad minima establecida para el producto</param>
	''' <param name="PstrUbicacion">Codigo Ubicacion del producto</param>
	''' <param name="Mensaje">Mensaje de la Validacion</param>
	''' <returns>0 - no hay validacion, 1 - Advertencia y mensaje, 2 - Bloqueo y mensaje</returns>
	Public Function ValidaCantidad(ByVal PTransaccion As String, ByVal GBytMensajeMaximo As Byte, ByVal GBytMensajeMinimo As Byte, ByVal MintTipoTransaccion As Byte, ByVal MintControlExistencias As Byte, ByVal MBytManejaEnsamble As Byte, ByVal PProducto As String, ByVal PUnidad As String, ByVal PLote As String, ByVal PTalla As String, ByVal PColor As String, ByRef PBodega As String, ByRef PCantidad As String, ByVal PCantidadMinima As Integer, ByVal PstrUbicacion As String, ByRef Mensaje As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Integer

		Dim Respuesta As Integer = 0
		'Dim Mensaje As String = String.Empty

		Try

			Respuesta = Cl_FuncionesDoc.ValidaCantidad(PTransaccion, GBytMensajeMaximo, GBytMensajeMinimo, MintTipoTransaccion, MintControlExistencias, MBytManejaEnsamble, PProducto, PUnidad, PLote, PTalla, PColor, PBodega, Respuesta, Mensaje, PCantidad, PCantidadMinima, PstrUbicacion, obj_variables_globales)

			Return Respuesta

		Catch ex As Exception

			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

	End Function

	''' <summary>
	''' Genera Query para consultar el saldo por producto y mostrarlo en el maestro con las diferentes opciones que usen, bodegas, talla, color
	''' </summary>
	''' <param name="PStrProducto"></param>
	''' <param name="saldodesdedocumento"></param>
	''' <returns></returns>
	Public Function ObtenerSaldosProductos(ByVal PStrProducto As String, Optional saldodesdedocumento As Boolean = False) As String

		Dim Respuesta As String = String.Empty

		Try

			Cl_VariablesGlobales.InformacionXEmpresa = 1

			Respuesta = Cl_FuncionesBD.GetSaldosProductos(PStrProducto, saldodesdedocumento)


			Return Respuesta

		Catch ex As Exception

			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try


	End Function

	Public Shared Function ObtenerInventarioSaldo(ByVal PProducto As String, ByVal PLote As String, ByVal PTalla As String, ByVal PColor As String, ByVal PBodega As String, ByVal PUbicacion As String, PXLote As Boolean, PXTalla As Boolean, PXColor As Boolean, ByVal PXBodega As Boolean) As Double

		Dim Respuesta As Double = 0

		Try

			Cl_VariablesGlobales.InformacionXEmpresa = 1

			Respuesta = Cl_FuncionesBD.GetInventarioSaldo(PProducto, PLote, PTalla, PColor, PBodega, PUbicacion, PXLote, PXTalla, PXColor, PXBodega)


			Return Respuesta

		Catch ex As Exception

			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

	End Function

	Public Function ValidaVrUnitario(ByVal PProducto As String, ByVal PBodega As String, ByVal PLote As String, ByVal PTransaccion As String, ByVal PTercero As String, ByVal PVinvulado As String, ByVal PFecha As Date, ByVal Pvalor As Double, ByVal PValidaCosto As Byte, ByVal PValidaPrecio As Byte, ByVal PValidaListaPreciosMinimo As Byte, ByVal BoolIvaIncluido As Boolean, ByRef Mensaje As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Integer

		Dim Respuesta As Integer = 0

		Try

			Cl_FuncionesDoc.ValidaVrUnitario(PProducto, PBodega, PLote, PTransaccion, PTercero, PVinvulado, PFecha, Pvalor, PValidaCosto, PValidaPrecio, PValidaListaPreciosMinimo, Respuesta, Mensaje, BoolIvaIncluido, True, 0, 0, 0, obj_variables_globales)

			Return Respuesta

		Catch ex As Exception

			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

	End Function

	Public Shared Function ObtenerCostoProducto(ByVal PProducto As String, ByVal PLote As String, ByVal PBodega As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double

		Dim Respuesta As Double = 0

		Try
			Respuesta = Cl_FuncionesBD.GetInventarioCostoProducto(PProducto, PLote, PBodega, obj_variables_globales)

			Return Respuesta

		Catch ex As Exception

			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

	End Function

	''' <summary>
	''' crea el detalle del documento realizando las validaciones
	''' </summary>
	''' <param name="PTransaccion"></param>
	''' <param name="PDocumento"></param>
	''' <param name="PProducto"></param>
	''' <param name="PStrUnidad"></param>
	''' <param name="PLote"></param>
	''' <param name="PTalla"></param>
	''' <param name="PColor"></param>
	''' <param name="PstrDocRefD"></param>
	''' <param name="PstrTercero1"></param>
	''' <param name="PintCantidad"></param>
	''' <param name="PintCantidadInv"></param>
	''' <param name="PintPrecio1"></param>
	''' <param name="PstrSerie"></param>
	''' <param name="PstrSerie1"></param>
	''' <param name="PstrSerie2"></param>
	''' <param name="PstrSerie3"></param>
	''' <param name="PintFactor"></param>
	''' <param name="PDatFecha1"></param>
	''' <param name="PDatFecha2"></param>
	''' <param name="PstrBodega"></param>
	''' <param name="PDescuentoTercero"></param>
	''' <param name="PDescuentoU"></param>
	''' <param name="PPorDescuento"></param>
	''' <param name="PStrDependencia"></param>
	''' <param name="PVendedor"></param>
	''' <param name="PSucursal"></param>
	''' <param name="PCCosto"></param>
	''' <param name="PSubCCosto"></param>
	''' <param name="PTipo"></param>
	''' <param name="PintValorCosto"></param>
	''' <param name="PDescripcion1"></param>
	''' <param name="PActualizaPrecio0"></param>
	''' <param name="PMensaje"></param>
	''' <param name="PmensajeRet"></param>
	''' <param name="PPedido"></param>
	''' <param name="PGratis"></param>
	''' <param name="PValorBaseImpuesto"></param>
	''' <param name="IntValRteFuente"></param>
	''' <param name="StrUbicacion"></param>
	''' <returns></returns>
	Public Shared Function CreaDetalleDocumentos(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PProducto As String, ByVal PStrUnidad As String, ByVal PLote As String, ByVal PTalla As String, ByVal PColor As String, ByVal PstrDocRefD As String, ByVal PstrTercero1 As String, ByVal PintCantidad As Double, ByVal PintCantidadInv As Double, ByVal PintPrecio1 As Double, ByVal PstrSerie As String, ByVal PstrSerie1 As String, ByVal PstrSerie2 As String, ByVal PstrSerie3 As String, ByVal PintFactor As Double, ByVal PDatFecha1 As Date, ByVal PDatFecha2 As Date, ByVal PstrBodega As String, ByVal PDescuentoTercero As Boolean, ByVal PDescuentoU As Double, ByVal PPorDescuento As Double, ByVal PStrDependencia As String, ByVal PVendedor As String, ByVal PSucursal As String, ByVal PCCosto As String, ByVal PSubCCosto As String, ByVal PTipo As Byte, ByVal PintValorCosto As Double, ByVal PDescripcion1 As String, ByVal PActualizaPrecio0 As Boolean, ByVal PMensaje As Byte, ByRef PmensajeRet As String, Optional ByVal PPedido As Boolean = False, Optional ByVal PGratis As Boolean = False, Optional ByVal PValorBaseImpuesto As Double = 0, Optional ByVal IntValRteFuente As Double = 0, Optional ByVal StrUbicacion As Double = 0, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing, Optional ByVal IdSeguridadDet As String = "") As Boolean
		Try
			Cl_FuncionesDoc.CreaDetalleDocumentos(PTransaccion, PDocumento, PProducto, PStrUnidad, PLote, PTalla, PColor, PstrDocRefD, PstrTercero1, PintCantidad, PintCantidadInv, PintPrecio1, PstrSerie, PstrSerie1, PstrSerie2, PstrSerie3, PintFactor, PDatFecha1, PDatFecha2, PstrBodega, PDescuentoTercero, PDescuentoU, PPorDescuento, PStrDependencia, PVendedor, PSucursal, PCCosto, PSubCCosto, PTipo, PintValorCosto, PDescripcion1, PActualizaPrecio0, PMensaje, PmensajeRet, PPedido, PGratis, PValorBaseImpuesto, IntValRteFuente, StrUbicacion, False, 1, Nothing, False, obj_variables_globales, IdSeguridadDet)
		Catch ex As Exception
			Throw New ApplicationException(ex.Message)
		End Try
		Return True
	End Function

	Public Shared Function Cargar_DocumentoF8(Transaccion_doc_nuevo As String, Documento_nuevo As String, Transaccion_doc_cargar As String, Documento_cargar As Long, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Dim Mensaje As String = String.Empty
		Dim formulario = New FrmDocumentos(Transaccion_doc_nuevo, Documento_nuevo, obj_variables_globales)
		formulario.CargarDocumentoHappgi(Transaccion_doc_nuevo, Documento_nuevo, Transaccion_doc_cargar, Documento_cargar, Mensaje, obj_variables_globales)
		formulario.Dispose()
		formulario.Close()
		Return Mensaje
	End Function


	Public Shared Function Pedido_Compartido(CboPedido_ReadOnly As Boolean, TransaccionG_IntTransaccionPedido As String, CboPedido As String, KeyCode As String, TransaccionG_IntTipoPedido As Short, Transaccion As String, ByRef Documento As String, Tercero As String, TransaccionFacturaE As Boolean, Bodega As String, ByRef Mensaje As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Dim formulario = New FrmDocumentos(Transaccion, Documento, obj_variables_globales)
		formulario.CargarPedidoHappgi(CboPedido_ReadOnly, TransaccionG_IntTransaccionPedido, CboPedido, KeyCode, TransaccionG_IntTipoPedido, Transaccion, Documento, Tercero, TransaccionFacturaE, Bodega, Mensaje, obj_variables_globales)
		formulario.Dispose()
		formulario.Close()
		Return Documento
	End Function

	''' <summary>
	''' Cargar el Pedido desde Happgi
	''' </summary>
	''' <param name="CboPedido_ReadOnly"></param>
	''' <param name="TransaccionG_IntTransaccionPedido"></param>
	''' <param name="CboPedido"></param>
	''' <param name="KeyCode"></param>
	''' <param name="TransaccionG_IntTipoPedido"></param>
	''' <param name="Transaccion"></param>
	''' <param name="Documento"></param>
	''' <param name="Tercero"></param>
	''' <param name="TransaccionFacturaE"></param>
	''' <param name="Bodega"></param>
	Public Shared Sub Pedido_Compartido_KeyDown(CboPedido_ReadOnly As Boolean, TransaccionG_IntTransaccionPedido As String, CboPedido As String, KeyCode As String, TransaccionG_IntTipoPedido As Short, Transaccion As String, Documento As String, Tercero As String, TransaccionFacturaE As Boolean, Bodega As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim formulario = New FrmDocumentos(Transaccion, Documento, obj_variables_globales)
		Cl_Versiones.EstablecerConfiguracionRegional()
		formulario.Pedido_Compartido_KeyDown(CboPedido_ReadOnly, TransaccionG_IntTransaccionPedido, CboPedido, KeyCode, TransaccionG_IntTipoPedido, Transaccion, Documento, Tercero, TransaccionFacturaE, Bodega, obj_variables_globales)
		formulario.Dispose()
		formulario.Close()
	End Sub

	Public Sub GeneraSaldoPedidos(ByVal PintAno As Integer, ByVal PintPeriodo As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Try

			Cl_VariablesGlobales.AgnoActual = PintAno
			Cl_VariablesGlobales.PeriodoActual = PintPeriodo

			Dim Forma As FrmIPedidos = New FrmIPedidos(obj_variables_globales)

			Dim ProcesoCartera As New Cl_FuncionesBD(Forma)
			ProcesoCartera.GeneraSaldosPedido(0, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 0, 0, False, obj_variables_globales)

			Forma.Dispose()
			Forma.Close()

		Catch ex As Exception

			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

	End Sub


	Public Sub GeneraCartera(ByVal PintAno As Integer, ByVal PintPeriodo As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Try

			'Cl_VariablesGlobales.AgnoActual = PintAno
			'Cl_VariablesGlobales.PeriodoActual = PintPeriodo

			Dim Forma As FrmICartera = New FrmICartera

			Dim ProcesoCartera As New Cl_FuncionesBD(Forma)
			ProcesoCartera.GeneraCartera(obj_variables_globales.EmpresaActual, obj_variables_globales.AgnoActual, obj_variables_globales.PeriodoActual, 0, False, obj_variables_globales)

			Forma.Dispose()
			Forma.Close()

		Catch ex As Exception

			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

	End Sub

	''' <summary>
	''' Obtiene la consulta de la cartera para la elaboración de los documentos de pago o Tipo Pos
	''' </summary>
	''' <param name="PTercero">Tercero</param>
	''' <param name="PDependencia">Dependencia</param>
	''' <param name="PTransaccion">Transacción</param>
	''' <param name="PAplicaA">Aplicación 1:CxC 2:CxP</param>
	''' <returns>un DataTable en objeto Json convertido en string</returns>
	''' <remarks></remarks>
	Public Shared Function ObtenerCartera(ByVal PTercero As String, ByVal PDependencia As String, ByVal PTransaccion As String, ByVal PAplicaA As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String

		Dim Respuesta As String
		Dim cmd As New Cl_EjecutarSQL(obj_variables_globales)
		Dim StrSql As String

		Try
			Cl_FuncionesBD.QryCarteraEdad(Date.Now.Date, obj_variables_globales)
			StrSql = Cl_FuncionesBD.GetCartera(PTercero, PDependencia, PTransaccion, PAplicaA, 1, obj_variables_globales)
			Respuesta = cmd.SelectSqlJson(StrSql, obj_variables_globales)
			Return Respuesta

		Catch ex As Exception
			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

	End Function

	''' <summary>
	''' Creación del documento pago
	''' </summary>
	''' <param name="DocPagosG">TblDocpagos a insertar</param>
	Public Shared Sub CrearDocPagos(ByVal DocPagosG As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Try
			obj_variables_globales.NroEstacion = "0"
			Dim resultado As Respuesta

			Dim Pago As TblDocPagos = JsonConvert.DeserializeObject(Of TblDocPagos)(DocPagosG)
			'obtiene la información de la transacción
			Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", Pago.IntTipoRecibo, 0, obj_variables_globales)

			'convierte el DataTable al objeto
			Dim TransaccionG As TblTransacciones = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

			resultado = Cl_FuncionesGenerales.GrabarPago(Pago, TransaccionG, False, False, Nothing, Nothing, obj_variables_globales)

			If resultado.Codigo <> CodigoRespuesta.OK Then
				Throw New ApplicationException(resultado.Mensaje)
			End If

		Catch ex As Exception
			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message), ex.InnerException)
		End Try

	End Sub

	''' <summary>
	''' Proceso para afectar cartera desde una Nota credito
	''' </summary>
	''' <param name="PDocumentoG">Tbldocumentos en json del documento a afectar la cartera</param>
	''' <param name="Elimina_pago">True: si hay eliminacion del documento original para que elimine la afectacion de la cartera</param>
	Public Shared Sub ReversaCartera(ByVal PDocumentoG As String, ByVal Elimina_pago As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Try
			Dim Documento As TblDocumentos = JsonConvert.DeserializeObject(Of TblDocumentos)(PDocumentoG)

			If Elimina_pago = False Then
				Cl_FuncionesGenerales.DevuelveCartera(Documento, obj_variables_globales)
			Else
				Cl_FuncionesBD.EliminaPago(Documento.IntTransaccion, Documento.IntDocumento, obj_variables_globales)
			End If

		Catch ex As Exception

			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

	End Sub

	Public Shared Sub CrearQryBd()
		Cl_FuncionesBD.TrCreaQryBd(True)
	End Sub

	Public Function ObtenerPrecioProducto(ByVal PStrBodega As String, ByVal PstrTercero As String, ByVal PstrProducto As String, ByVal Lista As Integer, ByVal PdatFecha As Date, ByVal PVinculado As String) As Double

		Dim Respuesta As Double = 0

		Try

			Respuesta = Cl_FuncionesBD.GetProductoPrecio(PStrBodega, PstrTercero, PstrProducto, 0, PdatFecha, PVinculado)


			Return Respuesta

		Catch ex As Exception

			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

	End Function

	Public Function ObtenerListaPrecioProducto(ByVal PStrBodega As String, ByVal PstrTercero As String, ByVal PstrProducto As String, ByVal PVinculado As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double

		Dim Lista As Double = 0

		Try

			'consulta la lista de precios del tercero
			'If Lista = 0 Then
			'	Lista = Cl_FuncionesBD.GetTerceroProductoCampo(2, PstrTercero, PstrProducto, PVinculado)
			'End If
			''consulta la lista de precios por bodega segun el tipo de tercero
			'If Lista = 0 Then
			'	Lista = Cl_FuncionesBD.GetPrecioXBodega(2, PstrTercero, PstrProducto, PStrBodega)

			'End If
			''consulta la lista de precios asociada a la bodega
			'If Lista = 0 Then
			'	Lista = Cl_FuncionesBD.GetBodegaListaPrecio(PStrBodega)
			'End If
			''consulta la lista de precios asociada el tipo de tercero
			'If Lista = 0 Then
			'	Lista = Cl_FuncionesBD.GetTerceroListaPrecio(PstrTercero)
			'End If


			''si no encuentra ninguna lista toma la lista de precios 1
			'If Lista = 0 Then
			'	Lista = 1
			'End If

			Lista = Cl_FuncionesBD.GetListaPrecioProducto(PStrBodega, PstrTercero, PstrProducto, PVinculado, obj_variables_globales)


			Return Lista

		Catch ex As Exception

			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

	End Function

	Public Function CreaDetalleDocumentoAjuste(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PstrBodega As String, ByVal PIntTipoTransaccion As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Cl_Versiones.EstablecerConfiguracionRegional()
		Try
			Cl_FuncionesBD.CreaDetalleDocumentosAjuste(PTransaccion, PDocumento, PstrBodega, PIntTipoTransaccion, "", obj_variables_globales)
		Catch ex As Exception
			Throw New ApplicationException(ex.Message)
		End Try
		Return True
	End Function

	Public Function CrearDocumentoAuxiliar(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal IntAnoCartera As Integer, ByVal IntPeriodoCartera As Integer, ByVal Ingresa_Valor_unita As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Cl_Versiones.EstablecerConfiguracionRegional()
		Try
			Cl_FuncionesDoc.GeneraDocumentoAuxiliar(PTransaccion, PDocumento, False, 0, IntAnoCartera, IntPeriodoCartera, Ingresa_Valor_unita, obj_variables_globales)
		Catch ex As Exception
			Throw New ApplicationException(ex.Message)
		End Try
		Return True
	End Function

	Public Function ValidaDocumentoReferencia(ByVal PstrTransaccion As String, ByVal PstrTercero As String, ByVal PintDocumento As Long, ByVal PintDocumentoRef As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Long

		Dim doc_ref As Long = 0

		Try

			doc_ref = Cl_FuncionesBD.ValidaDocumentoReferencia(PstrTransaccion, PstrTercero, PintDocumento, PintDocumentoRef, obj_variables_globales)


			Return doc_ref

		Catch ex As Exception

			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

	End Function

	Public Sub ActivarDocumento(ByVal TipoTransaccion As Integer, ByVal Transaccion As String, ByVal DocumentoIni As Long, ByVal DocumentoFin As Long)


		Try

			Cl_FuncionesBD.ActivarDocumento(TipoTransaccion, Transaccion, DocumentoIni, DocumentoFin)

		Catch ex As Exception

			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

	End Sub

	Public Sub ImportarMaestrosHappgi(ByVal PActualiza As Boolean, ByVal tabla_afectar As String, ByVal ruta_archivo As String, ByVal tipo_archivo As Integer, ByRef Mensaje As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim formulario = New FworkHgi.HgiArchivosInterfaz()
		formulario.ImportarHappgi(PActualiza, tabla_afectar, ruta_archivo, tipo_archivo, Mensaje, obj_variables_globales)

	End Sub

	Public Sub ExportarMaestrosHappgi(ByVal Tipo_consulta As Integer, ByVal tabla_afectar As String, ByVal ruta_archivo As String, ByVal tipo_archivo As Integer, ByRef Mensaje As String)

		Dim formulario = New FworkHgi.HgiArchivosInterfaz()
		formulario.ExportarHappgi(Tipo_consulta, tabla_afectar, ruta_archivo, tipo_archivo, Mensaje)

	End Sub

	Public Sub ContabilizarHappgi(ByVal Transaccion As String, ByVal Grupo As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim combotransaccion As HgiComboTabla = New HgiComboTabla
		combotransaccion.TxtClave.Text = Transaccion
		'Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", combotransaccion.TxtClave.Text)

		Cl_Contabilizacion.Contabiliza(obj_variables_globales.AgnoActual, obj_variables_globales.PeriodoActual, combotransaccion, 0, "0", Nothing, Nothing, Nothing, Nothing, 1, 0, Grupo, Now.Date, 1, 0, 0, 0, 0, Nothing, "0", "0", "0", obj_variables_globales)

	End Sub

	Public Sub LeerDeExcel(ByVal Ptabla1 As String, ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PBodega As String, ByVal PActualiza As Boolean, ByVal ruta_archivo As String, ByRef Mensaje As String)


		Dim Forma As FrmTomaFisica = New FrmTomaFisica

		Dim Funciones As New Cl_Funciones(Forma)

		Try
			Funciones.LeerDeExcel(Ptabla1, PTransaccion, PDocumento, PBodega, PActualiza, ruta_archivo)
			Mensaje = Cl_VariablesGlobales.MensajeHappgi

			Forma.Dispose()
			Forma.Close()

		Catch ex As Exception
			Mensaje = ex.Message
		End Try

	End Sub

	Public Sub ImportarMovimientoHappgi(ByVal ruta_archivo As String, ByVal tipo_archivo As Integer, ByRef Mensaje As String)

		Dim formulario = New FrmExportarMvto
		formulario.ImportarMovHappgi(ruta_archivo, tipo_archivo, Mensaje)
		Forma.Dispose()
		Forma.Close()

	End Sub

	Public Shared Sub CrearPagoxFormaPago(ByVal PstrTransaccion As String, ByVal PintDocumento As Long, ByVal PstrTercero As String, ByVal datFecha As Date, ByVal Pstrvendedor As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Try

			Cl_FuncionesBD.GrabaPagoxFormaPago(PstrTransaccion, PintDocumento, PstrTercero, datFecha, Pstrvendedor, obj_variables_globales)

		Catch ex As Exception

			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

	End Sub



	' WMS
	Public Function ObtenerPedidos(obj As ObjFiltrosPedidos, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As DataTable
		Dim StrSql As String = String.Empty
		Dim dt As DataTable = New DataTable
		Dim cmd As New Cl_EjecutarSQL
		If Not IsNothing(obj_variables_globales) Then
			cmd.CerrarConexionSQL()
			cmd = New Cl_EjecutarSQL(obj_variables_globales)
		End If

		Dim FrmOrdenCompra As FrmOrdenCompra = New FrmOrdenCompra(1)

		Dim _OrdenCompra = New Ctrl_OrdenCompra(FrmOrdenCompra)

		StrSql = _OrdenCompra.SqlPendientesErpWeb(obj, obj_variables_globales)
		dt = cmd.SelectSql(StrSql, obj_variables_globales)

		Forma.Dispose()
		Forma.Close()

		Return dt

	End Function

	Public Function CambiarEstadoOrdenCompra(DtOrdenCompra As DataTable, Proceso As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As DataTable
		Dim StrSql As String = String.Empty
		Dim dt As DataTable = New DataTable
		Dim cmd As New Cl_EjecutarSQL
		If Not IsNothing(obj_variables_globales) Then
			cmd.CerrarConexionSQL()
			cmd = New Cl_EjecutarSQL(obj_variables_globales)
		End If

		Dim FrmOrdenCompra As FrmOrdenCompra = New FrmOrdenCompra(1)

		Dim _OrdenCompra = New Ctrl_OrdenCompra(FrmOrdenCompra)

		StrSql = _OrdenCompra.CambiarEstadoOrdenCompra(DtOrdenCompra, Proceso, obj_variables_globales)

		dt = cmd.SelectSql(StrSql, obj_variables_globales)

		FrmOrdenCompra.Dispose()
		FrmOrdenCompra.Close()

		Return dt

	End Function


End Class
