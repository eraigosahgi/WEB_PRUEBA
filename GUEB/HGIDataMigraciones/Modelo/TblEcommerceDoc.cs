namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblEcommerceDoc")]
    public partial class TblEcommerceDoc
    {
        [Key]
        public Guid Guid { get; set; }

        public DateTime? DatFecha { get; set; }

        public string StrDataComprador { get; set; }

        public string StrDataCarroCompras { get; set; }

        public string StrDataPagoE { get; set; }

        public short IntEstadoPagoE { get; set; }

        [StringLength(1000)]
        public string StrObservaciones { get; set; }

        public short? IntEmpresa { get; set; }

        [StringLength(50)]
        public string IntTransaccion { get; set; }

        public int? IntDocumento { get; set; }

        public Guid? GuidComprador { get; set; }

        public Guid? GuidDocumento { get; set; }

        public DateTime? DatFechaDocumento { get; set; }

        public short IntEstadoPedido { get; set; }

        public short IntTipoEntrega { get; set; }

        public virtual TblEcommerceComprador TblEcommerceComprador { get; set; }
    }
}
