namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblTareasTiposParametros
    {
        [Key]
        public int IntIdParametro { get; set; }

        [Required]
        [StringLength(50)]
        public string StrIdTipoTarea { get; set; }

        [Required]
        [StringLength(50)]
        public string StrParametro { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTipoDato { get; set; }

        [Required]
        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
