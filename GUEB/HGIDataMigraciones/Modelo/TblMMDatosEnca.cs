namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblMMDatosEnca")]
    public partial class TblMMDatosEnca
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntAno { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrFormato { get; set; }

        public int IntEstado { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
