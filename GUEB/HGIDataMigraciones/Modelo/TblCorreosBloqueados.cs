namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblCorreosBloqueados
    {
        [Key]
        [StringLength(200)]
        public string StrMail { get; set; }

        [StringLength(50)]
        public string StrTercero { get; set; }

        public int? IntTipo { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatFecha { get; set; }

        [StringLength(100)]
        public string StrDescripcion { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
