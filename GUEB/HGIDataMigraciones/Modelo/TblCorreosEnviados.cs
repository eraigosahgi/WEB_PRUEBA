namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblCorreosEnviados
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
        [StringLength(200)]
        public string StrMail { get; set; }

        [StringLength(50)]
        public string StrAsunto { get; set; }

        [StringLength(2000)]
        public string StrAdjunto { get; set; }

        [Required]
        [StringLength(50)]
        public string StrEstacion { get; set; }

        public int IntAplicativo { get; set; }

        [Required]
        [StringLength(200)]
        public string StrResultado { get; set; }

        [StringLength(200)]
        public string StrIdServidor { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }
    }
}
