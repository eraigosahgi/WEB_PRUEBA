namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblPreciosXBodegas
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string IntBodega { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IntTipoTercero { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntListaPrecios { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorUnitario { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
