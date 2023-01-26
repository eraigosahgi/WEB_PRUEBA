namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblInstituciones
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntIdInstitucion { get; set; }

        [StringLength(50)]
        public string StrNombre { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
