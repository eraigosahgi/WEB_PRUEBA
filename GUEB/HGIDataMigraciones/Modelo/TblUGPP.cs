namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblUGPP")]
    public partial class TblUGPP
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [StringLength(2)]
        public string StrTipoCotizante { get; set; }

        public int? IntSubTipoCotizante { get; set; }

        [StringLength(200)]
        public string StrcondicionespecialEmpresa { get; set; }

        [StringLength(2)]
        public string IntExtranjeroNoCotizaPension { get; set; }

        [StringLength(2)]
        public string IntColombianoExterior { get; set; }

        [StringLength(2)]
        public string IntActividadAltoriesgo { get; set; }

        [Required]
        [StringLength(2)]
        public string StrTipoId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrEmpleado { get; set; }

        public short IntContrato { get; set; }

        [Required]
        [StringLength(2)]
        public string TipoDocumentoPagodeaportes { get; set; }

        [Required]
        [StringLength(50)]
        public string DocumentoPagoDeAportes { get; set; }

        [StringLength(50)]
        public string StrNombre { get; set; }

        [StringLength(50)]
        public string StrCargo { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntAno { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntMes { get; set; }

        [Required]
        [StringLength(1)]
        public string IntSalarioIntegral { get; set; }

        [StringLength(1)]
        public string StrNovedadIncapacidad { get; set; }

        [StringLength(1)]
        public string StrNovedadMaternidad { get; set; }

        [StringLength(1)]
        public string StrLicenciaRemunerada { get; set; }

        [StringLength(1)]
        public string StrNovedadSuspencion { get; set; }

        [StringLength(1)]
        public string StrNovedadVacaciones { get; set; }

        public int? IntDiasLaborados { get; set; }

        public int? IntDiasIncapacidad { get; set; }

        public int? IntDiasMaternidad { get; set; }

        public int? IntDiasLicenciaRemunerada { get; set; }

        public int? IntLicenciaNoRemunerada { get; set; }

        public int? IntDiasVacaciones { get; set; }

        public int? IntDiasHuelga { get; set; }

        public int? IntTotalDias { get; set; }

        [StringLength(1)]
        public string StrIngreso { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatFechaIngreso { get; set; }

        [StringLength(1)]
        public string StrRetiro { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatFecRetiro { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatInicioVacaciones { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatTerminaVacaciones { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatInicioLicenciaRemunerada { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatInicioLicenciaNoRemunerada { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatInicioHuela { get; set; }

        [StringLength(50)]
        public string StrObserevaciones { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
