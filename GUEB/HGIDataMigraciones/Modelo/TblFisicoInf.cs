namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblFisicoInf")]
    public partial class TblFisicoInf
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IntBodega { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrLote { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string StrTalla { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(50)]
        public string StrColor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntExistencia { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntKardex { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntDiferencia { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCosto { get; set; }

        public short IntImprimir { get; set; }

        [StringLength(150)]
        public string StrObservaciones { get; set; }

        public Guid IdSeguridad { get; set; }

        [Key]
        [Column(Order = 6)]
        [StringLength(50)]
        public string StrUbicacion { get; set; }
    }
}
