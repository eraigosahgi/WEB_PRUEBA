namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblParAperturaNIIF")]
    public partial class TblParAperturaNIIF
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrCuentaPCGA { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCuentaNIIF { get; set; }

        [StringLength(50)]
        public string StrDetalle { get; set; }

        public bool BolAplica { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
