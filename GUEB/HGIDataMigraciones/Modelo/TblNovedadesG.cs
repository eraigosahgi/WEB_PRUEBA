namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblNovedadesG")]
    public partial class TblNovedadesG
    {
        public short IntEmpresa { get; set; }

        public short IntAno { get; set; }

        public short IntPeriodo { get; set; }

        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrEmpleado { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntContrato { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrConcepto { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntDocumento { get; set; }

        public DateTime DatFecha { get; set; }

        public DateTime DatFechaInicial { get; set; }

        public DateTime DatFechaFinal { get; set; }

        [StringLength(50)]
        public string StrSucursal { get; set; }

        [StringLength(50)]
        public string StrCCosto { get; set; }

        [StringLength(50)]
        public string StrSubCCosto { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntHorasW { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntHoras { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntAcu { get; set; }

        public short IntOrigen { get; set; }

        [StringLength(250)]
        public string StrObservaciones { get; set; }

        public short IntProceso { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblCalendarioNom TblCalendarioNom { get; set; }

        public virtual TblConceptosNom TblConceptosNom { get; set; }

        public virtual TblEmpleados TblEmpleados { get; set; }
    }
}
