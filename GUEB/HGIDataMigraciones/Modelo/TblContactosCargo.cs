namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblContactosCargo")]
    public partial class TblContactosCargo
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrContacto { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrCargo { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblCargos TblCargos { get; set; }

        public virtual TblContactos TblContactos { get; set; }
    }
}
