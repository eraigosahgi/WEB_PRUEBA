namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblConceptosNomDIAN")]
    public partial class TblConceptosNomDIAN
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrIdCodigoDian { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntOperacion { get; set; }

        [StringLength(150)]
        public string StrDescripcion { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
