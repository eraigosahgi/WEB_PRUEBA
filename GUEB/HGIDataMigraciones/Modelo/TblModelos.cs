namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblModelos
    {
        [Key]
        [StringLength(50)]
        public string StrModelo { get; set; }

        [StringLength(255)]
        public string StrNombre { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
