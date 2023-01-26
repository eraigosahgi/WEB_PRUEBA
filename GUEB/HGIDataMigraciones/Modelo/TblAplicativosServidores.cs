namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblAplicativosServidores
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrCodigoLicencia { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(255)]
        public string StrIdCompania { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [Key]
        [Column(Order = 3)]
        public DateTime DatFecha { get; set; }

        [Required]
        [StringLength(255)]
        public string StrServidor { get; set; }

        [Required]
        [StringLength(255)]
        public string StrBaseDatos { get; set; }

        public byte IntEstado { get; set; }

        [StringLength(500)]
        public string StrDescripcion { get; set; }

        [StringLength(50)]
        public string StrClaveBd { get; set; }

        [StringLength(50)]
        public string StrUsuarioBd { get; set; }

        public Guid IdSeguridad { get; set; }

        public short IntEmpresaEcommerce { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }
    }
}
