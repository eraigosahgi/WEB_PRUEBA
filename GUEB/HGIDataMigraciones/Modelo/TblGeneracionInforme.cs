namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblGeneracionInforme")]
    public partial class TblGeneracionInforme
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntInforme { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrLinea { get; set; }

        [StringLength(200)]
        public string StrDescripcion { get; set; }

        public short? IntVer { get; set; }

        public short? IntEstadistica { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor2 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor3 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor4 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor5 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor6 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor7 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor8 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor9 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor10 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor11 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor12 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor13 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorAcumulado { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPre1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPre2 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPre3 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPre4 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPre5 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPre6 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPre7 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPre8 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPre9 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPre10 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPre11 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPre12 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPre13 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPreAcumulado { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorRep1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorRep2 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorRep3 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorRep4 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorRep5 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorRep6 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorRep7 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorRep8 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorRep9 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorRep10 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorRep11 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorRep12 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorRep13 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorRepAcumulado { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntAH1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntAH2 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntAV1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntAV2 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntAV3 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntAV4 { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
