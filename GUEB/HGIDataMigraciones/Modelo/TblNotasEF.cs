namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblNotasEF")]
    public partial class TblNotasEF
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntInforme { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntAno { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrNota { get; set; }

        [StringLength(50)]
        public string StrTitulo { get; set; }

        public string StrDescripcion { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
