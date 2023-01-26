namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblSMSEnviados
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string StrUsuario { get; set; }

        public DateTime DatFecha { get; set; }

        public int IntEnvio { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [Required]
        [StringLength(15)]
        public string StrCelular { get; set; }

        [Required]
        [StringLength(50)]
        public string StrEstacion { get; set; }

        public int IntAplicativo { get; set; }

        [Required]
        [StringLength(200)]
        public string StrResultado { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
