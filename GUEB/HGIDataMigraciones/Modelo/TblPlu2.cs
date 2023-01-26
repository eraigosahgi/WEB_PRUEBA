namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblPlu2
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntAno { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntMes { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(1)]
        public string StrTipoPlanilla { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string StrEmpleado { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntContrato { get; set; }

        [Key]
        [Column(Order = 6)]
        public int IntId { get; set; }

        [StringLength(50)]
        public string StrNombre { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatFecIngreso { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatFecRetiro { get; set; }

        [Required]
        [StringLength(1)]
        public string ExoneracionParaf { get; set; }

        [StringLength(1)]
        public string ING { get; set; }

        [StringLength(1)]
        public string RET { get; set; }

        [StringLength(1)]
        public string TDE { get; set; }

        [StringLength(1)]
        public string TAE { get; set; }

        [StringLength(1)]
        public string TDP { get; set; }

        [StringLength(1)]
        public string TAP { get; set; }

        [StringLength(1)]
        public string VSP { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatFecIniVSP { get; set; }

        [StringLength(1)]
        public string VTE { get; set; }

        [StringLength(1)]
        public string VST { get; set; }

        [StringLength(1)]
        public string SLN { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatFecIniSLN { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatFecFinSLN { get; set; }

        [StringLength(1)]
        public string IntDiasSLN { get; set; }

        [StringLength(1)]
        public string IGE { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatFecIniIGE { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatFecFinIGE { get; set; }

        [StringLength(1)]
        public string IntdiasIGE { get; set; }

        [StringLength(1)]
        public string LMA { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatFecIniLMA { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatFecFinLMA { get; set; }

        [StringLength(1)]
        public string IntDiasLMA { get; set; }

        [StringLength(1)]
        public string VAC { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatFecIniVacLr { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatFecFinVacLr { get; set; }

        public int IntDiasVAC { get; set; }

        [StringLength(1)]
        public string StrLicenciaRemunerada { get; set; }

        [StringLength(1)]
        public string IntDiasLicenciaRemunerada { get; set; }

        [StringLength(1)]
        public string AVP { get; set; }

        [StringLength(1)]
        public string VCP { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatFecIniVCT { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatFecFinVCT { get; set; }

        public short? IRP { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatFecIniIRL { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatFecFinIRL { get; set; }

        [StringLength(6)]
        public string StrCodAfp { get; set; }

        [StringLength(6)]
        public string StrCodAfpT { get; set; }

        [StringLength(6)]
        public string StrCodEps { get; set; }

        [StringLength(6)]
        public string StrCodEpsT { get; set; }

        [StringLength(6)]
        public string StrCodCCf { get; set; }

        public int IntDiasLaborales { get; set; }

        public short IntDiasCotP { get; set; }

        public short IntDiasCotS { get; set; }

        public short IntDiasCotRP { get; set; }

        public short IntDiasCotCCF { get; set; }

        public short IntDiasCotPF { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntBasico { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IBCOtros { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntIBCP { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntIBCS { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntIBCRP { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntIBCCCF { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntIBCPF { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntTarP { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCotP { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntApoVolCotP { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntApoVolEmpP { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntApoFspSSol { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntApoFspSSub { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntApovrNoRet { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntTarS { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCotS { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntUpcAdic { get; set; }

        [StringLength(15)]
        public string StrAutIncEg { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntVrIncEg { get; set; }

        [StringLength(15)]
        public string StrAutIncLm { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntVrIncLm { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntTarRp { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCtRP { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCotRp { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntTarCC { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCotCC { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntTarSena { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCotSena { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntTarIcbf { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCotIcbf { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntTarEsap { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCotEsap { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntTarMen { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCotMen { get; set; }

        public int IntNovedad { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorNoIBC { get; set; }

        public int IntHorasLr { get; set; }

        public int IntHorasLaboradas { get; set; }

        public int IntValorVacionesCom { get; set; }

        public int IntDiasVacionesCom { get; set; }

        public int IntDiasIncapacidad { get; set; }

        public int IntDiasVacaciones { get; set; }

        [StringLength(2)]
        public string StrRiesgoAFP { get; set; }

        [StringLength(50)]
        public string StrBeneficiarioPacto { get; set; }

        public short? IntRegPadre { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
