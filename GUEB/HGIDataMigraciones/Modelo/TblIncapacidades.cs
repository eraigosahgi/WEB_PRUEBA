namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblIncapacidades
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrEmpleado { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrDocumento { get; set; }

        public short IntTipo { get; set; }

        [Required]
        [StringLength(50)]
        public string StrFondo { get; set; }

        [StringLength(50)]
        public string StrDiagnostico { get; set; }

        public short IntProrroga { get; set; }

        public DateTime DatFechaInicial { get; set; }

        public DateTime DatFechaFinal { get; set; }

        public int IntDias { get; set; }

        public int IntDiasCobro { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntBase { get; set; }

        public DateTime? DatFechaPago { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPago { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntSaldo { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
