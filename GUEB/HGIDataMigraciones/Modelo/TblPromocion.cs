namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblPromocion")]
    public partial class TblPromocion
    {
        [Key]
        [Column(Order = 0)]
        public DateTime DatFechaI { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime DatFechaF { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrLinea { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrGrupo { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPrecio { get; set; }

        public int? IntLista { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntDescuento { get; set; }

        [Required]
        [StringLength(50)]
        public string StrDescuento { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [Required]
        [StringLength(50)]
        public string IntTipoTercero { get; set; }

        public Guid IdSeguridad { get; set; }

        [Required]
        [StringLength(50)]
        public string StrClase { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTipo { get; set; }

        [Required]
        [StringLength(50)]
        public string StrPParametro1 { get; set; }

        [Required]
        [StringLength(50)]
        public string StrBodega { get; set; }
    }
}
