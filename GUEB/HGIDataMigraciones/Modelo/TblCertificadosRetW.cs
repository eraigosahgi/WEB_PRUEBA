namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblCertificadosRetW")]
    public partial class TblCertificadosRetW
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrCuenta { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorRet { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
