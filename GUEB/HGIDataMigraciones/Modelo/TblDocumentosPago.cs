namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblDocumentosPago")]
    public partial class TblDocumentosPago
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
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntForPago { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string StrDocref { get; set; }

        public int IdRegistro { get; set; }

        [Required]
        [StringLength(50)]
        public string StrBanco { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTransref { get; set; }

        public int? IntDenominacion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCant { get; set; }

        public int IntPuntos { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorUni { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValor { get; set; }

        public Guid IdSeguridad { get; set; }

        [StringLength(1000)]
        public string StrObservaciones { get; set; }

        public virtual TblDocumentos TblDocumentos { get; set; }
    }
}
