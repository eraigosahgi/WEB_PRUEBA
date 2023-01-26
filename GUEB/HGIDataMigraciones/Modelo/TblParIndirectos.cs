namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblParIndirectos
    {
        [Key]
        public int IntId { get; set; }

        public int? IntModo { get; set; }

        public int? IntEmpresa { get; set; }

        [StringLength(50)]
        public string StrSucursal { get; set; }

        [StringLength(50)]
        public string StrCCosto { get; set; }

        [StringLength(50)]
        public string StrSubCCosto { get; set; }

        [StringLength(50)]
        public string StrCBase { get; set; }

        [StringLength(50)]
        public string StrCDebito { get; set; }

        [StringLength(50)]
        public string StrCCredito { get; set; }

        public int? IntTipo { get; set; }

        [StringLength(50)]
        public string StrSucursalDes { get; set; }

        [StringLength(50)]
        public string StrCCostoDes { get; set; }

        [StringLength(50)]
        public string StrSubCCostoDes { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPorcentaje { get; set; }

        public bool? IntVisible { get; set; }

        public short? IntGrupo { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
