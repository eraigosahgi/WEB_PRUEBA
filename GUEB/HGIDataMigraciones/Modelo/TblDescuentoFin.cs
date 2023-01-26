namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblDescuentoFin")]
    public partial class TblDescuentoFin
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IntTransaccion { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntDocumento { get; set; }

        [Key]
        [Column(Order = 3)]
        public DateTime DatFeclDescuentoFin { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string StrConceptoPago { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorDescuentoFin { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValDescuentoFin { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntBase { get; set; }

        public Guid IdSeguridad { get; set; }

        public short IntDias { get; set; }

        public virtual TblDocumentos TblDocumentos { get; set; }
    }
}
