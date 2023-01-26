namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblProductosModelo")]
    public partial class TblProductosModelo
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrModelo { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrIdTipo { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrIdProducto { get; set; }

        public int? IntCantidad { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
