namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblProductos
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblProductos()
        {
            TblDetalleDocumentos = new HashSet<TblDetalleDocumentos>();
            TblEnsamble = new HashSet<TblEnsamble>();
            TblEnsamble1 = new HashSet<TblEnsamble>();
            TblFacturaSerie = new HashSet<TblFacturaSerie>();
            TblFisico = new HashSet<TblFisico>();
            TblMaximoMinimo = new HashSet<TblMaximoMinimo>();
            TblNovedadesDocumentos = new HashSet<TblNovedadesDocumentos>();
            TblPresentacion = new HashSet<TblPresentacion>();
            TblProductosEquivalentes = new HashSet<TblProductosEquivalentes>();
            TblProductosXCategoria = new HashSet<TblProductosXCategoria>();
            TblRangosPrecio = new HashSet<TblRangosPrecio>();
            TblSaldoPedidos = new HashSet<TblSaldoPedidos>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdProducto { get; set; }

        [Required]
        [StringLength(255)]
        public string StrDescripcion { get; set; }

        [StringLength(50)]
        public string Strauxiliar { get; set; }

        [StringLength(50)]
        public string StrCodAlterno { get; set; }

        [StringLength(50)]
        public string StrProductoPpal { get; set; }

        [StringLength(50)]
        public string StrLinea { get; set; }

        [StringLength(50)]
        public string StrGrupo { get; set; }

        [StringLength(50)]
        public string StrClase { get; set; }

        [StringLength(50)]
        public string StrTipo { get; set; }

        [StringLength(6)]
        public string StrUnidad { get; set; }

        [Required]
        [StringLength(6)]
        public string StrUndCompra { get; set; }

        [Required]
        [StringLength(50)]
        public string StrMoneda { get; set; }

        [Required]
        [StringLength(50)]
        public string StrProveedor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPrecio1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPrecio2 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPrecio3 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPrecio4 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPrecio5 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPrecio6 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPrecio7 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPrecio8 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorDesc1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorDesc2 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorDesc3 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorDesc4 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorDesc5 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorDesc6 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorDesc7 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorDesc8 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntImpConsumo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPrecioSug { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPrecioCompra { get; set; }

        public short IntKardex { get; set; }

        public short IntMovil { get; set; }

        public short IntListaChequeo { get; set; }

        public short IntManLote { get; set; }

        [Required]
        [StringLength(50)]
        public string IntIva { get; set; }

        public short IntIvaMonofasico { get; set; }

        [StringLength(50)]
        public string IntRetencion { get; set; }

        [StringLength(50)]
        public string IntImpuesto1 { get; set; }

        public short IntIca { get; set; }

        public short IntVigente { get; set; }

        public short IntMarcado { get; set; }

        public short IntAIU { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorcentaje { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPFactor { get; set; }

        public short IntActualizaDescripcion { get; set; }

        public short IntActualizaPrecio { get; set; }

        public short IntCapturaCantidad { get; set; }

        [StringLength(255)]
        public string StrDescripcion1 { get; set; }

        [StringLength(50)]
        public string StrOrden { get; set; }

        [StringLength(200)]
        public string StrParam1 { get; set; }

        [StringLength(50)]
        public string StrParam2 { get; set; }

        [StringLength(50)]
        public string StrParam3 { get; set; }

        [StringLength(50)]
        public string StrPParametro1 { get; set; }

        [StringLength(50)]
        public string StrPParametro2 { get; set; }

        [StringLength(50)]
        public string StrPParametro3 { get; set; }

        [StringLength(50)]
        public string StrPParametro4 { get; set; }

        [StringLength(50)]
        public string StrPParametro5 { get; set; }

        [StringLength(50)]
        public string StrPParametro6 { get; set; }

        public short? IntPuntos { get; set; }

        public int IntPresupuesto { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntTotalCoef { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntDescuento { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntDescuentoMax { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntDescPromocion { get; set; }

        public DateTime? DatFechaIPromocion { get; set; }

        public DateTime? DatFechaFPromocion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntControl { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPeso { get; set; }

        public string StrDescripcionCorta { get; set; }

        public DateTime? DatFechaIProdHab { get; set; }

        public DateTime? DatFechaFProdHab { get; set; }

        public DateTime? DatFechaIProdNuevo { get; set; }

        public DateTime? DatFechaFProdNuevo { get; set; }

        public short IntHabilitar { get; set; }

        public short IntBajoPedido { get; set; }

        public short IntMostrarPedido { get; set; }

        public short IntVisibilidad { get; set; }

        public short IntMaximos { get; set; }

        public short IntMinimos { get; set; }

        public short IntHabilitarProd { get; set; }

        public DateTime? DatFechaAct { get; set; }

        public DateTime? DatFechaActMovil { get; set; }

        public DateTime? DatFechaSmart { get; set; }

        public Guid IdSeguridad { get; set; }

        public short IntIncentivo { get; set; }

        [Required]
        [StringLength(50)]
        public string StrConceptoPago { get; set; }

        [StringLength(50)]
        public string StrParam4 { get; set; }

        [StringLength(50)]
        public string StrParam5 { get; set; }

        [StringLength(50)]
        public string StrParam6 { get; set; }

        [StringLength(50)]
        public string StrParam7 { get; set; }

        [StringLength(50)]
        public string StrParam8 { get; set; }

        [StringLength(50)]
        public string StrParam9 { get; set; }

        [StringLength(355)]
        public string StrDescripcionUrlEcomerce { get; set; }

        public int IntAncho { get; set; }

        public int IntAlto { get; set; }

        public int IntLargo { get; set; }

        public short IntEmbalajeIndividual { get; set; }

        public short IntFormaEmpaque { get; set; }

        public virtual TblClases TblClases { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDetalleDocumentos> TblDetalleDocumentos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEnsamble> TblEnsamble { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEnsamble> TblEnsamble1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblFacturaSerie> TblFacturaSerie { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblFisico> TblFisico { get; set; }

        public virtual TblGrupos TblGrupos { get; set; }

        public virtual TblImpuesto1 TblImpuesto1 { get; set; }

        public virtual TblIvas TblIvas { get; set; }

        public virtual TblLineas TblLineas { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblMaximoMinimo> TblMaximoMinimo { get; set; }

        public virtual TblMonedas TblMonedas { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblNovedadesDocumentos> TblNovedadesDocumentos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblPresentacion> TblPresentacion { get; set; }

        public virtual TblProdParametro1 TblProdParametro1 { get; set; }

        public virtual TblProdParametro2 TblProdParametro2 { get; set; }

        public virtual TblProdParametro3 TblProdParametro3 { get; set; }

        public virtual TblProdParametro4 TblProdParametro4 { get; set; }

        public virtual TblProdParametro5 TblProdParametro5 { get; set; }

        public virtual TblProdParametro6 TblProdParametro6 { get; set; }

        public virtual TblRetencionFte TblRetencionFte { get; set; }

        public virtual TblTipos TblTipos { get; set; }

        public virtual TblUnidades TblUnidades { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblProductosEquivalentes> TblProductosEquivalentes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblProductosXCategoria> TblProductosXCategoria { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblRangosPrecio> TblRangosPrecio { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblSaldoPedidos> TblSaldoPedidos { get; set; }
    }
}
