namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblUsuariosXPerfil")]
    public partial class TblUsuariosXPerfil
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string Perfil { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string Usuario { get; set; }

        public short? Activado { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblUsuarios TblUsuarios { get; set; }
    }
}
