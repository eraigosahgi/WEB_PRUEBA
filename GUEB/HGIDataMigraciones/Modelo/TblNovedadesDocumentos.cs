namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblNovedadesDocumentos
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Tipo { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrVinculado { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string StrDoc { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Key]
        [Column(Order = 6)]
        [StringLength(50)]
        public string StrLote { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(50)]
        public string StrSerie { get; set; }

        [Key]
        [Column(Order = 8)]
        [StringLength(50)]
        public string StrSerie1 { get; set; }

        [Key]
        [Column(Order = 9)]
        [StringLength(50)]
        public string StrDocumentoRef { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCantidad { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntFactor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCantidadAgrupada { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorUnitario { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntBase { get; set; }

        public int? IntEdad { get; set; }

        public DateTime? DatFecha { get; set; }

        public DateTime? DatFechaI { get; set; }

        public DateTime? DatFechaf { get; set; }

        [Required]
        [StringLength(50)]
        public string StrVendedor { get; set; }

        [StringLength(255)]
        public string StrDescripcion { get; set; }

        public int IntOrigen { get; set; }

        [Required]
        [StringLength(50)]
        public string StrMoneda { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntDescuento { get; set; }

        [StringLength(500)]
        public string StrObservaciones { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblProductos TblProductos { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }
    }
}
