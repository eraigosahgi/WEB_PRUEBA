namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblProgramacionPagos
    {
        [Key]
        [Column(Order = 0, TypeName = "date")]
        public DateTime DatFecha { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string IntTransaccion { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntDocumento { get; set; }

        [Required]
        [StringLength(50)]
        public string IntDocRef { get; set; }

        [Required]
        [StringLength(50)]
        public string StrParametroDoc { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntSaldo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPago { get; set; }

        [StringLength(200)]
        public string StrDetalle { get; set; }

        public bool IntPagar { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
