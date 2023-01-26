namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblCaracteristicas
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrLinea { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrIdCaracteristica { get; set; }

        public int IntItem { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public int IntCaracteristica { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblListaChequeo TblListaChequeo { get; set; }
    }
}
