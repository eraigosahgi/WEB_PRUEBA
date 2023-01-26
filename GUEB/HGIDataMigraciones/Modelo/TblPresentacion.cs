namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblPresentacion")]
    public partial class TblPresentacion
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblPresentacion()
        {
            TblDetalleDocumentos = new HashSet<TblDetalleDocumentos>();
        }

        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(6)]
        public string StrUnidad { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCantidad { get; set; }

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

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDetalleDocumentos> TblDetalleDocumentos { get; set; }

        public virtual TblProductos TblProductos { get; set; }
    }
}
