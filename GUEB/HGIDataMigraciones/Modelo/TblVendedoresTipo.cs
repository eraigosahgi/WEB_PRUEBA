namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblVendedoresTipo")]
    public partial class TblVendedoresTipo
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrVendedor { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrTipo { get; set; }

        public int? IntTipoCom { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
