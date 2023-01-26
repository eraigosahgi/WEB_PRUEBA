namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblVacaciones
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrEmpleado { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntContrato { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntPeriodo { get; set; }

        public DateTime? DatFechaInicial { get; set; }

        public DateTime? DatFechaFinal { get; set; }

        public short IntDiasCausados { get; set; }

        public short IntDiasLiquidados { get; set; }

        public short IntDiasPendientes { get; set; }

        [StringLength(1)]
        public string Borrar { get; set; }

        public short IntDiasDisfrutados1 { get; set; }

        public short? IntDiasLaborados1 { get; set; }

        public DateTime? DatFechaInicialD1 { get; set; }

        public DateTime? DatFechaFinalD1 { get; set; }

        public DateTime? DatFechaRegreso1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValor1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorLab1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorP11 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorP21 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorP31 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntBase1 { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblEmpleados TblEmpleados { get; set; }
    }
}
