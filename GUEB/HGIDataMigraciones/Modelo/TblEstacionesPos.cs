namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblEstacionesPos
    {
        [Key]
        [StringLength(50)]
        public string StrIdEstacion { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [StringLength(50)]
        public string StrSerial { get; set; }

        [StringLength(50)]
        public string StrUbicacion { get; set; }

        [Required]
        [StringLength(50)]
        public string StrEstablecimiento { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblEstablecimientos TblEstablecimientos { get; set; }
    }
}
