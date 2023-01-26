namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblOpcionesAyudaGuiada")]
    public partial class TblOpcionesAyudaGuiada
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Aplicacion { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IdOpcion { get; set; }

        [Required]
        [StringLength(255)]
        public string Descripcion { get; set; }

        public int Edicion { get; set; }

        [StringLength(50)]
        public string StrElement { get; set; }

        [StringLength(255)]
        public string StrPath { get; set; }

        [StringLength(255)]
        public string StrPlacement { get; set; }

        public string StrContent { get; set; }
    }
}
