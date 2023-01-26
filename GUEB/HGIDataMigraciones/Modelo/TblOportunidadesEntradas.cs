namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblOportunidadesEntradas
    {
        [Key]
        public int IdEntrada { get; set; }

        public int BolSexo { get; set; }

        [Required]
        [StringLength(50)]
        public string StrEdad { get; set; }

        [Required]
        [StringLength(50)]
        public string StrReferenciaLinea { get; set; }

        [Required]
        [StringLength(50)]
        public string StrReferenciaMarca { get; set; }

        [Required]
        [StringLength(50)]
        public string StrPresupuesto { get; set; }

        public int? IntArticuloPara { get; set; }

        [Required]
        [StringLength(50)]
        public string StrVendedor { get; set; }

        [StringLength(50)]
        public string StrFuente { get; set; }

        [Required]
        [StringLength(50)]
        public string StrOportunidad { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTercero { get; set; }

        public DateTime? DatFecha { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblFuentes TblFuentes { get; set; }

        public virtual TblOportunidades TblOportunidades { get; set; }

        public virtual TblOportunidadesEdades TblOportunidadesEdades { get; set; }

        public virtual TblOportunidadesPresupuesto TblOportunidadesPresupuesto { get; set; }

        public virtual TblReferenciaLinea TblReferenciaLinea { get; set; }

        public virtual TblReferenciaMarca TblReferenciaMarca { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }

        public virtual TblVendedores TblVendedores { get; set; }
    }
}
