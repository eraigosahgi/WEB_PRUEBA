namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblEcommerceEntrega")]
    public partial class TblEcommerceEntrega
    {
        [Key]
        public Guid Guid { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTelefono { get; set; }

        public Guid IdEcommerceDoc { get; set; }

        public Guid IdComprador { get; set; }

        [Required]
        [StringLength(50)]
        public string IdTransportadora { get; set; }

        public DateTime DatEntregaEstimada { get; set; }

        public DateTime DatFechaEntrega { get; set; }

        [Required]
        [StringLength(100)]
        public string StrNumeroGuia { get; set; }

        [Required]
        [StringLength(100)]
        public string StrGuiaTransportadora { get; set; }

        public string StrItemsAsociados { get; set; }

        public short IntTipoDependencia { get; set; }

        [Required]
        [StringLength(80)]
        public string StrDireccionComprador { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorFlete { get; set; }

        [StringLength(300)]
        public string StrPdfRotulo { get; set; }

        [StringLength(300)]
        public string StrPdfGuia { get; set; }

        public Guid? StrUsuarioDespacho { get; set; }

        [StringLength(100)]
        public string StrEstadoEnvio { get; set; }
    }
}
