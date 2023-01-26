namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblActividadTipoEvento")]
    public partial class TblActividadTipoEvento
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrTipoEvento { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrActividad { get; set; }

        public int? IntOrden { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
