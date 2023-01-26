namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblAcciones
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntIdAccion { get; set; }

        [StringLength(1)]
        public string IntTipoAccion { get; set; }

        public string StrDescripcion { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
