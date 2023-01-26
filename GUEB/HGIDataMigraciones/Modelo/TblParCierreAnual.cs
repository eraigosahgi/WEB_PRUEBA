namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblParCierreAnual")]
    public partial class TblParCierreAnual
    {
        [Key]
        public int IntId { get; set; }

        public int? IntModo { get; set; }

        public int? IntEmpresa { get; set; }

        [StringLength(50)]
        public string StrCInicial { get; set; }

        [StringLength(50)]
        public string StrCFinal { get; set; }

        public short? IntTipo { get; set; }

        [StringLength(50)]
        public string StrCDestino { get; set; }

        public short? IntVisible { get; set; }

        public int? IntGrupo { get; set; }

        public Guid IdSeguridad { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValor { get; set; }
    }
}
