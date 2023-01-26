namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblDocumentosAdquiriente")]
    public partial class TblDocumentosAdquiriente
    {
        [Key]
        [StringLength(50)]
        public string StrIdRegistro { get; set; }

        [Required]
        [StringLength(50)]
        public string IntTransaccion { get; set; }

        public int IntDocumento { get; set; }

        [Required]
        [StringLength(50)]
        public string IntDocAdquiriente { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTercero { get; set; }

        public DateTime DatFecha { get; set; }

        public short IntEmpresa { get; set; }

        public int? IntProcesoDian { get; set; }

        [StringLength(500)]
        public string StrProcesoDes { get; set; }

        [StringLength(500)]
        public string StrMotivoRechazo { get; set; }

        [StringLength(255)]
        public string StrRutaAcuse { get; set; }

        public int? IntTipo { get; set; }

        public int? IntEstado { get; set; }

        public bool IntGestion { get; set; }

        public Guid IdSeguridad { get; set; }

        [StringLength(255)]
        public string StrRutaXML { get; set; }

        public bool IntAprobado { get; set; }

        public short? IntEstadoEvento { get; set; }

        public virtual TblDocumentos TblDocumentos { get; set; }
    }
}
