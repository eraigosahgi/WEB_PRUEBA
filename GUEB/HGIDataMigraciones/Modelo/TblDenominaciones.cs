namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblDenominaciones
    {
        [Key]
        [StringLength(50)]
        public string StrIdDenominacion { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public double IntValor { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
