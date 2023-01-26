namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblParametrosCia")]
    public partial class TblParametrosCia
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntCompania { get; set; }

        [StringLength(50)]
        public string StrRutaPublica { get; set; }

        [StringLength(50)]
        public string StrUsuario { get; set; }

        [StringLength(50)]
        public string StrClave { get; set; }

        public int IntTPProductos { get; set; }

        public int IntTPImgProductos { get; set; }

        public int IntTPDocumentos { get; set; }

        public int IntListaPreciosDef { get; set; }

        public int IntNivelesRep { get; set; }

        public short IntValAud { get; set; }

        public int IntRegistrosMax { get; set; }

        public int IntRegistrosBloque { get; set; }

        [Required]
        [StringLength(200)]
        public string StrUrlPlataformaServicios { get; set; }

        public Guid IdSeguridad { get; set; }

        [Required]
        [StringLength(50)]
        public string StrUsuarioHgi { get; set; }

        [StringLength(50)]
        public string StrUsuarioEnvios { get; set; }

        [StringLength(50)]
        public string StrClaveEnvios { get; set; }

        public string StrApiKey { get; set; }

        [StringLength(200)]
        public string StrUrlServiciosWeb { get; set; }

        public int? IntCiaSyncServicios { get; set; }
    }
}
