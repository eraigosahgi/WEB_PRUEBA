namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblExportacion")]
    public partial class TblExportacion
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntCodigo { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
