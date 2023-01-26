namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblTransportadoras
    {
        [Key]
        [StringLength(50)]
        public string StrCodigo { get; set; }

        [StringLength(100)]
        public string StrNombre { get; set; }

        [StringLength(100)]
        public string StrLogo { get; set; }
    }
}
