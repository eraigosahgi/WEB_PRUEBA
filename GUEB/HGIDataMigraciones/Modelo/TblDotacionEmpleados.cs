namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblDotacionEmpleados
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrEmpleado { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrDotacion { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTalla { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
