namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblMMConceptosFormato")]
    public partial class TblMMConceptosFormato
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrConcepto { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrFormato { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblMMConceptos TblMMConceptos { get; set; }

        public virtual TblMMFormatos TblMMFormatos { get; set; }
    }
}
