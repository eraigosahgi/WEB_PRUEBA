namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TmpVacacionesMasiva")]
    public partial class TmpVacacionesMasiva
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

        [StringLength(50)]
        public string StrNombre { get; set; }

        public decimal IntBasico { get; set; }

        public decimal IntPromedio { get; set; }

        public DateTime? DatFechaInicial { get; set; }

        public DateTime? DatFechaFinal { get; set; }

        public short IntDiasCausados { get; set; }

        public short IntDiasLiquidados { get; set; }

        public short IntDiasPendientes { get; set; }

        public short IntDiasDisfrutados { get; set; }

        public short? IntDiasLaborados { get; set; }

        public short IntDiasCompensados { get; set; }

        public DateTime? DatFechaInicialD { get; set; }

        public DateTime? DatFechaFinalD { get; set; }

        public DateTime? DatFechaRegreso { get; set; }

        public decimal IntValor { get; set; }

        public decimal IntValorAct { get; set; }

        public decimal IntValorAnt { get; set; }

        public decimal IntValorDis { get; set; }

        public decimal IntValorCom { get; set; }

        public decimal IntValorPV { get; set; }

        public decimal IntValorP1 { get; set; }

        public decimal IntValorP2 { get; set; }

        public decimal IntValorP3 { get; set; }

        public decimal IntValorPC1 { get; set; }

        public decimal IntValorPC2 { get; set; }

        public decimal IntValorPC3 { get; set; }

        public decimal IntBase { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
