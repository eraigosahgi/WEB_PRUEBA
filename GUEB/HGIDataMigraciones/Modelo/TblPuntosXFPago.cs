namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblPuntosXFPago")]
    public partial class TblPuntosXFPago
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntFormaPago { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntTipo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorTotal { get; set; }

        public int IntPuntos { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
