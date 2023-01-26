namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblSaldosBancos
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntAno { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntPeriodo { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrBanco { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntSaldoI { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntSaldoF { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblBancos TblBancos { get; set; }

        public virtual TblCalendarioAdm TblCalendarioAdm { get; set; }

        public virtual TblEmpresas TblEmpresas { get; set; }
    }
}
