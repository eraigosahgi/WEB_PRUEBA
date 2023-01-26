namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblConsignacion")]
    public partial class TblConsignacion
    {
        [Key]
        public int IntId { get; set; }

        [StringLength(50)]
        public string StrUsuario { get; set; }

        [StringLength(50)]
        public string StrTercero { get; set; }

        [StringLength(150)]
        public string StrNombre { get; set; }

        [StringLength(50)]
        public string StrEntidad { get; set; }

        public short? IntTipoCuenta { get; set; }

        [StringLength(50)]
        public string StrCuenta { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor { get; set; }

        [StringLength(900)]
        public string StrDocumento { get; set; }

        [StringLength(200)]
        public string StrObservaciones { get; set; }

        [StringLength(50)]
        public string StrTransaccion { get; set; }

        public int? IntDocumento { get; set; }

        public Guid IdSeguridad { get; set; }

        public short IntEmpresa { get; set; }

        public short IntOrigen { get; set; }

        [StringLength(300)]
        public string StrArchivo { get; set; }
    }
}
