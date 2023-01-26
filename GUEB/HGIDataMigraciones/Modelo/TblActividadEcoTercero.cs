namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblActividadEcoTercero")]
    public partial class TblActividadEcoTercero
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrActividad { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblActividadEco TblActividadEco { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }
    }
}
