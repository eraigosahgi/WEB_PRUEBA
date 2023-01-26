namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DblTransaccionTipoTercero")]
    public partial class DblTransaccionTipoTercero
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrTransaccion { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrTipoTercero { get; set; }
    }
}
