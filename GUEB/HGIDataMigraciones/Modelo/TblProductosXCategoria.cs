namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblProductosXCategoria")]
    public partial class TblProductosXCategoria
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrCategoria { get; set; }

        public bool? IntValor { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblCategoriasProd TblCategoriasProd { get; set; }

        public virtual TblProductos TblProductos { get; set; }
    }
}
