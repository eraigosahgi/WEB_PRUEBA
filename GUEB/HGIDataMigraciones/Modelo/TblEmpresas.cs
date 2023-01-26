namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblEmpresas
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblEmpresas()
        {
            TblFisico = new HashSet<TblFisico>();
            TblParametrosCorreo = new HashSet<TblParametrosCorreo>();
            TblPresupuesto = new HashSet<TblPresupuesto>();
            TblRetRegimen = new HashSet<TblRetRegimen>();
            TblSaldosBancos = new HashSet<TblSaldosBancos>();
            TblVariablesDetalle = new HashSet<TblVariablesDetalle>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntIdEmpresa { get; set; }

        [StringLength(200)]
        public string StrEmpresa { get; set; }

        [StringLength(2)]
        public string StrTipoId { get; set; }

        [StringLength(50)]
        public string StrNit { get; set; }

        public short? StrDV { get; set; }

        [StringLength(50)]
        public string StrNombreComercial { get; set; }

        [StringLength(50)]
        public string StrDireccion { get; set; }

        [StringLength(50)]
        public string StrCiudad { get; set; }

        [StringLength(50)]
        public string StrTelefono { get; set; }

        [StringLength(50)]
        public string StrFax { get; set; }

        [StringLength(50)]
        public string StrMail { get; set; }

        [StringLength(50)]
        public string StrWeb { get; set; }

        [StringLength(50)]
        public string StrEan { get; set; }

        public short IntRegimen { get; set; }

        public short IntResp05 { get; set; }

        public short IntResp07 { get; set; }

        public short IntResp09 { get; set; }

        public short IntResp35 { get; set; }

        public short IntTipoPersona { get; set; }

        public short IntNaturalezaJuridica { get; set; }

        public short IntAutoRetenedor { get; set; }

        public short IntGranContribuyente { get; set; }

        public short IntNoManejaBasesReteFte { get; set; }

        public short IntNoManejaBasesReteIva { get; set; }

        [StringLength(200)]
        public string strResolContri { get; set; }

        [StringLength(50)]
        public string StrActividad { get; set; }

        public int IntTiempoTareas { get; set; }

        public int IntDiasCopia { get; set; }

        public short IntTipoPuntos { get; set; }

        public short IntLogo { get; set; }

        [StringLength(50)]
        public string StrLogo { get; set; }

        public short LogoEnInformes { get; set; }

        public short IntPlantillaDefault { get; set; }

        public short IntPlantillaEcomerce { get; set; }

        public byte[] Logo { get; set; }

        public byte[] Logo1 { get; set; }

        public short IntLogoPantalla { get; set; }

        public bool BitAutoGuardar { get; set; }

        public short IntProcesosAdm { get; set; }

        public short IntImagenes { get; set; }

        public short IntSeparaCartera { get; set; }

        public short IntSoloNetoInforme { get; set; }

        public int IntSoloNetoCxC { get; set; }

        public int IntSoloNetoCxP { get; set; }

        public short IntDiasPorCuota { get; set; }

        public int IntCalculaCartera { get; set; }

        public int IntFormaCarteraCXP { get; set; }

        public short IntActualizaCupo { get; set; }

        public short IntAgrupaCarteraCxP { get; set; }

        public short IntIniciaCarteraPeriodo { get; set; }

        public int IntControlCupoCartera { get; set; }

        public int IntCupoXDependencia { get; set; }

        public int IntControlDiasCartera { get; set; }

        public short IntDiasBloqueoCartera { get; set; }

        public short IntCarteraPlazoMayor0 { get; set; }

        public short IntTipoCartera { get; set; }

        public short IntCartera6Col { get; set; }

        public bool? BitEdadXFDoc { get; set; }

        [StringLength(1000)]
        public string StrTextoEstadoCuenta1 { get; set; }

        [StringLength(1000)]
        public string StrTextoEstadoCuenta2 { get; set; }

        public short IntPagosSinCartera { get; set; }

        public short IntCalculaInteres { get; set; }

        [StringLength(50)]
        public string StrReferenciaIntereses { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntTasaInteres { get; set; }

        public short IntInteresesXFraccion { get; set; }

        public short IntInteresesEnTotal { get; set; }

        public short IntFechaActualDoc { get; set; }

        [StringLength(50)]
        public string StrCodProcredito { get; set; }

        [StringLength(50)]
        public string StrCodDatacredito { get; set; }

        [StringLength(50)]
        public string StrTipoEntCifin { get; set; }

        [StringLength(50)]
        public string StrCodEntCifin { get; set; }

        public short IntCodeudor { get; set; }

        public int IntInfColumna1 { get; set; }

        public int IntInfColumna1_1 { get; set; }

        public int IntInfColumna2 { get; set; }

        public int IntInfColumna2_1 { get; set; }

        public int IntInfColumna3 { get; set; }

        public int IntInfColumna3_1 { get; set; }

        public int IntInfColumna4 { get; set; }

        public int IntInfColumna4_1 { get; set; }

        public int IntInfColumna5 { get; set; }

        public int IntInfColumna5_1 { get; set; }

        public int IntInfColumna6 { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCargoCartera { get; set; }

        public short IntNetearInforme { get; set; }

        [StringLength(50)]
        public string StrTipoCuenta { get; set; }

        [Required]
        [StringLength(50)]
        public string StrDetCarteraCtaGasto { get; set; }

        [Required]
        [StringLength(50)]
        public string StrDetCarteraCtaDeterioro { get; set; }

        [StringLength(50)]
        public string StrDescSerie { get; set; }

        [StringLength(50)]
        public string StrDescSerie1 { get; set; }

        [StringLength(50)]
        public string StrDescSerie2 { get; set; }

        [StringLength(50)]
        public string StrDescSerie3 { get; set; }

        [StringLength(50)]
        public string StrValidaSerie { get; set; }

        [StringLength(50)]
        public string StrDesAutoRetencion { get; set; }

        [StringLength(50)]
        public string StrValidaSerie1 { get; set; }

        [StringLength(50)]
        public string StrValidaSerie2 { get; set; }

        [StringLength(50)]
        public string StrValidaSerie3 { get; set; }

        public int IntFormatoChequeo { get; set; }

        public int IntFormatoTraslado { get; set; }

        public int IntKardexAut { get; set; }

        public short IntProcesaPEntradas { get; set; }

        public int IntValuacionInventario { get; set; }

        public short IntInventarioPeriodico { get; set; }

        public short IntInventarioLote { get; set; }

        [StringLength(50)]
        public string StrNombreLote { get; set; }

        public short IntFechaLote { get; set; }

        public short IntCostoLote { get; set; }

        public short IntEanLoteAuto { get; set; }

        public short IntDiasLote { get; set; }

        public short IntInvTalla { get; set; }

        [StringLength(50)]
        public string StrInvDesTalla { get; set; }

        public short IntInvColor { get; set; }

        [StringLength(50)]
        public string StrInvDesColor { get; set; }

        public short IntFactorLote { get; set; }

        public short IntUbicacionLote { get; set; }

        public short IntUltUbicacionLote { get; set; }

        public short IntPesoLote { get; set; }

        public short IntUsuarioLote { get; set; }

        public short IntFormaCosteo { get; set; }

        public short IntValidaCosteoSalidas { get; set; }

        public short IntManSerie { get; set; }

        public short IntDocVal1 { get; set; }

        public short IntDocVal2 { get; set; }

        public short IntDocVal3 { get; set; }

        public short IntDocVal4 { get; set; }

        public short IntEnsambleRecalculaPrecio { get; set; }

        public short IntEnsambleRecalculaCosto { get; set; }

        public short IntNuevoAlImprimir { get; set; }

        public short IntReimprimir { get; set; }

        public short IntDocControlUbicacion { get; set; }

        public short IntDocConsultaXUsuario { get; set; }

        public short IntSeparaIva { get; set; }

        public short IntTotalizaXLinea { get; set; }

        public short IntRetencionporproducto { get; set; }

        public short IntRecalculaVrUnitario { get; set; }

        public short IntDocumentosGrabarAlImprimir { get; set; }

        public short IntTotalizaCantidad { get; set; }

        public short IntExportarAlImprimir { get; set; }

        public short IntCasoAuto { get; set; }

        public short IntDescLista { get; set; }

        [Required]
        [StringLength(50)]
        public string StrIvaGeneral { get; set; }

        public short IntAnularImpreso { get; set; }

        public short IntIncluyeDescuentoEnCosto { get; set; }

        public short IntNitEnBeneficiario { get; set; }

        public short IntInteresesPagos { get; set; }

        public short IntAbreCajaF9 { get; set; }

        public int IntInterfazCajon { get; set; }

        public int IntPCajon { get; set; }

        public int IntPCajonBS { get; set; }

        public int IntPCajonBDatos { get; set; }

        public int IntPCajonParidad { get; set; }

        public int IntPCajonBParada { get; set; }

        public int IntPBalanza { get; set; }

        public int IntPBalanzaBS { get; set; }

        public int IntPBalanzaBDatos { get; set; }

        public int IntPBalanzaParidad { get; set; }

        public int IntPBalanzaBParada { get; set; }

        public int IntPBalanzaTipo { get; set; }

        public int IntPBalanzaFactor { get; set; }

        [Required]
        [StringLength(50)]
        public string StrPBalanzaComPesa { get; set; }

        [Required]
        [StringLength(50)]
        public string StrPBalanzaComLector { get; set; }

        public short IntMostrarBanco { get; set; }

        public short IntCorreoPos { get; set; }

        public short IntManejaMesas { get; set; }

        public short IntModificaFPago { get; set; }

        public short IntImpresionPos { get; set; }

        public short IntComisionRecProC { get; set; }

        [StringLength(50)]
        public string StrConceptoComision { get; set; }

        public short IntComisionFechaVence { get; set; }

        public short IntRestaNotasComisiones { get; set; }

        public short IntImprimeComisionCero { get; set; }

        [StringLength(50)]
        public string StrFormatoValor { get; set; }

        [StringLength(50)]
        public string StrFormatoValorD { get; set; }

        [StringLength(50)]
        public string StrFormatoPorcentaje { get; set; }

        [StringLength(50)]
        public string StrFormatoValorContable { get; set; }

        [StringLength(50)]
        public string StrFormatoValorN { get; set; }

        [StringLength(50)]
        public string StrFormatoCantidad { get; set; }

        [StringLength(50)]
        public string StrFormatoCantidadN { get; set; }

        [StringLength(50)]
        public string StrFormatoPrecio { get; set; }

        [StringLength(50)]
        public string StrFormatoFecha { get; set; }

        public short IntDecimalesInterfaz { get; set; }

        public short IntDecimalesAdm { get; set; }

        public short IntDecimalesAdmD { get; set; }

        public short IntDecimalesCan { get; set; }

        public short IntDecimalesPrecio { get; set; }

        public short IntDecimalesPorcentaje { get; set; }

        public short IntDecimalesVotos { get; set; }

        public short IntDecimalesCon { get; set; }

        public short IntDecimalesNom { get; set; }

        public short IntImportarInterfaz { get; set; }

        [StringLength(50)]
        public string StrCuentaInventario { get; set; }

        public short IntIndirectosXtercero { get; set; }

        public short IntTercero2 { get; set; }

        public short IntConCuadra { get; set; }

        public short IntDescuadreInterfaz { get; set; }

        public short IntDigitosPlanContable { get; set; }

        public short IntInterfazLinea { get; set; }

        [Required]
        [StringLength(50)]
        public string StrNombreActParametro1 { get; set; }

        public short IntActualizaValorConBase { get; set; }

        public short IntTipoArchivoPlano { get; set; }

        public short IntBloqueoDocumentoInterfaz { get; set; }

        public short IntValDep { get; set; }

        [StringLength(50)]
        public string StrRepLegal { get; set; }

        [StringLength(50)]
        public string StrContador { get; set; }

        [StringLength(50)]
        public string StrRevisorFiscal { get; set; }

        public int IntFormatoDocumentoCon { get; set; }

        public short IntSaldoCero { get; set; }

        public short IntPedidosXBodega { get; set; }

        public short IntPedidosXLote { get; set; }

        public short IntPedidosXTalla { get; set; }

        public short IntPedidosXColor { get; set; }

        public short IntPedidosXSerie { get; set; }

        public short IntPedidosXSerie1 { get; set; }

        public short IntPedidosXDctoRef { get; set; }

        public short IntPedidosXVinculado { get; set; }

        public short IntTotalizaPedido { get; set; }

        public short IntPedidosSoloSaldo { get; set; }

        public short IntPedidoParcial { get; set; }

        public short IntPedidoIniciaEnPeriodo { get; set; }

        public short IntPedidoIgnoraNegativos { get; set; }

        public short IntPedidosSoloTercero { get; set; }

        public short IntPedidoCargaCeros { get; set; }

        public short IntPedidoCargaCeros1 { get; set; }

        public int IntCtlExistenciasPedidos { get; set; }

        public short IntVendedor0 { get; set; }

        public short IntSucursal0 { get; set; }

        public short IntCCosto0 { get; set; }

        public short IntSubCCosto0 { get; set; }

        [StringLength(50)]
        public string StrServidorRemoto { get; set; }

        [StringLength(50)]
        public string StrBDRemota { get; set; }

        [StringLength(50)]
        public string StrUsrRemoto { get; set; }

        [StringLength(50)]
        public string StrPwdRemoto { get; set; }

        public short IntModoAutRemoto { get; set; }

        public short IntCrmManejaVersion { get; set; }

        public int IntInTerValo { get; set; }

        public short IntNovedadesPeriodo { get; set; }

        public int IntPeriodosNom { get; set; }

        [StringLength(50)]
        public string StrArp { get; set; }

        [StringLength(50)]
        public string StrNovedadProducto { get; set; }

        [StringLength(50)]
        public string StrConceptoBasico { get; set; }

        [StringLength(50)]
        public string StrConceptoBasicoTurno { get; set; }

        [StringLength(50)]
        public string StrConceptoCesantias { get; set; }

        [StringLength(50)]
        public string StrConceptoIntCesantias { get; set; }

        [StringLength(50)]
        public string StrConceptoPrima { get; set; }

        [StringLength(50)]
        public string StrConceptoVacaciones { get; set; }

        [StringLength(50)]
        public string StrConceptoVacacionesDef { get; set; }

        [StringLength(50)]
        public string StrConceptoVacacionesCom { get; set; }

        [StringLength(50)]
        public string StrConceptoVacacionesAnt { get; set; }

        [StringLength(50)]
        public string StrConceptoVacaAnticipada { get; set; }

        [StringLength(50)]
        public string StrConceptoIndemnizacion { get; set; }

        [StringLength(50)]
        public string StrConceptoEG { get; set; }

        [StringLength(50)]
        public string StrConceptoEGFinal { get; set; }

        public int IntDiasEGInicial { get; set; }

        [StringLength(50)]
        public string StrConceptoLM { get; set; }

        [StringLength(50)]
        public string StrConceptoLNR { get; set; }

        [StringLength(50)]
        public string StrConceptoAUS { get; set; }

        [StringLength(50)]
        public string StrConceptoAT { get; set; }

        [StringLength(50)]
        public string StrConceptoPriVac { get; set; }

        [StringLength(50)]
        public string StrCHorasOd { get; set; }

        [StringLength(50)]
        public string StrCHorasON { get; set; }

        [StringLength(50)]
        public string StrCHorasFD { get; set; }

        [StringLength(50)]
        public string StrCHorasFN { get; set; }

        [StringLength(50)]
        public string StrCHorasED { get; set; }

        [StringLength(50)]
        public string StrCHorasEN { get; set; }

        [StringLength(50)]
        public string StrCHorasEFD { get; set; }

        [StringLength(50)]
        public string StrCHorasEFN { get; set; }

        public short IntPrimaAuxTte { get; set; }

        public short IntCesantiasAuxTte { get; set; }

        public short IntIbcVacacionesMes { get; set; }

        public short IntLiqPorFecha { get; set; }

        public short IntExoneracionParaf { get; set; }

        public int IntTipoAportante { get; set; }

        public short IntDestajo { get; set; }

        public short IntFormulasLiqDef { get; set; }

        public short IntIdentificacionAlt { get; set; }

        public short IntVlrFondoSolidaridad { get; set; }

        [StringLength(50)]
        public string StrEmpleadoParametro1 { get; set; }

        public short IntCuentaDia31Vac { get; set; }

        public short IntPagaDia31Vac { get; set; }

        public int IntCargaVac { get; set; }

        public short IntFestivosVacComp { get; set; }

        public short IntFestivoVacaciones { get; set; }

        public short IntVacAnticipadas { get; set; }

        public short IntVacOtroPeriodo { get; set; }

        public short IntVacPromBasico { get; set; }

        public short IntVacacionesNomina { get; set; }

        [StringLength(2000)]
        public string StrTextoLiquidacion { get; set; }

        [StringLength(2000)]
        public string StrTextoVacaciones { get; set; }

        public short IntLey1429 { get; set; }

        public short IntLey1604 { get; set; }

        public short IntAportesSLN { get; set; }

        public short IntAjustaDias { get; set; }

        public short IntRecargoNovedad { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatFechaExoneracion { get; set; }

        public short IntDeduccionRteFte { get; set; }

        public int IntFormatoDocumentoNom { get; set; }

        public int IntFormatoCesantias { get; set; }

        public int IntFormatoCesantiasAnt { get; set; }

        public int IntFormatoPrima { get; set; }

        public int IntFormatoLiquidacionDef { get; set; }

        public int IntFormatoCertificadoLab { get; set; }

        public int IntFormatoSaldoContable { get; set; }

        public int IntFormatoDocumentoCaso { get; set; }

        public int IntFormatoTercero { get; set; }

        public int IntFormatoTerceroPuntos { get; set; }

        public int IntFormatoProducto { get; set; }

        public int IntFormatoVotosPh { get; set; }

        public int IntFormatoRetiroPos { get; set; }

        public short IntCasoValidaContrato { get; set; }

        public int IntDefaultReg { get; set; }

        [StringLength(50)]
        public string TblActividadDef { get; set; }

        [StringLength(50)]
        public string TblBarriosDef { get; set; }

        [StringLength(50)]
        public string TblBancosDef { get; set; }

        [StringLength(50)]
        public string TblBodegasDef { get; set; }

        [StringLength(50)]
        public string TblCCostoDef { get; set; }

        [StringLength(50)]
        public string TblCausasDef { get; set; }

        [StringLength(50)]
        public string TblCiudadesDef { get; set; }

        [StringLength(50)]
        public string TblClasesDef { get; set; }

        [StringLength(50)]
        public string TblConceptosPagoDef { get; set; }

        [StringLength(50)]
        public string TblConceptoPagoDFDef { get; set; }

        [StringLength(50)]
        public string TblConceptoPagoMVPDef { get; set; }

        [StringLength(50)]
        public string TblCptoCambioMoneda { get; set; }

        [StringLength(50)]
        public string TblDiagnosticosDef { get; set; }

        [StringLength(50)]
        public string TblEntidadesDef { get; set; }

        [StringLength(50)]
        public string TblEstadosDef { get; set; }

        [StringLength(50)]
        public string TblEstadosCierre { get; set; }

        [StringLength(50)]
        public string TblFormasDePAgoDef { get; set; }

        [StringLength(50)]
        public string TblFormaDefPagoPSE { get; set; }

        [StringLength(50)]
        public string TblFormaDefPagoTaCredito { get; set; }

        [StringLength(50)]
        public string TblFPAnticipoDef { get; set; }

        [StringLength(50)]
        public string TblGruposDef { get; set; }

        [StringLength(50)]
        public string TblImpuesto1Def { get; set; }

        [StringLength(50)]
        public string TblIvasDef { get; set; }

        [StringLength(50)]
        public string TblLineasDef { get; set; }

        [StringLength(50)]
        public string TblMonedasDef { get; set; }

        [StringLength(50)]
        public string TblNivelEventoDef { get; set; }

        [StringLength(50)]
        public string TblProdParametro1Def { get; set; }

        [StringLength(50)]
        public string TblProdParametro2Def { get; set; }

        [StringLength(50)]
        public string TblProductosDef { get; set; }

        [StringLength(50)]
        public string TblReferenciasDef { get; set; }

        [StringLength(50)]
        public string TblRegimenLabDef { get; set; }

        [StringLength(50)]
        public string TblRetencionFteDef { get; set; }

        [StringLength(50)]
        public string TblSectoresDef { get; set; }

        [StringLength(50)]
        public string TblSubCCostoDef { get; set; }

        [StringLength(50)]
        public string TblSucursalesDef { get; set; }

        [StringLength(50)]
        public string TblTercerosDef { get; set; }

        [StringLength(50)]
        public string TblTerParametro1Def { get; set; }

        [StringLength(50)]
        public string TblTerParametro2Def { get; set; }

        [StringLength(50)]
        public string TblTiposDef { get; set; }

        [StringLength(50)]
        public string TblTiposEventoDef { get; set; }

        [StringLength(50)]
        public string TblTiposTerceroDef { get; set; }

        [StringLength(50)]
        public string TblTransportadoresDef { get; set; }

        [StringLength(50)]
        public string TblUnidadesDef { get; set; }

        [StringLength(50)]
        public string TblVendedoresDef { get; set; }

        public short IntTipoPersonaDef { get; set; }

        public short IntRegimenDef { get; set; }

        [StringLength(50)]
        public string TblTiposDocDef { get; set; }

        public short IntPermiteDatoCero { get; set; }

        public short IntPermiteDatoCeroTbl { get; set; }

        public short KardexDef { get; set; }

        public bool CausacionImpuestos { get; set; }

        public short IntCausacionClaseEnDetalle { get; set; }

        public bool FotoAgenda { get; set; }

        [StringLength(50)]
        public string StrFuenteNombre { get; set; }

        [Column(TypeName = "numeric")]
        public decimal StrFuenteTamano { get; set; }

        [StringLength(50)]
        public string StrFuenteDocNom { get; set; }

        [Column(TypeName = "numeric")]
        public decimal StrFuenteDocTam { get; set; }

        [StringLength(50)]
        public string StrFuenteNombrePOS { get; set; }

        [Column(TypeName = "numeric")]
        public decimal StrFuenteTamanoPOS { get; set; }

        public short IntMargenSup { get; set; }

        public short IntMargenInf { get; set; }

        public short IntMargenDer { get; set; }

        public short IntMargenIzq { get; set; }

        public bool BitAgrupaSeccion { get; set; }

        public int IntGridAltoTit { get; set; }

        public int IntGridAltoFila { get; set; }

        public bool IntGridAltoAnchar { get; set; }

        public int IntGridColorPar { get; set; }

        public int IntGridColorImpar { get; set; }

        [StringLength(50)]
        public string StrFormatoIValor { get; set; }

        [StringLength(50)]
        public string StrFormatoICantidad { get; set; }

        [StringLength(50)]
        public string StrFormatoIPrecio { get; set; }

        public bool BitMaximizaConsulta { get; set; }

        public bool BitConsultaInactivos { get; set; }

        public short IntMaestrosMemoria { get; set; }

        public bool BitImagenesM { get; set; }

        public int IntModoGral { get; set; }

        public short IntOrdenaContable { get; set; }

        public short IntActualizaPrecio1 { get; set; }

        public short IntReordenar { get; set; }

        public short IntActualizaPrecioAuto { get; set; }

        public short IntAnchoProducto { get; set; }

        public int IntInfUtilidad { get; set; }

        [StringLength(50)]
        public string StrLinUtilidad { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntUtilidadP { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntUtilidadA { get; set; }

        public short IntActualizaConPrecio1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorPrecio2 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorPrecio3 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorPrecio4 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorPrecio5 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorPrecio6 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorPrecio7 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorPrecio8 { get; set; }

        [StringLength(50)]
        public string StrDocParametro1 { get; set; }

        [StringLength(50)]
        public string StrProductoParametro1 { get; set; }

        [StringLength(50)]
        public string StrProductoParametro2 { get; set; }

        [StringLength(50)]
        public string StrProductoParametro3 { get; set; }

        [StringLength(50)]
        public string StrProductoParametro4 { get; set; }

        [StringLength(50)]
        public string StrProductoParametro5 { get; set; }

        [StringLength(50)]
        public string StrProductoParametro6 { get; set; }

        public bool BitProductoConsultaCodAlt { get; set; }

        public short IntLabel1Doc { get; set; }

        public short IntLabel2Doc { get; set; }

        public short IntLabel3Doc { get; set; }

        [StringLength(50)]
        public string StrParam1Producto { get; set; }

        [StringLength(50)]
        public string StrParam2Producto { get; set; }

        [StringLength(50)]
        public string StrParam3Producto { get; set; }

        [StringLength(50)]
        public string StrF8Dato1 { get; set; }

        [StringLength(50)]
        public string StrF8Dato2 { get; set; }

        public short IntF8SoloBodega { get; set; }

        public short IntF6TodasListas { get; set; }

        public short IntParam1ProductoAncho { get; set; }

        public short IntParam2ProductoAncho { get; set; }

        public short IntParam3ProductoAncho { get; set; }

        public short IntParam1ProductoTercero { get; set; }

        [StringLength(50)]
        public string StrTerceroDato0 { get; set; }

        [StringLength(50)]
        public string StrTerceroDato1 { get; set; }

        [StringLength(50)]
        public string StrTerceroDato2 { get; set; }

        [StringLength(50)]
        public string StrTerceroDato3 { get; set; }

        [StringLength(50)]
        public string StrTerceroDato4 { get; set; }

        [StringLength(50)]
        public string StrTerceroDato5 { get; set; }

        [StringLength(50)]
        public string StrTerceroDato6 { get; set; }

        [StringLength(50)]
        public string StrTerceroDato7 { get; set; }

        [StringLength(50)]
        public string StrTerceroDatoN1 { get; set; }

        [StringLength(50)]
        public string StrTerceroDatoN2 { get; set; }

        public short IntTerceroAnchoDato0 { get; set; }

        public short IntTerceroAnchoDato1 { get; set; }

        public short IntTerceroAnchoDato2 { get; set; }

        public short IntTerceroAnchoDato3 { get; set; }

        public short IntTerceroAnchoDato4 { get; set; }

        public short IntTerceroAnchoDato5 { get; set; }

        public short IntTerceroAnchoDato6 { get; set; }

        public short IntTerceroAnchoDato7 { get; set; }

        public short IntTerceroAnchoDatoN1 { get; set; }

        public short IntTerceroAnchoDatoN2 { get; set; }

        public bool BitTerceroConsultaDato1 { get; set; }

        [StringLength(50)]
        public string StrTerceroParametro1 { get; set; }

        [StringLength(50)]
        public string StrTerceroParametro2 { get; set; }

        [StringLength(50)]
        public string StrTerceroParametro3 { get; set; }

        [StringLength(50)]
        public string StrTerceroParametro4 { get; set; }

        [StringLength(50)]
        public string StrTerceroParametro5 { get; set; }

        [StringLength(50)]
        public string StrCrmParametro1 { get; set; }

        [StringLength(50)]
        public string StrCrmParametro2 { get; set; }

        [StringLength(50)]
        public string StrCrmParametro3 { get; set; }

        public short IntMostrarTransDoc { get; set; }

        public short IntMostrarFecVen { get; set; }

        public short IntModFechas { get; set; }

        public short IntColorEstado { get; set; }

        public short IntFecha1 { get; set; }

        public short IntFecha2 { get; set; }

        public short IntFecha3 { get; set; }

        public short IntFecha4 { get; set; }

        [StringLength(50)]
        public string StrDesFecha1 { get; set; }

        [StringLength(50)]
        public string StrDesFecha2 { get; set; }

        [StringLength(50)]
        public string StrDesFecha3 { get; set; }

        [StringLength(50)]
        public string StrDesFecha4 { get; set; }

        [StringLength(50)]
        public string StrNombreContactoTecnico1 { get; set; }

        [StringLength(50)]
        public string StrNombreContactoTecnico2 { get; set; }

        [StringLength(50)]
        public string StrNombreContactoTecnico3 { get; set; }

        [StringLength(50)]
        public string StrNombreContactoTecnico4 { get; set; }

        [StringLength(50)]
        public string StrNombreContactoTecnico5 { get; set; }

        [StringLength(50)]
        public string StrTerceroDian { get; set; }

        [StringLength(150)]
        public string StrRutaTempo { get; set; }

        [StringLength(150)]
        public string StrRutaCopias { get; set; }

        [StringLength(150)]
        public string StrRutaCDR { get; set; }

        [StringLength(150)]
        public string StrRutaImagenes { get; set; }

        [StringLength(150)]
        public string StrRutaDocumentos { get; set; }

        public short IntControlTrUsuario { get; set; }

        public short IntControlTrTipoTercero { get; set; }

        public short IntConcatenaNombreTercero { get; set; }

        public short IntSeguridadEnCampos { get; set; }

        public short IntVariableInventario { get; set; }

        public short IntMuestraDocumento { get; set; }

        public short IntIAD1 { get; set; }

        public short IntPh { get; set; }

        public short IntPhTerceroAux { get; set; }

        public short PhFacturaxInmueble { get; set; }

        public int IntPhTiempoAsamblea { get; set; }

        public short IntIncentivoModo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntIncentivoPorDia { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntIncentivoPorFestivo { get; set; }

        [StringLength(50)]
        public string TblIncentivoProducto { get; set; }

        public short IntBusquedaCodigo { get; set; }

        public short IntMensajeXDocumento { get; set; }

        public int IntPorUtilidadSobreVenta { get; set; }

        public short IntPermiteValorPago { get; set; }

        public short IntCapturaPuertoLpt1 { get; set; }

        public short IntDocValST { get; set; }

        public short IntProcesando { get; set; }

        public short IntCursorDetalle { get; set; }

        public short IntMostrarDetalle { get; set; }

        public short IntMostrarArbol { get; set; }

        public short IntlOrdenaDocumento { get; set; }

        [StringLength(1000)]
        public string StrObsListaPrecios { get; set; }

        public short IntCostoConIva { get; set; }

        public int IntFormaReliquida { get; set; }

        public int IntManPresupuesto { get; set; }

        public int IntEdiDocPedido { get; set; }

        public short IntEdiCambiaPrecio { get; set; }

        public short IntEdiCantidadPedido { get; set; }

        public int IntWapFormato { get; set; }

        public int IntApl1 { get; set; }

        public int IntApl2 { get; set; }

        public int IntApl3 { get; set; }

        public int IntApl4 { get; set; }

        public int IntApl5 { get; set; }

        [StringLength(50)]
        public string StrSerialFacturaE { get; set; }

        [StringLength(50)]
        public string StrSerialCloudServices { get; set; }

        public DateTime? DatFechaAct { get; set; }

        public DateTime? DatFechaSmart { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTitulo1 { get; set; }

        [Required]
        [StringLength(50)]
        public string StrBoton { get; set; }

        public short IntVisibleDocTer { get; set; }

        public short IntVisibleCodEmp { get; set; }

        public short IntVisibleCodCom { get; set; }

        public int IntColorSmart { get; set; }

        public int IntCargaVisible { get; set; }

        public byte[] LogoSmart { get; set; }

        [StringLength(50)]
        public string StrPlantilla { get; set; }

        public int IntTiempo { get; set; }

        [StringLength(150)]
        public string StrRutaTerminos { get; set; }

        [StringLength(150)]
        public string StrRutaManual { get; set; }

        [StringLength(150)]
        public string StrRutaOtros { get; set; }

        [StringLength(150)]
        public string StrDescripcionOtros { get; set; }

        [StringLength(50)]
        public string StrInicioUsuarioExterno { get; set; }

        [StringLength(50)]
        public string StrInicioUsuarioInterno { get; set; }

        public int IntTiempoToken { get; set; }

        public short? IntMovilCampo1 { get; set; }

        public short? IntMovilCampo2 { get; set; }

        public short? IntMovilCampo3 { get; set; }

        public short? IntMovilCampo4 { get; set; }

        [StringLength(500)]
        public string StrCondicionEspecial { get; set; }

        public short? IntMostrarSaldoCero { get; set; }

        public Guid IdSeguridad { get; set; }

        [StringLength(3)]
        public string StrSeccionalDIAN { get; set; }

        public short? IntPedidosEnCupoCartera { get; set; }

        public short? IntInformacionXempresa { get; set; }

        public short? IntMaestrosXempresa { get; set; }

        [StringLength(50)]
        public string StrCrmParametro4 { get; set; }

        [StringLength(50)]
        public string TblCajaDef { get; set; }

        [StringLength(50)]
        public string TblTrTactilDef { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTransaccionDocEcommerce { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTerceroDocEcommerce { get; set; }

        [Required]
        [StringLength(50)]
        public string StrVendedorDocEcommerce { get; set; }

        [Required]
        [StringLength(50)]
        public string StrBodegaDocEcommerce { get; set; }

        [StringLength(50)]
        public string StrRutaFisica { get; set; }

        public short? IntDiasXDependencia { get; set; }

        public short? IntPasaValorCero { get; set; }

        public short IntF6ProdutosSinSaldo { get; set; }

        [StringLength(50)]
        public string StrConceptoApoyoSostenimiento { get; set; }

        public int IntTiempoSincronizacion { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTransaccionDocCRM { get; set; }

        public short IntInvUbicacion { get; set; }

        [StringLength(50)]
        public string StrParam4Producto { get; set; }

        [StringLength(50)]
        public string StrParam5Producto { get; set; }

        [StringLength(50)]
        public string StrParam6Producto { get; set; }

        [StringLength(50)]
        public string StrParam7Producto { get; set; }

        [StringLength(50)]
        public string StrParam8Producto { get; set; }

        [StringLength(50)]
        public string StrParam9Producto { get; set; }

        public short IntParam4ProductoAncho { get; set; }

        public short IntParam5ProductoAncho { get; set; }

        public short IntParam6ProductoAncho { get; set; }

        public short IntParam7ProductoAncho { get; set; }

        public short IntParam8ProductoAncho { get; set; }

        public short IntParam9ProductoAncho { get; set; }

        public short IntSeparaCuenta { get; set; }

        public short IntAmbienteFENomina { get; set; }

        [Required]
        [StringLength(50)]
        public string StrPOSParametro1 { get; set; }

        [Required]
        [StringLength(50)]
        public string StrPOSParametro2 { get; set; }

        public short StrPOSParametro1Destino { get; set; }

        public short StrPOSParametro2Destino { get; set; }

        [Required]
        [StringLength(50)]
        public string StrPerfilCrmUsuarioExterno { get; set; }

        [Required]
        [StringLength(50)]
        public string StrUrlCrm { get; set; }

        [StringLength(200)]
        public string StrFacebook { get; set; }

        [StringLength(200)]
        public string StrTwitter { get; set; }

        [StringLength(200)]
        public string StrInstagram { get; set; }

        [StringLength(200)]
        public string StrYouTube { get; set; }

        [StringLength(200)]
        public string StrLinkedIn { get; set; }

        [StringLength(15)]
        public string StrWhatsapp { get; set; }

        [StringLength(200)]
        public string StrTextowhatsapp { get; set; }

        [StringLength(200)]
        public string StrAvisoPrivacidadEcommerce { get; set; }

        [StringLength(200)]
        public string StrTerminosEcommerce { get; set; }

        [StringLength(200)]
        public string StrGuiaUsoEcomerce { get; set; }

        public bool IntMostrarColor { get; set; }

        [StringLength(200)]
        public string StrUrlEcomerce { get; set; }

        public bool IntConcatenaLinea { get; set; }

        public bool IntConcatenaGrupo { get; set; }

        public int IntAnchoImagenTactil { get; set; }

        public int IntAltoImagenTactil { get; set; }

        [StringLength(50)]
        public string StrProductoSeguridadSocial { get; set; }

        [StringLength(50)]
        public string StrProdutoPrestacionesSociales { get; set; }

        public short IntCodigoProductoEcommerce { get; set; }

        public short IntPreferenciaTransportadora { get; set; }

        public short IntVacacionesIBCParafiscales { get; set; }

        public bool IntEstadoPedidoMovil { get; set; }

        public int IntUsarValorDoc { get; set; }

        public short IntOperacionIncentivo { get; set; }

        public bool IntNotificaVendedorEcommerce { get; set; }

        public bool IntResumenCompraEcommerce { get; set; }

        public virtual TblEmpresasCamposFormato TblEmpresasCamposFormato { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblFisico> TblFisico { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblParametrosCorreo> TblParametrosCorreo { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblPresupuesto> TblPresupuesto { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblRetRegimen> TblRetRegimen { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblSaldosBancos> TblSaldosBancos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblVariablesDetalle> TblVariablesDetalle { get; set; }
    }
}
