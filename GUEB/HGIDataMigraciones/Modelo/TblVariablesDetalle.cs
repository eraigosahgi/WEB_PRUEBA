namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblVariablesDetalle")]
    public partial class TblVariablesDetalle
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string IntVariable { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntAno { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntPeriodo { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string StrSucursal { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(50)]
        public string StrCcosto { get; set; }

        [Key]
        [Column(Order = 6)]
        [StringLength(50)]
        public string StrSubCcosto { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(50)]
        public string StrReferencia { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPresupuesto { get; set; }

        public string StrAnalisisCausa { get; set; }

        public string StrPropuesta { get; set; }

        public bool BolCumple { get; set; }

        public bool BolReqAccion { get; set; }

        public int IntAccion { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblCalendarioAdm TblCalendarioAdm { get; set; }

        public virtual TblCCosto TblCCosto { get; set; }

        public virtual TblEmpresas TblEmpresas { get; set; }

        public virtual TblSubCCosto TblSubCCosto { get; set; }

        public virtual TblSucursales TblSucursales { get; set; }

        public virtual TblVariables TblVariables { get; set; }
    }
}
