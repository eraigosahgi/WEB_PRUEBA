namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblProvTecnologico")]
    public partial class TblProvTecnologico
    {
        [Key]
        [StringLength(50)]
        public string StrNit { get; set; }

        public string StrDescripcion { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
