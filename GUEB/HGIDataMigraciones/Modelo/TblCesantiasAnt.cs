namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblCesantiasAnt")]
    public partial class TblCesantiasAnt
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntAno { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrEmpleado { get; set; }

        public int IntContrato { get; set; }

        [Key]
        [Column(Order = 3)]
        public DateTime DatFecha { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntDias { get; set; }

        [Column(TypeName = "numeric")]
        public decimal intValor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntIntereses { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
