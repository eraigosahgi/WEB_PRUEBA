namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblAplicativosActualizacion")]
    public partial class TblAplicativosActualizacion
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntIdAplicativo { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrVersion { get; set; }

        public DateTime? DatFecha { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblAplicativos TblAplicativos { get; set; }

        public virtual TblVersiones TblVersiones { get; set; }
    }
}
