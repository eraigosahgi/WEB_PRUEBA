namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblHojas
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int StrPagina { get; set; }

        [StringLength(50)]
        public string StrTexto { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
