namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblLocalesPropietarios
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrLocal { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrPropietario { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPorcentaje { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblLocales TblLocales { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }
    }
}
