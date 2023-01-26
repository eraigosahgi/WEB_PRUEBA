namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblParametrosCorreo")]
    public partial class TblParametrosCorreo
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntIdEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrtipoCorreo { get; set; }

        [StringLength(50)]
        public string StrMailEnvio { get; set; }

        [StringLength(50)]
        public string StrMailEnvioNombre { get; set; }

        [StringLength(50)]
        public string StrCuentaEnvio { get; set; }

        [StringLength(50)]
        public string StrPwdMailEnvio { get; set; }

        [StringLength(50)]
        public string StrHostEnvio { get; set; }

        public int IntPuertoEnvio { get; set; }

        public bool BitSslEnvio { get; set; }

        [StringLength(50)]
        public string StrMailEnvioCCO { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblEmpresas TblEmpresas { get; set; }

        public virtual TblTiposCorreo TblTiposCorreo { get; set; }
    }
}
