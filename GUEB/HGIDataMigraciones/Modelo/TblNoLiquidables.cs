namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblNoLiquidables
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrConcepto { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrRegimen { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrCargo { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrEmpleado { get; set; }

        [StringLength(50)]
        public string StrSucursal { get; set; }

        [StringLength(50)]
        public string StrCCosto { get; set; }

        [StringLength(50)]
        public string StrSubCCosto { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblConceptosNom TblConceptosNom { get; set; }
    }
}
