namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblEstadosXTipoEvento")]
    public partial class TblEstadosXTipoEvento
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrTipoEvento { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrEstado { get; set; }

        public int? IntOrden { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblEstado TblEstado { get; set; }

        public virtual TblTiposEvento TblTiposEvento { get; set; }
    }
}
