namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblTerceros
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblTerceros()
        {
            TblActividadEcoTercero = new HashSet<TblActividadEcoTercero>();
            TblAplicativosServidores = new HashSet<TblAplicativosServidores>();
            TblAsambleasDetalle = new HashSet<TblAsambleasDetalle>();
            TblCitas = new HashSet<TblCitas>();
            TblConActivos = new HashSet<TblConActivos>();
            TblConDetalleDocumentos = new HashSet<TblConDetalleDocumentos>();
            TblContactos = new HashSet<TblContactos>();
            TblCorreosEnviados = new HashSet<TblCorreosEnviados>();
            TblCorreosEnvio = new HashSet<TblCorreosEnvio>();
            TblDetalleDocumentosGastos = new HashSet<TblDetalleDocumentosGastos>();
            TblDetallePagos = new HashSet<TblDetallePagos>();
            TblDocPagos = new HashSet<TblDocPagos>();
            TblDocParametro1 = new HashSet<TblDocParametro1>();
            TblDocumentos = new HashSet<TblDocumentos>();
            TblEncCabeza = new HashSet<TblEncCabeza>();
            TblEventos = new HashSet<TblEventos>();
            TblFacturaSerie = new HashSet<TblFacturaSerie>();
            TblLocalesPropietarios = new HashSet<TblLocalesPropietarios>();
            TblNovedadesDocumentos = new HashSet<TblNovedadesDocumentos>();
            TblOportunidadesEntradas = new HashSet<TblOportunidadesEntradas>();
            TblParDiferidos = new HashSet<TblParDiferidos>();
            TblProductosTercero = new HashSet<TblProductosTercero>();
            TblReferenciasTercero = new HashSet<TblReferenciasTercero>();
            TblResponsabilidadesTerceros = new HashSet<TblResponsabilidadesTerceros>();
            TblVinculados = new HashSet<TblVinculados>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdTercero { get; set; }

        [Required]
        [StringLength(150)]
        public string StrNombre { get; set; }

        [Required]
        [StringLength(2)]
        public string StrTipoId { get; set; }

        [StringLength(50)]
        public string IntIdentificacion { get; set; }

        public short? IntDv { get; set; }

        public short? IntDvC { get; set; }

        [StringLength(150)]
        public string StrApellido1 { get; set; }

        [StringLength(50)]
        public string StrApellido2 { get; set; }

        [StringLength(50)]
        public string StrNombre1 { get; set; }

        [StringLength(50)]
        public string StrNombre2 { get; set; }

        [StringLength(150)]
        public string StrNombreComercial { get; set; }

        [StringLength(80)]
        public string StrDireccion { get; set; }

        [StringLength(80)]
        public string StrDireccion2 { get; set; }

        [StringLength(80)]
        public string StrCodPostal { get; set; }

        [StringLength(50)]
        public string StrTelefono { get; set; }

        [StringLength(50)]
        public string StrCelular { get; set; }

        [StringLength(50)]
        public string StrFax { get; set; }

        [StringLength(50)]
        public string IntTipoTercero { get; set; }

        public short? IntPlazo { get; set; }

        public short? IntDiasGracia { get; set; }

        [StringLength(50)]
        public string StrVendedor { get; set; }

        [StringLength(50)]
        public string StrCiudad { get; set; }

        [StringLength(50)]
        public string StrSector { get; set; }

        [Required]
        [StringLength(50)]
        public string StrSucursal { get; set; }

        [StringLength(50)]
        public string StrBarrio { get; set; }

        [StringLength(50)]
        public string StrActividadEco { get; set; }

        public short IntTipoPersona { get; set; }

        public short IntRegimen { get; set; }

        public short IntRegimenFiscal { get; set; }

        public short IntResp05 { get; set; }

        public short IntResp07 { get; set; }

        public short IntResp09 { get; set; }

        public short IntResp35 { get; set; }

        public short? IntAutoRetenedor { get; set; }

        public short? IntContratoEstabilidad { get; set; }

        public short? IntGranContribuyente { get; set; }

        [StringLength(50)]
        public string StrRepLegal { get; set; }

        [StringLength(50)]
        public string StrContactoComercal { get; set; }

        [StringLength(50)]
        public string StrContactoCartera { get; set; }

        [StringLength(200)]
        public string StrMail { get; set; }

        [StringLength(200)]
        public string StrMailFE { get; set; }

        [StringLength(200)]
        public string StrWeb { get; set; }

        public long? IntCupo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntDescuento { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorGenDocAux { get; set; }

        [StringLength(50)]
        public string StrFechaNacComercial { get; set; }

        [StringLength(50)]
        public string StrFechaNacCartera { get; set; }

        [StringLength(50)]
        public string StrFechaNacRepLegal { get; set; }

        [StringLength(50)]
        public string StrContactoTecnico1 { get; set; }

        [StringLength(50)]
        public string StrFechaNacTecnico1 { get; set; }

        [StringLength(50)]
        public string StrContactoTecnico2 { get; set; }

        [StringLength(50)]
        public string StrFechaNacTecnico2 { get; set; }

        public short? IntTEstado { get; set; }

        public DateTime? DatFechaIngreso { get; set; }

        public DateTime? DatFechaUNegocio { get; set; }

        public short? IntNoManejaBases { get; set; }

        public short? IntFacturaSerie { get; set; }

        public short? IntNoManejaBasesReteIva { get; set; }

        public short? IntTipoCuenta { get; set; }

        [StringLength(50)]
        public string StrCuenta { get; set; }

        [StringLength(50)]
        public string StrEntidad { get; set; }

        [StringLength(50)]
        public string StrCiudadBanco { get; set; }

        [StringLength(50)]
        public string StrCodigoBanco { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntTSaldoInicial { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntTSaldoFinal { get; set; }

        public short? IntRetenedorIca { get; set; }

        [StringLength(50)]
        public string StrParametro1 { get; set; }

        [StringLength(50)]
        public string StrParametro2 { get; set; }

        [StringLength(50)]
        public string StrParametro3 { get; set; }

        [StringLength(50)]
        public string StrParametro4 { get; set; }

        [StringLength(50)]
        public string StrParametro5 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal InTPuntos { get; set; }

        public short? IntMarcado { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntDato0 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntDato1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntDato2 { get; set; }

        [StringLength(200)]
        public string StrDato0 { get; set; }

        [StringLength(200)]
        public string StrDato1 { get; set; }

        [StringLength(200)]
        public string StrDato2 { get; set; }

        [StringLength(200)]
        public string StrDato3 { get; set; }

        [StringLength(200)]
        public string StrDato4 { get; set; }

        [StringLength(200)]
        public string StrDato5 { get; set; }

        [StringLength(200)]
        public string StrDato6 { get; set; }

        [StringLength(200)]
        public string StrDato7 { get; set; }

        public string StrOtrosDatos { get; set; }

        public short? IntActualizaNombre { get; set; }

        [StringLength(50)]
        public string StrRepresentante { get; set; }

        [Required]
        [StringLength(50)]
        public string StrProvTecnologico { get; set; }

        [StringLength(50)]
        public string StrEan { get; set; }

        public DateTime? DatFechaRetiro { get; set; }

        [StringLength(50)]
        public string StrCausaRetiro { get; set; }

        public DateTime? DatFechaAct { get; set; }

        public DateTime? DatFechaActEstado { get; set; }

        public DateTime? DatFechaSmart { get; set; }

        public short? IntSms { get; set; }

        public short? IntTelefono { get; set; }

        public short? IntMail { get; set; }

        public short? IntDireccion { get; set; }

        [StringLength(50)]
        public string StrTarjetapuntos { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCategoriaPuntos { get; set; }

        public Guid IdSeguridad { get; set; }

        [StringLength(50)]
        public string StrLineaNegocio { get; set; }

        public virtual TblActividadEco TblActividadEco { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblActividadEcoTercero> TblActividadEcoTercero { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblAplicativosServidores> TblAplicativosServidores { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblAsambleasDetalle> TblAsambleasDetalle { get; set; }

        public virtual TblBarrios TblBarrios { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblCitas> TblCitas { get; set; }

        public virtual TblCiudades TblCiudades { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblConActivos> TblConActivos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblConDetalleDocumentos> TblConDetalleDocumentos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblContactos> TblContactos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblCorreosEnviados> TblCorreosEnviados { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblCorreosEnvio> TblCorreosEnvio { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDetalleDocumentosGastos> TblDetalleDocumentosGastos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDetallePagos> TblDetallePagos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDocPagos> TblDocPagos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDocParametro1> TblDocParametro1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDocumentos> TblDocumentos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEncCabeza> TblEncCabeza { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEventos> TblEventos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblFacturaSerie> TblFacturaSerie { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblLocalesPropietarios> TblLocalesPropietarios { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblNovedadesDocumentos> TblNovedadesDocumentos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblOportunidadesEntradas> TblOportunidadesEntradas { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblParDiferidos> TblParDiferidos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblProductosTercero> TblProductosTercero { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblReferenciasTercero> TblReferenciasTercero { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblResponsabilidadesTerceros> TblResponsabilidadesTerceros { get; set; }

        public virtual TblSectores TblSectores { get; set; }

        public virtual TblTerParametro1 TblTerParametro1 { get; set; }

        public virtual TblTerParametro3 TblTerParametro3 { get; set; }

        public virtual TblTerParametro4 TblTerParametro4 { get; set; }

        public virtual TblTerParametro5 TblTerParametro5 { get; set; }

        public virtual TblTiposTercero TblTiposTercero { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblVinculados> TblVinculados { get; set; }
    }
}
