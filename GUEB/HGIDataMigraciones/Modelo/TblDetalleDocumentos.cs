namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblDetalleDocumentos
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblDetalleDocumentos()
        {
            TblDetalleListaChequeo = new HashSet<TblDetalleListaChequeo>();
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

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string StrLote { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(50)]
        public string StrTalla { get; set; }

        [Key]
        [Column(Order = 6)]
        [StringLength(50)]
        public string StrColor { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(50)]
        public string IntBodega { get; set; }

        [Key]
        [Column(Order = 8)]
        [StringLength(100)]
        public string StrSerie { get; set; }

        [Key]
        [Column(Order = 9)]
        [StringLength(50)]
        public string StrSerie1 { get; set; }

        [Required]
        [StringLength(50)]
        public string StrSerie2 { get; set; }

        [Required]
        [StringLength(50)]
        public string StrSerie3 { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IntId { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCantidadDoc { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCantidad { get; set; }

        [Required]
        [StringLength(6)]
        public string StrUnidad { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntFactor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorUnitario { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorTotal { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorDescuento { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorDescuento { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorIva { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVrImpuesto1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorCosto { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorUnitarioW { get; set; }

        public int IntDocRefD { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCostoAgregado { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntReteFte { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntSaldoI { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVUSaldoI { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntSaldoF { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVUSaldoF { get; set; }

        public DateTime? DatFecha1 { get; set; }

        public DateTime? DatFecha2 { get; set; }

        [Required]
        [StringLength(50)]
        public string StrSucursal { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCCosto { get; set; }

        [Required]
        [StringLength(50)]
        public string StrSubCCosto { get; set; }

        [StringLength(500)]
        public string StrDescripcion1 { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [Required]
        [StringLength(50)]
        public string StrVinculado { get; set; }

        [Required]
        [StringLength(50)]
        public string StrVendedor { get; set; }

        public short IntTipo { get; set; }

        public short IntImpresion { get; set; }

        public Guid IdSeguridad { get; set; }

        public bool IntGratis { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVlrBaseImpto { get; set; }

        public short IntBienCubierto { get; set; }

        [Key]
        [Column(Order = 10)]
        [StringLength(50)]
        public string StrUbicacion { get; set; }

        [Required]
        [StringLength(50)]
        public string StrActivoFijo { get; set; }

        public bool IntRegistroTransporte { get; set; }

        public virtual TblBodegas TblBodegas { get; set; }

        public virtual TblCCosto TblCCosto { get; set; }

        public virtual TblDocumentos TblDocumentos { get; set; }

        public virtual TblLotes TblLotes { get; set; }

        public virtual TblPresentacion TblPresentacion { get; set; }

        public virtual TblProductos TblProductos { get; set; }

        public virtual TblSubCCosto TblSubCCosto { get; set; }

        public virtual TblSucursales TblSucursales { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDetalleListaChequeo> TblDetalleListaChequeo { get; set; }
    }
}
