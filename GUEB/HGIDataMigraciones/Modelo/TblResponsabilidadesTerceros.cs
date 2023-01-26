namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblResponsabilidadesTerceros
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(10)]
        public string StrResponsabilidad { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblResponsabilidadesDIAN TblResponsabilidadesDIAN { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }
    }
}
