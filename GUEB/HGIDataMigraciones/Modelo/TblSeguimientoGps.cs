namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblSeguimientoGps
    {
        [Key]
        public int IntIdentificador { get; set; }

        public int IntIdMovil { get; set; }

        public DateTime DatFechaHora { get; set; }

        public short IntAccion { get; set; }

        [Required]
        [StringLength(50)]
        public string StrUsuario { get; set; }

        [StringLength(50)]
        public string IntTransaccion { get; set; }

        public int? IntDocumento { get; set; }

        [Required]
        [StringLength(50)]
        public string StrLatitud { get; set; }

        [Required]
        [StringLength(50)]
        public string StrLongitud { get; set; }

        [StringLength(50)]
        public string StrPrecision { get; set; }

        [StringLength(50)]
        public string StrAltura { get; set; }

        [StringLength(50)]
        public string StrVelocidad { get; set; }

        [StringLength(50)]
        public string StrCurso { get; set; }

        public string StrObservaciones { get; set; }

        [StringLength(50)]
        public string StrDeviceId { get; set; }

        [StringLength(50)]
        public string StrImei { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
