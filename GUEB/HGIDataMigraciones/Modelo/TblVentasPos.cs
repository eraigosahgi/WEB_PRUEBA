namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblVentasPos
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrUsuario { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short intCaja { get; set; }

        [Key]
        [Column(Order = 2)]
        public DateTime DatFecha { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntTurno { get; set; }

        [StringLength(255)]
        public string StrObservaciones { get; set; }

        public int? IntBase { get; set; }

        public int? IntIngresos { get; set; }

        public int? IntVentas { get; set; }

        public int? IntRetiros { get; set; }

        public int? IntSaldo { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
