namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblCampos
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrCampo { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrTabla { get; set; }

        [StringLength(50)]
        public string StrTexto { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
