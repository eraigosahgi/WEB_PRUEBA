namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TmpCarteraEnvio")]
    public partial class TmpCarteraEnvio
    {
        [Key]
        public int IntId { get; set; }

        public short? IntEmpresa { get; set; }

        [StringLength(50)]
        public string IntTransaccion { get; set; }

        public int? IntDocumento { get; set; }

        public short? IntCuota { get; set; }

        [StringLength(50)]
        public string IntDocRef { get; set; }

        public DateTime? DatFecha { get; set; }

        public DateTime? DatVencimiento { get; set; }

        [StringLength(1)]
        public string StrTDeudor { get; set; }

        [StringLength(15)]
        public string StrTercero { get; set; }

        [StringLength(150)]
        public string StrNombre { get; set; }

        [StringLength(80)]
        public string StrDireccion { get; set; }

        [StringLength(50)]
        public string StrTelefono { get; set; }

        [StringLength(50)]
        public string StrVendedor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorDocumento { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorTotalDocumento { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorSaldo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorMora { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorPago { get; set; }

        public int? IntEdadDoc { get; set; }

        [StringLength(50)]
        public string StrNovedad { get; set; }
    }
}
