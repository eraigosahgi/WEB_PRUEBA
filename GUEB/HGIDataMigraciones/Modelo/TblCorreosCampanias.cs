namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblCorreosCampanias
    {
        [Key]
        [StringLength(50)]
        public string StrIdCampania { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [StringLength(158)]
        public string StrAsunto { get; set; }

        public string StrDetalle { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
