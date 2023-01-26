namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblFacturaE")]
    public partial class TblFacturaE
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

        public Guid IdSeguridad { get; set; }

        [StringLength(50)]
        public string StrFacturaEGuid { get; set; }

        public DateTime? DatFechaEnvio { get; set; }

        public int? IntProceso { get; set; }

        [StringLength(500)]
        public string StrProcesoDes { get; set; }

        public short? IntEstado { get; set; }

        public DateTime? DatFechaProceso { get; set; }

        public int? IntAceptacionAdquiriente { get; set; }

        [StringLength(500)]
        public string StrMotivoRechazo { get; set; }

        public int? IntProcesoFinalizado { get; set; }

        [StringLength(255)]
        public string StrRutaPDF { get; set; }

        [StringLength(255)]
        public string StrRutaXML { get; set; }

        [StringLength(255)]
        public string StrUrlAnexos { get; set; }

        [StringLength(255)]
        public string StrUrlAuditoria { get; set; }

        public string Strmensaje { get; set; }

        public bool IntEnviar { get; set; }

        public short IntVersionFe { get; set; }

        public short? IntEstadoFacturaE { get; set; }

        public string StrCodigoQR { get; set; }

        public virtual TblDocumentos TblDocumentos { get; set; }
    }
}
