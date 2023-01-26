namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblSmsCampanias
    {
        [Key]
        [StringLength(50)]
        public string StrIdCampania { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [StringLength(160)]
        public string StrDetalle { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
