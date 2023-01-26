namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblInformesMant")]
    public partial class TblInformesMant
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntIdInforme { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [StringLength(255)]
        public string StrLineaPor { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
