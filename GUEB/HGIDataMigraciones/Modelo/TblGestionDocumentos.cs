namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblGestionDocumentos
    {
        [Key]
        public int IntId { get; set; }

        public short? IntEmpresa { get; set; }

        [Required]
        [StringLength(50)]
        public string StrDocumento { get; set; }

        public DateTime? DatFecha { get; set; }

        [StringLength(50)]
        public string StrClaseDoc { get; set; }

        [StringLength(50)]
        public string StrTipoDoc { get; set; }

        [StringLength(50)]
        public string StrTercero { get; set; }

        [StringLength(50)]
        public string StrProducto { get; set; }

        [StringLength(50)]
        public string StrEmpleado { get; set; }

        [Required]
        [StringLength(200)]
        public string StrArchivo { get; set; }

        public Guid IdSeguridad { get; set; }

        public int IntEvento { get; set; }

        [StringLength(50)]
        public string IntTransaccion { get; set; }

        public int? IntDocumento { get; set; }

        public virtual TblEmpleados TblEmpleados { get; set; }
    }
}
