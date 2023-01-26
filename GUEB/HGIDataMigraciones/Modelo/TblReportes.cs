namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblReportes
    {
        [Key]
        [StringLength(3)]
        public string StrIdReporte { get; set; }

        [Required]
        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public string StrReporte { get; set; }

        public short Activado { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
