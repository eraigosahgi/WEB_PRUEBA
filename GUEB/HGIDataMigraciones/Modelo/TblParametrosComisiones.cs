namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblParametrosComisiones
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrVendedor { get; set; }

        [Key]
        [Column(Order = 1)]
        public int IntNro { get; set; }

        [StringLength(50)]
        public string StrTipo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorVenta { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntComVenta { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorRecaudo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntComRecaudo1 { get; set; }

        public short IntRango1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntComRecaudo2 { get; set; }

        public short IntRango2 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntComRecaudo3 { get; set; }

        public short IntRango3 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntComRecaudo4 { get; set; }

        public short IntRango4 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntComRecaudo5 { get; set; }

        public short IntRango5 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntComRecaudo6 { get; set; }

        public short IntRango6 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntComRecaudo7 { get; set; }

        public short IntRango7 { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblVendedores TblVendedores { get; set; }
    }
}
