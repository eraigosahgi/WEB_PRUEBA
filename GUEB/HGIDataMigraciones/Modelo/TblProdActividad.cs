namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblProdActividad")]
    public partial class TblProdActividad
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntDias { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrActividad { get; set; }

        [StringLength(1000)]
        public string StrObservaciones { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
