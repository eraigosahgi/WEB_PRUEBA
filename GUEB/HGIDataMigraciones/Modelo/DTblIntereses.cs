namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class DTblIntereses
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntTransaccion { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntDocumento { get; set; }

        public int? IntDocRef { get; set; }

        public DateTime? DatFecha { get; set; }

        public DateTime? DatVencimiento { get; set; }

        [StringLength(15)]
        public string StrTercero { get; set; }

        [StringLength(50)]
        public string StrVendedor { get; set; }

        public int? IntValorDocumento { get; set; }

        public int? IntValorInTeres { get; set; }

        public int IntEdadDoc { get; set; }
    }
}
