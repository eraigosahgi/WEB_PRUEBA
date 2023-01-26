namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblReferenciaTipoEvento")]
    public partial class TblReferenciaTipoEvento
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrReferencia { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(15)]
        public string StrTipoEvento { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntControl { get; set; }

        [StringLength(50)]
        public string StrObservaciones { get; set; }

        public int? IntUltimoControl { get; set; }

        public int? IntUltimoEvento { get; set; }

        public DateTime? DatUltimoControl { get; set; }

        public DateTime? DatUltimoEvento { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
