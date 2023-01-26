namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblDocumentosCuotas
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
        public short IntCuota { get; set; }

        public DateTime? DatVencimiento { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPorcentaje { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntInteres { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCapital { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblDocumentos TblDocumentos { get; set; }
    }
}
