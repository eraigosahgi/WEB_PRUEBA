namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblEmpleadosContratos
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

        [Required]
        [StringLength(50)]
        public string StrTipoCotizante { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTipoVinculacion { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCargo { get; set; }

        [Column(TypeName = "date")]
        public DateTime datFecIngreso { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatVenceContrato { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatInicioAno { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntSalarioActual { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntSalarioHora { get; set; }

        public DateTime? DatFecRetiro { get; set; }

        [StringLength(2000)]
        public string StrMotivoRetiro { get; set; }

        public DateTime? DatLiqUltimaNomina { get; set; }

        public int IntLiqAuxTransporte { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntLiqCesantias { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntLiqIntCesantias { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntLiqVacaciones { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntLiqPrima { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntLiqSalariosXPagar { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntLiqIndemnizacion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntLiqOtrosPagos { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntLiqDeducciones { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntLiqPago { get; set; }

        public int IntdiasLaborados { get; set; }

        public short IntEstado { get; set; }

        public int IntBaseLiquidacion { get; set; }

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
        public decimal IntLiqCesantiasAnt { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntLiqIntCesantiasAnt { get; set; }

        [StringLength(50)]
        public string StrLiqCesantiasAnt { get; set; }

        [StringLength(50)]
        public string StrLiqIntCesantiasAnt { get; set; }

        [StringLength(200)]
        public string StrOtrosPagos { get; set; }

        [StringLength(200)]
        public string StrDeducciones { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblEmpleados TblEmpleados { get; set; }

        public virtual TblTipoContrato TblTipoContrato { get; set; }

        public virtual TblTiposCotizantes TblTiposCotizantes { get; set; }
    }
}
