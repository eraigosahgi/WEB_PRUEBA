namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblRetencionIca")]
    public partial class TblRetencionIca
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrActividadEco { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrSucursal { get; set; }

        public int IntBaseIca { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorcentajeIca { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
