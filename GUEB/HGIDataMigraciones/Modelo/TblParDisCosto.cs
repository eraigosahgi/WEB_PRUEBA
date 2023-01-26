namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblParDisCosto")]
    public partial class TblParDisCosto
    {
        [Key]
        public int IntId { get; set; }

        public int? IntModo { get; set; }

        public int? IntEmpresa { get; set; }

        [StringLength(50)]
        public string StrCAjustar { get; set; }

        [StringLength(50)]
        public string StrCAjusteC { get; set; }

        [StringLength(50)]
        public string StrCCosto { get; set; }

        [StringLength(50)]
        public string StrCAjInfl { get; set; }

        public short? IntVisible { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
