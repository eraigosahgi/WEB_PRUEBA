namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblRegistro")]
    public partial class TblRegistro
    {
        [Key]
        [StringLength(50)]
        public string StrNombre { get; set; }

        public short? IntEstado { get; set; }

        [StringLength(255)]
        public string StrRutaC { get; set; }

        [StringLength(50)]
        public string IntVersionBd { get; set; }

        public short IntValAud { get; set; }

        [StringLength(50)]
        public string StrNit { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
