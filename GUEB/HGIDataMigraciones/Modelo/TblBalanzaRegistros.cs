namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblBalanzaRegistros
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string IntBodega { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrEANDoc { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Key]
        [Column(Order = 3, TypeName = "date")]
        public DateTime DatFecha { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCantidad { get; set; }

        public bool IntFacturado { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
