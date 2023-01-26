namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblDescuentos
    {
        [Key]
        [StringLength(50)]
        public string StrIdDescuento { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorDescuento { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
