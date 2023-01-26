namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblEmpleadoProfesion")]
    public partial class TblEmpleadoProfesion
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrEmpleado { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IntProfesion { get; set; }

        [StringLength(50)]
        public string StrInstitucion { get; set; }

        [StringLength(50)]
        public string StrCiudad { get; set; }

        [StringLength(50)]
        public string StrTarjProfesional { get; set; }

        [StringLength(50)]
        public string StrDuracion { get; set; }

        [StringLength(4)]
        public string StrAno { get; set; }

        [StringLength(1)]
        public string StrTermino { get; set; }

        [StringLength(1)]
        public string StrEstudia { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblEmpleados TblEmpleados { get; set; }

        public virtual TblProfesiones TblProfesiones { get; set; }
    }
}
