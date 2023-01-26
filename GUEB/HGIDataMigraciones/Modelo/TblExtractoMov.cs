namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblExtractoMov")]
    public partial class TblExtractoMov
    {
        [Key]
        public int IntId { get; set; }

        [StringLength(50)]
        public string StrBanco { get; set; }

        [StringLength(50)]
        public string IntTransaccion { get; set; }

        public int? IntDocumento { get; set; }

        public DateTime? DatFecha { get; set; }

        [StringLength(50)]
        public string StrDocumento { get; set; }

        public short? IntNaturaleza { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor { get; set; }

        public short? IntConciliado { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
