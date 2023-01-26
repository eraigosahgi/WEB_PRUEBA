namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblLogCopias
    {
        [Key]
        public int IntId { get; set; }

        public short IntEmpresa { get; set; }

        [Required]
        [StringLength(50)]
        public string StrUsuario { get; set; }

        [StringLength(250)]
        public string StrRutaCopias { get; set; }

        public DateTime? DatFecha { get; set; }

        [StringLength(50)]
        public string StrAplicativo { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
