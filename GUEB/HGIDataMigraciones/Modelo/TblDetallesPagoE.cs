namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblDetallesPagoE")]
    public partial class TblDetallesPagoE
    {
        [Key]
        [Column(Order = 0)]
        public Guid StrIdRegistro { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntDocumento { get; set; }

        [Required]
        [StringLength(50)]
        public string IntTransaccion { get; set; }

        public int IntEmpresa { get; set; }

        [Required]
        [StringLength(50)]
        public string StrIdBanco { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorPago { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
