namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblLiquidacion")]
    public partial class TblLiquidacion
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
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrEmpleado { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntContrato { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(50)]
        public string StrConcepto { get; set; }

        [Key]
        [Column(Order = 6)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntDocumento { get; set; }

        [Key]
        [Column(Order = 7)]
        public DateTime DatFecha { get; set; }

        [Key]
        [Column(Order = 8)]
        public DateTime DatFechaInicial { get; set; }

        [Key]
        [Column(Order = 9)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntNomina { get; set; }

        public DateTime DatFechaFinal { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntHorasW { get; set; }

        [Column(TypeName = "numeric")]
        public decimal intHoras { get; set; }

        [Column(TypeName = "numeric")]
        public decimal intValor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntSaldo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCuota { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntSaldoAnt { get; set; }

        [StringLength(50)]
        public string StrSucursal { get; set; }

        [StringLength(50)]
        public string StrCCosto { get; set; }

        [StringLength(50)]
        public string StrSubCCosto { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntBase { get; set; }

        [Column(TypeName = "numeric")]
        public decimal intAcu { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntTasa { get; set; }

        public short IntOrigen { get; set; }

        [StringLength(250)]
        public string StrObservaciones { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblCalendarioNom TblCalendarioNom { get; set; }

        public virtual TblConceptosNom TblConceptosNom { get; set; }

        public virtual TblEmpleados TblEmpleados { get; set; }
    }
}
