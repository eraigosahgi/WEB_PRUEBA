namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblComisiones
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntEmpresa { get; set; }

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
        public string StrTercero { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string IntTipoRecibo { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntRecibo { get; set; }

        [Key]
        [Column(Order = 6)]
        [StringLength(50)]
        public string StrVendedor { get; set; }

        [Key]
        [Column(Order = 7)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntConcepto { get; set; }

        [Key]
        [Column(Order = 8)]
        [StringLength(50)]
        public string StrTipo { get; set; }

        [Key]
        [Column(Order = 9)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntFormaPago { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCantRecaudos { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorRecaudos { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVrDocumento { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorComisionRecaudos { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntComisionRecaudos { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVrPago1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCantVentas { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorVentas { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorComisionVentas { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntComisionVentas { get; set; }

        public int IntEdadDoc { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntParticipa { get; set; }

        public DateTime? DatFechaDocumento { get; set; }

        public DateTime? DatFechaPago { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntDescuentos { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorIva { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
