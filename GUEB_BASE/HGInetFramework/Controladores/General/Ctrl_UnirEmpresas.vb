Imports FworkHgi
Public Class Ctrl_UnirEmpresas
    Public forma As FrmUnirEmpresas
    Public cmd As New Cl_EjecutarSQL
    Public cmdDestino As New Cl_EjecutarSQL
    Public Sub New(ByVal form As FrmUnirEmpresas)
        forma = form
    End Sub

    Public Sub BuscarBasesDatos()
        Try
            If Cl_VariablesGlobales.ServidorSQL <> "" Then
                'Abrir conexion con el servidor y establecer parametros iniciales
                Cl_VariablesGlobales.BarraProgresoMensaje1 = "Recuperando Bases de Datos"
                Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)
                Cl_Versiones.BasesDatosSQLServer(Cl_VariablesGlobales.ServidorSQL, forma.HgiRadioAut.EditValue, "", "", forma.CboBD)


                Cl_Funciones.PararBarraProgreso()
            End If
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Sub
    ''' <summary>
    ''' carga los datos de la empresa de destino
    ''' </summary>
    ''' <returns></returns>
    Public Function CargarEmpresas() As Boolean
        Dim Strsql As String

        Try

            Strsql = " Select IntIdEmpresa as Empresa " & vbCrLf
            Strsql += " , StrNit as Nit " & vbCrLf
            Strsql += " , StrEmpresa as Nombre " & vbCrLf
            Strsql += " , BitAutoGuardar as Enviar " & vbCrLf
            Strsql += " From TblEmpresas" & vbCrLf

            forma.DgrDetalle.DataSource = cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
            forma.DgrDetalle.Formatogrid(False)

        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Function
    ''' <summary>
    ''' carga las empresas de la empresa origen
    ''' </summary>
    ''' <returns></returns>
    Public Function CargarEmpresasDestino() As Boolean
        Dim Strsql2 As String

        Try

            Strsql2 = " Select IntIdEmpresa as Empresa " & vbCrLf
            Strsql2 += " , StrNit as Nit " & vbCrLf
            Strsql2 += " , StrEmpresa as Nombre " & vbCrLf
            Strsql2 += " , CAST(0 as Bit) as Eliminar " & vbCrLf
            Strsql2 += " From " & forma.CboBD.Text & ". " & "DBO.TblEmpresas" & vbCrLf


            forma.DgrDestino.DataSource = cmdDestino.SelectSqlDataSet(Strsql2, "TB1").Tables("TB1")
            forma.DgrDestino.Formatogrid(False)

        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Function



    Public Function EnviarInformacionEmpresa(ByVal DtEmpresas As DataTable) As Boolean
        Dim i As Integer
        Dim CodEmpresa As Integer
        Try
            For i = 0 To DtEmpresas.Rows.Count - 1
                CodEmpresa = GetEmpresaCodMaximo() + 1

                CrearInformacion(CodEmpresa, DtEmpresas.Rows(i)("Empresa"))
            Next
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function


    Private Sub CrearInformacion(PEmpresaNew As String, ByVal PEmpresaOrigen As String)
        Dim StrSql As String

        StrSql = " Drop TABLE Tmp"
        Cl_Funciones.EjecutaInstruccion(StrSql, 0)
        'se crea la nueva empresa
        StrSql = "Select * into Tmp" & vbCrLf
        StrSql += "From TblEmpresas" & vbCrLf
        StrSql += "Where IntIdEmpresa = '" & PEmpresaOrigen & "'" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(StrSql, 1)

        StrSql = "Update Tmp" & vbCrLf
        StrSql += "Set IntIdEmpresa = '" & PEmpresaNew & "'" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(StrSql, 1)

        StrSql = "Insert into " & forma.CboBD.Text & ". " & "DBO.TblEmpresas  ( IntIdEmpresa, StrEmpresa, StrTipoId, StrNit, StrDV, StrNombreComercial, StrDireccion, StrCiudad, StrTelefono, StrFax, StrMail, StrWeb, StrEan, IntRegimen, IntResp05, IntResp07, IntResp09, IntResp35, 
                         IntTipoPersona, IntNaturalezaJuridica, IntAutoRetenedor, IntGranContribuyente, IntNoManejaBasesReteFte, IntNoManejaBasesReteIva, strResolContri, StrActividad, IntTiempoTareas, IntDiasCopia, IntTipoPuntos, IntLogo, 
                         StrLogo, LogoEnInformes, IntPlantillaDefault, IntPlantillaEcomerce, Logo, Logo1, IntLogoPantalla, BitAutoGuardar, IntProcesosAdm, IntImagenes, IntSeparaCartera, IntSoloNetoInforme, IntSoloNetoCxC, IntSoloNetoCxP, 
                         IntDiasPorCuota, IntCalculaCartera, IntFormaCarteraCXP, IntActualizaCupo, IntAgrupaCarteraCxP, IntIniciaCarteraPeriodo, IntControlCupoCartera, IntCupoXDependencia, IntControlDiasCartera, IntDiasBloqueoCartera, 
                         IntCarteraPlazoMayor0, IntTipoCartera, IntCartera6Col, BitEdadXFDoc, StrTextoEstadoCuenta1, StrTextoEstadoCuenta2, IntPagosSinCartera, IntCalculaInteres, StrReferenciaIntereses, IntTasaInteres, IntInteresesXFraccion, 
                         IntInteresesEnTotal, IntFechaActualDoc, StrCodProcredito, StrCodDatacredito, StrTipoEntCifin, StrCodEntCifin, IntCodeudor, IntInfColumna1, IntInfColumna1_1, IntInfColumna2, IntInfColumna2_1, IntInfColumna3, IntInfColumna3_1, 
                         IntInfColumna4, IntInfColumna4_1, IntInfColumna5, IntInfColumna5_1, IntInfColumna6, StrCargoCartera, IntNetearInforme, StrTipoCuenta, StrDetCarteraCtaGasto, StrDetCarteraCtaDeterioro, StrDescSerie, StrDescSerie1, 
                         StrDescSerie2, StrDescSerie3, StrValidaSerie, StrDesAutoRetencion, StrValidaSerie1, StrValidaSerie2, StrValidaSerie3, IntFormatoChequeo, IntFormatoTraslado, IntKardexAut, IntProcesaPEntradas, IntValuacionInventario, 
                         IntInventarioPeriodico, IntInventarioLote, StrNombreLote, IntFechaLote, IntCostoLote, IntEanLoteAuto, IntDiasLote, IntInvTalla, StrInvDesTalla, IntInvColor, StrInvDesColor, IntFactorLote, IntUbicacionLote, IntUltUbicacionLote, 
                         IntPesoLote, IntUsuarioLote, IntFormaCosteo, IntValidaCosteoSalidas, IntManSerie, IntDocVal1, IntDocVal2, IntDocVal3, IntDocVal4, IntEnsambleRecalculaPrecio, IntEnsambleRecalculaCosto, IntNuevoAlImprimir, IntReimprimir, 
                         IntDocControlUbicacion, IntDocConsultaXUsuario, IntSeparaIva, IntTotalizaXLinea, IntRetencionporproducto, IntRecalculaVrUnitario, IntDocumentosGrabarAlImprimir, IntTotalizaCantidad, IntExportarAlImprimir, IntCasoAuto, 
                         IntDescLista, StrIvaGeneral, IntAnularImpreso, IntIncluyeDescuentoEnCosto, IntNitEnBeneficiario, IntInteresesPagos, IntAbreCajaF9, IntInterfazCajon, IntPCajon, IntPCajonBS, IntPCajonBDatos, IntPCajonParidad, 
                         IntPCajonBParada, IntPBalanza, IntPBalanzaBS, IntPBalanzaBDatos, IntPBalanzaParidad, IntPBalanzaBParada, IntPBalanzaTipo, IntPBalanzaFactor, StrPBalanzaComPesa, StrPBalanzaComLector, IntMostrarBanco, 
                         IntCorreoPos, IntManejaMesas, IntModificaFPago, IntImpresionPos, IntComisionRecProC, StrConceptoComision, IntComisionFechaVence, IntRestaNotasComisiones, IntImprimeComisionCero, StrFormatoValor, StrFormatoValorD, 
                         StrFormatoPorcentaje, StrFormatoValorContable, StrFormatoValorN, StrFormatoCantidad, StrFormatoCantidadN, StrFormatoPrecio, StrFormatoFecha, IntDecimalesInterfaz, IntDecimalesAdm, IntDecimalesAdmD, IntDecimalesCan, 
                         IntDecimalesPrecio, IntDecimalesPorcentaje, IntDecimalesVotos, IntDecimalesCon, IntDecimalesNom, IntImportarInterfaz, StrCuentaInventario, IntIndirectosXtercero, IntTercero2, IntConCuadra, IntDescuadreInterfaz, 
                         IntDigitosPlanContable, IntInterfazLinea, StrNombreActParametro1, IntActualizaValorConBase, IntTipoArchivoPlano, IntBloqueoDocumentoInterfaz, IntValDep, StrRepLegal, StrContador, StrRevisorFiscal, 
                         IntFormatoDocumentoCon, IntSaldoCero, IntPedidosXBodega, IntPedidosXLote, IntPedidosXTalla, IntPedidosXColor, IntPedidosXSerie, IntPedidosXSerie1, IntPedidosXDctoRef, IntPedidosXVinculado, IntTotalizaPedido, 
                         IntPedidosSoloSaldo, IntPedidoParcial, IntPedidoIniciaEnPeriodo, IntPedidoIgnoraNegativos, IntPedidosSoloTercero, IntPedidoCargaCeros, IntPedidoCargaCeros1, IntCtlExistenciasPedidos, IntVendedor0, IntSucursal0, 
                         IntCCosto0, IntSubCCosto0, StrServidorRemoto, StrBDRemota, StrUsrRemoto, StrPwdRemoto, IntModoAutRemoto, IntCrmManejaVersion, IntInTerValo, IntNovedadesPeriodo, IntPeriodosNom, StrArp, StrNovedadProducto, 
                         StrConceptoBasico, StrConceptoBasicoTurno, StrConceptoCesantias, StrConceptoIntCesantias, StrConceptoPrima, StrConceptoVacaciones, StrConceptoVacacionesDef, StrConceptoVacacionesCom, StrConceptoVacacionesAnt, 
                         StrConceptoVacaAnticipada, StrConceptoIndemnizacion, StrConceptoEG, StrConceptoEGFinal, IntDiasEGInicial, StrConceptoLM, StrConceptoLNR, StrConceptoAUS, StrConceptoAT, StrConceptoPriVac, StrCHorasOd, StrCHorasON, 
                         StrCHorasFD, StrCHorasFN, StrCHorasED, StrCHorasEN, StrCHorasEFD, StrCHorasEFN, IntPrimaAuxTte, IntCesantiasAuxTte, IntIbcVacacionesMes, IntLiqPorFecha, IntExoneracionParaf, IntTipoAportante, IntDestajo, 
                         IntFormulasLiqDef, IntIdentificacionAlt, IntVlrFondoSolidaridad, StrEmpleadoParametro1, IntCuentaDia31Vac, IntPagaDia31Vac, IntCargaVac, IntFestivosVacComp, IntFestivoVacaciones, IntVacAnticipadas, IntVacOtroPeriodo, 
                         IntVacPromBasico, IntVacacionesNomina, StrTextoLiquidacion, StrTextoVacaciones, IntLey1429, IntLey1604, IntAportesSLN, IntAjustaDias, IntRecargoNovedad, DatFechaExoneracion, IntDeduccionRteFte, 
                         IntFormatoDocumentoNom, IntFormatoCesantias, IntFormatoCesantiasAnt, IntFormatoPrima, IntFormatoLiquidacionDef, IntFormatoCertificadoLab, IntFormatoSaldoContable, IntFormatoDocumentoCaso, IntFormatoTercero, 
                         IntFormatoTerceroPuntos, IntFormatoProducto, IntFormatoVotosPh, IntFormatoRetiroPos, IntCasoValidaContrato, IntDefaultReg, TblActividadDef, TblBarriosDef, TblBancosDef, TblBodegasDef, TblCCostoDef, TblCausasDef, 
                         TblCiudadesDef, TblClasesDef, TblConceptosPagoDef, TblConceptoPagoDFDef, TblConceptoPagoMVPDef, TblCptoCambioMoneda, TblDiagnosticosDef, TblEntidadesDef, TblEstadosDef, TblEstadosCierre, TblFormasDePAgoDef, 
                         TblFormaDefPagoPSE, TblFormaDefPagoTaCredito, TblFPAnticipoDef, TblGruposDef, TblImpuesto1Def, TblIvasDef, TblLineasDef, TblMonedasDef, TblNivelEventoDef, TblProdParametro1Def, TblProdParametro2Def, 
                         TblProductosDef, TblReferenciasDef, TblRegimenLabDef, TblRetencionFteDef, TblSectoresDef, TblSubCCostoDef, TblSucursalesDef, TblTercerosDef, TblTerParametro1Def, TblTerParametro2Def, TblTiposDef, 
                         TblTiposEventoDef, TblTiposTerceroDef, TblTransportadoresDef, TblUnidadesDef, TblVendedoresDef, IntTipoPersonaDef, IntRegimenDef, TblTiposDocDef, IntPermiteDatoCero, IntPermiteDatoCeroTbl, KardexDef, 
                         CausacionImpuestos, IntCausacionClaseEnDetalle, FotoAgenda, StrFuenteNombre, StrFuenteTamano, StrFuenteDocNom, StrFuenteDocTam, StrFuenteNombrePOS, StrFuenteTamanoPOS, IntMargenSup, IntMargenInf, 
                         IntMargenDer, IntMargenIzq, BitAgrupaSeccion, IntGridAltoTit, IntGridAltoFila, IntGridAltoAnchar, IntGridColorPar, IntGridColorImpar, StrFormatoIValor, StrFormatoICantidad, StrFormatoIPrecio, BitMaximizaConsulta, 
                         BitConsultaInactivos, IntMaestrosMemoria,  IntModoGral, IntOrdenaContable, IntActualizaPrecio1, IntReordenar, IntActualizaPrecioAuto, IntAnchoProducto, IntInfUtilidad, StrLinUtilidad, IntUtilidadP, IntUtilidadA, 
                         IntActualizaConPrecio1, IntPorPrecio2, IntPorPrecio3, IntPorPrecio4, IntPorPrecio5, IntPorPrecio6, IntPorPrecio7, IntPorPrecio8, StrDocParametro1, StrProductoParametro1, StrProductoParametro2, StrProductoParametro3, 
                         StrProductoParametro4, StrProductoParametro5, StrProductoParametro6, BitProductoConsultaCodAlt, IntLabel1Doc, IntLabel2Doc, IntLabel3Doc, StrParam1Producto, StrParam2Producto, StrParam3Producto, StrF8Dato1, 
                         StrF8Dato2, IntF8SoloBodega, IntF6TodasListas, IntParam1ProductoAncho, IntParam2ProductoAncho, IntParam3ProductoAncho, IntParam1ProductoTercero, StrTerceroDato0, StrTerceroDato1, StrTerceroDato2, StrTerceroDato3, 
                         StrTerceroDato4, StrTerceroDato5, StrTerceroDato6, StrTerceroDato7, StrTerceroDatoN1, StrTerceroDatoN2, IntTerceroAnchoDato0, IntTerceroAnchoDato1, IntTerceroAnchoDato2, IntTerceroAnchoDato3, IntTerceroAnchoDato4, 
                         IntTerceroAnchoDato5, IntTerceroAnchoDato6, IntTerceroAnchoDato7, IntTerceroAnchoDatoN1, IntTerceroAnchoDatoN2, BitTerceroConsultaDato1, StrTerceroParametro1, StrTerceroParametro2, StrTerceroParametro3, 
                         StrTerceroParametro4, StrTerceroParametro5, StrCrmParametro1, StrCrmParametro2, StrCrmParametro3, IntMostrarTransDoc, IntMostrarFecVen, IntModFechas, IntColorEstado, IntFecha1, IntFecha2, IntFecha3, IntFecha4, 
                         StrDesFecha1, StrDesFecha2, StrDesFecha3, StrDesFecha4, StrNombreContactoTecnico1, StrNombreContactoTecnico2, StrNombreContactoTecnico3, StrNombreContactoTecnico4, StrNombreContactoTecnico5, StrTerceroDian, 
                         StrRutaTempo, StrRutaCopias, StrRutaCDR, StrRutaImagenes, StrRutaDocumentos, IntControlTrUsuario, IntControlTrTipoTercero, IntConcatenaNombreTercero, IntSeguridadEnCampos, IntVariableInventario, 
                         IntMuestraDocumento, IntIAD1, IntPh, IntPhTerceroAux, PhFacturaxInmueble, IntPhTiempoAsamblea, IntIncentivoModo, IntIncentivoPorDia, IntIncentivoPorFestivo, TblIncentivoProducto, IntBusquedaCodigo, 
                         IntMensajeXDocumento, IntPorUtilidadSobreVenta, IntPermiteValorPago, IntCapturaPuertoLpt1, IntDocValST, IntProcesando, IntCursorDetalle, IntMostrarDetalle, IntMostrarArbol, IntlOrdenaDocumento, StrObsListaPrecios, 
                         IntCostoConIva, IntFormaReliquida, IntManPresupuesto, IntEdiDocPedido, IntEdiCambiaPrecio, IntEdiCantidadPedido, IntWapFormato, IntApl1, IntApl2, IntApl3, IntApl4, IntApl5, StrSerialFacturaE, StrSerialCloudServices, 
                         DatFechaAct, DatFechaSmart, StrTitulo1, StrBoton, IntVisibleDocTer, IntVisibleCodEmp, IntVisibleCodCom, IntColorSmart, IntCargaVisible, LogoSmart, StrPlantilla, IntTiempo, StrRutaTerminos, StrRutaManual, StrRutaOtros, 
                         StrDescripcionOtros, StrInicioUsuarioExterno, StrInicioUsuarioInterno,  IntMovilCampo1, IntMovilCampo2, IntMovilCampo3, IntMovilCampo4, StrCondicionEspecial, IntMostrarSaldoCero, 
                         StrSeccionalDIAN, IntPedidosEnCupoCartera, IntInformacionXempresa, IntMaestrosXempresa, StrCrmParametro4, TblCajaDef, TblTrTactilDef, StrTransaccionDocEcommerce, StrTerceroDocEcommerce, IntNotificaVendedorEcommerce, IntResumenCompraEcommerce, 
                         StrVendedorDocEcommerce, StrBodegaDocEcommerce, StrRutaFisica, IntDiasXDependencia, IntPasaValorCero, IntF6ProdutosSinSaldo, StrConceptoApoyoSostenimiento, IntTiempoSincronizacion, IntInvUbicacion, 
                         StrTransaccionDocCRM  )" & vbCrLf
        StrSql += "Select IntIdEmpresa,StrEmpresa,StrTipoId,StrNit,StrDV,StrNombreComercial,StrDireccion,StrCiudad,StrTelefono,StrFax,StrMail,StrWeb,StrEan,IntRegimen,IntResp05,IntResp07,IntResp09,IntResp35,IntTipoPersona,IntNaturalezaJuridica,IntAutoRetenedor,
						IntGranContribuyente,IntNoManejaBasesReteFte,IntNoManejaBasesReteIva,strResolContri,StrActividad,IntTiempoTareas,IntDiasCopia,IntTipoPuntos,IntLogo,StrLogo,LogoEnInformes,IntPlantillaDefault,IntPlantillaEcomerce,Logo,Logo1,IntLogoPantalla,BitAutoGuardar,
						IntProcesosAdm,IntImagenes,IntSeparaCartera,IntSoloNetoInforme,IntSoloNetoCxC,IntSoloNetoCxP,IntDiasPorCuota,IntCalculaCartera,IntFormaCarteraCXP,IntActualizaCupo,IntAgrupaCarteraCxP,IntIniciaCarteraPeriodo,IntControlCupoCartera,IntCupoXDependencia,IntControlDiasCartera,
						IntDiasBloqueoCartera,IntCarteraPlazoMayor0,IntTipoCartera,IntCartera6Col,BitEdadXFDoc,StrTextoEstadoCuenta1,StrTextoEstadoCuenta2,IntPagosSinCartera,IntCalculaInteres,StrReferenciaIntereses,IntTasaInteres,IntInteresesXFraccion,IntInteresesEnTotal,IntFechaActualDoc,
						StrCodProcredito,StrCodDatacredito,StrTipoEntCifin,StrCodEntCifin,IntCodeudor,IntInfColumna1,IntInfColumna1_1,IntInfColumna2,IntInfColumna2_1,IntInfColumna3,IntInfColumna3_1,IntInfColumna4,IntInfColumna4_1,IntInfColumna5,IntInfColumna5_1,IntInfColumna6,StrCargoCartera,IntNetearInforme,
						StrTipoCuenta,StrDetCarteraCtaGasto,StrDetCarteraCtaDeterioro,StrDescSerie,StrDescSerie1,StrDescSerie2,StrDescSerie3,StrValidaSerie,StrDesAutoRetencion,StrValidaSerie1,StrValidaSerie2,StrValidaSerie3,IntFormatoChequeo,IntFormatoTraslado,IntKardexAut,IntProcesaPEntradas,
						IntValuacionInventario,IntInventarioPeriodico,IntInventarioLote,StrNombreLote,IntFechaLote,IntCostoLote,IntEanLoteAuto,IntDiasLote,IntInvTalla,StrInvDesTalla,IntInvColor,StrInvDesColor,IntFactorLote,IntUbicacionLote,IntUltUbicacionLote,IntPesoLote,IntUsuarioLote,
						IntFormaCosteo,IntValidaCosteoSalidas,IntManSerie,IntDocVal1,IntDocVal2,IntDocVal3,IntDocVal4,IntEnsambleRecalculaPrecio,IntEnsambleRecalculaCosto,IntNuevoAlImprimir,IntReimprimir,IntDocControlUbicacion,IntDocConsultaXUsuario,IntSeparaIva,IntTotalizaXLinea,
						IntRetencionporproducto,IntRecalculaVrUnitario,IntDocumentosGrabarAlImprimir,IntTotalizaCantidad,IntExportarAlImprimir,IntCasoAuto,IntDescLista,StrIvaGeneral,IntAnularImpreso,IntIncluyeDescuentoEnCosto,IntNitEnBeneficiario,IntInteresesPagos,IntAbreCajaF9,
						IntInterfazCajon,IntPCajon,IntPCajonBS,IntPCajonBDatos,IntPCajonParidad,IntPCajonBParada,IntPBalanza,IntPBalanzaBS,IntPBalanzaBDatos,IntPBalanzaParidad,IntPBalanzaBParada,IntPBalanzaTipo,IntPBalanzaFactor,StrPBalanzaComPesa,StrPBalanzaComLector,IntMostrarBanco,
						IntCorreoPos,IntManejaMesas,IntModificaFPago,IntImpresionPos,IntComisionRecProC,StrConceptoComision,IntComisionFechaVence,IntRestaNotasComisiones,IntImprimeComisionCero,StrFormatoValor,StrFormatoValorD,StrFormatoPorcentaje,StrFormatoValorContable,StrFormatoValorN,
						StrFormatoCantidad,StrFormatoCantidadN,StrFormatoPrecio,StrFormatoFecha,IntDecimalesInterfaz,IntDecimalesAdm,IntDecimalesAdmD,IntDecimalesCan,IntDecimalesPrecio,IntDecimalesPorcentaje,IntDecimalesVotos,IntDecimalesCon,IntDecimalesNom,IntImportarInterfaz,
						StrCuentaInventario,IntIndirectosXtercero,IntTercero2,IntConCuadra,IntDescuadreInterfaz,IntDigitosPlanContable,IntInterfazLinea,StrNombreActParametro1,IntActualizaValorConBase,IntTipoArchivoPlano,IntBloqueoDocumentoInterfaz,IntValDep,StrRepLegal,StrContador,
						StrRevisorFiscal,IntFormatoDocumentoCon,IntSaldoCero,IntPedidosXBodega,IntPedidosXLote,IntPedidosXTalla,IntPedidosXColor,IntPedidosXSerie,IntPedidosXSerie1,IntPedidosXDctoRef,IntPedidosXVinculado,IntTotalizaPedido,IntPedidosSoloSaldo,IntPedidoParcial,
						IntPedidoIniciaEnPeriodo,IntPedidoIgnoraNegativos,IntPedidosSoloTercero,IntPedidoCargaCeros,IntPedidoCargaCeros1,IntCtlExistenciasPedidos,IntVendedor0,IntSucursal0,IntCCosto0,IntSubCCosto0,StrServidorRemoto,StrBDRemota,StrUsrRemoto,StrPwdRemoto,IntModoAutRemoto,
						IntCrmManejaVersion,IntInTerValo,IntNovedadesPeriodo,IntPeriodosNom,StrArp,StrNovedadProducto,StrConceptoBasico,StrConceptoBasicoTurno,StrConceptoCesantias,StrConceptoIntCesantias,StrConceptoPrima,StrConceptoVacaciones,StrConceptoVacacionesDef,
						StrConceptoVacacionesCom,StrConceptoVacacionesAnt,StrConceptoVacaAnticipada,StrConceptoIndemnizacion,StrConceptoEG,StrConceptoEGFinal,IntDiasEGInicial,StrConceptoLM,StrConceptoLNR,StrConceptoAUS,StrConceptoAT,StrConceptoPriVac,StrCHorasOd,StrCHorasON,
						StrCHorasFD,StrCHorasFN,StrCHorasED,StrCHorasEN,StrCHorasEFD,StrCHorasEFN,IntPrimaAuxTte,IntCesantiasAuxTte,IntIbcVacacionesMes,IntLiqPorFecha,IntExoneracionParaf,IntTipoAportante,IntDestajo,IntFormulasLiqDef,IntIdentificacionAlt,IntVlrFondoSolidaridad,
						StrEmpleadoParametro1,IntCuentaDia31Vac,IntPagaDia31Vac,IntCargaVac,IntFestivosVacComp,IntFestivoVacaciones,IntVacAnticipadas,IntVacOtroPeriodo,IntVacPromBasico,IntVacacionesNomina,StrTextoLiquidacion,StrTextoVacaciones,IntLey1429,IntLey1604,IntAportesSLN,
						IntAjustaDias,IntRecargoNovedad,DatFechaExoneracion,IntDeduccionRteFte,IntFormatoDocumentoNom,IntFormatoCesantias,IntFormatoCesantiasAnt,IntFormatoPrima,IntFormatoLiquidacionDef,IntFormatoCertificadoLab,IntFormatoSaldoContable,IntFormatoDocumentoCaso,
						IntFormatoTercero,IntFormatoTerceroPuntos,IntFormatoProducto,IntFormatoVotosPh,IntFormatoRetiroPos,IntCasoValidaContrato,IntDefaultReg,TblActividadDef,TblBarriosDef,TblBancosDef,TblBodegasDef,TblCCostoDef,TblCausasDef,TblCiudadesDef,TblClasesDef,
						TblConceptosPagoDef,TblConceptoPagoDFDef,TblConceptoPagoMVPDef,TblCptoCambioMoneda,TblDiagnosticosDef,TblEntidadesDef,TblEstadosDef,TblEstadosCierre,TblFormasDePAgoDef,TblFormaDefPagoPSE,TblFormaDefPagoTaCredito,TblFPAnticipoDef,TblGruposDef,
						TblImpuesto1Def,TblIvasDef,TblLineasDef,TblMonedasDef,TblNivelEventoDef,TblProdParametro1Def,TblProdParametro2Def,TblProductosDef,TblReferenciasDef,TblRegimenLabDef,TblRetencionFteDef,TblSectoresDef,TblSubCCostoDef,TblSucursalesDef,TblTercerosDef,
						TblTerParametro1Def,TblTerParametro2Def,TblTiposDef,TblTiposEventoDef,TblTiposTerceroDef,TblTransportadoresDef,TblUnidadesDef,TblVendedoresDef,IntTipoPersonaDef,IntRegimenDef,TblTiposDocDef,IntPermiteDatoCero,IntPermiteDatoCeroTbl,KardexDef,
						CausacionImpuestos,IntCausacionClaseEnDetalle,FotoAgenda,StrFuenteNombre,StrFuenteTamano,StrFuenteDocNom,StrFuenteDocTam,StrFuenteNombrePOS,StrFuenteTamanoPOS,IntMargenSup,IntMargenInf,IntMargenDer,IntMargenIzq,BitAgrupaSeccion,IntGridAltoTit,
						IntGridAltoFila,IntGridAltoAnchar,IntGridColorPar,IntGridColorImpar,StrFormatoIValor,StrFormatoICantidad,StrFormatoIPrecio,BitMaximizaConsulta,BitConsultaInactivos,IntMaestrosMemoria,IntModoGral,IntOrdenaContable,IntActualizaPrecio1,IntReordenar,
						IntActualizaPrecioAuto,IntAnchoProducto,IntInfUtilidad,StrLinUtilidad,IntUtilidadP,IntUtilidadA,IntActualizaConPrecio1,IntPorPrecio2,IntPorPrecio3,IntPorPrecio4,IntPorPrecio5,IntPorPrecio6,IntPorPrecio7,IntPorPrecio8,StrDocParametro1,StrProductoParametro1,
						StrProductoParametro2,StrProductoParametro3,StrProductoParametro4,StrProductoParametro5,StrProductoParametro6,BitProductoConsultaCodAlt,IntLabel1Doc,IntLabel2Doc,IntLabel3Doc,StrParam1Producto,StrParam2Producto,StrParam3Producto,StrF8Dato1,StrF8Dato2,IntF8SoloBodega,
						IntF6TodasListas,IntParam1ProductoAncho,IntParam2ProductoAncho,IntParam3ProductoAncho,IntParam1ProductoTercero,StrTerceroDato0,StrTerceroDato1,StrTerceroDato2,StrTerceroDato3,StrTerceroDato4,StrTerceroDato5,StrTerceroDato6,StrTerceroDato7,StrTerceroDatoN1,StrTerceroDatoN2,
						IntTerceroAnchoDato0,IntTerceroAnchoDato1,IntTerceroAnchoDato2,IntTerceroAnchoDato3,IntTerceroAnchoDato4,IntTerceroAnchoDato5,IntTerceroAnchoDato6,IntTerceroAnchoDato7,IntTerceroAnchoDatoN1,IntTerceroAnchoDatoN2,BitTerceroConsultaDato1,StrTerceroParametro1,
						StrTerceroParametro2,StrTerceroParametro3,StrTerceroParametro4,StrTerceroParametro5,StrCrmParametro1,StrCrmParametro2,StrCrmParametro3,IntMostrarTransDoc,IntMostrarFecVen,IntModFechas,IntColorEstado,IntFecha1,IntFecha2,IntFecha3,IntFecha4,StrDesFecha1,
						StrDesFecha2,StrDesFecha3,StrDesFecha4,StrNombreContactoTecnico1,StrNombreContactoTecnico2,StrNombreContactoTecnico3,StrNombreContactoTecnico4,StrNombreContactoTecnico5,StrTerceroDian,StrRutaTempo,StrRutaCopias,StrRutaCDR,StrRutaImagenes,StrRutaDocumentos,
						IntControlTrUsuario,IntControlTrTipoTercero,IntConcatenaNombreTercero,IntSeguridadEnCampos,IntVariableInventario,IntMuestraDocumento,IntIAD1,IntPh,IntPhTerceroAux,PhFacturaxInmueble,IntPhTiempoAsamblea,IntIncentivoModo,IntIncentivoPorDia,IntIncentivoPorFestivo,
						TblIncentivoProducto,IntBusquedaCodigo,IntMensajeXDocumento,IntPorUtilidadSobreVenta,IntPermiteValorPago,IntCapturaPuertoLpt1,IntDocValST,IntProcesando,IntCursorDetalle,IntMostrarDetalle,IntMostrarArbol,IntlOrdenaDocumento,StrObsListaPrecios,IntCostoConIva,
						IntFormaReliquida,IntManPresupuesto,IntEdiDocPedido,IntEdiCambiaPrecio,IntEdiCantidadPedido,IntWapFormato,IntApl1,IntApl2,IntApl3,IntApl4,IntApl5,StrSerialFacturaE,StrSerialCloudServices,DatFechaAct,DatFechaSmart,StrTitulo1,StrBoton,IntVisibleDocTer,
						IntVisibleCodEmp,IntVisibleCodCom,IntColorSmart,IntCargaVisible,LogoSmart,StrPlantilla,IntTiempo,StrRutaTerminos,StrRutaManual,StrRutaOtros,StrDescripcionOtros,StrInicioUsuarioExterno,StrInicioUsuarioInterno,IntMovilCampo1,IntMovilCampo2,IntMovilCampo3,
						IntMovilCampo4,StrCondicionEspecial,IntMostrarSaldoCero,StrSeccionalDIAN,IntPedidosEnCupoCartera,IntInformacionXempresa,IntMaestrosXempresa,StrCrmParametro4,TblCajaDef,TblTrTactilDef,StrTransaccionDocEcommerce,StrTerceroDocEcommerce,
						IntNotificaVendedorEcommerce,IntResumenCompraEcommerce,StrVendedorDocEcommerce,StrBodegaDocEcommerce,StrRutaFisica,IntDiasXDependencia,IntPasaValorCero,IntF6ProdutosSinSaldo,StrConceptoApoyoSostenimiento,IntTiempoSincronizacion,
						IntInvUbicacion,StrTransaccionDocCRM From Tmp" & vbCrLf

        Cl_Funciones.EjecutaInstruccion(StrSql, 1)



        'se crean las tablas relacionadas
        CrearTablas("TblTransacciones", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblParametrosContabilidadAdm", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblRetregimen", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblFormatosTransaccion", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblTransaccionesRestriccion", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblTransaccionesCaja", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblTransaccionusuario", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblComprobantes", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblPlanContableNIIF", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblPlanContablePCGA", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblGrupoActivos", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblConGrupos", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblCCosto", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblSubCCosto", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblSucursales", PEmpresaNew, PEmpresaOrigen)
        crearTablaCompartida("TblUbicaciones", "StrIdUbicacion")
        crearTablaCompartida("TblCalendarioAdm", "IntPeriodo")
        crearTablaCompartida("TblBarrios", "StrIdBarrio")
        crearTablaCompartida("TblZonas", "StrIdZona")
        crearTablaCompartida("TblCiudades", "StrIdCiudad")
        crearTablaCompartida("TblSectores", "StrIdSector")
        crearTablaCompartida("TblTerParametro1", "StrIdParametro")
        crearTablaCompartida("TblTerParametro2", "StrIdParametro")
        crearTablaCompartida("TblTerParametro3", "StrIdParametro")
        crearTablaCompartida("TblTerParametro4", "StrIdParametro")
        crearTablaCompartida("TblTerParametro5", "StrIdParametro")
        crearTablaCompartida("TblTiposTercero", "IntIdTipoTercero")
        crearTablaCompartida("TblVendedores", "StrIdVendedor")
        crearTablaCompartida("TblVendedores", "StrIdVendedor", " and A.StrIdVendedor in (Select StrSupervisor From TblVendedores)")
        crearTablaCompartida("TblCategoriaPuntos", "StrIdCategoriaPuntos")
        crearTablaCompartida("TblActividadEco", "StrIdActividadEco")
        crearTablaCompartida("TblProfesiones", "IntIdProfesion")
        crearTablaCompartida("TblTerceros", "StrIdTercero", "", PEmpresaNew)
        CrearTablas("TblConActivos", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblParAperturaNIIF", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblParCierreAnual", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblParDeterioroCartera", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblParDiferidos", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblParDisCosto", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblParDisValores", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblParIndirectos", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblFormatosNet", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblInformes", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblDetalleInformes", PEmpresaNew, PEmpresaOrigen)
		CrearTablas("TblMMParametros", PEmpresaNew, PEmpresaOrigen)

        CrearTablas("TblConDocumentos", PEmpresaNew, PEmpresaOrigen)
        CrearTablas("TblConDetalleDocumentos", PEmpresaNew, PEmpresaOrigen)
		CrearTablas("TblMMDatosEnca", PEmpresaNew, PEmpresaOrigen)
		CrearTablas("TblMMDatos", PEmpresaNew, PEmpresaOrigen)
		CrearTablas("TblPresupuesto", PEmpresaNew, PEmpresaOrigen)
		CrearTablas("TblPresupuestoCon", PEmpresaNew, PEmpresaOrigen)
		'CrearTablas("TblGrupoActivos", PEmpresaNew, PEmpresaOrigen)
		'CrearTablas("TblConActivos", PEmpresaNew, PEmpresaOrigen)

    End Sub

    Private Sub CrearTablas(PstrTabla As String, ByVal PEmpresaNew As String, ByVal PEmpresaOrigen As String)
        Dim StrSql As String
        StrSql = " Drop TABLE Tmp"
        Cl_Funciones.EjecutaInstruccion(StrSql, 0)

        'se crean transacciones
        StrSql = "select * into Tmp" & vbCrLf
        StrSql += "FROM  " & PstrTabla & vbCrLf
        Select Case PstrTabla
            Case "TblFormatosNet" 
            Case Else
                StrSql += "Where IntEmpresa =  '" & PEmpresaOrigen & "'" & vbCrLf
        End Select


        Cl_Funciones.EjecutaInstruccion(StrSql, 1)
        Select Case PstrTabla
            Case "TblFormatosNet"
            Case Else
                StrSql = "Update Tmp" & vbCrLf
                StrSql += "Set IntEmpresa = '" & PEmpresaNew & "'" & vbCrLf
                Cl_Funciones.EjecutaInstruccion(StrSql, 1)
        End Select

		StrSql = "Insert into " & forma.CboBD.Text & ". " & "DBO." & PstrTabla & vbCrLf

        Select Case PstrTabla
            Case "TblParametrosContabilidadAdm"
                StrSql += "Select IntEmpresa, IntTransaccion, IntCabeza,  IntTipo, IntValor, StrFPago, IntTipoTercero, IntRegimenTercero, IntResp05, StrParametro1Tercero, StrTarActividad, StrCartera, StrVendedor, StrLinea, StrIva, StrImpuesto1, 
                         StrIRetFte, StrSucursalF, StrCCostoF, IntPorcentaje, StrNaturaleza, StrCuentaPCGA, StrCuentaNIIF, StrSucursal, IntOriCCosto, StrCCosto, StrSubCCosto, StrDocumento, StrDocRef, StrNit, StrTercero2, StrAgrupar, StrDetalle, 
                         IntBase, IntBase2, IntVigente, IdSeguridad,StrImpuesto2 from Tmp" & vbCrLf
            Case "TblParCierreAnual"
                StrSql += "(IntModo, IntEmpresa, StrCInicial, StrCFinal, IntTipo, StrCDestino, IntVisible, IntGrupo, IdSeguridad)" & vbCrLf
                StrSql += "Select  IntModo, IntEmpresa, StrCInicial, StrCFinal, IntTipo, StrCDestino, IntVisible, IntGrupo, IdSeguridad from Tmp"
            Case "TblParDisCosto"
                StrSql += "Select IntModo, IntEmpresa, StrCAjustar, StrCAjusteC, StrCCosto, StrCAjInfl, IntVisible, IdSeguridad FROM Tmp"

            Case "TblConDetalleDocumentos"
                StrSql += "   Select  IntEmpresa, StrComprobante, IntDocumento, StrCuentaPCGA, StrCuentaNIIF, StrReferencia, StrTercero, StrTercero2, StrSucursal, StrCCosto, StrSubCCosto, StrActivo, DatFecha, StrDetalle, IntSaldoAnt, IntDebito, 
                         IntCredito, IntBase, IntBase2, IdSeguridad  FROM Tmp"
            Case "TblFormatosNet"
                StrSql += " Select cast(IntIdFormato as varchar)+ cast(10 as varchar) +cast( '" & PEmpresaNew & "'  as varchar) ,IntTipo,StrNombre ,ByteFormato ,ByteFormato1 ,ByteFormato2 ,IntDestino,BitImprimeCartera
                          ,BitSeparaDoc ,BitDetalleGrupo ,IntNroRegistros ,IntTipoCartera ,IntActualizaValores ,IntStickers
                          ,IntImprimeImagenes ,IntAnexoSoloTr ,IntAgrupa ,IntAgrupaDetalle, StrMarcaAgua ,IntNrCopias ,IdSeguridad
                          ,ByteFormatoWeb ,IntTipoDiseno FROM Tmp
                           WHERE Inttipo = 4"
            Case "TblParIndirectos"
                StrSql += "  (IntModo, IntEmpresa, StrSucursal, StrCCosto, StrSubCCosto, StrCBase,  StrCDebito, StrCCredito, IntTipo, StrSucursalDes
                            ,StrCCostoDes, StrSubCCostoDes, IntPorcentaje, IntVisible, IntGrupo, IdSeguridad )
                            Select IntModo, IntEmpresa, StrSucursal, StrCCosto, StrSubCCosto, StrCBase,  StrCDebito, StrCCredito, IntTipo, StrSucursalDes
                            ,StrCCostoDes, StrSubCCostoDes, IntPorcentaje, IntVisible, IntGrupo, IdSeguridad FROM Tmp"

            Case "TblInformes"
                StrSql += " Select  IntEmpresa,cast(IntIdInforme as varchar)+ cast(10 as varchar) +cast( '" & PEmpresaNew & "'  as varchar), StrDescripcion, StrLineaPor, IntDigitos, StrFormato, StrLineaAV, IdSeguridad FROM Tmp"
            Case "TblDetalleInformes"
                StrSql += " Select  IntEmpresa,cast(IntInforme as varchar)+ cast(10 as varchar) +cast( '" & PEmpresaNew & "'  as varchar), StrLinea, StrCInicial, StrCFinal, StrCInicialNIIF, StrCFinalNIIF,
                            IntNivel, StrDescripcion, IntSigno, IntVer, StrDetalle, IntCreDeb, BitDetalle, StrFormato, StrNotas, IdSeguridad  FROM Tmp"
            Case "TblTransacciones"
                Dim StrSql1 As String = " select count(*)  From Tmp"
                'se valida si existen transacciones para realizar la insercion de informacion
                If Cl_VariablesGlobales.RetornaSql(StrSql1) > 0 Then
                    StrSql += "Select * from Tmp" & vbCrLf
                Else
                    StrSql = ""
                End If
			Case "TblConDocumentos"
                StrSql += "Select IntEmpresa, StrComprobante, IntDocumento, IntAno, IntPeriodo, DatFecha, IntTipo, IntValor, IntEstado, Impresiones, IntGestion, IdSeguridad, StrObservaciones
				  FROM Tmp"
			Case "TblMMParametros"
				StrSql += " Select  IntEmpresa, StrFormato, StrConcepto, IntCol, StrCuenta, StrCuentaF, IntTipo, IntTope, BitActiva, BitCambiaSigno, IdSeguridad FROM Tmp"
			Case "TblMMDatos"
				StrSql += "(IntEmpresa, IntAno, StrFormato, StrConcepto, StrTipoDoc, StrNit, StrDv, StrPApellido, StrSApellido, StrPNombre, StrSNombre, StrRazSocial, StrDireccion, StrDpto, StrMunicipio, StrPais, StrEmail, IntValor, IntValor1, IntValor2, 
                         IntValor3, IntValor4, IntValor5, IntValor6, IntValor7, IntValor8, IntValor9, IntValor10, IntValor11, IntValor12, IntValor13, IntValor14, IntValor15, IntValor16, IntValor17, IntValor18, StrTipoDoc2, StrNit2, StrDv2, StrPApellido2, 
                         StrSApellido2, StrPNombre2, StrSNombre2, StrRazSocial2, StrDireccion2, StrDpto2, StrMunicipio2, StrPais2, DatFecha1, DatFecha2, DatFecha3, StrDpto3, IdSeguridad, IntValor19, IntValor20, IntValor21, IntValor22, IntValor23, 
                         IntValor24, IntValor25, IntValor26, IntValor27, IntValor28, IntValor29, IntValor30, IntValor31, IntValor32, IntValor33, IntValor34)"
				StrSql += " Select  IntEmpresa, IntAno, StrFormato, StrConcepto, StrTipoDoc, StrNit, StrDv, StrPApellido, StrSApellido, StrPNombre, StrSNombre, StrRazSocial, StrDireccion, StrDpto, StrMunicipio, StrPais, StrEmail, IntValor, IntValor1, IntValor2, 
                         IntValor3, IntValor4, IntValor5, IntValor6, IntValor7, IntValor8, IntValor9, IntValor10, IntValor11, IntValor12, IntValor13, IntValor14, IntValor15, IntValor16, IntValor17, IntValor18, StrTipoDoc2, StrNit2, StrDv2, StrPApellido2, 
                         StrSApellido2, StrPNombre2, StrSNombre2, StrRazSocial2, StrDireccion2, StrDpto2, StrMunicipio2, StrPais2, DatFecha1, DatFecha2, DatFecha3, StrDpto3, IdSeguridad, IntValor19, IntValor20, IntValor21, IntValor22, IntValor23, 
                         IntValor24, IntValor25, IntValor26, IntValor27, IntValor28, IntValor29, IntValor30, IntValor31, IntValor32, IntValor33, IntValor34 FROM Tmp" & vbCrLf
			Case "TblMMDatosEnca"
				StrSql += " Select  IntEmpresa, IntAno, StrFormato, IntEstado, IdSeguridad FROM Tmp"
			Case "TblPresupuesto"
				StrSql += " Select  IntEmpresa, IntAno, StrCuenta, StrSucursal, StrCCosto, StrSubCCosto, IntTotal, IntValor1, IntValor2, IntValor3, IntValor4, IntValor5, IntValor6, IntValor7, IntValor8, IntValor9, IntValor10, IntValor11, IntValor12, IntValor13, 
                         IdSeguridad, StrCuentaNiif FROM Tmp"
			Case "TblPresupuestoCon"
				StrSql += " Select  IntEmpresa, IntAno, IntPeriodo, StrCuenta, StrSucursal, StrCCosto, StrSubCCosto, IntValor, IdSeguridad, StrCuentaNiif FROM Tmp"
			Case "TblGrupoActivos"
				StrSql += " Select  IntEmpresa, StrIdGrupoActivo, StrDescripcion, IdSeguridad FROM Tmp"
			Case "TblConActivos"
				StrSql += " Select  IntEmpresa, StrIdActivo, StrDescripcion, StrTercero, DatFecha, IntVrAdquisicion, StrActivoPpal, StrGrupo, StrSucursal, StrSubCCosto, StrCCosto, StrSerie, StrResponsable, StrGarantia, StrPignoracion, 
                         StrObservaciones, IntEstado, DatFechaRetiro, StrCuentaActivo, StrCuentaDep, StrCuentaGasto, IntTiempo, IntValor, IntVrDepreciacion, IntVrDepPeriodo, IntVrPorDepreciar, StrCuentaActivoNiif, StrCuentaDepNiif, 
                         StrCuentaGastoNiif, StrCuentaDesmantelamientoNiif, StrCuentaDesmantelamientoGastoNiif, IntMetodoNiif, IntVariableNiif, IntVidaUtilNiif, IntValorNiif, IntVrDepreciacionNiif, IntVrDepPeriodoNiif, IntVrPorDepreciarNiif, 
                         IntVrResidualNiif, IntVrDesmantelamientoNiif, StrParametro1, StrUbicacion, IdSeguridad, IntDesmantelamientoNiif, IntVrResidual FROM Tmp"
            Case Else
                StrSql += "Select * from Tmp" & vbCrLf
        End Select
        'se valida que el qry no este vacio para la ejecucion
        If StrSql <> "" Then
            Cl_Funciones.EjecutaInstruccion(StrSql, 1)
        End If

    End Sub

    Public Function GetEmpresaCodMaximo() As Integer
        Try
            Dim StrSql As String
            StrSql = "  Select  max(IntIdEmpresa) " & vbCrLf
            StrSql += " From " & forma.CboBD.Text & ". " & "DBO.TblEmpresas" & vbCrLf

            Return Cl_VariablesGlobales.RetornaSql(StrSql, True)
         Catch ex As Exception
			Return 0
        End Try


    End Function

    Public Sub crearTablaCompartida(ByVal PstrTabla As String, ByVal PstrCampoClave As String, Optional ByVal strcondicion As String = "", Optional ByVal PEmpresaNew As String = "")
        Dim Strsql As String
        Try
            Select Case PstrTabla
                Case "TblTerceros"
                    Strsql = " INSERT " & forma.CboBD.Text & "." & "DBO.[" & PstrTabla & "]" & "(StrIdTercero, StrNombre, StrTipoId, IntIdentificacion, IntDv, IntDvC, StrApellido1, StrApellido2, StrNombre1, StrNombre2, StrNombreComercial, StrDireccion, StrCodPostal, StrTelefono, StrCelular, StrFax, 
                         IntTipoTercero, IntPlazo, IntDiasGracia, StrVendedor, StrCiudad, StrSector, StrSucursal, StrBarrio, StrActividadEco, IntTipoPersona, IntRegimen, IntRegimenFiscal, IntResp05, IntResp07, IntResp09, IntResp35, IntAutoRetenedor,
                         IntContratoEstabilidad, IntGranContribuyente, StrRepLegal, StrContactoComercal, StrContactoCartera, StrMail, StrMailFE, StrWeb, IntCupo, IntDescuento, IntPorGenDocAux, IntTEstado, DatFechaIngreso, DatFechaUNegocio, IntNoManejaBases, IntFacturaSerie, IntNoManejaBasesReteIva,
                         IntTipoCuenta, StrCuenta, StrEntidad, StrCiudadBanco, StrCodigoBanco, IntRetenedorIca, StrParametro1, StrParametro2, StrParametro3, StrParametro4, StrParametro5, InTPuntos, IntMarcado,
                         IntActualizaNombre, StrRepresentante, StrProvTecnologico, StrEan, DatFechaRetiro, StrCausaRetiro,
                         DatFechaAct, DatFechaActEstado, DatFechaSmart, IntSms, IntTelefono, IntMail, IntDireccion ) " & vbCrLf
                    Strsql += "Select  A.StrIdTercero,  A.StrNombre,  A.StrTipoId,  A.IntIdentificacion,  A.IntDv,  A.IntDvC,  A.StrApellido1,  A.StrApellido2,  A.StrNombre1, A. StrNombre2,  A.StrNombreComercial,  A.StrDireccion,  A.StrCodPostal,  A.StrTelefono,  A.StrCelular,  A.StrFax, 
                          A.IntTipoTercero,  A.IntPlazo,  A.IntDiasGracia, A. StrVendedor,  A.StrCiudad,  A.StrSector, A.StrSucursal,  A.StrBarrio,  A.StrActividadEco,  A.IntTipoPersona,  A.IntRegimen,  A.IntRegimenFiscal,  A.IntResp05,  A.IntResp07,  A.IntResp09,  A.IntResp35,  A.IntAutoRetenedor,
                          A.IntContratoEstabilidad, A.IntGranContribuyente, A.StrRepLegal, A.StrContactoComercal, A.StrContactoCartera, A.StrMail, A.StrMailFE, A.StrWeb, A.IntCupo, A.IntDescuento, A.IntPorGenDocAux, A.IntTEstado, A.DatFechaIngreso, A.DatFechaUNegocio, A.IntNoManejaBases, A.IntFacturaSerie, A.IntNoManejaBasesReteIva,
                          A.IntTipoCuenta,  A.StrCuenta,  A.StrEntidad,  A.StrCiudadBanco,  A.StrCodigoBanco,  A.IntRetenedorIca,  A.StrParametro1,  A.StrParametro2,  A.StrParametro3,  A.StrParametro4,  A.StrParametro5,  A.InTPuntos,  A.IntMarcado,
                          A.IntActualizaNombre,  A.StrRepresentante,  A.StrProvTecnologico,  A.StrEan,  A.DatFechaRetiro,  A.StrCausaRetiro,
                         A. DatFechaAct,  A.DatFechaActEstado,  A.DatFechaSmart,  A.IntSms,  A.IntTelefono,  A.IntMail,  A.IntDireccion FROM " & Cl_VariablesGlobales.BaseDatosSql & ".DBO.[" & PstrTabla & "] A" & vbCrLf
                    Strsql += "LEFT JOIN " & forma.CboBD.Text & "." & "DBO.[" & PstrTabla & "] B" & vbCrLf
                    Strsql += " On A." & PstrCampoClave & " = B." & PstrCampoClave & vbCrLf

                Case Else
                    Strsql = " INSERT " & forma.CboBD.Text & "." & "DBO.[" & PstrTabla & "]" & vbCrLf
                    Strsql += "Select  A.* From " & Cl_VariablesGlobales.BaseDatosSql & ".DBO.[" & PstrTabla & "] A" & vbCrLf
                    Strsql += "LEFT JOIN " & forma.CboBD.Text & "." & "DBO.[" & PstrTabla & "] B" & vbCrLf
                    Strsql += " On A." & PstrCampoClave & " = B." & PstrCampoClave & vbCrLf
            End Select

            Select Case PstrTabla
                Case "TblCalendarioAdm"
                    Strsql += " AND A.IntAno = B.IntAno"
            End Select

            Strsql += " where B." & PstrCampoClave & " Is null"

            Strsql += strcondicion

            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            If PstrTabla = "TblTerceros" Then
                Strsql = " INSERT " & forma.CboBD.Text & "." & "DBO.[TblTercerosXEmpresa] ( IntEmpresa, StrTercero)" & vbCrLf
                Strsql += " Select " & PEmpresaNew & ", StrIdTercero FROM " & Cl_VariablesGlobales.BaseDatosSql & ".DBO.[" & PstrTabla & "] " & vbCrLf
                Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            End If

        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Sub



    Public Function ELiminarInformacionEmpresa(ByVal DtEmpresas As DataTable) As Boolean
        Dim i As Integer
        Try
            For i = 0 To DtEmpresas.Rows.Count - 1
                EliminarInformacion(DtEmpresas.Rows(i)("Empresa"))
            Next
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function

    Sub EliminarInformacion(ByVal PIntEmpresa As Integer)
        Try
            EliminarTablaEmpresa("TblConDocumentos", PIntEmpresa)
			EliminarTablaEmpresa("TblEmpleados", PIntEmpresa)
            EliminarTablaEmpresa("TblParIndirectos", PIntEmpresa)
            EliminarTablaEmpresa("TblParDisValores", PIntEmpresa)
            EliminarTablaEmpresa("TblParDisCosto", PIntEmpresa)
            EliminarTablaEmpresa("TblParDiferidos", PIntEmpresa)
            EliminarTablaEmpresa("TblParDeterioroCartera", PIntEmpresa)
            EliminarTablaEmpresa("TblParDeterioroCartera", PIntEmpresa)
            EliminarTablaEmpresa("TblConActivos", PIntEmpresa)
            EliminarTablaEmpresa("TblParAperturaNIIF", PIntEmpresa)
            EliminarTablaEmpresa("TblParCierreAnual", PIntEmpresa)
            EliminarTablaEmpresa("TblConGrupos", PIntEmpresa)
            EliminarTablaEmpresa("TblGrupoActivos", PIntEmpresa)
            EliminarTablaEmpresa("TblCCosto", PIntEmpresa)
            EliminarTablaEmpresa("TblSubCCosto", PIntEmpresa)
            EliminarTablaEmpresa("TblSucursales", PIntEmpresa)
            EliminarTablaEmpresa("TblParametrosContabilidadAdm", PIntEmpresa)
            EliminarTablaEmpresa("TblRetregimen", PIntEmpresa)
            EliminarTablaEmpresa("TblFormatosTransaccion", PIntEmpresa)
            EliminarTablaEmpresa("TblTransaccionesRestriccion", PIntEmpresa)
            EliminarTablaEmpresa("TblTransaccionesCaja", PIntEmpresa)
            EliminarTablaEmpresa("TblTransaccionusuario", PIntEmpresa)
            EliminarTablaEmpresa("TblComprobantes", PIntEmpresa)
            EliminarTablaEmpresa("TblPlanContableNIIF", PIntEmpresa)
            EliminarTablaEmpresa("TblPlanContablePCGA", PIntEmpresa)
            EliminarTablaEmpresa("TblTransacciones", PIntEmpresa)
			EliminarTablaEmpresa("TblTercerosXEmpresa", PIntEmpresa)
			EliminarTablaEmpresa("TblFormatosNet", PIntEmpresa)
			EliminarTablaEmpresa("TblInformes", PIntEmpresa)
			EliminarTablaEmpresa("TblDetalleInformes", PIntEmpresa)
			EliminarTablaEmpresa("TblMMParametros", PIntEmpresa)
			EliminarTablaEmpresa("TblMMDatosEnca", PIntEmpresa)
			EliminarTablaEmpresa("TblMMDatos", PIntEmpresa)
			EliminarTablaEmpresa("TblPresupuesto", PIntEmpresa)
			EliminarTablaEmpresa("TblPresupuestoCon", PIntEmpresa)
            EliminarTablaEmpresa("TblEmpresas", PIntEmpresa)
        Catch ex As Exception

        End Try
    End Sub
    Sub EliminarTablaEmpresa(ByVal PstrTabla As String, ByVal PIntEmpresa As Integer)
        Dim Strsql As String
        Try
            Strsql = "Delete "
            Strsql += " From " & forma.CboBD.Text & ". " & "DBO." & PstrTabla & vbCrLf
			If PstrTabla <> "TblEmpleados" And PstrTabla <> "TblFormatosNet" Then
				 If PstrTabla = "TblEmpresas" Then
					Strsql += " Where IntIdEmpresa = " & PIntEmpresa
				Else
					Strsql += " Where IntEmpresa = " & PIntEmpresa
				End If
			End If

            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        Catch ex As Exception

        End Try
    End Sub
End Class
