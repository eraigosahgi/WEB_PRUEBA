namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblFisicoTmp")]
    public partial class TblFisicoTmp
    {
        [Key]
        public int IntId { get; set; }

        public short IntEmpresa { get; set; }

        public short IntAno { get; set; }

        public short IntPeriodo { get; set; }

        [Required]
        [StringLength(50)]
        public string IntBodega { get; set; }

        [Required]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Required]
        [StringLength(50)]
        public string StrLote { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTalla { get; set; }

        [Required]
        [StringLength(50)]
        public string StrColor { get; set; }

        [Column(TypeName = "date")]
        public DateTime DatFecha { get; set; }

        [Required]
        [StringLength(50)]
        public string StrUsuarioGra { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntFisico { get; set; }

        public virtual TblLotes TblLotes { get; set; }
    }
}
