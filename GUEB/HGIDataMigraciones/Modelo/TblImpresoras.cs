namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblImpresoras
    {
        [Key]
        [StringLength(50)]
        public string StrIdImpresora { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [StringLength(50)]
        public string StrRuta { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
