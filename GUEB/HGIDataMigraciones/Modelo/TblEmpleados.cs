namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblEmpleados
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblEmpleados()
        {
            TblCesantiasAno = new HashSet<TblCesantiasAno>();
            TblConceptoEmpleado = new HashSet<TblConceptoEmpleado>();
            TblDeducciones = new HashSet<TblDeducciones>();
            TblEmpleadoEvaluacion = new HashSet<TblEmpleadoEvaluacion>();
            TblEmpleadoProfesion = new HashSet<TblEmpleadoProfesion>();
            TblEmpleadosContratos = new HashSet<TblEmpleadosContratos>();
            TblGestionDocumentos = new HashSet<TblGestionDocumentos>();
            TblLiquidacion = new HashSet<TblLiquidacion>();
            TblNetos = new HashSet<TblNetos>();
            TblNovedadesG = new HashSet<TblNovedadesG>();
            TblNovedadesP = new HashSet<TblNovedadesP>();
            TblPagosEmpleado = new HashSet<TblPagosEmpleado>();
            TblPrestamos = new HashSet<TblPrestamos>();
            TblPrimaSem = new HashSet<TblPrimaSem>();
            TblSalarios = new HashSet<TblSalarios>();
            TblTiempoLaborado = new HashSet<TblTiempoLaborado>();
            TblTurnoLaborado = new HashSet<TblTurnoLaborado>();
            TblVacaciones = new HashSet<TblVacaciones>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdEmpleado { get; set; }

        [StringLength(50)]
        public string StrNombre { get; set; }

        [StringLength(50)]
        public string StrPApellido { get; set; }

        [StringLength(50)]
        public string StrSApellido { get; set; }

        [StringLength(50)]
        public string StrPNombre { get; set; }

        [StringLength(50)]
        public string StrSNombre { get; set; }

        [StringLength(2)]
        public string StrTipoId { get; set; }

        [StringLength(11)]
        public string StrIdentificacion { get; set; }

        [StringLength(50)]
        public string StrCiudadDoc { get; set; }

        [StringLength(50)]
        public string IntDv { get; set; }

        public byte[] Foto { get; set; }

        [StringLength(50)]
        public string StrDireccion { get; set; }

        [StringLength(50)]
        public string StrCiudadDir { get; set; }

        [StringLength(50)]
        public string StrTelefono1 { get; set; }

        [StringLength(50)]
        public string StrTelefono2 { get; set; }

        [StringLength(50)]
        public string StrTelefono3 { get; set; }

        [StringLength(50)]
        public string StrFax { get; set; }

        [StringLength(200)]
        public string StrMail { get; set; }

        [StringLength(50)]
        public string StrBeeper { get; set; }

        [StringLength(50)]
        public string StrCelular { get; set; }

        public DateTime? DatFecNac { get; set; }

        [StringLength(50)]
        public string StrCiudadNac { get; set; }

        public short StrEstadoCivil { get; set; }

        public short IntContratoActual { get; set; }

        [StringLength(1)]
        public string StrCategoria { get; set; }

        [Required]
        [StringLength(50)]
        public string IntRegimen { get; set; }

        public short IntSalarioIntegral { get; set; }

        [StringLength(1)]
        public string StrTipoSalario { get; set; }

        public int IntEstado { get; set; }

        [StringLength(4)]
        public string StrTipoSangre { get; set; }

        public int BolSexo { get; set; }

        [StringLength(50)]
        public string StrConyugue { get; set; }

        [Required]
        [StringLength(50)]
        public string StrEscolaridad { get; set; }

        public short IntHijos { get; set; }

        public short IntVivienda { get; set; }

        public short IntVehiculo { get; set; }

        [StringLength(50)]
        public string StrCargo { get; set; }

        public short? IntEmpresaE { get; set; }

        [StringLength(50)]
        public string StrSucursal { get; set; }

        [StringLength(50)]
        public string StrCCosto { get; set; }

        [StringLength(50)]
        public string StrSubCCosto { get; set; }

        public short IntSubTipoCotizante { get; set; }

        [StringLength(50)]
        public string StrFondoPensiones { get; set; }

        [StringLength(50)]
        public string StrFondoCesantias { get; set; }

        [StringLength(50)]
        public string StrFondoSalud { get; set; }

        [StringLength(50)]
        public string StrCiudadLab { get; set; }

        [Required]
        [StringLength(50)]
        public string StrPuesto { get; set; }

        [StringLength(50)]
        public string StrASF { get; set; }

        [StringLength(50)]
        public string StrTarifaArp { get; set; }

        [StringLength(50)]
        public string StrCodTarEspAFP { get; set; }

        public int InTUpcAdicional { get; set; }

        [StringLength(50)]
        public string StrBeneficiarioPacto { get; set; }

        public short InTFormaPago { get; set; }

        [StringLength(50)]
        public string StrEntidadF { get; set; }

        public short IntTipoCuenta { get; set; }

        [StringLength(20)]
        public string StrCuentaBancaria { get; set; }

        [StringLength(50)]
        public string StrCiudadBanco { get; set; }

        [StringLength(50)]
        public string StrCodigoBanco { get; set; }

        public short IntPagaTransporte { get; set; }

        public short IntPignoracion { get; set; }

        public short IntHorasDia { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorHora { get; set; }

        public short IntVacaciones { get; set; }

        public short IntMarcado { get; set; }

        public int IntTurno { get; set; }

        public short? IntProcRf { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorcentajeRfP2 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntAportePension { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntApoVolPension { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntMedPrepEdu { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntAporteAFC { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntEduViv { get; set; }

        public short IntPersonasCargo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntAporteSalud { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPromedioRf { get; set; }

        public short IntAuditaRf { get; set; }

        public short IntDeclaraRenta { get; set; }

        public string StrAnotaciones { get; set; }

        [StringLength(2)]
        public string StrTipoIdAnt { get; set; }

        [StringLength(11)]
        public string StrIdentificacionAnt { get; set; }

        public short IntRiesgoAFP { get; set; }

        public short IntExtranjeroNoCotizaPension { get; set; }

        public short IntColombianoExterior { get; set; }

        [StringLength(50)]
        public string StrCondicionEspecial { get; set; }

        public Guid IdSeguridad { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IntId { get; set; }

        [StringLength(50)]
        public string StrSubActividad { get; set; }

        public short? IntIndentificacionAlterna { get; set; }

        [StringLength(2)]
        public string StrTipoIdBanco { get; set; }

        [StringLength(11)]
        public string StrIdentificacionBanco { get; set; }

        [StringLength(2)]
        public string StrTipoIDSeguridadSocial { get; set; }

        [StringLength(11)]
        public string StrIdentificacionSeguridadSocial { get; set; }

        public virtual TblCargos TblCargos { get; set; }

        public virtual TblCCosto TblCCosto { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblCesantiasAno> TblCesantiasAno { get; set; }

        public virtual TblCiudades TblCiudades { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblConceptoEmpleado> TblConceptoEmpleado { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDeducciones> TblDeducciones { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEmpleadoEvaluacion> TblEmpleadoEvaluacion { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEmpleadoProfesion> TblEmpleadoProfesion { get; set; }

        public virtual TblEntidades TblEntidades { get; set; }

        public virtual TblFondos TblFondos { get; set; }

        public virtual TblFormasdePago TblFormasdePago { get; set; }

        public virtual TblPuesto TblPuesto { get; set; }

        public virtual TblRegimenLab TblRegimenLab { get; set; }

        public virtual TblSubCCosto TblSubCCosto { get; set; }

        public virtual TblSucursales TblSucursales { get; set; }

        public virtual TblTarifasArp TblTarifasArp { get; set; }

        public virtual TblTurnos TblTurnos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEmpleadosContratos> TblEmpleadosContratos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblGestionDocumentos> TblGestionDocumentos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblLiquidacion> TblLiquidacion { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblNetos> TblNetos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblNovedadesG> TblNovedadesG { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblNovedadesP> TblNovedadesP { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblPagosEmpleado> TblPagosEmpleado { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblPrestamos> TblPrestamos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblPrimaSem> TblPrimaSem { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblSalarios> TblSalarios { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblTiempoLaborado> TblTiempoLaborado { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblTurnoLaborado> TblTurnoLaborado { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblVacaciones> TblVacaciones { get; set; }
    }
}
