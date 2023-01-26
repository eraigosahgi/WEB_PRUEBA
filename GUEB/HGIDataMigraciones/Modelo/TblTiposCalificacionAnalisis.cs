namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblTiposCalificacionAnalisis
    {
        [Key]
        public int IntIdTipoCalificacion { get; set; }

        public int IntTipoAnalisis { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorIgual { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorDesde { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorHasta { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCalificacion { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblTiposAnalisis TblTiposAnalisis { get; set; }
    }
}
