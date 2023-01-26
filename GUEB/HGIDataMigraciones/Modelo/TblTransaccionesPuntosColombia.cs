namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblTransaccionesPuntosColombia")]
    public partial class TblTransaccionesPuntosColombia
    {
        [Key]
        public Guid IdTransaccion { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCodUnicoTransac { get; set; }

        public short IntIdEmpresa { get; set; }

        [Required]
        [StringLength(50)]
        public string IntTransaccion { get; set; }

        public int IntDocumento { get; set; }

        public DateTime DatFechaHora { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCanal { get; set; }

        [Required]
        [StringLength(50)]
        public string StrPuntoVenta { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCajero { get; set; }

        public int IntTipoTransaccion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorTotal { get; set; }

        [Required]
        [StringLength(256)]
        public string StrApi { get; set; }

        public bool IntExitoso { get; set; }

        [Required]
        [StringLength(20)]
        public string StrIp { get; set; }

        [Required]
        [StringLength(50)]
        public string StrEstacionID { get; set; }

        [StringLength(4)]
        public string StrRecordType { get; set; }

        public int? IntNumeroRegistro { get; set; }

        [StringLength(10)]
        public string StrlocationCode { get; set; }

        [StringLength(50)]
        public string StrEstacionoriginalTransac { get; set; }

        [StringLength(50)]
        public string IntDocumentoOriginalTransac { get; set; }

        [StringLength(50)]
        public string StrCajeroOriginalTransac { get; set; }

        [StringLength(50)]
        public string StrlocationCodeOriginalTransac { get; set; }

        public DateTime? DatFechaHoraOriginalTransac { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntpointsEarned { get; set; }

        [StringLength(20)]
        public string StrdocumentNo { get; set; }

        [StringLength(50)]
        public string StrapprobationNumber { get; set; }

        [StringLength(4)]
        public string StrDocumentType { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntTotalPrice { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntBonuspointsEarned { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPointRedeemed { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? InttotalCashRedeemed { get; set; }

        public string ResultCode { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
