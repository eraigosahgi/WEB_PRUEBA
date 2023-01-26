namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblEstadoCivil")]
    public partial class TblEstadoCivil
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntIdEstadoCivil { get; set; }

        [StringLength(50)]
        public string Strnombre { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
