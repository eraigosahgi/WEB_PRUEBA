namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblOperaciones
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntIdOperacion { get; set; }

        [StringLength(50)]
        public string StrOperacion { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
