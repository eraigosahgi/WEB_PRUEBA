namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblHistoricoClics
    {
        [Key]
        public int IntIdConsulta { get; set; }

        public short IntEmpresa { get; set; }

        public DateTime DatFechaConsulta { get; set; }

        [Required]
        [StringLength(50)]
        public string StrUsuario { get; set; }

        public short IntUsuarioTipo { get; set; }

        [StringLength(50)]
        public string StrTercero { get; set; }

        [Required]
        [StringLength(50)]
        public string StrFiltroBusqueda { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntStockActual { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVentas { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCompras { get; set; }

        public DateTime? DatFechaInforme { get; set; }

        [StringLength(50)]
        public string StrUsuarioInforme { get; set; }

        [Required]
        [StringLength(50)]
        public string StrIdentificadorClic { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblUsuarios TblUsuarios { get; set; }
    }
}
