namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblPuntos
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntAno { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntPeriodo { get; set; }

        [Key]
        [Column(Order = 3, TypeName = "date")]
        public DateTime DatFecha { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string StrTercero { get; set; }

        public int IntsaldoInicial { get; set; }

        public int? IntPuntosPeriodo { get; set; }

        public int? IntPuntosRedimidos { get; set; }

        public int? IntPuntosvencidos { get; set; }

        public int? IntSaldoFinal { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
