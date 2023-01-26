namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblAnos
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntIdAno { get; set; }

        public short IntDiasCalendario { get; set; }

        public short IntPeriodosAdm { get; set; }

        public short IntPeriodosCon { get; set; }

        public int IntSalarioMinimo { get; set; }

        public int IntSubTransporte { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntUvt { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValPensionE { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValSaludE { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValSalud { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValPension { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValCC { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValICBF { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValSena { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValEsap { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValMinE { get; set; }

        [StringLength(1)]
        public string Borrar { get; set; }

        public short IntPeriodosNom1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntIpc1 { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
