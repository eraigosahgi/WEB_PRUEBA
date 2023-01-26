namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblNominaDianAjuste")]
    public partial class TblNominaDianAjuste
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
        public short IntMes { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrEmpleado { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntContrato { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(50)]
        public string StrDocumento { get; set; }

        [Required]
        [StringLength(50)]
        public string StrDocumentoPpal { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? intValorPagos { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? intValorDeducciones { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? intValorNetos { get; set; }

        public int? IntProceso { get; set; }

        public short? IntEstado { get; set; }

        public short? IntEstadoNomniaE { get; set; }

        [StringLength(255)]
        public string StrRutaPDF { get; set; }

        [StringLength(255)]
        public string StrRutaXML { get; set; }

        [StringLength(255)]
        public string StrUrlAuditoria { get; set; }

        public bool IntEnviar { get; set; }

        [StringLength(200)]
        public string StrNominaECude { get; set; }

        public Guid IdSeguridad { get; set; }

        [StringLength(500)]
        public string Strmensaje { get; set; }

        public DateTime? DatFechaEnvio { get; set; }

        public DateTime? DatFechaProceso { get; set; }

        [StringLength(50)]
        public string StrNominaDianGuid { get; set; }

        public short IntReenvio { get; set; }
    }
}
