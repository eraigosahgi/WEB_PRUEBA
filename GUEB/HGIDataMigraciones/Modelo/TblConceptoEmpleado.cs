namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblConceptoEmpleado")]
    public partial class TblConceptoEmpleado
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrConcepto { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrEmpleado { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblConceptosNom TblConceptosNom { get; set; }

        public virtual TblEmpleados TblEmpleados { get; set; }
    }
}
