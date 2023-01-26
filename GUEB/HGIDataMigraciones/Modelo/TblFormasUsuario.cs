namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblFormasUsuario")]
    public partial class TblFormasUsuario
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrUsuario { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrForma { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrObjeto { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
