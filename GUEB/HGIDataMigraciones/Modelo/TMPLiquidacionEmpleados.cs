namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TMPLiquidacionEmpleados
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrEmpleado { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntContrato { get; set; }

        public short IntTipoContrato { get; set; }

        [Column(TypeName = "date")]
        public DateTime datFecIngreso { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatVenceContrato { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatInicioAno { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntSalarioActual { get; set; }

        public DateTime? DatFecRetiro { get; set; }

        public DateTime? DatLiqUltimaNomina { get; set; }

        [StringLength(2000)]
        public string StrMotivoRetiro { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntLiqAuxTransporte { get; set; }

        public int? IntdiasLaborados { get; set; }

        public int? IntdiasSemestre { get; set; }

        public int? IntdiasIndemnizacion { get; set; }

        public int? IntdiasAno { get; set; }

        public int? IntdiasUltimoAno { get; set; }

        public int? IntdiasVacaciones { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntBaseCesantias { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntAnticipoCesantias { get; set; }

        public int? IntMesesCesantias { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntLiqCesantias { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntAnticipoIntCesantias { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntLiqIntCesantias { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntBaseVacaciones { get; set; }

        public int? IntMesesVacaciones { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntLiqVacaciones { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntBasePrima { get; set; }

        public int? IntMesesPrima { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntLiqPrima { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntLiqIndemnizacion { get; set; }

        public int? IntBaseLiquidacion { get; set; }

        [StringLength(50)]
        public string StrLiqCesantias { get; set; }

        [StringLength(50)]
        public string StrLiqIntCesantias { get; set; }

        [StringLength(50)]
        public string StrLiqVacaciones { get; set; }

        [StringLength(50)]
        public string StrLiqPrima { get; set; }

        [StringLength(50)]
        public string StrLiqIndemnizacion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntBaseCesantiasAnt { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntAnticipoCesantiasAnt { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntLiqCesantiasAnt { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntAnticipoIntCesantiasAnt { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntLiqIntCesantiasAnt { get; set; }

        [StringLength(50)]
        public string StrLiqCesantiasAnt { get; set; }

        [StringLength(50)]
        public string StrLiqIntCesantiasAnt { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntLiqPago { get; set; }
    }
}
