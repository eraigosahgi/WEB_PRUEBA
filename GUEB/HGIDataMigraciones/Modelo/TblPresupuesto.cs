namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblPresupuesto")]
    public partial class TblPresupuesto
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
        [StringLength(50)]
        public string StrCuenta { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrSucursal { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string StrCCosto { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(50)]
        public string StrSubCCosto { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntTotal { get; set; }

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

        public Guid IdSeguridad { get; set; }

        public virtual TblCCosto TblCCosto { get; set; }

        public virtual TblEmpresas TblEmpresas { get; set; }

        public virtual TblPlanContablePCGA TblPlanContablePCGA { get; set; }

        public virtual TblSubCCosto TblSubCCosto { get; set; }

        public virtual TblSucursales TblSucursales { get; set; }
    }
}
