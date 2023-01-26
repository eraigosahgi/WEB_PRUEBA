namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblRecaudos
    {
        [Key]
        public int IntId { get; set; }

        public short? IntEmpresa { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatFecha { get; set; }

        [StringLength(50)]
        public string StrBanco { get; set; }

        [StringLength(50)]
        public string IntTransaccion { get; set; }

        [StringLength(50)]
        public string StrReferencia { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValor { get; set; }

        [StringLength(50)]
        public string StrProcedencia { get; set; }

        [StringLength(50)]
        public string StrMedios { get; set; }

        public int IntNroOperacion { get; set; }

        public int IntAutorizacion { get; set; }

        public int IntCodigoEntidad { get; set; }

        public int IntCodigoSucursal { get; set; }

        public int IntSecuencia { get; set; }

        [StringLength(50)]
        public string StrCausalDev { get; set; }

        [StringLength(100)]
        public string StrReferencia1 { get; set; }

        [StringLength(200)]
        public string StrDetalle { get; set; }

        [Required]
        [StringLength(50)]
        public string StrParametroDoc { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblBancos TblBancos { get; set; }

        public virtual TblDocParametro1 TblDocParametro1 { get; set; }

        public virtual TblTransacciones TblTransacciones { get; set; }
    }
}
