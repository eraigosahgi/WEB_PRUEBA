namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblCambioMonedas
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrMoneda { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime DatFecha { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCambio { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblMonedas TblMonedas { get; set; }
    }
}
