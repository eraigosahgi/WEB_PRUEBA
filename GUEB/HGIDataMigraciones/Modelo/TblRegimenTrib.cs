namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblRegimenTrib")]
    public partial class TblRegimenTrib
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntIdRegimen { get; set; }

        [StringLength(100)]
        public string StrDescripcion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? PorRetIva { get; set; }

        [StringLength(5)]
        public string StrCodigoDian { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
