namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblCargoProfesion")]
    public partial class TblCargoProfesion
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrCargo { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IntProfesion { get; set; }

        public short? IntExperiencia { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblCargos TblCargos { get; set; }

        public virtual TblProfesiones TblProfesiones { get; set; }
    }
}
