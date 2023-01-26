namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblFEListaItems
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntCodLista { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrCodigo { get; set; }

        [Required]
        [StringLength(250)]
        public string StrNombre { get; set; }

        [Required]
        [StringLength(250)]
        public string StrNombreLista { get; set; }

        public bool IntEstado { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
