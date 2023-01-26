namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblWap")]
    public partial class TblWap
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(12)]
        public string StrDocumento { get; set; }

        [Key]
        [Column(Order = 1)]
        public int IntId { get; set; }

        [StringLength(50)]
        public string StrTercero { get; set; }

        [StringLength(50)]
        public string StrCCosto { get; set; }

        [StringLength(50)]
        public string StrVinculado { get; set; }

        public DateTime? DatFecha { get; set; }

        [StringLength(50)]
        public string StrVendedor { get; set; }

        public int IntDescuentoPie { get; set; }

        [StringLength(255)]
        public string StrObservaciones { get; set; }

        [StringLength(50)]
        public string StrProducto { get; set; }

        public int IntCantidad { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPrecio { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntDescuento { get; set; }

        public short IntCambio { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
