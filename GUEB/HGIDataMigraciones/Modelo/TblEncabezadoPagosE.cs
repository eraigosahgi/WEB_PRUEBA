namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblEncabezadoPagosE")]
    public partial class TblEncabezadoPagosE
    {
        [Key]
        public Guid StrIdRegistro { get; set; }

        public short IntEmpresa { get; set; }

        [StringLength(50)]
        public string StrIdHgi { get; set; }

        [StringLength(50)]
        public string StrIdPlataforma { get; set; }

        public short? IntEstadoVerificacion { get; set; }

        public DateTime DatFecha { get; set; }

        [StringLength(50)]
        public string StrTicketId { get; set; }

        [StringLength(50)]
        public string StrTransaccionPago { get; set; }

        public int? IntEstadoPago { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCliente { get; set; }

        [StringLength(50)]
        public string StrCampo1 { get; set; }

        [StringLength(50)]
        public string StrCampo2 { get; set; }

        [StringLength(50)]
        public string StrCampo3 { get; set; }

        public int? IntCicloTransaccion { get; set; }

        [StringLength(50)]
        public string StrCodigoBanco { get; set; }

        [StringLength(200)]
        public string StrDescripcionBanco { get; set; }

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

        public short? IntTipoPago { get; set; }

        [StringLength(50)]
        public string StrTransDocPago { get; set; }

        public int? IntDocPago { get; set; }

        public byte[] StrPeticionInicio { get; set; }

        public Guid IdSeguridad { get; set; }

        public bool IntProcesar { get; set; }

        public int? IntEstado { get; set; }
    }
}
