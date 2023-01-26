namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblDeterioroCartera")]
    public partial class TblDeterioroCartera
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
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntPeriodo { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string IntTransaccion { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntDocumento { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntCuota { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTercero { get; set; }

        public int IntEdad { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntSaldo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorcentaje { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntDeteriorado { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntDeterioroCal { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntDeterioro { get; set; }

        [StringLength(200)]
        public string StrDetalle { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
