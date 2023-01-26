namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblDetalleEventos
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntEvento { get; set; }

        [Key]
        [Column(Order = 2)]
        public int IntId { get; set; }

        [Required]
        [StringLength(50)]
        public string IntTransaccion { get; set; }

        public int IntDocumento { get; set; }

        [StringLength(50)]
        public string StrActividad { get; set; }

        public int? IdCita { get; set; }

        public DateTime DatFecha { get; set; }

        public DateTime? DatFechaF { get; set; }

        [StringLength(50)]
        public string StrAtendio { get; set; }

        [StringLength(1000)]
        public string StrDetalle { get; set; }

        [StringLength(50)]
        public string IntEstadoEvento { get; set; }

        public short? IntNivel { get; set; }

        [StringLength(50)]
        public string StrTipoEvento { get; set; }

        public Guid IdSeguridad { get; set; }

        [StringLength(50)]
        public string StrUsuarioEmail { get; set; }

        public virtual TblEventos TblEventos { get; set; }
    }
}
