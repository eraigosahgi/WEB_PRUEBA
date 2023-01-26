namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblForPagos
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IntTipoRecibo { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntRecibo { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntRegistro { get; set; }

        public short IntForPago { get; set; }

        [Required]
        [StringLength(50)]
        public string StrBanco { get; set; }

        [Required]
        [StringLength(50)]
        public string StrDocumento { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntSaldo { get; set; }

        public short IntConciliado { get; set; }

        public int IntNaturaleza { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCaja { get; set; }

        [StringLength(10)]
        public string IntTurno { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblBancos TblBancos { get; set; }

        public virtual TblDocPagos TblDocPagos { get; set; }

        public virtual TblFormasdePago TblFormasdePago { get; set; }
    }
}
