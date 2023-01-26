namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblReferenciasPendientes
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrReferencia { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime DatFecha { get; set; }

        [StringLength(50)]
        public string StrObservaciones { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
