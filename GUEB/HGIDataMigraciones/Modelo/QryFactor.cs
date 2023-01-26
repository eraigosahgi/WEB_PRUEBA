namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("QryFactor")]
    public partial class QryFactor
    {
        [Key]
        [StringLength(50)]
        public string StrProducto { get; set; }

        public double? IntFactor { get; set; }
    }
}
