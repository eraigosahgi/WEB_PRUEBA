namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblOportunidades
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblOportunidades()
        {
            TblDocumentos = new HashSet<TblDocumentos>();
            TblOportunidadesEntradas = new HashSet<TblOportunidadesEntradas>();
        }

        [Key]
        [StringLength(50)]
        public string IdOportunidad { get; set; }

        public int? Empresa { get; set; }

        [StringLength(50)]
        public string Nombre { get; set; }

        [StringLength(100)]
        public string Direccion { get; set; }

        [StringLength(50)]
        public string Telefono { get; set; }

        [StringLength(50)]
        public string StrCelular { get; set; }

        [StringLength(50)]
        public string Email { get; set; }

        [StringLength(50)]
        public string Contacto { get; set; }

        [StringLength(50)]
        public string Cargo { get; set; }

        [StringLength(50)]
        public string Emailcontacto { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [StringLength(50)]
        public string Usuario { get; set; }

        [StringLength(50)]
        public string Interes { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? Fecha { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? CierreEst { get; set; }

        [StringLength(50)]
        public string PrActual { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? Satisfaccion { get; set; }

        [StringLength(50)]
        public string Fuente { get; set; }

        [StringLength(50)]
        public string Vendedor { get; set; }

        [StringLength(50)]
        public string Parametro1 { get; set; }

        [StringLength(50)]
        public string Parametro2 { get; set; }

        [StringLength(50)]
        public string PrCompetidor { get; set; }

        public int? Presupuesto { get; set; }

        [StringLength(50)]
        public string Estado { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? FechaCierre { get; set; }

        [StringLength(50)]
        public string Resultado { get; set; }

        [StringLength(50)]
        public string Causa { get; set; }

        [StringLength(2000)]
        public string Observaciones { get; set; }

        [StringLength(50)]
        public string Contacto2 { get; set; }

        [StringLength(50)]
        public string TelContacto2 { get; set; }

        [StringLength(50)]
        public string StrCrmParametro1 { get; set; }

        [StringLength(50)]
        public string StrCrmParametro2 { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblCausas TblCausas { get; set; }

        public virtual TblCrmParametro1 TblCrmParametro1 { get; set; }

        public virtual TblCrmParametro2 TblCrmParametro2 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDocumentos> TblDocumentos { get; set; }

        public virtual TblEstado TblEstado { get; set; }

        public virtual TblResultados TblResultados { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblOportunidadesEntradas> TblOportunidadesEntradas { get; set; }
    }
}
