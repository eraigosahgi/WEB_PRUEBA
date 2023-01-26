namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblDetDocumentoValidacion")]
    public partial class TblDetDocumentoValidacion
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IntTransaccion { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntDocumento { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCantidad { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCantidadDoc { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntDiferencia { get; set; }

        public int IntId { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorUnitario { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorDescuento { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorUnitarioActual { get; set; }
    }
}
