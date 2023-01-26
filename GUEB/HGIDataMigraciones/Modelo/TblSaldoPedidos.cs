namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblSaldoPedidos
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntAno { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntPeriodo { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string IntTransaccion { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntDocumento { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [Key]
        [Column(Order = 6)]
        [StringLength(50)]
        public string StrVinculado { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Key]
        [Column(Order = 8)]
        [StringLength(50)]
        public string StrSerie1 { get; set; }

        [Key]
        [Column(Order = 9)]
        [StringLength(50)]
        public string StrLote { get; set; }

        [Key]
        [Column(Order = 10)]
        [StringLength(50)]
        public string StrTalla { get; set; }

        [Key]
        [Column(Order = 11)]
        [StringLength(50)]
        public string StrColor { get; set; }

        [Key]
        [Column(Order = 12)]
        [StringLength(50)]
        public string IntBodega { get; set; }

        [Key]
        [Column(Order = 13)]
        [StringLength(50)]
        public string IntDocumentoRef { get; set; }

        public int IntId { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPedidoInicial { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntSaldoAnterior { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPorDescuento { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorTotal { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntFactor { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblProductos TblProductos { get; set; }

        public virtual TblTransacciones TblTransacciones { get; set; }
    }
}
