namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TmpMovCaja")]
    public partial class TmpMovCaja
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdDetReg { get; set; }

        public int? IntIdRegCaja { get; set; }

        [StringLength(50)]
        public string IntDocumento { get; set; }

        public int? IntTipo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? Intsaldo { get; set; }

        public string StrObs { get; set; }

        public int IntTurno { get; set; }
    }
}
