namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblTareasTipos
    {
        [Key]
        [StringLength(50)]
        public string StrIdTipoTarea { get; set; }

        [Required]
        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public short IntEstado { get; set; }

        public short IntFormUsuarios { get; set; }

        public short IntFormTerceros { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
