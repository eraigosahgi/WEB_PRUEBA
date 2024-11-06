Option Explicit On
'Option Strict On
Imports System.Linq
'Imports FastReport
'Imports FastReport.Utils
Imports FworkHgi
Imports Microsoft.VisualBasic

''' <summary>
''' Funciones de Fast-Report
''' </summary>
''' <remarks></remarks>
Public Class CL_FuncionesInv




	Dim Vinconsistencias As Integer
	Dim VLogProceso1 As String = "C:\Log.txt"

	Dim MIntCantidadIni As Decimal
	Dim MIntVrUnitarioIni1 As Decimal
	Dim MIntVrTotalIni As Decimal
	Dim MIntCantidadF As Decimal
	Dim MIntCantidadE As Decimal
	Dim MIntCantidadS As Decimal
	Dim MIntCantidadT As Decimal
	Dim MintValorF1 As Decimal
	Dim MintValorTotalI As Decimal
	Dim IntTSaldoI As Decimal
	Dim IntTEntradas As Decimal
	Dim IntTSalidas As Decimal
	Dim IntTSaldoF As Decimal
	Dim Mintorden As Long
	Dim Negativos As Boolean



	''' <summary>
	''' Genera el proceso de inventarios
	''' </summary>
	''' <param name="PintAno"></param>
	''' <param name="PintPeriodo"></param>
	''' <param name="PstrProducto"></param>
	''' <param name="POrigen"></param>
	''' <param name="PintSaldoAnt">Carga Saldos Iniciales</param>
	''' <param name="PintMensaje"></param>
	''' <param name="pbytfecha"></param>
	''' <param name="PdatFecha"></param>
	''' <param name="PstrTransaccion"></param>
	''' <param name="PintDocumento"></param>
	''' <param name="PBytIniciaHora"></param>
	''' <param name="PBarra"></param>
	''' <remarks></remarks>

	Public Sub GeneraInventario(ByVal PintAno As Integer, ByVal PintPeriodo As Integer, ByVal PstrProducto As String, ByVal POrigen As Byte, ByVal PintSaldoAnt As Byte, ByVal PintMensaje As Byte, ByVal pbytfecha As Byte, ByVal PdatFecha As Date, ByVal PstrTransaccion As String, ByVal PintDocumento As Long, ByVal PBytIniciaHora As Byte, ByVal PBarra As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String
		Dim Msg As String

		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		If Not IsNothing(obj_variables_globales) Then
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If

		Cl_Versiones.EstablecerConfiguracionRegional()
		If Cl_FuncionesBD.GetPeriodoAbierto(AgnoActual, PeriodoActual, False, True, obj_variables_globales) = False Then
			Exit Sub
		End If

		If Cl_FuncionesBD.GetEmpresaCampoByte("IntValidaCosteoSalidas", obj_variables_globales) = 1 Then
			Strsql = "select IntIdTransaccion as Transaccion" & vbCrLf
			Strsql += ",StrDescripcion as Descripcion" & vbCrLf
			Strsql += "From tbltransacciones" & vbCrLf
			Strsql += "Where intEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And IntTipoTransaccion = 20" & vbCrLf
			Strsql += "And IntTipoCosteo = 1" & vbCrLf

			Msg = "Los Siguientes Transacciones de Salida Estan costeando al Valor del Documento" & vbCrLf
			Msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
			If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, Msg, True, obj_variables_globales) = False Then
				Exit Sub
			End If

		End If

		Vinconsistencias = 0
		'If PBarra Then
		'	Cl_Funciones.IniciarBarrarProgreso("Generando inventario", True, False)
		'End If

		Call GeneraInventarioPeriodo(PintAno, PintPeriodo, PstrProducto, POrigen, PintSaldoAnt, pbytfecha, PdatFecha, PstrTransaccion, PintDocumento, PBarra, Cl_VariablesGlobales.IntCostoxLote, PintMensaje, obj_variables_globales)
		'Cl_Funciones.PararBarraProgreso()

		If Vinconsistencias > 0 Then
			If PintMensaje = 1 Then
				Shell("notepad " & VLogProceso1, vbMaximizedFocus)
				'If MsgBox("Se generaron inconsistencias, desea verlas?", vbYesNo) = vbYes Then
				'	Shell("notepad " & VLogProceso1, vbMaximizedFocus)
				'End If
			End If
		End If

		Strsql = Nothing
		Msg = Nothing





	End Sub

	''' <summary>
	''' Actualiza cantidades y carga saldos iniciales de inventarios de un período
	''' </summary>
	''' <param name="PintAno">Año</param>
	''' <param name="PintPeriodo">Período</param>
	''' <param name="PstrProducto">Producto</param>
	''' <param name="POrigen">??? Byte 0: Todos, 1: Producto Doc, 2: Documento</param>
	''' <param name="PintSaldoAnt">Valor saldo anterior</param>
	''' <param name="pbytfecha">Fecha</param>
	''' <param name="PdatFecha">Fecha</param>
	''' <param name="PstrTransaccion">Transacción</param>
	''' <param name="PintDocumento">Documento</param>
	''' <param name="PBarra">True o False</param>
	''' <param name="PCostoXLote">CostoLote</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>    
	'''    CargaSaldoAnteriorInventarioPeriodo
	'''    Cl_VariablesGlobales
	'''    Cl_FuncionesForms.MensajedeInconsistencia
	'''    CargarMovimiento
	'''    Cl_Funciones
	''' </see></remarks>
	Public Sub GeneraInventarioPeriodo(ByVal PintAno As Integer, ByVal PintPeriodo As Integer, ByVal PstrProducto As String, ByVal POrigen As Byte, ByVal PintSaldoAnt As Byte, ByVal pbytfecha As Byte, ByVal PdatFecha As Date, ByVal PstrTransaccion As String, ByVal PintDocumento As Long, ByVal PBarra As Boolean, PCostoXLote As Byte, ByVal PintMensaje As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		'PintSaldoAnt = 0
		Dim Strsql As String
		Dim StrMsg As String
		Dim Mensaje_Campleto As String = String.Empty

		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario
		Dim SaldoXLote As Boolean = Cl_VariablesGlobales.SaldoXLote
		Dim SaldoXTalla As Boolean = Cl_VariablesGlobales.SaldoXTalla
		Dim SaldoXColor As Boolean = Cl_VariablesGlobales.SaldoXColor
		Dim SaldoXUbicacion As Boolean = Cl_VariablesGlobales.SaldoXUbicacion
		Dim DesLote As String = Cl_VariablesGlobales.DesLote
		Dim DesTalla As String = Cl_VariablesGlobales.DesTalla
		Dim DesColor As String = Cl_VariablesGlobales.DesColor

		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			Usuario = obj_variables_globales.Usuario.Usuario
			SaldoXLote = obj_variables_globales.SaldoXLote
			SaldoXTalla = obj_variables_globales.SaldoXTalla
			SaldoXColor = obj_variables_globales.SaldoXColor
			SaldoXUbicacion = obj_variables_globales.SaldoXUbicacion
			DesLote = obj_variables_globales.DesLote
			DesTalla = obj_variables_globales.DesTalla
			DesColor = obj_variables_globales.DesColor
		End If

		If PintSaldoAnt = 1 Then
			Try
				Call CargaSaldoAnteriorInventarioPeriodo(PintAno, PintPeriodo, PstrProducto, PBarra, PCostoXLote, obj_variables_globales)
				Strsql = "Select " & vbCrLf
				Strsql += "TblDetalleDocumentos.Inttransaccion as Transaccion" & vbCrLf
				Strsql += ",TblDetalleDocumentos.IntDocumento as Documento" & vbCrLf
				Strsql += ",TblDetalleDocumentos.StrProducto as Producto" & vbCrLf
				Strsql += "FROM TblDetalleDocumentos" & vbCrLf
				Strsql += "INNER JOIN TblDocumentos  ON TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento AND TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion AND TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa" & vbCrLf
				Strsql += "Where TblDocumentos.IntEmpresa = " & EmpresaActual & vbCrLf
				Strsql += "And TblDocumentos.IntTransaccion <> '0'" & vbCrLf
				Strsql += "And TblDocumentos.IntAno = " & PintAno & vbCrLf
				Strsql += "And TblDocumentos.IntPeriodo = " & PintPeriodo & vbCrLf
				Strsql += "And ltrim(rtrim(strproducto)) <> strproducto" & vbCrLf
				Strsql += "Group by TblDetalleDocumentos.StrProducto " & vbCrLf
				Strsql += ",TblDetalleDocumentos.Inttransaccion" & vbCrLf
				Strsql += ",TblDetalleDocumentos.IntDocumento" & vbCrLf
				Strsql += "Order by TblDetalleDocumentos.StrProducto" & vbCrLf
				Strsql += ",TblDetalleDocumentos.Inttransaccion" & vbCrLf
				Strsql += ",TblDetalleDocumentos.IntDocumento" & vbCrLf
				StrMsg = "Los Siguientes Productos Poseen espacios en blanco al final o principio del codigo no permitidos" & vbCrLf
				StrMsg += "Favor Revisar y Realizar la Respectiva Corrección" & vbCrLf
				If PintMensaje Then
					If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, StrMsg, True, obj_variables_globales) = False Then
					End If
				End If

			Catch ex As Exception

				If IdAplicativo >= 23 And IdAplicativo < 30 Then
					Mensaje_Campleto += vbCrLf & ex.Message
				End If

			End Try


		End If

		Try
			'llama la tarea que actualiza el movimiento del periodo
			CargarMovimiento(PintAno, PintPeriodo, PstrProducto, POrigen, pbytfecha, PdatFecha, PstrTransaccion, PintDocumento, PBarra, PCostoXLote, obj_variables_globales)

		Catch ex As Exception

			If IdAplicativo >= 23 And IdAplicativo < 30 Then
				Mensaje_Campleto += "|" + vbCrLf & ex.Message

			End If

		End Try


		If POrigen = 0 Then
			'Cl_FuncionesBD.ActualizaPrecioProductos(PintAno, PintPeriodo, PstrProducto)
			If Negativos Then
				'If PBarra Then
				'	Cl_VariablesGlobales.BarraProgresoMensaje1 = "Cargando Inconsistencias"
				'End If

				Try

					Strsql = "Select " & vbCrLf
					Strsql += "TblDetalleDocumentos.IntBodega as Bodega" & vbCrLf
					Strsql += ",TblDetalleDocumentos.StrProducto as Producto" & vbCrLf
					Strsql += "FROM QryDetalleDocumentosCosto as TblDetalleDocumentos" & vbCrLf
					Strsql += "INNER JOIN TblDocumentos  ON TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento AND TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion AND TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa" & vbCrLf
					Strsql += "INNER JOIN TblProductos  ON TblDetalleDocumentos.StrProducto  = TblProductos.StrIdProducto" & vbCrLf
					Strsql += "Where TblDocumentos.IntEmpresa = " & EmpresaActual & vbCrLf
					Strsql += "And TblDocumentos.IntAno = " & PintAno & vbCrLf
					Strsql += "And TblDocumentos.IntPeriodo = " & PintPeriodo & vbCrLf
					Strsql += "And TblProductos.IntKardex = 1" & vbCrLf
					'Strsql += "And TblProductos.IntVigente = 1" & vbCrLf
					Strsql += "And (TblDetalleDocumentos.IntSaldoF < 0" & vbCrLf
					Strsql += "Or TblDetalleDocumentos.IntSaldoI < 0)" & vbCrLf
					Strsql += "Group by TblDetalleDocumentos.IntBodega ,TblDetalleDocumentos.StrProducto " & vbCrLf
					Strsql += "Order by TblDetalleDocumentos.IntBodega ,TblDetalleDocumentos.StrProducto " & vbCrLf
					StrMsg = "Los Siguientes Productos Poseen Movimientos Con saldos Negativos, Lo cual altera el valor del costo" & vbCrLf
					StrMsg += "Favor Revisar y Realizar la Respectiva Corrección" & vbCrLf
					If PintMensaje Then
						If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, StrMsg, True, obj_variables_globales) = False Then
						End If
					End If

				Catch ex As Exception

					If IdAplicativo >= 23 And IdAplicativo < 30 Then
						Mensaje_Campleto += "|" + vbCrLf & ex.Message

					End If

				End Try



				'If PBarra Then
				'	Cl_VariablesGlobales.BarraProgresoMensaje1 = "Cargando Inconsistencias"
				'End If


				Try
					''Se hace este proceso para quitar el punto(.) y el arroba(@) principalmente de los usuarios de happgi
					Dim usuario_vista As String = Usuario

					Try
						usuario_vista = usuario_vista.Replace(".", "")
						usuario_vista = usuario_vista.Split("@").FirstOrDefault()
					Catch ex As Exception

					End Try
					'se crea vista solo con la informacion del periodo para el proceso
					Cl_FuncionesBD.QrySaldosProcesoInventarios(usuario_vista, obj_variables_globales)

					Strsql = "Select " & vbCrLf
					Strsql += "IntBodega as Bodega" & vbCrLf
					Strsql += ",StrProducto as Producto" & vbCrLf
					If SaldoXLote Then
						Strsql += ",StrLote as " & DesLote & vbCrLf
					End If
					If SaldoXTalla Then
						Strsql += ",StrTalla as " & DesTalla & vbCrLf
					End If
					If SaldoXColor Then
						Strsql += ",StrColor as " & DesColor & vbCrLf
					End If
					If SaldoXUbicacion Then
						Strsql += ",StrUbicacion as Ubicacion " & vbCrLf
					End If
					Strsql += ",IntCantidadFinal as Cantidad" & vbCrLf

					Strsql += "FROM QrySaldosProcesoInv" & usuario_vista & " as TblSaldosInv" & vbCrLf
					Strsql += "INNER JOIN TblProductos  ON TblSaldosInv.StrProducto  = TblProductos.StrIdProducto" & vbCrLf
					Strsql += "Where IntEmpresa = " & EmpresaActual & vbCrLf
					Strsql += "And IntAno = " & PintAno & vbCrLf
					Strsql += "And IntPeriodo = " & PintPeriodo & vbCrLf
					Strsql += "And TblProductos.IntKardex = 1" & vbCrLf
					'Strsql += "And TblProductos.IntVigente = 1" & vbCrLf
					Strsql += "And IntCantidadFinal < 0" & vbCrLf
					StrMsg = "Los Siguientes Saldos de inventario Quedan Negativos" & vbCrLf
					StrMsg += "Favor Revisar y Realizar la Respectiva Corrección" & vbCrLf
					If PintMensaje Then
						If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, StrMsg, True, obj_variables_globales) = False Then
						End If
					End If

				Catch ex As Exception

					If IdAplicativo >= 23 And IdAplicativo < 30 Then
						Mensaje_Campleto += "|" + vbCrLf & ex.Message

					End If

				End Try



			End If


		End If
		'If PBarra Then
		'	Cl_Funciones.PararBarraProgreso()
		'End If

		If (Mensaje_Campleto <> Nothing Or Not (String.IsNullOrEmpty(Mensaje_Campleto))) And (IdAplicativo >= 23 And IdAplicativo < 30) Then
			Throw New ApplicationException(Mensaje_Campleto)
		End If



	End Sub


	''' <summary>
	''' ???
	''' </summary>
	''' <param name="PintAno">Año</param>
	''' <param name="PintPeriodo">Período</param>
	''' <param name="PstrProducto">Producto</param>
	''' <param name="Pbarra">True o False</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_Funciones.EjecutaInstruccion
	'''    Cl_FuncionesForms.MensajedeInconsistencia
	'''    Cl_FuncionesBD.GetEmpresaCampoByte
	'''    Cl_FuncionesBD.TblDetalleDocumentosInsertar
	''' </see></remarks>
	Public Sub CargaSaldoAnteriorInventarioPeriodo(ByVal PintAno As Integer, ByVal PintPeriodo As Integer, ByVal PstrProducto As String, ByVal Pbarra As Boolean, PCostoXLote As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim Strsql As String
		Dim PstrPeriodo As String
		Dim StrDoc As String
		Dim AnoAnt As Integer
		Dim PeriodoAnt As Integer
		Dim msg As String

		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim PeriodosAno1 As Short = Cl_VariablesGlobales.PeriodosAno1
		Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario
		Dim DecimalesCantidad As Byte = Cl_VariablesGlobales.DecimalesCantidad
		Dim DecimalesValorAdmDet1 As Byte = Cl_VariablesGlobales.DecimalesValorAdmDet1
		Dim IntCostoxBodega As Byte = Cl_VariablesGlobales.CostoXBodega

		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			Usuario = obj_variables_globales.Usuario.Usuario
			DecimalesCantidad = obj_variables_globales.DecimalesCantidad
			DecimalesValorAdmDet1 = obj_variables_globales.DecimalesValorAdmDet1
			IntCostoxBodega = obj_variables_globales.IntCostoxBodega
		End If



		AnoAnt = PintAno
		PeriodoAnt = PintPeriodo
		'If Pbarra Then
		'	If Not IsNothing(obj_variables_globales) Then
		'		obj_variables_globales.BarraProgresoMensaje1 = "Cargando Saldo Anterior"
		'	Else
		'		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Cargando Saldo Anterior"
		'	End If
		'End If

		PstrPeriodo = Format(PintPeriodo, "00")


		Dim HabTg As Boolean
		HabTg = Cl_FuncionesBD.Triggerhabilitado("TblDetalleDocumentos", obj_variables_globales)
		'    HabTg = False
		If HabTg Then
			Cl_FuncionesBD.DesactivaTrigger("TblDocumentos", obj_variables_globales)
			Cl_FuncionesBD.DesactivaTrigger("TblDetalleDocumentos", obj_variables_globales)
		End If
		StrDoc = PintAno & PstrPeriodo

		Strsql = "DELETE  from tbldocumentos" & vbCrLf
		Strsql += "Where IntTransaccion  = '0'" & vbCrLf
		Strsql += "And IntDocumento  > 0" & vbCrLf
		Strsql += "And IntAno = " & PintAno & vbCrLf
		Strsql += "And IntPeriodo = " & PintPeriodo & vbCrLf
		Strsql += "And IntEmpresa = " & EmpresaActual & vbCrLf

		If Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales) <> "OK" Then
			Strsql = "Select IntTipoRecibo as TrPago" & vbCrLf
			Strsql += ",IntRecibo as DocPago" & vbCrLf
			Strsql += ",IntTransaccion as Transaccion" & vbCrLf
			Strsql += ",IntDocumento as Documento" & vbCrLf
			Strsql += "from TblDetallePagos" & vbCrLf
			Strsql += "Where IntTransaccion  = '0'" & vbCrLf
			Strsql += "And IntDocumento  > 0" & vbCrLf
			Strsql += "And IntEmpresa = " & EmpresaActual & vbCrLf

			msg = "Los Siguientes Pagos Estan Afectando la Transaccion 0 con un documento" & vbCrLf
			msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
			If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, msg, True, obj_variables_globales) = False Then
				Exit Sub
			End If
		End If

		'StrCondicion = "CAST(right(TblCalendarioAdm.IntAno,2) AS nvarchar(2)) + CAST(TblCalendarioAdm.IntPeriodo AS nvarchar(2)) + CAST(TblSaldosInv.IntBodega AS nvarchar(4))"
		'StrCondicion = "CAST(right(TblCalendarioAdm.IntAno,2) AS nvarchar(2)) + CAST(TblCalendarioAdm.IntPeriodo AS nvarchar(2)) "

		If PintPeriodo = 1 Then
			AnoAnt = PintAno - 1
			PeriodoAnt = PeriodosAno1
		Else
			AnoAnt = PintAno
			PeriodoAnt = PintPeriodo - 1
		End If

		Strsql = "Select TblSaldosInv.IntEmpresa" & vbCrLf
		Strsql = "Select TblSaldosInv.StrProducto as Producto" & vbCrLf
		Strsql += ",TblSaldosInv.IntBodega as Bodega" & vbCrLf
		Strsql += ",TblProductos.StrUnidad as Unidad" & vbCrLf
		Strsql += ",TblSaldosInv.StrLote as Lote" & vbCrLf

		Strsql += ",TblSaldosInv.IntValorTotalFinal as Valor" & vbCrLf
		Strsql += "FROM QrySaldosInv as TblSaldosInv" & vbCrLf
		Strsql += "INNER JOIN TblProductos ON  TblSaldosInv.StrProducto = TblProductos.StrIdProducto" & vbCrLf
		Strsql += "Where TblSaldosInv.intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "AND TblSaldosInv.IntAno = " & AnoAnt & vbCrLf
		Strsql += "AND TblSaldosInv.intperiodo =  " & PeriodoAnt & vbCrLf
		Strsql += "And TblProductos.IntKardex = 1" & vbCrLf
		'Strsql += "And TblSaldosInv.IntCantidadFinal <> 0 " & vbCrLf
		Strsql += "and abs(TblSaldosInv.IntValorTotalFinal) > 999999999999 " & vbCrLf
		Strsql += "GROUP BY TblSaldosInv.IntEmpresa, TblSaldosInv.StrProducto,TblSaldosInv.IntBodega,TblProductos.strunidad,  TblSaldosInv.IntCantidadFinal, TblSaldosInv.IntValorFinal, TblSaldosInv.IntValorTotalFinal, TblSaldosInv.IntValorTotalFinal, TblSaldosInv.IntAno, TblSaldosInv.IntPeriodo" & vbCrLf
		Strsql += ",TblSaldosInv.StrLote" & vbCrLf
		Strsql += "order by IntValorTotalFinal" & vbCrLf
		msg = "Los Siguientes Productos Tienen inconsistencias para el saldo Inicial del inventario" & vbCrLf
		msg += "Favor Revisar el Kardex del periodo anterior y Realizar las correcciones del caso" & vbCrLf
		' Se quita for rendimiento
		' 2015-04-38
		' jbedoya
		'If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, msg) = False Then
		'Exit Sub
		'End If


		Strsql = "INSERT INTO TblDocumentos (IntEmpresa,IntTransaccion,IntDocumento,IntAno,IntPeriodo,DatFecha,DatVencimiento, StrTercero,DatFechaGra, StrUsuarioGra)" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ", " & StrDoc & vbCrLf
		Strsql += "," & PintAno & vbCrLf
		Strsql += "," & PintPeriodo & vbCrLf
		Strsql += ",DatFechaFinal +1" & vbCrLf
		Strsql += ",DatFechaFinal +1" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",'" & Usuario & "'" & vbCrLf
		Strsql += "FROM TblCalendarioAdm" & vbCrLf
		Strsql += "Where TblCalendarioAdm.IntAno = " & AnoAnt & vbCrLf
		Strsql += "AND TblCalendarioAdm.IntPeriodo = " & PeriodoAnt & vbCrLf

		If PstrProducto = "0" Then
			Call Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
		End If

		' Pasa el inventario
		Strsql = "SELECT TblSaldosInv.IntEmpresa" & vbCrLf
		Strsql += ",'0' " & vbCrLf
		Strsql += "," & StrDoc & vbCrLf
		'Strsql += ",TblSaldosInv.StrProducto" & vbCrLf
		Strsql += ",Ltrim(Rtrim(TblSaldosInv.StrProducto))" & vbCrLf
		Strsql += ",TblSaldosInv.StrLote" & vbCrLf
		Strsql += ",TblSaldosInv.StrTalla" & vbCrLf
		Strsql += ",TblSaldosInv.StrColor" & vbCrLf
		Strsql += ",TblSaldosInv.IntBodega" & vbCrLf
		Strsql += ",'2' " & vbCrLf
		Strsql += ",'0' " & vbCrLf
		Strsql += ",'0' " & vbCrLf
		Strsql += ",'0' " & vbCrLf

		Strsql += ",Round(TblSaldosInv.IntCantidadFinal," & DecimalesCantidad & ")" & vbCrLf
		Strsql += ",Round(TblSaldosInv.IntCantidadFinal," & DecimalesCantidad & ")" & vbCrLf
		Strsql += ",TblProductos.StrUnidad" & vbCrLf
		Strsql += ",1" & vbCrLf
		Strsql += ", case  when TblSaldosInv.IntValorFinal is null THEN 0 else Round(TblSaldosInv.IntValorFinal," & DecimalesValorAdmDet1 & ") End" & vbCrLf
		Strsql += ",case  when TblSaldosInv.IntValorTotalFinal is null THEN 0 else Round(TblSaldosInv.IntValorTotalFinal," & DecimalesValorAdmDet1 & ") End" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		'Strsql += ",Round(TblSaldosInv.IntValorFinal," & Cl_VariablesGlobales.DecimalesValorAdmDet1 & ")" & vbCrLf
		Strsql += ",case  when TblSaldosInv.IntValorTotalFinal is null THEN 0 else Round(TblSaldosInv.IntValorTotalFinal," & DecimalesValorAdmDet1 & ") End" & vbCrLf
		Strsql += ",case  when TblSaldosInv.IntValorFinal is null THEN 0 else Round(TblSaldosInv.IntValorFinal," & DecimalesValorAdmDet1 & ") End" & vbCrLf
		Strsql += ",'0' " & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",Round(TblSaldosInv.IntCantidadFinal," & DecimalesCantidad & ")" & vbCrLf
		Strsql += ",Round(TblSaldosInv.IntCantidadFinal," & DecimalesCantidad & ")" & vbCrLf
		Strsql += ",case  when TblSaldosInv.IntValorFinal is null THEN 0 else Round(TblSaldosInv.IntValorFinal," & DecimalesValorAdmDet1 & ") End" & vbCrLf
		Strsql += ",case  when TblSaldosInv.IntValorFinal is null THEN 0 else Round(TblSaldosInv.IntValorFinal," & DecimalesValorAdmDet1 & ") End" & vbCrLf
		Strsql += ",'" & Now.Date & "'" & vbCrLf
		Strsql += ",'" & Now.Date & "'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",TblSaldosInv.Strubicacion" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += "FROM QrySaldosInv as TblSaldosInv" & vbCrLf
		Strsql += "INNER JOIN TblProductos ON  TblSaldosInv.StrProducto = TblProductos.StrIdProducto" & vbCrLf
		Strsql += "Where TblSaldosInv.intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "AND TblSaldosInv.IntAno = " & AnoAnt & vbCrLf
		Strsql += "AND TblSaldosInv.intperiodo = " & PeriodoAnt & vbCrLf
		Strsql += "And TblProductos.IntKardex = 1" & vbCrLf
		'Strsql += "And TblProductos.IntVigente = 1" & vbCrLf
		If Cl_FuncionesBD.GetEmpresaCampoByte("IntSaldoCero", obj_variables_globales) = 1 Then
		Else
			Strsql += "And TblSaldosInv.IntCantidadFinal <> 0 " & vbCrLf
		End If

		Strsql += "GROUP BY TblSaldosInv.IntEmpresa, TblSaldosInv.StrProducto,TblSaldosInv.IntBodega,TblProductos.strunidad,  TblSaldosInv.IntCantidadFinal, TblSaldosInv.IntValorFinal, TblSaldosInv.IntValorTotalFinal,  TblSaldosInv.IntAno, TblSaldosInv.IntPeriodo" & vbCrLf
		Strsql += ",TblSaldosInv.StrLote"
		Strsql += ",TblSaldosInv.StrTalla"
		Strsql += ",TblSaldosInv.StrColor"
		Strsql += ",TblSaldosInv.StrUbicacion"

		Cl_FuncionesBD.TblDetalleDocumentosInsertar(Strsql, 1, msg, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, obj_variables_globales)






		'Pasa los costos

		Strsql = "SELECT TblSaldosInv.IntEmpresa" & vbCrLf
		Strsql += ",'0' " & vbCrLf
		Strsql += "," & StrDoc & vbCrLf
		Strsql += ",Ltrim(Rtrim(TblSaldosInv.StrProducto))" & vbCrLf

		If PCostoXLote = 1 Then
			Strsql += ",TblSaldosInv.StrLote" & vbCrLf
		Else
			Strsql += ",'0' " & vbCrLf
		End If

		Strsql += ",'0' " & vbCrLf
		Strsql += ",'0' " & vbCrLf

		If IntCostoxBodega = 1 Then
			Strsql += ",TblSaldosInv.IntBodega" & vbCrLf
		Else
			Strsql += ",'0' " & vbCrLf
		End If

		Strsql += ",'1' " & vbCrLf
		Strsql += ",'0' " & vbCrLf
		Strsql += ",'0' " & vbCrLf
		Strsql += ",'0' " & vbCrLf

		Strsql += ",Round(TblSaldosInv.IntCantidadFinal," & DecimalesCantidad & ")" & vbCrLf
		Strsql += ",Round(TblSaldosInv.IntCantidadFinal," & DecimalesCantidad & ")" & vbCrLf
		Strsql += ",TblProductos.StrUnidad" & vbCrLf
		Strsql += ",1" & vbCrLf
		Strsql += ",Round(TblSaldosInv.IntValorFinal," & DecimalesValorAdmDet1 & ")" & vbCrLf
		Strsql += ",Round(TblSaldosInv.IntValorTotalFinal," & DecimalesValorAdmDet1 & ")" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		'Strsql += ",Round(TblSaldosInv.IntValorFinal," & Cl_VariablesGlobales.DecimalesValorAdmDet1 & ")" & vbCrLf
		Strsql += ",Round(TblSaldosInv.IntValorTotalFinal," & DecimalesValorAdmDet1 & ")" & vbCrLf
		Strsql += ",Round(TblSaldosInv.IntValorFinal," & DecimalesValorAdmDet1 & ")" & vbCrLf
		Strsql += ",'0' " & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",0" & vbCrLf
		Strsql += ",Round(TblSaldosInv.IntCantidadFinal," & DecimalesCantidad & ")" & vbCrLf
		Strsql += ",Round(TblSaldosInv.IntCantidadFinal," & DecimalesCantidad & ")" & vbCrLf
		Strsql += ",Round(TblSaldosInv.IntValorFinal," & DecimalesValorAdmDet1 & ")" & vbCrLf
		Strsql += ",Round(TblSaldosInv.IntValorFinal," & DecimalesValorAdmDet1 & ")" & vbCrLf
		Strsql += ",'" & Now.Date & "'" & vbCrLf
		Strsql += ",'" & Now.Date & "'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += "FROM QrySaldosInvCosto as TblSaldosInv" & vbCrLf
		Strsql += "INNER JOIN TblProductos ON  TblSaldosInv.StrProducto = TblProductos.StrIdProducto" & vbCrLf
		Strsql += "Where TblSaldosInv.intEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "AND TblSaldosInv.IntAno = " & AnoAnt & vbCrLf
		Strsql += "AND TblSaldosInv.intperiodo = " & PeriodoAnt & vbCrLf
		Strsql += "And TblProductos.IntKardex = 1" & vbCrLf
		'Strsql += "And TblProductos.IntVigente = 1" & vbCrLf

		If Cl_FuncionesBD.GetEmpresaCampoByte("IntSaldoCero", obj_variables_globales) = 1 Then
		Else
			Strsql += "And TblSaldosInv.IntCantidadFinal <> 0 " & vbCrLf
		End If

		Strsql += "GROUP BY TblSaldosInv.IntEmpresa, TblSaldosInv.StrProducto,TblProductos.strunidad,  TblSaldosInv.IntCantidadFinal, TblSaldosInv.IntValorFinal, TblSaldosInv.IntValorTotalFinal,  TblSaldosInv.IntAno, TblSaldosInv.IntPeriodo" & vbCrLf
		If PCostoXLote = 1 Then
			Strsql += ",TblSaldosInv.StrLote"
		End If

		If IntCostoxBodega = 1 Then
			Strsql += ",TblSaldosInv.IntBodega"
		End If

		Cl_FuncionesBD.TblDetalleDocumentosInsertar(Strsql, 1, msg, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, obj_variables_globales)


		If HabTg Then
			Cl_FuncionesBD.ActivaTrigger("TblDocumentos", obj_variables_globales)
			Cl_FuncionesBD.ActivaTrigger("TblDetalleDocumentos", obj_variables_globales)
		End If

	End Sub


	''' <summary>
	''' ???
	''' </summary>
	''' <param name="PintAno">Año</param>
	''' <param name="PintPeriodo">Período</param>
	''' <param name="PProducto">Producto</param>
	''' <param name="POrigen">??? Byte 0: Todos, 1: Producto Doc, 2: Documento</param>
	''' <param name="pbytfecha">Fecha</param>
	''' <param name="PdatFecha">Fecha</param>
	''' <param name="PstrTransaccion">Transacción</param>
	''' <param name="PintDocumento">Documento</param>
	''' <param name="Pbarra">True o False</param>
	''' <param name="PCostoXLote">CostoLote</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_FuncionesBD
	'''    CargarSaldoAnterior
	''' </see></remarks>

	Public Sub CargarMovimiento(ByVal PintAno As Integer, ByVal PintPeriodo As Integer, ByVal PProducto As String, ByVal POrigen As Byte, ByVal pbytfecha As Byte, ByVal PdatFecha As Date, ByVal PstrTransaccion As String, ByVal PintDocumento As Long, ByVal Pbarra As Boolean, PCostoXLote As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim PstrProducto As String = ""
		Dim Pdocumento As Long
		Dim PstrLote As String = ""
		Dim PStrBodega As String = ""


		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim IntCostoxBodega As Byte = Cl_VariablesGlobales.CostoXBodega

		If Not IsNothing(obj_variables_globales) Then
			Cmd.CerrarConexionSQL(obj_variables_globales)
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)

			EmpresaActual = obj_variables_globales.EmpresaActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			IntCostoxBodega = obj_variables_globales.IntCostoxBodega
		End If

		Dim Lector As New DataTable

		Dim Strsql As String
		Try

			'If Pbarra Then
			'	If Not IsNothing(obj_variables_globales) Then
			'		obj_variables_globales.BarraProgresoMensaje1 = "Procesando Movimiento"
			'	Else
			'		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Procesando Movimiento"
			'	End If
			'End If

			Strsql = "Select TblDetalleDocumentos.IntEmpresa as Empresa" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntTransaccion as Transaccion" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntDocumento as Documento" & vbCrLf
			Strsql += ",TblDetalleDocumentos.StrProducto as Producto" & vbCrLf
			Strsql += ",TblDetalleDocumentos.StrLote as Lote" & vbCrLf
			Strsql += ",TblDetalleDocumentos.StrTalla as Talla" & vbCrLf
			Strsql += ",TblDetalleDocumentos.StrColor as Color" & vbCrLf

			Strsql += ",TblDetalleDocumentos.IntBodega as Bodega" & vbCrLf
			Strsql += ",TblDetalleDocumentos.StrSerie as Serie" & vbCrLf
			Strsql += ",TblDetalleDocumentos.StrSerie1 as Serie1" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntSaldoI as SaldoI" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntVUSaldoI  as VuSaldoI" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntSaldoF as SaldoF" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntVUSaldoF  as VuSaldoF" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntValorCosto as ValorCosto" & vbCrLf
			Strsql += ",TblDetalleDocumentos.intCostoAgregado as CostoAgregado" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntCantidad as Cantidad" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntFactor as Factor" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntValorUnitario as ValorUnitario" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntValorUnitarioW as ValorUnitarioW" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntValorDescuento as ValorDescuento" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntValorIva as ValorIva" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntVrImpuesto1 as ValorImpuesto1" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntId as IntId" & vbCrLf
			Strsql += ",TblDocumentos.DatFecha as Fecha" & vbCrLf
			Strsql += ",TblTransacciones.IntTipoCosteo as TipoCosteo" & vbCrLf
			Strsql += ",TblTransacciones.IntTipoTransaccion as TipoTr" & vbCrLf
			Strsql += ",TblTransacciones.IntIvaIncluido as IvaIncluido" & vbCrLf
			'Strsql += ",TblDocumentos.IntIvaIncluido as IvaIncluido" & vbCrLf
			Strsql += ",TblTransacciones.IntIvaEnCosto as IvaEnCosto" & vbCrLf
			Strsql += ",TblTransacciones.IntImpuesto2Costo as Impuesto2Costo" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntVrImpuesto2 as VrImpuesto2" & vbCrLf

			Strsql += "FROM QryDetalleDocumentosCosto as TblDetalleDocumentos" & vbCrLf
			Strsql += "INNER JOIN TblDocumentos ON  TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa AND  TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion AND  TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
			Strsql += "INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa AND  TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
			Strsql += "INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
			Strsql += "Where TblDetalleDocumentos.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And TblDocumentos.IntAno = " & PintAno & vbCrLf
			Strsql += "And TblDocumentos.IntPeriodo = " & PintPeriodo & vbCrLf
			If pbytfecha = 1 Then
				Strsql += "And TblDocumentos.datfecha >= '" & PdatFecha & "'" & vbCrLf
			End If

			Strsql += "And TblProductos.IntKardex = 1" & vbCrLf
			'Strsql += "And TblProductos.IntVigente = 1" & vbCrLf
			Strsql += "And TblProductos.StrIdProducto <> '0'" & vbCrLf
			'Strsql += "And TblDetalleDocumentos.IntGratis <>  1 " & vbCrLf
			Select Case POrigen
				Case 0
				Case 1
					Strsql += "And TblDetalleDocumentos.StrProducto = '" & PProducto & "'" & vbCrLf
					Strsql += "AND TblDocumentos.DatFecha >= '" & PdatFecha & "'" & vbCrLf

				Case 2
					'Strsql += "And cast(StrIdProducto as varchar) + '-' + cast(TblDetalleDocumentos.IntBodega as varchar) + '-' + cast(TblDetalleDocumentos.StrLote as varchar)" & vbCrLf
					Strsql += "And cast(TblDetalleDocumentos.StrProducto as varchar) + '-' + cast(TblDetalleDocumentos.IntBodega as varchar) " & vbCrLf
					Strsql += "in (select "
					'Strsql += "cast(StrProducto as varchar) + '-' + cast(TblDetalleDocumentos.IntBodega as varchar) + '-' + cast(TblDetalleDocumentos.StrLote as varchar)" & vbCrLf
					Strsql += "cast(StrProducto as varchar) + '-' + cast(TblDetalleDocumentos.IntBodega as varchar)" & vbCrLf
					Strsql += "From tbldetalleDocumentos " & vbCrLf
					Strsql += "WHERE TblDetalleDocumentos.IntEmpresa = " & EmpresaActual & vbCrLf
					Strsql += "AND TblDetalleDocumentos.IntTransaccion = '" & PstrTransaccion & "'" & vbCrLf
					Strsql += "AND TblDetalleDocumentos.IntDocumento = " & PintDocumento & vbCrLf
					Strsql += ")" & vbCrLf
					Strsql += "AND TblDocumentos.DatFecha >= '" & PdatFecha & "'" & vbCrLf




			End Select

			Strsql += Cl_FuncionesBD.GetOrdenKardex(True, False, obj_variables_globales) & vbCrLf

			MIntCantidadIni = 0
			MIntVrUnitarioIni1 = 0
			MIntCantidadF = 0
			MIntCantidadE = 0
			MIntCantidadS = 0
			MintValorF1 = 0
			MintValorTotalI = 0
			Mintorden = 1



			Dim SqlUpdate1 As String
			Cmd = New Cl_EjecutarSQL(1)
			If Not IsNothing(obj_variables_globales) Then
				Cmd.CerrarConexionSQL(obj_variables_globales)
				Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			End If

			Cmd.da.UpdateCommand = Cmd.SqlUpdate

			Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Empresa", SqlDbType.SmallInt, 40, "Empresa"))
			Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Transaccion", SqlDbType.NVarChar, 50, "Transaccion"))
			Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Documento", SqlDbType.Int, 40, "Documento"))
			Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Producto", SqlDbType.NVarChar, 50, "Producto"))
			Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Lote", SqlDbType.NVarChar, 50, "Lote"))
			Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Talla", SqlDbType.NVarChar, 50, "Talla"))
			Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Color", SqlDbType.NVarChar, 50, "Color"))
			Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Bodega", SqlDbType.NVarChar, 50, "Bodega"))
			Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Serie", SqlDbType.NVarChar, 100, "Serie"))
			Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Serie1", SqlDbType.NVarChar, 50, "Serie1"))
			Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Id", SqlDbType.Int, 40, "IntId"))
			Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@SaldoI", SqlDbType.Decimal, 40, ParameterDirection.InputOutput, False, 17, 5, "SaldoI", DataRowVersion.Current, ""))
			Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@VuSaldoI", SqlDbType.Decimal, 40, ParameterDirection.InputOutput, False, 17, 5, "VuSaldoI", DataRowVersion.Current, ""))
			Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@SaldoF", SqlDbType.Decimal, 40, ParameterDirection.InputOutput, False, 17, 5, "SaldoF", DataRowVersion.Current, ""))
			Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@VuSaldoF", SqlDbType.Decimal, 40, ParameterDirection.InputOutput, False, 17, 5, "VuSaldoF", DataRowVersion.Current, ""))
			Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@ValorCosto", SqlDbType.Decimal, 40, ParameterDirection.InputOutput, False, 17, 5, "ValorCosto", DataRowVersion.Current, ""))
			'Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@Cantidad", SqlDbType.Decimal, 40, ParameterDirection.InputOutput, False, 17, 5, "Cantidad", DataRowVersion.Current, ""))
			Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@ValorUnitarioW", SqlDbType.Decimal, 40, ParameterDirection.InputOutput, False, 17, 5, "ValorUnitarioW", DataRowVersion.Current, ""))


			SqlUpdate1 = "Update TblDetalleDocumentos " & vbCrLf
			' SqlUpdate1 += "Set IntCantidad = @Cantidad" & vbCrLf
			SqlUpdate1 += "Set  IntSaldoI = @SaldoI" & vbCrLf
			SqlUpdate1 += ",IntSaldoF = @SaldoF" & vbCrLf
			SqlUpdate1 += ",IntVuSaldoI = @VuSaldoI" & vbCrLf
			SqlUpdate1 += ",IntVuSaldoF = @VuSaldoF" & vbCrLf
			SqlUpdate1 += ",IntValorCosto = @ValorCosto" & vbCrLf
			SqlUpdate1 += ",IntValorUnitarioW = @ValorUnitarioW" & vbCrLf

			'SqlUpdate1 += "Where IntId=@Id" & vbCrLf

			SqlUpdate1 += "Where IntEmpresa=@Empresa" & vbCrLf
			SqlUpdate1 += "And IntTransaccion=@Transaccion" & vbCrLf
			SqlUpdate1 += "And IntDocumento=@Documento" & vbCrLf
			SqlUpdate1 += "And StrProducto=@Producto" & vbCrLf
			SqlUpdate1 += "And StrLote=@Lote" & vbCrLf
			SqlUpdate1 += "And StrTalla=@Talla" & vbCrLf
			SqlUpdate1 += "And StrColor=@Color" & vbCrLf
			SqlUpdate1 += "And IntBodega=@Bodega" & vbCrLf
			SqlUpdate1 += "And StrSerie=@Serie" & vbCrLf
			SqlUpdate1 += "And StrSerie1=@Serie1" & vbCrLf
			Cmd.SqlUpdate.CommandText = SqlUpdate1

			PstrProducto = ""

			Lector = New DataTable
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1", True, obj_variables_globales).Tables("TB1")

			Dim J As Integer
			Dim Producto As String
			Dim Bodega As String
			Dim Lote As String
			Dim Id As Long
			Dim SaldoI1 As Decimal
			Dim VUSaldoI As Decimal
			Dim Contador As Integer
			Dim Cambia As Boolean
			Dim CambiaPro As Boolean
			Dim CambiaBod As Boolean
			Dim CambiaLote1a As Boolean
			J = 0
			Cmd.ds.AcceptChanges()
			Negativos = False
			For J = 0 To Lector.Rows.Count - 1

				Try
					Producto = Lector.Rows(J)("Producto")
					If PCostoXLote = 1 Then
						Lote = Lector.Rows(J)("Lote")
					End If
					Lote = Lector.Rows(J)("Lote")
					If IntCostoxBodega = 1 Then
						Bodega = Lector.Rows(J)("Bodega")
					End If
					'If Producto = "PTN012208" Then
					'Producto = Producto
					'End If


					Try
						SaldoI1 = Lector.Rows(J)("SaldoI")
					Catch ex As Exception
						SaldoI1 = 0
					End Try

					Try
						VUSaldoI = Lector.Rows(J)("VUSaldoI")
					Catch ex As Exception
						VUSaldoI = 0
					End Try

					Try
						Id = Lector.Rows(J)("IntId")
					Catch ex As Exception
					End Try

					Cambia = False
					CambiaPro = False
					CambiaBod = False
					CambiaLote1a = False
					If UCase(PstrProducto) <> UCase(Producto) Then
						CambiaPro = True
					End If
					If IntCostoxBodega = 1 Then

						If UCase(PStrBodega) <> UCase(Bodega) Then
							CambiaBod = True
						End If
					End If
					If PCostoXLote Then
						If Trim(UCase(PstrLote)) <> Trim(UCase(Lote)) Then
							CambiaLote1a = True
						End If
					End If
					If CambiaPro Or CambiaLote1a Or CambiaBod Then
						Cambia = True
					End If
					If Cambia Then
						If Lector.Rows(J)("Transaccion") <> "0" Then
							SaldoI1 = 0
							VUSaldoI = 0
							If POrigen <> 0 Then
								'CargarSaldoAnterior(Id, PintAno, PintPeriodo, PstrTransaccion, PintDocumento, Lector.Rows(J)("Fecha"), Producto, Lector.Rows(J)("Bodega"), Lector.Rows(J)("Lote"), SaldoI1, VUSaldoI)
								CargarSaldoAnterior(Id, PintAno, PintPeriodo, PstrTransaccion, PintDocumento, Lector.Rows(J)("Fecha"), Producto, Bodega, SaldoI1, VUSaldoI, Lector.Rows(J)("Lote"), obj_variables_globales)
								Contador = Contador + 1
							End If



						End If
						MIntCantidadIni = SaldoI1
						MIntVrUnitarioIni1 = VUSaldoI
						MIntCantidadF = 0
						MIntCantidadE = 0
						MIntCantidadS = 0
						MintValorF1 = 0
						MintValorTotalI = 0
					Else
						SaldoI1 = MIntCantidadF
						VUSaldoI = MintValorF1
						IntTSaldoI = MintValorTotalI

					End If
					Pdocumento = (Lector.Rows(J)("Documento"))
					PstrProducto = Lector.Rows(J)("Producto")
					PstrLote = Lector.Rows(J)("Lote")
					If IntCostoxBodega = 1 Then
						PStrBodega = Lector.Rows(J)("Bodega")
					End If



					Try
						If Lector.Rows(J)("SaldoI") <> SaldoI1 Then
							Lector.Rows(J)("SaldoI") = SaldoI1
						End If
					Catch ex As Exception
						Lector.Rows(J)("SaldoI") = SaldoI1
					End Try



					'ojo
					'If CDbl(Lector.Rows(J)("SaldoI")) < 0 Then
					'VUSaldoI = 0
					'End If
					Try
						If Lector.Rows(J)("VUSaldoI") <> VUSaldoI Then
							Lector.Rows(J)("VUSaldoI") = VUSaldoI
						End If
					Catch ex As Exception
						Lector.Rows(J)("VUSaldoI") = VUSaldoI
					End Try

					' End If


					GrabarSaldoInicial(Lector, J, obj_variables_globales)
				Catch ex As Exception

				End Try

			Next J
			'GrabarSaldoInicial(Lector, J)

			If Lector.Rows.Count > 0 Then
				'MessageBox.Show(Contador)
				'Call GrabarSaldo(PintAno, PintPeriodo, PstrProducto, PstrLote, PIntBodega)


				' AddHandler Cmd.ds.Tables(0).RowChanged, AddressOf Row_Changed
				'Dim i As Integer
				Try


					Dim changesDataSet As DataSet
					changesDataSet = Cmd.ds.GetChanges()
					'Cl_VariablesGlobales.BarraProgresoMensaje1 = "Actualizando " & changesDataSet.Tables(0).Rows.Count & " Registros"
					'MessageBox.Show(changesDataSet.Tables(0).Rows.Count)


				Catch ex As Exception

				End Try
				'Message.Show(Cmd.ds.Tables(0).Rows.Count)
				'Cmd.ds.WriteXml("c:\Tmp\datos.xml")

				If Cmd.ds.HasChanges Then
					'753829 - se agrega que muestre o no el mensaje
					Cmd.ActualizarDatosVariasTablas(20, Pbarra, obj_variables_globales)
					'Cmd.ActualizarDatosVariasTablas(True, True, True)

					'Dim FrmMensaje As New FrmMensajeErrorGrid
					'FrmMensaje.dt = Cmd.ds.GetChanges.Tables(0)
					'FrmMensaje.ShowDialog()



				End If
			End If
		Catch ex As Exception
			'Cl_Funciones.DesplegarError(ex, "", obj_variables_globales)
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try
		Cmd = Nothing
		Lector = Nothing


	End Sub

	''' <summary>
	''' Carga saldos iniciales de inventario del período anterior
	''' </summary>
	''' <param name="PId">Id</param>
	''' <param name="PAno">Año</param>
	''' <param name="PPeriodo">Período</param>
	''' <param name="PTransaccion">!!!</param>
	''' <param name="PDocumento">!!!</param>
	''' <param name="PFecha">!!!</param>
	''' <param name="PProducto">Producto</param>
	''' <param name="PBodega">Bodega</param>
	''' <param name="SaldoI">Saldo inicial</param>
	''' <param name="VUSaldoI">Saldo inicial valor unitario</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Private Sub CargarSaldoAnterior(ByVal PId As Long, ByVal PAno As Integer, ByVal PPeriodo As Integer, ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PFecha As Date, ByVal PProducto As String, ByVal PBodega As String, ByRef SaldoI As Decimal, ByRef VUSaldoI As Decimal, ByVal PLote As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim Cmd1 As New Cl_EjecutarSQL(1)
		If Not IsNothing(obj_variables_globales) Then
			Cmd1.CerrarConexionSQL()
			Cmd1 = New Cl_EjecutarSQL(obj_variables_globales)
		End If

		Dim Lector As New DataTable
		Dim Strsql As String
		Try

			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			Dim IntCostoxLote As Byte = Cl_VariablesGlobales.IntCostoxLote
			Dim DecimalesCantidad As Byte = Cl_VariablesGlobales.DecimalesCantidad
			Dim DecimalesValorAdmDet1 As Byte = Cl_VariablesGlobales.DecimalesValorAdmDet1
			Dim IntCostoxBodega As Byte = Cl_VariablesGlobales.CostoXBodega

			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
				IntCostoxLote = obj_variables_globales.IntCostoxLote
				DecimalesCantidad = obj_variables_globales.DecimalesCantidad
				DecimalesValorAdmDet1 = obj_variables_globales.DecimalesValorAdmDet1
				IntCostoxBodega = obj_variables_globales.IntCostoxBodega
			End If

			Strsql = "Select  TblDetalleDocumentos.IntEmpresa as Empresa" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntTransaccion as Transaccion" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntDocumento as Documento" & vbCrLf
			Strsql += ",TblDetalleDocumentos.StrProducto as Producto" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntBodega as Bodega" & vbCrLf
			Strsql += ",TblDetalleDocumentos.StrLote as Lote" & vbCrLf
			Strsql += ",TblDetalleDocumentos.StrSerie as Serie" & vbCrLf
			Strsql += ",TblDetalleDocumentos.StrSerie1 as Serie1" & vbCrLf

			Strsql += ",TblDetalleDocumentos.IntSaldoI as SaldoI" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntVUSaldoI  as VuSaldoI" & vbCrLf
			Strsql += ",isnull(TblDetalleDocumentos.IntSaldoF,0) as SaldoF" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntVUSaldoF  as VuSaldoF" & vbCrLf
			Strsql += ",TblDetalleDocumentos.IntId  as IntId" & vbCrLf
			'Strsql += "FROM TblDetalleDocumentos" & vbCrLf
			Strsql += "FROM QryDetalleDocumentosCosto as TblDetalleDocumentos" & vbCrLf

			Strsql += "INNER JOIN TblDocumentos ON  TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa AND  TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion AND  TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
			Strsql += "INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa AND  TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
			Strsql += "INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
			'Strsql += "INNER JOIN TblIvas ON TblProductos.IntIva = TblIvas.IntIdIva" & vbCrLf

			Strsql += "Where TblDetalleDocumentos.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And TblDocumentos.IntAno = " & PAno & vbCrLf
			Strsql += "And TblDocumentos.IntPeriodo = " & PPeriodo & vbCrLf
			Strsql += "And TblProductos.IntKardex = 1" & vbCrLf
			Strsql += "And TblProductos.IntVigente = 1" & vbCrLf
			Strsql += "And TblProductos.StrIdProducto <> '0'" & vbCrLf
			Strsql += "And TblDetalleDocumentos.StrProducto = '" & PProducto & "'" & vbCrLf
			'Strsql += "And TblDetalleDocumentos.IntBodega = '" & PBodega & "'" & vbCrLf
			If IntCostoxBodega = 1 Then
				Strsql += "And TblDetalleDocumentos.IntBodega = '" & PBodega & "'" & vbCrLf
			End If
			If IntCostoxLote Then
				Strsql += "And TblDetalleDocumentos.Strlote = '" & PLote & "'" & vbCrLf
			End If


			Strsql += Cl_FuncionesBD.GetOrdenKardex(True, False, obj_variables_globales) & vbCrLf

			Lector = New DataTable
			Lector = Cmd1.SelectSqlDataSet(Strsql, "TB1", True, obj_variables_globales).Tables("TB1")

			Dim Posicion As Integer
			Dim j As Integer
			Dim Sw1 As Integer
			j = 0
			'Do While J > 0 And Sw1 = 0
			Do While Sw1 = 0 And j < Lector.Rows.Count
				If PId = Lector.Rows(j)("IntId") Then
					Sw1 = 1
					Posicion = j - 1
				End If
				j = j + 1

			Loop

			'If PId = Lector.Rows(0)("IntId") Then
			'    Sw1 = 1
			'End If






			Try


				SaldoI = Lector.Rows(Posicion)("SaldoF")
			Catch ex As Exception
				SaldoI = 0
			End Try

			Try
				VUSaldoI = Lector.Rows(Posicion)("VUSaldoF")
			Catch ex As Exception
				VUSaldoI = 0
			End Try


			SaldoI = Math.Round(SaldoI, DecimalesCantidad)
			VUSaldoI = Math.Round(VUSaldoI, DecimalesValorAdmDet1)


			'Next




		Catch ex As Exception

		End Try
	End Sub



	''' <summary>
	''' Graba saldo inicial de inventarios
	''' </summary>
	''' <param name="Lector">DataTable</param>
	''' <param name="Fila">Fila</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_FuncionesForms.MensajeCritico
	'''    Cl_Funciones.DesplegarError
	''' </see></remarks>
	Private Sub GrabarSaldoInicial(ByRef Lector As DataTable, ByVal Fila As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Empresa As Integer
		Dim Transaccion As String
		Dim Documento As Long
		Dim Producto As String
		Dim Bodega As String
		Dim Lote As String
		Dim Serie As String
		Dim Serie1 As String
		Dim SaldoI As Decimal
		Dim VuSaldoI As Decimal
		Dim Entradas As Decimal
		Dim VuEntradas As Decimal
		Dim Salidas As Decimal
		Dim VuSalidas As Decimal
		Dim SaldoF As Decimal
		Dim VuSaldoF As Decimal
		Dim ValorCosto As Decimal

		Dim CostoAgregado As Decimal
		Dim Cantidad As Decimal
		'Dim CantidadDoc As Double
		Dim Factor As Double
		Dim ValorUnitario As Decimal
		Dim ValorUnitarioW As Decimal
		Dim ValorDescuento As Decimal
		Dim ValorIva As Double
		Dim ValorImpuesto1 As Double
		Dim ValorImpuesto2 As Double
		Dim Fecha As Date
		Dim TipoCosteo As Double
		Dim TipoTr As Double
		Dim IvaEnCosto As Byte
		Dim Imp2EnCosto As Boolean
		Dim IvaIncluido As Boolean


		Dim DecimalesCantidad As Byte = Cl_VariablesGlobales.DecimalesCantidad
		Dim DecimalesValorAdmDet1 As Byte = Cl_VariablesGlobales.DecimalesValorAdmDet1
		Dim IncluyeDescuentoEnCosto As Byte = Cl_VariablesGlobales.IncluyeDescuentoEnCosto
		Dim IntCostoSaldoNegativo As Byte = Cl_VariablesGlobales.IntCostoSaldoNegativo
		Dim ValuacionInventario As Byte = Cl_VariablesGlobales.ValuacionInventario
		Dim IntCostoxBodega As Byte = Cl_VariablesGlobales.CostoXBodega

		If Not IsNothing(obj_variables_globales) Then
			DecimalesCantidad = obj_variables_globales.DecimalesCantidad
			DecimalesValorAdmDet1 = obj_variables_globales.DecimalesValorAdmDet1
			IncluyeDescuentoEnCosto = obj_variables_globales.IncluyeDescuentoEnCosto
			IntCostoSaldoNegativo = obj_variables_globales.IntCostoSaldoNegativo
			ValuacionInventario = obj_variables_globales.ValuacionInventario
			IntCostoxBodega = obj_variables_globales.IntCostoxBodega
		End If


		Dim MintDecimalesKCant1 As Byte = DecimalesCantidad
		Dim MintDecimalesKVal1 As Byte = DecimalesValorAdmDet1
		'Dim IvaPorcentaje As Double
		Try
			Empresa = Lector.Rows(Fila)("Empresa")
			Transaccion = Lector.Rows(Fila)("Transaccion")
			Documento = Lector.Rows(Fila)("Documento")
			'If Documento = 2 Then
			'    Documento = Documento
			'End If
			'If Documento = 3 Then
			'    Documento = Documento
			'End If

			Producto = Lector.Rows(Fila)("Producto")
			If IntCostoxBodega = 1 Then
				Bodega = Lector.Rows(Fila)("Bodega")
			End If
			Lote = Lector.Rows(Fila)("Lote")
			Serie = Lector.Rows(Fila)("Serie")
			Serie1 = Lector.Rows(Fila)("Serie1")
			Try
				SaldoI = Lector.Rows(Fila)("SaldoI")
			Catch ex As Exception
				SaldoI = 0
			End Try

			Try
				VuSaldoI = Lector.Rows(Fila)("VuSaldoI")
			Catch ex As Exception
				VuSaldoI = 0
			End Try

			Try
				SaldoF = Lector.Rows(Fila)("SaldoF")
			Catch ex As Exception
				SaldoF = 0
				Lector.Rows(Fila)("SaldoF") = SaldoF
			End Try
			Try
				VuSaldoF = Lector.Rows(Fila)("VuSaldoF")
			Catch ex As Exception
				VuSaldoF = 0
				Lector.Rows(Fila)("VuSaldoF") = VuSaldoF
			End Try





			ValorCosto = Lector.Rows(Fila)("ValorCosto")
			CostoAgregado = Lector.Rows(Fila)("CostoAgregado")
			Cantidad = Lector.Rows(Fila)("Cantidad")
			'CantidadDoc = Lector.Rows(Fila)("CantidadDoc")
			Factor = Lector.Rows(Fila)("Factor")
			ValorUnitario = Lector.Rows(Fila)("ValorUnitario")
			ValorUnitarioW = Lector.Rows(Fila)("ValorUnitarioW")
			ValorDescuento = Lector.Rows(Fila)("ValorDescuento")
			ValorIva = Lector.Rows(Fila)("ValorIva")
			ValorImpuesto1 = Lector.Rows(Fila)("ValorImpuesto1")
			ValorImpuesto2 = Lector.Rows(Fila)("VrImpuesto2")
			Fecha = Lector.Rows(Fila)("Fecha")
			TipoCosteo = Lector.Rows(Fila)("TipoCosteo")
			TipoTr = Lector.Rows(Fila)("TipoTr")
			IvaEnCosto = Lector.Rows(Fila)("IvaEnCosto")
			IvaIncluido = Lector.Rows(Fila)("IvaIncluido")
			Imp2EnCosto = Lector.Rows(Fila)("Impuesto2Costo")


			Try


				'Cantidad = CantidadDoc * Factor
				'If Cantidad <> 0 Then
				'    ValorUnitarioW = Math.Round(ValorCosto / Cantidad, Cl_VariablesGlobales.MintDecimalesKVal)
				'End If
				ValorUnitarioW = VuSaldoI



				If TipoCosteo = 1 Then
					ValorUnitarioW = ValorUnitario
					If IvaIncluido Then
						If Cantidad <> 0 Then
							ValorUnitarioW = ValorUnitario - ((ValorIva + ValorImpuesto1) / Cantidad)
						Else
							ValorUnitarioW = 0
						End If
					End If
				End If

				If Len(Lote) = 0 Then
					Lote = 0
				End If




				Select Case TipoTr
					Case 0 'Saldo Inicial
						SaldoI = Cantidad
						VuSaldoI = ValorUnitario
						Entradas = 0
						Salidas = 0
						VuEntradas = 0
						VuSalidas = 0
					Case 1 ' Entradas
						Salidas = 0
						VuSalidas = 0
						Entradas = Cantidad
						'se valida el tipo de costeo
						Select Case TipoCosteo
							'Valor Documento
							Case 1
								If Cantidad <> 0 Then
									VuEntradas = ValorUnitarioW + CostoAgregado / Cantidad
									If IncluyeDescuentoEnCosto = 1 Then
										'If Cl_FuncionesBD.GetEmpresaCampoByte("intincluyedescuentoencosto") = 1 Then
										VuEntradas = VuEntradas - (ValorDescuento / Cantidad)
									End If
									If IvaEnCosto = 1 Then
										VuEntradas = VuEntradas + ((ValorIva + ValorImpuesto1) / Cantidad)
									End If

									If Imp2EnCosto = True Then
										VuEntradas = VuEntradas + (ValorImpuesto2 / Cantidad)
									End If

								End If
								'costo
							Case 2

								VuEntradas = ValorUnitarioW

								'Valor Costo o Costo Doc Referencia
							Case 3, 4
								If Cantidad <> 0 Then
									VuEntradas = ValorCosto / Cantidad
								Else
									VuEntradas = ValorCosto
								End If

						End Select






						VuEntradas = VuEntradas
						ValorUnitarioW = VuEntradas
					Case 4, 20
						Entradas = 0
						VuEntradas = 0
						Salidas = Lector.Rows(Fila)("Cantidad")
						If TipoCosteo = 1 Then
							VuSalidas = ValorUnitarioW
						End If

				End Select









				MIntCantidadE = MIntCantidadE + Entradas
				MIntCantidadS = MIntCantidadS + Salidas
				IntTSaldoI = VuSaldoI * SaldoI
				IntTEntradas = VuEntradas * Entradas
				IntTSalidas = VuSalidas * Salidas
				IntTSaldoF = VuSaldoF * SaldoF




				If TipoCosteo = 2 Or (MIntCantidadS > 0 And TipoTr = 4) Then
					If Salidas <> 0 Then
						' ojo no todas las salidas con costo
						If TipoCosteo = 2 Then
							VuSalidas = VuSaldoI
						End If
						IntTSalidas = VuSalidas * Salidas
					Else
						VuSalidas = 0
						IntTSalidas = 0
					End If
					If Entradas <> 0 Then
						VuEntradas = VuSaldoI
						IntTEntradas = VuEntradas * Entradas

					Else
						VuEntradas = 0
						IntTEntradas = 0
					End If
				End If



				If SaldoI = 0 Then
					IntTSaldoI = 0
				End If

				SaldoF = SaldoI + Entradas - Salidas
				MIntCantidadF = SaldoF
				IntTSaldoF = IntTSaldoI + IntTEntradas - IntTSalidas
				MintValorTotalI = IntTSaldoF

				If MIntCantidadF > 0 Then

					VuSaldoF = Val(Math.Abs(MintValorTotalI / MIntCantidadF))
				Else


					VuSaldoF = Math.Abs(VuSaldoI)
					Negativos = True

					' ojo
					'Se pone el nuevo parametro para que no lleve a 0 el valor del costo
					If MIntCantidadF < 0 And IntCostoSaldoNegativo = 0 Then
						IntTSaldoF = 0
						VuSaldoF = 0
					End If


				End If

				' Ojo para ultimo costo

				'If Cl_FuncionesBD.GetEmpresaCampoByte("intValuacioninventario") = 1 Then
				If ValuacionInventario = 1 Then
					If Entradas <> 0 Then

						VuSaldoF = VuEntradas
					End If
				End If




				IntTSaldoF = SaldoF * VuSaldoF


				MIntCantidadF = SaldoF

				MintValorF1 = VuSaldoF


				MintValorTotalI = IntTSaldoF
				If TipoCosteo = 1 Then
					ValorCosto = Cantidad * ValorUnitarioW

				End If
				If TipoCosteo = 2 Then
					ValorCosto = MintValorF1 * Cantidad
				End If

			Catch ex As Exception

			End Try





			'If Lector.Rows(Fila)("Lote") <> Lote Then
			'Lector.Rows(Fila)("Lote") = Lote
			'End If

			'If Lector.Rows(Fila)("Entradas") <> Entradas Then
			'    Lector.Rows(Fila)("Entradas") = Entradas
			'End If
			'If Lector.Rows(Fila)("VuEntradas") <> VuEntradas Then
			'Lector.Rows(Fila)("VuEntradas") = VuEntradas
			'End If
			'If Lector.Rows(Fila)("Salidas") <> Salidas Then
			'    Lector.Rows(Fila)("Salidas") = Salidas
			'End If
			'If Lector.Rows(Fila)("VuSalidas") <> VuSalidas Then
			'Lector.Rows(Fila)("VuSalidas") = VuSalidas
			'End If
			MIntCantidadF = Math.Round(MIntCantidadF, DecimalesCantidad)
			Cantidad = Math.Round(Cantidad, DecimalesCantidad)
			SaldoI = Math.Round(SaldoI, DecimalesCantidad)
			SaldoF = Math.Round(SaldoF, DecimalesCantidad)

			MintValorF1 = Math.Round(MintValorF1, DecimalesValorAdmDet1)
			VuSaldoI = Math.Round(VuSaldoI, DecimalesValorAdmDet1)
			VuSaldoF = Math.Round(VuSaldoF, DecimalesValorAdmDet1)
			ValorCosto = Math.Round(ValorCosto, DecimalesValorAdmDet1, MidpointRounding.AwayFromZero)
			ValorUnitarioW = Math.Round(ValorUnitarioW, DecimalesValorAdmDet1)
			'ValorDescuento1 = Math.Round(ValorDescuento1, Cl_VariablesGlobales.DecimalesValor)

			If Lector.Rows(Fila)("SaldoI") <> SaldoI Then
				Lector.Rows(Fila)("SaldoI") = SaldoI
			End If
			If Lector.Rows(Fila)("VuSaldoI") <> VuSaldoI Then
				Lector.Rows(Fila)("VuSaldoI") = VuSaldoI
			End If

			If Lector.Rows(Fila)("SaldoF") <> SaldoF Then
				Lector.Rows(Fila)("SaldoF") = SaldoF
			End If
			If Lector.Rows(Fila)("VuSaldoF") <> VuSaldoF Then
				Lector.Rows(Fila)("VuSaldoF") = VuSaldoF
			End If




			If Lector.Rows(Fila)("ValorCosto") <> ValorCosto Then
				Lector.Rows(Fila)("ValorCosto") = ValorCosto
			End If
			If Lector.Rows(Fila)("Cantidad") <> Cantidad Then
				Lector.Rows(Fila)("Cantidad") = Cantidad
			End If
			If Lector.Rows(Fila)("ValorUnitarioW") <> ValorUnitarioW Then
				Lector.Rows(Fila)("ValorUnitarioW") = ValorUnitarioW
			End If
			If Lector.Rows(Fila)("ValorDescuento") <> ValorDescuento Then
				Lector.Rows(Fila)("ValorDescuento") = ValorDescuento
			End If
			If Math.Abs(ValorCosto) > 999999999999 Then
				Dim Msg As String
				Msg = "Transaccion: " & Transaccion & vbCrLf
				Msg += "Documento: " & Documento & vbCrLf
				Msg += "Producto: " & Producto & vbCrLf
				Msg += "Costo: " & ValorCosto & vbCrLf
				Cl_FuncionesForms.MensajeCritico(Msg)

				'ValorCosto1 = 999999999999




			End If
		Catch ex As Exception
			'Cl_Funciones.DesplegarError(ex)
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try

	End Sub


	''' <summary>
	''' ???
	''' </summary>
	''' <param name="PTransaccion">Transacción</param>
	''' <param name="PDocumento">Documento</param>
	''' <param name="PFecha">Fecha</param>
	''' <relation>Negocio</relation>
	''' <returns>???</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    GeneraInventario
	''' </see></remarks>
	Public Function KardexDocumento(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PFecha As Date, Optional ByVal PBarra As Boolean = True, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean

		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IntKardexAutomatico As Integer = Cl_VariablesGlobales.IntKardexAutomatico
		If Not IsNothing(obj_variables_globales) Then
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IntKardexAutomatico = obj_variables_globales.IntKardexAutomatico
		End If

		If IntKardexAutomatico <> 0 Then
			Call GeneraInventario(AgnoActual, PeriodoActual, 1, 2, 0, 0, 0, PFecha, PTransaccion, PDocumento, 0, PBarra, obj_variables_globales)
		End If
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PDiferencias"></param>
	''' <param name="PSoloFisico1"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Sub CalcularDiferenciasFisico(ByVal PDiferencias As Byte, ByVal PSoloFisico1 As Boolean)
		'Public Shared Sub CalcularDiferenciasFisico(ByVal PstrBodega As String, ByVal PstrLineaI As String, ByVal PstrLineaF As String, ByVal PstrGrupoI As String, ByVal PstrGrupoF As String, ByVal PstrTercero As String, ByVal PForma As String, ByVal PstrProductoI As String, ByVal PstrProductoF As String, ByVal PbytDiferencias As Byte)
		Dim Strsql As String
		Strsql = "DELETE  From TblFisicoinf " & vbCrLf
		Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)
		Strsql = "Update tblFisico" & vbCrLf
		Strsql += "Set IntCantidad = intFisico - intEntradas + intsalidas" & vbCrLf
		Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

		Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)



		'Strsql = "INSERT INTO TblFisicoInf ( IntEmpresa, IntBodega, StrProducto, StrLote )" & vbCrLf
		'Strsql += "SELECT " & Cl_VariablesGlobales.EmpresaActual & " AS Expr1, TblBodegas.IntIdBodega, TblProductos.StrIdProducto, TblLotes.StrLote" & vbCrLf
		'Strsql += "FROM TblBodegas, TblProductos" & vbCrLf
		'Strsql += "INNER JOIN TblLotes ON TblProductos.StrIdProducto = TblLotes.StrProducto" & vbCrLf
		'Strsql += "WHERE TblProductos.IntKardex = 1" & vbCrLf
		'Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)


		Strsql = "INSERT INTO TblFisicoInf ( IntEmpresa, IntBodega, StrProducto, StrLote,StrTalla,StrColor )" & vbCrLf
		Strsql += "SELECT IntEmpresa, IntBodega, StrProducto,StrLote,StrTalla,StrColor" & vbCrLf
		Strsql += "From QrySaldosInv as TblSaldosInv" & vbCrLf
		Strsql += "INNER JOIN TblProductos ON TblSaldosInv.StrProducto = TblProductos.StrIdProducto" & vbCrLf
		Strsql += "WHERE TblSaldosInv.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And TblSaldosInv.IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And TblSaldosInv.IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		Strsql += "And TblProductos.IntKardex = 1" & vbCrLf
		'Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		Strsql = "INSERT INTO TblFisicoInf ( IntEmpresa, IntBodega, StrProducto, StrLote,StrTalla,StrColor, StrUbicacion)" & vbCrLf
		Strsql += "SELECT IntEmpresa, IntBodega, StrProducto,StrLote,StrTalla,StrColor, StrUbicacion " & vbCrLf
		Strsql += "From QrySaldosInv as TblSaldosInv" & vbCrLf
		'Strsql += "INNER JOIN TblProductos ON TblSaldosInv.StrProducto = TblProductos.StrIdProducto" & vbCrLf
		Strsql += "WHERE TblSaldosInv.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And TblSaldosInv.IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And TblSaldosInv.IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		'Strsql += "And TblProductos.IntKardex = 1" & vbCrLf
		Strsql += "Union " & vbCrLf
		Strsql += "SELECT IntEmpresa, IntBodega, StrProducto,StrLote,StrTalla,StrColor, StrUbicacion " & vbCrLf
		Strsql += "From TblFisico" & vbCrLf
		Strsql += "WHERE IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		'Strsql += "And TblProductos.IntKardex = 1" & vbCrLf
		Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		'se borra la informacion si tiene solo fisico
		If PSoloFisico1 Then
			Strsql = "Delete From TblFisicoInf " & vbCrLf
			Strsql += "Where IntExistencia = 0" & vbCrLf

			Strsql += "And cast(Intempresa as varchar) + '-' +  StrProducto + '-' +  IntBodega + '-' +  StrLote + '-' +  StrTalla + '-' +  StrColor + '-' + StrUbicacion not in(" & vbCrLf
			Strsql += "Select cast(Intempresa as varchar) + '-' +  StrProducto + '-' +  IntBodega + '-' +  StrLote  + '-' +  StrTalla + '-' +  StrColor + '-' + StrUbicacion " & vbCrLf
			Strsql += "From TblFisico" & vbCrLf
			Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Strsql += ")" & vbCrLf

			Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		End If
		'Strsql = "UPDATE TblFisicoInf " & vbCrLf
		'Strsql += "SET TblFisicoInf.InTExistencia = Tblfisico.intcantidad" & vbCrLf
		'Strsql += "From TblFisicoInf INNER JOIN TblFisico ON TblFisicoInf.IntEmpresa = TblFisico.IntEmpresa AND TblFisicoInf.StrProducto = TblFisico.StrProducto AND TblFisicoInf.StrLote = TblFisico.StrLote AND TblFisicoInf.IntBodega = TblFisico.IntBodega" & vbCrLf
		'Strsql += "WHERE TblFisico.IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
		'Strsql += "AND TblFisico.IntPeriodo= " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		'Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)


		Strsql = "UPDATE TblFisicoInf " & vbCrLf
		Strsql += "SET TblFisicoInf.InTExistencia = Tblfisico.intcantidad" & vbCrLf
		Strsql += ", TblFisicoInf.IntImprimir = Tblfisico.IntImprimir" & vbCrLf
		Strsql += ", TblFisicoInf.StrObservaciones = Tblfisico.StrObservaciones" & vbCrLf
		Strsql += "From TblFisicoInf INNER JOIN TblFisico ON TblFisicoInf.IntEmpresa = TblFisico.IntEmpresa "
		Strsql += "AND TblFisicoInf.StrProducto = TblFisico.StrProducto" & vbCrLf
		Strsql += "AND TblFisicoInf.IntBodega = TblFisico.IntBodega" & vbCrLf
		Strsql += "AND TblFisicoInf.StrLote = TblFisico.StrLote" & vbCrLf
		Strsql += "AND TblFisicoInf.StrTalla = TblFisico.StrTalla" & vbCrLf
		Strsql += "AND TblFisicoInf.StrColor = TblFisico.StrColor" & vbCrLf
		Strsql += "AND TblFisicoInf.StrUbicacion = TblFisico.StrUbicacion" & vbCrLf
		Strsql += "WHERE TblFisico.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And TblFisico.IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "AND TblFisico.IntPeriodo= " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		'Strsql = "UPDATE TblFisicoInf" & vbCrLf
		'Strsql += "SET TblFisicoInf.IntKardex = tblsaldosInv.intcantidadfinal" & vbCrLf
		'Strsql += ",TblFisicoInf.IntCosto = tblsaldosInv.intValorFinal" & vbCrLf
		'Strsql += "From TblFisicoInf " & vbCrLf
		'Strsql += "INNER JOIN QrySaldosInv as TblSaldosInv ON (TblFisicoInf.IntBodega = TblSaldosInv.IntBodega) AND (TblFisicoInf.IntEmpresa = TblSaldosInv.IntEmpresa) AND (TblFisicoInf.StrProducto = TblSaldosInv.StrProducto) AND (TblFisicoInf.StrLote = TblSaldosInv.StrLote)" & vbCrLf
		'Strsql += "WHERE TblSaldosInv.IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
		'Strsql += "And TblSaldosInv.IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		'Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		Strsql = "UPDATE TblFisicoInf" & vbCrLf
		Strsql += "SET TblFisicoInf.IntKardex = tblsaldosInv.intcantidadfinal" & vbCrLf
		Strsql += ",TblFisicoInf.IntCosto = case when tblsaldosInv.intValorFinal is null then 0 else TblSaldosInv.IntValorFinal end" & vbCrLf
		Strsql += "From TblFisicoInf " & vbCrLf
		'Strsql += "INNER JOIN QrySaldosInv as TblSaldosInv ON (TblFisicoInf.IntBodega = TblSaldosInv.IntBodega) AND (TblFisicoInf.IntEmpresa = TblSaldosInv.IntEmpresa) AND (TblFisicoInf.StrProducto = TblSaldosInv.StrProducto) AND (TblFisicoInf.StrLote = TblSaldosInv.StrLote)" & vbCrLf
		Strsql += "INNER JOIN QrySaldosInv as TblSaldosInv ON TblFisicoInf.IntEmpresa = TblSaldosInv.IntEmpresa" & vbCrLf
		Strsql += "And TblFisicoInf.IntBodega = TblSaldosInv.IntBodega" & vbCrLf
		Strsql += "AND TblFisicoInf.StrProducto = TblSaldosInv.StrProducto" & vbCrLf
		Strsql += "AND TblFisicoInf.StrLote = TblSaldosInv.StrLote" & vbCrLf
		Strsql += "AND TblFisicoInf.StrTalla = TblSaldosInv.StrTalla" & vbCrLf
		Strsql += "AND TblFisicoInf.StrColor = TblSaldosInv.StrColor" & vbCrLf
		Strsql += "AND TblFisicoInf.StrUbicacion = TblSaldosInv.StrUbicacion" & vbCrLf
		Strsql += "WHERE TblSaldosInv.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And TblSaldosInv.IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And TblSaldosInv.IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		If Cl_VariablesGlobales.IntCostoxLote = False Then
			Strsql = "  update TblFisicoinf set intcosto = case when tblsaldosInv.intValorFinal is null then 0 else TblFisicoInf.IntCosto end" & vbCrLf
			Strsql += "From TblFisicoInf " & vbCrLf
			Strsql += "INNER Join QrySaldosInv As TblSaldosInv On TblFisicoInf.IntEmpresa = TblSaldosInv.IntEmpresa" & vbCrLf
			Strsql += "And TblFisicoInf.IntBodega = TblSaldosInv.IntBodega " & vbCrLf
			Strsql += " And TblFisicoInf.StrProducto = TblSaldosInv.StrProducto " & vbCrLf
			Strsql += "WHERE TblSaldosInv.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And TblSaldosInv.IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And TblSaldosInv.IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)
		End If
		Strsql = "UPDATE TblFisicoInf SET TblFisicoInf.IntDiferencia = [tblfisicoinf].[IntExistencia]-[tblfisicoinf].[IntKardex]" & vbCrLf
		Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)


	End Sub


	Public Sub CalcularDiferenciasFisicoFecha(ByVal PDiferencias As Byte, ByVal PSoloFisico1 As Boolean, ByVal PDatFecha As Date)
		'Public Shared Sub CalcularDiferenciasFisico(ByVal PstrBodega As String, ByVal PstrLineaI As String, ByVal PstrLineaF As String, ByVal PstrGrupoI As String, ByVal PstrGrupoF As String, ByVal PstrTercero As String, ByVal PForma As String, ByVal PstrProductoI As String, ByVal PstrProductoF As String, ByVal PbytDiferencias As Byte)
		Dim Strsql As String
		Strsql = "DELETE  From TblFisicoinf " & vbCrLf
		Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)
		Strsql = "Update TblFisicoFecha" & vbCrLf
		Strsql += "Set IntCantidad = intFisico - intEntradas + intsalidas" & vbCrLf
		Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

		Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)



		Strsql = "INSERT INTO TblFisicoInf ( IntEmpresa, IntBodega, StrProducto, StrLote,StrTalla,StrColor, StrUbicacion)" & vbCrLf
		Strsql += "SELECT IntEmpresa, IntBodega, StrIdProducto,StrLote,StrTalla,StrColor, '0' " & vbCrLf
		Strsql += "From QrySaldoInventarioFecha" & Cl_VariablesGlobales.Usuario.Usuario & " as TblSaldosInv" & vbCrLf
		Strsql += "WHERE TblSaldosInv.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		'Strsql += "And TblSaldosInv.IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
		'Strsql += "And TblSaldosInv.IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		Strsql += "Union " & vbCrLf
		Strsql += "SELECT IntEmpresa, IntBodega, StrProducto,StrLote,StrTalla,StrColor, StrUbicacion " & vbCrLf
		Strsql += "From TblFisicoFecha" & vbCrLf
		Strsql += "WHERE IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		'se borra la informacion si tiene solo fisico
		If PSoloFisico1 Then
			Strsql = "Delete From TblFisicoInf " & vbCrLf
			Strsql += "Where IntExistencia = 0" & vbCrLf

			Strsql += "And cast(Intempresa as varchar) + '-' +  StrProducto + '-' +  IntBodega + '-' +  StrLote + '-' +  StrTalla + '-' +  StrColor + '-' + StrUbicacion not in(" & vbCrLf
			Strsql += "Select cast(Intempresa as varchar) + '-' +  StrProducto + '-' +  IntBodega + '-' +  StrLote  + '-' +  StrTalla + '-' +  StrColor + '-' + StrUbicacion " & vbCrLf
			Strsql += "From TblFisicoFecha" & vbCrLf
			Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Strsql += " AND TblFisicoFecha.DatFecha = '" & PDatFecha & "'" & vbCrLf
			Strsql += ")" & vbCrLf

			Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		End If



		Strsql = "UPDATE TblFisicoInf " & vbCrLf
		Strsql += "SET TblFisicoInf.InTExistencia = TblFisicoFecha.intcantidad" & vbCrLf
		Strsql += ", TblFisicoInf.StrObservaciones = TblFisicoFecha.StrObservaciones" & vbCrLf
		Strsql += "From TblFisicoInf INNER JOIN TblFisicoFecha ON TblFisicoInf.IntEmpresa = TblFisicoFecha.IntEmpresa "
		Strsql += "AND TblFisicoInf.StrProducto = TblFisicoFecha.StrProducto" & vbCrLf
		Strsql += "AND TblFisicoInf.IntBodega = TblFisicoFecha.IntBodega" & vbCrLf
		Strsql += "AND TblFisicoInf.StrLote = TblFisicoFecha.StrLote" & vbCrLf
		Strsql += "AND TblFisicoInf.StrTalla = TblFisicoFecha.StrTalla" & vbCrLf
		Strsql += "AND TblFisicoInf.StrColor = TblFisicoFecha.StrColor" & vbCrLf
		Strsql += "AND TblFisicoInf.StrUbicacion = TblFisicoFecha.StrUbicacion" & vbCrLf
		Strsql += "WHERE TblFisicoFecha.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And TblFisicoFecha.IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "AND TblFisicoFecha.IntPeriodo= " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		Strsql += " AND TblFisicoFecha.DatFecha = '" & PDatFecha & "'" & vbCrLf
		Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)



		Strsql = "UPDATE TblFisicoInf" & vbCrLf
		Strsql += "SET TblFisicoInf.IntKardex = tblsaldosInv.saldo" & vbCrLf
		Strsql += ",TblFisicoInf.IntCosto = case when tblsaldosInv.costo is null then 0 else tblsaldosInv.costo end" & vbCrLf
		Strsql += "From TblFisicoInf " & vbCrLf
		'Strsql += "INNER JOIN QrySaldosInv as TblSaldosInv ON (TblFisicoInf.IntBodega = TblSaldosInv.IntBodega) AND (TblFisicoInf.IntEmpresa = TblSaldosInv.IntEmpresa) AND (TblFisicoInf.StrProducto = TblSaldosInv.StrProducto) AND (TblFisicoInf.StrLote = TblSaldosInv.StrLote)" & vbCrLf
		Strsql += "INNER JOIN QrySaldoInventarioFecha" & Cl_VariablesGlobales.Usuario.Usuario & " as TblSaldosInv ON TblFisicoInf.IntEmpresa = TblSaldosInv.IntEmpresa" & vbCrLf
		Strsql += "And TblFisicoInf.IntBodega = TblSaldosInv.IntBodega" & vbCrLf
		Strsql += "AND TblFisicoInf.StrProducto = TblSaldosInv.StrIdProducto" & vbCrLf
		Strsql += "AND TblFisicoInf.StrLote = TblSaldosInv.StrLote" & vbCrLf
		Strsql += "AND TblFisicoInf.StrTalla = TblSaldosInv.StrTalla" & vbCrLf
		Strsql += "AND TblFisicoInf.StrColor = TblSaldosInv.StrColor" & vbCrLf
		'Strsql += "AND TblFisicoInf.StrUbicacion = TblSaldosInv.StrUbicacion" & vbCrLf
		Strsql += "WHERE TblSaldosInv.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		'Strsql += "And TblSaldosInv.IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
		'Strsql += "And TblSaldosInv.IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)


		Strsql = "UPDATE TblFisicoInf SET TblFisicoInf.IntDiferencia = [tblfisicoinf].[IntExistencia]-[tblfisicoinf].[IntKardex]" & vbCrLf
		Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)


	End Sub


	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="sender"></param>
	''' <param name="e"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Private Sub Row_Changed(ByVal sender As Object, ByVal e As DataRowChangeEventArgs)
		'Console.WriteLine("Row Changed " + e.Action.ToString() _
		'   + ControlChars.Tab + e.Row.ItemArray(0).ToString())


	End Sub









	' ''' <summary>
	' ''' Constructor de la clase Cl_FuncionesInv
	' ''' </summary>
	' ''' <param name="PForma">Form</param>
	' ''' <relation>Negocio</relation>
	' ''' <remarks><see>
	' '''    Cl_FuncionesBD
	' ''' </see></remarks>
	'   Public Sub New(PForma As Form)
	'       Forma = PForma
	'       FuncionesBd = New Cl_FuncionesBD(Forma)

	'   End Sub
End Class
