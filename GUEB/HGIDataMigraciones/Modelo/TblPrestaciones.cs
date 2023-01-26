namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblPrestaciones
    {
        [Key]
        [StringLength(50)]
        public string StrEmpleado { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCesantiasDiasBase { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCesantiasDias { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCesantiasValor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCesantiasIntereses { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVacacionesDiasBase { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVacacionesDias { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVacacionesValor { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
