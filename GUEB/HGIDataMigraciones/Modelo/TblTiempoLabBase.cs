namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblTiempoLabBase")]
    public partial class TblTiempoLabBase
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrEmpleado { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime DatFechaHora { get; set; }

        public int? IntTipo { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
