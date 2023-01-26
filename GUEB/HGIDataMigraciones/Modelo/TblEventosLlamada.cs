namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblEventosLlamada")]
    public partial class TblEventosLlamada
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(32)]
        public string StrLlamada { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntEvento { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
