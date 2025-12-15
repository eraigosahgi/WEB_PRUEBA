Option Explicit On
Imports System.IO
Imports System.Threading
Imports FworkHgi
Imports HGInetControladores.My.Resources
Imports ConexionDatosHGInet
Imports LibreriaGlobalHGInet
Imports System.Windows.Forms
Imports HgiCrmPuntos.PuntosColombia
Imports HgiCrmPuntos.Enumerables
Imports HGInetFeAPI.ServicioDocumento
Imports LibreriaGlobalHGInet.Funciones
Imports LibreriaGlobalHGInet.RegistroLog
Imports HGIFe

Public Class Cl_FuncionesGenerales


	Public Shared CodRespuesta As IList(Of String) = New List(Of String)
	Public Shared CodigoRespuestaMensaje As CodigoRespuesta = CodigoRespuesta.ERROR_AGREGAR
	Public Shared NumF As Byte = 0
	Public Shared FormatoCargado(NumF) As Boolean
	Public Shared trd(NumF) As Thread
	Public Shared ImprimeAnexo(NumF) As Boolean
	Public Shared IntTipoFormato(NumF) As Integer
	Public Shared GrupoDetalle(NumF) As Boolean
	Public Shared Agrupa(NumF) As Boolean
	Public Shared AgrupaDetalle(NumF) As Boolean
	Public Shared AnexoSoloTr(NumF) As Boolean
	Public Shared ActualizaVal(NumF) As Byte
	Public Shared Destino(NumF) As Integer
	Public Shared SeparaDoc(NumF) As Boolean
	Public Shared SolicitarImp(NumF) As Boolean
	Public Shared NroRegDocumentos(NumF) As Integer
	Public Shared Reporte(NumF) As InformeDocumentosHgi
	Public Shared SubReporteDetalleDoc(NumF) As SubInformeDetalleDoc
	Public Shared SubReporteAnexo(NumF) As SubInformeCartera
	Public Shared ProcesoInv As New CL_FuncionesInv()
	Public Shared informe As Cl_Informes = New Cl_Informes(New Form)
	Public Shared trdCargamov As Thread = New Thread(DirectCast(Sub() ProcesoInv.GeneraInventario(2018, 1, "0", 0, 1, 0, 0, Date.Now.Date, "0", 0, 0, False), ThreadStart))
	Dim FormatoBtnAnexo = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
	Public Shared ContabilizandoEnsamble As Boolean
	''' <summary>
	''' Proceso general para guardar documento
	''' </summary>
	''' <param name="PProcesos">True para Realiza proceso de inventario e Interfaz a contabilidad</param>
	''' <param name="PSoloTotaliza">True Para indicar si solo genera los totales y no realiza ningun otro proceso</param>
	''' <param name="PProductoAnt">Producto En el detalle para validar lista de chequeo y actividad posventa</param>
	''' <param name="PDocumentoG">Objeto tipo TblDocumento con todos los parametros del documento </param>
	''' <param name="PTransaccionG">Objeto tipo Tbltransaccion con todos los parametos de la transaccion que se esta guardando</param>
	''' <param name="PCambioValor">Indica si el valor del parametro 1 fue cambiado en el documento</param>
	''' <param name="BolExiste">indica si el documento ya existe</param>
	''' <param name="PTotalesManual">indica si los valores de retencion son manuales </param>
	''' <param name="PCmdDet"> CMD con el detalle del documento</param>
	''' <param name="PCmdCuotas">CMD con las cuotas del documento</param>
	''' <param name="PEnvioCorreo">Envio de correo de forma automatica False=no envia True=envia correo</param>
	''' <param name="PForma">Form de documentos solo para las aplicaciones de escritorio</param>
	''' <param name="PTransaccionFacturaE">True si es una transaccion que genera documentos Electronicos y genera proceso de FacturaE</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function Grabar(ByVal PProcesos As Boolean, ByVal PSoloTotaliza As Boolean, ByVal PProductoAnt As String, ByRef PDocumentoG As TblDocumentos, ByRef PTransaccionG As TblTransacciones, ByVal PCambioValor As Boolean, ByRef BolExiste As Boolean, ByVal PTotalesManual As Integer, ByVal PCmdDet As Cl_EjecutarSQL, ByVal PCmdCuotas As Cl_EjecutarSQL, ByVal PEnvioCorreo As Boolean, ByVal PFormato As Integer, Optional ByVal PForma As Object = 0, Optional ByVal PTransaccionFacturaE As Boolean = False, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Respuesta
		Dim resultado As Respuesta
		Dim grabar_validado As Boolean
		CodRespuesta.Clear()

		Try

			If Not IsNothing(obj_variables_globales) Then
				PCmdDet.CerrarConexionSQL()
				PCmdDet = New Cl_EjecutarSQL(obj_variables_globales)

				PCmdCuotas.CerrarConexionSQL()
				PCmdCuotas = New Cl_EjecutarSQL(obj_variables_globales)
			End If

			If PTransaccionFacturaE = True Then
				If Cl_FuncionesBD.ValidaModificarDocumento(PTransaccionG.IntIdTransaccion, PDocumentoG.IntDocumento, obj_variables_globales) Then
					grabar_validado = True
				Else
					'Si esta en el estado 94, es por que paso algo al envio y el documento esta bloqueado y solo se puede enviar de nuevo a la plataforma
					Dim FacturaE As DataTable = Cl_FuncionesBD.GetTabla("TblFacturaE", PTransaccionG.IntIdTransaccion, PDocumentoG.IntDocumento, obj_variables_globales)
					If FacturaE.Rows.Count <> 0 Then
						If FacturaE.Rows(0)("IntProceso") = 94 Then
							CodRespuesta.Add("1")
							Return ObtenerMensajeRespuesta(CodRespuesta, CodigoRespuestaMensaje)
						Else
							CodRespuesta.Add("18")
							Return ObtenerMensajeRespuesta(CodRespuesta, CodigoRespuestaMensaje)
						End If
					End If
				End If

			Else
				grabar_validado = True
			End If

			If grabar_validado = True Then

				resultado = GuardarEncabezadoDocumento(PDocumentoG, PTransaccionG, obj_variables_globales)

				If resultado.Codigo = CodigoRespuesta.OK Then
					resultado = GrabarDetalleDocumento(PDocumentoG, PTransaccionG, PProductoAnt, PSoloTotaliza, PCmdDet, PCambioValor, BolExiste, PTotalesManual, PCmdCuotas, PFormato, obj_variables_globales)
					'Procesa las cuotas del documento
					If PCmdCuotas IsNot Nothing Then
						'Guarda las cuotas del documentos
						If GuardarCuotas(PCmdCuotas) = False Then
							CodRespuesta.Add("17")
						End If

					End If
					If resultado.Codigo = CodigoRespuesta.OK Then

						GrabarProcesosDocumento(PDocumentoG, PTransaccionG, PTotalesManual, PCambioValor, PSoloTotaliza, PProcesos, BolExiste, PEnvioCorreo, PFormato, PForma, PTransaccionFacturaE, False, False, obj_variables_globales)
					Else
						Return resultado
					End If
				Else
					Return resultado
				End If

				If CodRespuesta.Count = 0 Then
					CodRespuesta.Add("1")
				End If
			End If

			Return ObtenerMensajeRespuesta(CodRespuesta, CodigoRespuestaMensaje)
		Catch ex As Exception
			Throw ex
		End Try
	End Function
	''' <summary>
	''' Guarda el encavezado del documento y hace las validaciones
	''' </summary>
	''' <param name="PDocumentoG">Objeto tipo TblDocumento con todos los parametros del documento </param>
	''' <param name="PTransaccionG">Objeto tipo Tbltransaccion con todos los parametos de la transaccion que se esta guardando</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function GuardarEncabezadoDocumento(ByRef PDocumentoG As TblDocumentos, ByRef PTransaccionG As TblTransacciones, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Respuesta

		Try

			Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
			Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
			Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
			Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
			Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal

			If Not IsNothing(obj_variables_globales) Then
				IdAplicativo = obj_variables_globales.IdAplicativo
				AgnoActual = obj_variables_globales.AgnoActual
				PeriodoActual = obj_variables_globales.PeriodoActual
				FechaInicial = obj_variables_globales.FechaInicial
				FechaFinal = obj_variables_globales.FechaFinal
			End If

			Cl_Versiones.EstablecerConfiguracionRegional()
			Dim repuesta As List(Of String) = New List(Of String)()

			''Validación si la transaccion  tiene control de valida periodo

			If PTransaccionG.IntControlPeriodo = 0 Then
				''Validación si fecha esta dentro del periodo
				If Cl_FuncionesBD.ValidaFechaPeriodoGenerica(PDocumentoG.DatFecha, FechaInicial, FechaFinal, False) = False Then
					repuesta.Add("2")
					Return ObtenerMensajeRespuesta(repuesta, CodigoRespuestaMensaje, Nothing, obj_variables_globales)
				End If
			End If

			'validacion si la transaccion controla fecha y bloquea fecha
			Select Case ValidaFechaDocumento(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, PDocumentoG.DatFecha, obj_variables_globales)
				Case 1
					repuesta.Add("3")
					Return ObtenerMensajeRespuesta(repuesta, CodigoRespuestaMensaje, Nothing, obj_variables_globales)
				Case 2
					repuesta.Add("4")
					Return ObtenerMensajeRespuesta(repuesta, CodigoRespuestaMensaje, Nothing, obj_variables_globales)
			End Select
			'valida si el perido esta guardado
			If GetPeriodoAbierto(AgnoActual, PeriodoActual, IdAplicativo) = False Then
				repuesta.Add("5")
				Return ObtenerMensajeRespuesta(repuesta, CodigoRespuestaMensaje, Nothing, obj_variables_globales)
			End If
			'valida el estado de la transaccion  si esta inactivo no graba la transaccion.
			If PTransaccionG.IntEstado = 0 Then
				repuesta.Add("6")
				Return ObtenerMensajeRespuesta(repuesta, CodigoRespuestaMensaje, Nothing, obj_variables_globales)
			End If

			'valida si la transaccion tiene activo control documento referencia
			If PTransaccionG.IntValidaDocRef = 1 Then
				Dim j As Long
				j = Cl_FuncionesBD.ValidaDocumentoReferencia(PDocumentoG.IntTransaccion, PDocumentoG.StrTercero, PDocumentoG.IntDocumento, PDocumentoG.IntDocRef, obj_variables_globales)
				If j > 0 Then

					repuesta.Add("7")
					Return ObtenerMensajeRespuesta(repuesta, CodigoRespuestaMensaje, Nothing, obj_variables_globales)
				End If
			End If
			'se valida si la transaccion tiene activo el control de pedidos den cero 
			If PTransaccionG.IntPermitePedidoCero = 0 Then
				If PDocumentoG.IntPedido = 0 Then
					repuesta.Add("21")
					Return ObtenerMensajeRespuesta(repuesta, CodigoRespuestaMensaje, Nothing, obj_variables_globales)
				End If
			End If
			'705549 - control del rango de numeracion
			If PTransaccionG.IntControlRangos = 1 And PTransaccionG.IntManConsecutivo = 1 And PTransaccionG.IntActualizaConsecutivo = 0 And PDocumentoG.IntDocumento = 0 Then
				Dim PDocumento As Long = Cl_FuncionesBD.GetDocumentoConsecutivo(PTransaccionG.IntIdTransaccion, obj_variables_globales) + 1
				If Cl_FuncionesDoc.ValidaRangoFactura1(PTransaccionG.IntIdTransaccion, PDocumento, obj_variables_globales) = False Then
					Dim respuesta As Respuesta = New Respuesta()
					respuesta.Codigo = CodigoRespuesta.ERROR_AGREGAR
					respuesta.IdRespuesta = New List(Of String)
					respuesta.IdRespuesta.Add("0")
					'respuesta.Mensaje = "Documento No esta dentro del Rango Permitido"
					Return respuesta
				End If
			End If
			''graba el encabezado
			ConvertirDoc(PDocumentoG, PTransaccionG.IntActualizaConsecutivo, PTransaccionG.IntManConsecutivo, obj_variables_globales)
			repuesta.Add("1")
			Return ObtenerMensajeRespuesta(repuesta, CodigoRespuestaMensaje)
		Catch ex As Exception
			Throw ex
		End Try

	End Function
	''' <summary>
	''' graba el detalle del documento y las validaciones
	''' </summary>
	''' <param name="PDocumentoG"> Objeto tipo TblDocumento con todos los parametros del documento</param>
	''' <param name="PTransaccionG"> Objeto tipo Tbltransaccion con todos los parametos de la transaccion que se esta guardando</param>
	''' <param name="PProductoAnt"> Producto En el detalle para validar lista de chequeo y actividad posventa</param>
	''' <param name="PSoloTotaliza"> True Para indicar si solo genera los totales y no realiza ningun otro proceso</param>
	''' <param name="PCmdDet"> CMD con el detalle del documento</param>
	''' <param name="PCambioValor"> Indica si el valor del parametro 1 fue cambiado en el document</param>
	''' <param name="BolExiste"> indica si el documento ya existe</param>
	''' <param name="PTotalesManual">indica si los valores de retencion son manuales</param>
	''' <param name="PCmdCuotas"> CMD con las cuotas del documento</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function GrabarDetalleDocumento(ByRef PDocumentoG As TblDocumentos, ByRef PTransaccionG As TblTransacciones, ByVal PProductoAnt As String, ByVal PSoloTotaliza As Boolean, ByVal PCmdDet As Cl_EjecutarSQL, ByVal PCambioValor As Boolean, ByRef BolExiste As Boolean, ByVal PTotalesManual As Integer, ByVal PCmdCuotas As Cl_EjecutarSQL, ByVal PFormato As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Respuesta

		Try
			Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario

			If Not IsNothing(obj_variables_globales) Then
				Usuario = obj_variables_globales.Usuario.Usuario
			End If

			Cl_Versiones.EstablecerConfiguracionRegional()
			'ojo
			' Procesa los detalles del documento
			If PCmdDet IsNot Nothing Then

			End If

			'Validación para elaborar una cita segun paramatrisación del producto
			If Cl_FuncionesBD.GetTransaccionCampoByte(PDocumentoG.IntTransaccion, "IntActPosVenta", obj_variables_globales) Then

				Dim dt As DataTable = Cl_FuncionesBD.GetActividadProducto(PProductoAnt, obj_variables_globales)
				Dim fecha As DateTime = Cl_FuncionesBD.GetDocumentoCampoFecha(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, "DatFechaGra", obj_variables_globales)
				If dt.Rows.Count > 0 Then

					For i = 0 To dt.Rows.Count - 1
						'valida si la cita ya fue agendada
						If Cl_FuncionesBD.GetCitasProducto(Usuario, dt.Rows(i)("StrActividad"), PDocumentoG.StrTercero, fecha.AddDays(dt.Rows(i)("IntDias")), PProductoAnt, obj_variables_globales) < 1 Then
							Cl_FuncionesBD.CreaCita1(Usuario, PDocumentoG.StrTercero, PDocumentoG.IntVinculado, "0", 0, dt.Rows(i)("StrObservaciones"), 0, fecha.AddDays(dt.Rows(i)("IntDias")), fecha.AddDays(dt.Rows(i)("IntDias")), True, False, False, dt.Rows(i)("StrActividad"), False, PProductoAnt, "0", obj_variables_globales)
						End If
					Next
				End If
			End If

			If PSoloTotaliza = False Then

				Dim RespuestaDet As Respuesta = GuardarDet(False, PCmdDet, PProductoAnt, PDocumentoG, PTransaccionG, PCambioValor, BolExiste, PTotalesManual, PCmdCuotas, PFormato, obj_variables_globales)

				If RespuestaDet.Codigo <> CodigoRespuesta.OK Then
					Return RespuestaDet
				End If


			End If
			CodRespuesta.Add("1")
			Return ObtenerMensajeRespuesta(CodRespuesta, CodigoRespuestaMensaje)
		Catch ex As Exception
			Throw ex
		End Try
	End Function
	''' <summary>
	'''  Totaliza el documento y realiza los diferentes procesos de auxiliares del docuemnto.
	''' </summary>
	''' <param name="PDocumentoG">Objeto tipo TblDocumento con todos los parametros del documento</param>
	''' <param name="PTransaccionG">Objeto tipo Tbltransaccion con todos los parametos de la transaccion que se esta guardando</param>
	''' <param name="PTotalesManual">indica si los valores de retencion son manuales</param>
	''' <param name="PCambioValor">Indica si el valor del parametro 1 fue cambiado en el documento</param>
	''' <param name="PSoloTotaliza"> True Para indicar si solo genera los totales y no realiza ningun otro proceso</param>
	''' <param name="PProcesos">True para Realiza proceso de inventario e Interfaz a contabilidad</param>
	''' <param name="BolExiste">indica si el documento ya existe</param>
	''' <param name="PEnvioCorreo">Envio de correo de forma automatica False=no envia True=envia correo</param>
	''' <param name="PFormato"></param>
	''' <param name="PForma">(Opcional)Form de documentos solo para las aplicaciones de escritorio</param>
	''' <param name="PtransacionFacturaE">True si es una transaccion que genera documentos Electronicos y genera proceso de FacturaE</param>
	''' <returns></returns>
	''' <remarks></remarks>

	Public Shared Function GrabarProcesosDocumento(ByRef PDocumentoG As TblDocumentos, ByRef PTransaccionG As TblTransacciones, ByVal PTotalesManual As Integer, ByVal PCambioValor As Boolean, ByVal PSoloTotaliza As Boolean, ByVal PProcesos As Boolean, ByRef BolExiste As Boolean, ByVal PEnvioCorreo As Boolean, ByVal PFormato As Integer, Optional ByVal PForma As Object = 0, Optional ByVal PtransacionFacturaE As Boolean = False, Optional ByVal EnvioDian As Boolean = False, Optional ByVal EnvioDianSegundoPlano As Boolean = False, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Respuesta
		Dim PrIntValor As Double
		Dim PrIntDescuento As Double
		Dim PrIntSubtotal As Double
		Dim PrIntIva As Double
		Dim PrIntImpuesto1 As Double
		Dim PrIntImpuesto2 As Double
		Dim PrIntRetFte As Double
		Dim PrIntRetCree As Double
		Dim PrIntRetIva As Double
		Dim PrIntRetIca As Double
		Dim PrIntNeto As Double
		Dim PrIntTotal As Double
		Dim PrIntDescuentoFin As Double
		Dim PrIntFletes As Double
		Dim PrIntValorPar1 As Double
		Dim PrIntValorPar2 As Double
		Dim PrIntValorPar3 As Double
		Dim PrIntValorPar4 As Double
		Dim PrIntIntereses As Double
		Dim PrIntPuntos As Double
		Dim PrintCosto As Double
		Dim PstrPlazo As String = ""
		Dim PrIntRegistros As Integer
		Dim PrIntTasa As Decimal
		Dim PPuntos1 As Double
		Dim Puntos As Double
		Dim IntBase As Double
		Dim PBytPuntos As Byte
		Try
			Cl_Versiones.EstablecerConfiguracionRegional()
			PrIntValor = PDocumentoG.IntValor
			PrIntDescuento = PDocumentoG.IntDDescuento
			PrIntSubtotal = PDocumentoG.IntSubtotal
			PrIntIva = PDocumentoG.IntIva
			PrIntImpuesto1 = PDocumentoG.IntVrImpuesto1
			PrIntTotal = PDocumentoG.IntTotal
			PrIntRetFte = PDocumentoG.IntRetFte
			PrIntRetCree = PDocumentoG.IntRetCree
			PrIntRetIva = PDocumentoG.IntRetIva
			PrIntTasa = PDocumentoG.intPorIntereses
			PrIntRetIca = PDocumentoG.IntRetIca

			Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
			Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
			Dim InterfazEnlinea As Boolean = Cl_VariablesGlobales.InterfazEnlinea
			Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
			Dim CarteraPlazoMayor0 As Byte = Cl_VariablesGlobales.CarteraPlazoMayor0
			Dim TipoPuntos As Integer = Cl_VariablesGlobales.TipoPuntos

			If Not IsNothing(obj_variables_globales) Then
				AgnoActual = obj_variables_globales.AgnoActual
				PeriodoActual = obj_variables_globales.PeriodoActual
				InterfazEnlinea = obj_variables_globales.InterfazEnlinea
				IdAplicativo = obj_variables_globales.IdAplicativo
				CarteraPlazoMayor0 = obj_variables_globales.CarteraPlazoMayor0
				TipoPuntos = obj_variables_globales.TipoPuntos
			End If

			Try

				PrIntValorPar1 = PDocumentoG.IntValorPar1
			Catch ex As Exception
				PrIntValorPar1 = 0
			End Try
			Try
				PrIntValorPar2 = PDocumentoG.IntValorPar2
			Catch ex As Exception
				PrIntValorPar2 = 0
			End Try
			Try
				PrIntValorPar3 = PDocumentoG.IntValorPar3
			Catch ex As Exception
				PrIntValorPar3 = 0
			End Try
			Try
				PrIntValorPar4 = PDocumentoG.IntValorPar4
			Catch ex As Exception
				PrIntValorPar4 = 0
			End Try

			Try
				PrIntFletes = PDocumentoG.IntFletes
			Catch ex As Exception
				PrIntFletes = 0
			End Try

			Try
				PrIntPuntos = PDocumentoG.IntPuntos
			Catch ex As Exception
				PrIntPuntos = 0
			End Try

			Cl_FuncionesBD.GetTotalesDocumento(PTransaccionG, PDocumentoG.IntDocumento, PDocumentoG.StrTercero, PDocumentoG.StrTerceroAux, PDocumentoG.StrTransportador, PDocumentoG.StrSucursal, PDocumentoG.DatFecha, PDocumentoG.DatVencimiento, PDocumentoG.IntCuotas, PDocumentoG.IntIntervaloCuotas, 1, PrIntValor, PrIntDescuento, PrIntSubtotal, PrIntIva, PrIntImpuesto1, PrIntFletes, PrIntIntereses, PrIntTotal, 0, PrIntDescuentoFin, PTotalesManual, PrIntRetFte, PrIntRetCree, PrIntRetIva, PrIntRetIca, PrIntNeto, PrintCosto, PrIntValorPar1, PrIntValorPar2, PrIntValorPar3, PrIntValorPar4, PstrPlazo, PrIntRegistros, PrIntTasa, PTransaccionG.IntAjuste, PrIntImpuesto2, obj_variables_globales)

			Dim valordiferencia As Integer = 0
			Dim IntTortalRedondeado As Integer = 0
			If PTransaccionG.IntPuntoVenta = 1 And PCambioValor And PTransaccionG.IntSumValaTotal = 1 Then
				Try
					If PDocumentoG.IntValorPar1 > PrIntValorPar1 Then
						valordiferencia = PDocumentoG.IntValorPar1 - PrIntValorPar1
						PrIntTotal = PrIntTotal + valordiferencia
						PrIntNeto = PrIntNeto + valordiferencia
					Else
						valordiferencia = PrIntValorPar1 - PDocumentoG.IntValorPar1
						PrIntTotal = PrIntTotal - valordiferencia
						PrIntNeto = PrIntNeto - valordiferencia
					End If
					PrIntValorPar1 = PDocumentoG.IntValorPar1
				Catch ex As Exception
				End Try
			End If
			Dim InteresesDoc As Double = GetInteresDocumento(PDocumentoG.IntEmpresa, PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, obj_variables_globales)
			PDocumentoG.IntValor = PrIntValor
			PDocumentoG.IntDDescuento = PrIntDescuento
			PDocumentoG.IntSubtotal = PrIntSubtotal
			PDocumentoG.IntIva = PrIntIva
			PDocumentoG.IntVrImpuesto1 = PrIntImpuesto1 + PrIntImpuesto2
			PDocumentoG.IntTotal = PrIntTotal + InteresesDoc
			PDocumentoG.IntRetFte = PrIntRetFte
			PDocumentoG.IntRetCree = PrIntRetCree
			PDocumentoG.IntRetIva = PrIntRetIva
			PDocumentoG.IntRetIca = PrIntRetIca
			PDocumentoG.IntNeto = PrIntNeto + InteresesDoc
			PDocumentoG.IntValDescuentoFin = PrIntDescuentoFin
			PDocumentoG.IntIntereses = PrIntIntereses + InteresesDoc
			PDocumentoG.IntValorPar1 = PrIntValorPar1
			PDocumentoG.IntValorPar2 = PrIntValorPar2
			PDocumentoG.IntValorPar3 = PrIntValorPar3
			PDocumentoG.IntValorPar4 = PrIntValorPar4
			PDocumentoG.IntFletes = PrIntFletes

			If PSoloTotaliza Then
				If ConvertirDoc(PDocumentoG, PTransaccionG.IntActualizaConsecutivo, PTransaccionG.IntManConsecutivo, obj_variables_globales) = False Then
					Return ObtenerMensajeRespuesta(CodRespuesta, CodigoRespuestaMensaje, New Exception("Error al convertir el objeto a dataset."), obj_variables_globales)
				End If
				Return ObtenerMensajeRespuesta(CodRespuesta, CodigoRespuestaMensaje)

			End If


			'valida si tiene activado plazo mayor a cero  para cativar cartera si la fecha es mator
			If CarteraPlazoMayor0 = 1 Then

				If PDocumentoG.DatFecha = PDocumentoG.DatVencimiento Then
					PDocumentoG.IntCartera = 0
				Else
					PDocumentoG.IntCartera = 1
				End If
			End If

			''Manejo de Puntos	
			If PTransaccionG.IntManejaPuntos = 1 Or PTransaccionG.IntManejaPuntos = 2 And TipoPuntos = 1 Then
				Dim CantidadPuntos As Double = 0
				Dim valorXPuntos As Double = 0
				Dim dtPuntos As DataTable = New DataTable()
				Dim data As DataTable = Cl_FuncionesBD.GetProductosXDetalleDoc(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, obj_variables_globales)

				'calculo de puntos por producto
				If data.Rows.Count() > 0 Then


					Dim j As Integer

					For j = 0 To data.Rows.Count() - 1

						dtPuntos = Cl_FuncionesBD.GetPuntosXProducto(data.Rows(j)("Producto"), PDocumentoG.IntTransaccion, obj_variables_globales)

						If dtPuntos.Rows.Count > 0 Then
							CantidadPuntos = dtPuntos.Rows(0)("Puntos")
							valorXPuntos = dtPuntos.Rows(0)("Valor")
						End If

						'Obtiene los puntos segun la parametrización.
						Try
							Puntos = Cl_FuncionesBD.GetPuntosProductoCampo(1, data.Rows(j)("Total"), data.Rows(j)("Cantidad"), data.Rows(j)("Producto"), obj_variables_globales)
							If Puntos = 0 Then
								Puntos = Cl_FuncionesBD.GetPuntosProductoCampo(2, data.Rows(j)("Total"), data.Rows(j)("Cantidad"), data.Rows(j)("Producto"), obj_variables_globales)
							End If
						Catch ex As Exception
							Puntos = 0
						End Try

						If Puntos > 0 Then

							'Obtiene el valor base para el calculo de los puntos
							IntBase = valorXPuntos
							If IntBase = 0 Then
								PBytPuntos = 2
							Else
								PBytPuntos = 1
							End If


							Select Case PTransaccionG.IntManejaPuntos
								Case 1, 2
									PPuntos1 += Cl_FuncionesBD.GetDocumentoPuntos(CDbl(data.Rows(j)("Total")), CantidadPuntos, PBytPuntos, Puntos, IntBase, data.Rows(j)("Cantidad"))
							End Select
						End If
					Next
					If PTransaccionG.IntManejaPuntos = 1 Then 'Suma puntos

						PDocumentoG.IntPuntos = PPuntos1

					ElseIf PTransaccionG.IntManejaPuntos = 2 Then 'Resta puntos
						PDocumentoG.IntPuntos = PPuntos1 * -1

					End If

				End If
				'se valida si la transaccion es punto de venta
				If PTransaccionG.IntPuntoVenta > 0 Then
					'Puntos por forma de pago 
					Dim cmdpago As Cl_EjecutarSQL
					cmdpago = New Cl_EjecutarSQL(1)
					If Not IsNothing(obj_variables_globales) Then
						cmdpago.CerrarConexionSQL()
						cmdpago = New Cl_EjecutarSQL(obj_variables_globales)
					End If

					cmdpago.SelectSqlDataSet(Cl_FuncionesBD.GetSqlDetallePago(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, False, obj_variables_globales), "TB1", True, obj_variables_globales)
					If cmdpago.ds.Tables("TB1").Rows.Count() > 0 Then
						Dim PuntosPago As Double
						Dim IntBasePuntosPago As Double
						Dim GintPuntos1Pago As Integer = 1

						Dim j As Integer
						For j = 0 To cmdpago.ds.Tables("TB1").Rows.Count() - 1

							'Se hace validación de tipo de puntos ya que con puntos colombia el valor de los puntos no esta en base de datos
							'El valor llega al consultar el balance el tercero
							Select Case TipoPuntos
								Case 1

									Try
										PuntosPago = Cl_FuncionesBD.GetPuntosFPagoCampo(CDbl(cmdpago.ds.Tables("TB1").Rows(j)("FormaPago")), obj_variables_globales)

									Catch ex As Exception
										PuntosPago = 0
									End Try

									'Obtiene el valor base para el calculo de los puntos
									IntBasePuntosPago = Cl_FuncionesBD.GetPuntosXFPagoValorTotal(CDbl(cmdpago.ds.Tables("TB1").Rows(j)("FormaPago")), obj_variables_globales)
									If IntBasePuntosPago > 0 Then
										If CDbl(cmdpago.ds.Tables("TB1").Rows(j)("Valor")) >= IntBasePuntosPago Then
											Puntos = (CDbl(cmdpago.ds.Tables("TB1").Rows(j)("Valor")) * PuntosPago) / IntBasePuntosPago
											Puntos = Math.Round(Puntos, 0, MidpointRounding.AwayFromZero)
										Else
											Puntos = 0
										End If
									Else
										Puntos = 0
									End If
								Case 2
									'El valor de puntos colombia se almacena en la variable ValorPuntosColombia de variables globales
									'ya que este valor viene en el balance del tercero
									Puntos = PPuntos1
									'Aqui se debe validar si realmente este bien que se coloque un enumerable para indicar el tipo de pago puntos
									If CDbl(cmdpago.ds.Tables("TB1").Rows(j)("FormaPago")) = 11 Then
										Puntos = (CDbl(cmdpago.ds.Tables("TB1").Rows(j)("Valor")) / Puntos)
										Puntos = Math.Round(Puntos, 0, MidpointRounding.AwayFromZero)
									Else
										Puntos = 0
									End If


							End Select


							If PTransaccionG.IntManejaPuntos = 1 Then 'Suma puntos
								PDocumentoG.IntPuntos += Puntos
							ElseIf PTransaccionG.IntManejaPuntos = 2 Then 'Resta puntos
								PDocumentoG.IntPuntos += Puntos * -1
							End If

						Next

					End If

				End If
				ActualizaPuntosTerceros(PDocumentoG, obj_variables_globales)
			End If


			'convierte el objeto documento  a un dataset para ser almacenado en base de datos
			If ConvertirDoc(PDocumentoG, PTransaccionG.IntActualizaConsecutivo, PTransaccionG.IntManConsecutivo, obj_variables_globales) = False Then
				Return ObtenerMensajeRespuesta(CodRespuesta, CodigoRespuestaMensaje, New Exception("Error al convertir el objeto a dataset."))
			End If



			'Se valida si la transacción tiene el parámetro de Costo Agregado para que modifique el campo de Valor Costo
			If PTransaccionG.IntCostoAgregado > 0 Then
				Call Cl_FuncionesBD.CostoAgregado(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, PTransaccionG.IntCostoAgregado, PTransaccionG.IntAfectaCosto, PDocumentoG.IntCostoAgregado, PTransaccionG.IntManInteres, PDocumentoG.IntValorPar1, PDocumentoG.IntValorPar2, PDocumentoG.IntValorPar3, PDocumentoG.IntValorPar4, obj_variables_globales)
			End If


			'[755447] Se pasa llamado del metodo al final de todos los procesos.
			'HacerEnsamble(PTransaccionG.IntManEnsamble, PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, PDocumentoG.DatFecha, PDocumentoG.StrDVendedor, PDocumentoG.IntAnoCartera, PDocumentoG.IntPeriodoCartera)



			If PTransaccionG.IntBodegaDet = 0 Then
				Call Cl_FuncionesBD.ActualizaDocumentoDetalleCampoString(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, "IntBodega", PDocumentoG.IntBodega, obj_variables_globales)
			End If
			If PTransaccionG.IntVinculadoDet = 0 Then
				Call Cl_FuncionesBD.ActualizaDocumentoDetalleCampoString(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, "StrVinculado", PDocumentoG.IntVinculado, obj_variables_globales)
			End If

			'723984
			'Si no es Punto de Venta y maneja cartera que haga este proceso
			If PTransaccionG.IntPuntoVenta = 0 And PTransaccionG.IntDefaultCartera = 1 Then

				If Cl_FuncionesBD.GeneraCuotasDocumento(PDocumentoG, PTransaccionG, False, obj_variables_globales) = False Then
					CodRespuesta.Add("16")
					Return ObtenerMensajeRespuesta(CodRespuesta, CodigoRespuestaMensaje, Nothing, obj_variables_globales)
				End If
			End If



			'valida si la transaccion reversa caretera, notas credito
			If PTransaccionG.IntRevCartera = 1 Then
				Dim Tr As String
				Dim Doc As Long
				Tr = PDocumentoG.IntTranAux
				Doc = PDocumentoG.IntDocRef
				If Cl_FuncionesBD.ValidaDocumento(Tr, Doc, obj_variables_globales) = False Then
					CodRespuesta.Add("12")

				End If
				DevuelveCartera(PDocumentoG, obj_variables_globales)

				If PDocumentoG.IntCartera Then

					If Cl_FuncionesBD.ValidaCarteraDocumento(Tr, Doc, True, obj_variables_globales) = False Then
						CodRespuesta.Add("19")
					End If
				End If



			End If

			'valida el cupo credito del tercero 
			Dim valida_cupo As Boolean = True
			If PTransaccionG.IntActualizaConsecutivo = 1 And Cl_FuncionesBD.GetPendienteDocumento(PDocumentoG.IntDocumento, obj_variables_globales) = False And Cl_FuncionesBD.GetDocumentoCampoInteger(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, "IntGestion", obj_variables_globales) = 0 Then
				valida_cupo = False
				'ElseIf Cl_FuncionesBD.GetPendienteDocumento(PDocumentoG.IntDocumento) = False
				'	 valida_cupo = False
			End If

			If valida_cupo = True Then
				Dim ValorPar As Double
				Dim Busq As Double
				ValorPar = Cl_FuncionesBD.ValidaTerceroCupoCartera(PDocumentoG.StrTercero, PDocumentoG.IntTransaccion, PDocumentoG.DatFecha, True, PDocumentoG.IntVinculado, True, obj_variables_globales)
				If ValorPar > Busq Then
					CodRespuesta.Add("10")
				End If
			End If



			'Validación de presupuesto
			If PTransaccionG.IntManPresupuesto Then

				If Cl_FuncionesBD.GetDocumentoCampoInteger(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, "IntGestion", obj_variables_globales) = 0 Then
					If Cl_FuncionesBD.RegistrosDocumento(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, PDocumentoG.IntEmpresa, obj_variables_globales) > 0 Then
						If ValidarPresupuesto(PDocumentoG, obj_variables_globales) Then
							CodRespuesta.Add("11")
						End If
					End If
				End If
			End If

			If PProcesos Then

				Try
					If IdAplicativo = 1 Then
						HabilitarDetalle(2, True, PForma)
					End If
				Catch ex As Exception

				End Try
				'se valida si el proceso se esta haciendo con el documento tempoarl.
				If PTransaccionG.IntActualizaConsecutivo = 0 Or (Cl_FuncionesBD.GetPendienteDocumento(PDocumentoG.IntDocumento, obj_variables_globales) = False) Then
					Dim Proceso1 As New CL_FuncionesInv()
					'si no maneja inventario el proceso se va en un hilo y no genera documento auxilair
					If PTransaccionG.IntTipoTransaccion = 3 And PTransaccionG.IntGenDocumento = 0 Then
						ProcesarInventario(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, PDocumentoG.DatFecha, obj_variables_globales)
					Else
						Proceso1.KardexDocumento(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, PDocumentoG.DatFecha, True, obj_variables_globales)
						Proceso1 = Nothing
					End If


				End If
				'se valida si la transccion no controla periodo y es pedido para que al momento de grabar procese los saldos de pedidos.
				If PTransaccionG.IntControlPeriodo And PTransaccionG.IntTipoPedido Then

					Cl_FuncionesBD.EliminarSaldosPedido(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, obj_variables_globales)
					Try
						Dim Proceso As New Cl_FuncionesBD(PForma)
						Proceso.GeneraSaldosPedido(0, AgnoActual, PeriodoActual, PDocumentoG.IntDocumento, 0, False, obj_variables_globales)
					Catch ex As Exception

					End Try


				End If
				'realiza el interfaz del documento si tiene interfaz en linea 
				If InterfazEnlinea Then
					Select Case PTransaccionG.StrComprobante
						Case "", "0"
						Case Else
							If PTransaccionG.IntActualizaConsecutivo = 0 Or (Cl_FuncionesBD.GetPendienteDocumento(PDocumentoG.IntDocumento, obj_variables_globales) = False) Then
								Dim combotransaccion As HgiComboTabla = New HgiComboTabla
								combotransaccion.TxtClave.Text = PDocumentoG.IntTransaccion
								If Cl_Contabilizacion.Contabiliza(AgnoActual, PeriodoActual, combotransaccion, PDocumentoG.IntDocumento, "0", Nothing, Nothing, Nothing, Nothing, 1, 1, 1, Now.Date, 1, 0, 0, 0, 0, Nothing, "0", "0", "0", obj_variables_globales) = False Then
									CodRespuesta.Add("13")
								End If

							End If
					End Select

				End If



			End If
			'se valida si la transacionmenja punto
			If PTransaccionG.IntManejaPuntos <> 0 Then
				If Cl_FuncionesBD.GetTerceroPuntos(PDocumentoG.StrTercero, obj_variables_globales) < 0 Then
					Cl_FuncionesForms.MensajeCritico("Tercero con Puntos Negativos")

				End If
			End If


			'Actualización de precio 1
			If Cl_FuncionesBD.GetEmpresaCampoByte("IntActualizaPrecioAuto", obj_variables_globales) = 1 And Cl_FuncionesBD.GetTransaccionCampoByte(PDocumentoG.IntTransaccion, "IntTipoTransaccion", obj_variables_globales) = 1 Then
				TrdActualizaCostoProducto(PDocumentoG.IntTransaccion, CDbl(PDocumentoG.IntDocumento), PDocumentoG.IntEmpresa, AgnoActual, PeriodoActual, obj_variables_globales)
			End If

			'Envio de correo automatico
			If PEnvioCorreo Then
				If PTransaccionG.IntEmailAuto = 1 Then
					EnviarMailDocumento(PDocumentoG, PTransaccionG, "", obj_variables_globales)
				End If
			End If

			BolExiste = True
			'Se valida si la transaccion es tipo Factura Electronica, no sea Pos, 
			'si tiene consutivo al imprimir que no sea el temporal para realizar los proceso de factura E

			'[772711] Se valida si un documento configurado como punto de venta, no tiene pago
			Dim pagoPuntoDeVenta As Boolean = True
			If PTransaccionG.IntPuntoVenta = 1 AndAlso Cl_FuncionesDoc.ValidaPago(PTransaccionG.IntIdTransaccion, PDocumentoG.IntDocumento, PTransaccionG.IntPuntoVenta, PDocumentoG.IntCartera, PDocumentoG.IntNeto, obj_variables_globales, False) = False Then
				pagoPuntoDeVenta = False
			End If

			If PTransaccionG.IntActualizaConsecutivo = 0 Or (Cl_FuncionesBD.GetPendienteDocumento(PDocumentoG.IntDocumento, obj_variables_globales) = False) Then
				If PtransacionFacturaE = True And pagoPuntoDeVenta = True Then
					'valida que eldocumento no exista en TblFacturaE
					If Cl_FuncionesBD.GetFacturaECampoString(PTransaccionG.IntIdTransaccion, PDocumentoG.IntDocumento, "IntDocumento", obj_variables_globales) = "" Then
						CreaDatosFacturaElectronica(PDocumentoG, obj_variables_globales)
					End If
				End If
			End If


			'valida si la transaccion controla el porcentaje del valor 1
			If Cl_FuncionesDoc.ValidarPorcentajeValor1(PTransaccionG.IntIdTransaccion, PDocumentoG.IntSubtotal, PDocumentoG.IntValorPar1, obj_variables_globales) Then
				CodRespuesta.Add("20")
			End If

			If CodRespuesta.Count = 0 Then
				CodRespuesta.Add("1")
			End If

			If PTransaccionG.IntTipoTransaccion = 1 Then
				Dim anoValidar As Integer = AgnoActual
				Dim peridoValidar As Integer = PeriodoActual
				Dim ProcesoInv As New CL_FuncionesInv()
				Cl_FuncionesFecha.AumentaPeriodo(anoValidar, peridoValidar, obj_variables_globales)
				If Cl_FuncionesBD.ValidaCalendarioAdm(anoValidar, peridoValidar, False, obj_variables_globales) Then
					''ProcesoInv.GeneraInventario(anoValidar, peridoValidar, "0", 0, 1, 0, 0, Date.Now(), "0", 0, 0, False)
					TrdGeneraInventario(anoValidar, peridoValidar, "0", "0", 0, 0, PDocumentoG.DatFecha, obj_variables_globales)
				End If

			End If
			'se valida si la transaccion genera documento auxiliar
			If PTransaccionG.IntGenDocumento Then
				'se valida si el documento ya fue sincronizado a la DIAN
				If Cl_FuncionesBD.ValidaModificarDocumento(PTransaccionG.IntTransaccionGenDocumento, PDocumentoG.IntDocumento, obj_variables_globales) Then
					Cl_FuncionesDoc.GeneraDocumentoAuxiliar(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, False, 0, PDocumentoG.IntAnoCartera, PDocumentoG.IntPeriodoCartera, PTransaccionG.IntVrUnitarioProduccion, obj_variables_globales)

				End If

			End If
			'se valida si la transccion tiene costo por etapas
			If PTransaccionG.IntCostoXEtapas = 1 Then
				'se valida si el documento ya fue sincronizado a la DIAN
				If Cl_FuncionesBD.ValidaModificarDocumento(PDocumentoG.IntTranAux, PDocumentoG.IntDocumento, obj_variables_globales) Then
					Cl_FuncionesDoc.GeneraCostoXEtapas(PDocumentoG, obj_variables_globales)
				End If
			End If
			'se valida si se envia automaticamente a la Dian
			If EnvioDian Then
				'se valida si se envia en segundo plano
				If EnvioDianSegundoPlano Then
					TrdEnvioDocumentoDian(PTransaccionG, PDocumentoG, obj_variables_globales)
				Else
					EnvioDocumentoDian(PTransaccionG, PDocumentoG, False, obj_variables_globales)
				End If

			End If

			'[755447] Se hace cambio para que el proceso del ensamble y su contabilziación se hagan al final de los demás procesos
			HacerEnsamble(PTransaccionG.IntManEnsamble, PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, PDocumentoG.DatFecha, PDocumentoG.StrDVendedor, PDocumentoG.IntAnoCartera, PDocumentoG.IntPeriodoCartera, obj_variables_globales)

			Return ObtenerMensajeRespuesta(CodRespuesta, CodigoRespuestaMensaje, Nothing, obj_variables_globales)
		Catch ex As Exception
			Throw ex
		End Try
	End Function
	''' <summary>
	''' graba y contabiliza los documentos tipo pago
	''' </summary>
	''' <param name="PDocPagos">Objeto tipo tblDocPagos</param>
	''' <param name="PTransaccionG">Objeto tipo TblTransaccion</param>
	''' <param name="PParcial">Si el documento se esta guardando parte o ya es el grabar final "false si  es el final"</param>
	''' <param name="cmdBanco"> cmd con el dataset del banco solo para admin y pos</param>
	''' <param name="CmdDetallePago">Cmd con el dataset del detalle solo para admin y pos</param>
	''' <returns></returns>
	''' <remarks></remarks>
	''' 

	Public Shared Function GrabarPago(ByRef PDocPagos As TblDocPagos, ByRef PTransaccionG As TblTransacciones, ByVal PParcial As Boolean, ByVal PGeneraPdf As Boolean, Optional ByVal cmdBanco As Cl_EjecutarSQL = Nothing, Optional ByVal CmdDetallePago As Cl_EjecutarSQL = Nothing, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Respuesta
		Try
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
			Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
			Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
			Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
			Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
			Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario
			Dim InterfazEnlinea As Boolean = Cl_VariablesGlobales.InterfazEnlinea
			Dim NroEstacion As String = Cl_VariablesGlobales.NroEstacion
			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
				FechaInicial = obj_variables_globales.FechaInicial
				FechaFinal = obj_variables_globales.FechaFinal
				AgnoActual = obj_variables_globales.AgnoActual
				PeriodoActual = obj_variables_globales.PeriodoActual
				IdAplicativo = obj_variables_globales.IdAplicativo
				Usuario = obj_variables_globales.Usuario.Usuario
				InterfazEnlinea = obj_variables_globales.InterfazEnlinea
				NroEstacion = obj_variables_globales.NroEstacion

				If Not IsNothing(cmdBanco) Then
					cmdBanco.CerrarConexionSQL(obj_variables_globales)
				End If

				cmdBanco = New Cl_EjecutarSQL(obj_variables_globales)

				If Not IsNothing(CmdDetallePago) Then
					CmdDetallePago.CerrarConexionSQL(obj_variables_globales)
				End If
				CmdDetallePago = New Cl_EjecutarSQL(obj_variables_globales)

			End If


			Cl_Versiones.EstablecerConfiguracionRegional()
			CodRespuesta.Clear()

			''Validación si fecha esta dentro del periodo
			If Cl_FuncionesBD.ValidaFechaPeriodoGenerica(PDocPagos.DatFecha, FechaInicial, FechaFinal, False) = False Then
				CodRespuesta.Add("2")
				Return ObtenerMensajeRespuesta(CodRespuesta, CodigoRespuestaMensaje, Nothing, obj_variables_globales)
			End If


			If Cl_FuncionesBD.GetPeriodoAbierto(AgnoActual, PeriodoActual, False, True, obj_variables_globales) = False Then
				CodRespuesta.Add("5")
				Return ObtenerMensajeRespuesta(CodRespuesta, CodigoRespuestaMensaje, Nothing, obj_variables_globales)
			End If

			'validacion si la transaccion controla fecha y bloquea fecha
			Select Case ValidaFechaDocumentoPago(PDocPagos.IntTipoRecibo, PDocPagos.IntRecibo, PDocPagos.DatFecha, obj_variables_globales)
				Case 1
					CodRespuesta.Add("3")
					Return ObtenerMensajeRespuesta(CodRespuesta, CodigoRespuestaMensaje, Nothing, obj_variables_globales)
				Case 2
					CodRespuesta.Add("4")
					Return ObtenerMensajeRespuesta(CodRespuesta, CodigoRespuestaMensaje, Nothing, obj_variables_globales)
			End Select

			'valida si la transaccion es pago para permitir modificaciones
			If PTransaccionG.IntCausacion <> 2 Then
				CodRespuesta.Add("18")
				Return ObtenerMensajeRespuesta(CodRespuesta, CodigoRespuestaMensaje, Nothing, obj_variables_globales)
			End If

			'valida el estado de la transaccion  si esta inactivo no graba la transaccion.
			If PTransaccionG.IntEstado = 0 Then
				CodRespuesta.Add("6")
				Return ObtenerMensajeRespuesta(CodRespuesta, CodigoRespuestaMensaje, Nothing, obj_variables_globales)
			End If

			If IdAplicativo = 1 Or IdAplicativo = 4 Then
				Cl_Funciones.IniciarBarrarProgreso("Guardando", False, False)

				GuardarBanco(cmdBanco)
				GuardarDetallePago(CmdDetallePago)
				Dim Barra As Boolean = False
				Cl_Funciones.PararBarraProgreso()
				Barra = True
			End If

			'Se agrega para que al insertar un pago desde el punto de venta tome la caja 
			If PDocPagos.IntCaja <> "0" Then
				NroEstacion = PDocPagos.IntCaja
			End If

			Cl_FuncionesBD.CrearDocPagos(EmpresaActual, AgnoActual, PeriodoActual, PDocPagos.IntTipoRecibo, PDocPagos.IntRecibo, PDocPagos.StrTercero, NroEstacion, PDocPagos.IntVinculado, PDocPagos.StrMoneda, PDocPagos.DatFecha, PDocPagos.DatFechaPago, PDocPagos.IntPosFechado, Cl_FuncionesBD.GetPagoTotalBanco(PDocPagos.IntTipoRecibo, PDocPagos.IntRecibo, obj_variables_globales), PDocPagos.StrObservaciones, PDocPagos.StrBeneficiario, Usuario, PDocPagos.IdSeguridad, PDocPagos.StrParametroDoc, PDocPagos.StrVendedor, obj_variables_globales)

			If PParcial = False Then

				'realiza el interfaz a contabilidad del  documento.
				If InterfazEnlinea Then
					If PTransaccionG.IntActualizaConsecutivo = 0 Or (Cl_FuncionesBD.GetPendienteDocumento(PDocPagos.IntRecibo, obj_variables_globales) = False) Then
						Dim combotransaccion As HgiComboTabla = New HgiComboTabla
						combotransaccion.TxtClave.Text = PDocPagos.IntTipoRecibo
						If Cl_Contabilizacion.Contabiliza(AgnoActual, PeriodoActual, combotransaccion, PDocPagos.IntRecibo, "0", Nothing, Nothing, Nothing, Nothing, 1, 2, 1, Now.Date, 1, 0, 0, 0, 0, Nothing, "0", "0", "0", obj_variables_globales) = False Then
							CodRespuesta.Add("13")
							Return ObtenerMensajeRespuesta(CodRespuesta, CodigoRespuestaMensaje, Nothing, obj_variables_globales)
						End If

					End If
				End If
				If PGeneraPdf Then
					Dim Informe As New Cl_Informes(Nothing)
					Dim IntFormato As Integer = PTransaccionG.IntFormatoFactura
					EstablecerFormatoImpresion(0, IntFormato, True, obj_variables_globales)

					Informe.ImprimeDocumentoPagoSubReporte(GetSqlImprimePago(PDocPagos, IntFormato), GetSqlAnexo(NumF, IntFormato, PDocPagos.IntTipoRecibo, PDocPagos.IntRecibo), Reporte(NumF), SubReporteAnexo(NumF), ImprimeAnexo(NumF), 2, PDocPagos.IntRecibo, PDocPagos.IntTipoRecibo, True, obj_variables_globales, IntFormato)
				End If

			End If

			Cl_FuncionesBD.GeneraDocumentoAuxiliarPago(PDocPagos.IntTipoRecibo, PDocPagos.IntRecibo, obj_variables_globales)
			CodRespuesta.Add("1")
			Return ObtenerMensajeRespuesta(CodRespuesta, CodigoRespuestaMensaje, Nothing, obj_variables_globales)
		Catch ex As Exception
			Throw ex
		End Try

	End Function

	''' <summary>
	''' Sql del pago
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function GetSqlImprimePago(ByRef PDocPagos As TblDocPagos, ByVal IntFormato As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Try

			Return Cl_FuncionesFormatos.GetSqlPago(PDocPagos.IntTipoRecibo, PDocPagos.IntRecibo, IntFormato, obj_variables_globales)
		Catch ex As Exception
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try
	End Function
	Public Shared Function GetSqlAnexo(ByVal NumRep As Byte, ByVal PintFormato As Integer, ByVal Transaccion As String, ByVal PDocumento As Long, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String

		Return Cl_FuncionesFormatos.GetSqlAnexo(Nothing, NumRep, PintFormato, Transaccion, PDocumento, obj_variables_globales)
	End Function

	Public Shared Function ValidaFechaDocumento(ByVal Transaccion As String, ByVal Intdocumento As Integer, ByVal Fecha As Date, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Dim FechaDoc As Date
		Dim NumeroDocumento As Integer
		'se valida si el numero del documento esta llegando en cero se toma el ultimo documento para hacer la validacion
		If Intdocumento = 0 Then
			NumeroDocumento = CType(Cl_FuncionesBD.GetDocumentoConsecutivo(Transaccion, obj_variables_globales), String) + 1
		Else
			NumeroDocumento = Intdocumento
		End If

		If Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "IntContFecha", obj_variables_globales) = 1 Then
			FechaDoc = Cl_FuncionesBD.GetDocumentoCampoFecha(Transaccion, NumeroDocumento - 1, "DatFecha", obj_variables_globales)
			If Cl_FuncionesFecha.Fecha(FechaDoc) > Cl_FuncionesFecha.Fecha(Fecha) Then
				Return "1"

			End If
		End If
		If Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "IntBloqueoFecha", obj_variables_globales) = 1 Then
			FechaDoc = Cl_FuncionesFecha.Fecha(Fecha)
			If Cl_FuncionesFecha.Fecha(FechaDoc) <> Cl_FuncionesFecha.Fecha(Date.Now) Then
				Return "2"

			End If
		End If


		Return True
	End Function

	Public Shared Function ValidaFechaDocumentoPago(ByVal Transaccion As String, ByVal Intdocumento As Integer, ByVal Fecha As Date, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Dim FechaDoc As Date

		If Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "IntContFecha", obj_variables_globales) = 1 Then
			FechaDoc = Cl_FuncionesBD.GetDocPagosCampoFecha(Transaccion, Intdocumento - 1, "DatFecha", obj_variables_globales)
			If Cl_FuncionesFecha.Fecha(FechaDoc) > Cl_FuncionesFecha.Fecha(Fecha) Then
				Return "1"

			End If
		End If
		If Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "IntBloqueoFecha", obj_variables_globales) = 1 Then
			FechaDoc = Cl_FuncionesFecha.Fecha(Fecha)
			If Cl_FuncionesFecha.Fecha(FechaDoc) <> Cl_FuncionesFecha.Fecha(Date.Now) Then
				Return "2"

			End If
		End If


		Return True
	End Function

	Public Shared Function GetPeriodoAbierto(ByVal Pano As Integer, ByVal Pperiodo As Integer, ByVal IdAplicativo As Integer) As Boolean
		Dim Estado As Byte
		Estado = Cl_FuncionesBD.GetEstadoAplicacion(False, Pano, Pperiodo, IdAplicativo)
		GetPeriodoAbierto = True
		If Estado = 1 Then
			GetPeriodoAbierto = False
		End If
	End Function

	''actualiza los puntos del tercero
	Public Shared Sub ActualizaPuntosTerceros(ByVal Documento As TblDocumentos, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Cl_FuncionesBD.GeneraPuntos(Documento.IntEmpresa, Documento.IntAno, Documento.IntPeriodo, True, Documento.StrTercero, False, obj_variables_globales)
		Cl_FuncionesBD.ActualizaPuntosRedimidos(Documento.IntAno, Documento.IntPeriodo, Documento.StrTercero, obj_variables_globales)
		Cl_FuncionesBD.ActualizaPuntosVencidos(Documento.IntAno, Documento.IntPeriodo, Documento.StrTercero, obj_variables_globales)
		Cl_FuncionesBD.ActualizaSaldoFinalPuntos(Documento.IntAno, Documento.IntPeriodo, Documento.StrTercero, obj_variables_globales)
	End Sub


	Public Shared Sub HacerEnsamble(ByVal PMBytManejaEnsamble As Byte, ByVal Ptransaccion As String, ByVal PDocumento As Long, ByVal PFecha As Date, ByVal PVendedor As String, ByVal PIntAnoCartera As Double, ByVal PIntPeriodoCartera As Double, Optional ByVal obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim trdEnsamble As Thread
		Cl_Versiones.EstablecerConfiguracionRegional()
		trdEnsamble = New Thread(DirectCast(Sub() ValidaCreaEnsamble(PMBytManejaEnsamble, Ptransaccion, PDocumento, PFecha, PVendedor, PIntAnoCartera, PIntPeriodoCartera, obj_variables_globales), ThreadStart))
		trdEnsamble.IsBackground = True
		trdEnsamble.Start()
		'753829-Se quita esta instruccion para agilizar el proceso
		'trdEnsamble.Join()
	End Sub

	Public Shared Sub ValidaCreaEnsamble(ByVal PMBytManejaEnsamble As Byte, ByVal Ptransaccion As String, ByVal PDocumento As Long, ByVal PFecha As Date, ByVal PVendedor As String, ByVal PIntAnoCartera As Double, ByVal PIntPeriodoCartera As Double, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		If PMBytManejaEnsamble = 1 Then
			Dim TransaccionW As String
			Dim DocumentoW As Long
			Dim Tipo As Integer
			Dim EnsambleXBodega As Byte
			Dim GintIncluyeProductoEnsamble As Byte

			TransaccionW = Cl_FuncionesBD.GetTransaccionCampoString(Ptransaccion, "IntTrEnsamble", obj_variables_globales)
			Tipo = Cl_FuncionesBD.GetTransaccionCampoInteger(Ptransaccion, "IntTipoEnsamble", obj_variables_globales)
			EnsambleXBodega = Cl_FuncionesBD.GetTransaccionCampoByte(Ptransaccion, "IntEnsamblexBodega", obj_variables_globales)
			GintIncluyeProductoEnsamble = Cl_FuncionesBD.GetTransaccionCampoByte(Ptransaccion, "intIncluyeProductoEnsamble", obj_variables_globales)

			DocumentoW = PDocumento
			'se valida si el estado del documento es 5 que significa que ya esta terminado para que no se tengan modificaciones
			If Cl_FuncionesBD.GetDocumentoCampoInteger(TransaccionW, DocumentoW, "IntEstado", obj_variables_globales) = 5 Then
				Exit Sub
			End If
			CreaEnsamble(Ptransaccion, TransaccionW, DocumentoW, PFecha, PVendedor, GintIncluyeProductoEnsamble, Tipo, EnsambleXBodega, PIntAnoCartera, PIntPeriodoCartera, obj_variables_globales)

			Dim proceso As New CL_FuncionesInv()
			proceso.KardexDocumento(TransaccionW, DocumentoW, PFecha, False, obj_variables_globales)
			proceso = Nothing
			'Proceso de interfaz contable para los documentos auxiliares.
			If Cl_VariablesGlobales.InterfazEnlinea Then
				If Cl_FuncionesBD.GetTransaccionCampoByte(TransaccionW, "IntActualizaConsecutivo", obj_variables_globales) = 0 Or (Cl_FuncionesBD.GetPendienteDocumento(DocumentoW, obj_variables_globales) = False) Then
					Dim combotransaccion As HgiComboTabla = New HgiComboTabla
					combotransaccion.TxtClave.Text = TransaccionW

					'[755447] Se cambia estado de la variable para saber que se inicio el proceso de contabilizacion desde este hilo
					ContabilizandoEnsamble = True
					Cl_Contabilizacion.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, combotransaccion, DocumentoW, "0", Nothing, Nothing, Nothing, Nothing, 1, 1, 1, Now.Date, 1, 0, 0, 0, 0, Nothing, "0", "0", "0", obj_variables_globales)

					'[755447] Se cambia estado de la variable para saber que se finalizó el proceso de contabilizacion desde este hilo
					ContabilizandoEnsamble = False

				End If
			End If

		End If
	End Sub

	Public Shared Function CreaEnsamble(ByVal PTransaccionP As String, ByVal PIntTransaccionS As String, ByVal PDocumento As Long, ByVal PdatFecha As Date, ByVal PVendedor As String, ByVal PintIncluyeProductoEnsamble As Byte, ByVal PTipoEnsamble As Integer, ByVal PEnsamblexBodega As Byte, ByVal PIntAnoCartera As Double, ByVal PIntPeriodoCartera As Double, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim PstrProducto As String
		Dim PrIntBodega As String
		Dim PstrLote As String
		Dim PstrSerie As String
		Dim PstrSerie1 As String

		Dim PintCantidad As Double
		Dim Pintvalor As Double
		Dim Strsql As String
		Dim TransaccionW As String
		Dim BodegaW As String
		Dim TerceroW As String
		CreaEnsamble = False
		' ojo se quita para eleinco 
		'caso 169250
		'If Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionP, "IntBodegaAux") = 1 Then
		'BodegaW = Cl_FuncionesBD.GetDocumentoCampoString(PTransaccionP, PDocumento, "IntBodegaDes")
		'Else
		'BodegaW = Cl_FuncionesBD.GetDocumentoCampoString(PTransaccionP, PDocumento, "IntBodega")
		'End If
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			Usuario = obj_variables_globales.Usuario.Usuario
		End If

		Cl_Versiones.EstablecerConfiguracionRegional()
		BodegaW = Cl_FuncionesBD.GetDocumentoCampoString(PTransaccionP, PDocumento, "IntBodega", obj_variables_globales)
		If Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccionP, "IntDocumentoAuxTerceroAux", obj_variables_globales) = 1 Then
			TerceroW = Cl_FuncionesBD.GetDocumentoCampoString(PTransaccionP, PDocumento, "StrTerceroAux", obj_variables_globales)
		Else
			TerceroW = Cl_FuncionesBD.GetDocumentoCampoString(PTransaccionP, PDocumento, "StrTercero", obj_variables_globales)
		End If
		'se valida si el estado del documento es 5 que significa que ya esta terminado para que no se tengan modificaciones
		If Cl_FuncionesBD.GetDocumentoCampoInteger(PIntTransaccionS, PDocumento, "IntEstado", obj_variables_globales) = 5 Then
			Exit Function
		End If

		Strsql = "delete  from tbldocumentos" & vbCrLf
		Strsql += "Where Inttransaccion = '" & PIntTransaccionS & "'" & vbCrLf
		Strsql += "And Intdocumento = " & PDocumento & vbCrLf
		Strsql += "And Intempresa = " & EmpresaActual & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Strsql = "INSERT INTO TblDocumentos ( IntEmpresa, IntTransaccion, IntDocumento, IntAno, IntPeriodo, DatFecha, DatVencimiento, StrTercero, IntBodega,StrDVendedor,StrReferencia1, StrUsuarioGra, IntAnoCartera, IntPeriodoCartera, StrConceptoDocAdicional, StrFormaDePagoDian)" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",'" & PIntTransaccionS & "'" & vbCrLf
		Strsql += "," & PDocumento & vbCrLf
		Strsql += "," & AgnoActual & vbCrLf
		Strsql += "," & PeriodoActual & vbCrLf
		Strsql += ",'" & PdatFecha & "'" & vbCrLf
		Strsql += ",'" & PdatFecha & "'" & vbCrLf
		Strsql += ",'" & TerceroW & "'" & vbCrLf
		Strsql += ",'" & BodegaW & "'" & vbCrLf
		Strsql += ",'" & PVendedor & "'" & vbCrLf
		Strsql += ",StrReferencia1 as Referencia1" & vbCrLf
		Strsql += ",'" & Usuario & "'" & vbCrLf
		Strsql += ",IntAnoCartera, IntPeriodoCartera ,StrConceptoDocAdicional , StrFormaDePagoDian" & vbCrLf
		Strsql += "FROM TblDocumentos" & vbCrLf
		Strsql += "Where IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And IntTransaccion = '" & PTransaccionP & "'" & vbCrLf
		Strsql += "And IntDocumento = " & PDocumento & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		Strsql = "select StrProducto as Producto" & vbCrLf
		Strsql += ",IntBodega as Bodega" & vbCrLf
		Strsql += ",StrLote as Lote" & vbCrLf
		Strsql += ",Strserie as Serie" & vbCrLf
		Strsql += ",Strserie1 as Serie1" & vbCrLf
		Strsql += ",IntCantidadDoc as Cantidad" & vbCrLf
		Strsql += ",IntValorUnitario as VrUnitario" & vbCrLf
		Strsql += "from TblDetalleDocumentos" & vbCrLf
		'Strsql += "Inner Join TblEnsamble On TblDetalleDocumentos.StrProducto = TblEnsamble.StrProductoPPal" & vbCrLf

		Strsql += "Where TblDetalleDocumentos.Intempresa = " & EmpresaActual & vbCrLf
		Strsql += "And TblDetalleDocumentos.Inttransaccion = '" & PTransaccionP & "'" & vbCrLf
		Strsql += "and TblDetalleDocumentos.Intdocumento = " & PDocumento & vbCrLf
		Strsql += "and TblDetalleDocumentos.StrProducto in (Select StrProductoPpal From TblEnsamble)" & vbCrLf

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
			PrIntBodega = Lector.Rows(J)("Bodega")
			PstrLote = Lector.Rows(J)("Lote")
			PstrSerie = Lector.Rows(J)("Serie")
			PstrSerie1 = Lector.Rows(J)("Serie1")
			PintCantidad = Lector.Rows(J)("Cantidad")
			Pintvalor = Lector.Rows(J)("VrUnitario")
			Call CreaEnsambleDetalle(TerceroW, PIntTransaccionS, PDocumento, PstrProducto, PintCantidad, PstrSerie, PstrSerie1, BodegaW, Pintvalor, PintIncluyeProductoEnsamble, PTipoEnsamble, PEnsamblexBodega, 0, 0, 0, PTransaccionP, obj_variables_globales)



		Next J

		If Cl_FuncionesBD.GetTransaccionCampoByte(PIntTransaccionS, "intmanEnsamble", obj_variables_globales) = 1 Then
			TransaccionW = Cl_FuncionesBD.GetTransaccionCampoString(PIntTransaccionS, "IntTrEnsamble", obj_variables_globales)
			Call CreaEnsamble(PIntTransaccionS, TransaccionW, PDocumento, PdatFecha, PVendedor, PintIncluyeProductoEnsamble, PTipoEnsamble, PEnsamblexBodega, PIntAnoCartera, PIntPeriodoCartera, obj_variables_globales)
		End If

		Call TrdTotalizaDocumento(PIntTransaccionS, PDocumento, 0, 0, 0, PIntAnoCartera, PIntPeriodoCartera, 0, obj_variables_globales)
		'se valida si el documento auxiliar tiene items
		If Cl_FuncionesBD.RegistrosDocumento(PIntTransaccionS, PDocumento, EmpresaActual, obj_variables_globales) = 0 Then
			Strsql = "delete  from tbldocumentos " & vbCrLf
			Strsql += "Where Inttransaccion = '" & PIntTransaccionS & "'" & vbCrLf
			Strsql += "And Intdocumento = " & PDocumento & vbCrLf
			Strsql += "And Intempresa = " & EmpresaActual & vbCrLf
			Strsql += "And IntRegistros = 0" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
		End If


	End Function

	Public Shared Sub TrdTotalizaDocumento(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PEncabezado As Byte, ByVal PTotalesManual As Integer, Pinventario As Byte, ByVal PIntAnoCartera As Double, ByVal PIntPeriodoCartera As Double, Optional ByVal GintPuntos As Double = 0, Optional ByVal obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim trdTotalizaDoc As Thread
		Cl_Versiones.EstablecerConfiguracionRegional()
		trdTotalizaDoc = New Thread(DirectCast(Sub() Cl_FuncionesDoc.TotalizaDocumento(PTransaccion, PDocumento, 0, 0, 0, PIntAnoCartera, PIntPeriodoCartera, 0, False, obj_variables_globales), ThreadStart))
		trdTotalizaDoc.IsBackground = True
		trdTotalizaDoc.Start()

	End Sub

	''' <summary>
	''' Crea el detalle del documento por cada uno de los componentes del ensamble
	''' </summary>
	''' <param name="PTercero">Tercero</param>
	''' <param name="PTransaccion">Transacción</param>
	''' <param name="PintDocumento">Documento</param>
	''' <param name="PstrProducto">Producto</param>
	''' <param name="PstrProductoSec">Producto secundario</param>
	''' <param name="PIntCantidadProducto">Cabtidad del producto</param>
	''' <param name="PintCantidad">Cantidad</param>
	''' <param name="PStrSerie">Serie</param>
	''' <param name="PStrSerie1">Serie 1</param>
	''' <param name="PIntFactor">Factor</param>
	''' <param name="PIntBodega">Bodega</param>
	''' <param name="PDescripcion1">Detlla del componete del ensamblado</param>
	''' <remarks></remarks>
	Public Shared Sub CreaEnsambleDetalleProd(ByVal PTercero As String, ByVal PTransaccion As String, ByVal PintDocumento As Long, ByVal PstrProducto As String, ByVal PstrProductoSec As String, ByVal PstrUnidad As String, ByVal PIntCantidadProducto As Double, ByVal PintCantidad As Double, ByVal PStrSerie As String, ByVal PStrSerie1 As String, ByVal PIntFactor As Double, ByVal PIntBodega As String, ByVal PDescripcion1 As String, ByVal PstrLote As String, ByVal PstrTalla As String, ByVal PstrColor As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		PStrSerie1 = PStrSerie1 & "-" & PStrSerie
		PStrSerie = PstrProducto
		Dim ValorUnitario As Double
		Dim Msg As String = ""
		Dim PIntCantidadInv As Double
		PIntCantidadInv = PIntCantidadProducto


		Try

			ValorUnitario = Cl_FuncionesBD.GetInventarioCosto(PstrProductoSec, PstrLote, PIntBodega, PTransaccion, False, obj_variables_globales)

			Cl_FuncionesDoc.CreaDetalleDocumentos(PTransaccion, PintDocumento, PstrProductoSec, PstrUnidad, PstrLote, PstrTalla, PstrColor, "0", PTercero, PintCantidad, PIntCantidadInv, ValorUnitario, PStrSerie, PStrSerie1, "0", "0", PIntFactor, Now.Date, Now.Date, PIntBodega, False, 0, 0, "0", "0", "0", "0", "0", 0, ValorUnitario * PintCantidad, PDescripcion1, True, 0, Msg, False, False, 0, 0, "0", False, 1, Nothing, False, obj_variables_globales)

		Catch ex As Exception

		End Try

	End Sub

	Public Shared Sub TrdActualizaCostoProducto(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal EmpresaActual As Integer, ByVal AnoActual As Integer, ByVal PeriodoActual As Integer, Optional ByVal obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim trdActualizaCosto As Thread
		Cl_Versiones.EstablecerConfiguracionRegional()
		trdActualizaCosto = New Thread(DirectCast(Sub() ActualizaCostoProducto(PTransaccion, PDocumento, EmpresaActual, AnoActual, PeriodoActual, obj_variables_globales), ThreadStart))
		trdActualizaCosto.IsBackground = True
		trdActualizaCosto.Start()

	End Sub

	''' <summary>
	''' Actualiza el costo del producto 
	''' </summary>
	''' <param name="PTransaccion">Transación</param>
	''' <param name="PDocumento">Documento</param>
	''' <remarks></remarks>
	Public Shared Sub ActualizaCostoProducto(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal EmpresaActual As Integer, ByVal AnoActual As Integer, ByVal PeriodoActual As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim IntVrCosto As Double
		Dim Strsql As String
		Dim dt As DataTable = New DataTable()
		Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL()
		If Not IsNothing(obj_variables_globales) Then
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
		End If

		Dim i As Integer = 0

		Try
			Strsql = "Select distinct TblDetalleDocumentos.StrProducto As Producto, TblDetalleDocumentos.IntValorUnitario as ValorUnitario,TblProductos.IntPorcentaje As Porcentaje" & vbCrLf
			Strsql += "from TblDetalleDocumentos" & vbCrLf
			Strsql += "inner join TblProductos On TblDetalleDocumentos.StrProducto =TblProductos.StrIdProducto" & vbCrLf
			Strsql += "Where IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And inttransaccion = '" & PTransaccion & "'" & vbCrLf
			Strsql += "And intdocumento = " & PDocumento & vbCrLf
			dt = Cmd.SelectSqlDataSet(Strsql, "TB1", True, obj_variables_globales).Tables("TB1")

			If dt.Rows.Count > 0 Then
				'actualiza la tabla de costos
				Dim Bodega As New HgiComboTabla
				Bodega.TxtClave.Text = "*"
				Cl_FuncionesBD.QryTmpProductos(Bodega, "*", obj_variables_globales)

				For i = 0 To dt.Rows.Count - 1

					IntVrCosto = Cl_FuncionesBD.ActualizaPrecio1(AnoActual, PeriodoActual, dt.Rows(i)("Producto"), CDbl(dt.Rows(i)("Porcentaje")), obj_variables_globales)

					If Cl_FuncionesBD.GetEmpresaCampoByte("IntActualizaPrecioAuto", obj_variables_globales) = 1 Then
						IntVrCosto = Cl_Funciones.RedondearValorProductos(IntVrCosto, obj_variables_globales)
					End If

					Strsql = "Update TblProductos" & vbCrLf
					Strsql += "Set IntPrecio1= " & IntVrCosto & vbCrLf
					Strsql += "Where StrIdProducto = '" & dt.Rows(i)("Producto") & "'" & vbCrLf

					Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

					If Cl_FuncionesBD.GetEmpresaCampoByte("IntActualizaPrecioAuto", obj_variables_globales) = 1 And Cl_FuncionesBD.GetEmpresaCampoByte("intActualizaConPrecio1", obj_variables_globales) = 1 Then
						Cl_FuncionesBD.ActualizaPreciosConPrecio1("From TblProductos Where StrIdProducto = '" & dt.Rows(i)("Producto") & "'", obj_variables_globales)
					End If

				Next
			End If

		Catch ex As Exception

		End Try

	End Sub

	''' <summary>
	''' Obtiene el detalle del documento segun la información que tenga el ensamble
	''' </summary>
	''' <param name="PTercero">Tercero</param>
	''' <param name="PTransaccion">Transacción</param>
	''' <param name="PintDocumento">Documento</param>
	''' <param name="PstrProducto">Producto</param>
	''' <param name="PIntCantidadProducto">Cantidad Producto</param>
	''' <param name="PStrSerie">Serie</param>
	''' <param name="PStrSerie1">Serie 1</param>
	''' <param name="PStrBodega">Bodega</param>
	''' <param name="Pintvalor">Valor</param>
	''' <param name="PintIncluyeEnsambletransaccion">Incluye ensamble en la transacción</param>
	''' <param name="PTipoEnsamble">Tipo de Ensamble</param>
	''' <param name="PEnsamblexBodega">Ensamble por Bodega</param>
	''' <param name="PXFactor">Factor</param>
	''' <param name="PIntBaseProd">Base del porducto</param>
	''' <remarks></remarks>
	Public Shared Sub CreaEnsambleDetalle(ByVal PTercero As String, ByVal PTransaccion As String, ByVal PintDocumento As Long, ByVal PstrProducto As String, ByVal PIntCantidadProducto As Double, ByVal PStrSerie As String, ByVal PStrSerie1 As String, ByVal PStrBodega As String, ByVal Pintvalor As Double, ByVal PintIncluyeEnsambletransaccion As Byte, ByVal PTipoEnsamble As Integer, ByVal PEnsamblexBodega As Byte, ByVal PXFactor As Byte, PIntBaseProd As Double, ByVal PProduccion As Byte, ByVal PTransaccionOrig As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim PstrProductoSec As String
		Dim IntCantidad As Double
		Dim IntFactor As Double
		Dim Strsql As String
		Dim PDescipcion1 As String = ""
		Dim ControlExistencias As Byte
		Dim TipoTransaccion As Integer
		Dim a As String
		Dim PstrUnidad As String = String.Empty
		Dim IntLote As String
		Dim StrTalla As String
		Dim StrColor As String
		Dim AlertaSinKardex As Boolean = False

		Try
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			Dim DecimalesCantidad As Byte = Cl_VariablesGlobales.DecimalesCantidad
			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
				DecimalesCantidad = obj_variables_globales.DecimalesCantidad
			End If

			TipoTransaccion = Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntTipoTransaccion", obj_variables_globales)
			ControlExistencias = Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "intControlExistencias", obj_variables_globales)

			Strsql = "select StrProductoSecundario as ProductoSec" & vbCrLf
			Strsql += ",IntCantidad as Cantidad" & vbCrLf
			Strsql += ",StrBodega as Bodega" & vbCrLf
			Strsql += ",StrDetalle as Detalle" & vbCrLf
			Strsql += ",IntTipo as Tipo" & vbCrLf
			Strsql += ",StrUnidad as Unidad" & vbCrLf
			Strsql += "From TblEnsamble" & vbCrLf
			Strsql += "Where StrProductoPpal = '" & PstrProducto & "'" & vbCrLf
			'Si el tipo es igual a 0 descarga todos los componentes del ensamblado
			If PTipoEnsamble > 0 Then
				Strsql += "And IntTipo = " & PTipoEnsamble & vbCrLf
			End If
			Strsql += "Order by IntOrden, IntId" & vbCrLf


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
			If Lector.Rows.Count > 0 Then
				For J = 0 To Lector.Rows.Count - 1
					PstrProductoSec = Lector.Rows(J)("ProductoSec")

					If PXFactor = 1 Then
						IntFactor = CDbl(Lector.Rows(J)("Cantidad"))
						IntCantidad = (IntFactor / 100) * PIntBaseProd * PIntCantidadProducto
						IntCantidad = Math.Round(IntCantidad, DecimalesCantidad)
					Else
						IntCantidad = CDbl(Lector.Rows(J)("Cantidad")) * PIntCantidadProducto
						IntFactor = 1
						IntCantidad = Math.Round(IntCantidad, DecimalesCantidad)
					End If
					If PEnsamblexBodega = 1 Then
						PStrBodega = Lector.Rows(J)("Bodega")
					End If

					IntLote = 0
					StrTalla = 0
					StrColor = 0

					If Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntLotexVencimiento", obj_variables_globales) Then
						Dim Lotes As DataTable = Cl_FuncionesBD.LoteProximoVencer(PstrProductoSec, PStrBodega, 1, obj_variables_globales)
						Dim ExistenciasLote As Integer

						For i = 0 To Lotes.Rows.Count - 1
							ExistenciasLote = Lotes.Rows(i)("Saldo")
							IntLote = Lotes.Rows(i)("Lote")
							StrTalla = Lotes.Rows(i)("Talla")
							StrColor = Lotes.Rows(i)("Color")

							'Si encuentra un lote con saldo disponible, se sale del ciclo y no busca mas lotes
							If ExistenciasLote >= IntCantidad Then
								Exit For
							End If

							'En caso de que ningun lote tenga inventario, se asigna el lote proximo a vencer
							IntLote = Lotes.Rows(0)("Lote")
							StrTalla = Lotes.Rows(0)("Talla")
							StrColor = Lotes.Rows(0)("Color")
						Next
					End If

					PDescipcion1 = Lector.Rows(J)("Detalle").ToString()
					PStrSerie1 = Lector.Rows(J)("Tipo").ToString()
					PstrUnidad = Lector.Rows(J)("Unidad").ToString()

					If Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntTipoTransaccion", obj_variables_globales) = 3 And ControlExistencias = 1 Then
						AlertaSinKardex = True
					End If

					'se valida si el porducto maneja Kardex
					If Cl_FuncionesBD.GetProductoCampoByte(PstrProductoSec, "IntKardex", obj_variables_globales) Then

						'Valida que la transacción sea de tipo 4:Traslado o 20:Salida.
						If TipoTransaccion = 4 Or TipoTransaccion = 20 Or AlertaSinKardex Then
							Select Case ControlExistencias
								Case 0
									Call CreaEnsambleDetalleProd(PTercero, PTransaccion, PintDocumento, PstrProducto, PstrProductoSec, PstrUnidad, IntCantidad, IntCantidad, PStrSerie, PStrSerie1, IntFactor, PStrBodega, PDescipcion1, IntLote, StrTalla, StrColor, obj_variables_globales)
								Case 1
									If IntCantidad > Cl_FuncionesBD.GetInventarioSaldo(PstrProductoSec, IntLote, StrTalla, StrColor, PStrBodega, "0", True, True, True, True, obj_variables_globales) Then
										a = " Saldo Inexistente Producto Ensamble " & PstrProductoSec & " del Producto Principal " & PstrProducto
										If AlertaSinKardex Then
											Cl_FuncionesForms.MensajeAdvierte(a, obj_variables_globales)
										Else
											Cl_FuncionesForms.MensajeCritico(a)
										End If
									End If
									Call CreaEnsambleDetalleProd(PTercero, PTransaccion, PintDocumento, PstrProducto, PstrProductoSec, PstrUnidad, IntCantidad, IntCantidad, PStrSerie, PStrSerie1, IntFactor, PStrBodega, PDescipcion1, IntLote, StrTalla, StrColor, obj_variables_globales)
								Case 2
									If IntCantidad > Cl_FuncionesBD.GetInventarioSaldo(PstrProductoSec, IntLote, StrTalla, StrColor, PStrBodega, "0", True, True, True, True, obj_variables_globales) Then
										a = " Saldo Inexistente Producto Ensamble " & PstrProductoSec & " del Producto Principal " & PstrProducto
										Cl_FuncionesForms.MensajeCritico(a)
										'656345
										'Valida si la funcion crea ensamble en detalle o se esta llamando del  boton de produccion para validar existencia 
										If PProduccion = 1 Then
											Exit Sub
										Else
											'656345
											'Se elimina el producto principal
											Strsql = "delete  from TblDetalleDocumentos" & vbCrLf
											Strsql += "Where IntEmpresa = " & EmpresaActual & vbCrLf
											Strsql += "And inttransaccion = '" & PTransaccionOrig & "'" & vbCrLf
											Strsql += "And intdocumento = " & PintDocumento & vbCrLf
											Strsql += "And StrProducto = '" & PstrProducto & "'" & vbCrLf
											Strsql += "And IntCantidad = " & PIntCantidadProducto & vbCrLf
											Strsql += "And StrSerie = '" & PStrSerie & "'" & vbCrLf
											If Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales) = "OK" Then

												If J > 0 Then
													'Se elimina los componentes que ya se han descargado del producto principal
													Dim i As Integer
													For i = 0 To J - 1
														Strsql = "delete  from TblDetalleDocumentos" & vbCrLf
														Strsql += "Where Intempresa = " & EmpresaActual & vbCrLf
														Strsql += "And Inttransaccion = '" & PTransaccion & "'" & vbCrLf
														Strsql += "and Intdocumento = " & PintDocumento & vbCrLf
														Strsql += "And StrProducto = '" & Lector.Rows(i)("ProductoSec") & "'" & vbCrLf
														Strsql += "And StrSerie = '" & PstrProducto & "'" & vbCrLf
														Try
															Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
														Catch ex As Exception
															Cl_FuncionesForms.MensajeCritico(String.Format("No se pudo Eliminar Componente {0}, del documento de ensamble. inconsistencia {1}", Lector.Rows(i)("ProductoSec"), ex.Message))
														End Try
													Next i
												End If

												Exit Sub
											End If
										End If
									Else
										Call CreaEnsambleDetalleProd(PTercero, PTransaccion, PintDocumento, PstrProducto, PstrProductoSec, PstrUnidad, IntCantidad, IntCantidad, PStrSerie, PStrSerie1, IntFactor, PStrBodega, PDescipcion1, IntLote, StrTalla, StrColor, obj_variables_globales)
									End If
							End Select
						Else
							Call CreaEnsambleDetalleProd(PTercero, PTransaccion, PintDocumento, PstrProducto, PstrProductoSec, PstrUnidad, IntCantidad, IntCantidad, PStrSerie, PStrSerie1, IntFactor, PStrBodega, PDescipcion1, IntLote, StrTalla, StrColor, obj_variables_globales)
						End If
					Else
						Call CreaEnsambleDetalleProd(PTercero, PTransaccion, PintDocumento, PstrProducto, PstrProductoSec, PstrUnidad, IntCantidad, IntCantidad, PStrSerie, PStrSerie1, IntFactor, PStrBodega, PDescipcion1, IntLote, StrTalla, StrColor, obj_variables_globales)
					End If
				Next J
			End If



			If PintIncluyeEnsambletransaccion = 1 Then
				Call CreaEnsambleDetalleProd(PTercero, PTransaccion, PintDocumento, PstrProducto, PstrProducto, PIntCantidadProducto, PstrUnidad, 1, PStrSerie, PStrSerie1, IntFactor, PStrBodega, PDescipcion1, IntLote, StrTalla, StrColor, obj_variables_globales)
			End If
		Catch ex As Exception

		End Try

	End Sub


	''' <summary>
	''' obteniene la cantidad de imagenes asociadas a un docuemnto.
	''' </summary>
	''' <param name="Empresa">codigo de la empresa</param>
	''' <param name="PTransaccion">codigo de la transaccion</param>
	''' <param name="PDocumento">nuemro de documento</param>
	''' <returns>cantidad de imagenes almacenadas para ese documento</returns>
	''' <remarks></remarks>
	Public Shared Function GetRegistrosImagenes(ByVal Empresa As Integer, ByVal PTransaccion As String, ByVal PDocumento As Long) As Integer
		Dim Strsql As String = ""
		Dim registros As Integer
		Try
			Strsql = "select count(*)" & vbCrLf
			Strsql += "From TblGestionDocumentos" & vbCrLf
			Strsql += "Where StrProducto = '" & Empresa & "-" & PTransaccion & "-" & PDocumento & "'"
			registros = Cl_VariablesGlobales.RetornaSql(Strsql)
		Catch ex As Exception

		End Try
		Return registros
	End Function
	''' <summary>
	''' obtiene la cantidad de registros en el detalle
	''' </summary>
	''' <param name="Empresa">codigo de la empresa</param>
	''' <param name="PTransaccion">codigo de la transaccion</param>
	''' <param name="PDocumento">numero de documento</param>
	''' <returns>cantidad de registros del documento</returns>
	''' <remarks></remarks>
	Public Shared Function GetRegistrosDetalle(ByVal Empresa As Integer, ByVal PTransaccion As String, ByVal PDocumento As Long) As Integer
		Dim Strsql As String = ""
		Dim registros As Integer
		Try
			Strsql = "select count(*)" & vbCrLf
			Strsql += "From Tbldetalledocumentos" & vbCrLf
			Strsql += "Where IntEmpresa = " & Empresa & vbCrLf
			Strsql += "And IntTransaccion = '" & PTransaccion & "'" & vbCrLf
			Strsql += "And IntDocumento = " & PDocumento & vbCrLf
			registros = Cl_VariablesGlobales.RetornaSql(Strsql)
		Catch ex As Exception

		End Try
		Return registros
	End Function

	''' <summary>
	''' Obtiene el valor total de los intereses del documento
	''' </summary>
	''' <param name="PTransaccion">transacción</param>
	''' <param name="PDocumento">documento</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function GetInteresDocumento(ByVal Empresa As Integer, ByVal PTransaccion As String, ByVal PDocumento As Long, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim Strsql As String = ""
		Dim intereses As Double = 0
		Strsql = "SELECT Sum(IntInteres) as Interes" & vbCrLf
		Strsql += "From TblDocumentosCuotas " & vbCrLf
		Strsql += "Where IntEmpresa = " & Empresa & vbCrLf
		Strsql += "And IntTransaccion = '" & PTransaccion & "'" & vbCrLf
		Strsql += "And IntDocumento = " & PDocumento & vbCrLf

		Try
			intereses = Cl_VariablesGlobales.RetornaSql(Strsql, True, obj_variables_globales)
		Catch ex As Exception

		End Try
		Return intereses
	End Function

	''' <summary>
	''' Valida el presupuesto mensual o semestral
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function ValidarPresupuesto(ByVal PDocumentoG As TblDocumentos, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim StrSql As String = ""
		Dim IntClase As Integer = 0
		Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL()
		Dim Cmd1 As Cl_EjecutarSQL = New Cl_EjecutarSQL()

		Dim dtDoc As DataTable = New DataTable()
		Dim valorTotal As Double = 0
		Dim Cuenta As String = "0"
		Dim valorPresupuesto As Double = 0
		Dim PresupuestoAct As Double = 0
		Dim i As Integer = 0

		If Not IsNothing(obj_variables_globales) Then
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)

			Cmd1.CerrarConexionSQL()
			Cmd1 = New Cl_EjecutarSQL(obj_variables_globales)
		End If

		'Obtiene el valor total del documento segun los registros del Detalle

		StrSql = "Select StrProducto,IntValorTotal" & vbCrLf
		StrSql += "From TblDetalleDocumentos " & vbCrLf
		StrSql += "Where IntEmpresa = " & PDocumentoG.IntEmpresa & vbCrLf
		StrSql += "And IntTransaccion = '" & PDocumentoG.IntTransaccion & "'" & vbCrLf
		StrSql += "And IntDocumento = " & PDocumentoG.IntDocumento & vbCrLf
		StrSql += "order by IntId desc"

		dtDoc = Cmd1.SelectSqlDataSet(StrSql, "TB1", True, obj_variables_globales).Tables("TB1")
		If dtDoc.Rows.Count > 0 Then
			For i = 0 To dtDoc.Rows.Count() - 1
				Dim dt As DataTable = New DataTable()
				valorTotal += dtDoc.Rows(i)("IntValorTotal")

				'Obtiene la cuenta segun el producto
				StrSql = "Select TblClases.StrIdClase as Clase, TblClases.StrCuentaPCGA as Cuenta" & vbCrLf
				StrSql += "From TblProductos" & vbCrLf
				StrSql += "Inner Join TblClases on TblProductos.StrClase=TblClases.StrIdClase" & vbCrLf
				StrSql += "Where TblProductos.StrIdProducto='" & dtDoc.Rows(i)("StrProducto") & "'" & vbCrLf

				dt = Cmd.SelectSqlDataSet(StrSql, "TB2", True, obj_variables_globales).Tables("TB2")

				If dt.Rows.Count > 0 Then
					Cuenta = dt.Rows(0)("Cuenta")
					Cl_VariablesGlobales.StrClase = dt.Rows(0)("Clase")
				End If


				'Obtiene el presupuesto generar por transacción
				StrSql = "Select Sum(valorDoc) as valorDoc" & vbCrLf
				StrSql += "From QryPresupuesto" & vbCrLf
				StrSql += "Where IntEmpresa=" & PDocumentoG.IntEmpresa & vbCrLf
				StrSql += "And IntAno=" & PDocumentoG.IntAno & vbCrLf
				StrSql += "And IntPeriodo<=" & PDocumentoG.IntPeriodo & vbCrLf
				StrSql += "And IntTransaccion='" & PDocumentoG.IntTransaccion & "'" & vbCrLf
				StrSql += "And StrCuentaPCGA= '" & Cuenta & "'" & vbCrLf

				dt = Cmd.SelectSqlDataSet(StrSql, "TB2", True, obj_variables_globales).Tables("TB2")

				If dt.Rows.Count > 0 Then
					valorPresupuesto = dt.Rows(0)("valorDoc")
				End If

				'Obtiene el presupuesto 
				Dim j As Integer = 0
				StrSql = "Select IntAno" & vbCrLf

				'valida el modo en que se encuentra el manejo del presupuesto
				If Cl_FuncionesBD.GetEmpresaCampoInteger("IntManPresupuesto", obj_variables_globales) = 0 Then
					'menejo de presupuesto mensual
					For j = 1 To PDocumentoG.IntPeriodo
						StrSql += ", IntValor" & j & vbCrLf
					Next
				Else
					'menejo de presupuesto semestral
					Dim mes As Integer = 0

					If PDocumentoG.IntPeriodo <= 6 Then
						mes = 6
					Else
						mes = 12
					End If

					For j = 1 To mes
						StrSql += ", IntValor" & j & vbCrLf
					Next
				End If

				StrSql += "From tblpresupuesto" & vbCrLf
				StrSql += "Where IntEmpresa=" & PDocumentoG.IntEmpresa & vbCrLf
				StrSql += "And IntAno=" & PDocumentoG.IntAno & vbCrLf
				StrSql += "And StrCuenta='" & Cuenta & "'" & vbCrLf

				dt = Cmd.SelectSqlDataSet(StrSql, "TB2", True, obj_variables_globales).Tables("TB2")

				If dt.Rows.Count > 0 Then
					For j = 1 To PDocumentoG.IntPeriodo
						PresupuestoAct += dt.Rows(0)("IntValor" & j)
					Next

				End If

				If valorPresupuesto > PresupuestoAct Then

					Return True
					Exit For
				End If
			Next
		End If

		Return False

	End Function
	''' <summary>
	'''proceso para las notas credito elabora el pago de la nota credito
	''' </summary>
	''' <param name="PDocumentoG">objeto documento</param>
	''' <remarks></remarks>
	Public Shared Sub DevuelveCartera(ByVal PDocumentoG As TblDocumentos, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Cl_FuncionesBD.EliminaPago(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, obj_variables_globales)
		Cl_FuncionesBD.GrabaCabPago(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, PDocumentoG.StrTercero, PDocumentoG.DatFecha, PDocumentoG.StrDVendedor, obj_variables_globales)
		If PDocumentoG.IntCartera Then
			Cl_FuncionesBD.GrabaDetPago(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, obj_variables_globales)
		End If

	End Sub
	''' <summary>
	''' habilita los campos del detalle del docuemtno
	''' </summary>
	''' <param name="Paccion"></param>
	''' <param name="PHabilita"></param>
	''' <param name="forma"></param>
	''' <remarks></remarks>
	Public Shared Sub HabilitarDetalle(ByVal Paccion As Byte, ByVal PHabilita As Boolean, ByVal forma As Object)
		Dim PControl As Object
		For Each PControl In forma.PanelDetalle.Controls
			Cl_FuncionesForms.HabilitaControl(PControl, Paccion, PHabilita)
		Next
	End Sub
	''' <summary>
	''' convierte el objeto de documentos en un dataset y lo guarda en la tabla documentos
	''' </summary>
	''' <param name="PDocumentoG">objeto documento</param>
	'''<param name="ControlConcecutivo" >Indica si la transaccion el concecutivo es al grabar o al imprimir</param>
	''' <remarks></remarks>
	Public Shared Function ConvertirDoc(ByRef PDocumentoG As TblDocumentos, ByVal ControlConcecutivo As Boolean, ByVal IntManConsecutivo As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim Tbldocumentos As New DataTable
		Dim AsignaConcecutivo As Boolean
		Dim StrSql As String
		Dim sql As String
		Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL()

		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim TipoPuntos As Integer = Cl_VariablesGlobales.TipoPuntos

		If Not IsNothing(obj_variables_globales) Then
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			TipoPuntos = obj_variables_globales.TipoPuntos
		End If

		' se valida si el control consecutivo es falso es al grabar y se debe asignar siempre y cuando controle consecutivo
		If ControlConcecutivo = False Then
			If IntManConsecutivo Then
				AsignaConcecutivo = True
			End If

		End If
		sql = "select * from tbldocumentos" & vbCrLf
		sql += "where intempresa= " & PDocumentoG.IntEmpresa & vbCrLf
		sql += "and inttransaccion= '" & PDocumentoG.IntTransaccion & "'" & vbCrLf
		sql += "and intdocumento= " & PDocumentoG.IntDocumento & vbCrLf

		Tbldocumentos = Cmd.SelectSqlDataSet(sql, "TB1", True, obj_variables_globales).Tables("TB1")

		If Cmd.ds.Tables("TB1").Rows.Count = 0 Then
			PDocumentoG.DatFechaGra = Date.Now
			Dim NuevaFila As DataRow = Cmd.ds.Tables("TB1").NewRow
			Cmd.ds.Tables("TB1").Rows.Add(NuevaFila)
			Cmd.ds.Tables("TB1").Rows(0)("StrUsuarioGra") = PDocumentoG.StrUsuarioGra
			Cmd.ds.Tables("TB1").Rows(0)("DatFechaGra") = PDocumentoG.DatFechaGra
			Cmd.ds.Tables("TB1").Rows(0)("IntCaja") = PDocumentoG.IntCaja
			Cmd.ds.Tables("TB1").Rows(0)("IdSeguridad") = Guid.NewGuid()

			''Cmd.ds.Tables("TB1").Rows(0)("IntFacturaEEstado") = 0
			'si la transaccion se debe asignar consecutivo  y el numero de documento llega en cero 
			If AsignaConcecutivo And PDocumentoG.IntDocumento = 0 Then
				PDocumentoG.IntDocumento = CType(Cl_FuncionesBD.GetDocumentoConsecutivo(PDocumentoG.IntTransaccion, obj_variables_globales), String) + 1

				'[715731] 
				StrSql = "UPDATE TblDocumentosAnexos Set IntDocumento = " & PDocumentoG.IntDocumento & vbCrLf
				StrSql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
				StrSql += "AND IntTransaccion = '" & PDocumentoG.IntTransaccion & "'" & vbCrLf
				StrSql += "And IntDocumento = " & 0 & vbCrLf
				Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)
			End If
		End If

		Cmd.ds.Tables("TB1").Rows(0)("IntTipoPuntos") = TipoPuntos
		Cmd.ds.Tables("TB1").Rows(0)("IntEmpresa") = PDocumentoG.IntEmpresa
		Cmd.ds.Tables("TB1").Rows(0)("IntTransaccion") = PDocumentoG.IntTransaccion
		Cmd.ds.Tables("TB1").Rows(0)("IntDocumento") = PDocumentoG.IntDocumento
		Cmd.ds.Tables("TB1").Rows(0)("IntAno") = PDocumentoG.IntAno
		Cmd.ds.Tables("TB1").Rows(0)("IntAnoCartera") = PDocumentoG.IntAnoCartera
		Cmd.ds.Tables("TB1").Rows(0)("IntPeriodo") = PDocumentoG.IntPeriodo
		Cmd.ds.Tables("TB1").Rows(0)("IntPeriodoCartera") = PDocumentoG.IntPeriodoCartera
		Cmd.ds.Tables("TB1").Rows(0)("DatFecha") = PDocumentoG.DatFecha
		Cmd.ds.Tables("TB1").Rows(0)("DatVencimiento") = PDocumentoG.DatVencimiento
		Cmd.ds.Tables("TB1").Rows(0)("StrTercero") = PDocumentoG.StrTercero
		Cmd.ds.Tables("TB1").Rows(0)("IntVinculado") = PDocumentoG.IntVinculado
		Cmd.ds.Tables("TB1").Rows(0)("IntPorDescuento") = PDocumentoG.IntPorDescuento
		Cmd.ds.Tables("TB1").Rows(0)("StrTerceroAux") = PDocumentoG.StrTerceroAux
		Cmd.ds.Tables("TB1").Rows(0)("IntDependenciaAux") = PDocumentoG.IntDependenciaAux
		If PDocumentoG.StrDVendedor = "" Then
			PDocumentoG.StrDVendedor = "0"
		End If
		Cmd.ds.Tables("TB1").Rows(0)("StrDVendedor") = PDocumentoG.StrDVendedor
		Cmd.ds.Tables("TB1").Rows(0)("StrTransportador") = PDocumentoG.StrTransportador
		Cmd.ds.Tables("TB1").Rows(0)("IntBodega") = PDocumentoG.IntBodega
		Cmd.ds.Tables("TB1").Rows(0)("IntBodegaDes") = PDocumentoG.IntBodegaDes
		Cmd.ds.Tables("TB1").Rows(0)("StrClase") = PDocumentoG.StrClase
		Cmd.ds.Tables("TB1").Rows(0)("StrMoneda") = PDocumentoG.StrMoneda
		Cmd.ds.Tables("TB1").Rows(0)("StrSucursal") = PDocumentoG.StrSucursal
		Cmd.ds.Tables("TB1").Rows(0)("StrCCosto") = PDocumentoG.StrCCosto
		Cmd.ds.Tables("TB1").Rows(0)("StrSubCCosto") = PDocumentoG.StrSubCCosto
		Cmd.ds.Tables("TB1").Rows(0)("StrProductoP") = PDocumentoG.StrProductoP
		Cmd.ds.Tables("TB1").Rows(0)("IntCantidadP") = PDocumentoG.IntCantidadP
		Cmd.ds.Tables("TB1").Rows(0)("IntBaseP") = PDocumentoG.IntBaseP
		Cmd.ds.Tables("TB1").Rows(0)("IntCosto1") = PDocumentoG.IntCosto1
		Cmd.ds.Tables("TB1").Rows(0)("StrTipoEvento") = PDocumentoG.StrTipoEvento
		Cmd.ds.Tables("TB1").Rows(0)("IntTranAux") = PDocumentoG.IntTranAux
		Cmd.ds.Tables("TB1").Rows(0)("IntDocRef") = PDocumentoG.IntDocRef
		Cmd.ds.Tables("TB1").Rows(0)("StrTranCostos") = PDocumentoG.StrTranCostos
		Cmd.ds.Tables("TB1").Rows(0)("StrDocCostos") = PDocumentoG.StrDocCostos
		Cmd.ds.Tables("TB1").Rows(0)("StrLocal") = PDocumentoG.StrLocal
		Cmd.ds.Tables("TB1").Rows(0)("StrReferencia") = PDocumentoG.StrReferencia
		Cmd.ds.Tables("TB1").Rows(0)("StrReferencia1") = PDocumentoG.StrReferencia1
		Cmd.ds.Tables("TB1").Rows(0)("StrReferencia2") = PDocumentoG.StrReferencia2
		Cmd.ds.Tables("TB1").Rows(0)("StrReferencia3") = PDocumentoG.StrReferencia3
		Cmd.ds.Tables("TB1").Rows(0)("StrConceptoDocAdicional") = PDocumentoG.StrConceptoDocAdicional
		Cmd.ds.Tables("TB1").Rows(0)("StrPlazo") = PDocumentoG.StrPlazo
		Cmd.ds.Tables("TB1").Rows(0)("StrFormaDePagoDian") = PDocumentoG.StrFormaDePagoDian
		Cmd.ds.Tables("TB1").Rows(0)("IntTipoDoc") = PDocumentoG.IntTipoDoc
		Cmd.ds.Tables("TB1").Rows(0)("IntCuotas") = PDocumentoG.IntCuotas
		Cmd.ds.Tables("TB1").Rows(0)("IntIntervaloCuotas") = PDocumentoG.IntIntervaloCuotas
		Cmd.ds.Tables("TB1").Rows(0)("IntPuntos") = PDocumentoG.IntPuntos
		Cmd.ds.Tables("TB1").Rows(0)("DatVencimientoPuntos") = PDocumentoG.DatVencimientoPuntos
		Cmd.ds.Tables("TB1").Rows(0)("IntTurno") = PDocumentoG.IntTurno
		If PDocumentoG.DatFecha1 IsNot Nothing Then
			Cmd.ds.Tables("TB1").Rows(0)("DatFecha1") = PDocumentoG.DatFecha1
		End If
		If PDocumentoG.DatFecha2 IsNot Nothing Then
			Cmd.ds.Tables("TB1").Rows(0)("DatFecha2") = PDocumentoG.DatFecha2
		End If
		If PDocumentoG.DatFecha3 IsNot Nothing Then
			Cmd.ds.Tables("TB1").Rows(0)("DatFecha3") = PDocumentoG.DatFecha3
		End If
		If PDocumentoG.DatFecha4 IsNot Nothing Then
			Cmd.ds.Tables("TB1").Rows(0)("DatFecha4") = PDocumentoG.DatFecha4
		End If

		Cmd.ds.Tables("TB1").Rows(0)("IntCartera") = PDocumentoG.IntCartera
		Cmd.ds.Tables("TB1").Rows(0)("IntValor") = PDocumentoG.IntValor
		Cmd.ds.Tables("TB1").Rows(0)("IntDDescuento") = PDocumentoG.IntDDescuento
		Cmd.ds.Tables("TB1").Rows(0)("IntSubtotal") = PDocumentoG.IntSubtotal
		Cmd.ds.Tables("TB1").Rows(0)("IntIva") = PDocumentoG.IntIva
		Cmd.ds.Tables("TB1").Rows(0)("IntVrImpuesto1") = PDocumentoG.IntVrImpuesto1
		Cmd.ds.Tables("TB1").Rows(0)("IntTotal") = PDocumentoG.IntTotal
		Cmd.ds.Tables("TB1").Rows(0)("IntRetFte") = PDocumentoG.IntRetFte
		Cmd.ds.Tables("TB1").Rows(0)("IntRetCree") = PDocumentoG.IntRetCree
		Cmd.ds.Tables("TB1").Rows(0)("IntRetIva") = PDocumentoG.IntRetIva
		Cmd.ds.Tables("TB1").Rows(0)("IntporIntereses") = PDocumentoG.intPorIntereses
		Cmd.ds.Tables("TB1").Rows(0)("IntIntereses") = PDocumentoG.IntIntereses
		Cmd.ds.Tables("TB1").Rows(0)("IntRetIca") = PDocumentoG.IntRetIca
		Cmd.ds.Tables("TB1").Rows(0)("IntValorPar1") = PDocumentoG.IntValorPar1
		Cmd.ds.Tables("TB1").Rows(0)("IntValorPar2") = PDocumentoG.IntValorPar2
		Cmd.ds.Tables("TB1").Rows(0)("IntValorPar3") = PDocumentoG.IntValorPar3
		Cmd.ds.Tables("TB1").Rows(0)("IntValorPar4") = PDocumentoG.IntValorPar4
		Cmd.ds.Tables("TB1").Rows(0)("IntCostoAgregado") = PDocumentoG.IntCostoAgregado
		Cmd.ds.Tables("TB1").Rows(0)("IntNeto") = PDocumentoG.IntNeto
		Cmd.ds.Tables("TB1").Rows(0)("IntFletes") = PDocumentoG.IntFletes
		Cmd.ds.Tables("TB1").Rows(0)("StrObservaciones") = PDocumentoG.StrObservaciones
		Cmd.ds.Tables("TB1").Rows(0)("IntPedido") = PDocumentoG.IntPedido
		Cmd.ds.Tables("TB1").Rows(0)("StrParametroDoc") = PDocumentoG.StrParametroDoc
		Cmd.ds.Tables("TB1").Rows(0)("intTotalesManual") = PDocumentoG.IntTotalesManual
		Cmd.ds.Tables("TB1").Rows(0)("StrLoteP") = PDocumentoG.StrLoteP
		Cmd.ds.Tables("TB1").Rows(0)("IntConceptoNotasDian") = PDocumentoG.IntConceptoNotasDian
		Cmd.ds.Tables("TB1").Rows(0)("StrTipoCartera") = PDocumentoG.StrTipoCartera
		If Cmd.ds.Tables("TB1").Rows(0)("IdSeguridad") Is DBNull.Value Then
			Cmd.ds.Tables("TB1").Rows(0)("IdSeguridad") = Guid.NewGuid()
		End If
		Cmd.ds.Tables("TB1").Rows(0)("IntBienCubierto") = PDocumentoG.IntBienCubierto
		Dim str As String

		str = Cmd.ActualizarDatosDataSet(Cmd.ds, "TB1")
		If str = "OK" Then
			Return True
		Else
			Cl_FuncionesForms.MensajeCritico(str)
			Return False
		End If


	End Function

	''' <summary>
	''' Graba el detalle del documento
	''' </summary>
	''' <param name="PsoloTotaliza">Solo Totaliza</param>
	''' <returns>Si el detalle del documento fue actalizado o no</returns>
	''' <remarks></remarks>
	Public Shared Function GuardarDet(ByVal PsoloTotaliza As Boolean, ByVal PCmdDet As Cl_EjecutarSQL, ByVal PProductoAnt As String, ByRef PDocumentoG As TblDocumentos, ByRef PTransaccionG As TblTransacciones, ByVal PCambioValor As Boolean, ByRef BolExiste As Boolean, ByVal PTotalesManual As Integer, ByVal PCmdCuotas As Cl_EjecutarSQL, ByVal PFormato As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Respuesta
		'Public Shared Function GuardarDet(ByVal PsoloTotaliza As Boolean, ByVal PCmdDet As Cl_EjecutarSQL, ByVal PProductoAnt As String, ByRef PDocumentoG As Object, ByRef PTransaccionG As Object, ByVal PCambioValor As Boolean, ByVal PAnoActual As Integer, ByVal PPeriodoActual As Integer, ByVal PFechaInicial As Date, ByVal PFechaFinal As Date, ByVal PIdAplicativo As Integer, ByRef BolExiste As Boolean, ByVal PMBytReversaCartera As Byte, ByVal PGIntActualizaConsecutivo As Byte, ByVal PCarteraPlazoMayor0 As Byte, ByVal PTotalesManual As Integer, ByVal PCmdCuotas As Cl_EjecutarSQL, ByVal PMBytManejaEnsamble As Byte, ByVal PIntAnoCartera As Double, ByVal PIntPeriodoCartera As Double) As String
		Dim GintControlCambio As Boolean = False
		Dim GuardarDetalle As Boolean = True
		Dim repuesta As List(Of String) = New List(Of String)()
		Dim CodigoRespuestaMensaje As CodigoRespuesta = CodigoRespuesta.ERROR_AGREGAR
		Dim RespuestaGrabardetalle As String
		'Validación del parametro Control Cambio
		If GintControlCambio = 1 Then
			'Numero de filas que tiene actualmente el documento
			Dim numFilas As Integer = Cl_FuncionesBD.GetDetalledocumentosRegistros(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, "", obj_variables_globales)
			'Numero de filas que se va a grabar.
			Dim FilasGrabar As Integer = PCmdDet.ds.Tables("TB1").Rows.Count()
			If numFilas = FilasGrabar Then
				GuardarDetalle = False
			End If
		End If

		Try

			If GuardarDetalle = True Then
				If PCmdDet.ds.HasChanges Then

					Dim FacturaE As DataTable = Cl_FuncionesBD.GetTabla("TblFacturaE", PTransaccionG.IntIdTransaccion, PDocumentoG.IntDocumento, obj_variables_globales)
					If FacturaE.Rows.Count <> 0 Then
						If Cl_FuncionesBD.ValidaModificarDocumento(PTransaccionG.IntIdTransaccion, PDocumentoG.IntDocumento, obj_variables_globales) Then

							RespuestaGrabardetalle = PCmdDet.ActualizarDatosVariasTablas()
							If RespuestaGrabardetalle = "OK" Then
								Return Grabar(True, PsoloTotaliza, PProductoAnt, PDocumentoG, PTransaccionG, PCambioValor, BolExiste, PTotalesManual, PCmdDet, PCmdCuotas, False, PFormato, 0, False, obj_variables_globales)
							ElseIf RespuestaGrabardetalle.Contains("UpdateCommand afectó a 0 de los 1 registros esperados") Then
								repuesta.Add("22")
							End If
						Else
							repuesta.Add("18")
						End If
					Else
						RespuestaGrabardetalle = PCmdDet.ActualizarDatosVariasTablas()

						If RespuestaGrabardetalle = "OK" Then
							Return Grabar(True, PsoloTotaliza, PProductoAnt, PDocumentoG, PTransaccionG, PCambioValor, BolExiste, PTotalesManual, PCmdDet, PCmdCuotas, False, PFormato, 0, False, obj_variables_globales)
						ElseIf RespuestaGrabardetalle.Contains("UpdateCommand afectó a 0 de los 1 registros esperados") Then
							repuesta.Add("22")
						End If

					End If
				End If
				repuesta.Add("1")
			End If
			If CodRespuesta.Count = 0 Then
				CodRespuesta.Add("1")
			End If

			Return ObtenerMensajeRespuesta(repuesta, CodigoRespuestaMensaje, Nothing, obj_variables_globales)

		Catch ex As Exception
			Return New Respuesta(CodigoRespuestaMensaje, ex)
		End Try
	End Function

	Public Shared Function GuardarCuotas(ByVal PCmdCuotas As Cl_EjecutarSQL) As Boolean
		Dim str As String
		Try
			If PCmdCuotas.ds.HasChanges Then
				str = PCmdCuotas.ActualizarDatosDataSet(PCmdCuotas.ds, "TB1")
				If str = "OK" Then
					Return True
				Else
					'Cl_FuncionesForms.MensajeCritico(str)
					Return False
				End If
			Else
				Return True
			End If
		Catch ex As Exception
			Return False
		End Try
	End Function

	Public Shared Sub CalculaIncentivos(PTransaccion As String, PDocumento As Long)
		'Realiza el proceso de incentivos tipo=4
		Dim StrSql As String
		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Dim dt As DataTable = New DataTable()
		Dim i As Integer = 0
		Dim PValor As Double
		Dim OperacionIncentivo As Integer = Cl_VariablesGlobales.OperacionIncentivo
		Dim PorcentajeFestivo As Double = Cl_VariablesGlobales.IncentivoPorcentajeFestivo
		Dim PorcentajeDia As Double = Cl_VariablesGlobales.IncentivoPorcentajeDia
		Dim PValorIncentivo As Double
		Dim PValorIncentivoFestivo As Double
		Dim PValorIncentivoDia As Double
		Dim PValorIncentivoDiaApertura As Double
		Dim PMes As Integer
		Dim PAno As Integer
		Dim PLocal As String
		Dim NovedadFestivo As Integer = 0
		Dim NovedadDias As Integer = 0
		Dim NovedadDiasApertura As Integer = 0
		Dim base As Double = 0
		Dim valor As Double = 0
		Dim intnumSemanas As Integer = 0
		Dim j As Integer = 0
		Dim IntSemana1 As Integer = 0
		Dim DatFechaISem1 As Date = New Date()

		If Cl_VariablesGlobales.PeriodoActual - 1 = 0 Then
			DatFechaISem1 = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual - 1, 12, "DatFechaInicial")
		Else
			DatFechaISem1 = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual - 1, "DatFechaInicial")
		End If
		Dim DatFechaFSem1 As Date = New Date()
		Dim IntSemana2 As Integer = 0
		Dim DatFechaISem2 As Date = New Date()
		Dim DatFechaFSem2 As Date = New Date()
		Dim IntSemana3 As Integer = 0
		Dim DatFechaISem3 As Date = New Date()
		Dim DatFechaFSem3 As Date = New Date()
		Dim IntSemana4 As Integer = 0
		Dim DatFechaISem4 As Date = New Date()
		Dim DatFechaFSem4 As Date = New Date()
		Dim IntSemana5 As Integer = 0
		Dim DatFechaISem5 As Date = New Date()
		Dim DatFechaFSem5 As Date = New Date()
		Dim IntSemana6 As Integer = 0
		Dim DatFechaISem6 As Date = New Date()
		Dim DatFechaFSem6 As Date = New Date()

		'valida el modo de operar el incentivo
		Dim TIpoManejo As Integer = Cl_VariablesGlobales.ModoIncentivo
		Dim PstProducto As String = Cl_VariablesGlobales.IncentivoProducto
		Dim PstrUnidad As String

		PstrUnidad = Cl_FuncionesBD.GetProductoCampoString(PstProducto, "strUnidad")


		StrSql = Cl_FuncionesBD.SqlDetalleDocumentosIncentivo(PTransaccion, PDocumento, Cl_VariablesGlobales.TipoIncentivo)
		Cmd = New Cl_EjecutarSQL(1)
		Lector = New DataTable
		Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
		If Lector.Rows.Count > 0 Then
			PLocal = Lector.Rows(0)("Local")
			PValor = Lector.Rows(0)("Valor")
			PMes = Cl_FuncionesFecha.Mes(Lector.Rows(0)("FechaDoc")) - 1

			If PMes = 0 Then
				PMes = 12
				PAno = Cl_FuncionesFecha.Ano4(Lector.Rows(0)("FechaDoc")) - 1
			Else
				PAno = Cl_FuncionesFecha.Ano4(Lector.Rows(0)("FechaDoc"))
			End If


			dt = Cl_FuncionesBD.GetLocalesApertura(PLocal, PMes, PAno)
			If dt.Rows.Count > 0 Then


				'valida si el incentivo es  dia
				If TIpoManejo = 0 Then

					For i = 0 To dt.Rows.Count - 1

						If dt.Rows(i)("NoAbrio") = True Then
							NovedadFestivo += 1
						End If
						If dt.Rows(i)("NoCApertura") = True Then
							NovedadDiasApertura += 1
						End If
						If dt.Rows(i)("NoCCierre") = True Then
							NovedadDias += 1
						End If

					Next
					'valida el número de registro por novedad
					If NovedadFestivo > 0 Then
						Dim DiasFestivos As Integer = Cl_FuncionesBD.GetCalendarioAdmCampoInteger(PAno, PMes, "IntFestivos")
						If DiasFestivos = 0 Then
							Cl_FuncionesForms.MensajeCriticoOk("No se tiene parametrizado los días festivos")
							Exit Sub
						End If
						base = Math.Round(PValor * PorcentajeFestivo)
						valor = Math.Round((base / DiasFestivos) * NovedadFestivo)
						PValorIncentivoFestivo = valor
					End If

					If NovedadDias > 0 Then
						Dim diames As Integer = Cl_FuncionesFecha.DiasRealesMes(PAno, PMes)
						base = Math.Round(PValor * PorcentajeDia)
						valor = Math.Round((base / diames) * NovedadDias)
						PValorIncentivoDia = valor
					End If

					If NovedadDiasApertura > 0 Then
						Dim diames As Integer = Cl_FuncionesFecha.DiasRealesMes(PAno, PMes)
						base = Math.Round(PValor * PorcentajeDia)
						valor = Math.Round((base / diames) * NovedadDiasApertura)
						PValorIncentivoDiaApertura = valor
					End If

					PValorIncentivo = PValor - PValorIncentivoFestivo - PValorIncentivoDia - PValorIncentivoDiaApertura


				Else
					'si el incentivo se maneja semanal
					'se captura la cantidad de semanas del mes
					If Cl_VariablesGlobales.PeriodoActual - 1 = 0 Then
						intnumSemanas = Cl_FuncionesFecha.GetSemanasEnMes(Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual - 1, 12, "DatFechaInicial"))
					Else
						intnumSemanas = Cl_FuncionesFecha.GetSemanasEnMes(Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual - 1, "DatFechaInicial"))
					End If

					'se capturan las fechas iniciales y finales de cada semana 
					DatFechaFSem1 = Cl_FuncionesFecha.GetUltimoDiaSemana(DatFechaISem1)
					DatFechaISem2 = DatFechaFSem1.AddDays(1)
					DatFechaFSem2 = DatFechaISem2.AddDays(6)
					DatFechaISem3 = DatFechaFSem2.AddDays(1)
					DatFechaFSem3 = DatFechaISem3.AddDays(6)
					DatFechaISem4 = DatFechaFSem3.AddDays(1)
					'se valida si el mes tiene 4 semanas para asignar la fecha final
					If intnumSemanas = 4 Then
						If Cl_VariablesGlobales.PeriodoActual - 1 = 0 Then
							DatFechaFSem4 = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual - 1, 12, "DatFechaFinal")
						Else
							DatFechaFSem4 = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual - 1, "DatFechaFinal")
						End If
					Else
						DatFechaFSem4 = DatFechaISem4.AddDays(6)
					End If
					'se valida si el mes tiene 5 semanas para asignar la fecha final
					If intnumSemanas >= 5 Then
						DatFechaISem5 = DatFechaFSem4.AddDays(1)
						If intnumSemanas = 5 Then
							If Cl_VariablesGlobales.PeriodoActual - 1 = 0 Then
								DatFechaFSem5 = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual - 1, 12, "DatFechaFinal")
							Else
								DatFechaFSem5 = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual - 1, "DatFechaFinal")
							End If
						Else
							DatFechaFSem5 = Cl_FuncionesFecha.GetUltimoDiaSemana(DatFechaISem5)
						End If
					End If
					'se valida si el mes tiene 6 semanas para asignar la fecha final
					If intnumSemanas = 6 Then
						DatFechaISem6 = DatFechaFSem5.AddDays(1)
						If Cl_VariablesGlobales.PeriodoActual - 1 = 0 Then
							DatFechaFSem6 = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual - 1, 12, "DatFechaFinal")
						Else
							DatFechaFSem6 = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual - 1, "DatFechaFinal")
						End If
					End If

					If dt.Rows.Count > 0 Then
						For i = 0 To dt.Rows.Count - 1
							'Se genera el ciclo para validar si las fechas de las novedades esten en cada una de las semanas 
							If dt.Rows(i)("Fecha") >= DatFechaISem1 And dt.Rows(i)("Fecha") <= DatFechaFSem1 Then
								IntSemana1 += 1
							ElseIf dt.Rows(i)("Fecha") >= DatFechaISem2 And dt.Rows(i)("Fecha") <= DatFechaFSem2 Then
								IntSemana2 += 1
							ElseIf dt.Rows(i)("Fecha") >= DatFechaISem3 And dt.Rows(i)("Fecha") <= DatFechaFSem3 Then
								IntSemana3 += 1
							ElseIf dt.Rows(i)("Fecha") >= DatFechaISem4 And dt.Rows(i)("Fecha") <= DatFechaFSem4 Then
								IntSemana4 += 1
							ElseIf dt.Rows(i)("Fecha") >= DatFechaISem5 And dt.Rows(i)("Fecha") <= DatFechaFSem5 Then
								IntSemana5 += 1
							ElseIf dt.Rows(i)("Fecha") >= DatFechaISem6 And dt.Rows(i)("Fecha") <= DatFechaFSem6 Then
								IntSemana6 += 1
							End If
						Next
					End If
					'se asigna el valor de los dias contenidos en cada semana si hay alguna novedad
					If IntSemana1 > 0 Then
						IntSemana1 = Cl_FuncionesFecha.DiasEntreFechasMes(DatFechaISem1, DatFechaFSem1, 1)
					End If
					If IntSemana2 > 0 Then
						IntSemana2 = Cl_FuncionesFecha.DiasEntreFechasMes(DatFechaISem2, DatFechaFSem2, 1)
					End If
					If IntSemana3 > 0 Then
						IntSemana3 = Cl_FuncionesFecha.DiasEntreFechasMes(DatFechaISem3, DatFechaFSem3, 1)
					End If
					If IntSemana4 > 0 Then
						IntSemana4 = Cl_FuncionesFecha.DiasEntreFechasMes(DatFechaISem4, DatFechaFSem4, 1)
					End If
					If IntSemana5 > 0 Then
						IntSemana5 = Cl_FuncionesFecha.DiasEntreFechasMes(DatFechaISem5, DatFechaFSem5, 1)
					End If
					If IntSemana6 > 0 Then
						IntSemana6 = Cl_FuncionesFecha.DiasEntreFechasMes(DatFechaISem6, DatFechaFSem6, 1)
					End If
					'se suma el total de dias de novedad
					NovedadDias = IntSemana1 + IntSemana2 + IntSemana3 + IntSemana4 + IntSemana5 + IntSemana6
					'se calcula el valor del incentivo correspondiente a  la novedad
					If NovedadDias > 0 Then
						Dim diames As Integer = Cl_FuncionesFecha.DiasRealesMes(PAno, PMes)
						base = Math.Round(PValor * PorcentajeDia)
						valor = Math.Round((base / diames) * NovedadDias)
						PValorIncentivoDia = valor
					End If
					'se calcula el valor del incentivo
					PValorIncentivo = PValor - PValorIncentivoDia

				End If

				'689468 - Si no esta activo se calcula como siempre se hace
				If OperacionIncentivo = 0 Then
					PValorIncentivo = PValorIncentivo * -1
				End If

				'se inserta la novedad en el detalle del documento.
				Call Cl_FuncionesDoc.CreaDetalleDocumentos(PTransaccion, PDocumento, PstProducto, PstrUnidad, "0", "0", "0", 0, Lector.Rows(0)("Tercero"), 1, 1, PValorIncentivo, PLocal, "0", "0", "0", 1, Date.Now, Date.Now, "0", 0, 0, 0, Lector.Rows(0)("Vinculado"), "0", Lector.Rows(0)("Sucursal"), Lector.Rows(0)("CCosto"), Lector.Rows(0)("SubCCosto"), 0, 0, "", True, 1, "")

			Else
				'689468 - Si no esta activo se calcula como siempre se hace
				If OperacionIncentivo = 0 Then
					PValor = PValor * -1
				End If

				Call Cl_FuncionesDoc.CreaDetalleDocumentos(PTransaccion, PDocumento, PstProducto, PstrUnidad, "0", "0", "0", 0, Lector.Rows(0)("Tercero"), 1, 1, PValor, PLocal, "0", "0", "0", 1, Date.Now, Date.Now, "0", 0, 0, 0, Lector.Rows(0)("Vinculado"), "0", Lector.Rows(0)("Sucursal"), Lector.Rows(0)("CCosto"), Lector.Rows(0)("SubCCosto"), 0, 0, "", True, 1, "")
			End If

			'Actualiza el valor de los incentivos perdidos
			StrSql = "Update TblLocales" & vbCrLf
			StrSql += "Set Incentivo1=" & PValorIncentivoFestivo & vbCrLf
			StrSql += ",Incentivo2=" & PValorIncentivoDiaApertura & vbCrLf
			StrSql += ",Incentivo3=" & PValorIncentivoDia & vbCrLf
			StrSql += "Where StrIdLocal='" & PLocal & "'" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(StrSql, 1)
		End If

	End Sub

	''' <summary>
	''' crea el documento a credito cuando tiene forma de pago credito
	''' </summary>
	''' <param name="Ptransaccion">transaccion actual</param>
	''' <param name="Pdocumento">documento actual</param>
	''' <remarks></remarks>
	Public Shared Sub CreaCredito(ByVal Ptransaccion As String, ByVal Pdocumento As Long, ByVal PIntAnoCartera As Double, ByVal PIntPeriodoCartera As Double)
		Dim Strsql As String
		Dim IntValor As Double

		Dim TransaccionW As String = Cl_FuncionesBD.GetTransaccionCampoString(Ptransaccion, "IntTransaccionGenDocumento")
		Strsql = "delete  from TblDocumentos" & vbCrLf
		Strsql += "Where Inttransaccion = '" & TransaccionW & "'" & vbCrLf
		Strsql += "and Intdocumento = " & Pdocumento & vbCrLf
		Strsql += "and Intempresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		If Cl_Funciones.EjecutaInstruccion(Strsql, 1) <> "OK" Then
			Exit Sub
		End If

		Try
			Strsql = "Select Sum(IntValor) as Valor" & vbCrLf
			Strsql += "From TblDocumentosPago" & vbCrLf
			Strsql += "Inner join TblFormasdePago on TblDocumentosPago.IntForPago = TblFormasdePago.IntIdFormaPago" & vbCrLf
			Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And IntTransaccion = '" & Ptransaccion & "'" & vbCrLf
			Strsql += "And IntDocumento = " & Pdocumento & vbCrLf
			Strsql += "And TblFormasdePago.IntFpGrupo = 5" & vbCrLf
			Dim Cmd As New Cl_EjecutarSQL(1)
			Dim Lector As New DataTable
			Dim J As Integer
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)
			J = 0
			For J = 0 To Lector.Rows.Count - 1
				Try
					IntValor = CDbl(Lector.Rows(J)("Valor"))
				Catch ex As Exception
					IntValor = 0
				End Try

				'Cl_FuncionesBD.CreaDocumentoAuxiliar()
				If IntValor <> 0 Then
					Cl_FuncionesDoc.GeneraDocumentoAuxiliar(Ptransaccion, Pdocumento, True, IntValor, PIntAnoCartera, PIntPeriodoCartera, True)
				End If


			Next J


		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub


	''' <summary>
	''' Construye el mensaje de respuesta 
	''' </summary>
	''' <param name="PCodigo">Código de la función</param>
	''' <param name="PCodigoRespuesta">Código de la respuesta</param>
	''' <param name="PExcepcion">Excepción si fué generada</param>
	''' <returns>Mensaje de respuesta</returns>
	Public Shared Function ObtenerMensajeRespuesta(ByVal PCodigo As List(Of String), Optional ByVal PCodigoRespuesta As CodigoRespuesta = CodigoRespuesta.NINGUNO, Optional ByVal PExcepcion As Exception = Nothing, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Respuesta
		Dim respuesta As Respuesta = New Respuesta(PCodigoRespuesta, PExcepcion)
		Dim i As Integer = 0
		Dim mensaje As String = ""
		Dim CodigoError As List(Of String) = New List(Of String)

		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		If Not IsNothing(obj_variables_globales) Then
			AgnoActual = obj_variables_globales.EmpresaActual
			PeriodoActual = obj_variables_globales.PeriodoActual
		End If

		For Each item As String In PCodigo

			Select Case item

				Case "1"
					respuesta.Mensaje = DocumentoMensajes.DocumentoAlmacenado
					respuesta.Codigo = CodigoRespuesta.OK
					CodigoError.Add("1")

				Case "2"
					respuesta.Mensaje = DocumentoMensajes.FechaNoPeriodo
					CodigoError.Add("2")

				Case "3"
					respuesta.Mensaje = DocumentoMensajes.FechaAnteriorSuperior
					CodigoError.Add("3")

				Case "4"
					respuesta.Mensaje = DocumentoMensajes.FechaActualDiferente
					CodigoError.Add("4")

				Case "5"
					respuesta.Mensaje = String.Format(DocumentoMensajes.PeriodoGuardado, AgnoActual, PeriodoActual)
					CodigoError.Add("5")

				Case "6"
					respuesta.Mensaje = DocumentoMensajes.TransaccionInactiva
					CodigoError.Add("6")

				Case "7"
					respuesta.Mensaje = DocumentoMensajes.DocRefExisteTercero
					CodigoError.Add("7")

				Case "8"
					respuesta.Mensaje = DocumentoMensajes.ListaChequeoRequerida
					CodigoError.Add("8")

				Case "9"
					respuesta.Mensaje = DocumentoMensajes.ImagenRequerida
					CodigoError.Add("9")

				Case "10"
					respuesta.Mensaje = DocumentoMensajes.CupoCreditoExcede
					CodigoError.Add("10")

				Case "11"
					respuesta.Mensaje = DocumentoMensajes.PresupuestoExcede
					CodigoError.Add("11")

				Case "12"
					respuesta.Mensaje = DocumentoMensajes.DocRefCrear
					CodigoError.Add("12")

				Case "13"
					respuesta.Mensaje = DocumentoMensajes.ContabilizaError
					CodigoError.Add("13")

				Case "14"
					respuesta.Mensaje = DocumentoMensajes.ListaChequeoImagenRequeridos
					CodigoError.Add("14")

				Case "15"
					respuesta.Mensaje = DocumentoMensajes.DetallesAlmacenados
					respuesta.Codigo = CodigoRespuesta.OK
					CodigoError.Add("15")

				Case "16"
					respuesta.Mensaje = DocumentoMensajes.CuotasGenerarError
					CodigoError.Add("16")

				Case "17"
					respuesta.Mensaje = DocumentoMensajes.CuotasGrabarError
					CodigoError.Add("17")

				Case "18"
					respuesta.Mensaje = DocumentoMensajes.CambiosDocumentoOriginal
					CodigoError.Add("18")
				Case "19"
					respuesta.Mensaje = DocumentoMensajes.DocumentoNoTieneCartera
					CodigoError.Add("19")
				Case "20"
					respuesta.Mensaje = DocumentoMensajes.DocumentoSuperaValor1
					CodigoError.Add("20")
				Case "21"
					respuesta.Mensaje = DocumentoMensajes.ControlPediodoCero
					CodigoError.Add("21")
				Case "22"
					respuesta.Mensaje = DocumentoMensajes.RegrabarDocumento
					CodigoError.Add("22")

			End Select

			respuesta.IdRespuesta = CodigoError


		Next



		Return respuesta

	End Function

	Private Shared Function resultado() As CodigoRespuesta
		Throw New NotImplementedException
	End Function


	Public Shared Sub GuardarBanco(ByVal cmdBanco As Cl_EjecutarSQL)
		cmdBanco.GrabarGrid()
	End Sub

	Public Shared Sub GuardarDetallePago(ByVal CmdDetallePago As Cl_EjecutarSQL)
		CmdDetallePago.GrabarGrid()
	End Sub
	''' <summary>
	''' Establecer formato de impreción
	''' </summary>
	''' <remarks></remarks>
	Public Shared Sub EstablecerFormatoImpresion(ByVal NumRep As Byte, ByVal PIntFormato As Integer, ByVal FormatoDestinoRuta As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)


		Dim Pformato1 As Byte()
		Dim Pformato2 As Byte()
		Dim Pformato3 As Byte()
		Try


			Reporte(NumRep) = New InformeDocumentosHgi
			SubReporteDetalleDoc(NumRep) = New SubInformeDetalleDoc
			SubReporteAnexo(NumRep) = New SubInformeCartera


			Try


				If FormatoDestinoRuta Then
					'Destino
					Destino(NumRep) = Cl_FuncionesBD.GetFormatoCampoInteger(PIntFormato, "IntDestino", obj_variables_globales)

				End If

				'Nro de registros
				Try
					NroRegDocumentos(0) = Cl_FuncionesBD.GetFormatoCampoInteger(PIntFormato, "IntNroRegistros", obj_variables_globales)
				Catch ex As Exception
					NroRegDocumentos(0) = 0
				End Try


				'Separa Doc
				SeparaDoc(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(PIntFormato, "BitSeparaDoc", obj_variables_globales)

				Cl_VariablesGlobales.TipoAnexo(NumRep) = Cl_FuncionesBD.GetFormatoCampoInteger(PIntFormato, "IntTipoCartera", obj_variables_globales)

				ImprimeAnexo(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(PIntFormato, "BitImprimeCartera", obj_variables_globales)
				AnexoSoloTr(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(PIntFormato, "IntAnexoSoloTr", obj_variables_globales)
				ActualizaVal(NumRep) = Cl_FuncionesBD.GetFormatoCampoInteger(PIntFormato, "IntActualizaValores", obj_variables_globales)
				Agrupa(NumRep) = Cl_FuncionesBD.GetFormatoCampoInteger(PIntFormato, "IntAgrupa", obj_variables_globales)
				AgrupaDetalle(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(PIntFormato, "IntAgrupaDetalle", obj_variables_globales)

				'Informe Ppal
				Pformato1 = Cl_FuncionesBD.GetFormatoCampoArrByte(PIntFormato, "ByteFormato", obj_variables_globales)
				'Subreporte Detalle
				Pformato2 = Cl_FuncionesBD.GetFormatoCampoArrByte(PIntFormato, "ByteFormato2", obj_variables_globales)


				'Tipode formato
				IntTipoFormato(NumRep) = 1

				'Si se arma el datalle en el grupo
				GrupoDetalle(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(PIntFormato, "BitDetalleGrupo", obj_variables_globales)


				'Crar memory strem a partir de array de bytes
				Dim Pstrem1 As New MemoryStream(Pformato1)
				Dim Pstrem2 As New MemoryStream(Pformato2)
				Reporte(NumRep).LoadLayout(Pstrem1)
				SubReporteDetalleDoc(NumRep).LoadLayout(Pstrem2)

				If ImprimeAnexo(NumRep) Then
					'Subreporte Cartera
					Pformato3 = Cl_FuncionesBD.GetFormatoCampoArrByte(PIntFormato, "ByteFormato1", obj_variables_globales)
					Dim Pstrem3 As New MemoryStream(Pformato3)
					SubReporteAnexo(NumRep).LoadLayout(Pstrem3)
				End If

				Try
					FormatoCargado(NumRep) = True
					trd(NumRep).Abort()
				Catch ex As Exception

				End Try


			Catch ex As ArgumentNullException
				FormatoCargado(NumRep) = True
			Catch ex As ThreadAbortException
				FormatoCargado(NumRep) = True
				'MsgBox("termine de cargar el formato")
			Catch ex As Exception
				'trd.Abort()
				'Cl_Funciones.PararBarraProgreso()
				Throw ex
			End Try
		Catch ex As Exception
			Throw ex
		End Try
	End Sub
	''' <summary>
	''' Genera el PDF para los documentos y Retorna rutado donde los creo
	''' </summary>
	''' <param name="PDocumentoG">Documento</param>
	''' <param name="PTransaccionG">Transacción</param>
	''' <returns>Ruta de creación del PDF</returns>
	''' <remarks></remarks>
	Public Shared Function GeneraDocumentosPdf(ByVal PDocumentoG As TblDocumentos, ByVal PTransaccionG As TblTransacciones) As String
		Dim RutaExp As String = ""
		Dim Informe As New Cl_Informes(Nothing)
		Dim IntFormato As Long = PTransaccionG.IntFormatoFactura
		EstablecerFormatoImpresion(0, IntFormato, True)

		Informe.ImprimeDocumentoSubReporte1(Cl_FuncionesDoc.GetSqlDoc(PDocumentoG, PTransaccionG, IntFormato), Cl_FuncionesDoc.GetSqlDetalleDoc(PDocumentoG, PTransaccionG, "", Agrupa(0), IntFormato, AgrupaDetalle(0)), Cl_FuncionesDoc.GetSqlAnexoDoc(0, IntFormato, PDocumentoG, PTransaccionG), Reporte(0), SubReporteDetalleDoc(0), SubReporteAnexo(0), ImprimeAnexo(0), 2, PDocumentoG.IntDocumento, IntFormato, New ArrayList(), PTransaccionG.IntIdTransaccion)

		RutaExp = (Dms.ObtenerCarpeta(Cl_VariablesGlobales.RutaDocumentos, Cl_VariablesGlobales.IdNitEmpresa, Cl_VariablesGlobales.Compania, Cl_VariablesGlobales.EmpresaActual, Dms.DmsTipo.Documento, True) & "\" & PTransaccionG.IntIdTransaccion & "-" & PDocumentoG.IntDocumento & ".pdf")

		Return RutaExp
	End Function
	''' <summary>
	''' Genera el PDF para los Pagos y Retorna rutado donde los creo
	''' </summary>
	''' <param name="PDocPagos">Pago</param>
	''' <param name="PTransaccionG">Transacción</param>
	''' <returns>Ruta de creación del PDF</returns>
	''' <remarks></remarks>
	Public Shared Function GeneraPagosPdf(ByVal PDocPagos As TblDocPagos, ByVal PTransaccionG As TblTransacciones) As String
		Dim RutaExp As String = ""
		Dim Informe As New Cl_Informes(Nothing)
		Dim IntFormato As Integer = PTransaccionG.IntFormatoFactura
		EstablecerFormatoImpresion(0, IntFormato, True)

		Informe.ImprimeDocumentoPagoSubReporte(GetSqlImprimePago(PDocPagos, IntFormato), GetSqlAnexo(NumF, IntFormato, PDocPagos.IntTipoRecibo, PDocPagos.IntRecibo), Reporte(NumF), SubReporteAnexo(NumF), ImprimeAnexo(NumF), 2, PDocPagos.IntRecibo, PDocPagos.IntTipoRecibo, True, Nothing, IntFormato)

		RutaExp = (Dms.ObtenerCarpeta(Cl_VariablesGlobales.RutaDocumentos, Cl_VariablesGlobales.IdNitEmpresa, Cl_VariablesGlobales.Compania, Cl_VariablesGlobales.EmpresaActual, Dms.DmsTipo.Documento, True) & "\" & PTransaccionG.IntIdTransaccion & "-" & PDocPagos.IntRecibo & ".pdf")

		Return RutaExp
	End Function
	''' <summary>
	''' inserta los datos iniciales para el envio de la facturacion electronica
	''' </summary>
	''' <param name="PDocumentoG"></param>
	''' <remarks></remarks>
	Public Shared Sub CreaDatosFacturaElectronica(ByVal PDocumentoG As TblDocumentos, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String

		Try
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual

			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
			End If

			'ingresa 
			Strsql = "INSERT INTO TblFacturaE (IntEmpresa, IntTransaccion, IntDocumento, IdSeguridad, IntProceso) " & vbCrLf
			Strsql += "SELECT " & EmpresaActual & vbCrLf
			Strsql += ",'" & PDocumentoG.IntTransaccion & "'" & vbCrLf
			Strsql += "," & PDocumentoG.IntDocumento & vbCrLf
			Strsql += ", IdSeguridad " & vbCrLf
			Strsql += ", 0 " & vbCrLf
			Strsql += " fROM TblDocumentos" & vbCrLf
			Strsql += "Where IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And IntTransaccion = '" & PDocumentoG.IntTransaccion & "'" & vbCrLf
			Strsql += "And IntDocumento = " & PDocumentoG.IntDocumento & vbCrLf

			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Catch ex As Exception

		End Try
	End Sub
	''' <summary>
	''' Envía un correo electrónico
	''' </summary>
	''' <param name="PCamposMail">Campos mail</param>
	''' <param name="PHtml">True o False</param>
	''' <param name="PMensaje">Mensaje</param>
	''' <param name="Pcuenta">Direccion de correo desde la cual se envian los mensajes del sistema</param>
	''' <param name="PDeDir">Cuenta con la cual se envia el correo</param>
	''' <param name="PDeNombre">Nombre del Buzon de correo que envia el mensaje</param>
	''' <param name="PPwd">Clave  de la cuenta de correo</param>
	''' <param name="PSSl">si tiene activado Secure Socket Layer </param>
	''' <param name="PHostEnvio">Nombre o Ip del servidor de correo</param>
	''' <param name="PPuerto"></param>
	''' <param name="PCC">Cuenta de correo alterna para recibir mensajes enviados</param>
	''' <remarks>
	'''    Cl_FuncionesBD
	'''    Cl_FuncionesForms
	'''    GrabaEnvio
	''' </remarks>
	Public Shared Sub enviarmail(ByVal PCamposMail As Cl_VariablesGlobales.CamposMail, ByVal PHtml As Boolean, ByVal PMensaje As Boolean, ByVal Pcuenta As String, ByVal PDeDir As String, ByVal PDeNombre As String, ByRef PPwd As String, ByVal PSSl As Byte, ByVal PHostEnvio As String, ByVal PPuerto As Integer, ByVal PCC As String, ByVal PMuestraMensaje As Boolean)
		mail.enviar(PCamposMail, PHtml, PMensaje, Pcuenta, PDeDir, PDeNombre, PPwd, PSSl, PHostEnvio, PPuerto, PCC, PMuestraMensaje)

	End Sub
	''' <summary>
	''' Envia el documento por email exportando el pdf
	''' </summary>
	''' <param name="PDocumentoG">tabla de documento</param>
	''' <param name="PTransaccionG">tabla con la informacion de la transaccio</param>
	''' <param name="PstrCorreoDestino">se envia el correo en caso que se desee llegue a otro correo diferente al del tercero</param>
	Public Shared Sub EnviarMailDocumento(ByVal PDocumentoG As TblDocumentos, ByVal PTransaccionG As TblTransacciones, ByVal PstrCorreoDestino As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Try
			Dim Informe As New Cl_Informes(Nothing)
			Dim IntFormato As Long = PTransaccionG.IntFormatoFactura
			EstablecerFormatoImpresion(0, IntFormato, True, obj_variables_globales)
			Informe.ImprimeDocumentoParaEnvio(IntFormato, Cl_FuncionesDoc.GetSqlDoc(PDocumentoG, PTransaccionG, IntFormato, False, obj_variables_globales), Cl_FuncionesDoc.GetSqlDetalleDoc(PDocumentoG, PTransaccionG, "", Agrupa(NumF), IntFormato, AgrupaDetalle(NumF), obj_variables_globales), Cl_FuncionesDoc.GetSqlAnexoDoc(NumF, IntFormato, PDocumentoG, PTransaccionG, 0, obj_variables_globales), Reporte(NumF), SubReporteDetalleDoc(NumF), SubReporteAnexo(NumF), 1, 4, PDocumentoG.StrTercero, PTransaccionG.IntIdTransaccion, PDocumentoG.IntDocumento, PstrCorreoDestino, obj_variables_globales)
		Catch ex As Exception
			Throw ex
		End Try

	End Sub

	Public Shared Sub TrdGeneraInventario(ByVal PintAno As Integer, ByVal PintPeriodo As Integer, ByVal PstrProducto As String, ByVal PstrTransaccion As String, ByVal PintDocumento As Long, ByVal POrigen As Byte, ByVal PdatFecha As Date, Optional ByVal obj_variables_globales As ObjVariablesGlobales = Nothing)

		Cl_Versiones.EstablecerConfiguracionRegional()
		If trdCargamov.ThreadState = Threading.ThreadState.Unstarted Or trdCargamov.ThreadState = Threading.ThreadState.Aborted Or trdCargamov.ThreadState = Threading.ThreadState.Stopped Then
			trdCargamov = New Thread(DirectCast(Sub() ProcesoInv.GeneraInventario(PintAno, PintPeriodo, PstrProducto, POrigen, 0, 0, 0, PdatFecha, PstrTransaccion, PintDocumento, 0, False, obj_variables_globales), ThreadStart))
			trdCargamov.IsBackground = True
			trdCargamov.Start()
		End If


	End Sub


#Region "Validar Puntos Colombia"

	Public Shared Sub ValidaterceroPuntosColombia(ByRef TerceroPuntosColombia As String, ByRef TerceroTienePuntosColombia As Boolean, ByRef PinRedimirPuntosColombia As Integer, ByRef TransaccionManejaPuntosColombia As Integer, ByRef TipoDocumentoPuntosColombia As String, DocumentoConsecutivoActual As Integer, TransaccionActual As String, ByRef PuntosColombiaDisponible As Integer, ByRef PlataDisponiblePuntosColombia As Double, ByRef OperacionesPC As OperacionesPC, ByRef TokenPuntosColombia As String, ByRef ValorPuntosColombia As Integer, Optional Notifica As Boolean = True)

		Try
			Dim controlador As New Ctrl_PuntosColombia
			'Si el tercero en puntos colombia ya fue consultado, entonces no se consulta nuevamente
			If TerceroPuntosColombia = controlador.ObtenerTerceroPC(Cl_VariablesGlobales.TerceroActual) And Cl_VariablesGlobales.TerceroActual <> "0" Then
				TerceroTienePuntosColombia = TerceroTienePuntosColombia
				Exit Sub
			End If

			TerceroTienePuntosColombia = False
			'Puntos Colombia
			PinRedimirPuntosColombia = 0
			TerceroPuntosColombia = 0
			'Si el campo tercero esta vacio, entonces fin del proceso 
			If Cl_VariablesGlobales.TerceroActual = String.Empty Then Exit Sub
			'Si es diferente de cero(0) y el campo nombre del tercero tiene datos, entonces existe un tercero 
			'en nuestra base de datos.
			If Cl_VariablesGlobales.TerceroActual <> "0" And TerceroPuntosColombia <> "" Then
				'Aqui valido si la empresa maneja puntos colombia(Tipo Puntos 2 es Puntos Colombia)
				If Cl_VariablesGlobales.TipoPuntos = 2 Then

					TransaccionManejaPuntosColombia = Cl_FuncionesBD.GetTransaccionCampoByte(TransaccionActual, "intManejaPuntos")

					'Aqui valido si la transacción tiene maneja puntos
					If TransaccionManejaPuntosColombia = ManejaPuntos.Suma.GetHashCode() Or TransaccionManejaPuntosColombia = ManejaPuntos.Resta.GetHashCode() Then
						Dim partnerCode As String
						Dim DtPC As DataTable = New DataTable()
						'Obtener Configuracion de Puntos Colombia
						DtPC = Cl_FuncionesBD.ObtenerConfigPC(TransaccionActual)

						If String.IsNullOrEmpty(DtPC.Rows(0)("UrlPuntosColombia").ToString()) Or String.IsNullOrEmpty(DtPC.Rows(0)("ClientID").ToString()) Or String.IsNullOrEmpty(DtPC.Rows(0)("ClientSecret").ToString()) Or String.IsNullOrEmpty(DtPC.Rows(0)("RutaCertificado").ToString()) Or String.IsNullOrEmpty(DtPC.Rows(0)("ClaveCertificado").ToString()) Then
							Cl_FuncionesForms.MensajeAdvertencia(String.Format("Existen campos vacios en la configuración de Puntos Colombia: De no manejar puntos colombia, quite esta opción en parametros de la empresa y de la transacción.", vbCrLf))
							Exit Sub
						End If

						partnerCode = DtPC.Rows(0)("partnerCode").ToString() '
						'Aqui busco el tipo de documento y se lo asigno a la variable que voy a utilizar para ello
						TipoDocumentoPuntosColombia = Cl_FuncionesBD.GetCampoTablaString("TblTerceros", "StrTipoId", String.Format("where StrIdTercero = '{0}'", Cl_VariablesGlobales.TerceroActual))
						'Aqui se debe buscar el equivalente del tipo de documento de HGI con PC, se debe crear un enumerable
						Dim TipoDoc As String = Cl_FuncionesBD.GetCampoTablaString("TblTerceros", "StrTipoId", String.Format("where StrIdTercero = '{0}'", Cl_VariablesGlobales.TerceroActual))
						Try
							TipoDocumentoPuntosColombia = Enumeracion.GetValueFromDescription(Of TipoDocumento)(TipoDoc)
						Catch ex As Exception
							If Notifica Then
								Cl_FuncionesForms.MensajeAdvierte(String.Format("Tipo de documento no es valido para Puntos Colombia"))
							End If
							Exit Sub
						End Try

						'Asigno el codigo del documento a una variable ya que por cada peticion debo enviar el codigo actual del documento.
						DocumentoConsecutivoActual = DocumentoConsecutivoActual
						'Asigno el codigo de la transaccion a una variable ya que por cada peticion debo enviar el codigo actual de la transaccion.
						'TransaccionActual = TransaccionActual
						Dim Balance As New AccountBalanceOut()


						TerceroPuntosColombia = controlador.ObtenerTerceroPC(Cl_VariablesGlobales.TerceroActual)
						'Aqui busco el balance de puntos colombia                        
						Dim BalanceErrorOut As New PCError
						If controlador.ObtenerBalance(TerceroPuntosColombia, TipoDocumentoPuntosColombia, partnerCode, DtPC.Rows(0)("UrlPuntosColombia").ToString(), DtPC.Rows(0)("ClientID").ToString(), DtPC.Rows(0)("ClientSecret").ToString(), DtPC.Rows(0)("RutaCertificado").ToString(), DtPC.Rows(0)("ClaveCertificado").ToString(), TokenPuntosColombia, Balance, BalanceErrorOut) Then

							'Guardar Traza Puntos Colombia
							Cl_Funciones.GuardarTransaccionPC(String.Format("tercero:{0},TipoDocumento:{1},partnerCode:{2}", TerceroPuntosColombia, TipoDocumentoPuntosColombia, partnerCode), Balance, Guid.NewGuid(), Cl_VariablesGlobales.EmpresaActual, TransaccionActual, DocumentoConsecutivoActual, Fecha.GetFecha, String.Format("{0}_{1}_{2}", DocumentoConsecutivoActual, TerceroPuntosColombia, Fecha.GetFecha.ToString("yyyyMMddhhmmss")), "Canal", Cl_VariablesGlobales.NroEstacion, Cl_VariablesGlobales.Usuario.Usuario, TipoTransaccion.Balance.GetHashCode(), 0, DtPC.Rows(0)("UrlPuntosColombia").ToString(), 1, "IpLocal", Cl_VariablesGlobales.NroEstacion)
							PuntosColombiaDisponible = Balance.mainBalance.pointsAmount
							PlataDisponiblePuntosColombia = Balance.mainBalance.pointsValueInMoney
							TerceroTienePuntosColombia = True
							Dim Estado As String = Balance.statuses.accStatus

							OperacionesPC = controlador.ValidarOperacionesPC(Balance.statuses.accStatus, Balance.statuses.cusStatus)


							ValorPuntosColombia = Balance.mainBalance.pointsMoneyRatio
							If Notifica Then
								'Si tiene exito la consula, entonces muestro los datos como información
								Cl_FuncionesForms.MensajeInforma(String.Format("Documento: {0}{1}Tipo de Documento: {2}{3}Nombre: {4}{5}{6}", Cl_VariablesGlobales.TerceroActual, vbCrLf, controlador.GetDescripcionTD(TipoDocumentoPuntosColombia), vbCrLf, TerceroPuntosColombia, vbCrLf, controlador.GetStatusPC(Estado)))
							Else
								Dim DtTransaccionPC As DataTable
								DtTransaccionPC = Cl_FuncionesBD.ObtenerTransaccionPC(TransaccionActual, CInt(DocumentoConsecutivoActual), TipoTransaccion.Redencion.GetHashCode(), 0)
								If DtTransaccionPC.Rows.Count > 0 Then
									If DtTransaccionPC.Rows(0)("IntExitoso").ToString() = False Then
										If Cl_FuncionesBD.GetDocumentoCampoInteger(TransaccionActual, CInt(DocumentoConsecutivoActual), "Impresiones") < 1 Then
											Cl_FuncionesForms.MensajeAdvertencia("Documento no tuvo respuesta exitosa de puntos Colombia.")
										End If
									End If
								End If
							End If
						Else
							'Guardar Traza Puntos Colombia
							Cl_Funciones.GuardarTransaccionPC(Balance, BalanceErrorOut, Guid.NewGuid(), Cl_VariablesGlobales.EmpresaActual, TransaccionActual, DocumentoConsecutivoActual, Fecha.GetFecha, String.Format("{0}_{1}_{2}", DocumentoConsecutivoActual, TerceroPuntosColombia, Fecha.GetFecha.ToString("yyyyMMddhhmmss")), "Canal", Cl_VariablesGlobales.NroEstacion, Cl_VariablesGlobales.Usuario.Usuario, TipoTransaccion.Balance.GetHashCode(), 0, DtPC.Rows(0)("UrlPuntosColombia").ToString(), 0, "IpLocal", Cl_VariablesGlobales.NroEstacion)
							TerceroTienePuntosColombia = False

							OperacionesPC.Redimir = False
							OperacionesPC.Acumular = False
							OperacionesPC.AnularAcumulacion = False
							OperacionesPC.AnularRedencion = False
							PuntosColombiaDisponible = 0
							PlataDisponiblePuntosColombia = 0

							If Notifica Then
								'Si NO tiene exito la consula, entonces muestro los datos como alerta
								Try
									Cl_FuncionesForms.MensajeAdvierte(String.Format("Documento: {0}{1}Tipo de Documento: {2}{3}Nombre: {4}{5}{6}", Cl_VariablesGlobales.TerceroActual, vbCrLf, controlador.GetDescripcionTD(TipoDocumentoPuntosColombia), vbCrLf, TerceroPuntosColombia, vbCrLf, controlador.GetDescriptionFromName(Of ErrorAccountBalancePC)(BalanceErrorOut.errorCode)))
								Catch ex As Exception
									Cl_FuncionesForms.MensajeAdvierte(String.Format("Documento: {0}{1}Tipo de Documento: {2}{3}Nombre: {4}{5}{6}{7}{8}", Cl_VariablesGlobales.TerceroActual, vbCrLf, controlador.GetDescripcionTD(TipoDocumentoPuntosColombia), vbCrLf, TerceroPuntosColombia, vbCrLf, BalanceErrorOut.errorCode, vbCrLf, BalanceErrorOut.errorMsg))
								End Try
							Else

								Dim DtTransaccionPC As DataTable
								DtTransaccionPC = Cl_FuncionesBD.ObtenerTransaccionPC(TransaccionActual, CInt(DocumentoConsecutivoActual), TipoTransaccion.Redencion.GetHashCode(), 0)
								If DtTransaccionPC.Rows.Count > 0 Then
									If DtTransaccionPC.Rows(0)("IntExitoso").ToString() = False Then
										Cl_FuncionesForms.MensajeAdvertencia("Documento no tuvo respuesta exitosa de puntos Colombia.")
									End If
								End If
							End If

						End If
						Try

							If String.IsNullOrEmpty(TokenPuntosColombia) = False Then
								Cl_FuncionesBD.ActualizaToken(TokenPuntosColombia)
							End If
						Catch ex As Exception

						End Try
					Else
						TerceroTienePuntosColombia = False
						OperacionesPC.Redimir = False
						OperacionesPC.Acumular = False
						OperacionesPC.AnularAcumulacion = False
						OperacionesPC.AnularRedencion = False
						PuntosColombiaDisponible = 0
						PlataDisponiblePuntosColombia = 0
					End If
				End If
			Else
				TerceroTienePuntosColombia = False
				OperacionesPC.Redimir = False
				OperacionesPC.Acumular = False
				OperacionesPC.AnularAcumulacion = False
				OperacionesPC.AnularRedencion = False
				PuntosColombiaDisponible = 0
				PlataDisponiblePuntosColombia = 0
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
#End Region

	''' <summary>
	''' Crea el caso para el documento
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function CrearCasoDocumento(ByVal PMemObservacion As String, ByVal PTercero As String, ByVal PTipoEvento As String, ByVal PReferencia As String, ByVal PSolicito As String, ByVal PTransaccion As String, ByVal PDocumento As Integer, ByVal PEnvioEmail As Integer, ByVal PSolucion As String, ByVal PFechaProy As Date, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Try
			Dim Respuesta As String = "OK"

			Dim dt As DataTable = New DataTable()

			dt = Cl_FuncionesBD.GetCasoDocumentos(PTransaccion, PDocumento, obj_variables_globales)

			If dt.Rows.Count = 0 Then
				Try

					Cl_FuncionesBD.CreaCaso(PMemObservacion, PTercero, PTipoEvento, PReferencia, PSolicito, PTransaccion, PDocumento, PEnvioEmail, PSolucion, PFechaProy, 0, False, obj_variables_globales)



				Catch ex As Exception
					Return Respuesta = ex.ToString()
				End Try
			Else
				If dt.Rows(0)("StrTercero") <> PTercero Then
					Cl_FuncionesBD.ActualizaTerceroCaso(dt.Rows(0)("IntIdEvento"), PTercero)

				End If
			End If
			Return Respuesta
		Catch ex As Exception
			Throw ex
		End Try
	End Function

	Public Shared Sub ProcesarInventario(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PFecha As Date, Optional ByVal obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim trdProceso As Thread
		Dim Proceso As New CL_FuncionesInv()
		Cl_Versiones.EstablecerConfiguracionRegional()
		trdProceso = New Thread(DirectCast(Sub() Proceso.KardexDocumento(PTransaccion, PDocumento, PFecha, False, obj_variables_globales), ThreadStart))
		trdProceso.IsBackground = True
		trdProceso.Start()
	End Sub

	Public Shared Sub CreaDetallePagosElectronicos(ByVal PDocumento As Long, ByVal PTransaccion As String, PFecha As Date, PTercero As String, ByVal PValor As Double, ByVal Pstrdetalle As String, ByVal PTransaccionPago As String, ByVal PIntConsecutivo As Long, ByVal AplicarCarteraAnterior As Boolean, ByVal NaturalezaBanco As Byte, ByVal NaturalezaDetalle As Byte)

		Dim PDocRef As String
		Dim Cuota As Integer
		Dim Grupo As String = "0"
		Dim Concepto As String = "0"
		Dim Sucursal As String = "0"
		Dim CCosto As String = "0"
		Dim SubCCosto As String = "0"
		Dim TipoCartera As String = "0"
		Dim Strsql As String


		Dim Saldo As Double
		Dim VPagado As Double
		Dim VPago As Double


		PDocRef = Cl_FuncionesBD.GetDocumentoCampoString(PTransaccion, PDocumento, "IntDocRef")
		If PDocRef = Nothing Then
			PDocRef = "0"
		End If
		'se valida si se aplicara a ala cartera mas antigua
		If AplicarCarteraAnterior Then

			Strsql = "Select QryCartera.intTransaccion as Transaccion" & vbCrLf
			Strsql += ", QryCartera.IntDocumento as Documento" & vbCrLf
			Strsql += ", intcuota as Cuota" & vbCrLf
			Strsql += ",StrGrupo as Grupo" & vbCrLf
			Strsql += ",QryCartera.StrTipoCartera as TipoCartera" & vbCrLf
			Strsql += ",IntSaldoF as Saldo" & vbCrLf
			Strsql += ",TblGrupos.StrConcepto as Concepto" & vbCrLf
			Strsql += ",TblDocumentos.StrSucursal as Sucursal" & vbCrLf
			Strsql += ",TblDocumentos.StrCCosto as CCosto" & vbCrLf
			Strsql += ",TblDocumentos.StrSubCCosto as  SubCCosto" & vbCrLf

			Strsql += "From QryCartera" & vbCrLf
			Strsql += "Left Join TblGrupos On QryCartera.StrGrupo = TblGrupos.StridGrupo" & vbCrLf
			Strsql += "inner Join TblDocumentos on QryCartera.IntEmpresa = TblDocumentos.IntEmpresa And QryCartera.IntTransaccion = TblDocumentos.IntTransaccion" & vbCrLf
			Strsql += "And QryCartera.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
			Strsql += "Where QryCartera.IntEmpresa  = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And QryCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And QryCartera.IntPeriodo= " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Strsql += "And QryCartera.IntTransaccion = '" & PTransaccion & "'" & vbCrLf
			Strsql += "And TblDocumentos.StrTercero = '" & PTercero & "'" & vbCrLf
			''Strsql += "And IntDocumento = " & PDocumento & vbCrLf
			Strsql += "Order By QryCartera.IntEdadDoc" & vbCrLf
			Strsql += ", TblGrupos.IntPrioridad" & vbCrLf

		Else
			Strsql = "Select intcuota as Cuota" & vbCrLf
			Strsql += ",StrGrupo as Grupo" & vbCrLf
			Strsql += ",QryCartera.StrTipoCartera as TipoCartera" & vbCrLf
			Strsql += ",IntSaldoF as Saldo" & vbCrLf
			Strsql += ",TblGrupos.StrConcepto as Concepto" & vbCrLf
			Strsql += ",TblDocumentos.StrSucursal as Sucursal" & vbCrLf
			Strsql += ",TblDocumentos.StrCCosto as CCosto" & vbCrLf
			Strsql += ",TblDocumentos.StrSubCCosto as  SubCCosto" & vbCrLf
			Strsql += "From QryCartera" & vbCrLf
			Strsql += "Left Join TblGrupos On QryCartera.StrGrupo = TblGrupos.StridGrupo" & vbCrLf
			Strsql += "inner Join TblDocumentos on QryCartera.IntEmpresa = TblDocumentos.IntEmpresa And QryCartera.IntTransaccion = TblDocumentos.IntTransaccion" & vbCrLf
			Strsql += "And QryCartera.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
			Strsql += "Where QryCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And QryCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And QryCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Strsql += "And QryCartera.IntTransaccion = '" & PTransaccion & "'" & vbCrLf
			Strsql += "And QryCartera.IntDocumento = " & PDocumento & vbCrLf
			Strsql += "Order By TblGrupos.IntPrioridad" & vbCrLf
		End If


		Try




			Dim Cmd As New Cl_EjecutarSQL(1)
			Dim Lector As New DataTable
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
			Dim J As Integer
			Dim BolValidaFecha As Boolean = True

			J = 0


			For J = 0 To Lector.Rows.Count - 1


				Cuota = 1
				Grupo = "0"
				Saldo = 0
				Concepto = "0"
				Try
					PDocumento = Lector.Rows(J)("Documento")
				Catch ex As Exception

				End Try
				Try
					Cuota = Lector.Rows(J)("Cuota")
				Catch ex As Exception
				End Try
				Try
					Grupo = Lector.Rows(J)("Grupo")
				Catch ex As Exception
				End Try
				Try
					Concepto = Lector.Rows(J)("Concepto")
				Catch ex As Exception
				End Try
				Try
					Sucursal = Lector.Rows(J)("Sucursal")
				Catch ex As Exception
				End Try

				Try
					CCosto = Lector.Rows(J)("CCosto")
				Catch ex As Exception
				End Try
				Try
					SubCCosto = Lector.Rows(J)("SubCCosto")
				Catch ex As Exception
				End Try
				Try
					TipoCartera = Lector.Rows(J)("TipoCartera")
				Catch ex As Exception

				End Try
				If NaturalezaBanco = 2 Then
					Concepto = Cl_FuncionesBD.GetClaseCampoString(Cl_FuncionesBD.GetDocumentoCampoString(PTransaccion, PDocumento, "StrClase"), "StrConcepto")
					BolValidaFecha = False

				End If
				Try
					Saldo = Lector.Rows(J)("Saldo")
				Catch ex As Exception
				End Try
				Dim ValorDes As Double
				If BolValidaFecha = True Then
					If PFecha <= Cl_FuncionesBD.GetDocumentoCampoFecha(PTransaccion, PDocumento, "DatFeclDescuentoFin") Then
						ValorDes = Cl_FuncionesBD.GetDocumentoCampoDouble(PTransaccion, PDocumento, "IntValDescuentoFin")
						Saldo = Saldo - ValorDes
						CreaDetallePagoElectronico(PTransaccion, PDocumento, PDocRef, PTercero, NaturalezaDetalle, Concepto, Sucursal, CCosto, SubCCosto, Cuota, Grupo, TipoCartera, ValorDes, Pstrdetalle, PTransaccionPago, PIntConsecutivo)
						Concepto = Cl_FuncionesBD.GetEmpresaCampoString("TblConceptoPagoDFDef")
						CreaDetallePagoElectronico(PTransaccion, PDocumento, PDocRef, PTercero, NaturalezaBanco, Concepto, Sucursal, CCosto, SubCCosto, Cuota, Grupo, TipoCartera, ValorDes, Pstrdetalle, PTransaccionPago, PIntConsecutivo)
						Try
							Concepto = Lector.Rows(J)("Concepto")
						Catch ex As Exception
							Concepto = "0"
						End Try
					End If
					BolValidaFecha = False
				End If


				VPago = Saldo
				If (PValor - VPagado) < VPago Then
					VPago = (PValor - VPagado)
				End If

				CreaDetallePagoElectronico(PTransaccion, PDocumento, PDocRef, PTercero, NaturalezaDetalle, Concepto, Sucursal, CCosto, SubCCosto, Cuota, Grupo, TipoCartera, VPago, Pstrdetalle, PTransaccionPago, PIntConsecutivo)
				VPagado = VPagado + VPago






			Next J
		Catch ex As Exception
			Throw ex
		End Try




		VPago = PValor - VPagado
		Concepto = Cl_FuncionesBD.GetEmpresaCampoString("TblConceptoPagoMVPDef")
		CreaDetallePagoElectronico(PTransaccion, PDocumento, PDocRef, PTercero, NaturalezaDetalle, Concepto, Sucursal, CCosto, SubCCosto, Cuota, Grupo, TipoCartera, VPago, Pstrdetalle, PTransaccionPago, PIntConsecutivo)
	End Sub

	Public Shared Sub CreaDetallePagoElectronico(ByVal PTransaccion As String, ByVal PDocumento As Long, PDocRef As String, ByVal PTercero As String, ByVal PNaturaleza As Byte, ByVal PConcepto As String, ByVal PSucursal As String, ByVal PCCosto As String, ByVal PSubCCosto As String, ByVal PCuota As Integer, ByVal PGrupo As String, ByVal TipoCartera As String, ByVal PValor As Double, ByVal PstrDetalle As String, ByVal PTransaccionPago As String, ByVal PIntConsecutivo As Long)
		Dim Strsql As String
		Dim CuentaPCGA As String
		Dim CuentaNIIF As String
		If PValor = 0 Then
			Exit Sub

		End If
		Try
			CuentaPCGA = Cl_FuncionesBD.GetConceptoPagoCampoString(PConcepto, "StrCuentaPCGA")
			CuentaNIIF = Cl_FuncionesBD.GetConceptoPagoCampoString(PConcepto, "StrCuentaNIIF")

			Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += ",'" & PTransaccionPago & "'" & vbCrLf
			Strsql += "," & PIntConsecutivo & vbCrLf
			Strsql += "," & Cl_FuncionesBD.GetDetallePagoIdRegistro(PTransaccionPago, PIntConsecutivo) & vbCrLf

			Strsql += ",'" & PTransaccion & "'" & vbCrLf
			Strsql += ",'" & PDocumento & "'" & vbCrLf
			Strsql += "," & PCuota & vbCrLf
			Strsql += ",'" & PGrupo & "'" & vbCrLf
			Strsql += ",'" & TipoCartera & "'" & vbCrLf
			Strsql += ",'" & PConcepto & "'" & vbCrLf
			Strsql += "," & PValor & vbCrLf
			Strsql += ",'" & PDocRef & "'" & vbCrLf
			Strsql += ",'" & PTercero & "'" & vbCrLf
			Strsql += "," & PNaturaleza & vbCrLf
			Strsql += ",'" & CuentaPCGA & "'" & vbCrLf
			Strsql += ",'" & CuentaNIIF & "'" & vbCrLf
			Strsql += ",'" & PSucursal & "'" & vbCrLf
			Strsql += ",'" & PCCosto & "'" & vbCrLf
			Strsql += ",'" & PSubCCosto & "'" & vbCrLf
			Strsql += ",'" & PstrDetalle & "'" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Cl_FuncionesBD.TblDetallePagosInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)

		Catch ex As Exception
			Throw ex
		End Try


	End Sub
	''' <summary>
	''' envia el documento a la dian en segundo plano
	''' </summary>
	''' <param name="PTransaccionG"></param>
	''' <param name="PDocumentoG"></param>
	Public Shared Sub TrdEnvioDocumentoDian(ByVal PTransaccionG As TblTransacciones, ByVal PDocumentoG As TblDocumentos, Optional ByVal obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim trdeEnvioDoc As Thread
		Cl_Versiones.EstablecerConfiguracionRegional()
		trdeEnvioDoc = New Thread(DirectCast(Sub() EnvioDocumentoDian(PTransaccionG, PDocumentoG, False, obj_variables_globales), ThreadStart))
		trdeEnvioDoc.IsBackground = True
		trdeEnvioDoc.Start()


	End Sub

	Public Shared Sub EnvioDocumentoDian(ByVal PTransaccionG As TblTransacciones, ByVal PDocumentoG As TblDocumentos, Optional ByRef Mensaje_error As Boolean = False, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim sql As String
		Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL()
		If Not IsNothing(obj_variables_globales) Then
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
		End If

		Dim DtDocumento As DataTable = New DataTable
		Dim Mensaje As Boolean
		Try

			Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo

			If IdAplicativo = 1 Or IdAplicativo = 4 Then
				Mensaje = True
				Mensaje_error = True
			End If
			If PTransaccionG.IntActualizaConsecutivo = 0 Or (Cl_FuncionesBD.GetPendienteDocumento(PDocumentoG.IntDocumento, obj_variables_globales) = False) Then

				If Cl_FuncionesDoc.ValidaPago(PTransaccionG.IntIdTransaccion, PDocumentoG.IntDocumento, PTransaccionG.IntPuntoVenta, PDocumentoG.IntCartera, PDocumentoG.IntNeto, obj_variables_globales) = False Then
					Exit Sub
				End If


				Try
					Ctrl_FacturaE.CargarParametrosEnvio(PTransaccionG.IntIdTransaccion, obj_variables_globales)
				Catch ex As Exception
					Throw New ApplicationException(ex.Message)
				End Try

				sql = SqlFacturaE(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, obj_variables_globales)
				DtDocumento = Cmd.SelectSqlDataSet(sql, "TB1", True, obj_variables_globales).Tables("TB1")

				'Si el proceso es por servicios web y no existe el registro en TblFacturaE entonces lo crea
				If (IdAplicativo = 11 Or IdAplicativo = 4 Or IdAplicativo = 1) And DtDocumento.Rows.Count = 0 Then
					CreaDatosFacturaElectronica(PDocumentoG, obj_variables_globales)
					DtDocumento = Cmd.SelectSqlDataSet(sql, "TB1", True, obj_variables_globales).Tables("TB1")
				End If

				If DtDocumento.Rows.Count > 0 And DtDocumento.Rows(0)("Enviar") = False Then
					DtDocumento.Rows(0)("Enviar") = True
					Cl_FuncionesBD.ActualizaFacturaECampo(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, "IntEnviar", "True", obj_variables_globales)
				End If

				If Ctrl_FacturaE.EnviarFacturaE(DtDocumento, PDocumentoG.IntTransaccion, obj_variables_globales) Then
					If Cl_FuncionesBD.ValidaModificarDocumento(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, obj_variables_globales) = False Then

						If ErrorFacturaE(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, obj_variables_globales) = " " Or ErrorFacturaE(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, obj_variables_globales).Contains("Cod. 00") Then
							If Mensaje Then
								Cl_Funciones.PararBarraProgreso()
								Cl_FuncionesForms.MensajeInforma("El documento se sincronizó correctamente a la DIAN")
								Mensaje_error = False
							End If
						Else
							If Mensaje Then
								Cl_Funciones.PararBarraProgreso()
								Cl_FuncionesForms.MensajeCritico(ErrorFacturaE(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, obj_variables_globales))
							End If

						End If

					Else
						If Mensaje Then
							Cl_Funciones.PararBarraProgreso()
							Cl_FuncionesForms.MensajeCritico(ErrorFacturaE(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, obj_variables_globales))
						End If

					End If

				Else
					If Mensaje Then
						Cl_Funciones.PararBarraProgreso()
						Cl_FuncionesForms.MensajeCritico(ErrorFacturaE(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, obj_variables_globales))
					End If

				End If


			Else
				If Mensaje Then
					Cl_Funciones.PararBarraProgreso()
					Cl_FuncionesForms.MensajeCritico("Documento no se puede enviar.", obj_variables_globales)
				End If

			End If

		Catch ex As Exception
			If Mensaje Then
				Cl_Funciones.PararBarraProgreso()
				If ex.Message.Equals("La conversión del tipo 'DBNull' en el tipo 'String' no es válida.") Then
					Cl_FuncionesForms.MensajeCritico("Documento no enviado.", obj_variables_globales)
				Else
					Cl_FuncionesForms.MensajeCritico(ex.Message)
				End If
				Mensaje_error = True
			End If

		End Try
	End Sub



	Public Shared Function SqlFacturaE(ByVal PstrTransaccion As String, ByVal PIntDocumento As Long, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Dim StrSql As String = String.Empty
		Try

			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual

			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
			End If

			StrSql = "Select TblFacturaE.IntEmpresa as Empresa" & vbCrLf
			StrSql += ",TblFacturaE.IntEnviar as Enviar" & vbCrLf
			StrSql += ",TblFacturaE.IntTransaccion as Transaccion" & vbCrLf
			StrSql += ",TblFacturaE.IntDocumento as Documento" & vbCrLf
			StrSql += ",TblDocumentos.DatFecha as Fecha_Doc" & vbCrLf
			StrSql += ",TblTerceros.StrIdTercero as IdentificacionAdquiriente" & vbCrLf
			StrSql += ",TblTerceros.strNombre as NombreAdquiriente" & vbCrLf
			StrSql += ",TblDocumentos.IntNeto as Valor" & vbCrLf
			StrSql += ",TblFacturaE.Strmensaje as Mensaje" & vbCrLf
			StrSql += ",TblFacturaE.IdSeguridad as IdSeguridad" & vbCrLf
			StrSql += ",TblFacturaE.StrRutaPDF as RutaPDF" & vbCrLf
			StrSql += "From TblFacturaE" & vbCrLf
			StrSql += "INNER JOIN TblDocumentos ON TblDocumentos.IntEmpresa = TblFacturaE.IntEmpresa AND TblDocumentos.IntTransaccion = TblFacturaE.IntTransaccion AND TblDocumentos.IntDocumento = TblFacturaE.IntDocumento" & vbCrLf
			StrSql += "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
			StrSql += "WHERE TblFacturaE.IntEmpresa = " & EmpresaActual & vbCrLf
			StrSql += "And TblFacturaE.IntTransaccion = '" & PstrTransaccion & "'" & vbCrLf
			StrSql += "And TblFacturaE.IntDocumento = " & PIntDocumento & vbCrLf
			StrSql += "And (TblFacturaE.IntProceso <= 2 or TblFacturaE.IntProceso = 92 or TblFacturaE.IntProceso = 93 or TblFacturaE.IntProceso = 94)" & vbCrLf
			StrSql += "And TblFacturaE.IntEstado = 0" & vbCrLf
			StrSql += "Order By TblFacturaE.IntDocumento Desc"

		Catch ex As Exception
			Throw ex
		End Try

		Return StrSql

	End Function

	Public Shared Function ErrorFacturaE(ByVal PstrTransaccion As String, ByVal PIntDocumento As Long, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Dim StrSql As String = String.Empty
		Try

			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual

			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
			End If

			StrSql = "Select " & vbCrLf
			StrSql += " TblFacturaE.Strmensaje as Mensaje" & vbCrLf
			StrSql += "From TblFacturaE" & vbCrLf
			StrSql += "INNER JOIN TblDocumentos ON TblDocumentos.IntEmpresa = TblFacturaE.IntEmpresa AND TblDocumentos.IntTransaccion = TblFacturaE.IntTransaccion AND TblDocumentos.IntDocumento = TblFacturaE.IntDocumento" & vbCrLf
			StrSql += "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
			StrSql += "WHERE TblFacturaE.IntEmpresa = " & EmpresaActual & vbCrLf
			StrSql += "And TblFacturaE.IntTransaccion = '" & PstrTransaccion & "'" & vbCrLf
			StrSql += "And TblFacturaE.IntDocumento = " & PIntDocumento & vbCrLf

		Catch ex As Exception
			Throw ex
		End Try

		Return Cl_VariablesGlobales.RetornaSql(StrSql, False, obj_variables_globales)

	End Function

	Public Shared Function SqlLeerAnexos(ByVal PTransaccion As String, ByVal PDocumento As Long, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Dim Strsql As String
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual

		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If

		Try
			Strsql = "Select  IntEmpresa as Empresa " & vbCrLf
			Strsql += ", IntTransaccion as Transaccion" & vbCrLf
			Strsql += ", IntDocumento as Documento" & vbCrLf
			Strsql += ",StrDescripcion as Descripcion" & vbCrLf
			Strsql += ",StrArchivo as ArchivoAnexo" & vbCrLf
			Strsql += " From TblDocumentosAnexos" & vbCrLf
			Strsql += " Where IntEmpresa = " & EmpresaActual
			Strsql += " And IntTransaccion  = '" & PTransaccion & "'"
			Strsql += " And IntDocumento  = " & PDocumento

		Catch ex As Exception
			Throw ex
		End Try

		Return Strsql

	End Function



End Class
