namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblProductosEquivalentes
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrEquivalente { get; set; }

        public int IntProceso { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblProductos TblProductos { get; set; }
    }
}
