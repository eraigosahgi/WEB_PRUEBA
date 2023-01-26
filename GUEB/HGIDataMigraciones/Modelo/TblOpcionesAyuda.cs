namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblOpcionesAyuda")]
    public partial class TblOpcionesAyuda
    {
        [Key]
        [StringLength(50)]
        public string IdOpcion { get; set; }

        [Required]
        [StringLength(255)]
        public string Descripcion { get; set; }

        public string StrAyuda { get; set; }

        public bool IntNuevo { get; set; }
    }
}
