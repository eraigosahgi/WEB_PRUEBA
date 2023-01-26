namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblComparativo")]
    public partial class TblComparativo
    {
        [Key]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorU1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorU2 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorU3 { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
