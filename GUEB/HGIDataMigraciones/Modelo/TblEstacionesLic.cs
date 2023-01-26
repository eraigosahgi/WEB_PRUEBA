namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblEstacionesLic")]
    public partial class TblEstacionesLic
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntIdEstacion { get; set; }

        public int? IntIdAplicativo { get; set; }

        [StringLength(50)]
        public string StrNombre { get; set; }

        [StringLength(50)]
        public string StrPIN { get; set; }

        public DateTime? DatFecha { get; set; }

        public int? IntEstado { get; set; }

        public int? IntAccesos { get; set; }

        public string StrLog { get; set; }

        [StringLength(50)]
        public string IntVersionBd { get; set; }

        public DateTime? DatFechaAct { get; set; }

        public string StrObservacionVerificacion { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblAplicativos TblAplicativos { get; set; }
    }
}
