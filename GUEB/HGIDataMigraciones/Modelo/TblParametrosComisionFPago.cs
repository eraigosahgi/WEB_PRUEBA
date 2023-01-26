namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblParametrosComisionFPago")]
    public partial class TblParametrosComisionFPago
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrVendedor { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrTipo { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntFormaPago { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntComision { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
