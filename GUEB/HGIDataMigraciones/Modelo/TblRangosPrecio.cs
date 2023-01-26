namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblRangosPrecio")]
    public partial class TblRangosPrecio
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntListaPrecios { get; set; }

        [Key]
        [Column(Order = 2, TypeName = "numeric")]
        public decimal IntCantidad { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorUnitario { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblProductos TblProductos { get; set; }
    }
}
