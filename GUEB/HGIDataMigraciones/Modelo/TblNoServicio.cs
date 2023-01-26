namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblNoServicio")]
    public partial class TblNoServicio
    {
        public int IntEmpresa { get; set; }

        [Key]
        public DateTime DatFecha { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [Required]
        [StringLength(50)]
        public string StrReferencia { get; set; }

        public int IntTipo { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
