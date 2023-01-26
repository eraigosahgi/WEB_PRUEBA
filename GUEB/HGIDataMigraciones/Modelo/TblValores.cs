namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblValores
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntBodega { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCantidad { get; set; }

        public int? IntFisico { get; set; }

        public int? IntNuevoFisico { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
