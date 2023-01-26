namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblRetMinFuente")]
    public partial class TblRetMinFuente
    {
        [Key]
        [StringLength(50)]
        public string StrIdCodigo { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntBase { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntRetencion { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
