namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblUsuariosMesas
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrMesa { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrEstablecimiento { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrUsuario { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblUsuarios TblUsuarios { get; set; }
    }
}
