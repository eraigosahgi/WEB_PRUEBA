namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblReportesCampos
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(3)]
        public string StrIdReporte { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(100)]
        public string StrColumna { get; set; }

        [Required]
        [StringLength(100)]
        public string StrTipo { get; set; }

        public bool IntTotaliza { get; set; }

        public int IntOrden { get; set; }
    }
}
