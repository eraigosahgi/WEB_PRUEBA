namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblDetalleMovCaja1
    {
        [Key]
        public int IdDetReg1 { get; set; }

        public int? IdDetReg { get; set; }

        public int? IntFormaPago { get; set; }

        [StringLength(50)]
        public string IntDenominacion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCant { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorUni { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor { get; set; }

        public int IntTurno { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblDetalleMovCaja TblDetalleMovCaja { get; set; }
    }
}
