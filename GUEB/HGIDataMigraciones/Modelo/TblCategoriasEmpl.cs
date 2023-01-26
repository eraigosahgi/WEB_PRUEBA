namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblCategoriasEmpl")]
    public partial class TblCategoriasEmpl
    {
        [Key]
        [StringLength(50)]
        public string StrIdCategoria { get; set; }

        [StringLength(50)]
        public string StrNombre { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntSalario { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
