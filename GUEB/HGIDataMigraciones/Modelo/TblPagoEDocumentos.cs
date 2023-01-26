namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblPagoEDocumentos
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrIdPlataforma { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrIdHgi { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntDocumento { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string IntTransaccion { get; set; }

        [Required]
        [StringLength(50)]
        public string StrIdBanco { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorPago { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
