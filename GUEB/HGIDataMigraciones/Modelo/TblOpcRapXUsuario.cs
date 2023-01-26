namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblOpcRapXUsuario")]
    public partial class TblOpcRapXUsuario
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string Opcion { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string Usuario { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
