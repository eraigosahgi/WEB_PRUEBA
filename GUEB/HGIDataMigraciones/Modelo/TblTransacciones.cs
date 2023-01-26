namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblTransacciones
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblTransacciones()
        {
            TblDocPagos = new HashSet<TblDocPagos>();
            TblDocumentos = new HashSet<TblDocumentos>();
            TblFormatosTransaccion = new HashSet<TblFormatosTransaccion>();
            TblParametrosContabilidadAdm = new HashSet<TblParametrosContabilidadAdm>();
            TblRecaudos = new HashSet<TblRecaudos>();
            TblRetRegimen = new HashSet<TblRetRegimen>();
            TblSaldoPedidos = new HashSet<TblSaldoPedidos>();
            TblTransaccionesCaja = new HashSet<TblTransaccionesCaja>();
            TblTransaccionesRestriccion = new HashSet<TblTransaccionesRestriccion>();
            TblTransaccionUsuario = new HashSet<TblTransaccionUsuario>();
        }

        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IntIdTransaccion { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public short IntTipoTransaccion { get; set; }

        public int IntOperacionDoc { get; set; }

        public short IntFacturaE { get; set; }

        public short IntFactura { get; set; }

        public short IntPuntoVenta { get; set; }

        public short IntTipoDocumentoElectronico { get; set; }

        public short IntPagoF3 { get; set; }

        public int IntIva { get; set; }

        public short IntIvaIncluido { get; set; }

        public short IntIvaMonofasico { get; set; }

        public short IntManImpuesto1 { get; set; }

        public short IntBaseReteFteXTercero { get; set; }

        public short IntBaseReteIvaXTercero { get; set; }

        public short IntBaseReteCreeAIU { get; set; }

        public short IntActividadCreetercero { get; set; }

        public short IntPrecioUnitario { get; set; }

        public short IntCxC { get; set; }

        public short IntCxP { get; set; }

        public short IntRevCartera { get; set; }

        public short IntCarteraOtroPeriodo { get; set; }

        public int IntSoloNeto { get; set; }

        public short IntManCuotas { get; set; }

        public short IntIntervaloCuotas { get; set; }

        public int IntManInteres { get; set; }

        public int IntCapPorIntereses { get; set; }

        public short IntCapCartera { get; set; }

        public short IntDefaultCartera { get; set; }

        public short IntDctoRef { get; set; }

        public short IntValidaDocRef { get; set; }

        public short IntBodega { get; set; }

        public short IntBodegaDestino { get; set; }

        public short IntBodegaAux { get; set; }

        public short IntVendedor { get; set; }

        public short IntVendedorUsuario { get; set; }

        public int IntPedido { get; set; }

        public int IntGestionPedidos { get; set; }

        public short IntVinculado { get; set; }

        public short IntImagenes { get; set; }

        public short? IntCasos { get; set; }

        public short IntResumen { get; set; }

        public short IntValidaEstado { get; set; }

        public short IntImpresionLote { get; set; }

        public short IntEmailAuto { get; set; }

        public short IntEmailDependencia { get; set; }

        public short? IntParametro1 { get; set; }

        public short? IntOpControlReferencia { get; set; }

        public int IntControlReferencia { get; set; }

        public short? IntPagos { get; set; }

        public short? IntForPagoDIAN { get; set; }

        public short? IntConceptoDocAdicional { get; set; }

        public short? IntGratis { get; set; }

        public short? IntVlrBaseImpto { get; set; }

        public short? IntTalla { get; set; }

        public short? IntColor { get; set; }

        public short? IntLote { get; set; }

        public short IntManReferencia { get; set; }

        [StringLength(50)]
        public string StrTextoReferencia { get; set; }

        public short IntValReferencia { get; set; }

        public short IntCapturaTotal { get; set; }

        public short IntAjuste { get; set; }

        public short IntAjusteValor { get; set; }

        public short IntDescuento { get; set; }

        public short IntCampoProdDet { get; set; }

        public short IntBaseImptoDet { get; set; }

        public short IntCapturaDescuento { get; set; }

        public short IntCapPorDescuento { get; set; }

        public short IntDescuentoPrioridad1 { get; set; }

        public short IntDescuentoPrioridad2 { get; set; }

        public short IntDescuentoPrioridad3 { get; set; }

        public short IntDescMaxPrioridad1 { get; set; }

        public short IntDescMaxPrioridad2 { get; set; }

        public short IntDescMaxPrioridad3 { get; set; }

        public short IntDescMaxPrioridad4 { get; set; }

        public short IntDescuentoAplicacion { get; set; }

        public short IntValidaPorDescuento { get; set; }

        public short IntDescuentoFin { get; set; }

        public short? IntDescuentoFinProd { get; set; }

        public short IntTipoCosteo { get; set; }

        public short IntMuestraCosto { get; set; }

        public short IntMuestraExistencias { get; set; }

        public short IntCapturaCosto { get; set; }

        public short IntIvaenCosto { get; set; }

        public short IntMuestra { get; set; }

        [StringLength(50)]
        public string StrPrefijo { get; set; }

        [StringLength(80)]
        public string StrResolucion { get; set; }

        public DateTime? DatFechaAprob { get; set; }

        public DateTime? DatFechaResol { get; set; }

        public DateTime? DatFechaIniResol { get; set; }

        public int IntDocI { get; set; }

        public int IntDocF { get; set; }

        [StringLength(80)]
        public string StrNumResolucion { get; set; }

        [StringLength(50)]
        public string StrIdSetDian { get; set; }

        [StringLength(150)]
        public string StrClaveTecnicaDIAN { get; set; }

        public short IntControlRangos { get; set; }

        public int IntAvisoRango { get; set; }

        public int IntAvisoRangoDias { get; set; }

        public short IntMandatario { get; set; }

        public short IntManejaAnexos { get; set; }

        public short IntVersionFe { get; set; }

        public short IntEstadoFacturaE { get; set; }

        public short? IntDocRefDian { get; set; }

        public short? InDespatchReference { get; set; }

        public short? IntAdditionalReference { get; set; }

        public short? IntFechaAdditionalReference { get; set; }

        public short? IntReceiptDocument { get; set; }

        public short IntAgrupaDetalle { get; set; }

        [StringLength(255)]
        public string StrObservaciones { get; set; }

        public int IntObservacionTercero { get; set; }

        public short IntManConsecutivo { get; set; }

        public short IntControlCambios { get; set; }

        public short IntManLista { get; set; }

        public short IntCantidadUno { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCantidadMinima { get; set; }

        public short IntMuestraCantidad { get; set; }

        public short IntManFactor { get; set; }

        public short IntCalculoFactor { get; set; }

        [Required]
        [StringLength(50)]
        public string StrFactorTexto { get; set; }

        public short IntNoCantidadFactor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntFactorFactor { get; set; }

        public short IntTotalCantidadXFactor { get; set; }

        public short IntValidaCantidadFactor { get; set; }

        public int IntAsignaFactor { get; set; }

        public int IntControlExistencias { get; set; }

        public short IntManEvento { get; set; }

        public short IntManSerie { get; set; }

        public short IntIncrementaSerie { get; set; }

        public short IntManSerie1 { get; set; }

        public short IntManSerie2 { get; set; }

        public short IntManSerie3 { get; set; }

        public short IntManDocRefD { get; set; }

        public short IntManEnsamble { get; set; }

        [StringLength(50)]
        public string IntTrEnsamble { get; set; }

        public short IntTipoEnsamble { get; set; }

        public short IntEnsamblexBodega { get; set; }

        public short IntManMenudeo { get; set; }

        public short IntPermiteAjuste { get; set; }

        [StringLength(50)]
        public string IntTransaccionPedido { get; set; }

        [StringLength(50)]
        public string IntTipoComprobante { get; set; }

        public short IntVisible { get; set; }

        public short IntProductoProduccion { get; set; }

        public int IntCantidadProduccion { get; set; }

        public int IntVrUnitarioProduccion { get; set; }

        public short IntPermitePago { get; set; }

        [StringLength(50)]
        public string IntTipoReciboPago { get; set; }

        [StringLength(50)]
        public string StrConceptoPago { get; set; }

        [StringLength(50)]
        public string StrTipoCarteraDiferencia { get; set; }

        public short IntBloqueaPagoNoTercero { get; set; }

        public short IntIncluyeProductoEnsamble { get; set; }

        public short IntActualizaIvaIncluido { get; set; }

        public int IntActualizaConsecutivo { get; set; }

        public int IntPlazoDoc { get; set; }

        public short IntTotalesManual { get; set; }

        public short IntTipoPedido { get; set; }

        public short IntCausacion { get; set; }

        public short IntTerceroRfcia { get; set; }

        [StringLength(50)]
        public string StrNombreTerceroRef { get; set; }

        [StringLength(50)]
        public string StrTipoTerceroRef { get; set; }

        public short IntBasesTerceroReferencia { get; set; }

        public short IntGenDocumento { get; set; }

        public short IntGenDocumentoCar { get; set; }

        [StringLength(50)]
        public string IntTransaccionGenDocumento { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorcentajeGen { get; set; }

        public int IntDocumentoAuxTerceroAux { get; set; }

        [StringLength(50)]
        public string StrMonedaDocAux { get; set; }

        public short IntFecha1 { get; set; }

        public short IntFecha2 { get; set; }

        public int IntFormatoFecha { get; set; }

        public short IntManReferencia2 { get; set; }

        [StringLength(50)]
        public string StrTextoReferencia2 { get; set; }

        public short IntManReferencia3 { get; set; }

        [StringLength(50)]
        public string StrTextoReferencia3 { get; set; }

        public short IntReferenciaDatosLote { get; set; }

        public short IntSmartPdfAdjunto { get; set; }

        [StringLength(50)]
        public string StrCampania { get; set; }

        public short IntFletes { get; set; }

        public short IntFleteNoBases { get; set; }

        public short IntFleteXCiudad { get; set; }

        public short IntManejaPuntos { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatVencePuntos { get; set; }

        public int IntMuestraTexto1 { get; set; }

        public short IntAnchoRef1 { get; set; }

        public int IntUtilidad { get; set; }

        public short IntCapturaEncabezado { get; set; }

        public short IntManClase { get; set; }

        public short IntLocalEnc { get; set; }

        public int IntInicial { get; set; }

        [StringLength(50)]
        public string StrBodegaDef { get; set; }

        [StringLength(50)]
        public string StrBodegaDDef { get; set; }

        [StringLength(50)]
        public string StrTerceroDef { get; set; }

        [StringLength(50)]
        public string StrClaseDef { get; set; }

        [StringLength(50)]
        public string StrFPAnticiposDef { get; set; }

        [StringLength(50)]
        public string StrCCostoDef { get; set; }

        [StringLength(50)]
        public string StrSubCCostoDef { get; set; }

        [StringLength(50)]
        public string StrSucursalesDef { get; set; }

        [StringLength(50)]
        public string StrTransaccionDef { get; set; }

        [StringLength(50)]
        public string StrFormaDePagoDef { get; set; }

        [StringLength(50)]
        public string StrConceptoDocAdicionalDef { get; set; }

        [StringLength(50)]
        public string StrTipoCarteraDef { get; set; }

        public int IntFinal { get; set; }

        public int IntDiferencia { get; set; }

        public short IntValidaPrecio1 { get; set; }

        public short IntManSucursal { get; set; }

        public short IntManCCosto { get; set; }

        public short IntManSubCCosto { get; set; }

        public short IntContFecha { get; set; }

        public short IntFechas { get; set; }

        [StringLength(50)]
        public string StrFecha1 { get; set; }

        [StringLength(50)]
        public string StrFecha2 { get; set; }

        [StringLength(50)]
        public string StrFecha3 { get; set; }

        [StringLength(50)]
        public string StrFecha4 { get; set; }

        [StringLength(50)]
        public string StrFechaDif { get; set; }

        public short IntBloqueaPrecioMenorCosto { get; set; }

        public short IntListaPreciosMinimo { get; set; }

        public short IntCantidadHoras { get; set; }

        public short IntTipoEvento { get; set; }

        public short IntMoneda { get; set; }

        public short IntCargarF8 { get; set; }

        public short IntCCostoDet { get; set; }

        public short IntImportar { get; set; }

        public short IntCostoAlImportar { get; set; }

        public short IntManMoneda { get; set; }

        public short IntSucursalDet { get; set; }

        public short IntSubCCostoDet { get; set; }

        public short IntVendedorDet { get; set; }

        public short IntTerceroDet { get; set; }

        public short IntVinculadoDet { get; set; }

        public short IntAlfaRef2 { get; set; }

        public short IntAlfaRef3 { get; set; }

        public int IntCuadre { get; set; }

        public short IntValParametro1 { get; set; }

        public short IntValParametro2 { get; set; }

        public short IntValParametro3 { get; set; }

        public short IntValParametro4 { get; set; }

        [StringLength(50)]
        public string StrValParametro1 { get; set; }

        [StringLength(50)]
        public string StrValParametro2 { get; set; }

        [StringLength(50)]
        public string StrValParametro3 { get; set; }

        [StringLength(50)]
        public string StrValParametro4 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorValParametro1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorValParametro2 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorValParametro3 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorValParametro4 { get; set; }

        public short? IntAplicaValParametro1 { get; set; }

        public short? IntAplicaValParametro2 { get; set; }

        public short? IntAplicaValParametro3 { get; set; }

        public short? IntAplicaValParametro4 { get; set; }

        [StringLength(50)]
        public string StrDescDianVal1 { get; set; }

        [StringLength(50)]
        public string StrDescDianVal2 { get; set; }

        [StringLength(50)]
        public string StrDescDianVal3 { get; set; }

        [StringLength(50)]
        public string StrDescDianVal4 { get; set; }

        public short? IntEditableValor1 { get; set; }

        public short? IntEditableValor2 { get; set; }

        public short? IntEditableValor3 { get; set; }

        public short? IntEditableValor4 { get; set; }

        public int IntPorOrigen1 { get; set; }

        public int IntPorMaximo { get; set; }

        public short IntSumValaTotal { get; set; }

        public short IntAfectaCosto { get; set; }

        public short IntControlFechaLote { get; set; }

        public short IntMensajeMAx { get; set; }

        public short IntMensajeMin { get; set; }

        public short IntBloqueoFecha { get; set; }

        public short IntControlPeriodo { get; set; }

        public short IntBodegaDet { get; set; }

        public short IntFormaPagoCap { get; set; }

        public short IntManReferencia1 { get; set; }

        [StringLength(50)]
        public string StrTextoReferencia1 { get; set; }

        public short IntAlfaRef1 { get; set; }

        public short IntCargaDescripcion1 { get; set; }

        public int IntFormatoFactura { get; set; }

        public short IntFormato1 { get; set; }

        public short IntFormato2 { get; set; }

        public short IntImprimeCant0 { get; set; }

        [StringLength(1)]
        public string StrPagoAbr { get; set; }

        public int IntTipoPago { get; set; }

        public short IntNit { get; set; }

        public short IntTercero2Detalle { get; set; }

        public short IntDetalle { get; set; }

        public short IntMuestraCxcYCxp { get; set; }

        public short IntMonedaPago { get; set; }

        public short IntManCartera { get; set; }

        public short IntBase { get; set; }

        public short IntCuenta { get; set; }

        public short IntComision { get; set; }

        public short IntTerceroDefecto { get; set; }

        public int IntAccion { get; set; }

        [StringLength(50)]
        public string IntTipoReciboAux { get; set; }

        public short IntCambiar { get; set; }

        public short IntBeneficiario { get; set; }

        public short IntOrigenConceptoPago { get; set; }

        public short IntDocRefF9 { get; set; }

        [StringLength(50)]
        public string StrComprobante { get; set; }

        public short IntCostoAgregado { get; set; }

        public int IntValidaCantidad { get; set; }

        public int IntUndMedida { get; set; }

        public short? IntCambiaVrUnitario { get; set; }

        public short? IntRegrabaDoc { get; set; }

        public int IntValidaCosto { get; set; }

        public short IntDecimalesDet { get; set; }

        public short IntDecimalesCartera { get; set; }

        public short IntDecimalesTotales { get; set; }

        public short IntActPosVenta { get; set; }

        public int? IntManPresupuesto { get; set; }

        public short IntEstado { get; set; }

        public Guid IdSeguridad { get; set; }

        public short IntPermitePedidoCero { get; set; }

        public short IntBtnTerminar { get; set; }

        public short IntManUbicacion { get; set; }

        public short IntValorPagoPasarela { get; set; }

        public short IntAccionGestionPedido { get; set; }

        public short IntExtensionDIAN { get; set; }

        public short IntCostoAValidar { get; set; }

        public short IntCostoXEtapas { get; set; }

        public short IntOrigenPrecioUnitario { get; set; }

        [StringLength(500)]
        public string StrTextoFormatoMovil { get; set; }

        public bool IntPosicionTextoFormatoMovil { get; set; }

        public short IntFormatoMovil { get; set; }

        public bool IntEnvioGratis { get; set; }

        public bool IntPagoContraEntrega { get; set; }

        public bool IntRecoleccionTienda { get; set; }

        public bool IntPaqueteTienda { get; set; }

        public bool IntManejaEnvio { get; set; }

        public short IntPlazoDesFinanciero { get; set; }

        public short IntFormaPagoDian { get; set; }

        public bool IntSincronizaWS { get; set; }

        public short IntAlertaAnexos { get; set; }

        public short IntEditAlertaCasos { get; set; }

        public short IntEdadxFechaPago { get; set; }

        public bool IntActivoFijo { get; set; }

        public int IntControlUVT { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDocPagos> TblDocPagos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDocumentos> TblDocumentos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblFormatosTransaccion> TblFormatosTransaccion { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblParametrosContabilidadAdm> TblParametrosContabilidadAdm { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblRecaudos> TblRecaudos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblRetRegimen> TblRetRegimen { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblSaldoPedidos> TblSaldoPedidos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblTransaccionesCaja> TblTransaccionesCaja { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblTransaccionesRestriccion> TblTransaccionesRestriccion { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblTransaccionUsuario> TblTransaccionUsuario { get; set; }
    }
}
