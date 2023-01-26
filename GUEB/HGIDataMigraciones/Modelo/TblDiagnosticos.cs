namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblDiagnosticos
    {
        [Key]
        [StringLength(50)]
        public string StrIdDiagnostico { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public int IntTipo { get; set; }

        [StringLength(1000)]
        public string StrObservacion { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
