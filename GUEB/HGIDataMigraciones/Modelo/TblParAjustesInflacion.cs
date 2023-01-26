namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblParAjustesInflacion")]
    public partial class TblParAjustesInflacion
    {
        [Key]
        public int IntId { get; set; }

        public int? IntEmpresa { get; set; }

        [StringLength(50)]
        public string StrCAjustar { get; set; }

        [StringLength(50)]
        public string StrCDebito { get; set; }

        [StringLength(50)]
        public string StrCCredito { get; set; }

        public short? IntVisible { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
