namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblContactosReferencia")]
    public partial class TblContactosReferencia
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrContacto { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrReferencia { get; set; }

        public DateTime? DatFecha1 { get; set; }

        public DateTime? DatFecha2 { get; set; }

        public int? IntChequeo1 { get; set; }

        public int? IntChequeo2 { get; set; }

        public int? IntValor1 { get; set; }

        public int? IntValor2 { get; set; }

        [StringLength(200)]
        public string StrObservaciones { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblContactos TblContactos { get; set; }
    }
}
