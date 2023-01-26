namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblCertificadosRet")]
    public partial class TblCertificadosRet
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntAno { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntPeriodo { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string StrCuenta { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorRet { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorCer { get; set; }

        public string StrObservaciones { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
