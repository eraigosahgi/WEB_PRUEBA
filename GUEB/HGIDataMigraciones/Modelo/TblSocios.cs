namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblSocios
    {
        [Key]
        [StringLength(50)]
        public string StrTercero { get; set; }

        public int? IntVal { get; set; }

        public int? IntVPar { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
