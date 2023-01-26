namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TmpRotacionInventario")]
    public partial class TmpRotacionInventario
    {
        public bool? Seleccionar { get; set; }

        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntVentasDia { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntVentasMes { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntVMesAnterior { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntSaldo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPromedio { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntReorden { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntVrUltCompra { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrUsuarioGra { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IntId { get; set; }
    }
}
