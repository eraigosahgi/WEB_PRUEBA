namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblTransaccionesCaja")]
    public partial class TblTransaccionesCaja
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IntIdTransaccion { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrIdCaja { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblTransacciones TblTransacciones { get; set; }
    }
}
