namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblCitas
    {
        [Key]
        public int IdCita { get; set; }

        [Required]
        [StringLength(50)]
        public string StrUsuario { get; set; }

        [StringLength(50)]
        public string StrTercero { get; set; }

        [Required]
        [StringLength(50)]
        public string StrVinculado { get; set; }

        [StringLength(50)]
        public string Oportunidad { get; set; }

        [StringLength(50)]
        public string StrActividad { get; set; }

        [StringLength(50)]
        public string StrParametro1 { get; set; }

        public int? IntEvento { get; set; }

        public DateTime? DatInicio { get; set; }

        public DateTime? DatFinal { get; set; }

        public short? IntEstado { get; set; }

        public int? IntClasificacion { get; set; }

        public bool? BitAgendar { get; set; }

        public bool? BitTodoDia { get; set; }

        public bool? BitRecordar { get; set; }

        public bool? BitVolverRecordar { get; set; }

        [StringLength(1000)]
        public string StrObservaciones { get; set; }

        [Required]
        [StringLength(50)]
        public string StrUsuarioCreo { get; set; }

        public DateTime DatFechaCreo { get; set; }

        [Required]
        [StringLength(50)]
        public string StrProducto { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }

        public virtual TblUsuarios TblUsuarios { get; set; }
    }
}
