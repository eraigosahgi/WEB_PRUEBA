namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblConActivosSeguros
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrActivo { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrPoliza { get; set; }

        [StringLength(50)]
        public string StrAsegurador { get; set; }

        public int? IntValor { get; set; }

        public DateTime? DatFechaI { get; set; }

        public DateTime? DatFechaF { get; set; }

        [StringLength(1000)]
        public string StrObservaciones { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
