namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblVentasPosDetalle")]
    public partial class TblVentasPosDetalle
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

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntDocumento { get; set; }

        public short? IntTipo { get; set; }

        public int? IntValor { get; set; }

        [StringLength(50)]
        public string StrAutorizo { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
