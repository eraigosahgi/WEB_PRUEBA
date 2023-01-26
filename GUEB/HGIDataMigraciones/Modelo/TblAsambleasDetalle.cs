namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblAsambleasDetalle")]
    public partial class TblAsambleasDetalle
    {
        [Key]
        [Column(Order = 0)]
        public DateTime DatFecha { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrLocal { get; set; }

        [Required]
        [StringLength(50)]
        public string StrAsistente { get; set; }

        [StringLength(50)]
        public string StrTipo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVotos { get; set; }

        [StringLength(50)]
        public string DatLLegada { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCoef { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblAsambleas TblAsambleas { get; set; }

        public virtual TblLocales TblLocales { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }
    }
}
