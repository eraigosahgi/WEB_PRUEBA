namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblEventos
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblEventos()
        {
            TblDetalleEventos = new HashSet<TblDetalleEventos>();
        }

        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntIdEvento { get; set; }

        [Required]
        [StringLength(50)]
        public string IntTransaccion { get; set; }

        public int IntDocumento { get; set; }

        public DateTime? DatFecha { get; set; }

        [StringLength(50)]
        public string StrTercero { get; set; }

        [StringLength(50)]
        public string Oportunidad { get; set; }

        [StringLength(150)]
        public string StrSolicito { get; set; }

        [StringLength(50)]
        public string StrRecibio { get; set; }

        [StringLength(50)]
        public string StrAtendio { get; set; }

        [StringLength(50)]
        public string StrUsuarioAsignado { get; set; }

        [StringLength(50)]
        public string StrUsuarioCerro { get; set; }

        public DateTime? DatFechaSol { get; set; }

        [StringLength(50)]
        public string StrReferencia { get; set; }

        [StringLength(50)]
        public string StrTipoEventoI { get; set; }

        [StringLength(1000)]
        public string StrDescripcion { get; set; }

        [StringLength(50)]
        public string StrDiagnostico { get; set; }

        public DateTime? DatFechaDiagnostico { get; set; }

        public DateTime? DatFechaCerro { get; set; }

        public DateTime? DatFechaUltAct { get; set; }

        public DateTime? DatFechaProy { get; set; }

        public DateTime? DatFecha2 { get; set; }

        public DateTime? DatFecha3 { get; set; }

        public DateTime? DatFecha4 { get; set; }

        [StringLength(1000)]
        public string StrSolucion { get; set; }

        [StringLength(50)]
        public string StrCausa { get; set; }

        [StringLength(50)]
        public string StrArea { get; set; }

        [StringLength(50)]
        public string StrTiempo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor { get; set; }

        public short? IntActualizado { get; set; }

        public short? IntPrioridad { get; set; }

        [StringLength(50)]
        public string StrTipoEvento { get; set; }

        public short? IntNivel { get; set; }

        [StringLength(50)]
        public string IntEstado { get; set; }

        [StringLength(50)]
        public string StrVersion { get; set; }

        public short? IntReqAccion { get; set; }

        public int? IntAccion { get; set; }

        public short? IntSatisfaccion { get; set; }

        public short? IntEnvioEmail { get; set; }

        public int IntEventoOrigen { get; set; }

        public Guid IdSeguridad { get; set; }

        public DateTime? DatFechaInicio { get; set; }

        [StringLength(50)]
        public string StrParametro4 { get; set; }

        public int? IntPorAvance { get; set; }

        public virtual TblCausas TblCausas { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDetalleEventos> TblDetalleEventos { get; set; }

        public virtual TblEstado TblEstado { get; set; }

        public virtual TblNivelEvento TblNivelEvento { get; set; }

        public virtual TblPrioridadesEventos TblPrioridadesEventos { get; set; }

        public virtual TblReferencias TblReferencias { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }

        public virtual TblTiposEvento TblTiposEvento { get; set; }

        public virtual TblVersiones TblVersiones { get; set; }
    }
}
