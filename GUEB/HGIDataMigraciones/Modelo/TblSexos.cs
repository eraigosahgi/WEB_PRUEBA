namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblSexos
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntIdSExo { get; set; }

        [StringLength(50)]
        public string StrSexo { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
