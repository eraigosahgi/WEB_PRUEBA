namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblProductosTercero")]
    public partial class TblProductosTercero
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrTercero { get; set; }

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

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string StrVinculado { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(50)]
        public string StrRefTercero { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPrecio { get; set; }

        public int? IntLista { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntDescuento { get; set; }

        [Required]
        [StringLength(50)]
        public string StrMoneda { get; set; }

        public int IntOrden { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }
    }
}
