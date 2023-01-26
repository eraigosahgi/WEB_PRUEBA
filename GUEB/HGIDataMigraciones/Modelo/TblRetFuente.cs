namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblRetFuente")]
    public partial class TblRetFuente
    {
        [Key]
        [StringLength(50)]
        public string StrIdCodigo { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor2 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPorcentaje { get; set; }

        public short? IntUvtSuma { get; set; }

        public short? IntUvtResta { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
