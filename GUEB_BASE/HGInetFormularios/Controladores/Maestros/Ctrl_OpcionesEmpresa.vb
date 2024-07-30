Imports FworkHgi
Imports System.Drawing

Public Class Ctrl_OpcionesEmpresa
	Private Forma As FrmOpcionesEmpresa
	Public CMD As Cl_EjecutarSQL
	Public LECTOR As BindingSource

	Public Sub New(ByVal form As FrmOpcionesEmpresa)
		Forma = form
	End Sub

	Public Function SqlDatos() As String
		Dim Sql As String = String.Empty

		Sql = "SELECT IntIdEmpresa as Empresa" & vbCrLf
		Sql += ",Logo as Logo" & vbCrLf
		Sql += ",Logo1 as Logo1" & vbCrLf
		Sql += ",StrFuenteNombre as FuenteInfNom" & vbCrLf
		Sql += ",StrFuenteTamano as FuenteInfTam" & vbCrLf
		Sql += ",StrFuenteDocNom as FuenteDocNom" & vbCrLf
		Sql += ",StrFuenteDocTam as FuenteDocTam" & vbCrLf
		Sql += ",StrFuenteNombrePOS as FuenteInfNomPOS" & vbCrLf
		Sql += ",StrFuenteTamanoPOS as FuenteInfTamPOS" & vbCrLf
		'SQL += ",StrFuenteNegrilla as FuenteNegrilla" & vbCrLf
		'SQL += ",StrFuenteCursiva as FuenteCursiva" & vbCrLf
		Sql += ",IntMargenSup as MargenSup" & vbCrLf
		Sql += ",IntMargenInf as MargenInf" & vbCrLf
		Sql += ",IntMargenIzq as MargenIzq" & vbCrLf
		Sql += ",IntMargenDer as MargenDer" & vbCrLf
		Sql += ",BitAgrupaSeccion as AgrupaSeccion" & vbCrLf
		Sql += ",StrFormatoIValor as FormatoIValor" & vbCrLf
		Sql += ",StrFormatoICantidad as FormatoICantidad" & vbCrLf
		Sql += ",StrFormatoIPrecio as FormatoIPrecio" & vbCrLf
		Sql += ",StrRutaTempo as RutaTempo" & vbCrLf
		Sql += ",StrRutaCopias as RutaCopias" & vbCrLf
		Sql += ",StrRutaCdr as RutaCdr" & vbCrLf
		Sql += ",StrRutaImagenes as RutaImagenes" & vbCrLf
		Sql += ",StrRutaDocumentos as RutaDocumentos" & vbCrLf
		Sql += ",IntTiempoTareas as TiempoTareas" & vbCrLf
		Sql += ",IntDiasCopia as DiasCopia" & vbCrLf
		Sql += ",IntProcesosAdm as ProcesosAdm" & vbCrLf
		Sql += ",IntImagenes as Imagenes" & vbCrLf
		Sql += ",bitEliminaAuditoria as EliminaAu" & vbCrLf
		Sql += ",intMesesEliminacionAu  as MesesEliminaAu" & vbCrLf
		' Grillas
		Sql += ",IntGridAltoTit	as GridAltoTit" & vbCrLf
		Sql += ",IntGridAltoFila	as GridAltoFila" & vbCrLf
		Sql += ",IntGridAltoAnchar	as GridAltoAnchar" & vbCrLf
		Sql += ",IntGridColorPar	as GridColorPar" & vbCrLf
		Sql += ",IntGridColorImpar	as GridColorImpar" & vbCrLf

		' Reglas Generales
		Sql += ",BitAutoGuardar	as AutoGuardar" & vbCrLf
		Sql += ",IntPermiteDatoCero	as PermiteDatoCero" & vbCrLf
		Sql += ",IntPermiteDatoCeroTbl	as PermiteDatoCeroTbl" & vbCrLf
		Sql += ",BitMaximizaConsulta	as MaximizaConsulta" & vbCrLf
		Sql += ",IntModoGral as ModoGral" & vbCrLf
		Sql += ",IntTipoPuntos as TipoPuntos" & vbCrLf
		Sql += ",BitAutoGuardarPos	as AutoGuardarPos" & vbCrLf

		' Maestros
		Sql += ",IntConcatenaNombreTercero	as ConcatenaNombreTercero" & vbCrLf
		Sql += ",IntSeguridadEnCampos	as SeguridadEnCampos" & vbCrLf


		' Documentos
		Sql += ",StrDescSerie as DescSerie" & vbCrLf
		Sql += ",StrDescSerie1 as DescSerie1" & vbCrLf
		Sql += ",StrDescSerie2 as DescSerie2" & vbCrLf
		Sql += ",StrDescSerie3 as DescSerie3" & vbCrLf
		Sql += ",StrDesAutoRetencion as AutoRetencion" & vbCrLf

		Sql += ",IntFormatoChequeo as FormatoChequeo" & vbCrLf
		Sql += ",IntFormatoTraslado as FormatoTraslado" & vbCrLf

		Sql += ",StrValidaSerie as ValidaSerie" & vbCrLf
		Sql += ",StrValidaSerie1 as ValidaSerie1" & vbCrLf
		Sql += ",StrValidaSerie2 as ValidaSerie2" & vbCrLf
		Sql += ",StrValidaSerie3 as ValidaSerie3" & vbCrLf

		Sql += ",IntReimprimir as Reimprimir" & vbCrLf
		Sql += ",IntDocControlUbicacion as DocControlUbicacion" & vbCrLf
		Sql += ",IntDocConsultaXUsuario as DocConsultaXUsuario" & vbCrLf
		Sql += ",IntDocumentosGrabarAlImprimir as Grabaralimprimir" & vbCrLf
		Sql += ",IntTotalizaCantidad as TotalizaCantidad" & vbCrLf
		Sql += ", IntExportarAlImprimir as ExportarAlImprimir" & vbCrLf
		Sql += ",IntCasoAuto as CasoAuto" & vbCrLf
		Sql += ",IntDescLista as DescLista" & vbCrLf
		Sql += ",IntCreaMaestroDoc as CreaMaestroDoc" & vbCrLf
		Sql += ",StrIvaGeneral as IvaGeneral" & vbCrLf

		Sql += ",IntInteresesEnTotal as InteresesEnTotal" & vbCrLf
		Sql += ",IntFechaActualDoc as FechaActualDoc" & vbCrLf
		Sql += ",StrDocParametro1 as DocumentoParametro1" & vbCrLf

		' Iventarios
		Sql += ",KardexDef as KardexDef" & vbCrLf
		Sql += ",IntKardexAut as KardexAut" & vbCrLf
		Sql += ",IntProcesaPEntradas as PEntradas " & vbCrLf
		Sql += ",IntInventarioLote as ILote " & vbCrLf
		Sql += ",StrNombreLote as NLote " & vbCrLf
		Sql += ",IntFechaLote as FechaLote " & vbCrLf
		Sql += ",IntCostoLote as CostoLote " & vbCrLf
		Sql += ",IntInvTalla as ITalla " & vbCrLf
		Sql += ",StrInvDesTalla as IDTalla " & vbCrLf
		Sql += ",IntInvColor as IColor " & vbCrLf
		Sql += ",StrInvDesColor as IDColor " & vbCrLf
		Sql += ",IntInvUbicacion as SaldoUbicacion " & vbCrLf
		Sql += ",IntUbicacionLote as IUbicacion " & vbCrLf
		Sql += ",IntFactorLote as IFactor " & vbCrLf
		Sql += ",IntPesoLote as InvPeso " & vbCrLf
		Sql += ",IntEanLoteAuto as EanLoteAuto" & vbCrLf
		Sql += ",IntDiasLote as DiasLote" & vbCrLf
		Sql += ",IntUltUbicacionLote  as InvUltUbicacion " & vbCrLf
		Sql += ",IntUsuarioLote as InvUsuario " & vbCrLf
		Sql += ",IntValuacionInventario as ValuacionInventario" & vbCrLf
		Sql += ",IntSaldoCero as SaldoCero" & vbCrLf
		Sql += ",IntValidaCosteoSalidas as ValidaCosteoSalidas" & vbCrLf
		Sql += ",IntCostoSaldoNegativo as CostoSaldoNegativo" & vbCrLf
		Sql += ",IntCostoBodega as CostoBodega" & vbCrLf

		' Pedidos
		Sql += ",IntPedidosXBodega as PedidosXBodega" & vbCrLf
		Sql += ",IntPedidosXLote as PedidosXLote" & vbCrLf
		Sql += ",IntPedidosXTalla as PedidosXTalla" & vbCrLf
		Sql += ",IntPedidosXColor as PedidosXColor" & vbCrLf
		Sql += ",IntPedidosXSerie as PedidosXSerie" & vbCrLf
		Sql += ",IntPedidosXSerie1 as PedidosXSerie1" & vbCrLf
		Sql += ",IntPedidosXDctoRef as PedidosXDctoRef" & vbCrLf
		Sql += ",IntPedidosXVinculado as PedidosXVinculado" & vbCrLf
		Sql += ",IntPedidosSoloSaldo as PedidosSoloSaldo" & vbCrLf
		Sql += ",IntPedidoParcial as PedidosParcial" & vbCrLf
		Sql += ",IntPedidoIniciaEnPeriodo as PedidoIniciaEnPeriodo" & vbCrLf
		Sql += ",IntPedidoIgnoraNegativos as PedidoIgnoraNegativos" & vbCrLf
		Sql += ",IntPedidosSoloTercero as PedidosSolotercero" & vbCrLf
		Sql += ",IntPedidoCargaCeros as PedidoCargaCeros" & vbCrLf
		Sql += ",IntCtlExistenciasPedidos as CtlExistenciasPedidos" & vbCrLf




		' Impuestos
		Sql += ",IntRetencionPorProducto as RetencionPorProducto" & vbCrLf
		Sql += ",IntNoManejaBasesReteIva as NoManejaBasesReteIva" & vbCrLf
		Sql += ",IntNoManejaBasesReteFte as NoManejaBasesReteFte" & vbCrLf

		' Cartera
		Sql += ",IntCalculaCartera as FormaCarteraCxC" & vbCrLf
		Sql += ",IntFormaCarteraCXP as FormaCarteraCXP" & vbCrLf
		Sql += ",IntIniciaCarteraPeriodo as IniciaCarteraPeriodo" & vbCrLf
		'SQL += ",IntCarteraGeneracionAutomatica as CarteraGeneracionAutomatica" & vbCrLf
		Sql += ",IntControlCupoCartera as ControlCupoCartera" & vbCrLf
		Sql += ",IntCupoXDependencia as CupoXDependencia" & vbCrLf
		Sql += ",IntControlDiasCartera as ControlDiasCartera" & vbCrLf
		Sql += ",IntDiasBloqueoCartera	as DiasBloqueoCartera" & vbCrLf
		Sql += ",IntDiasXDependencia as DiasXDependencia" & vbCrLf
		Sql += ",IntDiasPorTransaccion as DiasXTransaccion" & vbCrLf
		Sql += ",IntInteresesxfraccion	as Interesesxfraccion" & vbCrLf
		Sql += ",IntInteresesPagos	as InteresesPago" & vbCrLf
		Sql += ",strtextoestadocuenta1	as ExtractoTexto1" & vbCrLf
		Sql += ",strtextoestadocuenta2	as ExtractoTexto2" & vbCrLf
		Sql += ",BitEdadXFDoc	as EdadXFDoc" & vbCrLf
		Sql += ",StrCodProCredito as CodProcredito" & vbCrLf
		Sql += ",StrCodDataCredito as CodDatacredito" & vbCrLf
		Sql += ",StrTipoCuenta as TipoCuenta" & vbCrLf
		Sql += ",StrTipoEntCifin as TipoEntidad" & vbCrLf
		Sql += ",StrCodEntCifin as CodigoEntidad" & vbCrLf
		Sql += ",IntCodeudor as Codeudor" & vbCrLf
		Sql += ",IntPagosSinCartera	as PagosSinCartera" & vbCrLf
		Sql += ",IntCarteraPlazoMayor0	as CarteraPlazoMayor0" & vbCrLf
		Sql += ",IntTipoCartera	as TipoCartera" & vbCrLf
		Sql += ",IntInfColumna1	as Col1" & vbCrLf
		Sql += ",IntInfColumna1_1	as Col1_1" & vbCrLf
		Sql += ",IntInfColumna2	as Col2" & vbCrLf
		Sql += ",IntInfColumna2_1	as Col2_1" & vbCrLf
		Sql += ",IntInfColumna3	as Col3" & vbCrLf
		Sql += ",IntInfColumna3_1	as Col3_1" & vbCrLf
		Sql += ",IntInfColumna4	as Col4" & vbCrLf
		Sql += ",IntInfColumna4_1	as Col4_1" & vbCrLf
		Sql += ",IntInfColumna5	as Col5" & vbCrLf
		Sql += ",IntInfColumna5_1	as Col5_1" & vbCrLf
		Sql += ",IntInfColumna6	as Col6" & vbCrLf
		Sql += ",intCartera6Col	as NumeroColumnas" & vbCrLf
		Sql += ",StrCargoCartera as CargoCartera" & vbCrLf
		Sql += ",IntNetearInforme as NetearInforme" & vbCrLf

		' Causaciones
		Sql += ",CausacionImpuestos as CausacionImpuestos" & vbCrLf
		Sql += ",IntCausacionClaseEnDetalle as CausacionClaseEnDetalle" & vbCrLf
		Sql += ",IntCausacionClaseEnDetalle as CausacionClaseEnDetalle" & vbCrLf
		Sql += ",IntReteIcaDetalle as ReteIcaDetalle" & vbCrLf

		' Ensamble
		Sql += ",IntEnsambleRecalculaPrecio as EnsambleRecalculaPrecio" & vbCrLf
		Sql += ",IntEnsambleRecalculaCosto as EnsambleRecalculaCosto" & vbCrLf

		' Comisiones
		Sql += ",IntComisionRecProC as ComisionRecProC" & vbCrLf
		Sql += ",IntComisionFechaVence as ComisionFechaVence" & vbCrLf
		Sql += ",IntRestaNotasComisiones as RestaNotasComisiones" & vbCrLf
		Sql += ",IntImprimeComisionCero as ImprimeComisionCero" & vbCrLf

		' Reliquida precios

		Sql += ",IntFormaReliquida as FormaReliquida" & vbCrLf
		Sql += ",IntUsarValorDoc as UsarValorDoc" & vbCrLf
		Sql += ",IntIncluyeIvaF12 as IncluyeIvaF12" & vbCrLf

		' Manejo de Presupuesto

		Sql += ",IntManPresupuesto as ManPresupuesto" & vbCrLf

		' Edi

		Sql += ",IntEdiDocPedido as EdiDocPedido" & vbCrLf
		Sql += ",IntEdiCambiaPrecio as EdiCambiaPrecio" & vbCrLf
		Sql += ",IntEdiCantidadPedido as EdiCantidadPedido" & vbCrLf

		' Wap

		Sql += ",IntWapFormato as WapFormato" & vbCrLf

		Sql += ",IntDocVal1 as DocVal1" & vbCrLf
		Sql += ",IntDocVal2 as DocVal2" & vbCrLf
		Sql += ",IntDocVal3 as DocVal3" & vbCrLf
		Sql += ",IntDocVal4 as DocVal4" & vbCrLf
		Sql += ",intDocValSt as DocValSt" & vbCrLf



		' Ph
		Sql += ",IntPhTerceroAux as PhTerceroAux" & vbCrLf
		Sql += ",PhFacturaxInmueble as PhFacturaxInmueble" & vbCrLf
		Sql += ",IntPh as Ph" & vbCrLf
		Sql += ",IntFormatoVotosPh as FormatoVotosPh" & vbCrLf
		Sql += ",IntPhTiempoAsamblea as TiempoAsamblea" & vbCrLf

		Sql += ",IntIncentivoModo as IncentivoModo" & vbCrLf
		Sql += ",IntIncentivoPorDia as IncentivoPorDia" & vbCrLf
		Sql += ",IntIncentivoPorFestivo as IncentivoPorFestivo" & vbCrLf
		Sql += ",TblIncentivoProducto as IncentivoProducto" & vbCrLf
		Sql += ",IntOperacionIncentivo as OperacionIncentivo" & vbCrLf
		Sql += ",IntSepararIntereses as SepararIntereses" & vbCrLf

		'facturación electrónica
		'Sql += ",IntEstadoFacturaE as EstadoFacturaE" & vbCrLf

		' Parametros Tercero
		Sql += ",StrTerceroDato0	as TerceroDato0" & vbCrLf
		Sql += ",StrTerceroDato1	as TerceroDato1" & vbCrLf
		Sql += ",StrTerceroDato2	as TerceroDato2" & vbCrLf
		Sql += ",StrTerceroDato3	as TerceroDato3" & vbCrLf
		Sql += ",StrTerceroDato4	as TerceroDato4" & vbCrLf
		Sql += ",StrTerceroDato5	as TerceroDato5" & vbCrLf
		Sql += ",StrTerceroDato6	as TerceroDato6" & vbCrLf
		Sql += ",StrTerceroDato7	as TerceroDato7" & vbCrLf
		Sql += ",StrTerceroDatoN1	as TerceroDatoN1" & vbCrLf
		Sql += ",StrTerceroDatoN2	as TerceroDatoN2" & vbCrLf
		Sql += ",IntTerceroAnchoDato0	as TerceroAnchoDato0" & vbCrLf
		Sql += ",IntTerceroAnchoDato1	as TerceroAnchoDato1" & vbCrLf
		Sql += ",IntTerceroAnchoDato2	as TerceroAnchoDato2" & vbCrLf
		Sql += ",IntTerceroAnchoDato3	as TerceroAnchoDato3" & vbCrLf
		Sql += ",IntTerceroAnchoDato4	as TerceroAnchoDato4" & vbCrLf
		Sql += ",IntTerceroAnchoDato5	as TerceroAnchoDato5" & vbCrLf
		Sql += ",IntTerceroAnchoDato6	as TerceroAnchoDato6" & vbCrLf
		Sql += ",IntTerceroAnchoDato7	as TerceroAnchoDato7" & vbCrLf
		Sql += ",IntTerceroAnchoDatoN1	as TerceroAnchoDatoN1" & vbCrLf
		Sql += ",IntTerceroAnchoDatoN2	as TerceroAnchoDatoN2" & vbCrLf
		Sql += ",BitTerceroConsultaDato1	as TerceroConsultaDato1" & vbCrLf
		Sql += ",BitConsultaInactivos	as ConsultaInactivos" & vbCrLf
		Sql += ",IntMaestrosMemoria as MaestrosMemoria " & vbCrLf
		Sql += ",StrNombreContactotecnico1	as TerceroContacto1" & vbCrLf
		Sql += ",StrNombreContactotecnico2	as TerceroContacto2" & vbCrLf
		Sql += ",StrNombreContactotecnico3	as TerceroContacto3" & vbCrLf
		Sql += ",StrNombreContactotecnico4	as TerceroContacto4" & vbCrLf
		Sql += ",StrNombreContactotecnico5	as TerceroContacto5" & vbCrLf
		Sql += ",StrTerceroParametro1	as TerceroParametro1" & vbCrLf
		Sql += ",StrTerceroParametro2	as TerceroParametro2" & vbCrLf
		Sql += ",StrTerceroParametro3	as TerceroParametro3" & vbCrLf
		Sql += ",StrTerceroParametro4	as TerceroParametro4" & vbCrLf
		Sql += ",StrTerceroParametro5	as TerceroParametro5" & vbCrLf

		' Parametros Producto
		Sql += ",StrParam1Producto	as ProductoDato1" & vbCrLf
		Sql += ",StrParam2Producto	as ProductoDato2" & vbCrLf
		Sql += ",StrParam3Producto	as ProductoDato3" & vbCrLf
		Sql += ",StrParam4Producto	as ProductoDato4" & vbCrLf
		Sql += ",StrParam5Producto	as ProductoDato5" & vbCrLf
		Sql += ",StrParam6Producto	as ProductoDato6" & vbCrLf
		Sql += ",StrParam7Producto	as ProductoDato7" & vbCrLf
		Sql += ",StrParam8Producto	as ProductoDato8" & vbCrLf
		Sql += ",StrParam9Producto	as ProductoDato9" & vbCrLf
		Sql += ",IntParam1ProductoAncho	as ProductoAnchoDato1" & vbCrLf
		Sql += ",IntParam2ProductoAncho	as ProductoAnchoDato2" & vbCrLf
		Sql += ",IntParam3ProductoAncho	as ProductoAnchoDato3" & vbCrLf
		Sql += ",IntParam4ProductoAncho	as ProductoAnchoDato4" & vbCrLf
		Sql += ",IntParam5ProductoAncho	as ProductoAnchoDato5" & vbCrLf
		Sql += ",IntParam6ProductoAncho	as ProductoAnchoDato6" & vbCrLf
		Sql += ",IntParam7ProductoAncho	as ProductoAnchoDato7" & vbCrLf
		Sql += ",IntParam8ProductoAncho	as ProductoAnchoDato8" & vbCrLf
		Sql += ",IntParam9ProductoAncho	as ProductoAnchoDato9" & vbCrLf
		Sql += ",StrProductoParametro1	as ProductoParametro1" & vbCrLf
		Sql += ",StrProductoParametro2	as ProductoParametro2" & vbCrLf
		Sql += ",StrProductoParametro3	as ProductoParametro3" & vbCrLf
		Sql += ",StrProductoParametro4	as ProductoParametro4" & vbCrLf
		Sql += ",StrProductoParametro5	as ProductoParametro5" & vbCrLf
		Sql += ",StrProductoParametro6	as ProductoParametro6" & vbCrLf
		Sql += ",IntLabel1Doc	as Label1Doc" & vbCrLf
		Sql += ",IntLabel2Doc	as Label2Doc" & vbCrLf
		Sql += ",IntLabel3Doc	as Label3Doc" & vbCrLf
		Sql += ",Strf8Dato1	as F8Dato1" & vbCrLf
		Sql += ",Strf8Dato2	as F8Dato2" & vbCrLf
		Sql += ",IntF8SoloBodega as F8SoloBodega" & vbCrLf
		Sql += ",IntF6TodasListas as F6TodasListas" & vbCrLf
		Sql += ",IntF6ProdutosSinSaldo as F6ProductosSinSaldo" & vbCrLf
		Sql += ",BitProductoConsultaCodAlt	as ProductoConsultaCodAlt" & vbCrLf
		Sql += ",IntFormatoProducto	as FormatoProducto" & vbCrLf
		Sql += ",IntFormatotercero	as FormatoTercero" & vbCrLf
		Sql += ",IntFormatoTerceroPuntos as FormatoTerceroPuntos" & vbCrLf
		Sql += ",StrF4Dato1	as F4Dato1" & vbCrLf
		Sql += ",StrF4Dato2	as F4Dato2" & vbCrLf
		Sql += ",IntF4ListasDePrecio as F4ListasDePrecio" & vbCrLf
		Sql += ",IntF4TodasListas as F4TodasLasListas" & vbCrLf

		' Parametros Empleados
		Sql += ",StrEmpleadoParametro1	as EmpleadoParametro1" & vbCrLf


		'Administrativo

		Sql += ",StrFormatoCantidad	as FormatoCantidadA" & vbCrLf
		Sql += ",StrFormatoPrecio	as FormatoPrecio" & vbCrLf
		Sql += ",StrFormatoValor	as FormatoValorA" & vbCrLf
		Sql += ",StrFormatoValorD	as FormatoValorAD" & vbCrLf
		Sql += ",StrFormatoPorcentaje	as FormatoPorcentaje" & vbCrLf


		Sql += ",IntDecimalesAdm	as DecimalesAdm" & vbCrLf
		Sql += ",IntDecimalesAdmD	as DecimalesAdmD" & vbCrLf
		Sql += ",IntDecimalesCan	as DecimalesCan" & vbCrLf
		Sql += ",IntDecimalesPrecio	as DecimalesPrecio" & vbCrLf
		Sql += ",IntDecimalesPorcentaje	as DecimalesPorcentaje" & vbCrLf
		Sql += ",IntDecimalesVotos	as DecimalesVotos" & vbCrLf


		' Contabilidad
		Sql += ",IntInterfazLinea	as InterfazLinea" & vbCrLf
		'SQL += ",IntActualizaDescuadrado	as ActualizaDescuadrado" & vbCrLf
		'SQL += ",IntMensajeDescuadrado	as MensajeDescuadrado" & vbCrLf
		Sql += ",IntConCuadra as CuadraDoc" & vbCrLf
		Sql += ",IntDescuadreInterfaz as DescuadreInterfaz" & vbCrLf
		Sql += ",IntMaestrosXempresa as MaestrosXEmpresa" & vbCrLf
		Sql += ",IntPasaValorCero as PasaValorCero" & vbCrLf
		Sql += ",StrRepLegal	as RepLegal" & vbCrLf
		Sql += ",StrContador	as Contador" & vbCrLf
		Sql += ",StrRevisorFiscal	as RevisorFiscal" & vbCrLf
		Sql += ",StrDetCarteraCtaGasto as DetCarteraCtaGasto" & vbCrLf
		Sql += ",StrDetCarteraCtaDeterioro as DetCarteraCtaDeterioro" & vbCrLf

		Sql += ",StrTerceroDian	as TerceroDian" & vbCrLf
		Sql += ",StrFormatoValorContable as FormatoValorC" & vbCrLf

		Sql += ",IntFormatoDocumentoCon as FormatoCon" & vbCrLf
		Sql += ",IntDecimalesCon as DecimalesCon" & vbCrLf
		Sql += ",IntIndirectosXtercero as IndirectosXtercero" & vbCrLf
		'SQL += ",IntDiferidosCuentaControl as DiferidosCuentaControl" & vbCrLf
		Sql += ",IntTercero2 as Tercero2" & vbCrLf
		Sql += ",IntActualizaValorConBase as ActualizaValorConBase" & vbCrLf
		Sql += ",StrNombreActParametro1 as NombreActParametro1" & vbCrLf
		Sql += ",IntTipoArchivoPlano as TipoArchivoPlano" & vbCrLf
		Sql += ",IntBloqueoDocumentoInterfaz as BloqueoDocumentoInterfaz" & vbCrLf



		' Nomina
		Sql += ",IntPeriodosNom	as PeriodosNom" & vbCrLf
		Sql += ",IntIntervalo	as Intervalo" & vbCrLf
		Sql += ",IntNovedadesPeriodo	as NovedadesPeriodo" & vbCrLf
		Sql += ",IntRecargoNovedad	as RecargoNovedad" & vbCrLf
		Sql += ",IntLiqPorFecha	as LiqPorFecha" & vbCrLf
		Sql += ",IntPrimaAuxTte as PrimaAuxTte" & vbCrLf
		Sql += ",IntCesantiasAuxTte as CesantiasAuxTte" & vbCrLf
		Sql += ",IntCuentaDia31Vac as CuentaDia31Vac" & vbCrLf
		Sql += ",IntPagaDia31Vac as PagaDia31Vac" & vbCrLf
		Sql += ",IntCargaVac as CargaVac" & vbCrLf
		Sql += ",IntFestivosVacComp as FestivosVacComp" & vbCrLf
		Sql += ",IntFestivoVacaciones as FestivoVacaciones" & vbCrLf
		Sql += ",IntVacAnticipadas as VacAnticipadas" & vbCrLf
		Sql += ",IntVacOtroPeriodo as VacOtroPeriodo" & vbCrLf
		Sql += ",IntVacPromBasico as VacPromBasico" & vbCrLf
		Sql += ",IntVacacionesNomina as VacacionesNomina" & vbCrLf
		Sql += ",IntVacacionesIBCParafiscales as VacacionesIBCParafiscales" & vbCrLf
		Sql += ",IntRegimenEspPlanU as RegimenEspecialIBC" & vbCrLf
		Sql += ",IntDedVacacionesIBC as DedVacacionesIBC" & vbCrLf

		Sql += ",IntDestajo as Destajo" & vbCrLf
		Sql += ",IntExoneracionParaf as ExoneracionParaf" & vbCrLf
		Sql += ",IntLey1429 as Ley1429" & vbCrLf
		Sql += ",IntLey1604 as Ley1604" & vbCrLf
		Sql += ",IntAportesSLN as AportesSLN" & vbCrLf
		Sql += ",IntNaturalezaJuridica as NaturalezaJuridica" & vbCrLf
		Sql += ",IntAjustaDias as AjustaDias" & vbCrLf
		Sql += ",IntIbcVacacionesMes as VacacionesMes" & vbCrLf
		Sql += ",DatFechaExoneracion as FechaExoneracion" & vbCrLf
		Sql += ",IntIdentificacionAlt as IdentificacionAlt" & vbCrLf
		Sql += ",IntVlrFondoSolidaridad as VlrFondoSolidaridad" & vbCrLf
		Sql += ",IntFormulasLiqDef as FormulasLiqDef" & vbCrLf
		Sql += ",StrArp	as Arp" & vbCrLf
		Sql += ",StrNovedadProducto	as NovedadProducto" & vbCrLf
		Sql += ",StrProductoSeguridadSocial	as ProductoSeguridadSocial" & vbCrLf
		Sql += ",StrProdutoPrestacionesSociales	as ProdutoPrestacionesSociales" & vbCrLf
		Sql += ",StrConceptoBasico	as ConceptoBasico" & vbCrLf
		Sql += ",StrConceptoBasicoTurno	as ConceptoBasicoTurno" & vbCrLf
		Sql += ",StrConceptoCesantias as ConceptoCesantias" & vbCrLf
		Sql += ",StrConceptoIntCesantias as ConceptoIntCesantias" & vbCrLf
		Sql += ",StrConceptoVacaciones	as ConceptoVacaciones" & vbCrLf
		Sql += ",StrConceptoVacacionesCom	as ConceptoVacacionesCom" & vbCrLf
		Sql += ",StrConceptoVacacionesDef	as ConceptoVacacionesComDef" & vbCrLf
		Sql += ",StrConceptoVacacionesAnt	as ConceptoVacacionesAnt" & vbCrLf
		Sql += ",StrConceptoVacaAnticipada	as ConceptoVacaAnticipada" & vbCrLf
		Sql += ",StrConceptoPriVac	as ConceptoPriVac" & vbCrLf
		Sql += ",StrConceptoApoyoSostenimiento	as ConceptoApoyoSostenimiento" & vbCrLf
		Sql += ",StrConceptoPrima as ConceptoPrima" & vbCrLf
		Sql += ",StrConceptoIndemnizacion as ConceptoIndemnizacion" & vbCrLf
		Sql += ",StrConceptoEG as ConceptoEG" & vbCrLf
		Sql += ",IntDiasEGInicial as DiasEGInicial" & vbCrLf
		Sql += ",StrConceptoEGFinal as ConceptoEGFinal" & vbCrLf
		Sql += ",StrConceptoLM as ConceptoLM" & vbCrLf
		Sql += ",StrConceptoLNR as ConceptoLNR" & vbCrLf
		Sql += ",StrConceptoAUS as ConceptoAUS" & vbCrLf
		Sql += ",StrConceptoAT as ConceptoAT" & vbCrLf
		Sql += ",StrCHorasOD as ConceptoHorasOD" & vbCrLf
		Sql += ",StrCHorasON as ConceptoHorasON" & vbCrLf
		Sql += ",StrCHorasFD as ConceptoHorasFD" & vbCrLf
		Sql += ",StrCHorasFN as ConceptoHorasFN" & vbCrLf
		Sql += ",StrCHorasED as ConceptoHorasED" & vbCrLf
		Sql += ",StrCHorasEN as ConceptoHorasEN" & vbCrLf
		Sql += ",StrCHorasEFD as ConceptoHorasEFD" & vbCrLf
		Sql += ",StrCHorasEFN as ConceptoHorasEFN" & vbCrLf
		Sql += ",IntFormatoDocumentoNom as FormatoPlanillaPago" & vbCrLf
		Sql += ",IntFormatoCesantias as FormatoCesantias" & vbCrLf
		Sql += ",IntFormatoCesantiasAnt as FormatoCesantiasAnt" & vbCrLf
		Sql += ",IntFormatoPrima as FormatoPrima" & vbCrLf
		Sql += ",IntFormatoDocumentoCaso as FormatoCaso" & vbCrLf
		Sql += ",IntFormatoLiquidacionDef as FormatoLiquidacionDef" & vbCrLf
		Sql += ",IntFormatoCertificadoLab as FormatoCertificadoLab" & vbCrLf
		Sql += ",IntFormatoSaldoContable as FormatoSaldoContable" & vbCrLf
		Sql += ",IntCasoValidaContrato as CasoValidaContrato" & vbCrLf

		Sql += ",StrFormatoCantidadN	as FormatoCantidadN" & vbCrLf
		Sql += ",StrFormatoValorN	as FormatoValorN" & vbCrLf
		Sql += ",IntDecimalesNom	as DecimalesNom" & vbCrLf
		Sql += ",IntTipoAportante	as TipoAportante" & vbCrLf
		Sql += ",IntDeduccionRteFte	as DeduccionRteFte" & vbCrLf
		Sql += ",StrCondicionEspecial	as CondicionEspecial" & vbCrLf
		Sql += ",IntVacNominaE as CargaVacNominaE" & vbCrLf

		' Pos
		Sql += ",IntInterfazCajon as InterfazCajon" & vbCrLf
		Sql += ",IntPCajon as CajonPuerto" & vbCrLf
		Sql += ",IntPCajonBs as CajonBs" & vbCrLf
		Sql += ",IntPCajonBDatos as CajonBDatos" & vbCrLf
		Sql += ",IntPCajonParidad as CajonParidad" & vbCrLf
		Sql += ",IntPCajonBParada as CajonBParada" & vbCrLf

		Sql += ",IntPBalanza as BalanzaPuerto" & vbCrLf
		Sql += ",IntPBalanzaBs as BalanzaBs" & vbCrLf
		Sql += ",IntPBalanzaBDatos as BalanzaBDatos" & vbCrLf
		Sql += ",IntPBalanzaParidad as BalanzaParidad" & vbCrLf
		Sql += ",IntPBalanzaBParada as BalanzaBParada" & vbCrLf
		Sql += ",IntPBalanzaTipo as BalanzaTipo" & vbCrLf
		Sql += ",IntPBalanzaFactor as BalanzaFactor" & vbCrLf
		Sql += ",StrPBalanzaComPesa as BalanzaComPesa" & vbCrLf
		Sql += ",StrPBalanzaComLector as BalanzaComLector" & vbCrLf
		Sql += ",IntFormatoRetiroPos as FormatoPos" & vbCrLf
		Sql += ",IntMostrarBanco as MostrarBanco" & vbCrLf
		Sql += ",IntCorreoPos as CorreoPos" & vbCrLf
		Sql += ",IntManejaMesas as ManMesas" & vbCrLf
		Sql += ",IntModificaFpago as ModificaFpago" & vbCrLf
		Sql += ",IntSeparaCuenta as SeparaCuenta" & vbCrLf
		Sql += ",IntCreaMaestroPV as CreaMaestroPV" & vbCrLf
		Sql += ",StrPOSParametro1 as POSParametro1" & vbCrLf
		Sql += ",StrPOSParametro2 as POSParametro2" & vbCrLf
		Sql += ",StrPOSParametro1Destino as POSParametro1Destino" & vbCrLf
		Sql += ",StrPOSParametro2Destino as POSParametro2Destino" & vbCrLf
		Sql += ",IntAnchoImagenTactil as AnchoImagenTactil" & vbCrLf
		Sql += ",IntAltoImagenTactil as AltoImagenTactil" & vbCrLf
		Sql += ",IntTempxUsuario as TempxUsuario" & vbCrLf


		' CRM
		Sql += ",StrCrmParametro1	as CrmParametro1" & vbCrLf
		Sql += ",StrCrmParametro2	as CrmParametro2" & vbCrLf
		Sql += ",IntMostrarTransDoc	as MostrarTransDoc" & vbCrLf
		Sql += ",IntMostrarFecVen	as MostrarFecVen" & vbCrLf
		Sql += ",IntModFechas as ModFechas" & vbCrLf
		Sql += ",IntColorEstado as ColorEstado" & vbCrLf
		Sql += ",StrCrmParametro3	as CrmParametro3" & vbCrLf
		Sql += ",IntFecha1	as Fecha1" & vbCrLf
		Sql += ",IntFecha2	as Fecha2" & vbCrLf
		Sql += ",IntFecha3	as Fecha3" & vbCrLf
		Sql += ",IntFecha4	as Fecha4" & vbCrLf
		Sql += ",StrDesFecha1	as DesFecha1" & vbCrLf
		Sql += ",StrDesFecha2	as DesFecha2" & vbCrLf
		Sql += ",StrDesFecha3	as DesFecha3" & vbCrLf
		Sql += ",StrDesFecha4	as DesFecha4" & vbCrLf

		' Costo
		'SQL += ",IntValidaCosto	as ValidaCosto"
		Sql += ",IntActualizaPrecio1	as PrecioPorCosto" & vbCrLf
		Sql += ",IntReordenar	as Reordenar" & vbCrLf
		Sql += ",IntActualizaPrecioAuto	as PrecioAuto" & vbCrLf
		Sql += ",IntActualizaConPrecio1	as ActualizaConPrecio1" & vbCrLf
		Sql += ",IntPorPrecio2	as PorPrecio2" & vbCrLf
		Sql += ",IntPorPrecio3	as PorPrecio3" & vbCrLf
		Sql += ",IntPorPrecio4	as PorPrecio4" & vbCrLf
		Sql += ",IntPorPrecio5	as PorPrecio5" & vbCrLf
		Sql += ",IntPorPrecio6	as PorPrecio6" & vbCrLf
		Sql += ",IntPorPrecio7	as PorPrecio7" & vbCrLf
		Sql += ",IntPorPrecio8	as PorPrecio8" & vbCrLf
		Sql += ",IntIncluyeDescuentoenCosto	as IncluyeDescuentoEnCosto" & vbCrLf
		Sql += ",IntFormaCosteo	as PorDivision" & vbCrLf
		Sql += ",IntPorUtilidadSobreVenta	as PorUtilidadVenta" & vbCrLf
		'Strsql = "UPDATE TblCostoVentas SET TblCostoVentas.IntPorcentaje = (IntUtilidadTotal / IntValorTotal)"

		' Defecto
		Sql += ",IntDefaultReg	as DefaultReg" & vbCrLf
		Sql += ",TblBancosDef	as BancosDef" & vbCrLf
		Sql += ",TblCiudadesDef	as CiudadesDef" & vbCrLf
		Sql += ",TblSectoresDef	as SectoresDef" & vbCrLf
		Sql += ",TblBarriosDef	as BarriosDef" & vbCrLf
		Sql += ",TblVendedoresDef	as VendedoresDef" & vbCrLf
		Sql += ",TblBodegasDef	as BodegasDef" & vbCrLf
		Sql += ",TblTiposTerceroDef	as TiposTerceroDef" & vbCrLf
		Sql += ",TblEntidadesDef	as EntidadesDef" & vbCrLf
		Sql += ",TblFormasDePAgoDef	as FormasDePagoDef" & vbCrLf
		Sql += ",TblFormaDefPagoPSE as FormaDefPagoPSE" & vbCrLf
		Sql += ",TblFormaDefPagoTaCredito	as FormaDefPagoTaCredito" & vbCrLf
		Sql += ",TblFPAnticipoDef	as FPAnticipoDef" & vbCrLf
		Sql += ",TblTerParametro1Def	as Terparametro1Def" & vbCrLf
		Sql += ",TblTerParametro2Def	as Terparametro2Def" & vbCrLf
		Sql += ",TblTercerosDef	as TercerosDef" & vbCrLf
		Sql += ",TblReferenciasDef	as ReferenciasDef" & vbCrLf
		Sql += ",TblClasesDef	as ClasesDef" & vbCrLf
		Sql += ",TblSucursalesDef	as SucursalesDef" & vbCrLf
		Sql += ",TblCCostoDef	as CCostoDef" & vbCrLf
		Sql += ",TblSubCCostoDef	as SubCCostoDef" & vbCrLf
		Sql += ",TblMonedasDef	as MonedasDef" & vbCrLf
		Sql += ",TblProductosDef	as ProductosDef" & vbCrLf
		Sql += ",TblTiposEventoDef	as TiposEventoDef" & vbCrLf
		Sql += ",TblNivelEventoDef	as NivelEventoDef" & vbCrLf
		Sql += ",TblEstadosDef	as EstadoDef" & vbCrLf
		Sql += ",TblEstadosCierre	as EstadosCierre" & vbCrLf
		Sql += ",TblTransportadoresDef	as TransportadorDef" & vbCrLf
		Sql += ",TblLineasDef as LineasDef" & vbCrLf
		Sql += ",TblGruposDef as GruposDef" & vbCrLf
		Sql += ",TblUnidadesDef	as UnidadesDef" & vbCrLf
		Sql += ",TblIvasDef	as IvasDef" & vbCrLf
		Sql += ",TblTiposDef as TiposDef" & vbCrLf
		Sql += ",TblImpuesto1Def as Impuesto1Def" & vbCrLf
		Sql += ",TblRetencionFteDef	as RetencionFteDef" & vbCrLf
		Sql += ",TblProdParametro1Def as TblProdParametro1Def" & vbCrLf
		Sql += ",TblConceptosPagoDef as ConceptosPagoDef" & vbCrLf
		Sql += ",TblConceptoPagoDFDef as ConceptoPagoDFDef" & vbCrLf
		Sql += ",TblConceptoPagoMVPDef as ConceptoPagoMVPDef" & vbCrLf
		Sql += ",TblCptoCambioMoneda as CambioMoneda" & vbCrLf
		Sql += ",TblCptoCambioMonedaCred as CambioMonedaCred" & vbCrLf
		Sql += ",TblActividadDef as ActividadDef" & vbCrLf
		Sql += ",TblCausasDef as CausasDef" & vbCrLf
		Sql += ",TblDiagnosticosDef as DiagnosticosDef" & vbCrLf
		Sql += ",IntTipoPersonaDef as TipoPersonaDef" & vbCrLf
		Sql += ",IntRegimenDef as RegimenDef" & vbCrLf
		Sql += ",LogoEnInformes as LogoEnInformes" & vbCrLf
		Sql += ",IntPlantillaDefault as PlantillaDefault" & vbCrLf
		Sql += ",TblTiposDocDef as TiposDocDef" & vbCrLf
		Sql += ",TblCajaDef as CajaDef" & vbCrLf
		Sql += ",TblTrTactilDef as TrTactilDef" & vbCrLf
		Sql += ",StrTerTipoIdDef as TerTipoIdDef" & vbCrLf
		Sql += ",StrTerDireccionDef as TerDireccionDef" & vbCrLf
		Sql += ",StrTerMailDef as TerEmailDef" & vbCrLf
		Sql += ",StrTerTelefonoDef as TerTelefonoDef" & vbCrLf
		Sql += ",StrTerCodPostalDef as TerCodPostalDef" & vbCrLf
		Sql += ",IntTerDireccionDef as ReqDireccion" & vbCrLf
		Sql += ",IntTerTelefonoDef as ReqTelefono" & vbCrLf
		Sql += ",IntTerCodPostalDef as ReqCodPostal" & vbCrLf
		Sql += ",IntTerMailDef as ReqEmail" & vbCrLf

		' Email
		'Sql += ",StrmailEnvio	as MailEnvio" & vbCrLf
		'Sql += ",StrmailEnvioNombre	as MailEnvioNombre" & vbCrLf
		'Sql += ",StrCuentaEnvio	as CuentaEnvio" & vbCrLf
		'Sql += ",StrPwdmailEnvio	as PwdmailEnvio" & vbCrLf
		'Sql += ",StrHostEnvio	as HostEnvio" & vbCrLf
		'Sql += ",IntPuertoEnvio	as PuertoEnvio" & vbCrLf
		'Sql += ",BitSSlEnvio	as SSlEnvio" & vbCrLf
		'Sql += ",StrMailEnvioCCO	as MailEnvioCCO" & vbCrLf

		' Servidor Remoto
		Sql += ",StrServidorRemoto	as ServidorR" & vbCrLf
		Sql += ",StrBdRemota	as BdR" & vbCrLf
		Sql += ",StrUsrRemoto	as UsuarioR" & vbCrLf
		Sql += ",StrPwdRemoto	as PwdR" & vbCrLf
		Sql += ",IntModoAutRemoto	as ModoAutR" & vbCrLf

		' Estructurales
		'SQL += ",IntVinculadoUnico	as VinculadoUnico" & vbCrLf
		Sql += ",DatFechaAct as FechaAct" & vbCrLf

		'Hgi CRM

		Sql += ",StrTitulo1	as TituloSmart" & vbCrLf
		Sql += ",StrBoton	as Boton" & vbCrLf
		Sql += ",IntVisibleDocTer	as VisibleDocTer" & vbCrLf
		Sql += ",IntVisibleCodEmp	as VisibleCodEmp" & vbCrLf
		Sql += ",IntVisibleCodCom	as VisibleCodCom" & vbCrLf
		Sql += ",IntColorSmart	as ColorSmart" & vbCrLf
		Sql += ",IntCargaVisible as CargaVisible" & vbCrLf
		Sql += ",StrPlantilla as Plantilla" & vbCrLf
		Sql += ",IntPlantillaEcomerce as PlantillaEcomerce" & vbCrLf
		Sql += ",IntTiempo as Tiempo" & vbCrLf
		Sql += ",LogoSmart as LogoSmart" & vbCrLf
		Sql += ",StrRutaTerminos as RutaTerminos" & vbCrLf
		Sql += ",StrRutaManual as RutaManual" & vbCrLf
		Sql += ",StrRutaOtros as RutaOtrosTerminos" & vbCrLf
		Sql += ",StrDescripcionOtros as OtrosTerminos" & vbCrLf
		Sql += ",StrInicioUsuarioExterno as UsuarioExterno" & vbCrLf
		Sql += ",StrInicioUsuarioInterno as UsuarioInterno" & vbCrLf
		Sql += ",StrTransaccionDocCRM as TransaccionDocCRM" & vbCrLf
		Sql += ",StrPerfilCrmUsuarioExterno as PerfilCrmUsuarioExterno" & vbCrLf
		Sql += ",StrUrlCrm as UrlCrm" & vbCrLf
		Sql += ",IntResumenCompraEcommerce as CargarResumCompras" & vbCrLf
		Sql += ",IntNotificaVendedorEcommerce as NotifComprasVendedor" & vbCrLf


		'movil/Servicios Web
		Sql += ",IntTiempoToken as TiempoToken" & vbCrLf
		Sql += ",IntMovilCampo1 as MovilCampo1" & vbCrLf
		Sql += ",IntMovilCampo2 as MovilCampo2" & vbCrLf
		Sql += ",IntMovilCampo3 as MovilCampo3" & vbCrLf
		Sql += ",IntMovilCampo4 as MovilCampo4" & vbCrLf
		Sql += ",IntMostrarSaldoCero as MostrarSaldoCero" & vbCrLf
		Sql += ",IntEstadoPedidoMovil as EstadoPedidoMovil" & vbCrLf
		Sql += ", IntTiempoSincronizacion as TiempoSincronizacion"
		Sql += ",IntPedidosEnCupoCartera as PedidosEnCupoCartera" & vbCrLf
		Sql += ",IntInformacionXempresa as InformacionXEmpresa" & vbCrLf
		Sql += ",StrCrmParametro4	as CrmParametro4" & vbCrLf

		'ecomerce
		Sql += ",StrTransaccionDocEcommerce as TransaccionDoc" & vbCrLf
		Sql += ",StrTerceroDocEcommerce as TerceroDoc" & vbCrLf
		Sql += ",StrVendedorDocEcommerce as VendedorDoc" & vbCrLf
		Sql += ",StrBodegaDocEcommerce as BodegaDoc" & vbCrLf
		Sql += ",StrRutaFisica as RutaFisica" & vbCrLf
		Sql += ",IntCodigoProductoEcommerce as CodigoProductoEcommerce" & vbCrLf
		Sql += ",IntPreferenciaTransportadora as PreferenciaTransportadora" & vbCrLf
		Sql += ",StrWhatsapp as Whatsapp" & vbCrLf

		'Gestion Contraseñas
		Sql += ",IntSeguridadContraseñas as SeguridadContraseñas" & vbCrLf

		Sql += "From TblEmpresas" & vbCrLf
		Sql += "Where IntIdEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

		Return Sql
	End Function

	Public Sub ToolTip()
		Forma.TblHorasOD.TxtClave.ToolTip = "Horas Diurno"
		Forma.TblHorasON.TxtClave.ToolTip = "Horas Nocturna"
		Forma.TblHorasFD.TxtClave.ToolTip = "Horas Festivas Diurno"
		Forma.TblHorasFN.TxtClave.ToolTip = "Horas Festivas Nocturna"
		Forma.TblHorasED.TxtClave.ToolTip = "Horas Extras Diurno"
		Forma.TblHorasEN.TxtClave.ToolTip = "Horas Estras Nocturna"
		Forma.TblHorasEFD.TxtClave.ToolTip = "Horas Extras Festivas Diurno"
		Forma.TblHorasEFN.TxtClave.ToolTip = "Horas Extras Festivas Nocturna"
		Forma.TblIntCesantias.TxtClave.ToolTip = "Intereces de Cesantias"
		Forma.TblEGInicial.TxtClave.ToolTip = "Concepto para la Incapacidad General inicial"
		Forma.TblEGFinal.TxtClave.ToolTip = "Concepto para la Incapacidad General final"
		Forma.TblLM.TxtClave.ToolTip = "Licencia de Materniada"
		Forma.TblLNR.TxtClave.ToolTip = "Licencia No Remunarada"
		Forma.TblAUS.TxtClave.ToolTip = "Ausentismo"
		Forma.TblAT.TxtClave.ToolTip = "Accidente de Trabajo"
		Forma.TblVacacionesCom.TxtClave.ToolTip = "Vacaciones Compensadas"
		Forma.TblVacacionesComDef.TxtClave.ToolTip = "Vacaciones Compensadas en Liquidación Definitiva"
		Forma.TblVacacionesAnt.TxtClave.ToolTip = "Vacaciones Año Anterior"
		Forma.TblVacAnticipadas.TxtClave.ToolTip = "Vacaciones Anticipadas"
		Forma.TblPriVacaciones.TxtClave.ToolTip = "Prima de Vacaciones"
	End Sub



	Public Sub EstablecerFormatos()
		Dim CMDFORTipo4 As New Cl_EjecutarSQL
		Dim CMDFORTipo5 As New Cl_EjecutarSQL
		Dim CMDFORTipo6 As New Cl_EjecutarSQL
		Dim CMDFORTipo7 As New Cl_EjecutarSQL
		Dim CMDFORTipo8 As New Cl_EjecutarSQL
		Dim CMDFORTipo9 As New Cl_EjecutarSQL
		Dim CMDFORTipo10 As New Cl_EjecutarSQL
		Dim CMDFORTipo11 As New Cl_EjecutarSQL
		Dim CMDFORTipo12 As New Cl_EjecutarSQL
		Dim CMDFORTipo13 As New Cl_EjecutarSQL
		Dim CMDFORTipo14 As New Cl_EjecutarSQL
		Dim CMDFORTipo15 As New Cl_EjecutarSQL
		Dim CMDFORTipoCerLab As New Cl_EjecutarSQL
		Dim CMDFORTipoSalCon As New Cl_EjecutarSQL

		Dim SQL As String
		SQL = Cl_FuncionesBD.GetFormato(4)
		With Forma.CboFormatoCon
			.Properties.DisplayMember = "Formato"
			.Properties.ValueMember = "Formato"
			.Properties.DataSource = Nothing
			.Properties.DataSource = CMDFORTipo4.SelectSql(SQL)
			'.Properties.DropDownRows = CMDFOR.dt.Rows.Count
			'.Properties.Columns(0).Width = 100
		End With

		SQL = Cl_FuncionesBD.GetFormato(5)
		With Forma.CboFormatoPlanillaPago
			.Properties.DisplayMember = "Formato"
			.Properties.ValueMember = "Formato"
			.Properties.DataSource = Nothing
			.Properties.DataSource = CMDFORTipo5.SelectSql(SQL)

		End With

		SQL = Cl_FuncionesBD.GetFormato(6)
		With Forma.CboFormatoCaso
			.Properties.DisplayMember = "Formato"
			.Properties.ValueMember = "Formato"
			.Properties.DataSource = Nothing
			.Properties.DataSource = CMDFORTipo6.SelectSql(SQL)

		End With

		SQL = Cl_FuncionesBD.GetFormato(7)
		With Forma.CboProductoFormatoI
			.Properties.DisplayMember = "Formato"
			.Properties.ValueMember = "Formato"
			.Properties.DataSource = Nothing
			.Properties.DataSource = CMDFORTipo7.SelectSql(SQL)

		End With

		SQL = Cl_FuncionesBD.GetFormato(8)
		With Forma.CboTerceroFormato
			.Properties.DisplayMember = "Formato"
			.Properties.ValueMember = "Formato"
			.Properties.DataSource = Nothing
			.Properties.DataSource = CMDFORTipo8.SelectSql(SQL)

		End With

		SQL = Cl_FuncionesBD.GetFormato(8)
		With Forma.CboTerceroFormatoPuntos
			.Properties.DisplayMember = "Formato"
			.Properties.ValueMember = "Formato"
			.Properties.DataSource = Nothing
			.Properties.DataSource = CMDFORTipo8.SelectSql(SQL)

		End With

		SQL = Cl_FuncionesBD.GetFormato(9)
		With Forma.CboFormatoVotosPH1
			.Properties.DisplayMember = "Formato"
			.Properties.ValueMember = "Formato"
			.Properties.DataSource = Nothing
			.Properties.DataSource = CMDFORTipo9.SelectSql(SQL)

		End With

		SQL = Cl_FuncionesBD.GetFormato(10)
		With Forma.CboFormatoCesantias1
			.Properties.DisplayMember = "Formato"
			.Properties.ValueMember = "Formato"
			.Properties.DataSource = Nothing
			.Properties.DataSource = CMDFORTipo10.SelectSql(SQL)

		End With

		SQL = Cl_FuncionesBD.GetFormato(14)
		With Forma.CboFormatoCesantiasAnt
			.Properties.DisplayMember = "Formato"
			.Properties.ValueMember = "Formato"
			.Properties.DataSource = Nothing
			.Properties.DataSource = CMDFORTipo14.SelectSql(SQL)

		End With

		SQL = Cl_FuncionesBD.GetFormato(13)
		With Forma.CboFormatoPrima
			.Properties.DisplayMember = "Formato"
			.Properties.ValueMember = "Formato"
			.Properties.DataSource = Nothing
			.Properties.DataSource = CMDFORTipo13.SelectSql(SQL)

		End With

		SQL = Cl_FuncionesBD.GetFormato(11)
		With Forma.CboFormatoLiqDef
			.Properties.DisplayMember = "Formato"
			.Properties.ValueMember = "Formato"
			.Properties.DataSource = Nothing
			.Properties.DataSource = CMDFORTipo11.SelectSql(SQL)

		End With

		SQL = Cl_FuncionesBD.GetFormato(12)
		With Forma.CboFormatoPos
			.Properties.DisplayMember = "Formato"
			.Properties.ValueMember = "Formato"
			.Properties.DataSource = Nothing
			.Properties.DataSource = CMDFORTipo12.SelectSql(SQL)
		End With

		SQL = Cl_FuncionesBD.GetFormato(15)
		With Forma.CboFormatoChequeo
			.Properties.DisplayMember = "Formato"
			.Properties.ValueMember = "Formato"
			.Properties.DataSource = Nothing
			.Properties.DataSource = CMDFORTipo15.SelectSql(SQL)

		End With
		With Forma.CboFormatoTraslado
			.Properties.DisplayMember = "Formato"
			.Properties.ValueMember = "Formato"
			.Properties.DataSource = Nothing
			.Properties.DataSource = CMDFORTipo15.SelectSql(SQL)

		End With

		SQL = Cl_FuncionesBD.GetFormato(16)
		With Forma.CboFormatoCerLab
			.Properties.DisplayMember = "Formato"
			.Properties.ValueMember = "Formato"
			.Properties.DataSource = Nothing
			.Properties.DataSource = CMDFORTipoCerLab.SelectSql(SQL)

		End With

		SQL = Cl_FuncionesBD.GetFormato(17)
		With Forma.CboFormatoSalCon
			.Properties.DisplayMember = "Formato"
			.Properties.ValueMember = "Formato"
			.Properties.DataSource = Nothing
			.Properties.DataSource = CMDFORTipoSalCon.SelectSql(SQL)
		End With

	End Sub

	''' <summary>
	''' Carga las imagenes asociadas al producto
	''' </summary>
	''' <remarks></remarks>
	Public Sub GetImagenes()
		Dim Sql As String = ""
		Forma.CmdImagenes = New Cl_EjecutarSQL()
		Try

			Sql = "SELECT IntEmpresa as Empresa" & vbCrLf
			Sql += ",StrTabla as Tabla" & vbCrLf
			Sql += ",StrIdCodigo as Codigo" & vbCrLf
			Sql += ",StrDescripcion as Descripcion" & vbCrLf
			Sql += ",IntOrden as Orden" & vbCrLf
			Sql += ",StrArchivo as Archivo" & vbCrLf
			Sql += ",Imagen as Imagen" & vbCrLf
			Sql += "From TblImagenes" & vbCrLf
			Sql += "Where StrTabla = 'TblEmpresas'"
			Sql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			With Forma.DgrImagenes
				.DataSource = Nothing
				.DataSource = Forma.CmdImagenes.SelectSqlDataSet(Sql, "TB1").Tables("TB1")
				Forma.CmdImagenes.ds.Tables(0).Columns("Codigo").DefaultValue = "12"
				Forma.CmdImagenes.ds.Tables(0).Columns("Tabla").DefaultValue = "TblEmpresas"
				Forma.CmdImagenes.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
				.GridView1.Columns("Codigo").Visible = False
				.GridView1.Columns("Tabla").Visible = False
				.GridView1.Columns("Imagen").Visible = False
				.GridView1.Columns("Empresa").Visible = False
				.GridView1.Columns("Archivo").Width = 200
				Forma.DgrImagenes.AltoAnchoGrid(500, 500, 7)
				.PonerFormatoColumna("Archivo", Forma.FormatoBtn)
				Forma.DgrImagenes.Formatogrid(False)
			End With
			Forma.DgrImagenes.Focus()
		Catch ex As Exception
			Throw
		End Try
	End Sub
	Public Sub GetCorreos()
		Dim Sql As String = ""
		Forma.CmdCorreos = New Cl_EjecutarSQL()
		Try

			Sql = "SELECT IntIdEmpresa as Empresa" & vbCrLf
			Sql += ",StrTipoCorreo	as TipoCorreo" & vbCrLf
			Sql += ",StrmailEnvio as EmailRemite" & vbCrLf
			Sql += ",StrmailEnvioNombre	as NombreRemite" & vbCrLf
			Sql += ",StrCuentaEnvio	as Cuenta" & vbCrLf
			'Sql += ",IntPuertoEnvio	as PuertoEnvio" & vbCrLf
			'Sql += ",StrPwdmailEnvio	as Pwd" & vbCrLf
			'Sql += ",StrHostEnvio	as Host" & vbCrLf
			'Sql += ",BitSSlEnvio	as HabilitarSSl" & vbCrLf
			Sql += ",StrMailEnvioCCO	as MailCCO" & vbCrLf
			Sql += " from TblParametrosCorreo" & vbCrLf
			Sql += "Where IntIdEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			With Forma.DgrCorreos
				.DataSource = Nothing
				.DataSource = Forma.CmdCorreos.SelectSqlDataSet(Sql, "TB1").Tables("TB1")
				Forma.CmdCorreos.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
				.GridView1.Columns("Empresa").Visible = False
				.GridView1.Columns("TipoCorreo").Tag = "TblTiposCorreo"
				.GridView1.Columns("TipoCorreo").Width = 40
				Dim clave As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
				clave.PasswordChar = Convert.ToChar("*")
				'.GridView1.Columns("Pwd").ColumnEdit = clave
				.GridView1.Columns("EmailRemite").Width = 100
				.GridView1.Columns("NombreRemite").Width = 100
				.GridView1.Columns("Cuenta").Width = 100
				'.GridView1.Columns("Pwd").Width = 80
				'.GridView1.Columns("Host").Width = 150
				.GridView1.Columns("MailCCO").Width = 100

			End With
			Forma.DgrCorreos.Focus()
		Catch ex As Exception
			Throw
		End Try
	End Sub
	''' <summary>
	''' consulta los parametros de envio de SMS
	''' </summary>
	''' <remarks></remarks>
	Public Sub GetSms()
		Dim Sql As String = ""
		Forma.CmdSMS = New Cl_EjecutarSQL()
		Try

			Sql = "SELECT IntIdEmpresa as Empresa" & vbCrLf
			Sql += ",StrSerial	as Serial" & vbCrLf
			Sql += ",StrHostEnvio	as Host" & vbCrLf
			Sql += " from TblParametrosSms" & vbCrLf
			Sql += "Where IntIdEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			With Forma.DgrSms
				.DataSource = Nothing
				.DataSource = Forma.CmdSMS.SelectSqlDataSet(Sql, "TB1").Tables("TB1")
				Forma.CmdSMS.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
				.GridView1.Columns("Empresa").Visible = False
				.GridView1.Columns("Serial").Width = 150
				.GridView1.Columns("Host").Width = 150

			End With
			Forma.DgrSms.Focus()
		Catch ex As Exception
			Throw
		End Try
	End Sub
	''' <summary>
	''' retorna las plantillas para los correos
	''' </summary>
	Public Sub GetPlantillas()
		Dim Sql As String = ""
		Forma.CmdPlantillas = New Cl_EjecutarSQL()

		With Forma.RepTipoPlantillaCorreo
			.DisplayMember = "Descripcion"
			.ValueMember = "Codigo"
			.DataSource = Cl_Funciones.GetDatosFijos("PlatillaCorreo")
			.PopulateColumns()
			Try
				.Columns(0).Visible = False
				.Columns(2).Visible = False
			Catch ex As Exception
			End Try
		End With

		Try

			Sql = "SELECT IntEmpresa as Empresa" & vbCrLf
			Sql += ",IntTipoPlantilla as Plantilla" & vbCrLf
			Sql += ",StrTitulo	as Titulo" & vbCrLf
			Sql += ",StrMensaje as Mensaje " & vbCrLf
			Sql += " from TblPlantillaCorreo" & vbCrLf
			Sql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			With Forma.DgrPlantillas
				.DataSource = Nothing
				.DataSource = Forma.CmdPlantillas.SelectSqlDataSet(Sql, "TB1").Tables("TB1")
				Forma.CmdPlantillas.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
				.GridView1.Columns("Empresa").Visible = False
				.GridView1.Columns("Plantilla").ColumnEdit = Forma.RepTipoPlantillaCorreo
				.GridView1.Columns("Titulo").Width = 150
				.GridView1.Columns("Mensaje").Width = 250

			End With
			Forma.DgrPlantillas.Focus()
		Catch ex As Exception
			Throw
		End Try
	End Sub
	Public Sub GetTemporales()
		Dim Strsql As String
		Forma.CMDTemporales1 = New Cl_EjecutarSQL(1)
		Try

			Strsql = "select IntEmpresa as Empresa" & vbCrLf
			Strsql += ",IntDocumento as Documento" & vbCrLf
			Strsql += "from TblPendientes" & vbCrLf
			Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf


			If Forma.HgiText1.Text <> "fd" Then

				With Forma.CMDTemporales1


					Forma.DgrDocTemporales.MDefecto()
					Forma.DgrDocTemporales.DataSource = Nothing
					Forma.DgrDocTemporales.DataSource = .SelectSqlDataSet(Strsql, "TB1").Tables(0)

					'DgrImpuestos.DataSource = CMDImpuestos.SelectSqlDataSet(Strsql, "TB1").Tables(0)
					.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual

				End With




				With Forma.DgrDocTemporales.GridView1

					.Columns("Empresa").Visible = False

					Forma.DgrDocTemporales.Formatogrid(False)
					Forma.DgrDocTemporales.AltoAnchoGrid(600, 600, 8)

					' DgrTemporales.PonerFormatoColumna("RetIva", Cl_VariablesGlobales.FormatoPorcentaje2)



					'.FocusedColumn = .Columns(3)
				End With
			End If

		Catch ex As Exception
			Throw
		End Try

	End Sub
	Public Sub GetDispositivos1()
		Dim Strsql As String
		Forma.CMDDispositivos = New Cl_EjecutarSQL(1)
		Try

			Strsql = "select StrIdDispositivo as Id" & vbCrLf
			Strsql += ",StrDescripcion as Descripcion" & vbCrLf
			Strsql += ",IntModelo as Modelo" & vbCrLf
			Strsql += ",StrIp as Ip" & vbCrLf
			Strsql += ",IntPuerto as Puerto" & vbCrLf
			Strsql += ",IntContrasena as Contraseña" & vbCrLf
			Strsql += "from TblDispositivos" & vbCrLf
			'Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf


			If Forma.HgiText1.Text <> "fd" Then

				With Forma.CMDDispositivos


					Forma.DgrDispositivos.MDefecto()
					Forma.DgrDispositivos.DataSource = Nothing
					Forma.DgrDispositivos.DataSource = .SelectSqlDataSet(Strsql, "TB1").Tables(0)
					.ds.Tables(0).Columns("Contraseña").DefaultValue = "0"
					'.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual

				End With




				With Forma.DgrDispositivos.GridView1

					'.Columns("Empresa").Visible = False

					Forma.DgrDispositivos.Formatogrid(False)
					.Columns("Id").Width = 50
					.Columns("Puerto").Width = 50
					.Columns("Contraseña").Width = 50
					.Columns("Descripcion").Width = 80
					.Columns("Modelo").Width = 80
					.Columns("Ip").Width = 80
					.Columns("Modelo").ColumnEdit = Cl_Funciones.GetHgiLookup("ModeloBiometrico", 2)
					'DgrDispositivos.AltoAnchoGrid(600, 600, 7)

					' DgrTemporales.PonerFormatoColumna("RetIva", Cl_VariablesGlobales.FormatoPorcentaje2)



					'.FocusedColumn = .Columns(3)
				End With
			End If

		Catch ex As Exception
			Throw
		End Try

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
				Archivo = .GetRowCellValue(.FocusedRowHandle, "Archivo").ToString()
			End With
		Catch ex As Exception
			Archivo = ""
		End Try

		Try
			Forma.HgiImagenes.PicFoto.Image = Image.FromFile(Archivo)
		Catch ex As Exception
			Try
				With Forma.DgrImagenes.GridView1
					imagen = CType(.GetRowCellValue(.FocusedRowHandle, "Imagen"), Byte())
				End With
				Forma.HgiImagenes.PicFoto.Image = Bytes_Imagen(imagen)
			Catch ex1 As Exception

			End Try

		End Try
	End Sub
	''' <summary>
	''' Convierte una imagen que esta en una ruta fisica a Byte
	''' </summary>
	''' <param name="Foto">imagen fisica</param>
	''' <returns>Arreglo de Byte</returns>
	''' <remarks></remarks>
	Public Function Imagen_Bytes(ByVal Foto As Image) As Byte()
		If Not Foto Is Nothing Then
			Dim Codi As New IO.MemoryStream
			Foto.Save(Codi, Imaging.ImageFormat.Jpeg)
			Return Codi.GetBuffer
		Else
			Return Nothing
		End If
	End Function
	''' <summary>
	''' Convertir un byte[] en una imagen
	''' </summary>
	''' <param name="Foto">byte[]</param>
	''' <returns>imagen</returns>
	''' <remarks></remarks>
	Public Function Bytes_Imagen(ByVal Foto As Byte()) As Image
		If Not Foto Is Nothing Then
			Dim Codi As New IO.MemoryStream(Foto)
			Dim resultado As Image = Image.FromStream(Codi)
			Return resultado
		Else
			Return Nothing
		End If
	End Function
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
	Public Sub GetCorreosPos()
		Dim Sql As String = ""
		Forma.CmdCorreosPos = New Cl_EjecutarSQL()

		With Forma.RepTiposCorreos
			.DisplayMember = "Descripcion"
			.ValueMember = "Codigo"
			.DataSource = Cl_Funciones.GetDatosFijos("CorreosTipoProceso")
			.PopulateColumns()
			Try
				.Columns(0).Visible = False
				.Columns(2).Visible = False
			Catch ex As Exception
			End Try
		End With

		Try

			Sql = "SELECT StrUsuario as Usuario" & vbCrLf
			Sql += " ,IntTipoProceso as TipoProceso" & vbCrLf
			Sql += " from TblCorreosPos" & vbCrLf
			With Forma.DgrEnvioUsuarios
				.DataSource = Nothing
				.DataSource = Forma.CmdCorreosPos.SelectSqlDataSet(Sql, "TB1").Tables("TB1")
				Forma.DgrEnvioUsuarios.GridView1.Columns("Usuario").Tag = "TblUsuarios"
				Forma.DgrEnvioUsuarios.GridView1.Columns("Usuario").ColumnEdit = Cl_Funciones.GetHgiLookup("TblUsuarios", 2)
				Forma.DgrEnvioUsuarios.GridView1.Columns("Usuario").Width = 200
				.GridView1.Columns("TipoProceso").ColumnEdit = Forma.RepTiposCorreos
			End With
			Forma.DgrCorreos.Focus()
		Catch ex As Exception
			Throw
		End Try
	End Sub
	Public Sub GetParametrosContraseña()
		Forma.CMDContraseñas = New Cl_EjecutarSQL()
		LECTOR = New BindingSource

		Dim Sql As String = ""
		Try
			Sql = "SELECT IntIdEmpresa as Empresa" & vbCrLf
			Sql += ",IntRequisitoComplejidad as RequisitoComplejidad" & vbCrLf
			Sql += ",IntMayuscula as Mayuscula" & vbCrLf
			Sql += ",IntNumero as Numero" & vbCrLf
			Sql += ",IntCaracterEspecial as CaracterEspecial" & vbCrLf
			Sql += ",IntVigencia as Vigencia" & vbCrLf
			Sql += ",IntDiasVigencia as DiasVigencia" & vbCrLf
			Sql += ",IntAlertaVigencia as AlertaVigencia" & vbCrLf
			Sql += ",IntDiasAlerta as DiasAlerta" & vbCrLf
			Sql += ",IntHistorial as Historial" & vbCrLf
			Sql += ",IntNumeroContraseñas as NumeroContraseña" & vbCrLf
			Sql += ",IntLongitud as Longitud" & vbCrLf
			Sql += ",IntCantidadLogitud as CantidadLongitud" & vbCrLf
			Sql += " from TblParametrosContraseña" & vbCrLf
			'Sql += "Where IntIdEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

			LECTOR.DataSource = Forma.CMDContraseñas.SelectSqlDataSet(Sql, "TB1").Tables("TB1")
			LECTOR.MoveFirst()

			With Forma
				.ChkComplejidadPwd.DataBindings.Add(New Binding("Checked", LECTOR, "RequisitoComplejidad", True))
				.ChkMayusPwd.DataBindings.Add(New Binding("Checked", LECTOR, "Mayuscula", True))
				.ChkNumeroPwd.DataBindings.Add(New Binding("Checked", LECTOR, "Numero", True))
				.ChkCaracterEspPwd.DataBindings.Add(New Binding("Checked", LECTOR, "CaracterEspecial", True))
				.ChkVigenciaPwd.DataBindings.Add(New Binding("Checked", LECTOR, "Vigencia", True))
				.TxtDiasVigenciaPwd.DataBindings.Add(New Binding("Text", LECTOR, "DiasVigencia", True))
				.ChkAlertaVigenciaPwd.DataBindings.Add(New Binding("Checked", LECTOR, "AlertaVigencia", True))
				.TxtDiasAlertaPwd.DataBindings.Add(New Binding("Text", LECTOR, "DiasAlerta", True))
				.ChkHistorialPwd.DataBindings.Add(New Binding("Checked", LECTOR, "Historial", True))
				.TxtNumContraseñas.DataBindings.Add(New Binding("Text", LECTOR, "NumeroContraseña", True))
				.ChkLongitudPwd.DataBindings.Add(New Binding("Checked", LECTOR, "Longitud", True))
				.TxtLongitud.DataBindings.Add(New Binding("Text", LECTOR, "CantidadLongitud", True))
			End With

		Catch ex As Exception
			Throw
		End Try
	End Sub

	Public Sub UpdateParametrosContraseña()
		Dim Sql As String = ""

		Try
			Sql = "UPDATE TblParametrosContraseña" & vbCrLf
			Sql += "SET IntRequisitoComplejidad =" & CInt(Forma.ChkComplejidadPwd.Checked) & vbCrLf
			Sql += ",IntMayuscula = " & CInt(Forma.ChkMayusPwd.Checked) & vbCrLf
			Sql += ",IntNumero =" & CInt(Forma.ChkNumeroPwd.Checked) & vbCrLf
			Sql += ",IntCaracterEspecial = " & CInt(Forma.ChkCaracterEspPwd.Checked) & vbCrLf
			Sql += ",IntVigencia = " & CInt(Forma.ChkVigenciaPwd.Checked) & vbCrLf
			Sql += ",IntDiasVigencia = " & Forma.TxtDiasVigenciaPwd.Text & vbCrLf
			Sql += ",IntAlertaVigencia =" & CInt(Forma.ChkAlertaVigenciaPwd.Checked) & vbCrLf
			Sql += ",IntDiasAlerta = " & Forma.TxtDiasAlertaPwd.Text & vbCrLf
			Sql += ",IntHistorial = " & CInt(Forma.ChkHistorialPwd.Checked) & vbCrLf
			Sql += ",IntNumeroContraseñas = " & Forma.TxtNumContraseñas.Text & vbCrLf
			Sql += ",IntLongitud = " & CInt(Forma.ChkLongitudPwd.Checked) & vbCrLf
			Sql += ",IntCantidadLogitud =" & Forma.TxtLongitud.Text & vbCrLf
			'Sql += "Where IntIdEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

			Cl_Funciones.EjecutaInstruccion(Sql, 0)
		Catch ex As Exception
			Throw
		End Try


	End Sub

	Public Sub GuardarParametrosContraseñas()
		Dim Sql As String = ""

		Try
			Sql = "INSERT INTO TblParametrosContraseña (" & vbCrLf
			Sql += "IntidEmpresa" & vbCrLf
			Sql += ",IntRequisitoComplejidad" & vbCrLf
			Sql += ", IntMayuscula" & vbCrLf
			Sql += ", IntNumero" & vbCrLf
			Sql += ", IntCaracterEspecial" & vbCrLf
			Sql += ", IntVigencia" & vbCrLf
			Sql += ", IntDiasVigencia" & vbCrLf
			Sql += ", IntAlertaVigencia" & vbCrLf
			Sql += ", IntDiasAlerta" & vbCrLf
			Sql += ", IntHistorial" & vbCrLf
			Sql += ", IntNumeroContraseñas" & vbCrLf
			Sql += ", IntLongitud" & vbCrLf
			Sql += ", IntCantidadLogitud" & vbCrLf
			Sql += ")" & vbCrLf
			Sql += "VALUES (" & 1 & vbCrLf
			Sql += "," & CInt(Forma.ChkComplejidadPwd.Checked) & vbCrLf
			Sql += ", " & CInt(Forma.ChkMayusPwd.Checked) & vbCrLf
			Sql += ", " & CInt(Forma.ChkNumeroPwd.Checked) & vbCrLf
			Sql += ", " & CInt(Forma.ChkCaracterEspPwd.Checked) & vbCrLf
			Sql += ", " & CInt(Forma.ChkVigenciaPwd.Checked) & vbCrLf
			Sql += ", " & Forma.TxtDiasVigenciaPwd.Text & vbCrLf
			Sql += ", " & CInt(Forma.ChkAlertaVigenciaPwd.Checked) & vbCrLf
			Sql += ", " & Forma.TxtDiasAlertaPwd.Text & vbCrLf
			Sql += ", " & CInt(Forma.ChkHistorialPwd.Checked) & vbCrLf
			Sql += ", " & Forma.TxtNumContraseñas.Text & vbCrLf
			Sql += ", " & CInt(Forma.ChkLongitudPwd.Checked) & vbCrLf
			Sql += ", " & Forma.TxtLongitud.Text & vbCrLf
			Sql += ")" & vbCrLf

			Cl_Funciones.EjecutaInstruccion(Sql, 0)

		Catch ex As Exception
			Throw
		End Try

	End Sub

	Public Sub ActualizaSeguridadEnCampos(opcionseg As Integer)

		Dim objAutenticacion As New HGIDataMigraciones.Migracion.ObjAutenticacion

		objAutenticacion.empresa_identificacion = Cl_VariablesGlobales.IdNitEmpresa
		objAutenticacion.bd_servidor = Cl_VariablesGlobales.ServidorSQL
		objAutenticacion.bd_nombre = Cl_VariablesGlobales.BaseDatosSql
		objAutenticacion.bd_usuario = Cl_VariablesGlobales.UsrSql
		objAutenticacion.bd_clave = Cl_VariablesGlobales.PwdSql
		objAutenticacion.app_codigo = Cl_VariablesGlobales.IdAplicativo
		objAutenticacion.app_edicion_codigo = Cl_VariablesGlobales.IdEdicion
		objAutenticacion.app_usuario = Cl_VariablesGlobales.Usuario.Usuario
		objAutenticacion.modo_control_serial = Cl_VariablesGlobales.ModoControlSerial

		HGIDataMigraciones.GestionPermisos.PermisosSeguridadCamposAdministrativo(objAutenticacion, opcionseg)

	End Sub
End Class
