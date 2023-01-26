namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblVotacionesDetalle")]
    public partial class TblVotacionesDetalle
    {
        [Key]
        [Column(Order = 0)]
        public DateTime DatFecha { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntIdVotacion { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrInmueble { get; set; }

        [StringLength(50)]
        public string StrRespuesta { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
