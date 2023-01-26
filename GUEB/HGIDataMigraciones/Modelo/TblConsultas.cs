namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblConsultas
    {
        [Key]
        [StringLength(50)]
        public string StrIdConsulta { get; set; }

        public short? IntTipo { get; set; }

        public string Strsql { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
