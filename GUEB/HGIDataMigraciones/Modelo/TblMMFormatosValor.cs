namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblMMFormatosValor")]
    public partial class TblMMFormatosValor
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrFormato { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntValor { get; set; }

        [StringLength(50)]
        public string StrCodigo { get; set; }

        [StringLength(200)]
        public string StrDescripcion { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
