namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblLiqConceptos
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrConceptoPPal { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrConceptoLiq { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblConceptosNom TblConceptosNom { get; set; }
    }
}
