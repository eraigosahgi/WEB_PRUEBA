namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DblTiposLiquidacionNom")]
    public partial class DblTiposLiquidacionNom
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntIdTipoLiquidacion { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }
    }
}
