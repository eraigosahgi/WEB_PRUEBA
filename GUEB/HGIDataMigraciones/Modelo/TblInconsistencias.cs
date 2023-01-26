namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblInconsistencias
    {
        [Key]
        public int IntId { get; set; }

        [StringLength(50)]
        public string StrUsuario { get; set; }

        public string StrMensaje { get; set; }

        [StringLength(50)]
        public string StrCampo1 { get; set; }

        [StringLength(50)]
        public string StrCampo2 { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
