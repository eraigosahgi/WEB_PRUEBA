Imports System.IO
Imports FworkHgi
Imports System.Windows.Forms
''Imports HGInetLibreriaDTOs.Modelos
Imports DevExpress.XtraEditors.DXErrorProvider
Imports DevExpress.XtraEditors
Imports ConexionDatosHGInet
Imports LibreriaGlobalHGInet.Funciones

''' <summary>
''' Clase con funciones para documentos
''' </summary>
''' <remarks></remarks>
Public Class Cl_FuncionesDoc

	'si se realiza un cambio en la columna cantidad envía el valor que tenía para cálculo de inventario
	Public Shared IntCantidadAnterior As Double = 0
	Public Shared StrValidaSerie As String
	Public Shared StrValidaSerie1 As String
	Public Shared StrValidaSerie2 As String
	Public Shared StrValidaSerie3 As String
	Public Shared StrMensajeDescuento As String



	'Public Shared GBolIvaIncluido As Boolean
	'Public Shared GbytValidaDescuento As Byte
	'Public Shared GintAsumeCantidadUno As Byte
	'Public Shared GBytMensajeMaximo As Byte
	'Public Shared GBytMensajeMinimo As Byte
	'Public Shared GintCapturaTotal As Byte
	'Public Shared GintDescuentoCompuesto As Byte
	'Public Shared MintControlExistencias As Integer
	'Public Shared MBytManejaEnsamble As Byte
	'Public Shared IntValorUnitarioTr As Byte
	'Public Shared MbytIncrementaSerie As Byte
	'Public Shared MintValidaCosto As Integer
	'Public Shared GintValidaPrecio As Byte
	'Public Shared GBytListaPreciosMinimo As Byte
	'Public Shared NoCantidadFactor As Byte
	'Public Shared AsignaFactor As Integer


	'Public Shared GStrTransaccion As String
	'Public Shared GStrTercero As String
	'Public Shared GStrBodega As String
	'Public Shared GDatFecha As Date
	'Public Shared GPorDescuento As Double

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PDocumento"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function GetPendienteDocumento(ByVal PDocumento As Long) As Boolean
		Dim Strsql As String
		Dim Cantidad As Long
		Strsql = "Select Count(IntDocumento)"
		Strsql += "from TblPendientes "
		Strsql += "where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
		Strsql += "And IntDocumento = " & PDocumento

		Try
			Cantidad = Cl_VariablesGlobales.RetornaSql(Strsql)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Cantidad = 0
		End Try
		If Cantidad > 0 Then
			Return True
		Else
			Return False
		End If

	End Function


	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PStrTransaccion"></param>
	''' <param name="PintDocumento"></param>
	''' <param name="PbytTipoCartera"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function ActualizaDocValores(ByVal PStrTransaccion As String, ByVal PintDocumento As Long, ByVal PbytTipoCartera As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim PbytValor As Byte
		Dim PbytValDoc As Byte
		Dim PbytSoloTransaccion As Byte
		Dim StrTercero As String
		Dim Strlocal As String
		Dim j As Integer
		StrTercero = Cl_FuncionesBD.GetDocumentoCampoString(PStrTransaccion, PintDocumento, "StrTercero", obj_variables_globales)
		Strlocal = Cl_FuncionesBD.GetDocumentoCampoString(PStrTransaccion, PintDocumento, "StrLocal", obj_variables_globales)

		'PbytSoloTransaccion = EmpresaDocValST(Gintempresa)
		PbytSoloTransaccion = Cl_FuncionesBD.GetEmpresaCampoByte("intDocValSt", obj_variables_globales)

		For j = 1 To 4
			PbytValDoc = j
			'PbytValor = EmpresaDocVal(Gintempresa, PbytValDoc)
			PbytValor = Cl_FuncionesBD.GetEmpresaCampoByte("intDocVal" & j, obj_variables_globales)
			Call ActualizaDocValoresDet(PbytValDoc, PbytValor, PStrTransaccion, PintDocumento, StrTercero, Strlocal, PbytTipoCartera, PbytSoloTransaccion, obj_variables_globales)
		Next j

		Return True
	End Function

	''' <summary>
	''' !!! Referencias: ActualizaDocValores(no es usado)
	''' </summary>
	''' <param name="PbytValDoc"></param>
	''' <param name="PbytValor"></param>
	''' <param name="PStrTransaccion"></param>
	''' <param name="PintDocumento"></param>
	''' <param name="PstrTercero"></param>
	''' <param name="pstrlocal"></param>
	''' <param name="PbytTipoCartera"></param>
	''' <param name="PbytSoloTransaccion"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function ActualizaDocValoresDet(ByVal PbytValDoc As Byte, ByVal PbytValor As Byte, ByVal PStrTransaccion As String, ByVal PintDocumento As Long, ByVal PstrTercero As String, ByVal pstrlocal As String, ByVal PbytTipoCartera As Byte, ByVal PbytSoloTransaccion As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim Strsql As String
		Dim IntValor As Double
		Dim StrTransaccion As String = PStrTransaccion
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual

		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If

		If PbytSoloTransaccion = 0 Then
			StrTransaccion = "*"
		End If

		IntValor = 0
		Select Case PbytValor
			Case 0
				IntValor = IntValor
			Case 1
				IntValor = Cl_FuncionesBD.GetCarteraSaldo(StrTransaccion, 0, "0", PstrTercero, "0", PbytTipoCartera, 1, obj_variables_globales)

			Case 2
				IntValor = Cl_FuncionesBD.GetCarteraSaldo(StrTransaccion, 0, "0", PstrTercero, pstrlocal, PbytTipoCartera, 1, obj_variables_globales)
			Case 3
				IntValor = Cl_FuncionesBD.GetCarteraSaldo(StrTransaccion, 0, "0", PstrTercero, "0", PbytTipoCartera, 2, obj_variables_globales)
			Case 4
				IntValor = Cl_FuncionesBD.GetCarteraSaldo(StrTransaccion, 0, "0", PstrTercero, pstrlocal, PbytTipoCartera, 2, obj_variables_globales)
			Case 5
				IntValor = Cl_FuncionesBD.GetCarteraSaldo(StrTransaccion, 0, "1", PstrTercero, pstrlocal, PbytTipoCartera, 2, obj_variables_globales)
			Case 6
				IntValor = Cl_FuncionesBD.GetCarteraSaldo(StrTransaccion, 0, "2", PstrTercero, pstrlocal, PbytTipoCartera, 2, obj_variables_globales)
			Case 7
				'IntValor = PagosTerceroPeriodo(PstrTercero, pstrlocal, 1, PintTransaccion)
				IntValor = Cl_FuncionesBD.GetPagosDet(StrTransaccion, PstrTercero, "*", obj_variables_globales)
			Case 8
				IntValor = Cl_FuncionesBD.GetPagosDet(StrTransaccion, PstrTercero, pstrlocal, obj_variables_globales)

			Case 9
				'IntValor = DocumentoVrGrabado("TblDetalleDocumentos", PintTransaccion, PintDocumento, 0)
			Case 10
				'IntValor = DocumentoVrExcento("TblDetalleDocumentos", PintTransaccion, PintDocumento, 0)

		End Select
		If PbytValor > 0 Then




			Strsql = "UPDATE TblDocumentos SET IntValor" & PbytValDoc & " = " & IntValor & vbCrLf
			Strsql += "Where IntEmpresa  = " & EmpresaActual & vbCrLf
			Strsql += "And IntTransaccion  = '" & PStrTransaccion & "'" & vbCrLf
			Strsql += "And IntDocumento  = " & PintDocumento & vbCrLf
			If Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales) = "OK" Then
				ActualizaDocValoresDet = True
			End If
		End If
		Return True
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PstrTercero"></param>
	''' <param name="Pbytlocal"></param>
	''' <param name="pstrlocal"></param>
	''' <param name="PintTipoCartera1"></param>
	''' <param name="PbytCapInt"></param>
	''' <param name="PbytSoloTransaccion1"></param>
	''' <param name="PStrTransaccion"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function SaldoInicialTerceroLocal1(ByVal PstrTercero As String, ByVal Pbytlocal As Byte, ByVal pstrlocal As String, ByVal PintTipoCartera1 As Byte, ByVal PbytCapInt As Byte, ByVal PbytSoloTransaccion1 As Byte, ByVal PStrTransaccion As Integer) As Double

		Dim StrSql As String
		StrSql = "SELECT Sum(TblCartera.IntValorInicial) AS SumaDeIntValorSaldo"
		StrSql = StrSql & " FROM TblTransacciones INNER JOIN TblCartera ON (TblTransacciones.IntEmpresa = TblCartera.IntEmpresa) AND (TblTransacciones.IntIdTransaccion = TblCartera.IntTransaccion)"
		If PintTipoCartera1 = 1 Then
			StrSql = StrSql & " WHERE TblTransacciones.IntCxC =1"
		Else
			StrSql = StrSql & " WHERE TblTransacciones.IntCxP =1"
		End If
		StrSql = StrSql & " AND TblCartera.StrTercero ='" & PstrTercero & "'"
		StrSql = StrSql & " AND TblCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
		StrSql = StrSql & " AND TblCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual
		StrSql = StrSql & " AND TblCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual
		If Pbytlocal = 1 Then
			StrSql = StrSql & " AND TblCartera.IntDocRef = '" & pstrlocal & "'"
		End If
		If PbytCapInt = 1 Then
			StrSql = StrSql & " AND TblCartera.IntCuota < '" & 99 & "'"
		End If
		If PbytCapInt = 2 Then
			StrSql = StrSql & " AND TblCartera.IntCuota = '" & 99 & "'"
		End If

		If PbytSoloTransaccion1 = 1 Then
			StrSql = StrSql & " AND TblCartera.Inttransaccion = '" & PStrTransaccion & "'"
		End If


		StrSql = StrSql & " GROUP BY TblCartera.StrTercero"
		Try
			Return Cl_VariablesGlobales.RetornaSql(StrSql)
		Catch ex As Exception
			'Cl_Funciones.DesplegarError(ex)
			Return 0
		End Try



	End Function


	'Public Function SaldoTerceroLocal(ByVal PstrTercero As String, ByVal Pbytlocal As Byte, ByVal pstrlocal As String, ByVal PintTipoCartera As Byte, ByVal PbytSoloTransaccion As Byte, ByVal PintTransaccion As Integer) As Double
	'    Dim LobjDatos1 As ClsDatos
	'    Dim LarrRegistro1()
	'    Dim Strsql As String
	'    LobjDatos1 = New ClsDatos
	'    SaldoTerceroLocal = 0

	'    Strsql = "SELECT Sum(TblCartera.IntValorSaldo) AS SumaDeIntValorSaldo"
	'    Strsql = Strsql & " FROM TblTransacciones INNER JOIN TblCartera ON (TblTransacciones.IntEmpresa = TblCartera.IntEmpresa) AND (TblTransacciones.IntIdTransaccion = TblCartera.IntTransaccion)"
	'    If PintTipoCartera = 1 Then
	'        Strsql = Strsql & " WHERE TblTransacciones.IntCxC =1"
	'    Else
	'        Strsql = Strsql & " WHERE TblTransacciones.IntCxP =1"
	'    End If
	'    Strsql = Strsql & " AND TblCartera.StrTercero ='" & PstrTercero & "'"
	'    Strsql = Strsql & " AND TblCartera.IntEmpresa = " & Gintempresa
	'    Strsql = Strsql & " AND TblCartera.IntAno = " & gIntAno
	'    Strsql = Strsql & " AND TblCartera.IntPeriodo = " & gIntperiodo
	'    If Pbytlocal = 1 Then
	'        Strsql = Strsql & " AND TblCartera.IntDocRef = '" & pstrlocal & "'"
	'    End If
	'    If PbytSoloTransaccion = 1 Then
	'        Strsql = Strsql & " AND TblCartera.Inttransaccion = " & PintTransaccion
	'    End If
	'    Strsql = Strsql & " GROUP BY TblCartera.StrTercero"



	'    If (LobjDatos1.AbrirQ(Strsql, lobjadoconexion, 1) = "0") Then
	'    Else
	'        NoConsulta(Strsql)
	'    End If
	'    If LobjDatos1.NumRegistros > 0 Then
	'        LobjDatos1.Primero()
	'        LobjDatos1.LeerRegistro(LarrRegistro1)
	'        SaldoTerceroLocal = Val(LarrRegistro1(1))
	'    End If
	'    LobjDatos1.Cerrar()
	'    LobjDatos1 = Nothing

	'End Function

	''' <summary>
	''' Valida un descuento
	''' </summary>
	''' <param name="GbytValidaDescuento">???</param>
	''' <param name="PPorcentaje">Porcentaje</param>
	''' <param name="PTercero">Tercero</param>
	''' <param name="PProducto">Producto</param>
	''' <relation>Negocio</relation>
	''' <returns>True si tiene descuento</returns>
	''' <remarks><see>
	'''    Cl_FuncionesBD.GetTerceroCampoDouble
	'''    Cl_FuncionesBD.GetProductoDescuento
	''' </see></remarks>
	Public Shared Function ValidaDescuentoMaximo(ByVal GbytValidaDescuento As Byte, ByVal PPorcentaje As Double, ByVal PTercero As String, ByVal PProducto As String, ByVal PLote As String, ByVal PTransaccion As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim Resultado As Boolean = False
		Dim DescuentoMaximo As Double
		If GbytValidaDescuento = 0 Then
			Return True
		End If
		If PProducto = "0" Then
			Return True
		End If
		If PPorcentaje > 1 Then
			Return False

		End If

		DescuentoMaximo = Cl_FuncionesBD.GetProductoDescuentoMaximo(PTransaccion, PProducto, PLote, obj_variables_globales)

		If DescuentoMaximo = 0 Then
			Return True
		End If

		If DescuentoMaximo >= PPorcentaje Then
			Return True
		End If
		Return False


	End Function

	''' <summary>
	''' !!! Referencias: ValidaCampos(que lo refencia Recalcularvalores(que no es usado))
	''' </summary>
	''' <param name="PTransaccion"></param>
	''' <param name="GBytMensajeMaximo"></param>
	''' <param name="GBytMensajeMinimo"></param>
	''' <param name="MintTipoTransaccion"></param>
	''' <param name="MintControlExistencias"></param>
	''' <param name="MBytManejaEnsamble"></param>
	''' <param name="PProducto"></param>
	''' <param name="PLote"></param>
	''' <param name="PBodega"></param>
	''' <param name="Respuesta"></param>
	''' <param name="PMensaje"></param>
	''' <param name="PCantidad"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function ValidaCantidad(ByVal PTransaccion As String, ByVal GBytMensajeMaximo As Byte, ByVal GBytMensajeMinimo As Byte, ByVal MintTipoTransaccion As Byte, ByVal MintControlExistencias As Byte, ByVal MBytManejaEnsamble As Byte, ByVal PProducto As String, ByVal PUnidad As String, ByVal PLote As String, ByVal PTalla As String, ByVal PColor As String, ByRef PBodega As String, ByRef Respuesta As Byte, ByRef PMensaje As String, ByRef PCantidad As String, ByVal PCantidadMinima As Double, ByVal PstrUbicacion As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Integer
		Dim IntKardex As Byte
		Dim Cantidad As Double
		Dim Saldo As Double
		Cantidad = Val(PCantidad) * Cl_FuncionesBD.GetPresentacionCantidad(PProducto, PUnidad, obj_variables_globales)

		IntKardex = Cl_FuncionesBD.GetProductoCampoByte(PProducto, "IntKardex", obj_variables_globales)


		If IntKardex = 1 Then
			If Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntLote", obj_variables_globales) And (Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntTipoTransaccion", obj_variables_globales) = 20 Or Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntTipoTransaccion", obj_variables_globales) = 4) Then
				Saldo = Cl_FuncionesBD.GetInventarioSaldo(PProducto, PLote, PTalla, PColor, PBodega, PstrUbicacion, True, True, True, True, obj_variables_globales)
			Else
				Saldo = Cl_FuncionesBD.GetInventarioSaldo(PProducto, PLote, PTalla, PColor, PBodega, PstrUbicacion, False, True, True, True, obj_variables_globales)
			End If



			Select Case MintTipoTransaccion
				Case 1
					If GBytMensajeMaximo = 1 Then
						If (Saldo + Cantidad) > Cl_FuncionesBD.GetInventarioMaximo(PProducto, PLote, PBodega, obj_variables_globales) Then
							Respuesta = 1
							PMensaje = "Existencia Por Encima del Máximo" & vbCrLf & vbCrLf

						End If
					End If
				Case 20, 4
					If GBytMensajeMinimo = 1 Then
						If (Saldo - Cantidad) < Cl_FuncionesBD.GetInventarioMinimo(PProducto, PLote, PBodega, obj_variables_globales) Then
							Respuesta = 1
							PMensaje = "Existencia Por debajo del Mínimo" & vbCrLf & vbCrLf
						End If
					End If
			End Select
			If PCantidadMinima > Cantidad And PCantidadMinima <> 0 Then
				Respuesta = 2
				PMensaje = "La cantidad minima debe ser : " & PCantidadMinima & vbCrLf
			End If

			Select Case MintControlExistencias
				Case 1
					If Cantidad > Saldo Then
						'se valida si ya hay bloqueo
						If Respuesta <> 2 Then
							Respuesta = 1
							PMensaje = " Saldo Inexistente"
						Else
							PMensaje += "  Saldo Inexistente"
						End If

					End If
				Case 2
					If Cantidad < 0 Then
					Else
						If Saldo <= 0 Then
							Respuesta = 2
							PMensaje = " Saldo Inexistente"
						Else
							If Cantidad > Saldo Then
								Respuesta = 2
								PMensaje = " Saldo Inexistente"
							End If
						End If
					End If
				Case 3
					Saldo = Saldo - Cl_FuncionesBD.GetSaldoPedidoTotalXProducto(PTransaccion, PProducto, obj_variables_globales)
					If Cantidad < 0 Then
					Else
						If Saldo <= 0 Then
							Respuesta = 2
							PMensaje = "La cantidad mas los pedidos supera el saldo existente" & vbCrLf
							PMensaje = PMensaje & "Producto " & PProducto & vbCrLf
							PMensaje = PMensaje & "Saldo    " & Saldo & vbCrLf
							PMensaje = PMensaje & "Pedido   " & Cantidad & vbCrLf
						Else
							If Cantidad > Saldo Then
								Respuesta = 2
								PMensaje = "La cantidad mas los pedidos supera el saldo existente" & vbCrLf
								PMensaje = PMensaje & "Producto " & PProducto & vbCrLf
								PMensaje = PMensaje & "Saldo    " & Saldo & vbCrLf
								PMensaje = PMensaje & "Pedido   " & Cantidad & vbCrLf
							End If
						End If
					End If
			End Select

		End If
		ValidaCantidad = Respuesta
		If MBytManejaEnsamble Then
			Dim TrEnsamble As String
			Dim EnsambleXBodega As Byte
			Dim TipoEnsamble As Byte
			TrEnsamble = Cl_FuncionesBD.GetTransaccionCampoString(PTransaccion, "IntTrEnsamble", obj_variables_globales)
			EnsambleXBodega = Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntEnsamblexBodega", obj_variables_globales)
			TipoEnsamble = Cl_FuncionesBD.GetTransaccionCampoInteger(PTransaccion, "IntTipoEnsamble", obj_variables_globales)
			ValidaExistenciasEnsamble(TrEnsamble, PProducto, TipoEnsamble, EnsambleXBodega, PBodega, Cantidad, Respuesta, PMensaje, obj_variables_globales)

		End If


	End Function
	''' <summary>
	''' Valida la cantidad del producto tiene el pedido y esta descargando.
	''' </summary>
	''' <param name="PStrTransaccion">Transaccion</param>
	''' <param name="PProducto">Producto</param>
	''' <param name="PLote">Lote</param>
	''' <param name="PTalla">Talla</param>
	''' <param name="PColor">Color</param>
	''' <param name="PBodega">Bodega</param>
	''' <param name="Respuesta">Respuesta</param>
	''' <param name="PCantidad">Cantidad</param>
	''' <param name="PstrTercero"></param>
	''' <param name="PintDocumento"></param>
	''' <returns></returns>
	Public Shared Function ValidaCantidadPedido(ByVal PstrTercero As String, ByVal PStrTransaccion As String, ByVal PintDocumento As Integer, ByVal PProducto As String, ByVal PLote As String, ByVal PTalla As String, ByVal PColor As String, ByRef PBodega As String, ByRef Respuesta As Byte, ByRef PCantidad As String, ByRef PMensaje As String) As Integer
		Dim Saldo As Double

		Saldo = Cl_FuncionesBD.GetSaldoPedidoPorProducto(PProducto, PLote, PTalla, PColor, PBodega, PstrTercero, PStrTransaccion, PintDocumento)

		Select Case Cl_VariablesGlobales.ControlExistenciasPedidos
			Case 1
				If PCantidad > Saldo Then
					Respuesta = 1
					PMensaje = " La cantidad Supera el pedido"
				End If
			Case 2
				'cuando es bloqueo se valida si tiene despachos parciales  para realizar el bloqueo respectivo
				If Cl_VariablesGlobales.PedidoParcial = False Then
					If PCantidad <> Saldo Then
						Respuesta = 2
						PMensaje = " La cantidad es diferente al saldo del pedido"
					End If
				Else
					'si permite despachos parciales solo se valida que la cantidad no sea  superior al saldo
					If PCantidad > 0 Then

						If PCantidad > Saldo Then
							Respuesta = 2
							PMensaje = " La cantidad Supera el pedido"
						End If
					End If
				End If


		End Select


		ValidaCantidadPedido = Respuesta


	End Function

	''' <summary>
	''' !!! Referencias: ValidaCantidad(que lo referencia ValidaCampos(que lo refencia Recalcularvalores(que no es usado))) y XValidaCantidad(que no es usado)
	''' </summary>
	''' <param name="TREnsamble"></param>
	''' <param name="PProducto"></param>
	''' <param name="PEnsambleXBodega"></param>
	''' <param name="Pbodega"></param>
	''' <param name="PCantidad"></param>
	''' <param name="PRespuesta"></param>
	''' <param name="Pmensaje"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Shared Function ValidaExistenciasEnsamble(ByVal TREnsamble As String, ByVal PProducto As String, PTipoEnsamble As Byte, ByVal PEnsambleXBodega As Byte, ByVal Pbodega As String, ByVal PCantidad As Double, ByRef PRespuesta As Byte, ByRef Pmensaje As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim Kardex As Byte
		Dim ControlExistencias As Byte
		Dim StrSql As String
		Dim ProductoPPal As String
		Dim ProductoSec As String
		Dim Cantidad As Double
		Dim CantidadTotal As Double
		Dim PLote As String = "0"
		Dim PTalla As String = "0"
		Dim PColor As String = "0"
		If PRespuesta > 0 Then
			Return True

		End If

		ControlExistencias = Cl_FuncionesBD.GetTransaccionCampoByte(TREnsamble, "intControlExistencias", obj_variables_globales)

		StrSql = "SELECT StrProductoPpal as ProductoPpal" & vbCrLf
		StrSql += ",StrProductoSecundario as ProductoSec" & vbCrLf
		StrSql += ",IntCantidad as Cantidad" & vbCrLf
		StrSql += ",StrBodega as Bodega" & vbCrLf
		StrSql += "From TblEnsamble " & vbCrLf
		StrSql += "Where StrProductoPPal = '" & PProducto & "'" & vbCrLf
		StrSql += "And IntTipo = " & PTipoEnsamble & vbCrLf

		Dim Cmd As New Cl_EjecutarSQL(obj_variables_globales)
		'If Not IsNothing(obj_variables_globales) Then
		'	Cmd.CerrarConexionSQL(obj_variables_globales)
		'	Cmd = New Cl_EjecutarSQL(obj_variables_globales)
		'End If

		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(StrSql, "TB1", True, obj_variables_globales).Tables("TB1")
		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			Try

				ProductoPPal = Lector.Rows(J)("ProductoPpal")
				ProductoSec = Lector.Rows(J)("ProductoSec")
				Cantidad = Lector.Rows(J)("Cantidad")
				If PEnsambleXBodega = 1 Then
					Pbodega = Lector.Rows(J)("Bodega")

				End If
				Kardex = Cl_FuncionesBD.GetProductoCampoByte(ProductoSec, "IntKardex", obj_variables_globales)
				CantidadTotal = PCantidad * Cantidad

				If Kardex = 1 Then
					Select Case ControlExistencias
						Case 1
							If CantidadTotal > Cl_FuncionesBD.GetInventarioSaldo(ProductoSec, PLote, PTalla, PColor, Pbodega, "0", True, True, True, True, obj_variables_globales) Then
								PRespuesta = 1
								Pmensaje = " Saldo Inexistente Producto Ensamble " & ProductoSec

							End If
						Case 2
							If CantidadTotal > Cl_FuncionesBD.GetInventarioSaldo(ProductoSec, PLote, PTalla, PColor, Pbodega, "0", True, True, True, True, obj_variables_globales) Then
								PRespuesta = 2
								Pmensaje = " Saldo Inexistente Producto Ensamble " & ProductoSec

							End If
					End Select
				End If

			Catch ex As Exception

			End Try

		Next J
		Return True

	End Function

	''' <summary>
	''' !!! Referencias: Recalcularvalores(no es usado).
	''' </summary>
	''' <param name="PTercero"></param>
	''' <param name="PProducto"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function DescuentoMaximo(ByVal PTercero As String, ByVal PProducto As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim DescuentoW As Double
		Dim Descuento As Double

		'DescuentoW = Cl_FuncionesBD.GetTerceroCampoDouble(PTercero, "IntDescuento")
		'If DescuentoW > Descuento Then
		'Descuento = DescuentoW

		'End If

		DescuentoW = Cl_FuncionesBD.GetProductoDescuentoMaximo(PProducto, True, True, obj_variables_globales)
		If DescuentoW > Descuento Then
			Descuento = DescuentoW
		End If

		Return Descuento
	End Function


	''' <summary>
	''' Valida el valor unitario de un producto
	''' </summary>
	''' <param name="Producto">Producto</param>
	''' <param name="PBodega">Bodega</param>
	''' <param name="PLote">Lote</param>
	''' <param name="PTransaccion">Transacción</param>
	''' <param name="PTercero">Tercero</param>
	''' <param name="PFecha">Fecha</param>
	''' <param name="PValor">Valor</param>
	''' <param name="PValidaCosto">1 o 2</param>
	''' <param name="PValidaPrecio">1</param>
	''' <param name="GBytListaPreciosMinimo">Parametro de la transacción con el codigo de la lista minima a validar</param>
	''' <param name="Respuesta">Respuesta</param>
	''' <param name="PMensaje">Mensaje</param>
	''' <param name="GBolIvaIncluido">True o False</param>
	''' <param name="ValidacionCostoTransaccion">True o False</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD.GetProductoCampoByte
	'''    Cl_FuncionesBD.ProductoIva
	'''    Cl_FuncionesBD.ProductoImpuesto1
	'''    Cl_FuncionesBD.GetInventarioCosto
	'''    Cl_FuncionesBD.GetProductoPrecio
	''' </see></remarks>
	Public Shared Sub ValidaVrUnitario(ByVal Producto As String, ByVal PBodega As String, ByVal PLote As String, ByVal PTransaccion As String, ByVal PTercero As String, ByVal PVinculado As String, ByVal PFecha As Date, ByVal PValor As Double, ByVal PValidaCosto As Byte, ByVal PValidaPrecio As Byte, ByVal GBytListaPreciosMinimo As Byte, ByRef Respuesta As Byte, ByRef PMensaje As String, ByVal GBolIvaIncluido As Boolean, ByVal BolDescuentaIvaDelvalor As Boolean, ByVal ValidacionCostoTransaccion As Integer, Optional ByVal PValidaPrecioMaximo As Byte = 0, Optional ByVal PListaPreciosMax As Byte = 0, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim IntPorcentaje As Double
		Dim IntPrecioPorcentaje As Double
		Dim IntKardex As Byte
		Dim IntActualiza As Byte = 1
		Dim DecimalesTransaccion As Integer = Cl_FuncionesBD.GetTransaccionCampoInteger(PTransaccion, "IntDecimalesDet ", obj_variables_globales)
		'Se Puso byVal al Valor para que no cambie el vr unitario
		'Frescongeados

		Dim IntFormaCosteo As Byte = Cl_VariablesGlobales.EnsambleRecalculaPrecio

		If Not IsNothing(obj_variables_globales) Then
			IntFormaCosteo = obj_variables_globales.IntFormaCosteo
		End If

		IntKardex = Cl_FuncionesBD.GetProductoCampoByte(Producto, "IntKardex", obj_variables_globales)

		If IntKardex = 1 Then
			If IntActualiza = 1 Then
				If GBolIvaIncluido Then
					'se valida si el valor se debe descontar el iva.
					If BolDescuentaIvaDelvalor Then

						Dim valor As Double
						valor = PValor
						valor = PValor / (1 + Cl_FuncionesBD.ProductoIva(Producto, PTercero, obj_variables_globales) + Cl_FuncionesBD.ProductoImpuesto1(Producto, obj_variables_globales))
						PValor = Decimal.Round(valor, DecimalesTransaccion, MidpointRounding.AwayFromZero)

					End If
				End If

			End If
			'se hace la validacion si el control de costo es alerta o bloqueo.
			Select Case PValidaCosto

				Case 1
					'se valida si el costo se valida mas la rentabilidad
					If ValidacionCostoTransaccion = 0 Then
						If PValor < Cl_FuncionesBD.GetInventarioCosto(Producto, PLote, PBodega, PTransaccion, False, obj_variables_globales) And Respuesta <> 2 Then
							Respuesta = 1
							PMensaje = " Precio por Debajo Del costo"
						End If
					Else
						'se valida si el costo es por divicion o multiplicacion
						If IntFormaCosteo = 0 Then
							IntPorcentaje = (Cl_FuncionesBD.GetProductoCampoDouble(Producto, "IntPorcentaje", obj_variables_globales)) + 1
							IntPrecioPorcentaje = Cl_FuncionesBD.GetInventarioCosto(Producto, PLote, PBodega, PTransaccion, False, obj_variables_globales) * IntPorcentaje
							If PValor < IntPrecioPorcentaje Then
								Respuesta = 1
								PMensaje = " Precio por Debajo Del costo + la rentabilidad"
							End If
						Else
							'si es por divicion
							IntPorcentaje = 1 - (Cl_FuncionesBD.GetProductoCampoDouble(Producto, "IntPorcentaje", obj_variables_globales))
							'se valida que el porcentaje no sea cero
							If IntPorcentaje = 0 Then
								If PValor < Cl_FuncionesBD.GetInventarioCosto(Producto, PLote, PBodega, PTransaccion, False, obj_variables_globales) Then
									Respuesta = 1
									PMensaje = " Precio por Debajo Del costo"
								End If
							Else
								IntPrecioPorcentaje = Cl_FuncionesBD.GetInventarioCosto(Producto, PLote, PBodega, PTransaccion, False, obj_variables_globales) / IntPorcentaje
								If PValor < IntPrecioPorcentaje Then
									Respuesta = 1
									PMensaje = " Precio por Debajo Del costo + la rentabilidad"
								End If
							End If
						End If

					End If

				Case 2
					'se valida si el costo se valida mas la rentabilidad
					If ValidacionCostoTransaccion = 0 Then
						If PValor < Cl_FuncionesBD.GetInventarioCosto(Producto, PLote, PBodega, PTransaccion, False, obj_variables_globales) Then
							Respuesta = 2
							PMensaje = " Precio por Debajo Del costo"
						End If
					Else
						'se valida si el costo es por divicion o multiplicacion
						If IntFormaCosteo = 0 Then
							IntPorcentaje = (Cl_FuncionesBD.GetProductoCampoDouble(Producto, "IntPorcentaje", obj_variables_globales)) + 1
							IntPrecioPorcentaje = Cl_FuncionesBD.GetInventarioCosto(Producto, PLote, PBodega, PTransaccion, False, obj_variables_globales) * IntPorcentaje
							If PValor < IntPrecioPorcentaje Then
								Respuesta = 2
								PMensaje = " Precio por Debajo Del costo + la rentabilidad"
							End If
						Else
							'si es por divicion
							IntPorcentaje = 1 - (Cl_FuncionesBD.GetProductoCampoDouble(Producto, "IntPorcentaje", obj_variables_globales))
							'se valida que el porcentaje no sea cero
							If IntPorcentaje = 0 Then
								If PValor < Cl_FuncionesBD.GetInventarioCosto(Producto, PLote, PBodega, PTransaccion, False, obj_variables_globales) Then
									Respuesta = 2
									PMensaje = " Precio por Debajo Del costo"
								End If
							Else
								IntPrecioPorcentaje = Cl_FuncionesBD.GetInventarioCosto(Producto, PLote, PBodega, PTransaccion, False, obj_variables_globales) / IntPorcentaje
								If PValor < IntPrecioPorcentaje Then
									Respuesta = 2
									PMensaje = " Precio por Debajo Del costo + la rentabilidad"
								End If
							End If
						End If

					End If


			End Select
		End If
		'Se valida si ya hay bloqueo por costo para que se siga con esa restriccion
		If Respuesta <> 2 Then
			If PValidaPrecio = 1 Then
				Dim Precio As Double
				Precio = Cl_FuncionesBD.GetProductoPrecio(PBodega, PTercero, Producto, GBytListaPreciosMinimo, PFecha, PVinculado, obj_variables_globales)

				If GBolIvaIncluido Then
					Dim valor1 As Double
					valor1 = Precio / (1 + Cl_FuncionesBD.ProductoIva(Producto, PTercero, obj_variables_globales) + Cl_FuncionesBD.ProductoImpuesto1(Producto, obj_variables_globales))
					Precio = valor1
					Precio = Decimal.Round(Precio, DecimalesTransaccion, MidpointRounding.AwayFromZero)
					'End If
				End If
				If Val(PValor) < Precio Then
					Respuesta = 2
					PMensaje = "Valor por debajo del precio minimo registrado para este producto."
				End If
			End If
		End If

		If Respuesta <> 2 Then
			If PValidaPrecioMaximo = 1 Then
				Dim Precio As Double
				Precio = Cl_FuncionesBD.GetProductoPrecio(PBodega, PTercero, Producto, PListaPreciosMax, PFecha, PVinculado, obj_variables_globales)

				If GBolIvaIncluido Then
					Dim valor1 As Double
					valor1 = Precio / (1 + Cl_FuncionesBD.ProductoIva(Producto, PTercero, obj_variables_globales) + Cl_FuncionesBD.ProductoImpuesto1(Producto, obj_variables_globales))
					Precio = valor1
					Precio = Decimal.Round(Precio, DecimalesTransaccion, MidpointRounding.AwayFromZero)
					'End If
				End If
				If Val(PValor) > Precio Then
					Respuesta = 2
					PMensaje = "Este valor supera el precio máximo registrado para este producto."
				Else
					Respuesta = 99
				End If

			End If
		End If


	End Sub

	''' <summary>
	''' Proceso para Validar si el documento POS supera las 5 UVT de la Resolucion 1092
	''' </summary>
	''' <param name="PTransaccion"></param>
	''' <param name="PDocumento"></param>
	''' <param name="PMensaje"></param>
	''' <param name="Respuesta"></param>
	Public Shared Sub ValidaTopeUVT(ByVal PTransaccion As String, ByVal PDocumento As Integer, ByRef PMensaje As String, ByRef Respuesta As Byte, Optional ByVal total_pos As Double = 0)

		Dim ValidaTrUvt As Integer = Cl_FuncionesBD.GetTransaccionCampoInteger(PTransaccion, "IntControlUVT")
		Dim total_doc As Double = Cl_FuncionesBD.GetDocumentoCampoDouble(PTransaccion, PDocumento, "IntSubtotal")

		If total_pos > 0 Then
			total_doc = total_pos
		End If

		If total_doc > Cl_VariablesGlobales.ValorUVT * 5 Then
			Respuesta = ValidaTrUvt
			PMensaje = "Total del Documento supera las 5 UVT según Resolución 001092, este Documento debe ser una Factura Electrónica"

		End If


	End Sub

	''' <summary>
	''' Recuepera el valor unitario del producto
	''' </summary>
	''' <param name="PstrBodega">Bodega</param>
	''' <param name="PstrTercero">Tercero</param>
	''' <param name="PstrProducto">Producto</param>
	''' <param name="PstrLote">Lote</param>
	''' <param name="PdatFecha">Fecha</param>
	''' <param name="GintCapturaTotal">parametro de la transacción si Captura el valor Total</param>
	''' <param name="IntValorUnitarioTr">Valor unitario</param>
	''' <param name="GBolIvaIncluido">True o False</param>
	''' <param name="PTransaccion">Transacción</param>
	''' <relation>Negocio</relation>
	''' <returns>Retorna un Double</returns>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	'''    PrecioPorcentaje
	''' </see></remarks>
	Public Shared Function ProductoVrUnitario(ByVal PstrBodega As String, ByVal PstrTercero As String, ByVal PVinculado As String, ByVal PstrProducto As String, ByVal PstrUnidad As String, ByVal PstrLote As String, ByVal PstrTalla As String, ByVal PstrColor As String, ByVal Pintcantidad As Double, ByVal PdatFecha As Date, ByVal GintCapturaTotal As Byte, ByVal IntValorUnitarioTr As Byte, ByVal GBolIvaIncluido As Boolean, ByVal PTransaccion As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		If GintCapturaTotal = 0 Then
			Select Case IntValorUnitarioTr
				Case 0
				Case 1, 3, 6, 8
					Select Case Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntOrigenPrecioUnitario", obj_variables_globales)
						'si el precio es por el producto
						Case 0
							Return Cl_FuncionesBD.GetProductoPrecio(PstrBodega, PstrTercero, PstrProducto, 0, PdatFecha, PVinculado, obj_variables_globales)

						'si el precio es segun la unidad de medida
						Case 1
							Return GetProductoPrecioMenudeo(PstrBodega, PstrTercero, PVinculado, PstrProducto, PdatFecha, PstrUnidad, obj_variables_globales)

						'Segun Cantidad
						Case 2
							Return Cl_FuncionesBD.GetProductoPrecioXCantidad(PstrProducto, Pintcantidad, obj_variables_globales)


						'Se es del Lote
						Case 3
							Return Cl_FuncionesBD.GetProductoPrecioXLote(PstrProducto, PstrLote, PstrTalla, PstrColor, obj_variables_globales)
					End Select
                    If Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntManMenudeo") = False Then
                        Return Cl_FuncionesBD.GetProductoPrecio(PstrBodega, PstrTercero, PstrProducto, 0, PdatFecha, PVinculado)
                    Else
                        Return Cl_FuncionesDoc.GetProductoPrecioMenudeo(PstrBodega, PstrTercero, PVinculado, PstrProducto, PdatFecha, PstrUnidad)
                    End If



                Case 2, 4
                    Return Cl_FuncionesBD.GetInventarioCosto(PstrProducto, PstrLote, PstrBodega, PTransaccion, False, obj_variables_globales)
				Case 5
					Return PrecioPorcentaje(PstrTercero, PVinculado, PstrProducto, PstrLote, PdatFecha, PstrBodega, GBolIvaIncluido, PTransaccion, obj_variables_globales)
			End Select

		End If
		Return 0
	End Function

	''' <summary>
	''' ???
	''' </summary>
	''' <param name="PstrTercero">Tercero</param>
	''' <param name="PstrProducto">Producto</param>
	''' <param name="PstrLote">Lote</param>
	''' <param name="PdatFecha">Fecha</param>
	''' <param name="PstrBodega">Bodega</param>
	''' <param name="GBolIvaIncluido">True o False</param>
	''' <param name="PTransaccion">Transacción</param>
	''' <relation>Negocio</relation>
	''' <returns>Porcentaje</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_FuncionesBD.GetProductoCampoDouble
	'''    Cl_FuncionesBD.GetProductoPrecio
	'''    Cl_FuncionesBD.GetInventarioCosto
	'''    Cl_FuncionesBD.GetProductoUltimoCosto
	'''    Cl_FuncionesBD.ProductoIva
	'''    Cl_FuncionesBD.ProductoImpuesto1
	''' </see></remarks>
	Public Shared Function PrecioPorcentaje(ByVal PstrTercero As String, ByVal PVinculado As String, ByVal PstrProducto As String, ByVal PstrLote As String, ByVal PdatFecha As Date, ByVal PstrBodega As String, ByVal GBolIvaIncluido As Boolean, ByVal PTransaccion As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim IntPorcentaje As Double
		Dim IntPrecioPorcentaje As Double

		Dim IntFormaCosteo As Byte = Cl_VariablesGlobales.IntFormaCosteo
		If Not IsNothing(obj_variables_globales) Then
			IntFormaCosteo = obj_variables_globales.IntFormaCosteo
		End If

		If IntFormaCosteo = 0 Then

			IntPorcentaje = (Cl_FuncionesBD.GetProductoCampoDouble(PstrProducto, "IntPorcentaje", obj_variables_globales)) + 1
			If IntPorcentaje = 1 Then
				'Call PrecioProducto(PstrProducto, GBytManejaFechas, PdatFecha)
				Cl_FuncionesBD.GetProductoPrecio(PstrBodega, PstrTercero, PstrProducto, 0, PdatFecha, PVinculado, obj_variables_globales)
			Else
				'DgrDetalle.Columns(GistrVrUnitario).Text = ValN(ProductoUltimoCosto(DgrDetalle.Columns(GistrProducto).Text)) * IntPorcentaje
				If Len(PstrBodega) > 0 Then
					IntPrecioPorcentaje = Cl_FuncionesBD.GetInventarioCosto(PstrProducto, PstrLote, PstrBodega, PTransaccion, False, obj_variables_globales) * IntPorcentaje
				Else
					IntPrecioPorcentaje = Cl_FuncionesBD.GetProductoUltimoCosto(PstrProducto, obj_variables_globales) * IntPorcentaje
				End If
				If GBolIvaIncluido Then
					IntPrecioPorcentaje = IntPrecioPorcentaje + (IntPrecioPorcentaje * (Cl_FuncionesBD.ProductoIva(PstrProducto, PstrTercero, obj_variables_globales) + Cl_FuncionesBD.ProductoImpuesto1(PstrProducto, obj_variables_globales)))
				End If
			End If
		Else
			IntPorcentaje = 1 - (Cl_FuncionesBD.GetProductoCampoDouble(PstrProducto, "IntPorcentaje", obj_variables_globales))
			If IntPorcentaje = 0 Then
				'Call PrecioProducto(PstrProducto, GBytManejaFechas, PdatFecha)
				Cl_FuncionesBD.GetProductoPrecio(PstrBodega, PstrTercero, PstrProducto, 0, PdatFecha, PVinculado, obj_variables_globales)
			Else
				IntPrecioPorcentaje = Cl_FuncionesBD.GetProductoUltimoCosto(PstrProducto, obj_variables_globales) / IntPorcentaje
				If GBolIvaIncluido Then
					IntPrecioPorcentaje = IntPrecioPorcentaje + (IntPrecioPorcentaje * (Cl_FuncionesBD.ProductoIva(PstrProducto, PstrTercero, obj_variables_globales) + Cl_FuncionesBD.ProductoImpuesto1(PstrProducto, obj_variables_globales)))
				End If
			End If
		End If
		Return IntPrecioPorcentaje
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PDgrDetalle"></param>
	''' <param name="PstrTransaccion"></param>
	''' <param name="PStrTercero"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub Recalcularvalores(ByRef PDgrDetalle As HgiGrid, ByVal PStrTransaccion As String, ByVal PStrTercero As String, ByVal DocumentosG As TblDocumentos, ByVal TransaccionG As TblTransacciones, ByVal BolDocExentoIva As Boolean, ByVal GBolIvaIncluido As Boolean, Optional BolSoloRecalcula As Boolean = False, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim IntCantidad As Decimal
		Dim IntCantidadInv As Decimal
		Dim IntVrUnitario As Decimal
		Dim IntVrTotal As Decimal
		Dim IntBaseAjuste As Integer = 10
		Dim IntVrCosto As Decimal
		Dim IntVrDescuento As Double
		Dim IntPorDescuentoDet As Decimal
		Dim VrImpuesto1 As Decimal = 0
		Dim VrImpuesto2 As Decimal = 0
		'Dim ImpConsumoXVal As Byte
		Dim VrIva As Decimal
		Dim IntFactor As Decimal
		Dim IntFactorW As Decimal = 1
		'Dim IntVrCosto As Double
		Dim Producto As String = ""
		Dim Unidad As String
		Dim Lote As String
		Dim Bodega As String
		Dim Serie As String = ""
		Dim Serie1 As String = ""
		Dim Serie2 As String = ""
		Dim Serie3 As String = ""
		Dim Gratis As Boolean
		Dim IntValorBase As Decimal
		Dim Documento As Long = 0
		Dim VrUVT As Double = 0
		Dim ProductoG As TblProductos = New TblProductos

		Dim Talla As String
		Dim Color As String
		Dim Tercero As String
		Dim Fecha1 As String
		Dim Fecha2 As String
		Dim Dependencia As String
		Dim Vendedor As String
		Dim Sucursal As String
		Dim CCosto As String
		Dim SubCCosto As String
		Dim Descripcion1 As String
		Dim IntBase As String
		Dim Ubicacion As String
		Dim Msg As String
		Dim IntVrMoneda As Integer
		Try
			Dim IdEdicion As Integer = Cl_VariablesGlobales.IdEdicion

			If Not IsNothing(obj_variables_globales) Then
				IdEdicion = obj_variables_globales.IdEdicion
			End If

			With PDgrDetalle.GridView1

				Try
					Producto = .GetRowCellValue(.FocusedRowHandle, "Producto")

					Dim prod_dat As DataTable = Cl_FuncionesBD.GetTabla("TblProductos", Producto, 0, obj_variables_globales)

					ProductoG = prod_dat.DataTableToList(Of ConexionDatosHGInet.TblProductos)().FirstOrDefault()
				Catch ex As Exception
				End Try

				'[767677] Se agrega para que no calcule valores cuando se agrega una nueva fila vacia a la grid
				If IsNothing(Producto) Then
					Exit Sub
				End If

				Lote = .GetRowCellValue(.FocusedRowHandle, "Lote")
				Bodega = .GetRowCellValue(.FocusedRowHandle, "Bodega")

				Try
					Serie = .GetRowCellValue(.FocusedRowHandle, "Serie")
				Catch ex As Exception
				End Try
				Try
					Serie1 = .GetRowCellValue(.FocusedRowHandle, "Serie1")
				Catch ex As Exception
				End Try

				Try
					Serie2 = .GetRowCellValue(.FocusedRowHandle, "Serie2")
				Catch ex As Exception
				End Try

				Try
					Serie3 = .GetRowCellValue(.FocusedRowHandle, "Serie3")
				Catch ex As Exception
				End Try

				Try
					Unidad = .GetRowCellValue(.FocusedRowHandle, "Unidad")
				Catch ex As Exception
					Unidad = ProductoG.StrUnidad 'Cl_FuncionesBD.GetProductoCampoString(Producto, "strUnidad")
				End Try

				Try
					IntCantidad = CDbl(.GetRowCellValue(.FocusedRowHandle, "Cantidad"))
				Catch ex As Exception
					IntCantidad = 0
				End Try
				'se valida si se maneja menudeo para asignar la misma cantidad de inventario
				If TransaccionG.IntManMenudeo = 0 Then
					IntCantidadInv = IntCantidad
				Else
					Try
						IntCantidadInv = CDbl(.GetRowCellValue(.FocusedRowHandle, "CantidadInv"))
						If IntCantidad <> 0 And IntCantidadInv = 0 Then
							IntCantidadInv = IntCantidad * Cl_FuncionesBD.GetPresentacionCantidad(Producto, Unidad, obj_variables_globales)
						End If
					Catch ex As Exception
						IntCantidadInv = IntCantidad
					End Try

				End If

				Try
					If TransaccionG.IntManFactor = 1 Then
						IntFactor = CDbl(.GetRowCellValue(.FocusedRowHandle, "Factor"))
					Else
						IntFactor = 1
					End If

				Catch ex As Exception
					IntFactor = 1
				End Try

				Try
					IntVrUnitario = .GetRowCellValue(.FocusedRowHandle, "VrUnitario")
				Catch ex As Exception
					IntVrUnitario = 0
				End Try

				Try
					IntVrTotal = .GetRowCellValue(.FocusedRowHandle, "Valor")
				Catch ex As Exception
					IntVrTotal = 0
				End Try
				Try
					VrImpuesto1 = .GetRowCellValue(.FocusedRowHandle, "VrImpuesto1")
				Catch ex As Exception
					VrImpuesto1 = 0
				End Try
				Try
					VrImpuesto2 = .GetRowCellValue(.FocusedRowHandle, "VrImpuesto2")
				Catch ex As Exception
					VrImpuesto2 = 0
				End Try
				Try
					VrIva = .GetRowCellValue(.FocusedRowHandle, "VrIva")
				Catch ex As Exception
					VrIva = 0
				End Try

				Try
					IntVrCosto = .GetRowCellValue(.FocusedRowHandle, "VrCosto")
				Catch ex As Exception
					IntVrCosto = 0
				End Try

				Try
					IntVrDescuento = .GetRowCellValue(.FocusedRowHandle, "VrDes")
				Catch ex As Exception
					IntVrDescuento = 0
				End Try

				Try
					IntPorDescuentoDet = .GetRowCellValue(.FocusedRowHandle, "PDes")
					'se redondea a 8 decimales que es los que semanejan en el envio a la DIAN
					IntPorDescuentoDet = Decimal.Round(IntPorDescuentoDet, 8, MidpointRounding.AwayFromZero)
				Catch ex As Exception
					IntPorDescuentoDet = 0
				End Try

				Try
					Gratis = .GetRowCellValue(.FocusedRowHandle, "Gratis")
				Catch ex As Exception
					Gratis = 0
				End Try

				Try
					IntValorBase = .GetRowCellValue(.FocusedRowHandle, "VrBaseImpto")
				Catch ex As Exception
					IntValorBase = 0
				End Try


				If Gratis Then
					.Columns("PDes").OptionsColumn.AllowFocus = False
					IntPorDescuentoDet = 0
					.Columns("VrDes").OptionsColumn.AllowFocus = False
					IntVrDescuento = 0
				End If

				Try
					Documento = .GetRowCellValue(.FocusedRowHandle, "Documento")
				Catch ex As Exception
				End Try
				Try
					Talla = .GetRowCellValue(.FocusedRowHandle, "Talla")
				Catch ex As Exception
					Talla = 0
				End Try

				Try
					Color = .GetRowCellValue(.FocusedRowHandle, "Color")
				Catch ex As Exception
					Color = 0
				End Try

				Try
					Tercero = .GetRowCellValue(.FocusedRowHandle, "Tercero")
				Catch ex As Exception
				End Try

				Try
					Fecha1 = .GetRowCellValue(.FocusedRowHandle, "Fecha1")
				Catch ex As Exception
					Fecha1 = Date.Now()
				End Try

				Try
					Fecha2 = .GetRowCellValue(.FocusedRowHandle, "Fecha2")
				Catch ex As Exception
					Fecha2 = Date.Now()
				End Try

				Try
					Dependencia = .GetRowCellValue(.FocusedRowHandle, "Dependencia")
				Catch ex As Exception
					Dependencia = 0
				End Try

				Try
					Vendedor = .GetRowCellValue(.FocusedRowHandle, "Vendedor")
				Catch ex As Exception
					Vendedor = 0
				End Try

				Try
					Sucursal = .GetRowCellValue(.FocusedRowHandle, "Sucursal")
				Catch ex As Exception
					Sucursal = 0
				End Try

				Try
					CCosto = .GetRowCellValue(.FocusedRowHandle, "CCosto")
				Catch ex As Exception
					CCosto = 0
				End Try

				Try
					SubCCosto = .GetRowCellValue(.FocusedRowHandle, "SubCCosto")
				Catch ex As Exception
					SubCCosto = 0
				End Try

				Try
					Vendedor = .GetRowCellValue(.FocusedRowHandle, "Vendedor")
				Catch ex As Exception
					Vendedor = 0
				End Try

				Try
					Ubicacion = .GetRowCellValue(.FocusedRowHandle, "Ubicacion")
				Catch ex As Exception
					Ubicacion = 0
				End Try

				Try
					IntBase = .GetRowCellValue(.FocusedRowHandle, "VrBaseImpto")
				Catch ex As Exception
					IntBase = 0
				End Try

				Try
					Descripcion1 = .GetRowCellValue(.FocusedRowHandle, "Detalle")
				Catch ex As Exception
				End Try


				Cl_FuncionesBD.GetTblTransaccion_TblDocumento(TransaccionG, DocumentosG, PStrTransaccion, Documento, obj_variables_globales)

				'Se captura el valor de la moneda para el dia del documento
				If DocumentosG.StrMoneda <> "01" And DocumentosG.StrMoneda <> "0" Then
					IntVrMoneda = Cl_FuncionesBD.GetMonedaCambio(DocumentosG.StrMoneda, DocumentosG.DatFecha.Date, True, False, obj_variables_globales)
					If IdEdicion <> 3 Then
						IntVrMoneda = 1
					End If
				Else
					IntVrMoneda = 1

				End If

			End With

			' Se hace cambio en el proceso de recalculo de valores, para que todo se haga desde este metodo.
			CreaDetalleDocumentos(PStrTransaccion, Documento, Producto, Unidad, Lote, Talla, Color, "0", PStrTercero, IntCantidad, IntCantidadInv, IntVrUnitario, Serie, Serie1, Serie2, Serie3, IntFactor, Fecha1, Fecha2, Bodega, False, IntVrDescuento, IntPorDescuentoDet, Dependencia, Vendedor, Sucursal, CCosto, SubCCosto, 0, IntVrCosto, Descripcion1, True, 1, Msg, False, Gratis, IntBase, 0, Ubicacion, False, IntVrMoneda, PDgrDetalle, BolSoloRecalcula, obj_variables_globales, Nothing, IntVrTotal, VrImpuesto2, GBolIvaIncluido)

		Catch ex As Exception
			'Cl_Funciones.DesplegarError(ex)
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try

	End Sub

	Public Shared Function calcularValorIva(ByVal PStrTransaccion As TblTransacciones, ByVal PStrTercero As String, PstrProducto As String, ByVal IntValor As Double, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim VrIva As Double
		Try
			If Cl_FuncionesBD.GetTransaccionIva(PStrTransaccion.IntIdTransaccion, PStrTercero, obj_variables_globales) = 1 Then

				'[764259] Se agrega para controlar la excepcion cuando retorna null
				Try
					VrIva = Cl_FuncionesBD.ProductoIva(PstrProducto, PStrTercero, obj_variables_globales) * (IntValor)
				Catch ex As Exception
					VrIva = 0
				End Try

				If VrIva > 0 Then
					If Cl_FuncionesBD.GetProductoCampoByte(PstrProducto, "IntIvaMonofasico", obj_variables_globales) = 1 Then
						If PStrTransaccion.IntIvaMonofasico = 0 Then
							VrIva = 0
						End If
					End If

				End If
			Else
				VrIva = 0
			End If
		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try
		Return VrIva
	End Function

	Public Shared Function GetVrDescuento(ByVal PValorUnitario As Double, ByVal PCantidad As Double, ByVal PstrTercero As String, ByVal PVinculado As String, PstrProducto As String, ByVal PStrTransaccion As String, PPorDescuentoDoc As Double, PPorDescuentoDet As Double, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim Base As Double
		Dim DescuentoTotal As Double
		Dim AplicacionDes As Byte
		Dim ValDescuento() As Double
		AplicacionDes = Cl_FuncionesBD.GetTransaccionCampoByte(PStrTransaccion, "IntDescuentoAplicacion", obj_variables_globales)
		Try
			DescuentoTotal = ((PValorUnitario * PCantidad) * PPorDescuentoDet)
			If AplicacionDes = 3 Then
				DescuentoTotal = 0
				Dim PorDescuento(0) As Double
				Try

					PorDescuento = Cl_FuncionesBD.HallaPorcentajeDescuentoAplicar(PstrTercero, PVinculado, PstrProducto, PStrTransaccion, PPorDescuentoDoc, PPorDescuentoDet, "", obj_variables_globales)
					ReDim ValDescuento(PorDescuento.Length)
					Dim j As Integer
					Base = PValorUnitario * PCantidad
					For j = 0 To PorDescuento.Length - 1


						ValDescuento(j) = Convert.ToDouble(Base * PorDescuento(j))
						Base = Base - ValDescuento(j)
						DescuentoTotal = DescuentoTotal + ValDescuento(j)



					Next



				Catch ex As Exception

				End Try

			End If


			Return DescuentoTotal
		Catch ex As Exception
			'Cl_Funciones.DesplegarError(ex)
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try
		Return DescuentoTotal
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PDgrDetalle"></param>
	''' <param name="PDescuento"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function SetVrDescuento(ByRef PDgrDetalle As HgiGrid, ByVal PDescuento As Double) As Double

		Try
			With PDgrDetalle.GridView1
				.SetRowCellValue(.FocusedRowHandle, "VrDes", PDescuento)
			End With
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
		Return PDescuento
	End Function

	''' <summary>
	''' Realiza la validacion de campos en la grid del documento.
	''' </summary>
	''' <param name="PDgrDetalle"></param>
	''' <param name="PTransaccion"></param>
	''' <param name="PDocumento"></param>
	''' <param name="GStrTercero"></param>
	''' <param name="PVinculado"></param>
	''' <param name="GStrBodega"></param>
	''' <param name="GDatFecha"></param>
	''' <param name="PstrCampo"></param>
	''' <param name="Respuesta"></param>
	''' <param name="PMensaje"></param>
	''' <param name="PValor"></param>
	''' <param name="PactivarError"></param>
	''' <param name="PValid"></param>
	''' <param name="PCantidadCero"></param>
	''' <param name="GIntPorDescuentoDoc"></param>
	''' <param name="PTransaccionG"></param>
	''' <returns></returns>
	Public Shared Function ValidaCampos(ByRef PDgrDetalle As HgiGrid, ByVal PTransaccion As String, ByVal PDocumento As Integer, ByVal GStrTercero As String, ByVal PVinculado As String, ByVal GStrBodega As String, ByVal GDatFecha As Date, ByRef PstrCampo As String, ByRef Respuesta As Byte, ByRef PMensaje As String, ByRef PValor As String, ByVal PactivarError As Boolean, ByVal PValid As Boolean, ByVal PCantidadCero As Boolean, ByVal GIntPorDescuentoDoc As Double, ByVal PTransaccionG As TblTransacciones, ByRef PDocumentog As TblDocumentos)
		Dim Producto As String = ""
		Dim PUnidad As String = ""
		Dim PBodega As String
		Dim PLote As String = ""
		Dim PTalla As String = ""
		Dim PColor As String = ""
		Dim PUbicacion As String = ""
		Dim Valida As Boolean
		Dim Cantidad As Double
		Dim VrUnitario As Double
		Dim PArchivo As String = ""
		Dim PDocRefD As String = ""
		Dim PIntDocumentoPedido As Integer = 0
		Dim StrCondicion As String = ""
		'Dim ProductoG As TblProductos = New TblProductos
		'If PBytAsumeCantidadUno = 1 Then
		'    PCantidadCero = False

		'End If



		Valida = False
		'PValid = True
		Try



			With PDgrDetalle.GridView1
				Try
					Producto = .GetRowCellValue(.FocusedRowHandle, "Producto")

					'ProductoG = New TblProductos
					'Dim prod_dat As DataTable = Cl_FuncionesBD.GetTabla("TblProductos", Producto)

					'ProductoG = prod_dat.DataTableToList(Of ConexionDatosHGInet.TblProductos)().FirstOrDefault()
				Catch ex As Exception

				End Try
				Try
					PUnidad = .GetRowCellValue(.FocusedRowHandle, "Unidad")
				Catch ex As Exception
					PUnidad = "0"
				End Try
				Try
					PBodega = .GetRowCellValue(.FocusedRowHandle, "Bodega")
				Catch ex As Exception
					PBodega = GStrBodega
				End Try


				Try
					PLote = .GetRowCellValue(.FocusedRowHandle, "Lote")
				Catch ex As Exception
					PLote = "0"
				End Try

				Try
					PTalla = .GetRowCellValue(.FocusedRowHandle, "Talla")
				Catch ex As Exception
					PTalla = "0"
				End Try

				Try
					PColor = .GetRowCellValue(.FocusedRowHandle, "Color")
				Catch ex As Exception
					PColor = "0"
				End Try
				Try
					PUbicacion = .GetRowCellValue(.FocusedRowHandle, "Ubicacion")
				Catch ex As Exception
					PUbicacion = "0"
				End Try
				Try
					PDocRefD = PDocumentog.IntPedido
				Catch ex As Exception
					PDocRefD = 0
				End Try
				Try
					Cantidad = .GetRowCellValue(.FocusedRowHandle, "Cantidad")
				Catch ex As Exception
					Cantidad = 0
				End Try

			End With

			'Se valida que si tenga condicion para que retorne el vl unit correcto
			If String.IsNullOrEmpty(StrCondicion) Then
				StrCondicion = " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrCondicion += " AND IntTransaccion = '" & PTransaccionG.IntTransaccionPedido & "'" & vbCrLf
				StrCondicion += " AND IntDocumento = " & PDocRefD & vbCrLf
				StrCondicion += " AND StrProducto = '" & Producto & "'" & vbCrLf
				'se valida si maneja pedidos por lote
				If Cl_VariablesGlobales.PedidoXLote Then
					StrCondicion += " AND Strlote = '" & PLote & "'" & vbCrLf
				End If
			End If


			Select Case LCase(PstrCampo)
				Case "archivo"
					If File.Exists(PValor) Then
					Else
						Respuesta = 2
						PMensaje = " Archivo no válido "
					End If

				Case "producto"
					With PDgrDetalle.GridView1
						If PValid Then
							'forma.DgrDetalle.SetVrDefectoGrid("Cantidad", 0, True, True)
							Respuesta = 0
							If PValor.Length > 0 Then
								Producto = PValor
							Else
								PValor = Producto
							End If
							If PValor.Length = 0 Then
								PValor = PValor
							End If

							Dim ProductoG As TblProductos = New TblProductos
							'ProductoG = New TblProductos
							Dim prod_dat As DataTable = Cl_FuncionesBD.GetTabla("TblProductos", Producto)

							ProductoG = prod_dat.DataTableToList(Of ConexionDatosHGInet.TblProductos)().FirstOrDefault()

							'If IsNothing(ProductoG)
							'	ProductoG = New TblProductos
							'	Dim prod_dat As DataTable = Cl_FuncionesBD.GetTabla("TblProductos", Producto)

							'	ProductoG = prod_dat.DataTableToList(Of ConexionDatosHGInet.TblProductos)().FirstOrDefault()
							'End If

							'If Producto = PProductoAnt Then
							'PValid = False
							'End If
							'PValid = True
							'se crea la condicion para la consultas de campos en el detalle del documento
							StrCondicion = " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
							StrCondicion += " And IntTransaccion = '" & PTransaccionG.IntTransaccionPedido & "'" & vbCrLf
							StrCondicion += " AND IntDocumento = " & PDocRefD & vbCrLf
							StrCondicion += " AND StrProducto = '" & Producto & "'" & vbCrLf
							'se valida si maneja pedidos por lote
							If Cl_VariablesGlobales.PedidoXLote Then
								StrCondicion += " AND Strlote = '" & PLote & "'" & vbCrLf
							End If
							'se valida si maneja pedidos por talla
							If Cl_VariablesGlobales.PedidoXTalla Then
								StrCondicion += " AND StrTalla = '" & PTalla & "'" & vbCrLf
							End If
							'se valida si maneja pedidos por color
							If Cl_VariablesGlobales.PedidoXColor Then
								StrCondicion += " AND Strcolor= '" & PColor & "'" & vbCrLf
							End If


							If PValid Then
								If Cl_FuncionesBD.GetProductoLineaTercero(Producto, GStrTercero) Then
									Respuesta = 2
									PMensaje = "Producto no permitido para este tercero"

								End If
								If Not IsNothing(ProductoG) Then

									If ProductoG.IntVigente <> 1 Then 'If Cl_FuncionesBD.GetProductoCampoByte(Producto, "IntVigente") <> 1 Then
										Respuesta = 2
										PMensaje = " Producto Inactivo"
									End If
									If Cl_FuncionesBD.GetProductoValida(Producto) = False Then
										Respuesta = 2
										PMensaje = " Producto No Existe"
									End If

								End If

								If Producto = "0" Then
									If Cl_VariablesGlobales.BytPermiteDatoCeroDoc = 0 Then
										Respuesta = 2
										PMensaje = " Producto No Existe"
									End If
								End If
								If Cl_VariablesGlobales.DocControlUbicacion = True Then
									If Cl_FuncionesBD.GetUbicacionCampoInteger(Cl_FuncionesBD.GetMaxMinCampoString(Producto, PBodega, "StrUbicacion"), "IntEstado") = 0 Then
										Respuesta = 2
										PMensaje = "Ubicación Inactiva"
									End If
								End If
								If .Columns("VrUnitario").OptionsColumn.AllowFocus = False Then
									If PUnidad = "0" Then
										PUnidad = ProductoG.StrUnidad 'Cl_FuncionesBD.GetProductoCampoString(Producto, "strUnidad")
									End If
									'se valida si la transaccion maneja pedido y el documento del pedido es difernte de cero para trear el valor unitario del item segun el pedido
									If PTransaccionG.IntPedido And PDocRefD <> 0 Then
										VrUnitario = Cl_FuncionesBD.GetCampoTablaDouble("TblDetalleDocumentos", "IntvalorUnitario", StrCondicion)
										'se valida si el valor unitario es cero para conultar el valor unitario
										If VrUnitario = 0 Then
											VrUnitario = Cl_FuncionesDoc.ProductoVrUnitario(PBodega, GStrTercero, PVinculado, Producto, PUnidad, "0", PTalla, PColor, Cantidad, GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)
										End If
									Else
										VrUnitario = Cl_FuncionesDoc.ProductoVrUnitario(PBodega, GStrTercero, PVinculado, Producto, PUnidad, "0", PTalla, PColor, Cantidad, GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)

									End If

									Cl_FuncionesDoc.ValidaVrUnitario(Producto, PBodega, PLote, PTransaccion, GStrTercero, PVinculado, GDatFecha, VrUnitario, PTransaccionG.IntValidaCosto, PTransaccionG.IntValidaPrecio1, PTransaccionG.IntListaPreciosMinimo, Respuesta, PMensaje, PTransaccionG.IntIvaIncluido, True, PTransaccionG.IntCostoAValidar, Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionG.IntIdTransaccion, "IntValidaPrecioMaximo"), Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionG.IntIdTransaccion, "IntListaPreciosMaximo"))
								End If
								'Valida el mensaje de error del Costo si la respuesta es 0=no controla ó 1=Alertañ
								If Respuesta <= 1 Then
									If Cl_VariablesGlobales.CodProducto <> "0" Then
										Dim Codigo As String = Cl_FuncionesBD.GetLoteCampoEAN(Cl_VariablesGlobales.CodProducto, "StrLote")
										If Len(Codigo) > 0 Then
											PLote = Codigo
										Else
											Codigo = Cl_FuncionesBD.GetLoteCampoSKU(Cl_VariablesGlobales.CodProducto, "StrLote")
											If Len(Codigo) > 0 Then
												PLote = Codigo
											End If
										End If
										Codigo = Cl_FuncionesBD.GetLoteCampoEAN(Cl_VariablesGlobales.CodProducto, "StrTalla")
										If Len(Codigo) > 0 Then
											PTalla = Codigo
										Else
											Codigo = Cl_FuncionesBD.GetLoteCampoSKU(Cl_VariablesGlobales.CodProducto, "StrTalla")
											If Len(Codigo) > 0 Then
												PTalla = Codigo
											End If
										End If
										Codigo = Cl_FuncionesBD.GetLoteCampoEAN(Cl_VariablesGlobales.CodProducto, "StrColor")
										If Len(Codigo) > 0 Then
											PColor = Codigo
										Else
											Codigo = Cl_FuncionesBD.GetLoteCampoSKU(Cl_VariablesGlobales.CodProducto, "StrColor")
											If Len(Codigo) > 0 Then
												PColor = Codigo
											End If
										End If
										.SetRowCellValue(.FocusedRowHandle, "Lote", PLote)
										.SetRowCellValue(.FocusedRowHandle, "Talla", PTalla)
										.SetRowCellValue(.FocusedRowHandle, "Color", PColor)
									End If
									.SetRowCellValue(.FocusedRowHandle, "Producto", Producto)
									.SetRowCellValue(.FocusedRowHandle, "Descripcion", ProductoG.StrDescripcion)
									'.SetRowCellValue(.FocusedRowHandle, "Descripcion", Cl_FuncionesBD.GetProductoCampoString(Producto, "strDescripcion"))
									'se valida si la transaccion tiene activo el campo  de muestra dato3 para que lo consulte
									If PTransaccionG.IntCampoProdDet = 1 Then
										.SetRowCellValue(.FocusedRowHandle, "CampoProd", ProductoG.StrParam3)
										'.SetRowCellValue(.FocusedRowHandle, "CampoProd", Cl_FuncionesBD.GetProductoCampoString(Producto, "StrParam3"))
									End If
									.SetRowCellValue(.FocusedRowHandle, "DocRefD", PDocRefD)
									Select Case PTransaccionG.IntAsignaFactor
										Case 0
										Case 1
											If PDgrDetalle.GridView1.Columns("Factor").Visible Then
												Try
													PDgrDetalle.SetVrDefectoGrid("Factor", Cl_FuncionesBD.GetProductoParametro(Producto, 3), True, True, False)
												Catch ex As Exception
													PDgrDetalle.SetVrDefectoGrid("Factor", 1, True, True, False)
												End Try
											End If
										Case 2
											If PDgrDetalle.GridView1.Columns("Factor").Visible Then
												Try
													PDgrDetalle.SetVrDefectoGrid("Factor", Cl_FuncionesBD.GetLoteCampoDouble(0, Producto, "IntFactor"), True, True, False)
												Catch ex As Exception
													PDgrDetalle.SetVrDefectoGrid("Factor", 1, True, True, False)
												End Try
											End If
									End Select
									PUnidad = ProductoG.StrUnidad 'Cl_FuncionesBD.GetProductoCampoString(Producto, "strUnidad")
									PDgrDetalle.SetVrDefectoGrid("Unidad", PUnidad, True, True, False)
									If PTransaccionG.IntIncrementaSerie = 1 Then
										PDgrDetalle.SetVrDefectoGrid("Serie", .RowCount, False, True, False)
									End If
									If PCantidadCero Then
										'[750744] Se quita validación para que ponga la cantidad en 0 siempre que se cambie el producto.
										'If PDgrDetalle.GridView1.IsNewItemRow(PDgrDetalle.GridView1.FocusedRowHandle) Then
										PDgrDetalle.SetVrDefectoGrid("Cantidad", 0, True, True, False)
									End If
									If .Columns("VrUnitario").OptionsColumn.AllowFocus = False Then
										Try
											If ProductoG.IntActualizaPrecio = 1 Then
												.Columns("VrUnitario").OptionsColumn.AllowFocus = True
											End If
										Catch ex As Exception
											If Cl_FuncionesBD.GetProductoCampoByte(Producto, "IntActualizaPrecio") = 1 Then
												.Columns("VrUnitario").OptionsColumn.AllowFocus = True
											End If
										End Try

									End If
									'se valida si la transaccion maneja pedido y el documento del pedido es difernte de cero para trear el valor unitario del item segun el pedido
									If PTransaccionG.IntPedido And PDocRefD <> 0 Then
										VrUnitario = Cl_FuncionesBD.GetCampoTablaDouble("TblDetalleDocumentos", "IntvalorUnitario", StrCondicion)
										'se valida si el valor unitario es cero para conultar el valor unitario
										If VrUnitario = 0 Then
											VrUnitario = Cl_FuncionesDoc.ProductoVrUnitario(PBodega, GStrTercero, PVinculado, Producto, PUnidad, "0", PTalla, PColor, Cantidad, GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)
										End If
									Else
										VrUnitario = ProductoVrUnitario(PBodega, GStrTercero, PVinculado, Producto, PUnidad, PLote, PTalla, PColor, Cantidad, GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)
									End If

									'Cl_FuncionesDoc.ValidaVrUnitario(Producto, PBodega, PLote, PTransaccion, GStrTercero, GDatFecha, VrUnitario, MintValidaCosto, GintValidaPrecio, GBytListaPreciosMinimo, Respuesta, PMensaje, GBolIvaIncluido)
									'If Respuesta <> 2 Then
									PDgrDetalle.SetVrDefectoGrid("VrUnitario", VrUnitario, True, True, False)
									'End If
									Dim Des As Double
									'Try
									'    Dim Login As New AutenticacionDto
									'    With Login

									'        .IdAplicativo = Cl_VariablesGlobales.IdAplicativo
									'        .IdEdicionFuncion = Cl_VariablesGlobales.IdEdicion
									'        .CodigoCompania = Cl_VariablesGlobales.Compania
									'        .CodigoEmpresa = Cl_VariablesGlobales.EmpresaActual
									'        .Usuario = Cl_VariablesGlobales.Usuario.Usuario
									'        .Clave = Cl_VariablesGlobales.UsuarioPwd
									'    End With
									'    Dim desc1 As New HGInetLibreriaLogicaNegocio.Comunes.LdnDocumentos(Login)
									'    Des = desc1.GetPorcentajeDescuentoAplicar(GStrTercero, Producto, PTransaccion, GIntPorDescuentoDoc)
									'Catch ex As Exception

									'End Try
									'se valida si la transaccion maneja pedido y el documento del pedido es difernte de cero para trear el valor del descuento del item segun el pedido
									If PTransaccionG.IntPedido And PDocRefD <> 0 Then
										'se valida si el producto esta en el documento de pedido.
										If Cl_FuncionesBD.GetDetalledocumentosRegistros(PTransaccionG.IntTransaccionPedido, PDocRefD, "And Strproducto = '" & Producto & "'") > 0 Then
											Des = Cl_FuncionesBD.GetCampoTablaDouble("TblDetalleDocumentos", "IntPorDescuento", StrCondicion)
										Else
											Des = Cl_FuncionesBD.GetPorcentajeDescuentoAplicar(GStrTercero, PVinculado, Producto, PTransaccion, GIntPorDescuentoDoc, 0)
										End If

									Else
										Des = Cl_FuncionesBD.GetPorcentajeDescuentoAplicar(GStrTercero, PVinculado, Producto, PTransaccion, GIntPorDescuentoDoc, 0, PBodega)
									End If

									If Des >= 0 Then
										PDgrDetalle.SetVrDefectoGrid("PDes", Des, True, True, False)
									End If
									If PCantidadCero Then
										PDgrDetalle.SetVrDefectoGrid("Cantidad", 0, False, True, False)
									End If
								End If
							End If
						End If
						'se valida para actualizar los datos de la referencia 1 y 2
						If PTransaccionG.IntReferenciaDatosLote Then
							'Validación de la lista de chequeo
							If PTransaccionG.IntManLista Then
								ActualizaReferenciaDocumento(PTransaccion, PDocumento, Producto, "0", PDocumentog)
							End If

						End If
					End With
				Case "bodegax"

					With PDgrDetalle.GridView1




						If Respuesta = 0 Then

							'se valida si la transaccion maneja pedido y el documento del pedido es difernte de cero para trear el valor unitario del item segun el pedido
							If PTransaccionG.IntPedido And PDocRefD <> 0 Then
								VrUnitario = Cl_FuncionesBD.GetCampoTablaDouble("TblDetalleDocumentos", "IntvalorUnitario", StrCondicion)
								'se valida si el valor unitario es cero para conultar nuevamente.
								If VrUnitario = 0 Then
									VrUnitario = Cl_FuncionesDoc.ProductoVrUnitario(PBodega, GStrTercero, PVinculado, Producto, PUnidad, "0", PTalla, PColor, Cantidad, GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)
								End If
							Else
								VrUnitario = Cl_FuncionesDoc.ProductoVrUnitario(PBodega, GStrTercero, PVinculado, Producto, PUnidad, "0", PTalla, PColor, Cantidad, GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)
							End If

							Cl_FuncionesDoc.ValidaVrUnitario(Producto, PBodega, PLote, PTransaccion, GStrTercero, PVinculado, GDatFecha, VrUnitario, PTransaccionG.IntValidaCosto, PTransaccionG.IntValidaPrecio1, PTransaccionG.IntListaPreciosMinimo, Respuesta, PMensaje, PTransaccionG.IntIvaIncluido, True, PTransaccionG.IntCostoAValidar, Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionG.IntIdTransaccion, "IntValidaPrecioMaximo"), Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionG.IntIdTransaccion, "IntListaPreciosMaximo"))
							If Respuesta <> 2 Then
								PDgrDetalle.SetVrDefectoGrid("VrUnitario", VrUnitario, True, True, False)
							End If






						End If

					End With

				Case "bodega"
					Dim PermisosBodegas As String = "NO"
					Dim BodegasPermitidas As String()

					VrUnitario = Cl_FuncionesDoc.ProductoVrUnitario(PValor, GStrTercero, PVinculado, Producto, PUnidad, PLote, PTalla, PColor, Cantidad, GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)

					PDgrDetalle.SetVrDefectoGrid("VrUnitario", VrUnitario, True, True, False)

					'Se obtienen las bodegas configuradas en permisos extras.
					PermisosBodegas = Cl_Versiones.PermisosExtras(3, 0, 0)

					'[760228] Se agrega para validar que la bodega digitada si este dentro de los permisos
					If PermisosBodegas <> "NO" Then
						'Se llena el array con las bodegas permitadas para el usuario.
						BodegasPermitidas = PermisosBodegas.Replace("'", "").Replace(" ", "").Split(","c)
						'Se valida si la bodega ingresada esta dentro de las permitidas
						If Not BodegasPermitidas.Contains(PValor) Then
							Respuesta = 2
							PMensaje = String.Format("La bodega {0} no tiene permisos.", PValor)

						Else
							Respuesta = 99
						End If
					End If

				Case "detalle"
					If PValor.Contains("'") Then
						Respuesta = 2
						PMensaje = " No se permite la comilla simple."
					End If
					If PValor.Contains(ChrW(31)) Then
						Respuesta = 2
						PMensaje = " No se permite caracter especial."
					End If

				Case "lote"

					If Cl_FuncionesBD.GetLoteCampoString(PValor, Producto, "StrLote") = "" Then
						If MsgBox("Lote No Existe, desea Crearlo ? ", vbYesNo + vbDefaultButton2) = vbYes Then
							Dim Lote As New FrmCreacionLote(Producto, PValor, GDatFecha)
							Lote.ShowDialog()

							If Lote.Cancelar Then
								Respuesta = 2
								PMensaje = " Lote No Existe"
							ElseIf Lote.Grabar Then
								Respuesta = 0
							End If

						Else
							Respuesta = 2
							PMensaje = " Lote No Existe"
						End If


					End If
					If PTransaccionG.IntControlFechaLote = 1 Then
						If Cl_FuncionesBD.GetLoteCampoFecha(PValor, Producto, "DatVencimiento") < GDatFecha Then
							Respuesta = 2
							PMensaje = " Lote Vencido"
						End If
					End If



					If Len(PValor) = 0 Then
						'Respuesta = 2
						'PstrMensaje = " Producto Invalido"
					End If

					If PTransaccionG.IntAsignaFactor = 2 Then
						If PDgrDetalle.GridView1.Columns("Factor").Visible Then
							Try
								PDgrDetalle.SetVrDefectoGrid("Factor", Cl_FuncionesBD.GetLoteCampoDouble(PValor, Producto, "IntFactor"), True, True, False)
							Catch ex As Exception
								PDgrDetalle.SetVrDefectoGrid("Factor", 1, True, True, False)
							End Try
						End If
					End If
					'se valida si la transaccion maneja pedido y el documento del pedido es difernte de cero para trear el valor unitario del item segun el pedido
					If PTransaccionG.IntPedido And PDocRefD <> 0 Then

						VrUnitario = Cl_FuncionesBD.GetCampoTablaDouble("TblDetalleDocumentos", "IntvalorUnitario", StrCondicion)
						'se valida si el valor unitario es cero para conultar nuevamente.
						If VrUnitario = 0 Then
							VrUnitario = ProductoVrUnitario(PBodega, GStrTercero, PVinculado, Producto, PUnidad, PValor, PTalla, PColor, Cantidad, GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)
						End If
					Else
						VrUnitario = ProductoVrUnitario(PBodega, GStrTercero, PVinculado, Producto, PUnidad, PValor, PTalla, PColor, Cantidad, GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)
					End If


					PDgrDetalle.GridView1.SetRowCellValue(PDgrDetalle.GridView1.FocusedRowHandle, "VrUnitario", VrUnitario)
					ValidaVrUnitario(Producto, PBodega, PValor, PTransaccion, GStrTercero, PVinculado, GDatFecha, VrUnitario, PTransaccionG.IntValidaCosto, PTransaccionG.IntValidaPrecio1, PTransaccionG.IntListaPreciosMinimo, Respuesta, PMensaje, PTransaccionG.IntIvaIncluido, True, PTransaccionG.IntCostoAValidar, Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionG.IntIdTransaccion, "IntValidaPrecioMaximo"), Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionG.IntIdTransaccion, "IntListaPreciosMaximo"))
					'se valida para actualizar los datos de la referencia 1 y 2
					If PTransaccionG.IntReferenciaDatosLote Then
						'Validación de la lista de chequeo
						If PTransaccionG.IntManLista Then
							ActualizaReferenciaDocumento(PTransaccion, PDocumento, Producto, PValor, PDocumentog)
						End If

					End If

				Case "talla"
					'se valida si el valor unitario es por cantidad
					If PTransaccionG.IntOrigenPrecioUnitario = 3 Then
						VrUnitario = ProductoVrUnitario(PBodega, GStrTercero, PVinculado, Producto, PUnidad, PLote, PValor, PColor, Cantidad, GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)
						PDgrDetalle.GridView1.SetRowCellValue(PDgrDetalle.GridView1.FocusedRowHandle, "VrUnitario", VrUnitario)
						ValidaVrUnitario(Producto, PBodega, PValor, PTransaccion, GStrTercero, PVinculado, GDatFecha, VrUnitario, PTransaccionG.IntValidaCosto, PTransaccionG.IntValidaPrecio1, PTransaccionG.IntListaPreciosMinimo, Respuesta, PMensaje, PTransaccionG.IntIvaIncluido, True, PTransaccionG.IntCostoAValidar, Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionG.IntIdTransaccion, "IntValidaPrecioMaximo"), Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionG.IntIdTransaccion, "IntListaPreciosMaximo"))

					End If

				Case "color"
					'se valida si el valor unitario es por cantidad
					If PTransaccionG.IntOrigenPrecioUnitario = 3 Then
						VrUnitario = ProductoVrUnitario(PBodega, GStrTercero, PVinculado, Producto, PUnidad, PLote, PTalla, PValor, Cantidad, GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)
						PDgrDetalle.GridView1.SetRowCellValue(PDgrDetalle.GridView1.FocusedRowHandle, "VrUnitario", VrUnitario)
						ValidaVrUnitario(Producto, PBodega, PValor, PTransaccion, GStrTercero, PVinculado, GDatFecha, VrUnitario, PTransaccionG.IntValidaCosto, PTransaccionG.IntValidaPrecio1, PTransaccionG.IntListaPreciosMinimo, Respuesta, PMensaje, PTransaccionG.IntIvaIncluido, True, PTransaccionG.IntCostoAValidar, Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionG.IntIdTransaccion, "IntValidaPrecioMaximo"), Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionG.IntIdTransaccion, "IntListaPreciosMaximo"))

					End If

				Case "serie"
					If Len(StrValidaSerie) > 0 Then
						Dim Valores() As String = StrValidaSerie.Split(",")
						If Cl_FuncionesTexto.ValidaTextoEnArray(PValor, Valores) = False Then
							Respuesta = 2
							PMensaje = "Dato No Válido"
						End If
					End If
				Case "serie1"
					If Len(StrValidaSerie1) > 0 Then
						Dim Valores() As String = StrValidaSerie1.Split(",")
						If Cl_FuncionesTexto.ValidaTextoEnArray(PValor, Valores) = False Then
							Respuesta = 2
							PMensaje = "Dato No Válido"
						End If
					End If
				Case "serie2"
					If Len(StrValidaSerie2) > 0 Then
						Dim Valores() As String = StrValidaSerie2.Split(",")
						If Cl_FuncionesTexto.ValidaTextoEnArray(PValor, Valores) = False Then
							Respuesta = 2
							PMensaje = "Dato No Válido"
						End If
					End If
				Case "serie3"
					If Len(StrValidaSerie3) > 0 Then
						Dim Valores() As String = StrValidaSerie3.Split(",")
						If Cl_FuncionesTexto.ValidaTextoEnArray(PValor, Valores) = False Then
							Respuesta = 2
							PMensaje = "Dato No Válido"
						End If
					End If



				Case "cantidad"
					With PDgrDetalle.GridView1
						PBodega = .GetRowCellValue(.FocusedRowHandle, "Bodega")
					End With
					If PTransaccionG.IntValidaCantidad = 1 Then
						Dim CantidadMinima As Double = PTransaccionG.IntCantidadMinima 'Cl_FuncionesBD.GetTransaccionCampoDouble(PTransaccionG.IntIdTransaccion, "IntCantidadMinima")

						ValidaCantidad(PTransaccion, PTransaccionG.IntMensajeMAx, PTransaccionG.IntMensajeMin, PTransaccionG.IntTipoTransaccion, PTransaccionG.IntControlExistencias, PTransaccionG.IntManEnsamble, Producto, PUnidad, PLote, PTalla, PColor, PBodega, Respuesta, PMensaje, PValor, CantidadMinima, PUbicacion)
					End If
					''se valida si tiene el control de saldo de pedidos  y si la transaccion maneja pedido 
					If Cl_VariablesGlobales.ControlExistenciasPedidos <> 0 And PTransaccionG.IntPedido = 1 And Respuesta = 0 And PDocumentog.IntPedido <> 0 Then

						With PDgrDetalle.GridView1
							PIntDocumentoPedido = .GetRowCellValue(.FocusedRowHandle, "DocRefD")
						End With
						ValidaCantidadPedido(GStrTercero, PTransaccion, PIntDocumentoPedido, Producto, PLote, PTalla, PColor, PBodega, Respuesta, PValor, PMensaje)


					End If

					'se valida si el valor unitario es por cantidad
					If PTransaccionG.IntOrigenPrecioUnitario = 2 Then

						VrUnitario = ProductoVrUnitario(PBodega, GStrTercero, PVinculado, Producto, PUnidad, PLote, PTalla, PColor, PValor, GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)
						PDgrDetalle.GridView1.SetRowCellValue(PDgrDetalle.GridView1.FocusedRowHandle, "VrUnitario", VrUnitario)
						ValidaVrUnitario(Producto, PBodega, PValor, PTransaccion, GStrTercero, PVinculado, GDatFecha, VrUnitario, PTransaccionG.IntValidaCosto, PTransaccionG.IntValidaPrecio1, PTransaccionG.IntListaPreciosMinimo, Respuesta, PMensaje, PTransaccionG.IntIvaIncluido, True, PTransaccionG.IntCostoAValidar, Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionG.IntIdTransaccion, "IntValidaPrecioMaximo"), Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionG.IntIdTransaccion, "IntListaPreciosMaximo"))

					End If

					'se declaran variables para el control del costo
					Dim VrTotal As Double
					Dim VrUnitarioConDescuento As Double
					Dim PorDescuento As Double

					If Respuesta <> 2 Then

						With PDgrDetalle.GridView1
							PorDescuento = .GetRowCellValue(.FocusedRowHandle, "PDes")
							VrTotal = .GetRowCellValue(.FocusedRowHandle, "VrUnitario") * PValor
							PDgrDetalle.GridView1.SetRowCellValue(PDgrDetalle.GridView1.FocusedRowHandle, "Valor", VrTotal)
							Dim VrDescuento As Double
							If PValor <> 0 Then
								VrDescuento = GetVrDescuento((VrTotal / PValor), PValor, GStrTercero, PVinculado, Producto, PTransaccion, GIntPorDescuentoDoc, PorDescuento)
							End If

							VrUnitarioConDescuento = (VrTotal - VrDescuento) / PValor

						End With

					End If

					'Se valida si la transaccion es Precio Producto Fijo para validar el costo desde la cantidad
					If PTransaccionG.IntPrecioUnitario = 3 Then
						'se envia a la funcion para el control del costo
						'Se envia False al final por que el Vlr unit se calcula del total y este no tiene impuestos independiente de la parametrizacion de la transaccion
						ValidaVrUnitario(Producto, PBodega, PLote, PTransaccion, GStrTercero, PVinculado, GDatFecha, VrUnitarioConDescuento, PTransaccionG.IntValidaCosto, PTransaccionG.IntValidaPrecio1, PTransaccionG.IntListaPreciosMinimo, Respuesta, PMensaje, False, True, PTransaccionG.IntCostoAValidar, Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionG.IntIdTransaccion, "IntValidaPrecioMaximo"), Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionG.IntIdTransaccion, "IntListaPreciosMaximo"))
					End If


				Case "vrunitario"
					'ValidaVrUnitario(Producto, PBodega, PValor, Respuesta, PMensaje)
					ValidaVrUnitario(Producto, PBodega, PLote, PTransaccion, GStrTercero, PVinculado, GDatFecha, PValor, PTransaccionG.IntValidaCosto, PTransaccionG.IntValidaPrecio1, PTransaccionG.IntListaPreciosMinimo, Respuesta, PMensaje, PTransaccionG.IntIvaIncluido, True, PTransaccionG.IntCostoAValidar, Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionG.IntIdTransaccion, "IntValidaPrecioMaximo"), Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionG.IntIdTransaccion, "IntListaPreciosMaximo"))

				Case "pdes"

					If ValidaDescuentoMaximo(PTransaccionG.IntValidaPorDescuento, Val(PValor), GStrTercero, Producto, PLote, PTransaccion) = False Then
						Respuesta = 2
						PMensaje = "Descuento Sobrepasa el descuento Maximo"


					Else
						Dim VrTotal As Double
						With PDgrDetalle.GridView1
							VrTotal = .GetRowCellValue(.FocusedRowHandle, "Valor")

						End With

						'se declaran variables para el control del costo
						Dim VrUnitarioConDescuento As Double


						With PDgrDetalle.GridView1
							Cantidad = .GetRowCellValue(.FocusedRowHandle, "Cantidad")
							Dim VrDescuento As Double
							If Cantidad <> 0 Then
								VrDescuento = GetVrDescuento((VrTotal / Cantidad), Cantidad, GStrTercero, PVinculado, Producto, PTransaccion, GIntPorDescuentoDoc, Val(PValor))
							End If

							VrUnitarioConDescuento = (VrTotal - VrDescuento) / Cantidad

						End With
						'se envia la funcion del control del costo
						'Se envia False al final por que el Vlr unit se calcula del total y este no tiene impuestos independiente de la parametrizacion de la transaccion
						ValidaVrUnitario(Producto, PBodega, PLote, PTransaccion, GStrTercero, PVinculado, GDatFecha, VrUnitarioConDescuento, PTransaccionG.IntValidaCosto, PTransaccionG.IntValidaPrecio1, PTransaccionG.IntListaPreciosMinimo, Respuesta, PMensaje, PTransaccionG.IntIvaIncluido, False, PTransaccionG.IntCostoAValidar, Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionG.IntIdTransaccion, "IntValidaPrecioMaximo"), Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionG.IntIdTransaccion, "IntListaPreciosMaximo"))


					End If

				Case "vrdes"
					CalculaPDescuento(PDgrDetalle, PValor)
					Dim PDes As Double
					With PDgrDetalle.GridView1
						Try
							PDes = .GetRowCellValue(.FocusedRowHandle, "PDes")
						Catch ex As Exception
							PDes = 0
						End Try

					End With
					If ValidaDescuentoMaximo(PTransaccionG.IntValidaPorDescuento, PDes, GStrTercero, Producto, PLote, PTransaccion) = False Then
						Respuesta = 2
						PMensaje = "Descuento Sobrepasa el descuento Maximo"
					End If
					'se declararn variables para el control del costo
					Dim VrTotal As Double
					Dim VrUnitarioConDescuento As Double


					With PDgrDetalle.GridView1
						VrTotal = .GetRowCellValue(.FocusedRowHandle, "Valor")
						PValor = VrTotal * PDes
						Cantidad = .GetRowCellValue(.FocusedRowHandle, "Cantidad")
						VrUnitarioConDescuento = (VrTotal - PValor) / Cantidad
						.SetRowCellValue(.FocusedRowHandle, "vrdes", PValor)

					End With
					'se envia a la funcion del control del costo.
					'Se pone False al final por que el Vlr. unit se calcula del total y este no tiene impuestos
					ValidaVrUnitario(Producto, PBodega, PLote, PTransaccion, GStrTercero, PVinculado, GDatFecha, VrUnitarioConDescuento, PTransaccionG.IntValidaCosto, PTransaccionG.IntValidaPrecio1, PTransaccionG.IntListaPreciosMinimo, Respuesta, PMensaje, PTransaccionG.IntIvaIncluido, False, PTransaccionG.IntCostoAValidar, Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionG.IntIdTransaccion, "IntValidaPrecioMaximo"), Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionG.IntIdTransaccion, "IntListaPreciosMaximo"))
				Case "Val"

					'If Val(PStrValor) > 120 Then
					'    Respuesta = False
					'    PstrCondicion = " No debe ser mayor a 120"
					'End If
				Case "unidad"

					Try
						PUnidad = PValor
					Catch ex As Exception
						PUnidad = "0"
					End Try

					'se valida si la transaccion maneja pedido y el documento del pedido es difernte de cero para trear el valor unitario del item segun el pedido
					If PTransaccionG.IntPedido And PDocRefD <> 0 Then
						VrUnitario = Cl_FuncionesBD.GetCampoTablaDouble("TblDetalleDocumentos", "IntvalorUnitario", StrCondicion)
						'se valida si el valor unitario es cero para conultar nuevamente.
						If VrUnitario = 0 Then
							VrUnitario = Cl_FuncionesDoc.ProductoVrUnitario(PBodega, GStrTercero, PVinculado, Producto, PUnidad, "0", PTalla, PColor, Cantidad, GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)
						End If

					Else
						VrUnitario = Cl_FuncionesDoc.ProductoVrUnitario(PBodega, GStrTercero, PVinculado, Producto, PUnidad, "0", PTalla, PColor, Cantidad, GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)
					End If

					'VrUnitario = Cl_FuncionesDoc.GetProductoPrecioMenudeo(PBodega, GStrTercero, Producto, GDatFecha, PValor)
					PDgrDetalle.GridView1.SetRowCellValue(PDgrDetalle.GridView1.FocusedRowHandle, "VrUnitario", VrUnitario)
					ValidaVrUnitario(Producto, PBodega, PLote, PTransaccion, GStrTercero, PVinculado, GDatFecha, VrUnitario, PTransaccionG.IntValidaCosto, PTransaccionG.IntValidaPrecio1, PTransaccionG.IntListaPreciosMinimo, Respuesta, PMensaje, PTransaccionG.IntIvaIncluido, True, PTransaccionG.IntCostoAValidar, Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionG.IntIdTransaccion, "IntValidaPrecioMaximo"), Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionG.IntIdTransaccion, "IntListaPreciosMaximo"))
					If Respuesta <> 2 Then
						PDgrDetalle.SetVrDefectoGrid("VrUnitario", VrUnitario, True, True, False)
					End If
					PDgrDetalle.SetVrDefectoGrid("Cantidad", 0, True, True, False)

			End Select
			'Se valida para que no lo ejecute si es la grid de imagenes
			If PDgrDetalle.Name <> "DgrImagenes" Then
				With PDgrDetalle.GridView1
					If Len(Producto) = 0 Then
						.FocusedColumn = .Columns("Producto")
						Valida = False
						Return Valida
						Exit Function

					End If
				End With
			End If
			If PactivarError Then
				With PDgrDetalle.GridView1
					Select Case Respuesta
						Case 1
							'.SetColumnError(.Columns(PstrCampo), PMensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
							PDgrDetalle.MostrarMensaje(.Columns(PstrCampo), PMensaje, ErrorType.Warning)
						Case 2
							'.SetColumnError(.Columns(PstrCampo), PMensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical)
							PDgrDetalle.MostrarMensaje(.Columns(PstrCampo), PMensaje, ErrorType.Critical)
						Case 0
							'.SetColumnError(.Columns(PstrCampo), "", ErrorType.None)						
						Case 99
							.SetColumnError(.Columns(PstrCampo), "", ErrorType.None)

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
	''' <summary>
	''' !!! Referencias: ValidaCampos(que lo referencia Recalcularvalores(que no es usado))
	''' </summary>
	''' <param name="PDgrDetalle"></param>
	''' <param name="PDescuento"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub CalculaPDescuento(ByRef PDgrDetalle As HgiGrid, ByVal PDescuento As Double)
		Dim IntVrTotal As Double
		Dim IntVrDes As Double
		Dim VIntPdes As Double
		Try

			'With forma.DgrDetalle.GridView1
			'    VIntPdes = .GetRowCellValue(.FocusedRowHandle, "PDes")
			'End With

			'If ValidaDescuento(VIntPdes, forma.Tercero.TxtClave.Text, PProducto) = False Then
			'    Cl_FuncionesForms.MensajeCritico( "Descuento Invalido")
			'    With forma.DgrDetalle.GridView1
			'        .SetRowCellValue(.FocusedRowHandle, "VrDes", 0)
			'        .SetRowCellValue(.FocusedRowHandle, "PDes", 0)
			'    End With

			'End If


			With PDgrDetalle.GridView1
				'IntVrDes = .GetRowCellValue(.FocusedRowHandle, "VrDes")
				IntVrDes = PDescuento

				IntVrTotal = .GetRowCellValue(.FocusedRowHandle, "Valor")
				If IntVrTotal = 0 Then
					VIntPdes = 0
				Else
					VIntPdes = (IntVrDes / IntVrTotal)
					VIntPdes = Decimal.Round(VIntPdes, 8, MidpointRounding.AwayFromZero)
				End If

				.SetRowCellValue(.FocusedRowHandle, "PDes", VIntPdes)

			End With

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub


	''' <summary>
	''' Valida la restricciones del tercero
	''' </summary>
	''' <param name="Tbltercero">Tercero</param>
	''' <param name="TblDependencia">Dependencia</param>
	''' <param name="PTransaccion">Transacciòn</param>
	''' <param name="PFecha">Fecha</param>
	''' <param name="control">Control</param>
	''' <param name="DxErrorProvider2">DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider</param>
	''' <param name="Opcion">Opciòn para la validaciòn del cupo del tercero y saber si es llamado desde el tercero o la dependencia</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function ValidarTercero(ByRef Tbltercero As HgiComboTabla, ByRef TblDependencia As HgiComboTabla, PTransaccion As String, PFecha As Date, ByRef control As BaseEdit, ByRef DxErrorProvider2 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider, Optional ByVal Opcion As Boolean = False, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Integer
		Dim StrMsg As String = ""
		Dim ValorPar As Integer
		DxErrorProvider2.SetError(control, "")
		DxErrorProvider2.SetIconAlignment(control, ErrorIconAlignment.BottomRight)
		Dim busq As Integer = 0
		Dim BolRestriccionTr As Boolean = False
		Dim BolCupoBloq As Boolean = False
		Dim BolNoBloqxCupo As Boolean = Cl_FuncionesBD.GetTerceroCampoByte(Tbltercero.TxtClave.Text, "IntNoBloqueaxCupo", obj_variables_globales)


		Dim TipoRes As Byte
		Dim TipoResAnt As Byte
		TipoRes = 2
		StrMsg = ""

		'Valida restricción por tipo de tercero en la Tr
		ValorPar = Cl_FuncionesBD.GetTipoRestriccionTransaccion(PTransaccion, TipoRes, Tbltercero.TxtClave.Text, obj_variables_globales)

		If ValorPar > busq Then
			busq = ValorPar
			TipoResAnt = TipoRes
		End If

		'Valida restricción por evento en la Tr
		TipoRes = 4
		ValorPar = Cl_FuncionesBD.GetTipoRestriccionTransaccion(PTransaccion, TipoRes, Tbltercero.TxtClave.Text, obj_variables_globales)
		If ValorPar > busq Then
			busq = ValorPar
		Else
			TipoRes = TipoResAnt
		End If



		If busq > 0 Then
			StrMsg = Cl_FuncionesBD.GetMensajeRestriccionTransaccion(PTransaccion, TipoRes, Tbltercero.TxtClave.Text, obj_variables_globales)

			If BolNoBloqxCupo Then
				BolRestriccionTr = True
			End If
		End If




		Try
			ValorPar = Cl_FuncionesBD.ValidaTerceroDiasCartera(Tbltercero.TxtClave.Text, PTransaccion, PFecha, TblDependencia.TxtClave.Text, obj_variables_globales)
		Catch ex As Exception

		End Try

		If ValorPar >= busq Then
			busq = ValorPar
			StrMsg = "Tercero Con Cartera Vencida"
		End If

		Try
			ValorPar = Cl_FuncionesBD.ValidaTerceroCupoCartera(Tbltercero.TxtClave.Text, PTransaccion, PFecha, False, TblDependencia.TxtClave.Text, Opcion, obj_variables_globales)
		Catch ex As Exception

		End Try

		If ValorPar >= busq And BolRestriccionTr = False Then
			StrMsg = "Tercero Sin Cupo de Credito"
			busq = ValorPar
			'Se usa para saber que hay un bloqueo por cupo
			BolCupoBloq = True
		End If

		If BolNoBloqxCupo And busq > 0 Then
			'Se valida si el bloqueo que se esta haciendo es por cupo para que solo alerte
			If BolCupoBloq = True Then
				busq = 1
			End If
		End If

		If busq = 1 Then
			DxErrorProvider2.SetError(control, StrMsg, ErrorType.Warning)
			'control.Focus()

		End If
		ValidarTercero = busq
		If busq = 2 Then
			DxErrorProvider2.SetError(control, StrMsg, ErrorType.Critical)
			control.Focus()

		End If

	End Function


	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="control"></param>
	''' <param name="DxErrorProvider2"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub QuitarAlertas(ByRef control As BaseEdit, ByRef DxErrorProvider2 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider)
		DxErrorProvider2.SetError(control, "")


	End Sub
	Public Shared Sub HabilitaPrecioUnitario(PDgrDetalle As HgiGrid, PintValorUnitarioTr As Byte, Optional ByVal producto As String = "", Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario

		If Not IsNothing(obj_variables_globales) Then
			Usuario = obj_variables_globales.Usuario.Usuario
		End If

		Select Case PintValorUnitarioTr
			Case 0, 3, 4
				'Valida si el producto actualiza precio para no sobre escribir el valor del evento asiginado cuando ingreso el producto.
				If Cl_FuncionesBD.GetProductoCampoByte(producto, "IntActualizaPrecio", obj_variables_globales) = 0 Then
					PDgrDetalle.GridView1.Columns("VrUnitario").OptionsColumn.AllowFocus = False
				End If


			Case 6
				If Cl_Versiones.EsUsuarioAdmin(Usuario, obj_variables_globales) = False Then
					PDgrDetalle.GridView1.Columns("VrUnitario").OptionsColumn.AllowFocus = False

				End If


		End Select
	End Sub
	''' <summary>
	''' Optiene el valor del producto cuando tiene el parametro menudeo activo
	''' </summary>
	''' <param name="PstrBodega">Bodega</param>
	''' <param name="PstrTercero">Tercero</param>
	''' <param name="PstrProducto">Producto</param>
	''' <param name="PdatFecha">Fecha</param>
	''' <param name="PUnidad">Unidad de Medida</param>
	''' <returns>Valor del producto</returns>
	''' <remarks></remarks>
	Public Shared Function GetProductoPrecioMenudeo(ByVal PstrBodega As String, ByVal PstrTercero As String, ByVal PVinculado As String, ByVal PstrProducto As String, ByVal PdatFecha As Date, ByVal PUnidad As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim Lista As Integer = 0
		Dim VPrecio As Double

		Dim EnsambleRecalculaPrecio As Byte = Cl_VariablesGlobales.EnsambleRecalculaPrecio

		If Not IsNothing(obj_variables_globales) Then
			EnsambleRecalculaPrecio = obj_variables_globales.EnsambleRecalculaPrecio
		End If

		Lista = Cl_FuncionesBD.GetTerceroProductoCampo(2, PstrTercero, PstrProducto, PVinculado, obj_variables_globales)

		If Lista = 0 Then
			Lista = Cl_FuncionesBD.GetTerceroListaPrecio(PstrTercero, obj_variables_globales)
		End If
		If Lista = 0 Then
			Lista = Cl_FuncionesBD.GetBodegaListaPrecio(PstrBodega, obj_variables_globales)
		End If

		If Lista = 0 Then
			Lista = 1
		End If

		If Cl_FuncionesBD.TieneEnsambleProducto(PstrProducto, obj_variables_globales) And EnsambleRecalculaPrecio = 1 Then
			VPrecio = GetProductoEnsamblePrecio(PstrProducto, Lista, obj_variables_globales)
		Else
			VPrecio = GetTerceroProductoPrecio(PstrTercero, PstrProducto, obj_variables_globales)
		End If

		If VPrecio = 0 Then
			VPrecio = GetProductoPrecioProducto(PstrProducto, Lista, PdatFecha, PUnidad, obj_variables_globales)
		End If

		Return VPrecio

	End Function

	''' <summary>
	''' Optiene el valor del emsable del ta tabla TBlTblpresentacion
	''' </summary>
	''' <param name="PstrProducto">Producto</param>
	''' <param name="PbytListaPrecio">Número de la lista de precio</param>
	''' <returns>Valor unitario</returns>
	''' <remarks></remarks>
	Public Shared Function GetProductoEnsamblePrecio(ByVal PstrProducto As String, ByVal PbytListaPrecio As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim Strsql As String
		Dim Cmd As Cl_EjecutarSQL
		Dim Lector As DataTable
		Dim PrTotal As Double
		Dim Cantidad As Double
		Dim Precio As Double
		Strsql = "SELECT Tblpresentacion.StrProducto as Producto" & vbCrLf
		Strsql += ",TblEnsamble.IntCantidad as Cantidad" & vbCrLf
		Strsql += ",Tblpresentacion.IntPrecio" & PbytListaPrecio & " as Precio " & vbCrLf
		Strsql += "FROM Tblpresentacion" & vbCrLf
		Strsql += "INNER JOIN TblEnsamble ON Tblpresentacion.StrProducto = TblEnsamble.StrProductoSecundario" & vbCrLf
		Strsql += "INNER JOIN TblProductos on TblProductos.strunidad = Tblpresentacion.strunidad AND TblProductos.StrIdProducto = TblEnsamble.StrProductoSecundario" & vbCrLf
		Strsql += "WHERE TblEnsamble.StrProductoPPal='" & PstrProducto & "'" & vbCrLf

		PrTotal = 0


		Cmd = New Cl_EjecutarSQL(1)
		If Not IsNothing(obj_variables_globales) Then
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
		End If

		Lector = New DataTable
		Lector = Cmd.SelectSql(Strsql, obj_variables_globales)

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			Cantidad = Lector.Rows(J)("Cantidad")
			Precio = Lector.Rows(J)("Precio")
			PrTotal = PrTotal + (Cantidad * Precio)

		Next J
		Return PrTotal

	End Function

	''' <summary>
	''' toma el valor de la lista de precio del tercero
	''' </summary>
	''' <param name="PstrTercero">Tercero</param>
	''' <param name="PstrProducto">Producto</param>
	''' <returns>Valor Unitario</returns>
	''' <remarks></remarks>
	Public Shared Function GetTerceroProductoPrecio(ByVal PstrTercero As String, ByVal PstrProducto As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim Strsql As String
		Strsql = "select intprecio" & vbCrLf
		Strsql += "from TblProductosTercero" & vbCrLf
		Strsql += "where StrTercero = '" & PstrTercero & "'" & vbCrLf
		Strsql += "And StrProducto = '" & PstrProducto & "'" & vbCrLf
		Try
			Return Cl_VariablesGlobales.RetornaSql(Strsql, True, obj_variables_globales)
		Catch ex As Exception
			Return 0
		End Try

	End Function
	''' <summary>
	''' Optiene el valor del produto teniendo en cuenta la unidad de medida
	''' </summary>
	''' <param name="PstrProducto">Producto</param>
	''' <param name="PbytLista">Número de la lista de precio</param>
	''' <param name="PdatFecha">Fecha</param>
	''' <param name="PUnidad">Unidad de medida</param>
	''' <returns>Valor Unitario</returns>
	''' <remarks></remarks>
	Public Shared Function GetProductoPrecioProducto(ByVal PstrProducto As String, ByVal PbytLista As Byte, ByVal PdatFecha As Date, ByVal PUnidad As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim Strsql As String
		Dim VPrecio As Double

		If PbytLista = 0 Then
			PbytLista = 1
		End If
		Strsql = "Select Tblpresentacion.intprecio" & PbytLista & vbCrLf
		Strsql += "From Tblpresentacion" & vbCrLf
		If PUnidad = "" Then
			Strsql += "INNER JOIN TblProductos ON TblProductos.stridproducto = Tblpresentacion.strproducto AND TblProductos.strunidad = Tblpresentacion.strunidad" & vbCrLf
		End If
		Strsql += "Where StrProducto = '" & PstrProducto & "'"
		If PUnidad <> "" Then
			Strsql += "And StrUnidad='" & PUnidad & "'" & vbCrLf
		End If
		VPrecio = Cl_VariablesGlobales.RetornaSql(Strsql, True, obj_variables_globales)

		Return VPrecio
	End Function
	Public Shared Function GetProductoVrUnitario(ByVal PstrBodega As String, ByVal PstrTercero As String, ByVal PstrProducto As String, ByVal PdatFecha As Date, ByVal PUnidad As String, Lista As Integer) As Double
		Dim VPrecio As Double



		If Cl_FuncionesBD.TieneEnsambleProducto(PstrProducto) And Cl_VariablesGlobales.EnsambleRecalculaPrecio = 1 Then
			VPrecio = GetProductoEnsamblePrecio(PstrProducto, Lista)
		Else
			VPrecio = GetTerceroProductoPrecio(PstrTercero, PstrProducto)
		End If

		If VPrecio = 0 Then
			VPrecio = GetProductoPrecioProducto(PstrProducto, Lista, PdatFecha, PUnidad)
		End If

		GetProductoVrUnitario = VPrecio

	End Function
	Public Shared Function ValidaPago(ByVal PTransaccion As String, ByVal PDocumento As Long, PBytPuntodeVenta As Byte, PCartera As Boolean, PTotal As Double, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing, Optional pMensaje As Boolean = True) As Boolean
		Dim Retorna As Boolean = True
		If PBytPuntodeVenta = 1 Then
			If PCartera = False Then
				If Cl_FuncionesBD.GetDocumentoPagoRegistros(PTransaccion, PDocumento, obj_variables_globales) = 0 Then
					'If Cl_FuncionesBD.GetDocumentoNeto(PTransaccion, PDocumento) <> 0 Then
					If PTotal <> 0 Then

						If pMensaje Then
							Cl_Funciones.PararBarraProgreso()
							Cl_FuncionesForms.MensajeCritico("Documento Sin Pago")
						End If
						Retorna = False
					End If

				Else

					If Cl_FuncionesBD.GetDocumentoPagoValor(PTransaccion, PDocumento, obj_variables_globales) < Cl_FuncionesBD.GetDocumentoNeto(PTransaccion, PDocumento, obj_variables_globales) Then
						If pMensaje Then
							Cl_Funciones.PararBarraProgreso()
							Cl_FuncionesForms.MensajeCritico("Documento No cancelado en su totalidad", obj_variables_globales)
						End If
						Retorna = False
					End If
				End If

			End If

		End If
		Return Retorna
	End Function

	Public Shared Function ValidaRangoFactura1(ByVal PTransaccion As String, ByVal PDocumento As Long, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim MIntRangoInicial As Long
		Dim MIntRangoFinal As Long
		Dim MIntAvisoRango As Integer
		Dim MIntAvisoRangoDias As Integer
		Dim Retorna As Boolean = True
		Dim MDatRangoFechaVence As Date
		Dim a As Long

		Try
			MIntAvisoRango = Cl_FuncionesBD.GetTransaccionCampoInteger(PTransaccion, "IntAvisoRango", obj_variables_globales)
			MIntAvisoRangoDias = Cl_FuncionesBD.GetTransaccionCampoInteger(PTransaccion, "IntAvisoRangoDias", obj_variables_globales)
			MDatRangoFechaVence = Cl_FuncionesBD.GetTransaccionCampoDate(PTransaccion, "DatFechaResol", obj_variables_globales)
			MIntRangoInicial = Cl_FuncionesBD.GetTransaccionCampoLong(PTransaccion, "IntDocI", obj_variables_globales)
			MIntRangoFinal = Cl_FuncionesBD.GetTransaccionCampoLong(PTransaccion, "IntDocF", obj_variables_globales)

			Cl_Funciones.PararBarraProgreso()
			If Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntControlRangos", obj_variables_globales) = 1 Then
				If PDocumento < MIntRangoInicial Or PDocumento > MIntRangoFinal Then
					Cl_FuncionesForms.MensajeCritico("Documento No esta dentro del Rango Permitido", obj_variables_globales)
					Retorna = False
					Return Retorna
				End If
				a = MIntRangoFinal - PDocumento
				If a <= MIntAvisoRango Then
					Cl_FuncionesForms.MensajeAdvierte("Solo le quedan " & a & " Documentos Disponibles de la Resolución Actual", obj_variables_globales)
					Retorna = True
				End If
				a = Cl_FuncionesFecha.DiasEntreFechas(Date.Now.Date, MDatRangoFechaVence, 0)
				If a > 0 And a <= MIntAvisoRangoDias Then
					Cl_FuncionesForms.MensajeAdvierte("Solo le quedan " & a & " Dias Disponibles de la Resolución Actual", obj_variables_globales)
					Retorna = True
				End If
				If a < 0 Then
					Cl_FuncionesForms.MensajeCritico("Resolución Vencida", obj_variables_globales)
					Retorna = False
				End If
				Return Retorna
			End If


		Catch ex As Exception
			Throw ex
		End Try
		Return Retorna
	End Function
	''' <summary>
	''' recalcula el valortotal del detalle validadon los impuestos incluidos
	''' </summary>
	''' <param name="GBolIvaIncluido">parametro de la transaccion si tiene iva incluido</param>
	''' <param name="PStrTransaccion">codigo de la transaccion</param>
	''' <param name="PStrTercero">tercero del documento</param>
	''' <param name="producto">codigo del producto</param>
	''' <param name="Restaporcentaje">porcentaje que se calcula segun los impuestos que tenga el producto</param>
	''' <param name="VrImpConsumo">valor del impuesto al consumo</param>
	''' <param name="RestaValor">valor a restar segun los impuestos incluidos</param>
	''' <param name="FactorFactor">parametro de la transaccion si maneja factor</param>
	''' <param name="IntCantidadInv">cantidad que afectara en el inventario</param>
	''' <param name="IntCantidad">cantidad que se muestra en el documento</param>
	''' <param name="IntVrUnitario">valor unitario</param>
	''' <param name="IntVrTotal">valor total  del detalle, sin impuestos</param>
	''' <param name="IntFactorW">si tiene el parametro de no cantidad factor es 1, sino la el factor</param>
	''' <param name="IntFactor">Cantidad factor</param>
	''' <param name="Unidad">unidad del produto</param>
	''' <param name="ValidaFactor">indica si la transaccion tiene activa IntValidaCantidadFactor</param>
	''' <param name="PDecimalesDetTr">indica los decimales de la transaccion tiene activados en el detalle</param>
	''' <remarks></remarks>
	Public Shared Sub CalculaValorTotalDetalle(ByVal GBolIvaIncluido As Boolean, ByVal PStrTransaccion As TblTransacciones, ByVal PStrTercero As String, ByVal producto As String, ByRef Restaporcentaje As Double, ByRef VrImpConsumo As Double, ByRef RestaValor As Double, ByVal FactorFactor As Double, ByRef IntCantidadInv As Decimal, ByRef IntCantidad As Decimal, ByRef IntVrUnitario As Decimal, ByRef IntVrTotal As Decimal, ByRef IntFactorW As Decimal, ByRef IntFactor As Decimal, ByVal Unidad As String, ByVal ValidaFactor As Byte, ByVal PDecimalesDetTr As Byte, Optional ByVal IntCantidadW As Decimal = 0, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Try
			'se valida que el documento no sea una compra electronica para que recalcule
			If PStrTransaccion.IntTipoDocumentoElectronico <> 6 Then
				Dim IntValorunitariosinIva As Double = 0
				If GBolIvaIncluido Then
					If Cl_FuncionesBD.GetTransaccionIva(PStrTransaccion.IntIdTransaccion, PStrTercero, obj_variables_globales) = 1 Then
						If Cl_FuncionesBD.GetProductoCampoByte(producto, "IntIvaMonofasico", obj_variables_globales) = 1 Then
							If PStrTransaccion.IntIvaMonofasico = 0 Then

								Restaporcentaje = 0
							Else
								Restaporcentaje = Restaporcentaje + Cl_FuncionesBD.ProductoIva(producto, PStrTercero, obj_variables_globales)
							End If
						Else
							Restaporcentaje = Restaporcentaje + Cl_FuncionesBD.ProductoIva(producto, PStrTercero, obj_variables_globales)
						End If
					End If
					If VrImpConsumo = 0 Then
						'se valida si la transccion tien impuesto1
						If PStrTransaccion.IntManImpuesto1 = 1 Then
							Restaporcentaje = Restaporcentaje + Cl_FuncionesBD.ProductoImpuesto1(producto, obj_variables_globales)
						End If
					Else
						RestaValor = VrImpConsumo


					End If

					If VrImpConsumo = 0 Then
						'se valida si la transccion tien impuesto1
						If PStrTransaccion.IntManImpuesto2 = 1 Then
							Restaporcentaje = Restaporcentaje + Cl_FuncionesBD.ProductoImpuesto2(producto, obj_variables_globales)
						End If
					Else
						RestaValor = VrImpConsumo


					End If

				End If


				If FactorFactor = 0 Then
					'se valida si se maneja menudeo para asignar la misma cantidad de inventario
					If PStrTransaccion.IntManMenudeo = 0 Then
						IntCantidadInv = IntCantidad
					Else
						IntCantidadInv = IntCantidad * Cl_FuncionesBD.GetPresentacionCantidad(producto, Unidad, obj_variables_globales)
					End If

					'Cambiar por PStrTransaccionG
					If Cl_FuncionesBD.GetTransaccionCampoByte(PStrTransaccion.IntIdTransaccion, "IntCantidadxFactor", obj_variables_globales) And PStrTransaccion.IntCalculoFactor = 1 Then
						IntVrTotal = ((IntCantidadW * IntVrUnitario * IntFactorW) - RestaValor) / (1 + Restaporcentaje)
					Else
						IntVrTotal = ((IntCantidad * IntVrUnitario * IntFactorW) - RestaValor) / (1 + Restaporcentaje)
					End If
				Else
					IntCantidadInv = IntCantidad - (FactorFactor * IntFactor)
					IntVrTotal = ((IntCantidadInv * IntVrUnitario * IntFactorW) - RestaValor) / (1 + Restaporcentaje)
				End If




				'Valida el parametro de la transacción 
				If ValidaFactor = 1 Then
					If IntFactor <> 0 Then
						IntVrTotal = (IntFactor * IntVrUnitario)
					Else
						IntVrTotal = (IntCantidad * IntVrUnitario)
					End If
				End If

				IntVrTotal = Decimal.Round(IntVrTotal, PDecimalesDetTr, MidpointRounding.AwayFromZero)
				'se valida si es un documento electronico para realziar el recalculo del valor unitario y total.
				If PStrTransaccion.IntTipoDocumentoElectronico <> 0 Then
					'se valida si la transaccion tiene el parametro de valida factor, para que la cantidad sea el factor y con base en este se hagan los calculos
					If ValidaFactor = 1 Then
						If IntFactor <> 0 Then
							IntValorunitariosinIva = Decimal.Round(IntVrTotal / IntFactor, PDecimalesDetTr, MidpointRounding.AwayFromZero)
							IntVrTotal = IntValorunitariosinIva * IntFactor
							IntVrTotal = Decimal.Round((IntVrTotal), PDecimalesDetTr, MidpointRounding.AwayFromZero)
						Else
							If IntCantidad <> 0 Then
								IntValorunitariosinIva = Decimal.Round(IntVrTotal / IntCantidad, PDecimalesDetTr, MidpointRounding.AwayFromZero)
								IntVrTotal = IntValorunitariosinIva * IntCantidad
								IntVrTotal = Decimal.Round((IntVrTotal), PDecimalesDetTr, MidpointRounding.AwayFromZero)
							End If
						End If

					Else
						'se valida si la cantidad es diferente de cero
						If IntCantidad <> 0 Then
							IntValorunitariosinIva = Decimal.Round(IntVrTotal / IntCantidad, PDecimalesDetTr, MidpointRounding.AwayFromZero)
							IntVrTotal = IntValorunitariosinIva * IntCantidad
							IntVrTotal = Decimal.Round((IntVrTotal), PDecimalesDetTr, MidpointRounding.AwayFromZero)
						End If
					End If
				End If
			End If



		Catch ex As Exception
			Throw ex
		End Try


	End Sub
	''' <summary>
	''' Realiza la validaciòn de porcentaje màximo para el valor 1
	''' </summary>
	''' <param name="PStrTransaccion">Transaccion</param>
	''' <param name="SubTotal">SubTotal</param>
	''' <param name="Valor1">Valor1</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function ValidarPorcentajeValor1(ByVal PStrTransaccion As String, ByVal SubTotal As Double, ByVal Valor1 As Double, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim respuesta As Boolean = False
		Dim porcentaje As Double = 0
		Dim pormaximo As Double = 0
		Dim DecimalesValorAdmTot As Byte = Cl_VariablesGlobales.DecimalesValorAdmTot

		If Not IsNothing(obj_variables_globales) Then
			DecimalesValorAdmTot = obj_variables_globales.DecimalesValorAdmTot
		End If

		If Cl_FuncionesBD.GetTransaccionCampoByte(PStrTransaccion, "IntPorMaximo", obj_variables_globales) Then

			pormaximo = Cl_FuncionesBD.GetTransaccionCampoDouble(PStrTransaccion, "IntPorValParametro1", obj_variables_globales)

			porcentaje = Math.Round((CDbl((Valor1 * 100) / SubTotal) / 100), 4)
			If Math.Round((SubTotal * pormaximo), DecimalesValorAdmTot) = Valor1 Then
				respuesta = False
			Else
				If porcentaje > pormaximo Then
					respuesta = True
				Else
					respuesta = False
				End If
			End If
		Else
			respuesta = False
		End If


		Return respuesta
	End Function

	''' <summary>
	''' actualiza la referencia 1 y 2 del documento con los dias parametrizados en el lote
	''' </summary>
	''' <param name="Pstrtransaccion"></param>
	''' <param name="PDocumento"></param>
	''' <param name="PstrProducto"></param>
	''' <param name="PstrLote"></param>
	''' <param name="PDocumentoG"></param>
	Public Shared Sub ActualizaReferenciaDocumento(ByVal Pstrtransaccion As String, ByVal PDocumento As Integer, PstrProducto As String, PstrLote As String, ByRef PDocumentoG As TblDocumentos)
		Dim strcondicion As String

		If Cl_FuncionesBD.GetProductoCampoByte(PstrProducto, "IntListaChequeo") Then

			strcondicion = " Where StrProducto = '" & PstrProducto & "'" & vbCrLf
			strcondicion += " And Strlote = '" & PstrLote & "'" & vbCrLf
			'se actualzai en el docuemnto los dias con los dias consultados
			PDocumentoG.StrReferencia1 = Cl_FuncionesBD.GetCampoTablaDouble("TblLotes", "IntCotizacion", strcondicion)

			'se actualzai en el docuemnto los dias con los dias consultados
			PDocumentoG.StrReferencia2 = Cl_FuncionesBD.GetCampoTablaDouble("TblLotes", "IntProceso", strcondicion)


		End If
	End Sub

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
    ''' <param name="PActualizaPrecio0">no se usa en la funcion</param>
    ''' <param name="PMensaje"></param>
    ''' <param name="PmensajeRet">almacena la respuesta de la ejecucion</param>
    ''' <param name="PPedido">Indica si el detale que se esta insertando es desde el pedido</param>
    ''' <param name="ConvierteFE">Indica si es el detalle de un documento que era POS y lo convertieron a FE</param>
    ''' <param name="PDgrDetalle">Grid donde se actualizan los datos luego de recalcularlos (Solo para ERP)</param>
    ''' <param name="SoloRecalcula">Indica si se desea solo recalcular el detalle sin insertarlo en la base de datos. True para solo recalcular, False para insertar el detalle en la base de datos.</param>
    ''' <param name="IvaIncluidoDoc">Valor correspondiente al check IvaIncluido del documento</param>
    ''' <returns>Retorna verdadero si se crea correctamente el detalle del documento, de lo contrario, falso.</returns>

    Public Shared Function CreaDetalleDocumentos(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PProducto As String, ByVal PStrUnidad As String, ByVal PLote As String, ByVal PTalla As String, ByVal PColor As String, ByVal PstrDocRefD As String, ByVal PstrTercero1 As String, ByVal PintCantidad As Double, ByVal PintCantidadInv As Double, ByVal PintPrecio1 As Double, ByVal PstrSerie As String, ByVal PstrSerie1 As String, ByVal PstrSerie2 As String, ByVal PstrSerie3 As String, ByVal PintFactor As Double, ByVal PDatFecha1 As Date, ByVal PDatFecha2 As Date, ByVal PstrBodega As String, ByVal PDescuentoTercero As Boolean, ByVal PDescuentoU As Double, ByVal PPorDescuento As Double, ByVal PStrDependencia As String, ByVal PVendedor As String, ByVal PSucursal As String, ByVal PCCosto As String, ByVal PSubCCosto As String, ByVal PTipo As Byte, ByVal PintValorCosto As Double, ByVal PDescripcion1 As String, ByVal PActualizaPrecio0 As Boolean, ByVal PMensaje As Byte, ByRef PmensajeRet As String, Optional ByVal PPedido As Boolean = False, Optional ByVal PGratis As Boolean = False, Optional ByVal PValorBaseImpuesto As Double = 0, Optional ByVal IntValRteFuente As Double = 0, Optional ByVal StrUbicacion As String = "0", Optional ByVal ConvierteFE As Boolean = False, Optional ByVal PintValorMoneda As Double = 1, Optional PDgrDetalle As HgiGrid = Nothing, Optional SoloRecalcula As Boolean = False, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing, Optional ByVal IdSeguridadDet As String = Nothing, Optional ByVal ValorTotal As Double = 0, Optional ByVal ValorImpuesto2 As Double = 0, Optional IvaIncluidoDoc As Boolean = False) As Boolean
        Dim Strsql As String
        Dim MIntIva As Double
        Dim MIntImpuesto1A As Double
        Dim MIntImpuesto2A As Double
        Dim MintVrTotal As Double
        'Dim mstrUnidad1 As String
        Dim PintSaldo As Double
        Dim ControlExistencias As Byte
        Dim MintPorDescuento As Double
        Dim MintValDescuento As Double
        Dim DecimalesDetTr As Byte
        Dim PintVUSaldoF As Double
        Dim TransaccionG As TblTransacciones
        Dim PstrTerceroDocumento As String = ""
        Dim RestaValor As Double
        Dim IntFactorW As Decimal = 1
        Dim Cmd As Cl_EjecutarSQL
        Dim Lector As DataTable = New DataTable()
        Dim IntCantidadw As Decimal
        Dim IntBaseAjuste As Integer = 10
        Dim IntVrSubTotal As Decimal
        Dim VrIvaC As Decimal
        Dim VrImpConsumo As Decimal
        Dim VrImpPlastico As Double

        Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
        Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
        Dim PedidoXTalla As Boolean = Cl_VariablesGlobales.PedidoXTalla
        Dim PedidoXColor As Boolean = Cl_VariablesGlobales.PedidoXColor
        Dim PedidoXVinculado As Boolean = Cl_VariablesGlobales.PedidoXVinculado
        Dim PedidoXBodega As Boolean = Cl_VariablesGlobales.PedidoXBodega
        Dim SaldoXLote As Boolean = Cl_VariablesGlobales.SaldoXLote
        Dim SaldoXTalla As Boolean = Cl_VariablesGlobales.SaldoXTalla
        Dim SaldoXColor As Boolean = Cl_VariablesGlobales.SaldoXColor
        Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
        Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
        Dim FechaNula As Date = Cl_VariablesGlobales.FechaNula
        Dim IntKardexAutomatico As Integer = Cl_VariablesGlobales.IntKardexAutomatico
        Dim ValorUVT As Double = Cl_VariablesGlobales.ValorUVT


        Cl_Versiones.EstablecerConfiguracionRegional()

        If Not IsNothing(obj_variables_globales) Then
            EmpresaActual = obj_variables_globales.EmpresaActual
            IdAplicativo = obj_variables_globales.IdAplicativo
            PedidoXTalla = obj_variables_globales.PedidoXTalla
            PedidoXColor = obj_variables_globales.PedidoXColor
            PedidoXVinculado = obj_variables_globales.PedidoXVinculado
            PedidoXBodega = obj_variables_globales.PedidoXBodega
            SaldoXLote = obj_variables_globales.SaldoXLote
            SaldoXTalla = obj_variables_globales.SaldoXTalla
            SaldoXColor = obj_variables_globales.SaldoXColor
            AgnoActual = obj_variables_globales.AgnoActual
            PeriodoActual = obj_variables_globales.PeriodoActual
            FechaNula = obj_variables_globales.FechaNula
            IntKardexAutomatico = obj_variables_globales.IntKardexAutomatico
            ValorUVT = obj_variables_globales.ValorUVT
        End If

        'PintVUSaldoF = PintValorCosto

        'obtiene la información de la transacción
        Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", PTransaccion, 0, obj_variables_globales)

        'convierte el DataTable al objeto
        TransaccionG = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

        DecimalesDetTr = TransaccionG.IntDecimalesDet

        'se optiene el tercero del documento
        PstrTerceroDocumento = Cl_FuncionesBD.GetDocumentoCampoString(PTransaccion, PDocumento, "StrTercero", obj_variables_globales)

        '720813-optimizacion
        Dim producto As DataTable = Cl_FuncionesBD.GetTabla("TblProductos", PProducto, 0, obj_variables_globales)
        Dim ProductoG As TblProductos = producto.DataTableToList(Of TblProductos)().FirstOrDefault()

        Dim documento As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentos", PTransaccion, PDocumento, obj_variables_globales)
        Dim DocumentoG As TblDocumentos = documento.DataTableToList(Of TblDocumentos)().FirstOrDefault()

        Try

            If ProductoG.IntVigente = 0 Then 'If Cl_FuncionesBD.GetProductoCampoByte(PProducto, "IntVigente") = 0 Then
                Return False
                Exit Function
            End If


            If TransaccionG.IntTipoTransaccion = 20 Or TransaccionG.IntTipoTransaccion = 4 Then
                ControlExistencias = TransaccionG.IntControlExistencias
                If ProductoG.IntKardex = 0 Then 'If Cl_FuncionesBD.GetProductoCampoByte(PProducto, "IntKardex") = 0 Then
                    ControlExistencias = 0
                End If
            End If
            'se valida si es pedido
            If PPedido Then

                'Se valida si ya se ingreso informacion con las condiciones dadas
                If Cl_FuncionesBD.GetDetalleDocumentosCampoString(PTransaccion, PDocumento, PProducto, "IntCantidad", PedidoXBodega, PstrBodega, obj_variables_globales) <> 0 And PLote = "0" And PedidoXTalla = False And PedidoXColor = False And PedidoXVinculado = False Then
                    'Se valida si es el mismo pedido para que reste la cantidad y descargar el restante
                    If Cl_FuncionesBD.GetDetalleDocumentosCampoString(PTransaccion, PDocumento, PProducto, "IntDocRefD", False, "0", obj_variables_globales) = PstrDocRefD Then
                        'se valida si maneja pedido por serie.
                        If obj_variables_globales.PedidoXSerie = False Then
                            'PintCantidad = Cl_FuncionesBD.GetDetalleDocumentosCampoString(PTransaccion, PDocumento, PProducto, "IntCantidad", False, "0", obj_variables_globales)
                            PintCantidad = PintCantidad - Cl_FuncionesBD.GetDetalleDocumentosCampoString(PTransaccion, PDocumento, PProducto, "Sum(IntCantidad)", False, "0", obj_variables_globales)
                        End If

                    End If
            End If
            End If

            If Not TransaccionG.IntManFactor = 1 Then
                PintFactor = 1
            End If


            If TransaccionG.IntNoCantidadFactor = 1 Then
                IntFactorW = 1
            Else
                IntFactorW = PintFactor
            End If

            '[771439] - Si va hacer este calculo no puede ser de produccion porque en PstrSerie se lleva el codigo del producto principal
            If TransaccionG.IntCalculoFactor = 1 And TransaccionG.IntProductoProduccion = 0 Then
                'Cambiar por TransaccionG.IntCantidadxFactor
                If TransaccionG.IntCantidadxFactor = 1 Then
                    PintFactor = PstrSerie * PstrSerie1 * PstrSerie2 * PstrSerie3
                End If
            End If

            'Se agrega para el calculo de la cantidad cuando se maneja CantidadxFactor
            If TransaccionG.IntCalculoFactor = 1 And TransaccionG.IntCantidadxFactor = 1 And TransaccionG.IntProductoProduccion = 0 Then
                PstrSerie = If(PstrSerie = 0, 1, PstrSerie)
                PstrSerie1 = If(PstrSerie1 = 0, 1, PstrSerie1)
                PstrSerie2 = If(PstrSerie2 = 0, 1, PstrSerie2)
                PstrSerie3 = If(PstrSerie3 = 0, 1, PstrSerie3)

                PintCantidad = PstrSerie * PstrSerie1 * PstrSerie2 * PstrSerie3 * PintFactor
            End If

            If TransaccionG.IntProductoProduccion = 1 Then

                If TransaccionG.IntNoCantidadFactor = 1 Then
                    'Valida si se encuentra en la pestaña de producción
                    'y si los valores de base y cantidad traen valores.
                    If DocumentoG.IntBaseP > 0 And DocumentoG.IntCantidadP > 0 Then
                        PintFactor = (PintCantidad / DocumentoG.IntBaseP / DocumentoG.IntCantidadP) * 100
                    Else
                        PintFactor = 0
                    End If

                Else
                    PintCantidad = (PintFactor / 100) * DocumentoG.IntBaseP * DocumentoG.IntCantidadP
                End If

            End If

            If ControlExistencias = 2 And ConvierteFE = False Then

                'Se agrega validacion si la empresa maneja el inventario por lote
                'Si estan enviando lote es por que lo asignan al momento de descargar el pedido
                If SaldoXLote = True And PLote = "0" And PPedido = True And SaldoXTalla = False And SaldoXColor = False Then

                    Strsql = "SELECT QrySaldosInvCant.StrProducto as Producto" & vbCrLf
                    Strsql += ",QrySaldosInvCant.StrLote as Lote" & vbCrLf
                    Strsql += ",QrySaldosInvCant.StrUbicacion as Ubicacion" & vbCrLf
                    Strsql += ",QrySaldosInvCant.IntCantidadFinal as Cantidad" & vbCrLf
                    Strsql += ",TblLotes.DatProduccion as Fecha_Produccion" & vbCrLf
                    Strsql += ",TblLotes.DatVencimiento as Fecha_Vencimiento" & vbCrLf
                    Strsql += "From QrySaldosInvCant" & vbCrLf
                    Strsql += "inner join TblLotes on QrySaldosInvCant.StrProducto = TblLotes.StrProducto and QrySaldosInvCant.StrLote = TblLotes.StrLote" & vbCrLf
                    Strsql += "Where QrySaldosInvCant.intempresa = " & EmpresaActual & vbCrLf
                    Strsql += "And QrySaldosInvCant.IntAno = " & AgnoActual & vbCrLf
                    Strsql += "And QrySaldosInvCant.Intperiodo = " & PeriodoActual & vbCrLf
                    Strsql += "And QrySaldosInvCant.StrProducto = '" & PProducto & "'" & vbCrLf
                    Strsql += "And QrySaldosInvCant.intbodega = '" & PstrBodega & "'" & vbCrLf
                    Strsql += "And QrySaldosInvCant.IntCantidadFinal > 0" & vbCrLf
                    'Segun opcion ordena los lotes para descargar el proximo a vencer o el primero que se hizo
                    If Cl_FuncionesBD.GetEmpresaCampoInteger("IntFechaLote", obj_variables_globales) = 1 Then
                        Strsql += "order by TblLotes.DatVencimiento" & vbCrLf
                    Else
                        Strsql += "order by TblLotes.DatProduccion" & vbCrLf
                    End If

                    Cmd = New Cl_EjecutarSQL(1)
                    If Not IsNothing(obj_variables_globales) Then
                        Cmd.CerrarConexionSQL(obj_variables_globales)
                        Cmd = New Cl_EjecutarSQL(obj_variables_globales)
                    End If

                    Lector = Cmd.SelectSqlDataSet(Strsql, "TB1", True, obj_variables_globales).Tables("TB1")
                    Try
                        PintSaldo = Lector.Compute("Sum(Cantidad)", "Producto = Producto")
                    Catch ex As Exception
                        PintSaldo = 0
                    End Try

                Else
                    'PintSaldo = Cl_FuncionesBD.GetInventarioSaldo(PProducto, PLote, PTalla, PColor, PstrBodega, true)
                    PintSaldo = Cl_FuncionesBD.GetInventarioSaldo(PProducto, PLote, PTalla, PColor, PstrBodega, StrUbicacion, True, True, True, True, obj_variables_globales)
                End If

                'No cambia la cantidad cuando se esta recalculando el detalle
                If SoloRecalcula = False Then
                    If PintSaldo >= 0 Then
                        If PintCantidad > PintSaldo Then
                            PintCantidad = PintSaldo
                        End If
                    Else
                        PintCantidad = 0
                        PmensajeRet = "Saldo Insuficiente"
                        Return False
                        Exit Function
                    End If
                End If
            End If
            'SE QUITA SEGUN CASO 430736
            'If PintPrecio1 = 0 Then
            '    If PActualizaPrecio0 Then

            '        PintPrecio1 = Cl_FuncionesBD.GetProductoPrecio(PstrBodega, PstrTercero1, PProducto, 0, Date.Now)
            '    End If

            'End If

            'Si se lleno el datatable es por que maneja lotes y se va empezar a descontar
            If Lector IsNot Nothing And Lector.Rows.Count > 0 And PPedido = True Then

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

                    MintVrTotal = cantidad_lote * PintPrecio1 * PintFactor
                End If



                If TransaccionG.IntManImpuesto1 = 1 Then
                    MIntImpuesto1A = (MintVrTotal - MintValDescuento) * Cl_FuncionesBD.ProductoImpuesto1(PProducto, obj_variables_globales)
                    MIntImpuesto1A = MIntImpuesto1A + (cantidad_lote * Cl_FuncionesBD.GetProductoCampoDouble(PProducto, "intimpConsumo", obj_variables_globales)) * PintValorMoneda
                Else
                    MIntImpuesto1A = 0
                End If
                MIntImpuesto1A = Math.Round(MIntImpuesto1A, DecimalesDetTr)

                'se valida si la transaccion tiene o maneja impuesto saludable
                If TransaccionG.IntManImpuesto2 = 1 Then
                    MIntImpuesto2A = (MintVrTotal - MintValDescuento) * Cl_FuncionesBD.ProductoImpuesto2(PProducto, obj_variables_globales)
                    'MIntImpuesto2A = MIntImpuesto1A + (PintCantidad * Cl_FuncionesBD.GetProductoCampoDouble(PProducto, "intimpConsumo")) * PintValorMoneda
                Else
                    MIntImpuesto2A = 0
                End If

                MIntImpuesto2A = Math.Round(MIntImpuesto2A, DecimalesDetTr)

                If SoloRecalcula = False Then
                    IvaIncluidoDoc = TransaccionG.IntIvaIncluido
                End If

                Cl_FuncionesDoc.CalculaValorTotalDetalle(IvaIncluidoDoc, TransaccionG, PstrTercero1, PProducto, 0, MIntImpuesto1A, RestaValor, TransaccionG.IntFactorFactor, cantidad_lote, cantidad_lote, PintPrecio1, MintVrTotal, IntFactorW, PintFactor, PStrUnidad, TransaccionG.IntValidaCantidadFactor, TransaccionG.IntDecimalesDet, IntCantidadw, obj_variables_globales)

                If PDescuentoTercero Then
                    MintPorDescuento = Cl_FuncionesBD.GetTerceroCampoDouble(PstrTercero1, "IntDescuento", obj_variables_globales)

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

                    'MintValDescuento1 = (PintCantidad * PintPrecio1 * GintFactor) * MintPorDescuento
                    MintValDescuento = Math.Round(MintVrTotal * MintPorDescuento, DecimalesDetTr)

                End If

                If Cl_FuncionesBD.GetTransaccionIva(PTransaccion, PstrTercero1, obj_variables_globales) = 1 Then

                    If TransaccionG.IntIvaIncluido = 1 Then

                        MIntIva = (MintVrTotal - MintValDescuento) * Cl_FuncionesBD.ProductoIva(PProducto, PstrTercero1, obj_variables_globales)
                    Else
                        MIntIva = (MintVrTotal - MintValDescuento) * Cl_FuncionesBD.ProductoIva(PProducto, PstrTercero1, obj_variables_globales)
                    End If

                Else
                    MIntIva = 0
                End If
                MIntIva = Math.Round(MIntIva, DecimalesDetTr)



                'mstrUnidad1 = Cl_FuncionesBD.GetProductoCampoString(PProducto, "strUnidad")
                'MintVrTotal = Round((PintCantidad * PintPrecio * GintFactor), GintDecimalesAdm)

                MintVrTotal = Math.Round(MintVrTotal, DecimalesDetTr)

                PValorBaseImpuesto = Decimal.Round(MintVrTotal, DecimalesDetTr, MidpointRounding.AwayFromZero) - Decimal.Round(MintValDescuento, DecimalesDetTr, MidpointRounding.AwayFromZero) + 0.00D
                'Proceso para el producto que es gratis y no debe sumar a los totales
                If TransaccionG.IntGratis > 0 And PGratis Then
                    MintVrTotal = Decimal.Round(0, DecimalesDetTr, MidpointRounding.AwayFromZero) + 0.00D
                End If

                'Se agrega para que calcule el Impuesto al plastico desde el detalle.
                If TransaccionG.IntImpPlastico And ProductoG.IntImpPlastico Then
                    VrImpPlastico = cantidad_lote * ProductoG.IntPeso * 0.00005 * ValorUVT
                Else
                    VrImpPlastico = 0
                End If

                Cl_Versiones.EstablecerConfiguracionRegional()

                PintVUSaldoF = PintPrecio1

                'Se agrega condición para que no inserte el detalle cuando se este recalculando el detalle por cambio de fila o columna
                If SoloRecalcula = False Then

                    Strsql = "SELECT " & EmpresaActual & vbCrLf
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
                    Strsql += "," & PintFactor & vbCrLf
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
                    If PDatFecha1 = FechaNula Then
                        Strsql += ",Null" & vbCrLf
                    Else
                        Strsql += ",'" & PDatFecha1 & "'" & vbCrLf
                    End If
                    If PDatFecha2 = FechaNula Then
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
                    Strsql += ",'" & VrImpPlastico & "'" & vbCrLf

                    Dim respuesta As Boolean

                    If (IdAplicativo >= 23 And IdAplicativo < 30) And (IdSeguridadDet <> "" Or IdSeguridadDet <> Nothing) Then
                        Strsql += ",'" & IdSeguridadDet & "'" & vbCrLf
                        respuesta = Cl_FuncionesBD.TblDetalleDocumentosInsertar(Strsql, PMensaje, PmensajeRet, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales, IdSeguridadDet)
                    Else
                        respuesta = Cl_FuncionesBD.TblDetalleDocumentosInsertar(Strsql, PMensaje, PmensajeRet, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales)
                    End If

                    'Se valida si con lo que se ingreso ya termina segun lo pedido
                    If PintCantidad <> 0 And respuesta = True Then
                        Return True
                    Else
                        Return False
                    End If
                End If

            Else


                If TransaccionG.IntNoCantidadFactor = 1 Then
                    MintVrTotal = PintCantidad * PintPrecio1
                Else

                    MintVrTotal = PintCantidad * PintPrecio1 * PintFactor
                End If

                If Cl_FuncionesDoc.ValidaDescuentoMaximo(TransaccionG.IntValidaPorDescuento, PPorDescuento, PstrTercero1, ProductoG.StrIdProducto, PLote, TransaccionG.IntIdTransaccion, obj_variables_globales) = False Then
                    'ojo Prueba
                    'ValidaCampos(PDgrDetalle, PTransaccion, GStrTercero, GStrBodega, GDatFecha, "PDes", 0, "", IntPorDescuento, True, False, True, MBytManejaEnsamble, GBolIvaIncluido, GbytValidaDescuento, GBytMensajeMaximo, GBytMensajeMinimo, GintCapturaTotal, GIntPorDescuento, GintDescuentoCompuesto, MintTipoTransaccion, MintControlExistencias, IntValorUnitarioTr, MbytIncrementaSerie, MintValidaCantidad, MintValidaCosto, GintValidaPrecio, GBytListaPreciosMinimo, AsignaFactor, PBytControlFechaLote, PBytAsumeCantidadUno)
                    StrMensajeDescuento = "El descuento para el producto: " & ProductoG.StrIdProducto & " supero el Descuento Máximo permitido."
                    PPorDescuento = Cl_FuncionesDoc.DescuentoMaximo(PstrTercero1, ProductoG.StrIdProducto, obj_variables_globales)
                Else
                    StrMensajeDescuento = ""

                End If

                If TransaccionG.IntCapturaTotal = 1 Then
                    Try
                        If SoloRecalcula Then
                            MintVrTotal = ValorTotal
                        End If

                        If PintCantidad <> 0 Then
                            PintPrecio1 = MintVrTotal / PintCantidad
                        Else
                            PintPrecio1 = 0
                        End If



                    Catch ex As Exception
                        PintPrecio1 = 0
                    End Try
                Else

                    If TransaccionG.IntNoCantidadFactor = 1 Then
                        IntFactorW = 1
                        Try
                            IntCantidadw = PstrSerie * PstrSerie1 * PstrSerie2 * PstrSerie3
                        Catch ex As Exception
                            IntCantidadw = IntFactorW
                        End Try

                    Else
                        IntFactorW = PintFactor
                        'Para que el total del documento sea por la cantidad del documento cuando se tiene marcado IntCantidadxfactor
                        If PintFactor <> 0 Then
                            IntCantidadw = PintCantidad / PintFactor
                        End If
                    End If


                End If

                'Se agrega para calculo correcto del Impuesto 1 y 2 en el detalle del documento
                'se valida que el documento no sea una compra electronica para que recalcule
                If TransaccionG.IntTipoDocumentoElectronico <> 6 Then

                    If TransaccionG.IntManImpuesto1 = 1 And ProductoG.IntAIU <> 5 Then

                        Try
                            VrImpConsumo = ProductoG.IntImpConsumo * PintCantidad
                        Catch ex As Exception
                            VrImpConsumo = Cl_FuncionesBD.GetProductoCampoDouble(PProducto, "IntImpConsumo", obj_variables_globales) * PintCantidad
                        End Try


                    Else
                        VrImpConsumo = 0

                    End If

                    If TransaccionG.IntManImpuesto2 = 1 And ProductoG.IntAIU = 5 Then

                        Try
                            VrImpConsumo = ProductoG.IntImpConsumo * PintCantidad
                        Catch ex As Exception
                            VrImpConsumo = Cl_FuncionesBD.GetProductoCampoDouble(PProducto, "IntImpConsumo", obj_variables_globales) * PintCantidad
                        End Try

                    End If
                    MIntImpuesto1A = VrImpConsumo

                    If SoloRecalcula = False Then
                        IvaIncluidoDoc = TransaccionG.IntIvaIncluido
                    End If

                    CalculaValorTotalDetalle(IvaIncluidoDoc, TransaccionG, PstrTerceroDocumento, PProducto, 0, MIntImpuesto1A, RestaValor, TransaccionG.IntFactorFactor, PintCantidadInv, PintCantidad, PintPrecio1, MintVrTotal, IntFactorW, PintFactor, PStrUnidad, TransaccionG.IntValidaCantidadFactor, TransaccionG.IntDecimalesDet, IntCantidadw, obj_variables_globales)

                    If PDescuentoTercero Then
                        MintPorDescuento = Cl_FuncionesBD.GetTerceroCampoDouble(PstrTercero1, "IntDescuento", obj_variables_globales)
                    Else
                        MintPorDescuento = PPorDescuento
                    End If
                    If PintCantidad <> 0 Then

                        MintValDescuento = GetVrDescuento((MintVrTotal / PintCantidad), PintCantidad, PstrTercero1, DocumentoG.IntVinculado, PProducto, PTransaccion, DocumentoG.IntPorDescuento, MintPorDescuento, obj_variables_globales)
                    Else
                        MintValDescuento = 0
                    End If

                    'Se calcula el descuento
                    '[771399] Cuando se esta insertando un registro y este trae un valor de descuento, se asigna ese valor y no se calcula.
                    If SoloRecalcula = False And PDescuentoU > 0 Then
                        MintValDescuento = PDescuentoU
                        If PPorDescuento = 0 Then
                            MintPorDescuento = MintValDescuento / (MintVrTotal)
                        End If
                    Else
                        MintValDescuento = MintVrTotal * MintPorDescuento
                    End If

                    MintValDescuento = Math.Round(MintValDescuento, DecimalesDetTr)

                    MIntImpuesto2A = Math.Round(MIntImpuesto2A, DecimalesDetTr)

                    If Cl_FuncionesBD.GetTransaccionIva(PTransaccion, PstrTerceroDocumento, obj_variables_globales) = 1 Then
                        MIntIva = calcularValorIva(TransaccionG, PstrTercero1, ProductoG.StrIdProducto, (MintVrTotal - MintValDescuento), obj_variables_globales)
                    Else
                        MIntIva = 0
                    End If
                    MIntIva = Math.Round(MIntIva, DecimalesDetTr)
                End If


                'If TransaccionG.IntManImpuesto1 = 1 Then
                '    MIntImpuesto1A = (MintVrTotal - MintValDescuento) * Cl_FuncionesBD.ProductoImpuesto1(PProducto)
                '    MIntImpuesto1A = MIntImpuesto1A + (PintCantidad * Cl_FuncionesBD.GetProductoCampoDouble(PProducto, "intimpConsumo"))
                'Else
                '    MIntImpuesto1A = 0
                'End If
                'MIntImpuesto1A = Math.Round(MIntImpuesto1A, DecimalesDetTr)

                'mstrUnidad1 = Cl_FuncionesBD.GetProductoCampoString(PProducto, "strUnidad")
                'MintVrTotal = Round((PintCantidad * PintPrecio * GintFactor), GintDecimalesAdm)


                MintVrTotal = Math.Round(MintVrTotal, DecimalesDetTr)

                PValorBaseImpuesto = Decimal.Round(MintVrTotal, DecimalesDetTr, MidpointRounding.AwayFromZero) - Decimal.Round(MintValDescuento, DecimalesDetTr, MidpointRounding.AwayFromZero) + 0.00D

                PintVUSaldoF = PintPrecio1

                '[732524] - Si es un producto gratis no debe calcular retencion.
                If PGratis = False Then
                    IntValRteFuente = Cl_FuncionesBD.RetencionProducto(PProducto, PstrTercero1, obj_variables_globales) * (MintVrTotal - MintValDescuento)
                End If

                'Se agrega para calculo del costo desde el detalle
                If IntKardexAutomatico = 1 Then
                    'se valida el tipo costeo de la transaccion
                    Select Case TransaccionG.IntTipoCosteo
                                'Valor Costo
                        Case 3
                            If PGratis Then
                                PintValorCosto = 0
                            Else
                                If PintValorCosto = 0 Then
                                    PintValorCosto = Cl_FuncionesBD.GetInventarioCosto(PProducto, PLote, PstrBodega, PTransaccion, False, obj_variables_globales) * PintCantidad
                                End If
                            End If

                                'Costo Doc Referencia
                        Case 4
                            Try
                                PintValorCosto = Cl_FuncionesBD.GetProductoCostoDocumento(DocumentoG.IntTranAux, DocumentoG.IntDocRef, PProducto, obj_variables_globales) * PintCantidad
                            Catch ex As Exception
                            End Try
                            'otro tipo de costeo
                        Case Else
                            PintValorCosto = Cl_FuncionesBD.GetInventarioCosto(PProducto, PLote, PstrBodega, PTransaccion, False, obj_variables_globales) * PintCantidad
                    End Select

                    PintValorCosto = Decimal.Round(PintValorCosto, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)

                End If

                'Se agrega para calculo correcto del Impuesto 1 y 2 en el detalle del documento
                'se valida que el documento no sea una compra electronica para que no redondee valores
                If TransaccionG.IntTipoDocumentoElectronico <> 6 Then

                    'Se agrega para que calcule el Impuesto al plastico desde el detalle.
                    If TransaccionG.IntImpPlastico And ProductoG.IntImpPlastico Then
                        VrImpPlastico = PintCantidad * ProductoG.IntPeso * 0.00005 * ValorUVT
                    Else
                        VrImpPlastico = 0
                    End If

                    If TransaccionG.IntManImpuesto1 = 1 And ProductoG.IntAIU <> 5 Then
                        If VrImpConsumo = 0 Then
                            MIntImpuesto1A = Cl_FuncionesBD.ProductoImpuesto1(PProducto, obj_variables_globales) * (MintVrTotal - MintValDescuento)
                        Else
                            MIntImpuesto1A = VrImpConsumo
                        End If
                        VrImpConsumo = 0
                    ElseIf ProductoG.IntAIU <> 5 Or MIntImpuesto1A > 0 Then
                        MIntImpuesto1A = 0
                    End If

                    MIntImpuesto1A = Math.Round(MIntImpuesto1A, DecimalesDetTr)

                    MIntImpuesto2A = ValorImpuesto2
                    If TransaccionG.IntManImpuesto2 = 1 And ProductoG.IntAIU <> 5 And (TransaccionG.IntCxP = 0 Or Cl_FuncionesBD.GetTerceroCampoByte(DocumentoG.StrTercero, "IntImpuestoSaludable", obj_variables_globales)) Then
                        If VrImpConsumo = 0 Then
                            MIntImpuesto2A = Cl_FuncionesBD.ProductoImpuesto2(PProducto, obj_variables_globales) * (MintVrTotal - MintValDescuento)
                        Else
                            MIntImpuesto2A = VrImpConsumo
                        End If
                    ElseIf ProductoG.IntAIU = 5 And (TransaccionG.IntCxP = 0 Or Cl_FuncionesBD.GetTerceroCampoByte(DocumentoG.StrTercero, "IntImpuestoSaludable", obj_variables_globales)) Then
                        MIntImpuesto2A = VrImpConsumo
                    End If

                    MIntImpuesto2A = Math.Round(MIntImpuesto2A, DecimalesDetTr)

                    If TransaccionG.IntAjuste = 1 And MIntIva > 0 Then
                        If TransaccionG.IntTipoDocumentoElectronico = 0 Then
                            IntBaseAjuste = 10
                            IntVrSubTotal = MintVrTotal - MintValDescuento + MIntIva
                            VrIvaC = IntVrSubTotal Mod IntBaseAjuste
                            If IntVrSubTotal / IntBaseAjuste <> Int(IntVrSubTotal / IntBaseAjuste) Then
                                MIntIva = (Decimal.Round(IntVrSubTotal / IntBaseAjuste, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) * IntBaseAjuste) - (MintVrTotal - MintValDescuento)
                            End If
                        End If
                    End If

                    If PValorBaseImpuesto = 0 Or TransaccionG.IntBaseImptoDet = 0 Then
                        PValorBaseImpuesto = Decimal.Round(MintVrTotal, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) - Decimal.Round(MintValDescuento, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) + 0.00D
                    End If

                    'Proceso para el producto que es gratis y no debe sumar a los totales
                    If TransaccionG.IntGratis > 0 And PGratis Then
                        MintVrTotal = Decimal.Round(0, DecimalesDetTr, MidpointRounding.AwayFromZero) + 0.00D
                    End If

                    MintValDescuento = Decimal.Round(MintValDescuento, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
                    MIntIva = Decimal.Round(MIntIva, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
                    MIntImpuesto1A = Decimal.Round(MIntImpuesto1A, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
                    MIntImpuesto2A = Decimal.Round(MIntImpuesto2A, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
                    MintVrTotal = Decimal.Round(MintVrTotal, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)

                End If

                If TransaccionG.IntTipoDocumentoElectronico = 6 Then
                    MintPorDescuento = PPorDescuento
                    MintValDescuento = PDescuentoU
                End If

                'Se agrega condición para que no inserte el detalle cuando se este recalculando el detalle por cambio de fila o columna
                If SoloRecalcula = False Then

                    Strsql = "SELECT " & EmpresaActual & vbCrLf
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
                    Strsql += "," & PintFactor & vbCrLf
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
                    Strsql += "," & IntValRteFuente & vbCrLf
                    Strsql += "," & 0 & vbCrLf
                    Strsql += "," & 0 & vbCrLf
                    Strsql += "," & 0 & vbCrLf
                    Strsql += "," & PintVUSaldoF & vbCrLf
                    If PDatFecha1 = FechaNula Then
                        Strsql += ",Null" & vbCrLf
                    Else
                        Strsql += ",'" & PDatFecha1.ToString(Fecha.formato_fecha_hginet) & "'" & vbCrLf
                    End If
                    If PDatFecha2 = FechaNula Then
                        Strsql += ",Null" & vbCrLf
                    Else
                        Strsql += ",'" & PDatFecha2.ToString(Fecha.formato_fecha_hginet) & "'" & vbCrLf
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
                    Strsql += "," & PValorBaseImpuesto & vbCrLf
                    Strsql += ",'" & StrUbicacion & "'" & vbCrLf
                    Strsql += ",'" & VrImpPlastico & "'" & vbCrLf
                    'si es pedido retorna siempre falso para el manejo de insercion  de lotes
                    If PPedido Then
                        If (IdAplicativo >= 23 And IdAplicativo < 30) And (IdSeguridadDet <> "" Or IdSeguridadDet <> Nothing) Then
                            Strsql += ",'" & IdSeguridadDet & "'" & vbCrLf
                            Cl_FuncionesBD.TblDetalleDocumentosInsertar(Strsql, PMensaje, PmensajeRet, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales, IdSeguridadDet)
                        Else
                            Cl_FuncionesBD.TblDetalleDocumentosInsertar(Strsql, PMensaje, PmensajeRet, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales)
                        End If
                        Return False
                    Else
                        If (IdAplicativo >= 23 And IdAplicativo < 30) And (IdSeguridadDet <> "" Or IdSeguridadDet <> Nothing) Then
                            Strsql += ",'" & IdSeguridadDet & "'" & vbCrLf
                            Cl_FuncionesBD.TblDetalleDocumentosInsertar(Strsql, PMensaje, PmensajeRet, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales, IdSeguridadDet)
                        Else
                            Return Cl_FuncionesBD.TblDetalleDocumentosInsertar(Strsql, PMensaje, PmensajeRet, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales)
                        End If
                    End If
                End If
            End If

            'Se agrega para actualizar los valores en la grid 
            If Not IsNothing(PDgrDetalle) Then


                With PDgrDetalle.GridView1

                    'se valida que el documento no sea una compra electronica para que recalcule
                    If TransaccionG.IntTipoDocumentoElectronico <> 6 Then
                        .SetRowCellValue(.FocusedRowHandle, "Cantidad", PintCantidad)
                        .SetRowCellValue(.FocusedRowHandle, "CantidadInv", PintCantidadInv)
                        .SetRowCellValue(.FocusedRowHandle, "VrUnitario", PintPrecio1)
                        .SetRowCellValue(.FocusedRowHandle, "Valor", MintVrTotal)
                        .SetRowCellValue(.FocusedRowHandle, "VrIva", MIntIva)
                        .SetRowCellValue(.FocusedRowHandle, "VrImpuesto1", MIntImpuesto1A)
                        .SetRowCellValue(.FocusedRowHandle, "VrImpuesto2", MIntImpuesto2A)
                        .SetRowCellValue(.FocusedRowHandle, "ImptoPlastico", VrImpPlastico)
                    End If
                    .SetRowCellValue(.FocusedRowHandle, "Factor", PintFactor)
                    .SetRowCellValue(.FocusedRowHandle, "VrCosto", PintValorCosto)
                    'PDgrDetalle.SetVrDefectoGrid("VrCosto", IntVrCosto, False, True)
                    IntValRteFuente = Decimal.Round(IntValRteFuente, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
                    .SetRowCellValue(.FocusedRowHandle, "PDes", MintPorDescuento)
                    .SetRowCellValue(.FocusedRowHandle, "VrDes", MintValDescuento)
                    .SetRowCellValue(.FocusedRowHandle, "ReteFte", IntValRteFuente)
                    .SetRowCellValue(.FocusedRowHandle, "VrBaseImpto", PValorBaseImpuesto)
                    .SetRowCellValue(.FocusedRowHandle, "BienCubierto", PGratis)
                    .SetRowCellValue(.FocusedRowHandle, "Total", (MintVrTotal + MIntIva + MIntImpuesto1A + MIntImpuesto2A) - MintValDescuento)

                End With
            End If

        Catch ex As Exception
            'Cl_Funciones.DesplegarError(ex)
            'Return False
            Throw New ApplicationException(ex.Message, ex.InnerException)
        End Try

        Return True
    End Function

    Public Shared Sub TotalizaDocumento(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PEncabezado As Byte, ByVal PTotalesManual As Integer, Pinventario As Byte, ByVal PIntAnoCartera As Double, ByVal PIntPeriodoCartera As Double, Optional ByVal GintPuntos As Double = 0, Optional PBarraProceso As Boolean = True, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String
		Dim GintValor As Double
		Dim GintDescuento As Long
		Dim GintPorDesFin As Double
		Dim GintValDesFin As Long
		Dim GintSubtotal As Double
		Dim GintIntereses As Long
		Dim GintCosto As Double
		Dim GintIva As Double
		Dim GintImpuesto1 As Double
		Dim GintImpuesto2 As Double
		Dim GintFletes As Double
		Dim GintTotal As Double
		Dim GintRetFte As Long
		Dim GintRetCree As Long
		Dim GintRetIva As Long
		Dim GintRetIca As Long
		Dim GintNeto As Double
		Dim GintValorPar1a As Double
		Dim GintValorPar2 As Double
		Dim GintValorPar3 As Double
		Dim GintValorPar4 As Double
		Dim GintRegistros As Integer
		Dim PStrPlazo As String = ""
		Dim StrTercero As String
		Dim StrTerceroAux As String
		Dim StrTransportador As String
		Dim StrSucursal As String
		Dim DatFecha As Date
		Dim DatVence As Date
		Dim IntCuotas As Integer
		Dim IntIntervaloCuotas As Byte
		Dim IntTasaDoc As Double
		Dim TransaccionG As TblTransacciones = New TblTransacciones
		Dim DocumentoG As TblDocumentos = New TblDocumentos
		Try
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual

			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
			End If

			Cl_FuncionesBD.GetTblTransaccion_TblDocumento(TransaccionG, DocumentoG, PTransaccion, PDocumento, obj_variables_globales)

			If Cl_FuncionesBD.ValidaDocumento(PTransaccion, PDocumento, obj_variables_globales) = False Then
				Exit Sub

			End If

			StrTercero = DocumentoG.StrTercero
			Try
				StrTerceroAux = DocumentoG.StrTerceroAux
			Catch ex As Exception
				StrTerceroAux = 0
			End Try
			Try
				StrTransportador = DocumentoG.StrTransportador
			Catch ex As Exception
				StrTransportador = 0
			End Try
			Try
				StrSucursal = DocumentoG.StrTercero
			Catch ex As Exception
				StrSucursal = 0
			End Try

			DatFecha = DocumentoG.DatFecha
			DatVence = DocumentoG.DatVencimiento
			IntCuotas = DocumentoG.IntCuotas
			IntIntervaloCuotas = DocumentoG.IntIntervaloCuotas
			GintValor = DocumentoG.IntValor
			GintDescuento = DocumentoG.IntDDescuento
			GintSubtotal = DocumentoG.IntSubtotal
			GintIva = DocumentoG.IntIva
			GintImpuesto1 = DocumentoG.IntVrImpuesto1
			GintTotal = DocumentoG.IntTotal
			GintRetFte = DocumentoG.IntRetFte
			GintRetCree = DocumentoG.IntRetCree
			GintRetIva = DocumentoG.IntRetIva
			GintRetIca = DocumentoG.IntRetIca
			GintPorDesFin = DocumentoG.IntPorDescuentoFin
			IntTasaDoc = DocumentoG.intPorIntereses
			GintValorPar1a = DocumentoG.IntValorPar1
			GintValorPar2 = DocumentoG.IntValorPar2
			GintValorPar3 = DocumentoG.IntValorPar3
			GintValorPar4 = DocumentoG.IntValorPar4

			If TransaccionG.IntTipoDocumentoElectronico = 6 And String.IsNullOrEmpty(PStrPlazo) Then
				PStrPlazo = DateDiff(DateInterval.Day, DocumentoG.DatFecha, DocumentoG.DatVencimiento)
			End If


			If TransaccionG.IntDescuentoFin = 1 Then

				Strsql = Cl_FuncionesBD.GetTblDescuentoFin(TransaccionG.IntIdTransaccion, PDocumento, obj_variables_globales)
				Dim DTDescuentoFin As DataTable = New DataTable
				Dim sqlEjecuta As Cl_EjecutarSQL = New Cl_EjecutarSQL
				If Not IsNothing(obj_variables_globales) Then
					sqlEjecuta.CerrarConexionSQL()
					sqlEjecuta = New Cl_EjecutarSQL(obj_variables_globales)
				End If

				DTDescuentoFin = sqlEjecuta.SelectSqlDataSet(Strsql, "TB1", True, obj_variables_globales).Tables("TB1")
				ActualizaDescuentoFinanciero(TransaccionG.IntIdTransaccion, PDocumento, DTDescuentoFin, obj_variables_globales)
			End If

			Cl_FuncionesBD.GetTotalesDocumento(TransaccionG, PDocumento, StrTercero, StrTerceroAux, StrTransportador, StrSucursal, DatFecha, DatVence, IntCuotas, IntIntervaloCuotas, PEncabezado, GintValor, GintDescuento, GintSubtotal, GintIva, GintImpuesto1, GintFletes, GintIntereses, GintTotal, GintPorDesFin, GintValDesFin, PTotalesManual, GintRetFte, GintRetCree, GintRetIva, GintRetIca, GintNeto, GintCosto, GintValorPar1a, GintValorPar2, GintValorPar3, GintValorPar4, PStrPlazo, GintRegistros, IntTasaDoc, 0, GintImpuesto2, obj_variables_globales)



			Strsql = "UPDATE TblDocumentos  SET IntValor = " & GintValor & vbCrLf
			Strsql += ",IntDDescuento = " & GintDescuento & vbCrLf
			Strsql += ",InTSubtotal = " & GintSubtotal & vbCrLf
			Strsql += ",IntIntereses = " & GintIntereses & vbCrLf
			Strsql += ",IntPuntos = " & GintPuntos & vbCrLf
			Strsql += ",IntIva = " & GintIva & vbCrLf
			Strsql += ",IntVrImpuesto1 = " & GintImpuesto1 + GintImpuesto2 & vbCrLf
			Strsql += ",InTTotal = " & GintTotal & vbCrLf
			Strsql += ",InTNeto = " & GintNeto & vbCrLf
			Strsql += ",InTRetFte = " & GintRetFte & vbCrLf
			Strsql += ",InTRetCree = " & GintRetCree & vbCrLf
			Strsql += ",InTRetIva = " & GintRetIva & vbCrLf
			Strsql += ",InTValorPar1 = " & GintValorPar1a & vbCrLf
			Strsql += ",InTValorPar2 = " & GintValorPar2 & vbCrLf
			Strsql += ",InTValorPar3 = " & GintValorPar3 & vbCrLf
			Strsql += ",InTValorPar4 = " & GintValorPar4 & vbCrLf
			Strsql += ",InTRegistros = " & GintRegistros & vbCrLf
			Strsql += ",IntValDescuentoFin = " & GintValDesFin & vbCrLf
			Strsql += ",StrPlazo = '" & PStrPlazo & "'" & vbCrLf



			Strsql += "WHERE IntEmpresa = " & EmpresaActual
			Strsql += "AND IntTransaccion = '" & PTransaccion & "'"
			Strsql += "AND IntDocumento = " & PDocumento
			Call Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

			Call Cl_FuncionesBD.GeneraCuotasDocumento(DocumentoG, TransaccionG, False, obj_variables_globales)

			GeneraDocumentoAuxiliar(PTransaccion, PDocumento, False, 0, PIntAnoCartera, PIntPeriodoCartera, True, obj_variables_globales)

			If Pinventario = 1 Then
				Dim proceso As New CL_FuncionesInv()
				proceso.KardexDocumento(PTransaccion, PDocumento, DatFecha, PBarraProceso, obj_variables_globales)
				proceso = Nothing


			End If



		Catch ex As Exception

		End Try


	End Sub


	Public Shared Function GeneraDocumentoAuxiliar(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PPago As Boolean, ByVal PValorCr As Double, ByVal PIntAnoCartera As Double, ByVal PIntPeriodoCartera As Double, PBolIngresaAlVrunitario As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim BolBodegaDetalle As Boolean = False
		If Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "intGenDocumento", obj_variables_globales) = 1 Or PPago Then
			Dim PintBodegaW As String
			Dim PStrTerceroW As String
			Dim TransaccionW As String
			Dim DocumentoW As Long
			Dim PstrMoneda As String
			Dim porcentaje As Single
			Dim Fecha As Date
			Dim Vence As Date
			Dim Vendedor As String
			Dim DocRef As String
			Dim DocPedido As String
			Dim Referencia As String
			Dim Referencia1 As String
			Dim Referencia2 As String
			Dim Referencia3 As String
			Dim Sucursal As String
			Dim CCosto As String
			Dim SubCCosto As String
			Dim Observaciones As String
			Dim TotalesManual As Byte
			Dim RetFte As Double
			Dim RetIva As Double
			Dim RetIca As Double
			Dim RetCree As Double
			Dim ImpConsumo As Double
			Dim Clase As String
			Dim TerceroAux As String
			Dim DependenciaAux As String
			Dim Cuotas As Integer
			Dim IntervaloCuotas As Byte
			Dim Vinculado As String
			Dim PorDescuento As Double
			Dim Fletes As Double
			Dim CostoAgregado As Double
			Dim Local As String
			Dim ParametroDoc As String
			Dim PintValorMoneda As Double
			Dim ValorPar1 As Double
			Dim ValorPar2 As Double
			Dim ValorPar3 As Double
			Dim ValorPar4 As Double

			Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
			Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
			Dim IdEdicion As Integer = Cl_VariablesGlobales.IdEdicion

			If Not IsNothing(obj_variables_globales) Then
				AgnoActual = obj_variables_globales.AgnoActual
				PeriodoActual = obj_variables_globales.PeriodoActual
				IdEdicion = obj_variables_globales.IdEdicion
			End If


			'obtiene la información de la transacción
			Dim Documento As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentos", PTransaccion, PDocumento, obj_variables_globales)
			Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", PTransaccion, 0, obj_variables_globales)
			'convierte el DataTable al objeto
			Dim DocumentoCompletoG As TblDocumentos = Documento.DataTableToList(Of TblDocumentos)().FirstOrDefault()
			'Se crea el objeto para la transaccion principal
			Dim TransaccionPpalG As TblTransacciones = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

			If Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntBodegaAux", obj_variables_globales) = 1 Then
				PintBodegaW = DocumentoCompletoG.IntBodegaDes
			Else
				PintBodegaW = DocumentoCompletoG.IntBodega
				BolBodegaDetalle = True
			End If

			If Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntDocumentoAuxTerceroAux", obj_variables_globales) = 1 Then
				PStrTerceroW = DocumentoCompletoG.StrTerceroAux
			Else
				PStrTerceroW = DocumentoCompletoG.StrTercero
			End If

			If Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntManMoneda", obj_variables_globales) = 1 Then
				PstrMoneda = Cl_FuncionesBD.GetDocumentoCampoString(PTransaccion, PDocumento, "StrMoneda", obj_variables_globales)
			Else
				PstrMoneda = Cl_FuncionesBD.GetTransaccionCampoString(PTransaccion, "StrMonedaDocAux", obj_variables_globales)
			End If

			porcentaje = Cl_FuncionesBD.GetTerceroCampoDouble(PStrTerceroW, "IntPorGenDocAux", obj_variables_globales)

			If porcentaje = 0 Then
				porcentaje = Cl_FuncionesBD.GetTransaccionCampoDouble(PTransaccion, "IntPorcentajeGen", obj_variables_globales)
			End If

			TransaccionW = Cl_FuncionesBD.GetTransaccionCampoString(PTransaccion, "IntTransaccionGenDocumento", obj_variables_globales)

			DocumentoW = PDocumento



			If PstrMoneda <> "01" And PstrMoneda <> "0" Then
				PintValorMoneda = Cl_FuncionesBD.GetMonedaCambio(PstrMoneda, DocumentoCompletoG.DatFecha, True, True, obj_variables_globales)
				'se valida si la edicion es difernete de 3 para que no realice cambio de moneda
				If IdEdicion <> 3 Then
					PintValorMoneda = 1
				End If
			Else
				PintValorMoneda = 1

			End If
			'se valida si el estado del documento es 5 que significa que ya esta terminado para que no se tengan modificaciones
			If Cl_FuncionesBD.GetDocumentoCampoInteger(TransaccionW, DocumentoW, "IntEstado") = 5 Then
				Return False
				Exit Function
			End If

			Dim TransaccionAux As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", TransaccionW, 0, obj_variables_globales)
			'Se crea el objeto para la transaccion Auxiliar
			Dim TransaccionAuxG As TblTransacciones = TransaccionAux.DataTableToList(Of TblTransacciones)().FirstOrDefault()

			Fecha = DocumentoCompletoG.DatFecha
			Vence = DocumentoCompletoG.DatVencimiento
			Vendedor = DocumentoCompletoG.StrDVendedor
			DocRef = DocumentoCompletoG.IntDocRef
			If TransaccionAuxG.IntTipoDocumentoElectronico = 5 Then
				DocumentoCompletoG.IntTranAux = TransaccionPpalG.IntIdTransaccion
			End If

			DocPedido = DocumentoCompletoG.IntPedido
			Referencia = DocumentoCompletoG.StrReferencia
			Referencia1 = DocumentoCompletoG.StrReferencia1
			Referencia2 = DocumentoCompletoG.StrReferencia2
			Referencia3 = DocumentoCompletoG.StrReferencia3
			Sucursal = DocumentoCompletoG.StrSucursal
			CCosto = DocumentoCompletoG.StrCCosto
			SubCCosto = DocumentoCompletoG.StrSubCCosto
			Observaciones = DocumentoCompletoG.StrObservaciones
			TotalesManual = DocumentoCompletoG.IntTotalesManual
			RetFte = DocumentoCompletoG.IntRetFte
			RetIva = DocumentoCompletoG.IntRetIva
			RetIca = DocumentoCompletoG.IntRetIca * PintValorMoneda
			RetCree = DocumentoCompletoG.IntRetCree * PintValorMoneda
			ImpConsumo = DocumentoCompletoG.IntVrImpuesto1 * PintValorMoneda
			Fletes = DocumentoCompletoG.IntFletes * PintValorMoneda
			CostoAgregado = DocumentoCompletoG.IntCostoAgregado * PintValorMoneda
			PorDescuento = DocumentoCompletoG.IntPorDescuento
			Vinculado = DocumentoCompletoG.IntVinculado
			TerceroAux = DocumentoCompletoG.StrTerceroAux
			DependenciaAux = DocumentoCompletoG.IntDependenciaAux
			Cuotas = DocumentoCompletoG.IntCuotas
			IntervaloCuotas = DocumentoCompletoG.IntIntervaloCuotas
			Clase = DocumentoCompletoG.StrClase
			Local = DocumentoCompletoG.StrLocal
			ParametroDoc = DocumentoCompletoG.StrParametroDoc
			ValorPar1 = DocumentoCompletoG.IntValorPar1 * PintValorMoneda
			ValorPar2 = DocumentoCompletoG.IntValorPar2 * PintValorMoneda
			ValorPar3 = DocumentoCompletoG.IntValorPar3 * PintValorMoneda
			ValorPar4 = DocumentoCompletoG.IntValorPar4 * PintValorMoneda

			If CreaDocumentoAuxiliar(PTransaccion, TransaccionW, DocumentoW, Fecha, Vence, PStrTerceroW, PintBodegaW, Vendedor, porcentaje, DocumentoCompletoG.IntTranAux, DocRef, Referencia, Referencia1, Referencia2, Referencia3, DocumentoCompletoG.StrConceptoDocAdicional, Sucursal, CCosto, SubCCosto, Observaciones, TotalesManual, RetFte, RetIva, PstrMoneda, Clase, TerceroAux, DependenciaAux, Cuotas, IntervaloCuotas, Vinculado, PorDescuento, Fletes, Local, Date.Now, Date.Now, 0, PValorCr, PPago, BolBodegaDetalle, PIntAnoCartera, PIntPeriodoCartera, ParametroDoc, DocumentoCompletoG.StrFormaDePagoDian, ValorPar1, ValorPar2, ValorPar3, ValorPar4, CostoAgregado, PBolIngresaAlVrunitario, DocumentoCompletoG.DatFechaGra, DocPedido, RetIca, ImpConsumo, RetCree, obj_variables_globales) = True Then
				Dim proceso As New CL_FuncionesInv()
				proceso.KardexDocumento(TransaccionW, DocumentoW, Fecha, True, obj_variables_globales)
				proceso = Nothing

				'Proceso de interfaz contable para los documentos auxiliares.
				If Cl_VariablesGlobales.InterfazEnlinea Then
					If Cl_FuncionesBD.GetTransaccionCampoByte(TransaccionW, "IntActualizaConsecutivo", obj_variables_globales) = 0 Or (Cl_FuncionesBD.GetPendienteDocumento(DocumentoW, obj_variables_globales) = False) Then
						Dim combotransaccion As HgiComboTabla = New HgiComboTabla
						combotransaccion.TxtClave.Text = TransaccionW
						Cl_Contabilizacion.Contabiliza(AgnoActual, PeriodoActual, combotransaccion, DocumentoW, "0", Nothing, Nothing, Nothing, Nothing, 1, 1, 1, Now.Date, 1, 0, 0, 0, 0, Nothing, "0", "0", "0", obj_variables_globales)
					End If
				End If
			Else
				Return False
			End If

			' Se valida si la transaccion maneja anexos para pasarlo al documento auxiliar
			If TransaccionPpalG.IntManejaAnexos = 1 Then
				If Cl_FuncionesBD.GetTransaccionCampoByte(TransaccionW, "IntManejaAnexos", obj_variables_globales) = 1 Then

					Dim rutaAnexo As String
					Dim Descripcion As String
					Dim Anexos As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentosAnexos", PTransaccion, PDocumento, obj_variables_globales)


					Cl_FuncionesBD.EliminaAnexos(TransaccionW, PDocumento, obj_variables_globales)
					If Anexos.Rows.Count > 0 Then

						For i = 0 To Anexos.Rows.Count - 1
							rutaAnexo = Anexos.Rows(i)("StrArchivo").ToString()
							Descripcion = Anexos.Rows(i)("StrDescripcion").ToString()
							Cl_FuncionesBD.InsertarAnexo(TransaccionW, PDocumento, rutaAnexo, Descripcion, obj_variables_globales)
						Next

					End If
				End If
			End If
		End If
		Return True
	End Function


	Public Shared Function CreaDocumentoAuxiliar(ByVal PTransaccionP As String, ByVal PTransaccionS As String, ByVal PDocumento As Long, ByVal PdatFecha As Date, ByVal PdatVence As Date, ByVal PstrTercero As String, ByVal PIntBodega As String, ByVal PstrVendedor As String, ByVal PintPorcentaje As Single, ByVal PTransaccionAux As String, ByVal PintDocRef As String, ByVal PstrReferencia As String, ByVal PstrReferencia1 As String, ByVal PstrReferencia2 As String, ByVal PstrReferencia3 As String, ByVal PStrConceptoDocAdicional As String, ByVal PstrSucursal As String, ByVal PstrCCosto As String, ByVal PstrSubCCosto As String, ByVal PStrObservaciones As String, ByVal PBytTotalesManual As Byte, ByVal PintRetFte As Double, ByVal PintRetIva As Double, ByVal PstrMoneda As String, ByVal PstrClase As String, ByVal PstrTerceroAux As String, ByVal PstrDependeciaAux As String, ByVal PintCuotas As Integer, ByVal PIntIntervaloCuotas As Byte, ByVal PstrVinculado As String, ByVal PIntPorDescuento As Single, ByVal PIntFlete As Double, ByVal PStrLocal As String, ByVal PDatFecha1 As Date, ByVal PDatFecha2 As Date, ByVal PIntTipoDoc As Integer, ByVal PValorCr As Double, ByVal PPpago1 As Boolean, ByVal PBolBodegaDetalle As Boolean, ByVal PIntAnoCartera As Double, ByVal PIntPeriodoCartera As Double, ByVal PstrParametroDoc As String, ByVal PStrFormaDePagoDian As String, ByVal ValorPar1 As Double, ByVal ValorPar2 As Double, ByVal ValorPar3 As Double, ByVal ValorPar4 As Double, ByVal PintCostoAgregado As Double, PBolIngresaAlVrunitario As Boolean, ByVal DatFechaGrabacion As Date, ByVal StrDocPedido As String, ByVal IntRetIca As Double, ByVal IntImpConsumo As Double, ByVal IntRetCree As Double, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim Msg As String = ""
		Dim Strsql As String
		Try

			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			Dim NroEstacion As String = Cl_VariablesGlobales.NroEstacion

			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
				NroEstacion = obj_variables_globales.NroEstacion
			End If

			CreaDocumentoAuxiliar = False
			Strsql = "delete  from TblDocumentos" & vbCrLf
			Strsql += "Where Inttransaccion = '" & PTransaccionS & "'" & vbCrLf
			Strsql += "and Intdocumento = " & PDocumento & vbCrLf
			Strsql += "and Intempresa = " & EmpresaActual & vbCrLf
			If Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales) <> "OK" Then
				Exit Function
			End If


			Cl_FuncionesBD.CreaDocumento(1, Msg, PTransaccionS, PDocumento, PdatFecha, PdatVence, PStrFormaDePagoDian, PTransaccionAux, PintDocRef, StrDocPedido, PstrTercero, PstrVinculado, PstrVendedor, 0, PstrReferencia, PstrReferencia1, PstrReferencia2, PstrReferencia3, PStrConceptoDocAdicional, PstrSucursal, PstrCCosto, PstrSubCCosto, PstrTerceroAux, PstrDependeciaAux, "0", PIntBodega, "0", 0, 1, PintCuotas, PIntIntervaloCuotas, PStrObservaciones, PStrLocal, PDatFecha1, PDatFecha2, PstrClase, "0", "0", "0", 0, PDatFecha2, PIntTipoDoc, "0", PintRetFte, PintRetIva, PintCostoAgregado, PBytTotalesManual, PIntPorDescuento, PIntFlete, NroEstacion, ValorPar1, ValorPar2, ValorPar3, ValorPar4, PIntAnoCartera, PIntPeriodoCartera, True, PstrParametroDoc, DatFechaGrabacion, 0, IntRetIca, IntImpConsumo, IntRetCree, obj_variables_globales)
			'Cl_FuncionesBD.CreaDescuentoFin(PTransaccionS, PDocumento, PDatFeclDescuentoFin, PIntPorDescuentoFin)
			If PPpago1 Then
				CreaDocumentoAuxiliarValor(PTransaccionP, PTransaccionS, PDocumento, PdatFecha, PstrTercero, PIntBodega, PintPorcentaje, PstrMoneda, PValorCr, obj_variables_globales)
			Else
				If Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionP, "IntProductoProduccion", obj_variables_globales) = 1 Then
					CreaDocumentoAuxiliarProductoProduccion(PTransaccionP, PTransaccionS, PDocumento, PdatFecha, PstrTercero, PIntBodega, PintPorcentaje, PstrMoneda, PBolBodegaDetalle, PBolIngresaAlVrunitario, obj_variables_globales)
				Else
					CreaDocumentoAuxiliarProductos(PTransaccionP, PTransaccionS, PDocumento, PdatFecha, PstrTercero, PIntBodega, PintPorcentaje, PstrMoneda, PBolBodegaDetalle, obj_variables_globales)
				End If


			End If
			'crea los registros de descuento financiero de la transaccion auxiliar
			CreaDescuentofinancieroTrAuxiliar(PTransaccionP, PTransaccionS, PDocumento, obj_variables_globales)

			'crea los registros de pago documentos pos 
			CreaDocumentospagoPosTrAuxiliar(PTransaccionP, PTransaccionS, PDocumento, PintPorcentaje, obj_variables_globales)

			Cl_FuncionesDoc.TotalizaDocumento(PTransaccionS, PDocumento, 0, PBytTotalesManual, 0, PIntAnoCartera, PIntPeriodoCartera, 0, True, obj_variables_globales)

			CreaDocumentoAuxiliar = True

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

		Return True
	End Function

	''' <summary>
	''' crea los registros de descuento financiero en el documento  Auxiliar
	''' </summary>
	''' <param name="PTransaccionP"></param>
	''' <param name="PTransaccionS"></param>
	''' <param name="PDocumento"></param>
	Public Shared Sub CreaDescuentofinancieroTrAuxiliar(ByVal PTransaccionP As String, ByVal PTransaccionS As String, ByVal PDocumento As Long, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String
		Dim dt As DataTable = New DataTable()
		Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL()

		If Not IsNothing(obj_variables_globales) Then
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
		End If

		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual

		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If

		' elimina lo registros que existen en la transaccion auxiliar
		Strsql = "delete  from  TblDescuentoFin" & vbCrLf
		Strsql += "Where IntTransaccion = '" & PTransaccionS & "'" & vbCrLf
		Strsql += "and Intdocumento = " & PDocumento & vbCrLf
		Strsql += "and Intempresa = " & EmpresaActual & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		'se ejecuta consulta para validar si hay registros
		Strsql = "SELECT IntTransaccion, IntDocumento  " & vbCrLf
		Strsql += " From  TblDescuentoFin " & vbCrLf
		Strsql += "Where Inttransaccion = '" & PTransaccionP & "'" & vbCrLf
		Strsql += "and Intdocumento = " & PDocumento & vbCrLf
		Strsql += "and Intempresa = " & EmpresaActual & vbCrLf
		dt = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		If dt.Rows.Count > 0 Then

			' Sea realiza el insert en la tabla con el documento auxiliar
			Strsql = "    INSERT INTO [dbo].[TblDescuentoFin] " & vbCrLf
			Strsql += " ([IntEmpresa] " & vbCrLf
			Strsql += "  ,[IntTransaccion] " & vbCrLf
			Strsql += " ,[IntDocumento] " & vbCrLf
			Strsql += " ,[DatFeclDescuentoFin] " & vbCrLf
			Strsql += "  ,[IntPorDescuentoFin]" & vbCrLf
			Strsql += " ,[IntValDescuentoFin])" & vbCrLf
			Strsql += " SELECT        IntEmpresa," & vbCrLf
			Strsql += " '" & PTransaccionS & "'" & vbCrLf
			Strsql += " ,IntDocumento, DatFeclDescuentoFin, IntPorDescuentoFin, IntValDescuentoFin
                        From    TblDescuentoFin  " & vbCrLf
			Strsql += "Where Inttransaccion = '" & PTransaccionP & "'" & vbCrLf
			Strsql += "and Intdocumento = " & PDocumento & vbCrLf
			Strsql += "and Intempresa = " & EmpresaActual & vbCrLf

			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		End If

	End Sub

	''' <summary>
	''' Crea el pago del documento auxiliar
	''' </summary>
	''' <param name="PTransaccionP"></param>
	''' <param name="PTransaccionS"></param>
	''' <param name="PDocumento"></param>
	''' <param name="PintPorcentaje"></param>
	Public Shared Sub CreaDocumentospagoPosTrAuxiliar(ByVal PTransaccionP As String, ByVal PTransaccionS As String, ByVal PDocumento As Long, ByVal PintPorcentaje As Single, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String = ""
		Try
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual

			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
			End If

			If PintPorcentaje = 0 Then
				PintPorcentaje = 1

			End If
			Strsql = "INSERT INTO [dbo].[TblDocumentosPago] ([IntEmpresa]  ,[IntTransaccion] ,[IntDocumento]  ,[IntForPago] ,[StrDocref]  ,[StrBanco]
                                                               ,[StrTransref]   ,[IntPuntos] ,[IntValor] ,[StrObservaciones])" & vbCrLf
			Strsql += "SELECT       IntEmpresa, '" & PTransaccionS & "' , IntDocumento, IntForPago, StrDocref,  StrBanco, StrTransref,  IntPuntos," & vbCrLf
			Strsql += " IntValor * " & PintPorcentaje & vbCrLf
			Strsql += ",  StrObservaciones " & vbCrLf
			Strsql += " FROM   TblDocumentosPago " & vbCrLf
			Strsql += "Where Inttransaccion = '" & PTransaccionP & "'" & vbCrLf
			Strsql += "and Intdocumento = " & PDocumento & vbCrLf
			Strsql += "and Intempresa = " & EmpresaActual & vbCrLf

			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
		Catch ex As Exception

		End Try
	End Sub
	''' <summary>
	''' Calcula el descuento financiero teniendo encuenta el parametro si es por producto o general
	''' </summary>
	''' <param name="PStrTransaccion">codigo de la transaccion</param>
	''' <param name="MintDocumento">numero de documento</param>
	''' <param name="DTDescuentoFin">tabla con el descuento financiero</param>
	Public Shared Sub ActualizaDescuentoFinanciero(ByVal PStrTransaccion As String, ByVal MintDocumento As Long, ByVal DTDescuentoFin As DataTable, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim i As Integer
		Dim StrSql As String
		Try
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual

			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
			End If

			'se valida si el descuento financiero es por producto para que la base sea independiente o sea todo el subtotal
			If Cl_FuncionesBD.GetTransaccionCampoByte(PStrTransaccion, "IntDescuentoFinProd", obj_variables_globales) = 1 Then

				StrSql = "  Update TblDesc Set  TblDesc.IntBase = subtotal  from TblDescuentoFin as TblDesc " & vbCrLf
				StrSql += "Inner Join QrySubtotalXPonceptoPago det On det.IntEmpresa = TblDesc.IntEmpresa  And  det.IntTransaccion = TblDesc.IntTransaccion " & vbCrLf
				StrSql += "And det.IntDocumento = TblDesc.IntDocumento " & vbCrLf
				StrSql += " And TblDesc.StrConceptoPago = det.StrConceptoPago " & vbCrLf
				StrSql += "Where TblDesc.IntEmpresa=" & EmpresaActual & vbCrLf
				StrSql += "And TblDesc.IntTransaccion='" & PStrTransaccion & "'" & vbCrLf
				StrSql += "And TblDesc.IntDocumento=" & MintDocumento & vbCrLf
				Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)

			Else
				StrSql = "  Update TblDesc Set  TblDesc.IntBase = " & Cl_FuncionesBD.GetDocumentoCampoDouble(PStrTransaccion, MintDocumento, "IntSubTotal", obj_variables_globales) & vbCrLf
				StrSql += " From TblDescuentoFin As TblDesc " & vbCrLf
				StrSql += " Where TblDesc.IntEmpresa = " & EmpresaActual & vbCrLf
				StrSql += " And TblDesc.IntTransaccion ='" & PStrTransaccion & "'" & vbCrLf
				StrSql += "And TblDesc.IntDocumento=" & MintDocumento & vbCrLf
				Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)

			End If

			For i = 0 To DTDescuentoFin.Rows.Count - 1

				Dim fecha_tabla As Date = Convert.ToDateTime(DTDescuentoFin.Rows(i)("Fecha"))
				Dim fecha_doc As Date = Cl_FuncionesBD.GetDocumentoCampoFecha(PStrTransaccion, MintDocumento, "DatFecha", obj_variables_globales)
				Dim nuevos_dias As Short = Cl_FuncionesFecha.DiasEntreFechas(fecha_doc, fecha_tabla, 0)


				StrSql = "Update TblDescuentoFin" & vbCrLf
				StrSql += "Set IntValDescuentoFin =" & DTDescuentoFin.Rows(i)("DescFin") & " * Intbase " & vbCrLf
				If DTDescuentoFin.Rows(i)("Dias") = 0 Then
					StrSql += ",IntDias =" & nuevos_dias & vbCrLf
					DTDescuentoFin.Rows(i)("Dias") = nuevos_dias
				Else
					Dim nueva_fecha As Date = Cl_FuncionesFecha.SumaFecha(fecha_doc, DateInterval.Day, DTDescuentoFin.Rows(i)("Dias"))
					StrSql += ",DatFeclDescuentoFin ='" & nueva_fecha & "'" & vbCrLf
					DTDescuentoFin.Rows(i)("Fecha") = nueva_fecha
				End If

				StrSql += "Where IntEmpresa=" & EmpresaActual & vbCrLf
				StrSql += "And IntTransaccion='" & PStrTransaccion & "'" & vbCrLf
				StrSql += "And IntDocumento=" & MintDocumento & vbCrLf
				StrSql += "And DatFeclDescuentoFin='" & fecha_tabla & "'" & vbCrLf
				StrSql += "And  StrConceptoPago='" & DTDescuentoFin.Rows(i)("Cpto") & "'" & vbCrLf
				Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)
			Next

			StrSql = "Delete from TblDescuentoFin" & vbCrLf
			StrSql += "Where IntEmpresa=" & EmpresaActual & vbCrLf
			StrSql += "And IntTransaccion='" & PStrTransaccion & "'" & vbCrLf
			StrSql += "And IntDocumento=" & MintDocumento & vbCrLf
			StrSql += "And IntValDescuentoFin= 0" & vbCrLf
			StrSql += "And IntBase= 0" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)
		Catch ex As Exception
			Throw ex
		End Try


	End Sub

	Public Shared Sub CreaDocumentoAuxiliarValor(ByVal PTransaccionP As String, ByVal PTransaccionS As String, ByVal PDocumento As Long, ByVal PdatFecha As Date, ByVal PstrTercero As String, ByVal PIntBodega As String, ByVal PintPorcentaje As Single, ByVal PstrMoneda As String, ByVal PValorCr As Double, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim PstrProducto As String
		Dim PstrLote As String
		Dim PstrTalla As String
		Dim PstrColor As String
		Dim PstrSerie As String
		Dim PstrSerie1 As String
		Dim PstrSerie2 As String
		Dim PintCantidad As Double
		Dim PIntValorU1 As Double
		Dim PBolIva As Boolean
		Dim PstrDependenciaDet As String
		Dim PstrVendedor As String
		Dim PstrSucursal As String
		Dim PstrCCosto As String
		Dim PstrSubCCosto As String
		Dim PstrUnidad As String

		Dim PIntPorDescuentoDet As Single


		PstrProducto = "0"
		PstrLote = "0"
		PstrTalla = "0"
		PstrColor = "0"
		PstrSerie = 0
		PstrSerie1 = 0
		PstrSerie2 = 0
		PintCantidad = 1
		PIntPorDescuentoDet = 0
		PstrDependenciaDet = "0"
		PstrVendedor = "0"
		PstrSucursal = "0"
		PstrCCosto = "0"
		PstrSubCCosto = "0"
		PIntValorU1 = PValorCr
		PstrUnidad = Cl_FuncionesBD.GetProductoCampoString(PstrProducto, "strUnidad", obj_variables_globales)
		PBolIva = False



		Call CreaDocumentoAuxiliarDetalle(PstrTercero, PTransaccionS, PDocumento, PstrProducto, PstrUnidad, PstrLote, PstrTalla, PstrColor, PstrSerie, PstrSerie1, PstrSerie2, "", PintCantidad, PIntValorU1, 0, PintPorcentaje, PIntBodega, PBolIva, PIntPorDescuentoDet, PstrDependenciaDet, PstrVendedor, PstrSucursal, PstrCCosto, PstrSubCCosto, Now.Date, Now.Date, False, "0", 0, 1, obj_variables_globales)



	End Sub
	Public Shared Sub CreaDocumentoAuxiliarProductoProduccion(ByVal PTransaccionP As String, ByVal PTransaccionS As String, ByVal PDocumento As Long, ByVal PdatFecha As Date, ByVal PstrTercero As String, ByVal PStrBodega As String, ByVal PintPorcentaje As Single, ByVal PstrMoneda As String, PBolBodegaDetalle As Boolean, PBolIngresaAlVrunitario As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim PstrProducto As String
		Dim PstrLote As String
		Dim PstrTalla As String
		Dim PstrColor As String
		Dim PstrSerie As String
		Dim PstrSerie1 As String
		Dim PstrSerie2 As String
		Dim PstrDescripcion1 As String
		Dim PintCantidad As Double
		Dim PIntValorU As Double
		Dim PIntCosto As Double
		Dim PBolIva As Boolean
		Dim PintValorUnitarioTr As Byte
		Dim PintCantidadProduccion As Integer
		Dim PstrDependenciaDet As String
		Dim PstrVendedor As String
		Dim PstrSucursal As String
		Dim PstrCCosto As String
		Dim PstrSubCCosto As String
		Dim PstrBodegaDet As String
		Dim PIntPorDescuentoDet As Single
		Dim PstrUnidad As String

		PstrBodegaDet = PStrBodega
		PintValorUnitarioTr = Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionS, "IntPrecioUnitario", obj_variables_globales)
		PintCantidadProduccion = Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionP, "IntCantidadProduccion", obj_variables_globales)
		PstrProducto = Cl_FuncionesBD.GetDocumentoCampoString(PTransaccionP, PDocumento, "StrProductoP", obj_variables_globales)
		PstrLote = Cl_FuncionesBD.GetDocumentoCampoString(PTransaccionP, PDocumento, "StrLoteP", obj_variables_globales)
		PstrTalla = "0"
		PstrColor = "0"
		PstrSerie = "0"
		PstrSerie1 = "0"
		PstrSerie2 = "0"
		PstrDescripcion1 = ""
		Select Case PintCantidadProduccion
			Case 0
				PintCantidad = Cl_FuncionesBD.GetDocumentoCampoDouble(PTransaccionP, PDocumento, "IntCantidadP", obj_variables_globales)
			Case Else
				PintCantidad = Cl_FuncionesBD.GetDocumentoCantidadCalc(PTransaccionP, PDocumento, 0, 0, obj_variables_globales)
		End Select

		PIntPorDescuentoDet = 0
		PstrDependenciaDet = "0"
		PstrVendedor = "0"
		PstrSucursal = "0"
		PstrCCosto = "0"
		PstrSubCCosto = "0"
		If PBolBodegaDetalle Then
			PstrBodegaDet = PStrBodega
		End If

		PstrUnidad = Cl_FuncionesBD.GetProductoCampoString(PstrProducto, "strUnidad", obj_variables_globales)

		'se valida si el valor unitario es al costo 
		If PBolIngresaAlVrunitario Then
			PIntValorU = Cl_FuncionesBD.GetDocumentoCampoDouble(PTransaccionP, PDocumento, "IntCosto1", obj_variables_globales)
			PIntCosto = Cl_FuncionesBD.GetDocumentoCampoDouble(PTransaccionP, PDocumento, "IntSubTotal", obj_variables_globales)
		Else
			Try
				'se consulta el costo del documento  y se divide por la cantidad para tener el valor unitario con el que quedará el documento auxiliar de producción
				PIntCosto = Cl_FuncionesBD.GetDocumentoCampoDouble(PTransaccionP, PDocumento, "IntTotal", obj_variables_globales) / PintCantidad 'Cl_FuncionesBD.GetDocumentoCampoDouble(PTransaccionP, PDocumento, "IntCosto1")
				If Single.IsNaN(PIntCosto) Then
					PIntCosto = 0
				End If
				PIntValorU = PIntCosto
			Catch ex As Exception
				PIntValorU = 0
			End Try
			'se valida si el campo PIntValorU  esta con valor NaN  para colocarlo en cero
			If Single.IsNaN(PIntValorU) Then
				PIntValorU = 0
			End If


		End If

		PBolIva = Cl_FuncionesBD.GetTerceroIva(PstrTercero, PTransaccionS, obj_variables_globales)
		Call CreaDocumentoAuxiliarDetalle(PstrTercero, PTransaccionS, PDocumento, PstrProducto, PstrUnidad, PstrLote, PstrTalla, PstrColor, PstrSerie, PstrSerie1, PstrSerie2, PstrDescripcion1, PintCantidad, PIntValorU, PIntCosto, PintPorcentaje, PstrBodegaDet, PBolIva, PIntPorDescuentoDet, PstrDependenciaDet, PstrVendedor, PstrSucursal, PstrCCosto, PstrSubCCosto, Now.Date, Now.Date, False, "0", 0, 1, obj_variables_globales)
	End Sub

	Public Shared Sub CreaDocumentoAuxiliarProductos(ByVal PTransaccionP As String, ByVal PTransaccionS As String, ByVal PDocumento As Long, ByVal PdatFecha As Date, ByVal PstrTercero As String, ByVal PStrBodega As String, ByVal PintPorcentaje As Single, ByVal PstrMoneda As String, PBolBodegaDetalle As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim PstrProducto As String
		Dim PstrLote As String
		Dim PstrTalla As String
		Dim PstrColor As String
		Dim PstrSerie As String
		Dim PstrSerie1 As String
		Dim PstrSerie2 As String
		Dim PStrDescripcion1 As String
		Dim PintCantidad As Double
		Dim PIntValorU As Double
		Dim PIntCosto As Double
		Dim IntRetFte As Double
		Dim PBolIva As Boolean
		Dim PintValorUnitarioTr As Byte
		Dim PstrDependenciaDet As String
		Dim PstrVendedor As String
		Dim PstrSucursal As String
		Dim PstrCCosto As String
		Dim PstrSubCcosto As String
		Dim PstrBodegaDet As String
		Dim Strsql As String
		Dim PintValorMoneda As Double
		Dim PIntPorDescuentoDet As Single
		Dim PDatFecha1 As Date
		Dim PDatFecha2 As Date
		Dim PstrUnidad As String
		Dim BolGratis As Boolean
		Dim PstrUbicacion As String
		PstrBodegaDet = PStrBodega

		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim IdEdicion As Integer = Cl_VariablesGlobales.IdEdicion
		Dim FechaNula As Date = Cl_VariablesGlobales.FechaNula

		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			IdEdicion = obj_variables_globales.IdEdicion
			FechaNula = obj_variables_globales.FechaNula
		End If


		If PstrMoneda <> "01" And PstrMoneda <> "0" Then
			PintValorMoneda = Cl_FuncionesBD.GetMonedaCambio(PstrMoneda, PdatFecha.Date, True, True, obj_variables_globales)
			If IdEdicion <> 3 Then
				PintValorMoneda = 1
			End If
		Else
			PintValorMoneda = 1

		End If


		PintValorUnitarioTr = Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionS, "IntPrecioUnitario", obj_variables_globales)

		Strsql = "SELECT StrProducto as Producto" & vbCrLf
		Strsql += ",StrTercero as Tercero" & vbCrLf
		Strsql += ",StrLote as Lote" & vbCrLf
		Strsql += ",TblDetalleDocumentos.StrUnidad as Unidad" & vbCrLf
		Strsql += ",StrTalla as Talla" & vbCrLf
		Strsql += ",StrColor as Color" & vbCrLf
		Strsql += ",StrSerie as Serie" & vbCrLf
		Strsql += ",StrSerie1 as Serie1" & vbCrLf
		Strsql += ",StrSerie2 as Serie2" & vbCrLf
		Strsql += ",IntCantidadDoc as Cantidad" & vbCrLf
		Strsql += ",IntValorUnitario as VrUnitario" & vbCrLf
		Strsql += ",IntValorCosto as VrCosto" & vbCrLf
		Strsql += ",IntPorDescuento as PorDescuento" & vbCrLf
		Strsql += ",IntBodega as Bodega" & vbCrLf
		Strsql += ",StrVendedor as Vendedor" & vbCrLf
		Strsql += ",StrSucursal as Sucursal" & vbCrLf
		Strsql += ",StrCCosto as CCosto" & vbCrLf
		Strsql += ",StrSubCCosto as SubCCosto" & vbCrLf
		Strsql += ",StrVinculado as Dependencia" & vbCrLf
		Strsql += ",TblDetalleDocumentos.DatFecha1 as Fecha1" & vbCrLf
		Strsql += ",TblDetalleDocumentos.DatFecha2 as Fecha2" & vbCrLf
		Strsql += ",TblDetalleDocumentos.StrDescripcion1 as Descripcion1" & vbCrLf
		Strsql += ",TblDetalleDocumentos.IntGratis as Gratis" & vbCrLf
		Strsql += ",TblDetalleDocumentos.StrUbicacion as Ubicacion " & vbCrLf
		Strsql += ",TblDetalleDocumentos.IntReteFte as ReteFuente  " & vbCrLf
		If PintPorcentaje > 0 Then
			Strsql += "FROM TblProductos INNER JOIN TblDetalleDocumentos  ON TblProductos.StrIdProducto = TblDetalleDocumentos.StrProducto" & vbCrLf
		Else
			Strsql += "FROM  TblDetalleDocumentos" & vbCrLf
		End If
		Strsql += "WHERE TblDetalleDocumentos.IntTransaccion= '" & PTransaccionP & "'" & vbCrLf
		Strsql += "AND TblDetalleDocumentos.IntDocumento = " & PDocumento & vbCrLf
		Strsql += "AND TblDetalleDocumentos.IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "AND TblDetalleDocumentos.IntCantidadDoc <>0" & vbCrLf
		Strsql += "ORDER BY TblDetalleDocumentos.IntId" & vbCrLf
		If PintPorcentaje > 0 Then
			'ojo no se para que esta
			'    Strsql = Strsql & " AND TblProductos.IntMarcado=1"
		End If




		Dim Cmd As Cl_EjecutarSQL
		Dim Lector As DataTable
		Cmd = New Cl_EjecutarSQL(1)
		If Not IsNothing(obj_variables_globales) Then
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
		End If

		Lector = New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1", True, obj_variables_globales).Tables("TB1")
		Dim J As Integer
		For J = 0 To Lector.Rows.Count - 1
			PstrProducto = Lector.Rows(J)("Producto")
			'If PstrProducto = "PTN020211" Then
			'PstrProducto = PstrProducto
			'End If
			PstrLote = Lector.Rows(J)("Lote")
			PstrTalla = Lector.Rows(J)("Talla")
			PstrColor = Lector.Rows(J)("Color")
			PstrSerie = Lector.Rows(J)("Serie")
			PstrSerie1 = Lector.Rows(J)("Serie1")
			PstrSerie2 = Lector.Rows(J)("Serie2")
			PstrUnidad = Lector.Rows(J)("Unidad")
			Try
				PStrDescripcion1 = Lector.Rows(J)("Descripcion1")
			Catch ex As Exception
				PStrDescripcion1 = ""
			End Try
			PDatFecha1 = If(IsDate(Lector.Rows(J)("Fecha1")), Lector.Rows(J)("Fecha1"), FechaNula)
			PDatFecha2 = If(IsDate(Lector.Rows(J)("Fecha2")), Lector.Rows(J)("Fecha2"), FechaNula)
			PintCantidad = Lector.Rows(J)("Cantidad")
			PIntPorDescuentoDet = Lector.Rows(J)("PorDescuento")
			PstrDependenciaDet = Lector.Rows(J)("Dependencia")
			PstrVendedor = Lector.Rows(J)("Vendedor")
			PstrSucursal = Lector.Rows(J)("Sucursal")
			PstrCCosto = Lector.Rows(J)("CCosto")
			PstrSubCcosto = Lector.Rows(J)("SubCCosto")
			IntRetFte = Lector.Rows(J)("ReteFuente") * PintValorMoneda

			If PBolBodegaDetalle Then
				PstrBodegaDet = Lector.Rows(J)("Bodega")
			End If

			If Cl_FuncionesBD.GetTransaccionCampoInteger(PTransaccionP, "IntTerceroDet", obj_variables_globales) = 1 Then
				PstrTercero = Lector.Rows(J)("Tercero")
			End If

			Select Case PintValorUnitarioTr
				Case 2
					PIntValorU = (Lector.Rows(J)("VrCosto") * PintValorMoneda) / PintCantidad
				Case Else
					PIntValorU = Lector.Rows(J)("VrUnitario") * PintValorMoneda
			End Select
			'PIntCosto = (Lector.Rows(J)("VrCosto") * PintValorMoneda) / PintCantidad
			PIntCosto = Lector.Rows(J)("VrCosto")
			BolGratis = Lector.Rows(J)("Gratis")
			PstrUbicacion = Lector.Rows(J)("Ubicacion")
			PBolIva = Cl_FuncionesBD.GetTerceroIva(PstrTercero, PTransaccionS, obj_variables_globales)



			Call CreaDocumentoAuxiliarDetalle(PstrTercero, PTransaccionS, PDocumento, PstrProducto, PstrUnidad, PstrLote, PstrTalla, PstrColor, PstrSerie, PstrSerie1, PstrSerie2, PStrDescripcion1, PintCantidad, PIntValorU, PIntCosto, PintPorcentaje, PstrBodegaDet, PBolIva, PIntPorDescuentoDet, PstrDependenciaDet, PstrVendedor, PstrSucursal, PstrCCosto, PstrSubCcosto, PDatFecha1, PDatFecha2, BolGratis, PstrUbicacion, IntRetFte, PintValorMoneda, obj_variables_globales)


		Next J
	End Sub


	Public Shared Sub CreaDocumentoAuxiliarDetalle(ByVal PTercero As String, ByVal PstrTransaccion As String, ByVal PintDocumento As Long, ByVal PstrProducto As String, ByVal PStrUnidad As String, ByVal PstrLote As String, ByVal PstrTalla As String, ByVal PstrColor As String, ByVal PstrSerie As String, ByVal PstrSerie1 As String, ByVal PstrSerie2 As String, ByVal PstrDescripcion1 As String, ByVal PIntCantidadProducto As Double, ByVal PIntValorU As Double, ByVal PIntValorCosto As Double, ByVal PintPorcentaje As Single, ByVal PIntBodega As String, ByVal PBolIva As Boolean, ByVal PIntPorDescuento As Single, ByVal PstrDependencia As String, ByVal PstrVendedor As String, ByVal PStrSucursal As String, ByVal PstrCCosto As String, ByVal PstrSubCCosto As String, ByVal PdatFecha1 As Date, ByVal PdatFecha2 As Date, ByVal PBolGratis As Boolean, ByVal Strubicacion As String, Optional ByVal PIntRetFte As Double = 0, Optional ByVal PintValorMoneda As Double = 1, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Msg As String = ""
		Dim PIntCantidadInv As Double

		PIntCantidadInv = PIntCantidadProducto
		If PintPorcentaje = 0 Then
			PintPorcentaje = 1
		End If
		PIntValorU = PIntValorU * PintPorcentaje
		Cl_FuncionesDoc.CreaDetalleDocumentos(PstrTransaccion, PintDocumento, PstrProducto, PStrUnidad, PstrLote, PstrTalla, PstrColor, "0", PTercero, PIntCantidadProducto, PIntCantidadInv, PIntValorU, PstrSerie, PstrSerie1, "0", "0", 1, PdatFecha1, PdatFecha2, PIntBodega, False, 0, PIntPorDescuento, PstrDependencia, PstrVendedor, PStrSucursal, PstrCCosto, PstrSubCCosto, 0, PIntValorCosto, PstrDescripcion1, True, 1, Msg, False, PBolGratis, 0, PIntRetFte, Strubicacion, False, PintValorMoneda, Nothing, False, obj_variables_globales)
	End Sub



	''' <summary>
	''' Sql Documento Ppal
	''' </summary>
	''' <param name="PBolDesdeImprimir ">Indica si se esta cargando el sql desde el boton imprimir</param>
	''' <returns>String</returns>
	''' <remarks>Juan Cardona</remarks>
	Public Shared Function GetSqlDoc(ByVal PDocumentoG As TblDocumentos, ByVal PTransaccionG As TblTransacciones, ByVal PIntFormato As Integer, Optional ByVal PBolDesdeImprimir As Boolean = False, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Try
			Return Cl_FuncionesFormatos.GetSqlDocumentos(PTransaccionG.IntIdTransaccion, PDocumentoG.IntDocumento, PIntFormato, PBolDesdeImprimir, obj_variables_globales)
		Catch ex As Exception
			Throw ex
		End Try
	End Function

	''' <summary>
	''' SQL Detalle Documentos
	''' </summary>
	''' <returns>SQL DETALLE</returns>
	''' <remarks></remarks>
	Public Shared Function GetSqlDetalleDoc(ByVal PDocumentoG As TblDocumentos, ByVal PTransaccionG As TblTransacciones, ByVal Pcondicion As String, PAgrupado As Byte, ByVal PFormato As Integer, ByVal PAgrupaDetalle As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Try
			Return Cl_FuncionesFormatos.GetSqlDetDoc(PTransaccionG.IntIdTransaccion, PDocumentoG.IntDocumento, Pcondicion, PAgrupado, PFormato, PAgrupaDetalle, obj_variables_globales)

		Catch ex As Exception
			Throw ex
		End Try
	End Function

	''' <summary>
	''' Sql impresion detalle cartera
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function GetSqlAnexoDoc(ByVal NumRep As Byte, ByVal PIntFormato As Integer, ByVal PDocumentoG As TblDocumentos, ByVal PTransaccionG As TblTransacciones, Optional ByVal Forma As Object = 0, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		'Dim Formato As Integer
		Try
			Try
				If Forma = 0 Then
					Forma = New Form
				End If
			Catch ex As Exception

			End Try


			Return Cl_FuncionesFormatos.GetSqlAnexo(Forma, NumRep, PIntFormato, PTransaccionG.IntIdTransaccion, PDocumentoG.IntDocumento, obj_variables_globales)
		Catch ex As Exception
			Throw ex
		End Try

	End Function

	Public Shared Function CreaDoc(ByVal BTransaccionPedido As String, ByVal BDocumento As Long, ByVal BolPedido As Boolean, ByVal TransaccionG As TblTransacciones, ByRef PintDocumentoNuevo As Long, ByRef DxErrorProvider As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider, Optional ByRef PBolFoco As Boolean = False) As Boolean
		Dim StrSql As String
		Dim Fecha As Date
		Dim Vence As Date
		Dim Plazo As Integer
		Dim Msg As String = ""
		Dim Tercero As String
		Dim Dependencia As String
		Dim Creadocumento As Boolean

		Try

			Select Case TransaccionG.IntPlazoDoc
				Case 0
					Plazo = Cl_FuncionesBD.GetTerceroCampoInteger(Cl_FuncionesBD.GetDocumentoCampoString(BTransaccionPedido, BDocumento, "StrTercero"), "IntPlazo")
				Case 1
					Plazo = Cl_FuncionesBD.GetDocumentoPlazo(BTransaccionPedido, BDocumento)
				Case 2
					Plazo = 0
				Case Else
					Plazo = 0

			End Select
			Dim forms As New Form



			If Cl_FuncionesBD.ValidaFechaPeriodo(forms, Date.Now.Date, False) = False Then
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

			Tercero = Cl_FuncionesBD.GetDocumentoCampoString(BTransaccionPedido, BDocumento, "StrTercero")
			Dim TblTercero As New HgiComboTabla
			TblTercero.TxtClave.Text = Tercero

			Dependencia = Cl_FuncionesBD.GetDocumentoCampoString(BTransaccionPedido, BDocumento, "IntVinculado")
			Dim TblDependencia1 As New HgiComboTabla
			TblDependencia1.TxtClave.Text = Tercero

			If Cl_FuncionesDoc.ValidarTercero(TblTercero, TblDependencia1, TransaccionG.IntIdTransaccion, Fecha, TryCast(TblTercero.TxtClave, BaseEdit), DxErrorProvider) = 2 Then
				Creadocumento = False
				PBolFoco = True
			End If
			'If Cl_FuncionesBD.GetTerceroCampoByte(Tercero, "intTEstado") = 0 Then
			'Cl_FuncionesForms.MensajeCritico("Tercero Inactivo")
			'Creadocumento = False
			'End If



			If Creadocumento = True Then
				'se valida si el documento es cero para asiganar un numero
				If PintDocumentoNuevo = "0" Then
					PintDocumentoNuevo = Cl_FuncionesBD.GetDocumentoConsecutivo(TransaccionG.IntIdTransaccion) + 1
				End If



				StrSql = "Select IntEmpresa" & vbCrLf
				StrSql += ",'" & TransaccionG.IntIdTransaccion & "'" & vbCrLf
				StrSql += "," & PintDocumentoNuevo & vbCrLf
				StrSql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrSql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
				StrSql += ",'" & Fecha & "'"
				StrSql += ",'" & Vence & "'"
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
				StrSql += ",'" & Date.Now & "'" & vbCrLf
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
				StrSql += "And IntTransaccion = '" & BTransaccionPedido & "'" & vbCrLf
				StrSql += "AND IntDocumento = " & BDocumento & vbCrLf


				Creadocumento = Cl_FuncionesBD.TblDocumentosInsertar(StrSql, 1, Msg, False, Cl_VariablesGlobales.EmpresaActual, TransaccionG.IntIdTransaccion, PintDocumentoNuevo, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)
				Try
					Dim CmdDescuento = New Cl_EjecutarSQL()
					Dim dt As DataTable = New DataTable()
					Dim i As Integer
					StrSql = Cl_FuncionesBD.GetTblDescuentoFin(BTransaccionPedido, BDocumento)
					dt = CmdDescuento.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

					If dt.Rows.Count > 0 Then
						For i = 0 To dt.Rows.Count - 1
							dt.Rows(i)("Fecha") = Cl_FuncionesFecha.SumaFecha(Fecha, DateInterval.Day, dt.Rows(i)("Dias"))
							Cl_FuncionesBD.CreaDescuentoFin(TransaccionG.IntIdTransaccion, PintDocumentoNuevo, dt.Rows(i)("Fecha"), dt.Rows(i)("DescFin"), dt.Rows(i)("Cpto"), dt.Rows(i)("Dias"))
						Next
					End If
				Catch ex As Exception

				End Try


			End If
			Return Creadocumento
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
		Return Creadocumento
	End Function

	Public Shared Sub GeneraCostoXEtapas(ByVal DocumentoG As TblDocumentos, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Try
			Dim StrSql As String
			Dim ValorTotal As Double
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
			Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual

			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
				AgnoActual = obj_variables_globales.AgnoActual
				PeriodoActual = obj_variables_globales.PeriodoActual
			End If

			'Se consulta el valor total de los documentos relacionados
			ValorTotal = Cl_FuncionesBD.GetCostoXEtapasProduccion(DocumentoG.IntTranAux, DocumentoG.IntDocRef, obj_variables_globales)
			'se actualiza el valor unitario, total y costo segun la informacion anteriormente consultada
			StrSql = "Update TblDetalleDocumentos" & vbCrLf
			StrSql += "Set IntValorUnitario = " & ValorTotal & "/Intcantidad" & vbCrLf
			StrSql += ", IntValorTotal = " & ValorTotal & vbCrLf
			StrSql += ", IntValorCosto = " & ValorTotal & vbCrLf
			StrSql += "WHERE IntEmpresa=" & EmpresaActual & vbCrLf
			StrSql += "And IntTransaccion='" & DocumentoG.IntTranAux & "'" & vbCrLf
			StrSql += "AND IntDocumento=" & DocumentoG.IntDocRef & vbCrLf
			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)
			'totaliza el documento
			TotalizaDocumento(DocumentoG.IntTranAux, DocumentoG.IntDocRef, 0, 0, 0, DocumentoG.IntAnoCartera, DocumentoG.IntPeriodoCartera, 0, True, obj_variables_globales)
			'procesa inventario
			Dim proceso As New CL_FuncionesInv()
			'se captura la fecha del documento
			Dim FechaDoc As DateTime = Cl_FuncionesBD.GetDocumentoCampoFecha(DocumentoG.IntTranAux, DocumentoG.IntDocRef, "DatFecha", obj_variables_globales)
			If AgnoActual = Year(FechaDoc) Then
				'Se guardan el año y el perido actual
				Dim AnoActual As Integer = AgnoActual
				Dim peridoActual As Integer = PeriodoActual

				'se asigna el año y el periodo del documento para procesar inventario
				AgnoActual = Year(FechaDoc)
				PeriodoActual = Month(FechaDoc)
				'se realiza proceso de inventario en cada periodo
				For i = PeriodoActual To peridoActual

					PeriodoActual = PeriodoActual
					Dim FechaFinal As DateTime = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaInicial", obj_variables_globales)

					Dim procesoInv As New CL_FuncionesInv()
					procesoInv.GeneraInventario(AgnoActual, PeriodoActual, "0", 0, 1, 1, 0, FechaFinal, "0", 0, 0, True, obj_variables_globales)
					PeriodoActual = PeriodoActual + 1
				Next

				'se deja el año y el periodo en el que estaba el usuario
				AgnoActual = AnoActual
				PeriodoActual = peridoActual
			Else
				Cl_FuncionesForms.MensajeAdvierte("El documento referencia pertenece a un año diferete, se debe procesar el invenatario desde el año y perido del documento referencia", obj_variables_globales)
			End If

			proceso = Nothing
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Public Shared Function insertarDetalleBalanzaProceso(ByVal PstrCodigoEanDoc As String, ByVal PstrBodega As String, ByVal PstrTransaccion As String, ByVal PIntDocumento As Long, ByVal GStrTercero As String, ByVal PVinculado As String, ByVal GIntPorDescuentoDoc As Double) As String

		Dim strSQL As String
		Dim msg As String
		Dim registros As Integer
		Dim des As Double
		Try
			strSQL = "Select Count(*) FROM TblBalanzaRegistros" & vbCrLf
			strSQL += "Where  StrEANDoc = '" & PstrCodigoEanDoc & "'" & vbCrLf
			strSQL += " And IntBodega = '" & PstrBodega & "'" & vbCrLf
			strSQL += " And DatFecha = '" & Date.Now & "'" & vbCrLf
			registros = Cl_VariablesGlobales.RetornaSql(strSQL)
			'se valida que existan registros para ingresar
			If registros > 0 Then

				strSQL = "select IntBodega as Bodega" & vbCrLf
				strSQL += ", StrEANDoc as Ticket, StrProducto as Producto" & vbCrLf
				strSQL += "FROM TblBalanzaRegistros" & vbCrLf
				strSQL += "Where  StrEANDoc = '" & PstrCodigoEanDoc & "'" & vbCrLf
				strSQL += " And IntBodega = '" & PstrBodega & "'" & vbCrLf
				strSQL += " And DatFecha = '" & Date.Now.Date & "'" & vbCrLf
				strSQL += " and Strproducto not in (select StrIdProducto from tblProductos)" & vbCrLf
				msg = "Los siguientes productos no estan creados en el ERP y se encuentran registrados en el Ticket" & vbCrLf
				msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
				If Cl_FuncionesForms.MensajedeInconsistencia(strSQL, msg) = False Then
					Return ""
				End If


				'inserta el detalle segun los items encontrados en la tabla

				strSQL = " Select " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				strSQL += " , '" & PstrTransaccion & "'" & vbCrLf
				strSQL += ", " & PIntDocumento & vbCrLf
				strSQL += ", StrProducto " & vbCrLf
				strSQL += ", '" & PstrBodega & "'" & vbCrLf
				strSQL += ", IntCantidad " & vbCrLf
				strSQL += ", IntCantidad " & vbCrLf
				strSQL += ",TblProductos.IntPrecio1  " & vbCrLf
				strSQL += ",TblProductos.StrUnidad  " & vbCrLf
				strSQL += ",'" & PstrCodigoEanDoc & "'" & vbCrLf
				strSQL += ", StrVendedor" & vbCrLf
				strSQL += " FROM            TblBalanzaRegistros
                        Left JOIN  TblProductos ON TblBalanzaRegistros.StrProducto = TblProductos.StrIdProducto "
				strSQL += "Where IntBodega = '" & PstrBodega & "'" & vbCrLf
				strSQL += " And TblBalanzaRegistros.StrEANDoc = '" & PstrCodigoEanDoc & "'" & vbCrLf
				strSQL += " And DatFecha = '" & Date.Now.Date & "'" & vbCrLf
				Dim Cmd As Cl_EjecutarSQL
				Dim Lector As DataTable
				Cmd = New Cl_EjecutarSQL(1)
				Lector = New DataTable
				Lector = Cmd.SelectSqlDataSet(strSQL, "TB1").Tables("TB1")
				Dim J As Integer
				For J = 0 To Lector.Rows.Count - 1
					des = Cl_FuncionesBD.GetPorcentajeDescuentoAplicar(GStrTercero, PVinculado, Lector.Rows(J)("StrProducto"), PstrTransaccion, GIntPorDescuentoDoc, 0, PstrBodega)
					Dim Precio As Double
					Precio = Cl_FuncionesBD.GetProductoPrecio(PstrBodega, GStrTercero, Lector.Rows(J)("StrProducto"), "0", Date.Now, PVinculado)

					'Se valida si existe el vendedor asociado en el ticket
					If Cl_FuncionesBD.GetVendedorCampoString(Lector.Rows(J)("StrVendedor"), "StrIdVendedor") = Nothing Then
						Cl_FuncionesForms.MensajeAdvierte("Vendedor no exite, verifique porfavor." & vbCrLf & vbCrLf & "Registro: " & J + 1 & vbCrLf & "Vendedor: " & Lector.Rows(J)("StrVendedor") & vbCrLf & "Producto: " & Lector.Rows(J)("StrProducto"))
						Lector.Rows(J)("StrVendedor") = "0"
					End If

					CreaDetalleDocumentos(PstrTransaccion, PIntDocumento, Lector.Rows(J)("StrProducto"), Lector.Rows(J)("StrUnidad"), "0", "0", "0", "0", "0", Lector.Rows(J)("IntCantidad"), Lector.Rows(J)("IntCantidad"), Precio, PstrCodigoEanDoc & J, "0", "0", PstrCodigoEanDoc, 1, Date.Now.Date, Date.Now.Date, PstrBodega, 0, 0, des, "0", Lector.Rows(J)("StrVendedor"), "0", "0", "0", 0, 0, "", False, 1, "", False)
				Next



				'si se inserto correctamente marca la factura como procesada
				If Cl_Funciones.EjecutaInstruccion(strSQL, 1) = "OK" Then
					strSQL = "Update  TblBalanzaRegistros  set IntFacturado = 1"
					strSQL += "Where IntBodega = '" & PstrBodega & "'" & vbCrLf
					strSQL += " And TblBalanzaRegistros.StrEANDoc = '" & PstrCodigoEanDoc & "'" & vbCrLf
					strSQL += " And DatFecha = '" & Date.Now & "'" & vbCrLf
					Cl_Funciones.EjecutaInstruccion(strSQL, 1)
				End If

				Return "OK"

			Else
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeInforma("No se Encontro Ticket Registrado")
				Return "No se Encontro Ticket Registrado"
			End If
		Catch ex As Exception
			Throw ex
		End Try

	End Function
	''' <summary>
	''' Inserta el encabezado de un nuevo documento utilizando la información del documento temporal,
	''' modificando únicamente la fecha de grabación.
	''' </summary>
	''' <param name="PTransaccion">Código de transacción.</param>
	''' <param name="Temporal">Código del documento temporal.</param>
	''' <param name="Documento">Código del documento a insertar.</param>
	''' <param name="msj">Mensaje que indica el resultado de la operación.</param>
	''' <returns>
	''' 0 si el registro se almacenó correctamente.
	''' 1 si el registro ya existe (violación de PRIMARY KEY).
	''' 2 si ocurrió un error durante la ejecución.
	''' </returns>

	Public Shared Function InsertarEncabezadoDocumento(ByVal PTransaccion As String, ByVal Temporal As String, ByVal Documento As String, ByRef msj As String) As Integer

		Dim strSQL As String
		Dim msg As String
		Try
			strSQL = "DECLARE @ColumnasComoString VARCHAR(MAX);" & vbCrLf
			strSQL += "DECLARE @ConsultaDinamica NVARCHAR(MAX);" & vbCrLf

			'Se obtienen los campos de la tabla TblDocumentos
			strSQL += "SELECT @ColumnasComoString = COALESCE(@ColumnasComoString + ', ', '') + COLUMN_NAME" & vbCrLf
			strSQL += "FROM INFORMATION_SCHEMA.COLUMNS" & vbCrLf
			strSQL += "WHERE TABLE_NAME = 'TblDocumentos';" & vbCrLf

			'Se obtinen los campos de la tabla TblDocumentos modificando el documento y la fecha para insertarlos
			strSQL += "DECLARE @ColumnasComoStringInsert VARCHAR(MAX);" & vbCrLf

			strSQL += "SELECT @ColumnasComoStringInsert = COALESCE(@ColumnasComoStringInsert + ', ', '') + " & vbCrLf
			strSQL += "CASE  WHEN COLUMN_NAME = 'IntDocumento' THEN '" & Documento & "'" & vbCrLf
			strSQL += "WHEN COLUMN_NAME = 'DatFechaGra' THEN '''" & Now & "'''" & vbCrLf
			strSQL += "Else COLUMN_NAME End" & vbCrLf
			strSQL += "FROM INFORMATION_SCHEMA.COLUMNS" & vbCrLf
			strSQL += "WHERE TABLE_NAME = 'TblDocumentos';" & vbCrLf

			'Se genera el insert en TblDocumentos
			strSQL += "SET @ConsultaDinamica = " & vbCrLf
			strSQL += "'INSERT INTO TblDocumentos (' + @ColumnasComoString + ')' +" & vbCrLf
			strSQL += " 'SELECT ' + @ColumnasComoStringInsert +" & vbCrLf
			strSQL += "' FROM TblDocumentos' +" & vbCrLf
			strSQL += "' WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & "' +" & vbCrLf
			strSQL += "' AND IntTransaccion = ''" & PTransaccion & "''' +" & vbCrLf
			strSQL += "' AND IntDocumento = " & Temporal & "';" & vbCrLf

			strSQL += "EXEC sp_executesql @ConsultaDinamica;" & vbCrLf

			msg = Cl_Funciones.EjecutaInstruccion(strSQL, 0)

			Select Case True
				Case msg = "OK"
					msj = "Registro almacenado correctamente"
					Return 0
				Case msg.Contains("PRIMARY KEY")
					msj = "Registro ya existe"
					Return 1
				Case Else
					msj = msg
					Return 2
			End Select

		Catch ex As Exception
			Throw ex
		End Try

	End Function

End Class
