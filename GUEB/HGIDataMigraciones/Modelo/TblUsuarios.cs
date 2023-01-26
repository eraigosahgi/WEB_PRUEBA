namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblUsuarios
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblUsuarios()
        {
            TblCitas = new HashSet<TblCitas>();
            TblEncCabeza = new HashSet<TblEncCabeza>();
            TblHistoricoClics = new HashSet<TblHistoricoClics>();
            TblOpcXUsuario = new HashSet<TblOpcXUsuario>();
            TblUsuariosCaja = new HashSet<TblUsuariosCaja>();
            TblUsuariosMesas = new HashSet<TblUsuariosMesas>();
            TblUsuariosXPerfil = new HashSet<TblUsuariosXPerfil>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdUsuario { get; set; }

        [Required]
        [StringLength(50)]
        public string StrNombre { get; set; }

        [StringLength(256)]
        public string StrClave { get; set; }

        [StringLength(200)]
        public string StrMail { get; set; }

        public short IntPerfil { get; set; }

        public short IntMensajeEnNuevo { get; set; }

        public short IntExportacion { get; set; }

        public int IntImpresionDos { get; set; }

        [StringLength(150)]
        public string StrImpresora { get; set; }

        public short IntCargarDatos { get; set; }

        [StringLength(50)]
        public string StrMoneda { get; set; }

        [StringLength(50)]
        public string StrArea { get; set; }

        [StringLength(50)]
        public string StrVendedor { get; set; }

        public short IntCosto { get; set; }

        public short IntAnulaDocumentos { get; set; }

        public short IntEliminaDocumentos { get; set; }

        public short IntCapturaImpresora { get; set; }

        public short IntEmpresaAd { get; set; }

        public short IntAnoAd { get; set; }

        public short IntPeriodoAd { get; set; }

        public short IntEstadoAd { get; set; }

        [StringLength(50)]
        public string StrEstacionAd { get; set; }

        public DateTime? DatUaAd { get; set; }

        public short IntEmpresaCo { get; set; }

        public short IntAnoCo { get; set; }

        public short IntPeriodoCo { get; set; }

        public short IntEstadoCo { get; set; }

        [StringLength(50)]
        public string StrEstacionCo { get; set; }

        public DateTime? DatUaCo { get; set; }

        public short IntModoCo { get; set; }

        public short IntEmpresaNo { get; set; }

        public short IntAnoNo { get; set; }

        public short IntPeriodoNo { get; set; }

        public short IntEstadoNo { get; set; }

        [StringLength(50)]
        public string StrEstacionNo { get; set; }

        public DateTime? DatUaNo { get; set; }

        public short IntEmpresaPo { get; set; }

        public short IntAnoPo { get; set; }

        public short IntPeriodoPo { get; set; }

        public short IntEstadoPo { get; set; }

        [StringLength(50)]
        public string StrEstacionPo { get; set; }

        public DateTime? DatUaPo { get; set; }

        [StringLength(50)]
        public string StrTerceroSmart { get; set; }

        public short Grafico { get; set; }

        public byte[] ImgUsuario { get; set; }

        public int ColorUsuario { get; set; }

        public short IntEstadoUsuario { get; set; }

        public short ExportarInformes { get; set; }

        public short OtrosUsuarios { get; set; }

        public short IntProcesos { get; set; }

        public int IntTiempo { get; set; }

        public short IntUsuarioExterno { get; set; }

        public Guid IdSeguridad { get; set; }

        public Guid? IdToken { get; set; }

        public DateTime? DatFechaToken { get; set; }

        public DateTime? DatFechaSeguridad { get; set; }

        public short IntClick { get; set; }

        [StringLength(50)]
        public string StrCelular { get; set; }

        [StringLength(50)]
        public string StrNombreRemitente { get; set; }

        [StringLength(50)]
        public string StrEmailRemitente { get; set; }

        public int IntEnvioEmail { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblCitas> TblCitas { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEncCabeza> TblEncCabeza { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblHistoricoClics> TblHistoricoClics { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblOpcXUsuario> TblOpcXUsuario { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblUsuariosCaja> TblUsuariosCaja { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblUsuariosMesas> TblUsuariosMesas { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblUsuariosXPerfil> TblUsuariosXPerfil { get; set; }
    }
}
