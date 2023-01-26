namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblLineasXTercero")]
    public partial class TblLineasXTercero
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrLinea { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrTercero { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
