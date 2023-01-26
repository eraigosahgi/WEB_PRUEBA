namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TmpExtracto")]
    public partial class TmpExtracto
    {
        [Key]
        public int IntId { get; set; }

        [StringLength(50)]
        public string IntTipoRecibo { get; set; }

        public int? IntRecibo { get; set; }

        [StringLength(50)]
        public string StrBanco { get; set; }

        [StringLength(50)]
        public string StrDocumentoM { get; set; }

        [StringLength(50)]
        public string StrDocumentoE { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntExtracto { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntDiferencia { get; set; }

        [StringLength(50)]
        public string StrDetalle { get; set; }

        public DateTime? DatFecha { get; set; }
    }
}
