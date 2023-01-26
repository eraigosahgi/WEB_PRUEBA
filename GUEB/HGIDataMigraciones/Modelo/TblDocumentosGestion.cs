namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblDocumentosGestion")]
    public partial class TblDocumentosGestion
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
        public DateTime DatFecha { get; set; }

        [StringLength(50)]
        public string StrUsuario { get; set; }

        public string StrDetalle { get; set; }

        public int? IntCodigoCita { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
