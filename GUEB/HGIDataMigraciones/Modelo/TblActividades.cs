namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblActividades
    {
        [Key]
        [StringLength(50)]
        public string StrIdActividad { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public int? IntTipo { get; set; }

        public short IntEstado { get; set; }

        public short IntVisibilidad { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
