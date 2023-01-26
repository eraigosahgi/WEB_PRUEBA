namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblPuntosXProductos
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrTransaccion { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrLinea { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrGrupo { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorTotal { get; set; }

        public int IntCantidad { get; set; }

        public int IntPuntos { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
