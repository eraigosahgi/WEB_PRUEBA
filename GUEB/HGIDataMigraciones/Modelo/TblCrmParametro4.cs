namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblCrmParametro4
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrIdParametro { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrParametro { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public int? IntOrden { get; set; }

        public DateTime? DatFechaInicial { get; set; }

        public DateTime? DatFechaFinal { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
