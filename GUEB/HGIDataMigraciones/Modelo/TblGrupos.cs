namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblGrupos
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblGrupos()
        {
            TblProductos = new HashSet<TblProductos>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdGrupo { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [Required]
        [StringLength(50)]
        public string StrLinea { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorcentaje { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntDescuento { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntDescuentoMax { get; set; }

        [StringLength(50)]
        public string StrTexto { get; set; }

        [Required]
        [StringLength(50)]
        public string Producto { get; set; }

        [Required]
        [StringLength(50)]
        public string TipoGrupo { get; set; }

        [Required]
        [StringLength(50)]
        public string StrConcepto { get; set; }

        public int IntPrioridad { get; set; }

        public byte[] Imagen { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblProductos> TblProductos { get; set; }
    }
}
