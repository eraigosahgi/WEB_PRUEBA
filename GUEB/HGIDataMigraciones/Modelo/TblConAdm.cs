namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblConAdm")]
    public partial class TblConAdm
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
        public string StrCuenta { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(15)]
        public string StrTercero { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(50)]
        public string StrReferencia { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntSaldoC { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntSaldoA { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntDiferencia { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
