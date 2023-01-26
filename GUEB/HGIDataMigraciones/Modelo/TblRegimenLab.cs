namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblRegimenLab")]
    public partial class TblRegimenLab
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblRegimenLab()
        {
            TblEmpleados = new HashSet<TblEmpleados>();
        }

        [Key]
        [StringLength(50)]
        public string IntIdRegimen { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public short IntCesantias { get; set; }

        public short IntDiasCesantias { get; set; }

        public short IntPrimaServicios { get; set; }

        public short IntDiasPrimaServicios { get; set; }

        public short IntVacaciones { get; set; }

        public short IntDiasVacaciones { get; set; }

        public bool BitSabadosFestivos { get; set; }

        public short IntPrimaVacaciones { get; set; }

        public short IntDiasPrimaVacaciones { get; set; }

        public short IntLiquidaSalario { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEmpleados> TblEmpleados { get; set; }
    }
}
