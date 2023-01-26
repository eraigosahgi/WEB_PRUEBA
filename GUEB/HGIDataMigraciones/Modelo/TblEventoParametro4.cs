namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblEventoParametro4
    {
        [Key]
        public int IntId { get; set; }

        public short IntEmpresa { get; set; }

        public int IntEvento { get; set; }

        [Required]
        [StringLength(50)]
        public string StrParametro { get; set; }
    }
}
