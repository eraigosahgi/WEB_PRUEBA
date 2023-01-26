namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblNovedadesP")]
    public partial class TblNovedadesP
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
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntNomina { get; set; }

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
