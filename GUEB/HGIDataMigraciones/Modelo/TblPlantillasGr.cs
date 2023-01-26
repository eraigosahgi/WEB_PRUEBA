namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblPlantillasGr")]
    public partial class TblPlantillasGr
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Aplicacion { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string Grafico { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string Usuario { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string Plantilla { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string Campo { get; set; }

        public int? Area { get; set; }

        public int? Indice { get; set; }

        public int? Intervalo { get; set; }

        public int? Ancho { get; set; }

        public string ValorCampo { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
