namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblPagoEConfirmacion")]
    public partial class TblPagoEConfirmacion
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrIdPlataforma { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrIdHgi { get; set; }

        public short IntEstadoVerificacion { get; set; }

        public DateTime DatFecha { get; set; }

        [StringLength(50)]
        public string StrTicketID { get; set; }

        [StringLength(50)]
        public string StrTransaccionPago { get; set; }

        public int? IntEstadoPago { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCliente { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCampo1 { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCampo2 { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCampo3 { get; set; }

        public int? IntCicloTransaccion { get; set; }

        [StringLength(50)]
        public string StrCodigoBanco { get; set; }

        public int? IntCodigoServicio { get; set; }

        public int? IntFormaPago { get; set; }

        [StringLength(50)]
        public string StrCodigoFranquicia { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorPago { get; set; }

        public DateTime? DatFechaVerificacion { get; set; }

        [StringLength(500)]
        public string StrMensaje { get; set; }

        [StringLength(50)]
        public string StrCodigoBancoPago { get; set; }

        public short? IntDocPago { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
