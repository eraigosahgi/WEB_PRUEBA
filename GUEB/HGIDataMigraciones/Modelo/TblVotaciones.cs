namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblVotaciones
    {
        [Key]
        [Column(Order = 0)]
        public DateTime DatFecha { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntIdVotacion { get; set; }

        [StringLength(150)]
        public string StrVotacion { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
