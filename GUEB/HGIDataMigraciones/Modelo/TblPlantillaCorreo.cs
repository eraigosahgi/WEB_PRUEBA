namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblPlantillaCorreo")]
    public partial class TblPlantillaCorreo
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntTipoPlantilla { get; set; }

        [StringLength(50)]
        public string StrTitulo { get; set; }

        [StringLength(500)]
        public string StrMensaje { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
