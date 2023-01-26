namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblDireccionesComprador")]
    public partial class TblDireccionesComprador
    {
        [Key]
        public Guid IdSeguridad { get; set; }

        public Guid IdComprador { get; set; }

        [StringLength(80)]
        public string StrDireccion { get; set; }

        [StringLength(50)]
        public string StrCiudad { get; set; }

        [StringLength(200)]
        public string StrObservaciones { get; set; }
    }
}
