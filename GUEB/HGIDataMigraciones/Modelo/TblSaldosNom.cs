namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblSaldosNom")]
    public partial class TblSaldosNom
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrEmpleado { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrConcepto { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntAno { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntPeriodo { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntDocumento { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntSaldoAnterior { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntIngresos { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntSalidas { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntSaldoActual { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCuota { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntInteres { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblCalendarioNom TblCalendarioNom { get; set; }

        public virtual TblConceptosNom TblConceptosNom { get; set; }

        public virtual TblPrestamos TblPrestamos { get; set; }
    }
}
