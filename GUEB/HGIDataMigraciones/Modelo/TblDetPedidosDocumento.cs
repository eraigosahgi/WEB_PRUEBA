namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblDetPedidosDocumento")]
    public partial class TblDetPedidosDocumento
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

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IntId { get; set; }

        [Required]
        [StringLength(50)]
        public string StrUsuarioGra { get; set; }

        [StringLength(50)]
        public string IntEstado { get; set; }

        [StringLength(500)]
        public string StrDescripcion1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorUnitario { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorTotal { get; set; }

        public int? IntOrdenCompra { get; set; }

        public DateTime? DatFechaLlego { get; set; }

        [StringLength(50)]
        public string IntEstadoVentas { get; set; }

        public DateTime? DatFechaInformo { get; set; }

        public int? IntPedido { get; set; }

        public int? IntFactura { get; set; }
    }
}
