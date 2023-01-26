namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblDocumentos
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblDocumentos()
        {
            TblCartera = new HashSet<TblCartera>();
            TblDescuentoFin = new HashSet<TblDescuentoFin>();
            TblDetalleDocumentos = new HashSet<TblDetalleDocumentos>();
            TblDetalleDocumentosGastos = new HashSet<TblDetalleDocumentosGastos>();
            TblDetallePagos = new HashSet<TblDetallePagos>();
            TblDocumentosAdquiriente = new HashSet<TblDocumentosAdquiriente>();
            TblDocumentosCuotas = new HashSet<TblDocumentosCuotas>();
            TblDocumentosPago = new HashSet<TblDocumentosPago>();
            TblExtensionesDian = new HashSet<TblExtensionesDian>();
        }

        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IntTransaccion { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntDocumento { get; set; }

        public short IntAno { get; set; }

        public short IntPeriodo { get; set; }

        public short IntAnoCartera { get; set; }

        public short IntPeriodoCartera { get; set; }

        public DateTime DatFecha { get; set; }

        public DateTime DatVencimiento { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [Required]
        [StringLength(50)]
        public string IntVinculado { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTerceroAux { get; set; }

        [Required]
        [StringLength(50)]
        public string StrOportunidad { get; set; }

        [Required]
        [StringLength(50)]
        public string StrDVendedor { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTransportador { get; set; }

        [Required]
        [StringLength(50)]
        public string IntBodegaDes { get; set; }

        [Required]
        [StringLength(50)]
        public string IntBodega { get; set; }

        [Required]
        [StringLength(50)]
        public string StrClase { get; set; }

        [Required]
        [StringLength(50)]
        public string StrMoneda { get; set; }

        [Required]
        [StringLength(50)]
        public string StrSucursal { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCCosto { get; set; }

        [Required]
        [StringLength(50)]
        public string StrSubCCosto { get; set; }

        [Required]
        [StringLength(50)]
        public string StrProductoP { get; set; }

        [Required]
        [StringLength(50)]
        public string StrLoteP { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCantidadP { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntBaseP { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTipoEvento { get; set; }

        [Required]
        [StringLength(50)]
        public string IntTranAux { get; set; }

        [Required]
        [StringLength(50)]
        public string IntDocRef { get; set; }

        [Required]
        [StringLength(50)]
        public string StrLocal { get; set; }

        [StringLength(50)]
        public string StrReferencia { get; set; }

        [StringLength(50)]
        public string StrReferencia1 { get; set; }

        [StringLength(50)]
        public string StrReferencia2 { get; set; }

        [StringLength(50)]
        public string StrReferencia3 { get; set; }

        [StringLength(50)]
        public string StrConceptoDocAdicional { get; set; }

        [StringLength(50)]
        public string StrPlazo { get; set; }

        [StringLength(50)]
        public string StrFormaDePagoDian { get; set; }

        public short IntTipoDoc { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntSubtotal { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntDDescuento { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntIva { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVrImpuesto1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntFletes { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntIntereses { get; set; }

        [Column(TypeName = "numeric")]
        public decimal intPorIntereses { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntOtrosCobros { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntTotal { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntRetFte { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntRetCree { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntRetIva { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntRetIca { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntNeto { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCostoAgregado { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPago { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCambio { get; set; }

        [StringLength(1000)]
        public string StrObservaciones { get; set; }

        [StringLength(50)]
        public string StrCampo1 { get; set; }

        public int IntPasoCupo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntControl { get; set; }

        public short IntEstado { get; set; }

        public short IntExportado { get; set; }

        public short IntGestion { get; set; }

        public short IntTotalesManual { get; set; }

        public int Impresiones { get; set; }

        public int IntActivacion { get; set; }

        public int IntPedido { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorDescuento { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorDescuentoFin { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValDescuentoFin { get; set; }

        public DateTime? DatFeclDescuentoFin { get; set; }

        public short IntInteres { get; set; }

        public short IntRegistros { get; set; }

        public short IntCartera { get; set; }

        public int IntCuotas { get; set; }

        public int IntIntervaloCuotas { get; set; }

        public short IntConceptoNotasDian { get; set; }

        public int IntTipoPuntos { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPuntos { get; set; }

        [Column(TypeName = "date")]
        public DateTime DatVencimientoPuntos { get; set; }

        public int IntSaldoPuntos { get; set; }

        public int IntPuntosPVenc { get; set; }

        [StringLength(50)]
        public string IntCaja { get; set; }

        public int IntTurno { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntTCantidad { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValor1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValor2 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValor3 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValor4 { get; set; }

        public DateTime? DatFecha1 { get; set; }

        public DateTime? DatFecha2 { get; set; }

        public DateTime? DatFecha3 { get; set; }

        public DateTime? DatFecha4 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorPar1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorPar2 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorPar3 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorPar4 { get; set; }

        public DateTime? DatFechaGra { get; set; }

        [Required]
        [StringLength(50)]
        public string StrUsuarioGra { get; set; }

        [Required]
        [StringLength(50)]
        public string StrParametroDoc { get; set; }

        [StringLength(200)]
        public string StrFacturaECufe { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTipoCartera { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCosto1 { get; set; }

        public Guid IdSeguridad { get; set; }

        public short IntBienCubierto { get; set; }

        public Guid? IdSeguridadEnvio { get; set; }

        public short IntSincronizado { get; set; }

        public string StrMsjSincronizado { get; set; }

        public virtual TblBodegas TblBodegas { get; set; }

        public virtual TblCalendarioAdm TblCalendarioAdm { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblCartera> TblCartera { get; set; }

        public virtual TblCCosto TblCCosto { get; set; }

        public virtual TblClases TblClases { get; set; }

        public virtual TblConceptosDocAdicionalDIAN TblConceptosDocAdicionalDIAN { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDescuentoFin> TblDescuentoFin { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDetalleDocumentos> TblDetalleDocumentos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDetalleDocumentosGastos> TblDetalleDocumentosGastos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDetallePagos> TblDetallePagos { get; set; }

        public virtual TblDocParametro1 TblDocParametro1 { get; set; }

        public virtual TblFormasdePagoDIAN TblFormasdePagoDIAN { get; set; }

        public virtual TblLocales TblLocales { get; set; }

        public virtual TblMonedas TblMonedas { get; set; }

        public virtual TblOportunidades TblOportunidades { get; set; }

        public virtual TblReferencias TblReferencias { get; set; }

        public virtual TblSubCCosto TblSubCCosto { get; set; }

        public virtual TblSucursales TblSucursales { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }

        public virtual TblTiposEvento TblTiposEvento { get; set; }

        public virtual TblTransacciones TblTransacciones { get; set; }

        public virtual TblTransportadores TblTransportadores { get; set; }

        public virtual TblVendedores TblVendedores { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDocumentosAdquiriente> TblDocumentosAdquiriente { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDocumentosCuotas> TblDocumentosCuotas { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDocumentosPago> TblDocumentosPago { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblExtensionesDian> TblExtensionesDian { get; set; }

        public virtual TblFacturaE TblFacturaE { get; set; }
    }
}
