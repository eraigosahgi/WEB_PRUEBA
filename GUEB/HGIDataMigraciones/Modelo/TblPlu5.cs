namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblPlu5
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
        public short IntMes { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrArp { get; set; }

        [StringLength(50)]
        public string StrAutPI { get; set; }

        public int? IntValPI { get; set; }

        public int? IntVrAPoOS { get; set; }

        public int? StrNroPlanSF { get; set; }

        public int? IntValSF { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
