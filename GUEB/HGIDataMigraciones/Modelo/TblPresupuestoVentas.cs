namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblPresupuestoVentas
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntAno { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntPeriodo { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string IntTransaccion { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string StrSucursal { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(50)]
        public string StrCCosto { get; set; }

        [Key]
        [Column(Order = 6)]
        [StringLength(50)]
        public string StrSubCCosto { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(50)]
        public string StrVendedor { get; set; }

        [Key]
        [Column(Order = 8)]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [Key]
        [Column(Order = 9)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCantidad { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValor { get; set; }

        [StringLength(50)]
        public string StrDato0 { get; set; }

        public Guid IdSeguridad { get; set; }

        [Required]
        [StringLength(50)]
        public string StrLote { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTalla { get; set; }

        [Required]
        [StringLength(50)]
        public string StrColor { get; set; }
    }
}
