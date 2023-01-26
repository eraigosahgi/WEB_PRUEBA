namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblFacturaSerie")]
    public partial class TblFacturaSerie
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrLocal { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrSerie { get; set; }

        [StringLength(50)]
        public string StrSucursal { get; set; }

        [StringLength(50)]
        public string StrCCosto { get; set; }

        [StringLength(50)]
        public string StrSubCCosto { get; set; }

        public DateTime? DatFechaInicial { get; set; }

        public DateTime? DatFechaFinal { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCantidad { get; set; }

        public int? IntValor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntFactor { get; set; }

        public short? Tipo { get; set; }

        public short? Grupo { get; set; }

        public Guid IdSeguridad { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntDescuento { get; set; }

        public virtual TblLocales TblLocales { get; set; }

        public virtual TblProductos TblProductos { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }
    }
}
