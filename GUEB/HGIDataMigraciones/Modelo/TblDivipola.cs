namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblDivipola")]
    public partial class TblDivipola
    {
        [Key]
        [StringLength(50)]
        public string StrIdCodigo { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [StringLength(50)]
        public string StrDepartamento { get; set; }

        [StringLength(50)]
        public string StrCiudad { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblDepartamento TblDepartamento { get; set; }
    }
}
