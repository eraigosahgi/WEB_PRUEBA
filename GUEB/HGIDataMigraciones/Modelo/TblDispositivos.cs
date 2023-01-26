namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblDispositivos
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrIdDispositivo { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [StringLength(50)]
        public string StrIp { get; set; }

        public int IntModelo { get; set; }

        public int IntPuerto { get; set; }

        public int IntContrasena { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
