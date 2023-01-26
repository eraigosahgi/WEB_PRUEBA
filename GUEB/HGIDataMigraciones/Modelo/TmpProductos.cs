namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TmpProductos
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrUsuario { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntSaldoI { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntEntradas { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntSalidas { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCantidadFinal { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorFinal { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorTotalFinal { get; set; }
    }
}
