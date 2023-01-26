namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblExtracto")]
    public partial class TblExtracto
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
        public string StrBanco { get; set; }

        [Key]
        [Column(Order = 4)]
        public int IntId { get; set; }

        [StringLength(50)]
        public string StrDocumento { get; set; }

        [StringLength(50)]
        public string StrConcepto { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValor { get; set; }

        public short IntConciliado { get; set; }

        public DateTime? DatFecha { get; set; }

        [StringLength(100)]
        public string StrDetalle { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
