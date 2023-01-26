namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblEdiOc")]
    public partial class TblEdiOc
    {
        [Key]
        public int IntId { get; set; }

        public DateTime? DatFecha { get; set; }

        public DateTime? DatFechaEntregaMin { get; set; }

        public DateTime? DatFechaEntregaMax { get; set; }

        [StringLength(50)]
        public string DatHora { get; set; }

        [StringLength(50)]
        public string StrOrden { get; set; }

        [StringLength(50)]
        public string StrProveedor { get; set; }

        [StringLength(50)]
        public string StrTercero { get; set; }

        [StringLength(50)]
        public string StrDependencia { get; set; }

        [StringLength(50)]
        public string StrSeccion { get; set; }

        [StringLength(50)]
        public string StrEntrega { get; set; }

        [StringLength(50)]
        public string StrFacturaA { get; set; }

        [StringLength(50)]
        public string StrCodigoBarras { get; set; }

        public int? IntItem { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPrecio1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPrecio2 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPrecio3 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCantidad1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntEmbalaje { get; set; }

        [StringLength(50)]
        public string StrLocalizacion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCantidad2 { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
