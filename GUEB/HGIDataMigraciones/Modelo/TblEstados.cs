namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblEstados
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntIdEstado { get; set; }

        [Required]
        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
