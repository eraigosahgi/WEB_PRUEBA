namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblMMTemporal")]
    public partial class TblMMTemporal
    {
        [Key]
        public int IntId { get; set; }

        [StringLength(50)]
        public string StrTercero { get; set; }

        [StringLength(50)]
        public string StrConcepto { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorX { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntBaseX { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntDebitoX { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCreditoX { get; set; }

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

        public Guid IdSeguridad { get; set; }
    }
}
