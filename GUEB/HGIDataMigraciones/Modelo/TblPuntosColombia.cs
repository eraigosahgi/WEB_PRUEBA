namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblPuntosColombia")]
    public partial class TblPuntosColombia
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntIdEmpresa { get; set; }

        [StringLength(200)]
        public string StrUrlPuntosColombia { get; set; }

        [StringLength(50)]
        public string StrPrefijo { get; set; }

        [StringLength(200)]
        public string StrRutaCertificado { get; set; }

        [StringLength(200)]
        public string StrClaveCertificado { get; set; }

        [StringLength(200)]
        public string StrToken { get; set; }

        public DateTime? DatFechaHora { get; set; }

        [StringLength(200)]
        public string StrClientID { get; set; }

        [StringLength(200)]
        public string StrClientSecret { get; set; }

        [StringLength(200)]
        public string StrScope { get; set; }

        public int IntConsecutivoRedencion { get; set; }

        public int IntConsecutivoAcumulacion { get; set; }

        public int IntConsecutivoAnulacion { get; set; }

        [StringLength(300)]
        public string StrUrlFtp { get; set; }

        [StringLength(50)]
        public string StrUsuario { get; set; }

        [StringLength(200)]
        public string StrClave { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
