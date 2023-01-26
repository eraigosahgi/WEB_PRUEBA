namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblPresupuestoCon")]
    public partial class TblPresupuestoCon
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntAno { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntPeriodo { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrCuenta { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string StrSucursal { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(50)]
        public string StrCCosto { get; set; }

        [Key]
        [Column(Order = 6)]
        [StringLength(50)]
        public string StrSubCCosto { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
