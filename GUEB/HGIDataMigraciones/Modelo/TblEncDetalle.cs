namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblEncDetalle")]
    public partial class TblEncDetalle
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntEncuesta { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntNroEncuesta { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntTipoPregunta { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntPregunta { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCalificacion { get; set; }

        [StringLength(255)]
        public string StrObservacion { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblEncCabeza TblEncCabeza { get; set; }
    }
}
