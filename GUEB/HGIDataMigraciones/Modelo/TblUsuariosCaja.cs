namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblUsuariosCaja")]
    public partial class TblUsuariosCaja
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrIdCaja { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string strIdUsuario { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblUsuarios TblUsuarios { get; set; }
    }
}
