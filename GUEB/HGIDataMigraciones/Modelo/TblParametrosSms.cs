namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblParametrosSms
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntIdEmpresa { get; set; }

        [StringLength(50)]
        public string StrSerial { get; set; }

        [StringLength(50)]
        public string StrHostEnvio { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
