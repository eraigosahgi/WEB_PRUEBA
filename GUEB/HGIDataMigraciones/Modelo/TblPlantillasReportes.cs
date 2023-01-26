namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblPlantillasReportes
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(3)]
        public string StrIdReporte { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrUsuario { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Aplicacion { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrPlantilla { get; set; }

        public string StrPlantillaFiltros { get; set; }

        public string StrPlantillaCampos { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
