namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblPendientesDoc")]
    public partial class TblPendientesDoc
    {
        [Key]
        public int Intid { get; set; }

        public short? IntEmpresa { get; set; }

        public short? IntTransaccion { get; set; }

        public int? IntDocumento { get; set; }

        [StringLength(255)]
        public string StrPendiente { get; set; }

        public bool BitEstado { get; set; }

        public DateTime? DateFechaCierre { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
