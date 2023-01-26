namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblFletes
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrTransportador { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrCiudad { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblCiudades TblCiudades { get; set; }

        public virtual TblTransportadores TblTransportadores { get; set; }
    }
}
