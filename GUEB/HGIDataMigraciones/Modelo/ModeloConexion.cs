namespace HGIDataMigraciones.Modelo
{
	using System;
	using System.Data.Entity;
	using System.ComponentModel.DataAnnotations.Schema;
	using System.Linq;

	public partial class ModeloConexion : DbContext
	{
		public ModeloConexion()
			: base("name=ModeloConexion")
		{
		}

		public virtual DbSet<DblParametrosContabilidad> DblParametrosContabilidad { get; set; }
		public virtual DbSet<DblTiposLiquidacionNom> DblTiposLiquidacionNom { get; set; }
		public virtual DbSet<DblTransaccionTipoTercero> DblTransaccionTipoTercero { get; set; }
		public virtual DbSet<DSysAudit> DSysAudit { get; set; }
		public virtual DbSet<DTblIntereses> DTblIntereses { get; set; }
		public virtual DbSet<TblAcciones> TblAcciones { get; set; }
		public virtual DbSet<TblActividadEco> TblActividadEco { get; set; }
		public virtual DbSet<TblActividadEcoTercero> TblActividadEcoTercero { get; set; }
		public virtual DbSet<TblActividades> TblActividades { get; set; }
		public virtual DbSet<TblActividadTipoEvento> TblActividadTipoEvento { get; set; }
		public virtual DbSet<TblActParametro1> TblActParametro1 { get; set; }
		public virtual DbSet<TblAcumulado> TblAcumulado { get; set; }
		public virtual DbSet<TblAgendaEstados> TblAgendaEstados { get; set; }
		public virtual DbSet<TblAnos> TblAnos { get; set; }
		public virtual DbSet<TblAplicativos> TblAplicativos { get; set; }
		public virtual DbSet<TblAplicativosActualizacion> TblAplicativosActualizacion { get; set; }
		public virtual DbSet<TblAplicativosServidores> TblAplicativosServidores { get; set; }
		public virtual DbSet<TblAreas> TblAreas { get; set; }
		public virtual DbSet<TblAsambleas> TblAsambleas { get; set; }
		public virtual DbSet<TblAsambleasDetalle> TblAsambleasDetalle { get; set; }
		public virtual DbSet<TblBalanzaRegistros> TblBalanzaRegistros { get; set; }
		public virtual DbSet<TblBancos> TblBancos { get; set; }
		public virtual DbSet<TblBarrios> TblBarrios { get; set; }
		public virtual DbSet<TblBodegas> TblBodegas { get; set; }
		public virtual DbSet<TblCajas> TblCajas { get; set; }
		public virtual DbSet<TblCalendarioAdm> TblCalendarioAdm { get; set; }
		public virtual DbSet<TblCalendarioEstado> TblCalendarioEstado { get; set; }
		public virtual DbSet<TblCalendarioNom> TblCalendarioNom { get; set; }
		public virtual DbSet<TblCambioMonedas> TblCambioMonedas { get; set; }
		public virtual DbSet<TblCambioTurno> TblCambioTurno { get; set; }
		public virtual DbSet<TblCampos> TblCampos { get; set; }
		public virtual DbSet<TblCaracteristicas> TblCaracteristicas { get; set; }
		public virtual DbSet<TblCargoProfesion> TblCargoProfesion { get; set; }
		public virtual DbSet<TblCargos> TblCargos { get; set; }
		public virtual DbSet<TblCartera> TblCartera { get; set; }
		public virtual DbSet<TblCategoriaPuntos> TblCategoriaPuntos { get; set; }
		public virtual DbSet<TblCategoriasEmpl> TblCategoriasEmpl { get; set; }
		public virtual DbSet<TblCategoriasProd> TblCategoriasProd { get; set; }
		public virtual DbSet<TblCausas> TblCausas { get; set; }
		public virtual DbSet<TblCCosto> TblCCosto { get; set; }
		public virtual DbSet<TblCertificadosRet> TblCertificadosRet { get; set; }
		public virtual DbSet<TblCertificadosRetW> TblCertificadosRetW { get; set; }
		public virtual DbSet<TblCesantiasAno> TblCesantiasAno { get; set; }
		public virtual DbSet<TblCesantiasAnt> TblCesantiasAnt { get; set; }
		public virtual DbSet<TblCitas> TblCitas { get; set; }
		public virtual DbSet<TblCiudades> TblCiudades { get; set; }
		public virtual DbSet<TblClases> TblClases { get; set; }
		public virtual DbSet<TblClasesDoc> TblClasesDoc { get; set; }
		public virtual DbSet<TblColores> TblColores { get; set; }
		public virtual DbSet<TblComisiones> TblComisiones { get; set; }
		public virtual DbSet<TblComparativo> TblComparativo { get; set; }
		public virtual DbSet<TblCompetidores> TblCompetidores { get; set; }
		public virtual DbSet<TblComprobantes> TblComprobantes { get; set; }
		public virtual DbSet<TblConActivos> TblConActivos { get; set; }
		public virtual DbSet<TblConActivosSeguros> TblConActivosSeguros { get; set; }
		public virtual DbSet<TblConAdm> TblConAdm { get; set; }
		public virtual DbSet<TblConceptoEmpleado> TblConceptoEmpleado { get; set; }
		public virtual DbSet<TblConceptosDocAdicionalDIAN> TblConceptosDocAdicionalDIAN { get; set; }
		public virtual DbSet<TblConceptosNom> TblConceptosNom { get; set; }
		public virtual DbSet<TblConceptosNomDIAN> TblConceptosNomDIAN { get; set; }
		public virtual DbSet<TblConceptosNotasDIAN> TblConceptosNotasDIAN { get; set; }
		public virtual DbSet<TblConceptosPago> TblConceptosPago { get; set; }
		public virtual DbSet<TblConDetalleDocumentos> TblConDetalleDocumentos { get; set; }
		public virtual DbSet<TblConDocumentos> TblConDocumentos { get; set; }
		public virtual DbSet<TblConGrupos> TblConGrupos { get; set; }
		public virtual DbSet<TblConsignacion> TblConsignacion { get; set; }
		public virtual DbSet<TblConsultas> TblConsultas { get; set; }
		public virtual DbSet<TblContactos> TblContactos { get; set; }
		public virtual DbSet<TblContactosCargo> TblContactosCargo { get; set; }
		public virtual DbSet<TblContactosReferencia> TblContactosReferencia { get; set; }
		public virtual DbSet<TblCorreosBloqueados> TblCorreosBloqueados { get; set; }
		public virtual DbSet<TblCorreosCampanias> TblCorreosCampanias { get; set; }
		public virtual DbSet<TblCorreosEnviados> TblCorreosEnviados { get; set; }
		public virtual DbSet<TblCorreosEnvio> TblCorreosEnvio { get; set; }
		public virtual DbSet<TblCorreosPos> TblCorreosPos { get; set; }
		public virtual DbSet<TblCrmParametro1> TblCrmParametro1 { get; set; }
		public virtual DbSet<TblCrmParametro2> TblCrmParametro2 { get; set; }
		public virtual DbSet<TblCrmParametro3> TblCrmParametro3 { get; set; }
		public virtual DbSet<TblCrmParametro4> TblCrmParametro4 { get; set; }
		public virtual DbSet<TblDeducciones> TblDeducciones { get; set; }
		public virtual DbSet<TblDenominaciones> TblDenominaciones { get; set; }
		public virtual DbSet<TblDepartamento> TblDepartamento { get; set; }
		public virtual DbSet<TblDescuentoFin> TblDescuentoFin { get; set; }
		public virtual DbSet<TblDescuentos> TblDescuentos { get; set; }
		public virtual DbSet<TblDescuentosDian> TblDescuentosDian { get; set; }
		public virtual DbSet<TblDespacho> TblDespacho { get; set; }
		public virtual DbSet<TblDetalleDocumentos> TblDetalleDocumentos { get; set; }
		public virtual DbSet<TblDetalleDocumentosGastos> TblDetalleDocumentosGastos { get; set; }
		public virtual DbSet<TblDetalleEventos> TblDetalleEventos { get; set; }
		public virtual DbSet<TblDetalleInformes> TblDetalleInformes { get; set; }
		public virtual DbSet<TblDetalleListaChequeo> TblDetalleListaChequeo { get; set; }
		public virtual DbSet<TblDetalleMovCaja> TblDetalleMovCaja { get; set; }
		public virtual DbSet<TblDetalleMovCaja1> TblDetalleMovCaja1 { get; set; }
		public virtual DbSet<TblDetallePagos> TblDetallePagos { get; set; }
		public virtual DbSet<TblDetallesPagoE> TblDetallesPagoE { get; set; }
		public virtual DbSet<TblDetDocumentoValidacion> TblDetDocumentoValidacion { get; set; }
		public virtual DbSet<TblDeterioroCartera> TblDeterioroCartera { get; set; }
		public virtual DbSet<TblDetPedidosDocumento> TblDetPedidosDocumento { get; set; }
		public virtual DbSet<TblDiagnosticos> TblDiagnosticos { get; set; }
		public virtual DbSet<TblDiasSinIva> TblDiasSinIva { get; set; }
		public virtual DbSet<TblDireccionesComprador> TblDireccionesComprador { get; set; }
		public virtual DbSet<TblDispositivos> TblDispositivos { get; set; }
		public virtual DbSet<TblDivipola> TblDivipola { get; set; }
		public virtual DbSet<TblDocPagos> TblDocPagos { get; set; }
		public virtual DbSet<TblDocParametro1> TblDocParametro1 { get; set; }
		public virtual DbSet<TblDocumentos> TblDocumentos { get; set; }
		public virtual DbSet<TblDocumentosAdquiriente> TblDocumentosAdquiriente { get; set; }
		public virtual DbSet<TblDocumentosAnexos> TblDocumentosAnexos { get; set; }
		public virtual DbSet<TblDocumentosCuotas> TblDocumentosCuotas { get; set; }
		public virtual DbSet<TblDocumentosGestion> TblDocumentosGestion { get; set; }
		public virtual DbSet<TblDocumentosPago> TblDocumentosPago { get; set; }
		public virtual DbSet<TblDotacionEmpleados> TblDotacionEmpleados { get; set; }
		public virtual DbSet<TblDotaciones> TblDotaciones { get; set; }
		public virtual DbSet<TblEcommerceComprador> TblEcommerceComprador { get; set; }
		public virtual DbSet<TblEcommerceDoc> TblEcommerceDoc { get; set; }
		public virtual DbSet<TblEcommerceEntrega> TblEcommerceEntrega { get; set; }
		public virtual DbSet<TblEdiOc> TblEdiOc { get; set; }
		public virtual DbSet<TblEducacion> TblEducacion { get; set; }
		public virtual DbSet<TblEmpleadoEvaluacion> TblEmpleadoEvaluacion { get; set; }
		public virtual DbSet<TblEmpleadoProfesion> TblEmpleadoProfesion { get; set; }
		public virtual DbSet<TblEmpleados> TblEmpleados { get; set; }
		public virtual DbSet<TblEmpleadosContratos> TblEmpleadosContratos { get; set; }
		public virtual DbSet<TblEmpParametro1> TblEmpParametro1 { get; set; }
		public virtual DbSet<TblEmpresas> TblEmpresas { get; set; }
		public virtual DbSet<TblEmpresasCamposFormato> TblEmpresasCamposFormato { get; set; }
		public virtual DbSet<TblEmpresasXPerfil> TblEmpresasXPerfil { get; set; }
		public virtual DbSet<TblEmpresasXUsuario> TblEmpresasXUsuario { get; set; }
		public virtual DbSet<TblEncabezadoPagosE> TblEncabezadoPagosE { get; set; }
		public virtual DbSet<TblEncCabeza> TblEncCabeza { get; set; }
		public virtual DbSet<TblEncDetalle> TblEncDetalle { get; set; }
		public virtual DbSet<TblEncPreguntas> TblEncPreguntas { get; set; }
		public virtual DbSet<TblEncTipoEncuestas> TblEncTipoEncuestas { get; set; }
		public virtual DbSet<TblEncTipoPreguntas> TblEncTipoPreguntas { get; set; }
		public virtual DbSet<TblEncuestas> TblEncuestas { get; set; }
		public virtual DbSet<TblEnsamble> TblEnsamble { get; set; }
		public virtual DbSet<TblEntidades> TblEntidades { get; set; }
		public virtual DbSet<TblEscolaridad> TblEscolaridad { get; set; }
		public virtual DbSet<TblEstablecimientos> TblEstablecimientos { get; set; }
		public virtual DbSet<TblEstacionesLic> TblEstacionesLic { get; set; }
		public virtual DbSet<TblEstacionesPos> TblEstacionesPos { get; set; }
		public virtual DbSet<TblEstado> TblEstado { get; set; }
		public virtual DbSet<TblEstadoCivil> TblEstadoCivil { get; set; }
		public virtual DbSet<TblEstados> TblEstados { get; set; }
		public virtual DbSet<TblEstadosXTipoEvento> TblEstadosXTipoEvento { get; set; }
		public virtual DbSet<TblEvaluacion> TblEvaluacion { get; set; }
		public virtual DbSet<TblEventoParametro4> TblEventoParametro4 { get; set; }
		public virtual DbSet<TblEventos> TblEventos { get; set; }
		public virtual DbSet<TblEventosAlerta> TblEventosAlerta { get; set; }
		public virtual DbSet<TblEventosLlamada> TblEventosLlamada { get; set; }
		public virtual DbSet<TblEventosRelacionados> TblEventosRelacionados { get; set; }
		public virtual DbSet<TblExportacion> TblExportacion { get; set; }
		public virtual DbSet<TblExtensionesDian> TblExtensionesDian { get; set; }
		public virtual DbSet<TblExtracto> TblExtracto { get; set; }
		public virtual DbSet<TblExtractoMov> TblExtractoMov { get; set; }
		public virtual DbSet<TblFacturaE> TblFacturaE { get; set; }
		public virtual DbSet<TblFacturaSerie> TblFacturaSerie { get; set; }
		public virtual DbSet<TblFEListaItems> TblFEListaItems { get; set; }
		public virtual DbSet<TblFestivos> TblFestivos { get; set; }
		public virtual DbSet<TblFisico> TblFisico { get; set; }
		public virtual DbSet<TblFisicoInf> TblFisicoInf { get; set; }
		public virtual DbSet<TblFisicoTmp> TblFisicoTmp { get; set; }
		public virtual DbSet<TblFletes> TblFletes { get; set; }
		public virtual DbSet<TblFondos> TblFondos { get; set; }
		public virtual DbSet<TblFormasdePago> TblFormasdePago { get; set; }
		public virtual DbSet<TblFormasdePagoDIAN> TblFormasdePagoDIAN { get; set; }
		public virtual DbSet<TblFormasUsuario> TblFormasUsuario { get; set; }
		public virtual DbSet<TblFormatosNet> TblFormatosNet { get; set; }
		public virtual DbSet<TblFormatosTransaccion> TblFormatosTransaccion { get; set; }
		public virtual DbSet<TblForPagos> TblForPagos { get; set; }
		public virtual DbSet<TblFrecuencias> TblFrecuencias { get; set; }
		public virtual DbSet<TblFuentes> TblFuentes { get; set; }
		public virtual DbSet<TblGeneracionInforme> TblGeneracionInforme { get; set; }
		public virtual DbSet<TblGestionDocumentos> TblGestionDocumentos { get; set; }
		public virtual DbSet<TblGrupoActivos> TblGrupoActivos { get; set; }
		public virtual DbSet<TblGrupos> TblGrupos { get; set; }
		public virtual DbSet<TblGruposConcepto> TblGruposConcepto { get; set; }
		public virtual DbSet<TblGruposUGPP> TblGruposUGPP { get; set; }
		public virtual DbSet<TblHistoricoClics> TblHistoricoClics { get; set; }
		public virtual DbSet<TblHojas> TblHojas { get; set; }
		public virtual DbSet<TblImagenes> TblImagenes { get; set; }
		public virtual DbSet<TblImpresoras> TblImpresoras { get; set; }
		public virtual DbSet<TblImpuesto1> TblImpuesto1 { get; set; }
		public virtual DbSet<TblIncapacidades> TblIncapacidades { get; set; }
		public virtual DbSet<TblInconsistencias> TblInconsistencias { get; set; }
		public virtual DbSet<TblInformes> TblInformes { get; set; }
		public virtual DbSet<TblInformesMant> TblInformesMant { get; set; }
		public virtual DbSet<TblInstituciones> TblInstituciones { get; set; }
		public virtual DbSet<TblInteresesRangos> TblInteresesRangos { get; set; }
		public virtual DbSet<TblInterfaz> TblInterfaz { get; set; }
		public virtual DbSet<TblInventarioPeriodico> TblInventarioPeriodico { get; set; }
		public virtual DbSet<TblIvas> TblIvas { get; set; }
		public virtual DbSet<TblLineas> TblLineas { get; set; }
		public virtual DbSet<TblLineasXTercero> TblLineasXTercero { get; set; }
		public virtual DbSet<TblLiqConceptos> TblLiqConceptos { get; set; }
		public virtual DbSet<TblLiqDef> TblLiqDef { get; set; }
		public virtual DbSet<TblLiquidacion> TblLiquidacion { get; set; }
		public virtual DbSet<TblListaChequeo> TblListaChequeo { get; set; }
		public virtual DbSet<TblLocales> TblLocales { get; set; }
		public virtual DbSet<TblLocalesApertura> TblLocalesApertura { get; set; }
		public virtual DbSet<TblLocalesPropietarios> TblLocalesPropietarios { get; set; }
		public virtual DbSet<TblLogCopias> TblLogCopias { get; set; }
		public virtual DbSet<TblLotes> TblLotes { get; set; }
		public virtual DbSet<TblMarcaciones> TblMarcaciones { get; set; }
		public virtual DbSet<TblMaximoMinimo> TblMaximoMinimo { get; set; }
		public virtual DbSet<TblMaxMinInf> TblMaxMinInf { get; set; }
		public virtual DbSet<TblMMConceptos> TblMMConceptos { get; set; }
		public virtual DbSet<TblMMConceptosFormato> TblMMConceptosFormato { get; set; }
		public virtual DbSet<TblMMDatos> TblMMDatos { get; set; }
		public virtual DbSet<TblMMDatosEnca> TblMMDatosEnca { get; set; }
		public virtual DbSet<TblMMFormatos> TblMMFormatos { get; set; }
		public virtual DbSet<TblMMFormatosValor> TblMMFormatosValor { get; set; }
		public virtual DbSet<TblMMParametros> TblMMParametros { get; set; }
		public virtual DbSet<TblMMTemporal> TblMMTemporal { get; set; }
		public virtual DbSet<TblModelos> TblModelos { get; set; }
		public virtual DbSet<TblMonedas> TblMonedas { get; set; }
		public virtual DbSet<TblMotivosRechCot> TblMotivosRechCot { get; set; }
		public virtual DbSet<TblMovimientosCaja> TblMovimientosCaja { get; set; }
		public virtual DbSet<TblNetos> TblNetos { get; set; }
		public virtual DbSet<TblNivelEvento> TblNivelEvento { get; set; }
		public virtual DbSet<TblNoLiquidables> TblNoLiquidables { get; set; }
		public virtual DbSet<TblNominaDian> TblNominaDian { get; set; }
		public virtual DbSet<TblNominaDianAjuste> TblNominaDianAjuste { get; set; }
		public virtual DbSet<TblNoServicio> TblNoServicio { get; set; }
		public virtual DbSet<TblNotasEF> TblNotasEF { get; set; }
		public virtual DbSet<TblNotasUGPP> TblNotasUGPP { get; set; }
		public virtual DbSet<TblNovedadesDocumentos> TblNovedadesDocumentos { get; set; }
		public virtual DbSet<TblNovedadesG> TblNovedadesG { get; set; }
		public virtual DbSet<TblNovedadesP> TblNovedadesP { get; set; }
		public virtual DbSet<TblNovedadesTurnoG> TblNovedadesTurnoG { get; set; }
		public virtual DbSet<TblNovedadesTurnoP> TblNovedadesTurnoP { get; set; }
		public virtual DbSet<TblOpcExtrasXPerfil> TblOpcExtrasXPerfil { get; set; }
		public virtual DbSet<TblOpcExtrasXUsuario> TblOpcExtrasXUsuario { get; set; }
		public virtual DbSet<TblOpciones> TblOpciones { get; set; }
		public virtual DbSet<TblOpcionesAyuda> TblOpcionesAyuda { get; set; }
		public virtual DbSet<TblOpcionesAyudaGuiada> TblOpcionesAyudaGuiada { get; set; }
		public virtual DbSet<TblOpcRapXUsuario> TblOpcRapXUsuario { get; set; }
		public virtual DbSet<TblOpcXPerfil> TblOpcXPerfil { get; set; }
		public virtual DbSet<TblOpcXUsuario> TblOpcXUsuario { get; set; }
		public virtual DbSet<TblOperaciones> TblOperaciones { get; set; }
		public virtual DbSet<TblOportunidades> TblOportunidades { get; set; }
		public virtual DbSet<TblOportunidadesEdades> TblOportunidadesEdades { get; set; }
		public virtual DbSet<TblOportunidadesEntradas> TblOportunidadesEntradas { get; set; }
		public virtual DbSet<TblOportunidadesPresupuesto> TblOportunidadesPresupuesto { get; set; }
		public virtual DbSet<TblPagoEConfirmacion> TblPagoEConfirmacion { get; set; }
		public virtual DbSet<TblPagoEDocumentos> TblPagoEDocumentos { get; set; }
		public virtual DbSet<TblPagosEmpleado> TblPagosEmpleado { get; set; }
		public virtual DbSet<TblParAjustesInflacion> TblParAjustesInflacion { get; set; }
		public virtual DbSet<TblParametrosCia> TblParametrosCia { get; set; }
		public virtual DbSet<TblParametrosComisiones> TblParametrosComisiones { get; set; }
		public virtual DbSet<TblParametrosComisionFPago> TblParametrosComisionFPago { get; set; }
		public virtual DbSet<TblParametrosContabilidadAdm> TblParametrosContabilidadAdm { get; set; }
		public virtual DbSet<TblParametrosContabilidadNom> TblParametrosContabilidadNom { get; set; }
		public virtual DbSet<TblParametrosCorreo> TblParametrosCorreo { get; set; }
		public virtual DbSet<TblParametrosMesas> TblParametrosMesas { get; set; }
		public virtual DbSet<TblParametrosSms> TblParametrosSms { get; set; }
		public virtual DbSet<TblParAperturaNIIF> TblParAperturaNIIF { get; set; }
		public virtual DbSet<TblParCierreAnual> TblParCierreAnual { get; set; }
		public virtual DbSet<TblParDeterioroCartera> TblParDeterioroCartera { get; set; }
		public virtual DbSet<TblParDiferidos> TblParDiferidos { get; set; }
		public virtual DbSet<TblParDisCosto> TblParDisCosto { get; set; }
		public virtual DbSet<TblParDisValores> TblParDisValores { get; set; }
		public virtual DbSet<TblParentesco> TblParentesco { get; set; }
		public virtual DbSet<TblParIndirectos> TblParIndirectos { get; set; }
		public virtual DbSet<TblParInstrumentosF> TblParInstrumentosF { get; set; }
		public virtual DbSet<TblPendientes> TblPendientes { get; set; }
		public virtual DbSet<TblPendientesDoc> TblPendientesDoc { get; set; }
		public virtual DbSet<TblPerfiles> TblPerfiles { get; set; }
		public virtual DbSet<TblPlanContableNIIF> TblPlanContableNIIF { get; set; }
		public virtual DbSet<TblPlanContablePCGA> TblPlanContablePCGA { get; set; }
		public virtual DbSet<TblPlantillaCorreo> TblPlantillaCorreo { get; set; }
		public virtual DbSet<TblPlantillas> TblPlantillas { get; set; }
		public virtual DbSet<TblPlantillasGr> TblPlantillasGr { get; set; }
		public virtual DbSet<TblPlantillasReportes> TblPlantillasReportes { get; set; }
		public virtual DbSet<TblPlu2> TblPlu2 { get; set; }
		public virtual DbSet<TblPlu4> TblPlu4 { get; set; }
		public virtual DbSet<TblPlu5> TblPlu5 { get; set; }
		public virtual DbSet<TblPOSParametro1> TblPOSParametro1 { get; set; }
		public virtual DbSet<TblPOSParametro2> TblPOSParametro2 { get; set; }
		public virtual DbSet<TblPreciosXBodegas> TblPreciosXBodegas { get; set; }
		public virtual DbSet<TblPrecioUnitario> TblPrecioUnitario { get; set; }
		public virtual DbSet<TblPresentacion> TblPresentacion { get; set; }
		public virtual DbSet<TblPrestaciones> TblPrestaciones { get; set; }
		public virtual DbSet<TblPrestamos> TblPrestamos { get; set; }
		public virtual DbSet<TblPresupuesto> TblPresupuesto { get; set; }
		public virtual DbSet<TblPresupuestoCon> TblPresupuestoCon { get; set; }
		public virtual DbSet<TblPresupuestoVentas> TblPresupuestoVentas { get; set; }
		public virtual DbSet<TblPrimaSem> TblPrimaSem { get; set; }
		public virtual DbSet<TblPrioridadesEventos> TblPrioridadesEventos { get; set; }
		public virtual DbSet<TblProdActividad> TblProdActividad { get; set; }
		public virtual DbSet<TblProdParametro1> TblProdParametro1 { get; set; }
		public virtual DbSet<TblProdParametro2> TblProdParametro2 { get; set; }
		public virtual DbSet<TblProdParametro3> TblProdParametro3 { get; set; }
		public virtual DbSet<TblProdParametro4> TblProdParametro4 { get; set; }
		public virtual DbSet<TblProdParametro5> TblProdParametro5 { get; set; }
		public virtual DbSet<TblProdParametro6> TblProdParametro6 { get; set; }
		public virtual DbSet<TblProductos> TblProductos { get; set; }
		public virtual DbSet<TblProductosEquivalentes> TblProductosEquivalentes { get; set; }
		public virtual DbSet<TblProductosModelo> TblProductosModelo { get; set; }
		public virtual DbSet<TblProductosTercero> TblProductosTercero { get; set; }
		public virtual DbSet<TblProductosXCategoria> TblProductosXCategoria { get; set; }
		public virtual DbSet<TblProfesiones> TblProfesiones { get; set; }
		public virtual DbSet<TblProgramacionPagos> TblProgramacionPagos { get; set; }
		public virtual DbSet<TblPromocion> TblPromocion { get; set; }
		public virtual DbSet<TblProvTecnologico> TblProvTecnologico { get; set; }
		public virtual DbSet<TblPuesto> TblPuesto { get; set; }
		public virtual DbSet<TblPuntos> TblPuntos { get; set; }
		public virtual DbSet<TblPuntosColombia> TblPuntosColombia { get; set; }
		public virtual DbSet<TblPuntosXFPago> TblPuntosXFPago { get; set; }
		public virtual DbSet<TblPuntosXProductos> TblPuntosXProductos { get; set; }
		public virtual DbSet<TblRangosPrecio> TblRangosPrecio { get; set; }
		public virtual DbSet<TblRecaudos> TblRecaudos { get; set; }
		public virtual DbSet<TblReferenciaControl> TblReferenciaControl { get; set; }
		public virtual DbSet<TblReferenciaLinea> TblReferenciaLinea { get; set; }
		public virtual DbSet<TblReferenciaMarca> TblReferenciaMarca { get; set; }
		public virtual DbSet<TblReferencias> TblReferencias { get; set; }
		public virtual DbSet<TblReferenciasPendientes> TblReferenciasPendientes { get; set; }
		public virtual DbSet<TblReferenciasTercero> TblReferenciasTercero { get; set; }
		public virtual DbSet<TblReferenciaTipoEvento> TblReferenciaTipoEvento { get; set; }
		public virtual DbSet<TblRegimenLab> TblRegimenLab { get; set; }
		public virtual DbSet<TblRegimenTrib> TblRegimenTrib { get; set; }
		public virtual DbSet<TblRegistro> TblRegistro { get; set; }
		public virtual DbSet<TblReportes> TblReportes { get; set; }
		public virtual DbSet<TblReportesCampos> TblReportesCampos { get; set; }
		public virtual DbSet<TblResponsabilidadesDIAN> TblResponsabilidadesDIAN { get; set; }
		public virtual DbSet<TblResponsabilidadesTerceros> TblResponsabilidadesTerceros { get; set; }
		public virtual DbSet<TblResultados> TblResultados { get; set; }
		public virtual DbSet<TblRetencionFte> TblRetencionFte { get; set; }
		public virtual DbSet<TblRetencionIca> TblRetencionIca { get; set; }
		public virtual DbSet<TblRetenedores> TblRetenedores { get; set; }
		public virtual DbSet<TblRetFuente> TblRetFuente { get; set; }
		public virtual DbSet<TblRetMinFuente> TblRetMinFuente { get; set; }
		public virtual DbSet<TblRetRegimen> TblRetRegimen { get; set; }
		public virtual DbSet<TblSalarios> TblSalarios { get; set; }
		public virtual DbSet<TblSaldoPedidos> TblSaldoPedidos { get; set; }
		public virtual DbSet<TblSaldosBancos> TblSaldosBancos { get; set; }
		public virtual DbSet<TblSaldosNom> TblSaldosNom { get; set; }
		public virtual DbSet<TblSaldosNomTmp> TblSaldosNomTmp { get; set; }
		public virtual DbSet<TblSectores> TblSectores { get; set; }
		public virtual DbSet<TblSeguimientoGps> TblSeguimientoGps { get; set; }
		public virtual DbSet<TblSexos> TblSexos { get; set; }
		public virtual DbSet<TblSmsCampanias> TblSmsCampanias { get; set; }
		public virtual DbSet<TblSMSEnviados> TblSMSEnviados { get; set; }
		public virtual DbSet<TblSmsEnvio> TblSmsEnvio { get; set; }
		public virtual DbSet<TblSocios> TblSocios { get; set; }
		public virtual DbSet<TblSubCCosto> TblSubCCosto { get; set; }
		public virtual DbSet<TblSucursales> TblSucursales { get; set; }
		public virtual DbSet<TblTallas> TblTallas { get; set; }
		public virtual DbSet<TblTareas> TblTareas { get; set; }
		public virtual DbSet<TblTareasEmailTerceros> TblTareasEmailTerceros { get; set; }
		public virtual DbSet<TblTareasEmailUsuarios> TblTareasEmailUsuarios { get; set; }
		public virtual DbSet<TblTareasParametros> TblTareasParametros { get; set; }
		public virtual DbSet<TblTareasProgramacion> TblTareasProgramacion { get; set; }
		public virtual DbSet<TblTareasTipos> TblTareasTipos { get; set; }
		public virtual DbSet<TblTareasTiposParametros> TblTareasTiposParametros { get; set; }
		public virtual DbSet<TblTarifasArp> TblTarifasArp { get; set; }
		public virtual DbSet<TblTarifasCree> TblTarifasCree { get; set; }
		public virtual DbSet<TblTelefonos> TblTelefonos { get; set; }
		public virtual DbSet<TblTerceros> TblTerceros { get; set; }
		public virtual DbSet<TblTercerosXEmpresa> TblTercerosXEmpresa { get; set; }
		public virtual DbSet<TblTerParametro1> TblTerParametro1 { get; set; }
		public virtual DbSet<TblTerParametro2> TblTerParametro2 { get; set; }
		public virtual DbSet<TblTerParametro3> TblTerParametro3 { get; set; }
		public virtual DbSet<TblTerParametro4> TblTerParametro4 { get; set; }
		public virtual DbSet<TblTerParametro5> TblTerParametro5 { get; set; }
		public virtual DbSet<TblTiempoLabBase> TblTiempoLabBase { get; set; }
		public virtual DbSet<TblTiempoLaborado> TblTiempoLaborado { get; set; }
		public virtual DbSet<TblTiempoLaboradoD> TblTiempoLaboradoD { get; set; }
		public virtual DbSet<TblTiempoLaboradoP> TblTiempoLaboradoP { get; set; }
		public virtual DbSet<TblTiempoLaboradoR> TblTiempoLaboradoR { get; set; }
		public virtual DbSet<TblTiempoXPeriodo> TblTiempoXPeriodo { get; set; }
		public virtual DbSet<TblTipoConceptosNom> TblTipoConceptosNom { get; set; }
		public virtual DbSet<TblTipoContrato> TblTipoContrato { get; set; }
		public virtual DbSet<TblTipoProcesoPuntosColombia> TblTipoProcesoPuntosColombia { get; set; }
		public virtual DbSet<TblTipos> TblTipos { get; set; }
		public virtual DbSet<TblTiposAnalisis> TblTiposAnalisis { get; set; }
		public virtual DbSet<TblTiposCalificacionAnalisis> TblTiposCalificacionAnalisis { get; set; }
		public virtual DbSet<TblTiposCartera> TblTiposCartera { get; set; }
		public virtual DbSet<TblTiposCorreo> TblTiposCorreo { get; set; }
		public virtual DbSet<TblTiposCotizantes> TblTiposCotizantes { get; set; }
		public virtual DbSet<TblTiposDoc> TblTiposDoc { get; set; }
		public virtual DbSet<TblTiposEvento> TblTiposEvento { get; set; }
		public virtual DbSet<TblTiposInterfazAdm> TblTiposInterfazAdm { get; set; }
		public virtual DbSet<TblTiposInterfazNom> TblTiposInterfazNom { get; set; }
		public virtual DbSet<TblTiposRecibo> TblTiposRecibo { get; set; }
		public virtual DbSet<TblTiposTercero> TblTiposTercero { get; set; }
		public virtual DbSet<TblTransacciones> TblTransacciones { get; set; }
		public virtual DbSet<TblTransaccionesCaja> TblTransaccionesCaja { get; set; }
		public virtual DbSet<TblTransaccionesPuntosColombia> TblTransaccionesPuntosColombia { get; set; }
		public virtual DbSet<TblTransaccionesRestriccion> TblTransaccionesRestriccion { get; set; }
		public virtual DbSet<TblTransaccionUsuario> TblTransaccionUsuario { get; set; }
		public virtual DbSet<TblTransportadoras> TblTransportadoras { get; set; }
		public virtual DbSet<TblTransportadores> TblTransportadores { get; set; }
		public virtual DbSet<TblTurnoLaborado> TblTurnoLaborado { get; set; }
		public virtual DbSet<TblTurnoLaboradoPeriodo> TblTurnoLaboradoPeriodo { get; set; }
		public virtual DbSet<TblTurnos> TblTurnos { get; set; }
		public virtual DbSet<TblUbicaciones> TblUbicaciones { get; set; }
		public virtual DbSet<TblUGPP> TblUGPP { get; set; }
		public virtual DbSet<TblUnidades> TblUnidades { get; set; }
		public virtual DbSet<TblUsuarios> TblUsuarios { get; set; }
		public virtual DbSet<TblUsuariosCaja> TblUsuariosCaja { get; set; }
		public virtual DbSet<TblUsuariosMesas> TblUsuariosMesas { get; set; }
		public virtual DbSet<TblUsuariosXPerfil> TblUsuariosXPerfil { get; set; }
		public virtual DbSet<TblUsuarioTerceros> TblUsuarioTerceros { get; set; }
		public virtual DbSet<TblVacaciones> TblVacaciones { get; set; }
		public virtual DbSet<TblVacacionesDet> TblVacacionesDet { get; set; }
		public virtual DbSet<TblValores> TblValores { get; set; }
		public virtual DbSet<TblValorNetoR> TblValorNetoR { get; set; }
		public virtual DbSet<TblVariables> TblVariables { get; set; }
		public virtual DbSet<TblVariablesDetalle> TblVariablesDetalle { get; set; }
		public virtual DbSet<TblVendedores> TblVendedores { get; set; }
		public virtual DbSet<TblVendedoresTipo> TblVendedoresTipo { get; set; }
		public virtual DbSet<TblVentasPos> TblVentasPos { get; set; }
		public virtual DbSet<TblVentasPosDetalle> TblVentasPosDetalle { get; set; }
		public virtual DbSet<TblVersiones> TblVersiones { get; set; }
		public virtual DbSet<TblVinculados> TblVinculados { get; set; }
		public virtual DbSet<TblVotaciones> TblVotaciones { get; set; }
		public virtual DbSet<TblVotacionesDetalle> TblVotacionesDetalle { get; set; }
		public virtual DbSet<TblWap> TblWap { get; set; }
		public virtual DbSet<TblZonas> TblZonas { get; set; }
		public virtual DbSet<TmpAcumulados> TmpAcumulados { get; set; }
		public virtual DbSet<TmpCarteraEnvio> TmpCarteraEnvio { get; set; }
		public virtual DbSet<TmPConActivos> TmPConActivos { get; set; }
		public virtual DbSet<TmpConsaldo> TmpConsaldo { get; set; }
		public virtual DbSet<TmpExtracto> TmpExtracto { get; set; }
		public virtual DbSet<TmpInforme> TmpInforme { get; set; }
		public virtual DbSet<TmpInforme1> TmpInforme1 { get; set; }
		public virtual DbSet<TmpInforme2> TmpInforme2 { get; set; }
		public virtual DbSet<TMPLiquidacionEmpleados> TMPLiquidacionEmpleados { get; set; }
		public virtual DbSet<TmpMovCaja> TmpMovCaja { get; set; }
		public virtual DbSet<TmpProductos> TmpProductos { get; set; }
		public virtual DbSet<TmpRotacionInventario> TmpRotacionInventario { get; set; }
		public virtual DbSet<TmpVacacionesMasiva> TmpVacacionesMasiva { get; set; }
		public virtual DbSet<cdr> cdr { get; set; }
		public virtual DbSet<dtproperties> dtproperties { get; set; }
		public virtual DbSet<QryFactor> QryFactor { get; set; }
		public virtual DbSet<TmpSp_Cartera> TmpSp_Cartera { get; set; }
		public virtual DbSet<TmpTemporal> TmpTemporal { get; set; }

		protected override void OnModelCreating(DbModelBuilder modelBuilder)
		{
			modelBuilder.Entity<DblParametrosContabilidad>()
				.Property(e => e.StrLinea)
				.IsUnicode(false);

			modelBuilder.Entity<DblParametrosContabilidad>()
				.Property(e => e.IntValor)
				.IsUnicode(false);

			modelBuilder.Entity<DblParametrosContabilidad>()
				.Property(e => e.IntPorcentaje)
				.HasPrecision(17, 5);

			modelBuilder.Entity<DblParametrosContabilidad>()
				.Property(e => e.StrCuenta)
				.IsUnicode(false);

			modelBuilder.Entity<DblParametrosContabilidad>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<DblParametrosContabilidad>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<DblParametrosContabilidad>()
				.Property(e => e.StrSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<DblParametrosContabilidad>()
				.Property(e => e.StrComprobante)
				.IsUnicode(false);

			modelBuilder.Entity<DblParametrosContabilidad>()
				.Property(e => e.StrDocumento)
				.IsUnicode(false);

			modelBuilder.Entity<DblParametrosContabilidad>()
				.Property(e => e.StrDocRef)
				.IsUnicode(false);

			modelBuilder.Entity<DblParametrosContabilidad>()
				.Property(e => e.StrNit)
				.IsUnicode(false);

			modelBuilder.Entity<DblParametrosContabilidad>()
				.Property(e => e.StrAgrupar)
				.IsUnicode(false);

			modelBuilder.Entity<DblParametrosContabilidad>()
				.Property(e => e.StrDetalle)
				.IsUnicode(false);

			modelBuilder.Entity<DblParametrosContabilidad>()
				.Property(e => e.IntBase)
				.IsUnicode(false);

			modelBuilder.Entity<DblParametrosContabilidad>()
				.Property(e => e.StrVendedor)
				.IsUnicode(false);

			modelBuilder.Entity<DblParametrosContabilidad>()
				.Property(e => e.StrIva)
				.IsUnicode(false);

			modelBuilder.Entity<DblParametrosContabilidad>()
				.Property(e => e.StrCartera)
				.IsUnicode(false);

			modelBuilder.Entity<DblParametrosContabilidad>()
				.Property(e => e.StrFPago)
				.IsUnicode(false);

			modelBuilder.Entity<DblParametrosContabilidad>()
				.Property(e => e.IntBase2)
				.IsUnicode(false);

			modelBuilder.Entity<DblTiposLiquidacionNom>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<DblTransaccionTipoTercero>()
				.Property(e => e.StrTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<DblTransaccionTipoTercero>()
				.Property(e => e.StrTipoTercero)
				.IsUnicode(false);

			modelBuilder.Entity<DSysAudit>()
				.Property(e => e.Tipo)
				.IsUnicode(false);

			modelBuilder.Entity<DSysAudit>()
				.Property(e => e.Tabla)
				.IsUnicode(false);

			modelBuilder.Entity<DSysAudit>()
				.Property(e => e.CampoClave)
				.IsUnicode(false);

			modelBuilder.Entity<DSysAudit>()
				.Property(e => e.ValorClave)
				.IsUnicode(false);

			modelBuilder.Entity<DSysAudit>()
				.Property(e => e.Campo)
				.IsUnicode(false);

			modelBuilder.Entity<DSysAudit>()
				.Property(e => e.VrAnt)
				.IsUnicode(false);

			modelBuilder.Entity<DSysAudit>()
				.Property(e => e.VrNuevo)
				.IsUnicode(false);

			modelBuilder.Entity<DSysAudit>()
				.Property(e => e.Usuario)
				.IsUnicode(false);

			modelBuilder.Entity<DSysAudit>()
				.Property(e => e.Aplicacion)
				.IsUnicode(false);

			modelBuilder.Entity<DSysAudit>()
				.Property(e => e.Maquina)
				.IsUnicode(false);

			modelBuilder.Entity<DTblIntereses>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<DTblIntereses>()
				.Property(e => e.StrVendedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblAcciones>()
				.Property(e => e.IntTipoAccion)
				.IsFixedLength();

			modelBuilder.Entity<TblAcciones>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblActividadEco>()
				.Property(e => e.StrIdActividadEco)
				.IsUnicode(false);

			modelBuilder.Entity<TblActividadEco>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblActividadEco>()
				.Property(e => e.Borrar)
				.IsFixedLength();

			modelBuilder.Entity<TblActividadEco>()
				.Property(e => e.DIntTarCree)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblActividadEco>()
				.HasMany(e => e.TblActividadEcoTercero)
				.WithRequired(e => e.TblActividadEco)
				.HasForeignKey(e => e.StrActividad)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblActividadEco>()
				.HasMany(e => e.TblTerceros)
				.WithOptional(e => e.TblActividadEco)
				.HasForeignKey(e => e.StrActividadEco);

			modelBuilder.Entity<TblActividadEcoTercero>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblActividadEcoTercero>()
				.Property(e => e.StrActividad)
				.IsUnicode(false);

			modelBuilder.Entity<TblActividades>()
				.Property(e => e.StrIdActividad)
				.IsUnicode(false);

			modelBuilder.Entity<TblActividades>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblActividadTipoEvento>()
				.Property(e => e.StrTipoEvento)
				.IsUnicode(false);

			modelBuilder.Entity<TblActividadTipoEvento>()
				.Property(e => e.StrActividad)
				.IsUnicode(false);

			modelBuilder.Entity<TblActParametro1>()
				.Property(e => e.StrIdParametro1)
				.IsUnicode(false);

			modelBuilder.Entity<TblActParametro1>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblActParametro1>()
				.HasMany(e => e.TblConActivos)
				.WithRequired(e => e.TblActParametro1)
				.HasForeignKey(e => e.StrParametro1)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblAcumulado>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblAcumulado>()
				.Property(e => e.IntDiasLaborados)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAcumulado>()
				.Property(e => e.intValor1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAcumulado>()
				.Property(e => e.intValor2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAcumulado>()
				.Property(e => e.intValor3)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAcumulado>()
				.Property(e => e.intValor4)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAcumulado>()
				.Property(e => e.intValor5)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAcumulado>()
				.Property(e => e.intValor6)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAcumulado>()
				.Property(e => e.intValor7)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAcumulado>()
				.Property(e => e.intValor8)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAcumulado>()
				.Property(e => e.intValor9)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAcumulado>()
				.Property(e => e.intValor10)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAcumulado>()
				.Property(e => e.intValorW)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAgendaEstados>()
				.Property(e => e.StrIdArea)
				.IsUnicode(false);

			modelBuilder.Entity<TblAgendaEstados>()
				.Property(e => e.StrNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblAnos>()
				.Property(e => e.IntUvt)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAnos>()
				.Property(e => e.IntValPensionE)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAnos>()
				.Property(e => e.IntValSaludE)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAnos>()
				.Property(e => e.IntValSalud)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAnos>()
				.Property(e => e.IntValPension)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAnos>()
				.Property(e => e.IntValCC)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAnos>()
				.Property(e => e.IntValICBF)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAnos>()
				.Property(e => e.IntValSena)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAnos>()
				.Property(e => e.IntValEsap)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAnos>()
				.Property(e => e.IntValMinE)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAnos>()
				.Property(e => e.Borrar)
				.IsUnicode(false);

			modelBuilder.Entity<TblAnos>()
				.Property(e => e.IntIpc1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAplicativos>()
				.Property(e => e.StrCod)
				.IsUnicode(false);

			modelBuilder.Entity<TblAplicativos>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblAplicativos>()
				.Property(e => e.IntAplicativo)
				.IsUnicode(false);

			modelBuilder.Entity<TblAplicativos>()
				.Property(e => e.StrReferencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblAplicativos>()
				.Property(e => e.StrIp)
				.IsUnicode(false);

			modelBuilder.Entity<TblAplicativos>()
				.Property(e => e.StrSerial)
				.IsUnicode(false);

			modelBuilder.Entity<TblAplicativos>()
				.Property(e => e.StrObservacionVerificacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblAplicativos>()
				.Property(e => e.Borrar)
				.IsFixedLength();

			modelBuilder.Entity<TblAplicativos>()
				.Property(e => e.StrDP1)
				.IsUnicode(false);

			modelBuilder.Entity<TblAplicativos>()
				.Property(e => e.StrDPS1)
				.IsUnicode(false);

			modelBuilder.Entity<TblAplicativos>()
				.Property(e => e.StrTerceroDP1)
				.IsUnicode(false);

			modelBuilder.Entity<TblAplicativos>()
				.Property(e => e.StrTerceroDPS1)
				.IsUnicode(false);

			modelBuilder.Entity<TblAplicativos>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblAplicativos>()
				.Property(e => e.StrIpWeb)
				.IsUnicode(false);

			modelBuilder.Entity<TblAplicativos>()
				.HasMany(e => e.TblAplicativosActualizacion)
				.WithRequired(e => e.TblAplicativos)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblAplicativos>()
				.HasMany(e => e.TblEstacionesLic)
				.WithOptional(e => e.TblAplicativos)
				.WillCascadeOnDelete();

			modelBuilder.Entity<TblAplicativosActualizacion>()
				.Property(e => e.StrVersion)
				.IsUnicode(false);

			modelBuilder.Entity<TblAplicativosServidores>()
				.Property(e => e.StrCodigoLicencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblAplicativosServidores>()
				.Property(e => e.StrIdCompania)
				.IsUnicode(false);

			modelBuilder.Entity<TblAplicativosServidores>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblAplicativosServidores>()
				.Property(e => e.StrServidor)
				.IsUnicode(false);

			modelBuilder.Entity<TblAplicativosServidores>()
				.Property(e => e.StrBaseDatos)
				.IsUnicode(false);

			modelBuilder.Entity<TblAplicativosServidores>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblAplicativosServidores>()
				.Property(e => e.StrClaveBd)
				.IsUnicode(false);

			modelBuilder.Entity<TblAplicativosServidores>()
				.Property(e => e.StrUsuarioBd)
				.IsUnicode(false);

			modelBuilder.Entity<TblAreas>()
				.Property(e => e.StrIdArea)
				.IsUnicode(false);

			modelBuilder.Entity<TblAreas>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblAreas>()
				.HasMany(e => e.TblAgendaEstados)
				.WithRequired(e => e.TblAreas)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblAsambleas>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblAsambleas>()
				.Property(e => e.IntQuorum)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAsambleas>()
				.Property(e => e.IntVotaciones)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAsambleas>()
				.Property(e => e.IntAsistentesT)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAsambleas>()
				.Property(e => e.IntVotosT)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAsambleas>()
				.Property(e => e.IntAsistentes)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAsambleas>()
				.Property(e => e.IntVotos)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblAsambleas>()
				.HasMany(e => e.TblAsambleasDetalle)
				.WithRequired(e => e.TblAsambleas)
				.HasForeignKey(e => e.DatFecha);

			modelBuilder.Entity<TblAsambleasDetalle>()
				.Property(e => e.StrLocal)
				.IsUnicode(false);

			modelBuilder.Entity<TblAsambleasDetalle>()
				.Property(e => e.StrAsistente)
				.IsUnicode(false);

			modelBuilder.Entity<TblAsambleasDetalle>()
				.Property(e => e.StrTipo)
				.IsUnicode(false);

			modelBuilder.Entity<TblAsambleasDetalle>()
				.Property(e => e.IntVotos)
				.HasPrecision(17, 8);

			modelBuilder.Entity<TblAsambleasDetalle>()
				.Property(e => e.DatLLegada)
				.IsUnicode(false);

			modelBuilder.Entity<TblAsambleasDetalle>()
				.Property(e => e.IntCoef)
				.HasPrecision(17, 8);

			modelBuilder.Entity<TblBalanzaRegistros>()
				.Property(e => e.IntBodega)
				.IsUnicode(false);

			modelBuilder.Entity<TblBalanzaRegistros>()
				.Property(e => e.StrEANDoc)
				.IsUnicode(false);

			modelBuilder.Entity<TblBalanzaRegistros>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblBalanzaRegistros>()
				.Property(e => e.IntCantidad)
				.HasPrecision(17, 8);

			modelBuilder.Entity<TblBancos>()
				.Property(e => e.StrIdBanco)
				.IsUnicode(false);

			modelBuilder.Entity<TblBancos>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblBancos>()
				.Property(e => e.StrCuentaNIIF)
				.IsUnicode(false);

			modelBuilder.Entity<TblBancos>()
				.Property(e => e.StrCuentaPCGA)
				.IsUnicode(false);

			modelBuilder.Entity<TblBancos>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblBancos>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblBancos>()
				.Property(e => e.StrSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblBancos>()
				.Property(e => e.StrNumCuenta)
				.IsUnicode(false);

			modelBuilder.Entity<TblBancos>()
				.Property(e => e.StrEntidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblBancos>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblBancos>()
				.Property(e => e.StrId1)
				.IsUnicode(false);

			modelBuilder.Entity<TblBancos>()
				.Property(e => e.StrOficina)
				.IsUnicode(false);

			modelBuilder.Entity<TblBancos>()
				.Property(e => e.StrComercioConfigId)
				.IsUnicode(false);

			modelBuilder.Entity<TblBancos>()
				.Property(e => e.StrComercioConfigDescrip)
				.IsUnicode(false);

			modelBuilder.Entity<TblBancos>()
				.HasMany(e => e.TblClases)
				.WithRequired(e => e.TblBancos)
				.HasForeignKey(e => e.StrIdBancoTCredito)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblBancos>()
				.HasMany(e => e.TblFormasdePago)
				.WithRequired(e => e.TblBancos)
				.HasForeignKey(e => e.StrIdBancoFPago)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblBancos>()
				.HasMany(e => e.TblForPagos)
				.WithRequired(e => e.TblBancos)
				.HasForeignKey(e => e.StrBanco)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblBancos>()
				.HasMany(e => e.TblNetos)
				.WithOptional(e => e.TblBancos)
				.HasForeignKey(e => e.StrBancoOr);

			modelBuilder.Entity<TblBancos>()
				.HasMany(e => e.TblRecaudos)
				.WithOptional(e => e.TblBancos)
				.HasForeignKey(e => e.StrBanco);

			modelBuilder.Entity<TblBancos>()
				.HasMany(e => e.TblSaldosBancos)
				.WithRequired(e => e.TblBancos)
				.HasForeignKey(e => e.StrBanco)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblBarrios>()
				.Property(e => e.StrIdBarrio)
				.IsUnicode(false);

			modelBuilder.Entity<TblBarrios>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblBarrios>()
				.HasMany(e => e.TblTerceros)
				.WithOptional(e => e.TblBarrios)
				.HasForeignKey(e => e.StrBarrio);

			modelBuilder.Entity<TblBodegas>()
				.Property(e => e.IntIdBodega)
				.IsUnicode(false);

			modelBuilder.Entity<TblBodegas>()
				.Property(e => e.StrBodega)
				.IsUnicode(false);

			modelBuilder.Entity<TblBodegas>()
				.Property(e => e.StrDireccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblBodegas>()
				.Property(e => e.StrTelefono)
				.IsUnicode(false);

			modelBuilder.Entity<TblBodegas>()
				.Property(e => e.StrResponsable)
				.IsUnicode(false);

			modelBuilder.Entity<TblBodegas>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblBodegas>()
				.Property(e => e.StrCiudad)
				.IsUnicode(false);

			modelBuilder.Entity<TblBodegas>()
				.HasMany(e => e.TblDetalleDocumentos)
				.WithRequired(e => e.TblBodegas)
				.HasForeignKey(e => e.IntBodega)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblBodegas>()
				.HasMany(e => e.TblDocumentos)
				.WithRequired(e => e.TblBodegas)
				.HasForeignKey(e => e.IntBodegaDes)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblBodegas>()
				.HasMany(e => e.TblFisico)
				.WithRequired(e => e.TblBodegas)
				.HasForeignKey(e => e.IntBodega);

			modelBuilder.Entity<TblBodegas>()
				.HasMany(e => e.TblMaximoMinimo)
				.WithRequired(e => e.TblBodegas)
				.HasForeignKey(e => e.IntBodega);

			modelBuilder.Entity<TblCajas>()
				.Property(e => e.StrIdCaja)
				.IsUnicode(false);

			modelBuilder.Entity<TblCajas>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblCajas>()
				.Property(e => e.IntValorTope)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TblCajas>()
				.Property(e => e.IntBase)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCajas>()
				.Property(e => e.IntVentas)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCajas>()
				.Property(e => e.IntRecaudos)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCajas>()
				.Property(e => e.IntRetiros)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCajas>()
				.Property(e => e.IntSaldo)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCajas>()
				.Property(e => e.StrIdUsuarioA)
				.IsUnicode(false);

			modelBuilder.Entity<TblCajas>()
				.Property(e => e.StrIdUsuarioC)
				.IsUnicode(false);

			modelBuilder.Entity<TblCajas>()
				.Property(e => e.StrIdUsuarioO)
				.IsUnicode(false);

			modelBuilder.Entity<TblCalendarioAdm>()
				.Property(e => e.IntCambio)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCalendarioAdm>()
				.Property(e => e.IntPaaG)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCalendarioAdm>()
				.Property(e => e.IntTasa)
				.HasPrecision(17, 6);

			modelBuilder.Entity<TblCalendarioAdm>()
				.Property(e => e.StrTexto1)
				.IsUnicode(false);

			modelBuilder.Entity<TblCalendarioAdm>()
				.Property(e => e.StrTexto2)
				.IsUnicode(false);

			modelBuilder.Entity<TblCalendarioAdm>()
				.HasMany(e => e.TblConDocumentos)
				.WithRequired(e => e.TblCalendarioAdm)
				.HasForeignKey(e => new { e.IntAno, e.IntPeriodo })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblCalendarioAdm>()
				.HasMany(e => e.TblDocPagos)
				.WithRequired(e => e.TblCalendarioAdm)
				.HasForeignKey(e => new { e.IntAno, e.IntPeriodo })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblCalendarioAdm>()
				.HasMany(e => e.TblDocumentos)
				.WithRequired(e => e.TblCalendarioAdm)
				.HasForeignKey(e => new { e.IntAno, e.IntPeriodo })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblCalendarioAdm>()
				.HasMany(e => e.TblFisico)
				.WithRequired(e => e.TblCalendarioAdm)
				.HasForeignKey(e => new { e.IntAno, e.IntPeriodo });

			modelBuilder.Entity<TblCalendarioAdm>()
				.HasMany(e => e.TblSaldosBancos)
				.WithRequired(e => e.TblCalendarioAdm)
				.HasForeignKey(e => new { e.IntAno, e.IntPeriodo })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblCalendarioAdm>()
				.HasMany(e => e.TblVariablesDetalle)
				.WithRequired(e => e.TblCalendarioAdm)
				.HasForeignKey(e => new { e.IntAno, e.IntPeriodo })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblCalendarioNom>()
				.Property(e => e.StrTexto1)
				.IsUnicode(false);

			modelBuilder.Entity<TblCalendarioNom>()
				.Property(e => e.StrTexto2)
				.IsUnicode(false);

			modelBuilder.Entity<TblCalendarioNom>()
				.HasMany(e => e.TblDeducciones)
				.WithRequired(e => e.TblCalendarioNom)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntAno, e.IntPeriodo })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblCalendarioNom>()
				.HasMany(e => e.TblLiquidacion)
				.WithRequired(e => e.TblCalendarioNom)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntAno, e.IntPeriodo })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblCalendarioNom>()
				.HasMany(e => e.TblNetos)
				.WithRequired(e => e.TblCalendarioNom)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntAno, e.IntPeriodo })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblCalendarioNom>()
				.HasMany(e => e.TblNovedadesG)
				.WithRequired(e => e.TblCalendarioNom)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntAno, e.IntPeriodo })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblCalendarioNom>()
				.HasMany(e => e.TblNovedadesP)
				.WithRequired(e => e.TblCalendarioNom)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntAno, e.IntPeriodo })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblCalendarioNom>()
				.HasMany(e => e.TblPagosEmpleado)
				.WithRequired(e => e.TblCalendarioNom)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntAno, e.IntPeriodo })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblCalendarioNom>()
				.HasMany(e => e.TblSaldosNom)
				.WithRequired(e => e.TblCalendarioNom)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntAno, e.IntPeriodo })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblCambioMonedas>()
				.Property(e => e.StrMoneda)
				.IsUnicode(false);

			modelBuilder.Entity<TblCambioMonedas>()
				.Property(e => e.IntCambio)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCambioTurno>()
				.Property(e => e.StrCaja)
				.IsUnicode(false);

			modelBuilder.Entity<TblCambioTurno>()
				.Property(e => e.StrDispensador)
				.IsUnicode(false);

			modelBuilder.Entity<TblCambioTurno>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblCambioTurno>()
				.Property(e => e.StrVendedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblCambioTurno>()
				.Property(e => e.IntInicial)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCambioTurno>()
				.Property(e => e.IntFinal)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCambioTurno>()
				.Property(e => e.IntCalibracion)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCambioTurno>()
				.Property(e => e.IntCantidad)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCambioTurno>()
				.Property(e => e.IntVrUnitario)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCambioTurno>()
				.Property(e => e.IntVrTotal)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCampos>()
				.Property(e => e.StrCampo)
				.IsUnicode(false);

			modelBuilder.Entity<TblCampos>()
				.Property(e => e.StrTabla)
				.IsUnicode(false);

			modelBuilder.Entity<TblCampos>()
				.Property(e => e.StrTexto)
				.IsUnicode(false);

			modelBuilder.Entity<TblCaracteristicas>()
				.Property(e => e.StrLinea)
				.IsUnicode(false);

			modelBuilder.Entity<TblCaracteristicas>()
				.Property(e => e.StrIdCaracteristica)
				.IsUnicode(false);

			modelBuilder.Entity<TblCaracteristicas>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblCargoProfesion>()
				.Property(e => e.StrCargo)
				.IsUnicode(false);

			modelBuilder.Entity<TblCargoProfesion>()
				.Property(e => e.IntProfesion)
				.IsUnicode(false);

			modelBuilder.Entity<TblCargos>()
				.Property(e => e.StrIdCargo)
				.IsUnicode(false);

			modelBuilder.Entity<TblCargos>()
				.Property(e => e.StrNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblCargos>()
				.Property(e => e.TxtFunciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblCargos>()
				.Property(e => e.TxtPerfil)
				.IsUnicode(false);

			modelBuilder.Entity<TblCargos>()
				.HasMany(e => e.TblCargoProfesion)
				.WithRequired(e => e.TblCargos)
				.HasForeignKey(e => e.StrCargo);

			modelBuilder.Entity<TblCargos>()
				.HasMany(e => e.TblContactosCargo)
				.WithRequired(e => e.TblCargos)
				.HasForeignKey(e => e.StrCargo)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblCargos>()
				.HasMany(e => e.TblEmpleados)
				.WithOptional(e => e.TblCargos)
				.HasForeignKey(e => e.StrCargo);

			modelBuilder.Entity<TblCartera>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblCartera>()
				.Property(e => e.IntCuota)
				.IsUnicode(false);

			modelBuilder.Entity<TblCartera>()
				.Property(e => e.StrGrupo)
				.IsUnicode(false);

			modelBuilder.Entity<TblCartera>()
				.Property(e => e.StrTipoCartera)
				.IsUnicode(false);

			modelBuilder.Entity<TblCartera>()
				.Property(e => e.IntValorDocumento)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCartera>()
				.Property(e => e.IntValorInicial)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCartera>()
				.Property(e => e.IntIntereses)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCartera>()
				.Property(e => e.StrPrefijo)
				.IsUnicode(false);

			modelBuilder.Entity<TblCategoriaPuntos>()
				.Property(e => e.StrIdCategoriaPuntos)
				.IsUnicode(false);

			modelBuilder.Entity<TblCategoriaPuntos>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblCategoriasEmpl>()
				.Property(e => e.StrIdCategoria)
				.IsUnicode(false);

			modelBuilder.Entity<TblCategoriasEmpl>()
				.Property(e => e.StrNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblCategoriasEmpl>()
				.Property(e => e.IntSalario)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCategoriasProd>()
				.Property(e => e.StrIdCategoria)
				.IsUnicode(false);

			modelBuilder.Entity<TblCategoriasProd>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblCategoriasProd>()
				.Property(e => e.StrIdCategoriaPadre)
				.IsUnicode(false);

			modelBuilder.Entity<TblCategoriasProd>()
				.HasMany(e => e.TblProductosXCategoria)
				.WithRequired(e => e.TblCategoriasProd)
				.HasForeignKey(e => e.StrCategoria);

			modelBuilder.Entity<TblCausas>()
				.Property(e => e.StrIdCausa)
				.IsUnicode(false);

			modelBuilder.Entity<TblCausas>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblCausas>()
				.HasMany(e => e.TblEventos)
				.WithOptional(e => e.TblCausas)
				.HasForeignKey(e => e.StrCausa);

			modelBuilder.Entity<TblCausas>()
				.HasMany(e => e.TblOportunidades)
				.WithOptional(e => e.TblCausas)
				.HasForeignKey(e => e.Causa);

			modelBuilder.Entity<TblCCosto>()
				.Property(e => e.StrIdCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblCCosto>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblCCosto>()
				.Property(e => e.StrGrupo)
				.IsUnicode(false);

			modelBuilder.Entity<TblCCosto>()
				.HasMany(e => e.TblConDetalleDocumentos)
				.WithRequired(e => e.TblCCosto)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrCCosto })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblCCosto>()
				.HasMany(e => e.TblDetalleDocumentos)
				.WithRequired(e => e.TblCCosto)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrCCosto })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblCCosto>()
				.HasMany(e => e.TblDetalleDocumentosGastos)
				.WithRequired(e => e.TblCCosto)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrCcosto })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblCCosto>()
				.HasMany(e => e.TblDetallePagos)
				.WithOptional(e => e.TblCCosto)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrCCosto });

			modelBuilder.Entity<TblCCosto>()
				.HasMany(e => e.TblDocumentos)
				.WithRequired(e => e.TblCCosto)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrCCosto })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblCCosto>()
				.HasMany(e => e.TblEmpleados)
				.WithOptional(e => e.TblCCosto)
				.HasForeignKey(e => new { e.IntEmpresaE, e.StrCCosto });

			modelBuilder.Entity<TblCCosto>()
				.HasMany(e => e.TblPresupuesto)
				.WithRequired(e => e.TblCCosto)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrCCosto })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblCCosto>()
				.HasMany(e => e.TblVariablesDetalle)
				.WithRequired(e => e.TblCCosto)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrCcosto })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblCertificadosRet>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblCertificadosRet>()
				.Property(e => e.StrCuenta)
				.IsUnicode(false);

			modelBuilder.Entity<TblCertificadosRet>()
				.Property(e => e.IntValorRet)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCertificadosRet>()
				.Property(e => e.IntValorCer)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCertificadosRet>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblCertificadosRetW>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblCertificadosRetW>()
				.Property(e => e.StrCuenta)
				.IsUnicode(false);

			modelBuilder.Entity<TblCertificadosRetW>()
				.Property(e => e.IntValorRet)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCesantiasAno>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblCesantiasAno>()
				.Property(e => e.IntDiasLab)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCesantiasAno>()
				.Property(e => e.IntDiasPag)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCesantiasAno>()
				.Property(e => e.IntSalario)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCesantiasAno>()
				.Property(e => e.intValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCesantiasAno>()
				.Property(e => e.IntIntereses)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCesantiasAno>()
				.Property(e => e.IntPago)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCesantiasAno>()
				.Property(e => e.intCesantiasAnt)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCesantiasAno>()
				.Property(e => e.IntInteresesAnt)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCesantiasAnt>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblCesantiasAnt>()
				.Property(e => e.IntDias)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCesantiasAnt>()
				.Property(e => e.intValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCesantiasAnt>()
				.Property(e => e.IntIntereses)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCitas>()
				.Property(e => e.StrUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblCitas>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblCitas>()
				.Property(e => e.StrVinculado)
				.IsUnicode(false);

			modelBuilder.Entity<TblCitas>()
				.Property(e => e.Oportunidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblCitas>()
				.Property(e => e.StrActividad)
				.IsUnicode(false);

			modelBuilder.Entity<TblCitas>()
				.Property(e => e.StrParametro1)
				.IsUnicode(false);

			modelBuilder.Entity<TblCitas>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblCitas>()
				.Property(e => e.StrUsuarioCreo)
				.IsUnicode(false);

			modelBuilder.Entity<TblCitas>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblCiudades>()
				.Property(e => e.StrIdCiudad)
				.IsUnicode(false);

			modelBuilder.Entity<TblCiudades>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblCiudades>()
				.Property(e => e.StrZona)
				.IsUnicode(false);

			modelBuilder.Entity<TblCiudades>()
				.Property(e => e.StrDivipola)
				.IsUnicode(false);

			modelBuilder.Entity<TblCiudades>()
				.Property(e => e.StrMunicipio)
				.IsUnicode(false);

			modelBuilder.Entity<TblCiudades>()
				.Property(e => e.StrDepartamento)
				.IsUnicode(false);

			modelBuilder.Entity<TblCiudades>()
				.Property(e => e.StrPais)
				.IsUnicode(false);

			modelBuilder.Entity<TblCiudades>()
				.Property(e => e.StrCodigoPaisIso)
				.IsUnicode(false);

			modelBuilder.Entity<TblCiudades>()
				.Property(e => e.StrCentroPoblado)
				.IsUnicode(false);

			modelBuilder.Entity<TblCiudades>()
				.HasMany(e => e.TblBodegas)
				.WithOptional(e => e.TblCiudades)
				.HasForeignKey(e => e.StrCiudad);

			modelBuilder.Entity<TblCiudades>()
				.HasMany(e => e.TblContactos)
				.WithOptional(e => e.TblCiudades)
				.HasForeignKey(e => e.StrCiudad);

			modelBuilder.Entity<TblCiudades>()
				.HasMany(e => e.TblEmpleados)
				.WithOptional(e => e.TblCiudades)
				.HasForeignKey(e => e.StrCiudadDoc);

			modelBuilder.Entity<TblCiudades>()
				.HasMany(e => e.TblFletes)
				.WithRequired(e => e.TblCiudades)
				.HasForeignKey(e => e.StrCiudad)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblCiudades>()
				.HasMany(e => e.TblTerceros)
				.WithOptional(e => e.TblCiudades)
				.HasForeignKey(e => e.StrCiudad);

			modelBuilder.Entity<TblClases>()
				.Property(e => e.StrIdClase)
				.IsUnicode(false);

			modelBuilder.Entity<TblClases>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblClases>()
				.Property(e => e.StrConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblClases>()
				.Property(e => e.StrCuentaNIIF)
				.IsUnicode(false);

			modelBuilder.Entity<TblClases>()
				.Property(e => e.StrCuentaPCGA)
				.IsUnicode(false);

			modelBuilder.Entity<TblClases>()
				.Property(e => e.StrIdBanco)
				.IsUnicode(false);

			modelBuilder.Entity<TblClases>()
				.Property(e => e.StrIdBancoTCredito)
				.IsUnicode(false);

			modelBuilder.Entity<TblClases>()
				.HasMany(e => e.TblDocumentos)
				.WithRequired(e => e.TblClases)
				.HasForeignKey(e => e.StrClase)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblClases>()
				.HasMany(e => e.TblProductos)
				.WithOptional(e => e.TblClases)
				.HasForeignKey(e => e.StrClase);

			modelBuilder.Entity<TblClasesDoc>()
				.Property(e => e.StrIdClaseDoc)
				.IsUnicode(false);

			modelBuilder.Entity<TblClasesDoc>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblColores>()
				.Property(e => e.StrIdColor)
				.IsUnicode(false);

			modelBuilder.Entity<TblColores>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblComisiones>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblComisiones>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblComisiones>()
				.Property(e => e.IntTipoRecibo)
				.IsUnicode(false);

			modelBuilder.Entity<TblComisiones>()
				.Property(e => e.StrVendedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblComisiones>()
				.Property(e => e.StrTipo)
				.IsUnicode(false);

			modelBuilder.Entity<TblComisiones>()
				.Property(e => e.IntCantRecaudos)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblComisiones>()
				.Property(e => e.IntValorRecaudos)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblComisiones>()
				.Property(e => e.IntVrDocumento)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblComisiones>()
				.Property(e => e.IntPorComisionRecaudos)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblComisiones>()
				.Property(e => e.IntComisionRecaudos)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblComisiones>()
				.Property(e => e.IntVrPago1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblComisiones>()
				.Property(e => e.IntCantVentas)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblComisiones>()
				.Property(e => e.IntValorVentas)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblComisiones>()
				.Property(e => e.IntPorComisionVentas)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblComisiones>()
				.Property(e => e.IntComisionVentas)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblComisiones>()
				.Property(e => e.IntParticipa)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblComisiones>()
				.Property(e => e.IntDescuentos)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblComisiones>()
				.Property(e => e.IntPorIva)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblComparativo>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblComparativo>()
				.Property(e => e.IntValorU1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblComparativo>()
				.Property(e => e.IntValorU2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblComparativo>()
				.Property(e => e.IntValorU3)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblCompetidores>()
				.Property(e => e.IdCompetidor)
				.IsUnicode(false);

			modelBuilder.Entity<TblCompetidores>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblComprobantes>()
				.Property(e => e.StrIdComprobante)
				.IsUnicode(false);

			modelBuilder.Entity<TblComprobantes>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblComprobantes>()
				.Property(e => e.IntRegistros)
				.IsUnicode(false);

			modelBuilder.Entity<TblComprobantes>()
				.HasMany(e => e.TblConDocumentos)
				.WithRequired(e => e.TblComprobantes)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrComprobante })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.StrIdActivo)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.StrActivoPpal)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.StrGrupo)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.StrSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.StrSerie)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.StrResponsable)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.StrGarantia)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.StrPignoracion)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.StrCuentaActivo)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.StrCuentaDep)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.StrCuentaGasto)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.IntVrDepreciacion)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.IntVrDepPeriodo)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.IntVrPorDepreciar)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.StrCuentaActivoNiif)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.StrCuentaDepNiif)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.StrCuentaGastoNiif)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.StrCuentaDesmantelamientoNiif)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.StrCuentaDesmantelamientoGastoNiif)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.IntVariableNiif)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.IntValorNiif)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.IntVrDepreciacionNiif)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.IntVrDepPeriodoNiif)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.IntVrPorDepreciarNiif)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.IntVrResidualNiif)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.IntVrDesmantelamientoNiif)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.StrParametro1)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.StrUbicacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivos>()
				.Property(e => e.IntVrResidual)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblConActivos>()
				.HasMany(e => e.TblConDetalleDocumentos)
				.WithRequired(e => e.TblConActivos)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrActivo })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblConActivosSeguros>()
				.Property(e => e.StrActivo)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivosSeguros>()
				.Property(e => e.StrPoliza)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivosSeguros>()
				.Property(e => e.StrAsegurador)
				.IsUnicode(false);

			modelBuilder.Entity<TblConActivosSeguros>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblConAdm>()
				.Property(e => e.StrCuenta)
				.IsUnicode(false);

			modelBuilder.Entity<TblConAdm>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblConAdm>()
				.Property(e => e.StrReferencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblConAdm>()
				.Property(e => e.IntSaldoC)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblConAdm>()
				.Property(e => e.IntSaldoA)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblConAdm>()
				.Property(e => e.IntDiferencia)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblConceptoEmpleado>()
				.Property(e => e.StrConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblConceptoEmpleado>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblConceptosDocAdicionalDIAN>()
				.Property(e => e.StrIdCodigo)
				.IsUnicode(false);

			modelBuilder.Entity<TblConceptosDocAdicionalDIAN>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblConceptosDocAdicionalDIAN>()
				.HasMany(e => e.TblDocumentos)
				.WithOptional(e => e.TblConceptosDocAdicionalDIAN)
				.HasForeignKey(e => e.StrConceptoDocAdicional);

			modelBuilder.Entity<TblConceptosNom>()
				.Property(e => e.StrIdConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblConceptosNom>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblConceptosNom>()
				.Property(e => e.IntRecargo)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblConceptosNom>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblConceptosNom>()
				.Property(e => e.IntRecargoFestivo)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblConceptosNom>()
				.Property(e => e.StrConceptoDed)
				.IsUnicode(false);

			modelBuilder.Entity<TblConceptosNom>()
				.Property(e => e.StrUnidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblConceptosNom>()
				.Property(e => e.StrGrupoUGPP)
				.IsUnicode(false);

			modelBuilder.Entity<TblConceptosNom>()
				.Property(e => e.StrPeriodicidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblConceptosNom>()
				.Property(e => e.StrDescripcionPago)
				.IsUnicode(false);

			modelBuilder.Entity<TblConceptosNom>()
				.Property(e => e.StrBeneficiarioPago)
				.IsUnicode(false);

			modelBuilder.Entity<TblConceptosNom>()
				.Property(e => e.IntPorcentajeBase)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblConceptosNom>()
				.Property(e => e.IntPorBaseParaFiscales)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblConceptosNom>()
				.Property(e => e.StrCodigoDian)
				.IsUnicode(false);

			modelBuilder.Entity<TblConceptosNom>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblConceptosNom>()
				.HasMany(e => e.TblConceptoEmpleado)
				.WithRequired(e => e.TblConceptosNom)
				.HasForeignKey(e => e.StrConcepto)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblConceptosNom>()
				.HasMany(e => e.TblLiqConceptos)
				.WithRequired(e => e.TblConceptosNom)
				.HasForeignKey(e => e.StrConceptoPPal)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblConceptosNom>()
				.HasMany(e => e.TblLiquidacion)
				.WithRequired(e => e.TblConceptosNom)
				.HasForeignKey(e => e.StrConcepto)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblConceptosNom>()
				.HasMany(e => e.TblNoLiquidables)
				.WithRequired(e => e.TblConceptosNom)
				.HasForeignKey(e => e.StrConcepto)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblConceptosNom>()
				.HasMany(e => e.TblNovedadesG)
				.WithRequired(e => e.TblConceptosNom)
				.HasForeignKey(e => e.StrConcepto)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblConceptosNom>()
				.HasMany(e => e.TblNovedadesP)
				.WithRequired(e => e.TblConceptosNom)
				.HasForeignKey(e => e.StrConcepto)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblConceptosNom>()
				.HasMany(e => e.TblNovedadesTurnoG)
				.WithRequired(e => e.TblConceptosNom)
				.HasForeignKey(e => e.StrConcepto)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblConceptosNom>()
				.HasMany(e => e.TblNovedadesTurnoP)
				.WithRequired(e => e.TblConceptosNom)
				.HasForeignKey(e => e.StrConcepto)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblConceptosNom>()
				.HasMany(e => e.TblSaldosNom)
				.WithRequired(e => e.TblConceptosNom)
				.HasForeignKey(e => e.StrConcepto)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblConceptosNomDIAN>()
				.Property(e => e.StrIdCodigoDian)
				.IsUnicode(false);

			modelBuilder.Entity<TblConceptosNomDIAN>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblConceptosPago>()
				.Property(e => e.StrIdConceptoPago)
				.IsUnicode(false);

			modelBuilder.Entity<TblConceptosPago>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblConceptosPago>()
				.Property(e => e.StrCuentaNIIF)
				.IsUnicode(false);

			modelBuilder.Entity<TblConceptosPago>()
				.Property(e => e.StrCuentaPCGA)
				.IsUnicode(false);

			modelBuilder.Entity<TblConceptosPago>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblConceptosPago>()
				.HasMany(e => e.TblDetallePagos)
				.WithOptional(e => e.TblConceptosPago)
				.HasForeignKey(e => e.StrConcepto);

			modelBuilder.Entity<TblConDetalleDocumentos>()
				.Property(e => e.StrComprobante)
				.IsUnicode(false);

			modelBuilder.Entity<TblConDetalleDocumentos>()
				.Property(e => e.StrCuentaPCGA)
				.IsUnicode(false);

			modelBuilder.Entity<TblConDetalleDocumentos>()
				.Property(e => e.StrCuentaNIIF)
				.IsUnicode(false);

			modelBuilder.Entity<TblConDetalleDocumentos>()
				.Property(e => e.StrReferencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblConDetalleDocumentos>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblConDetalleDocumentos>()
				.Property(e => e.StrTercero2)
				.IsUnicode(false);

			modelBuilder.Entity<TblConDetalleDocumentos>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblConDetalleDocumentos>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblConDetalleDocumentos>()
				.Property(e => e.StrSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblConDetalleDocumentos>()
				.Property(e => e.StrActivo)
				.IsUnicode(false);

			modelBuilder.Entity<TblConDetalleDocumentos>()
				.Property(e => e.StrDetalle)
				.IsUnicode(false);

			modelBuilder.Entity<TblConDetalleDocumentos>()
				.Property(e => e.IntSaldoAnt)
				.HasPrecision(20, 5);

			modelBuilder.Entity<TblConDetalleDocumentos>()
				.Property(e => e.IntDebito)
				.HasPrecision(20, 5);

			modelBuilder.Entity<TblConDetalleDocumentos>()
				.Property(e => e.IntCredito)
				.HasPrecision(20, 5);

			modelBuilder.Entity<TblConDetalleDocumentos>()
				.Property(e => e.IntBase)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblConDetalleDocumentos>()
				.Property(e => e.IntBase2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblConDocumentos>()
				.Property(e => e.StrComprobante)
				.IsUnicode(false);

			modelBuilder.Entity<TblConDocumentos>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblConDocumentos>()
				.HasMany(e => e.TblConDetalleDocumentos)
				.WithRequired(e => e.TblConDocumentos)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrComprobante, e.IntDocumento });

			modelBuilder.Entity<TblConGrupos>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblConsignacion>()
				.Property(e => e.StrUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblConsignacion>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblConsignacion>()
				.Property(e => e.StrNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblConsignacion>()
				.Property(e => e.StrEntidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblConsignacion>()
				.Property(e => e.StrCuenta)
				.IsUnicode(false);

			modelBuilder.Entity<TblConsignacion>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblConsignacion>()
				.Property(e => e.StrDocumento)
				.IsUnicode(false);

			modelBuilder.Entity<TblConsignacion>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblConsignacion>()
				.Property(e => e.StrTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblConsignacion>()
				.Property(e => e.StrArchivo)
				.IsUnicode(false);

			modelBuilder.Entity<TblConsultas>()
				.Property(e => e.StrIdConsulta)
				.IsUnicode(false);

			modelBuilder.Entity<TblConsultas>()
				.Property(e => e.Strsql)
				.IsUnicode(false);

			modelBuilder.Entity<TblContactos>()
				.Property(e => e.StrIdContacto)
				.IsUnicode(false);

			modelBuilder.Entity<TblContactos>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblContactos>()
				.Property(e => e.StrApellidos)
				.IsUnicode(false);

			modelBuilder.Entity<TblContactos>()
				.Property(e => e.StrNombres)
				.IsUnicode(false);

			modelBuilder.Entity<TblContactos>()
				.Property(e => e.StrCargo)
				.IsUnicode(false);

			modelBuilder.Entity<TblContactos>()
				.Property(e => e.StrProfesion)
				.IsUnicode(false);

			modelBuilder.Entity<TblContactos>()
				.Property(e => e.StrParentesco)
				.IsUnicode(false);

			modelBuilder.Entity<TblContactos>()
				.Property(e => e.StrMail)
				.IsUnicode(false);

			modelBuilder.Entity<TblContactos>()
				.Property(e => e.StrTelefono)
				.IsUnicode(false);

			modelBuilder.Entity<TblContactos>()
				.Property(e => e.StrExtension)
				.IsUnicode(false);

			modelBuilder.Entity<TblContactos>()
				.Property(e => e.StrCelular)
				.IsUnicode(false);

			modelBuilder.Entity<TblContactos>()
				.Property(e => e.StrDireccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblContactos>()
				.Property(e => e.StrCiudad)
				.IsUnicode(false);

			modelBuilder.Entity<TblContactos>()
				.HasMany(e => e.TblContactosCargo)
				.WithRequired(e => e.TblContactos)
				.HasForeignKey(e => new { e.StrContacto, e.StrTercero });

			modelBuilder.Entity<TblContactos>()
				.HasMany(e => e.TblContactosReferencia)
				.WithRequired(e => e.TblContactos)
				.HasForeignKey(e => new { e.StrContacto, e.StrTercero });

			modelBuilder.Entity<TblContactosCargo>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblContactosCargo>()
				.Property(e => e.StrContacto)
				.IsUnicode(false);

			modelBuilder.Entity<TblContactosCargo>()
				.Property(e => e.StrCargo)
				.IsUnicode(false);

			modelBuilder.Entity<TblContactosReferencia>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblContactosReferencia>()
				.Property(e => e.StrContacto)
				.IsUnicode(false);

			modelBuilder.Entity<TblContactosReferencia>()
				.Property(e => e.StrReferencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblContactosReferencia>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosBloqueados>()
				.Property(e => e.StrMail)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosBloqueados>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosBloqueados>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosCampanias>()
				.Property(e => e.StrIdCampania)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosCampanias>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosCampanias>()
				.Property(e => e.StrAsunto)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosCampanias>()
				.Property(e => e.StrDetalle)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosEnviados>()
				.Property(e => e.StrUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosEnviados>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosEnviados>()
				.Property(e => e.StrMail)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosEnviados>()
				.Property(e => e.StrAsunto)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosEnviados>()
				.Property(e => e.StrAdjunto)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosEnviados>()
				.Property(e => e.StrEstacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosEnviados>()
				.Property(e => e.StrResultado)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosEnviados>()
				.Property(e => e.StrIdServidor)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosEnvio>()
				.Property(e => e.StrIdMail)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosEnvio>()
				.Property(e => e.StrCampania)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosEnvio>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosEnvio>()
				.Property(e => e.StrApellido)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosEnvio>()
				.Property(e => e.StrNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosEnvio>()
				.Property(e => e.StrEmpresa)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosEnvio>()
				.Property(e => e.StrResultado)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosEnvio>()
				.Property(e => e.StrIdServidor)
				.IsUnicode(false);

			modelBuilder.Entity<TblCorreosPos>()
				.Property(e => e.StrUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblCrmParametro1>()
				.Property(e => e.StrIdParametro)
				.IsUnicode(false);

			modelBuilder.Entity<TblCrmParametro1>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblCrmParametro1>()
				.HasMany(e => e.TblOportunidades)
				.WithOptional(e => e.TblCrmParametro1)
				.HasForeignKey(e => e.StrCrmParametro1);

			modelBuilder.Entity<TblCrmParametro2>()
				.Property(e => e.StrIdParametro)
				.IsUnicode(false);

			modelBuilder.Entity<TblCrmParametro2>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblCrmParametro2>()
				.HasMany(e => e.TblOportunidades)
				.WithOptional(e => e.TblCrmParametro2)
				.HasForeignKey(e => e.StrCrmParametro2);

			modelBuilder.Entity<TblCrmParametro3>()
				.Property(e => e.StrIdParametro)
				.IsUnicode(false);

			modelBuilder.Entity<TblCrmParametro3>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblCrmParametro4>()
				.Property(e => e.StrIdParametro)
				.IsUnicode(false);

			modelBuilder.Entity<TblCrmParametro4>()
				.Property(e => e.StrParametro)
				.IsUnicode(false);

			modelBuilder.Entity<TblCrmParametro4>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDeducciones>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblDeducciones>()
				.Property(e => e.intValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDenominaciones>()
				.Property(e => e.StrIdDenominacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDenominaciones>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDepartamento>()
				.Property(e => e.StrIdCodigo)
				.IsUnicode(false);

			modelBuilder.Entity<TblDepartamento>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDepartamento>()
				.HasMany(e => e.TblDivipola)
				.WithOptional(e => e.TblDepartamento)
				.HasForeignKey(e => e.StrDepartamento);

			modelBuilder.Entity<TblDescuentoFin>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDescuentoFin>()
				.Property(e => e.StrConceptoPago)
				.IsUnicode(false);

			modelBuilder.Entity<TblDescuentoFin>()
				.Property(e => e.IntPorDescuentoFin)
				.HasPrecision(17, 10);

			modelBuilder.Entity<TblDescuentoFin>()
				.Property(e => e.IntValDescuentoFin)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDescuentoFin>()
				.Property(e => e.IntBase)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDescuentos>()
				.Property(e => e.StrIdDescuento)
				.IsUnicode(false);

			modelBuilder.Entity<TblDescuentos>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDescuentos>()
				.Property(e => e.IntPorDescuento)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDescuentosDian>()
				.Property(e => e.StrIdCodigo)
				.IsUnicode(false);

			modelBuilder.Entity<TblDescuentosDian>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.StrLote)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.StrTalla)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.StrColor)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.IntBodega)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.StrSerie)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.StrSerie1)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.StrSerie2)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.StrSerie3)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.IntCantidadDoc)
				.HasPrecision(17, 8);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.IntCantidad)
				.HasPrecision(17, 8);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.StrUnidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.IntFactor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.IntValorUnitario)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.IntValorTotal)
				.HasPrecision(20, 5);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.IntPorDescuento)
				.HasPrecision(17, 10);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.IntValorDescuento)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.IntValorIva)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.IntVrImpuesto1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.IntValorCosto)
				.HasPrecision(20, 5);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.IntValorUnitarioW)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.IntCostoAgregado)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.IntReteFte)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.IntSaldoI)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.IntVUSaldoI)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.IntSaldoF)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.IntVUSaldoF)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.StrSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.StrDescripcion1)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.StrVinculado)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.StrVendedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.IntVlrBaseImpto)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.StrUbicacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.Property(e => e.StrActivoFijo)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentos>()
				.HasMany(e => e.TblDetalleListaChequeo)
				.WithRequired(e => e.TblDetalleDocumentos)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntTransaccion, e.IntDocumento, e.StrProducto, e.StrLote, e.StrTalla, e.StrColor, e.IntBodega, e.StrSerie, e.StrSerie1, e.StrUbicacion });

			modelBuilder.Entity<TblDetalleDocumentosGastos>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentosGastos>()
				.Property(e => e.StrCuentaNIIF)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentosGastos>()
				.Property(e => e.StrCuentaPCGA)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentosGastos>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentosGastos>()
				.Property(e => e.StrCcosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentosGastos>()
				.Property(e => e.StrSubCcosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentosGastos>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentosGastos>()
				.Property(e => e.StrTercero2)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentosGastos>()
				.Property(e => e.StrActivo)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentosGastos>()
				.Property(e => e.StrReferencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentosGastos>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetalleDocumentosGastos>()
				.Property(e => e.IntBase)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetalleDocumentosGastos>()
				.Property(e => e.IntBase2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetalleDocumentosGastos>()
				.Property(e => e.IntTRet)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentosGastos>()
				.Property(e => e.IntVrRet)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetalleDocumentosGastos>()
				.Property(e => e.IntTIva)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentosGastos>()
				.Property(e => e.IntVrIva)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetalleDocumentosGastos>()
				.Property(e => e.IntTRIva)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleDocumentosGastos>()
				.Property(e => e.IntVrRIva)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetalleDocumentosGastos>()
				.Property(e => e.StrDetalle)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleEventos>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleEventos>()
				.Property(e => e.StrActividad)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleEventos>()
				.Property(e => e.StrAtendio)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleEventos>()
				.Property(e => e.StrDetalle)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleEventos>()
				.Property(e => e.IntEstadoEvento)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleEventos>()
				.Property(e => e.StrTipoEvento)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleEventos>()
				.Property(e => e.StrUsuarioEmail)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleInformes>()
				.Property(e => e.StrLinea)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleInformes>()
				.Property(e => e.StrCInicial)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleInformes>()
				.Property(e => e.StrCFinal)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleInformes>()
				.Property(e => e.StrCInicialNIIF)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleInformes>()
				.Property(e => e.StrCFinalNIIF)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleInformes>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleInformes>()
				.Property(e => e.StrDetalle)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleInformes>()
				.Property(e => e.StrFormato)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleInformes>()
				.Property(e => e.StrNotas)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleListaChequeo>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleListaChequeo>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleListaChequeo>()
				.Property(e => e.StrLote)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleListaChequeo>()
				.Property(e => e.StrTalla)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleListaChequeo>()
				.Property(e => e.StrColor)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleListaChequeo>()
				.Property(e => e.IntBodega)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleListaChequeo>()
				.Property(e => e.StrSerie)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleListaChequeo>()
				.Property(e => e.StrSerie1)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleListaChequeo>()
				.Property(e => e.StrNotas)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleListaChequeo>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleListaChequeo>()
				.Property(e => e.StrReferencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleListaChequeo>()
				.Property(e => e.StrReferencia1)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleListaChequeo>()
				.Property(e => e.StrPParametro1)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleListaChequeo>()
				.Property(e => e.StrCaracteristica1)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleListaChequeo>()
				.Property(e => e.StrCaracteristica2)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleListaChequeo>()
				.Property(e => e.StrCaracteristica3)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleListaChequeo>()
				.Property(e => e.StrCaracteristica4)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleListaChequeo>()
				.Property(e => e.StrCaracteristica5)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleListaChequeo>()
				.Property(e => e.IntBodegaDes)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleListaChequeo>()
				.Property(e => e.StrTransportador)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleListaChequeo>()
				.Property(e => e.StrContacto)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleListaChequeo>()
				.Property(e => e.StrNGuia)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleListaChequeo>()
				.Property(e => e.StrUbicacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleMovCaja>()
				.Property(e => e.StrIdUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleMovCaja>()
				.Property(e => e.IntDocumento)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleMovCaja>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetalleMovCaja>()
				.Property(e => e.StrObs)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleMovCaja1>()
				.Property(e => e.IntDenominacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetalleMovCaja1>()
				.Property(e => e.IntCant)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetalleMovCaja1>()
				.Property(e => e.IntValorUni)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetalleMovCaja1>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetallePagos>()
				.Property(e => e.IntTipoRecibo)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetallePagos>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetallePagos>()
				.Property(e => e.StrConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetallePagos>()
				.Property(e => e.StrGrupo)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetallePagos>()
				.Property(e => e.StrTipoCartera)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetallePagos>()
				.Property(e => e.IntPago)
				.HasPrecision(18, 5);

			modelBuilder.Entity<TblDetallePagos>()
				.Property(e => e.IntDocRef)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetallePagos>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetallePagos>()
				.Property(e => e.StrTercero2)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetallePagos>()
				.Property(e => e.StrCuentaNIIF)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetallePagos>()
				.Property(e => e.StrCuentaPCGA)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetallePagos>()
				.Property(e => e.IntBase)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetallePagos>()
				.Property(e => e.IntBase2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetallePagos>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetallePagos>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetallePagos>()
				.Property(e => e.StrSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetallePagos>()
				.Property(e => e.StrDetalle)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetallesPagoE>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetallesPagoE>()
				.Property(e => e.StrIdBanco)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetallesPagoE>()
				.Property(e => e.IntValorPago)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetDocumentoValidacion>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetDocumentoValidacion>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetDocumentoValidacion>()
				.Property(e => e.IntCantidad)
				.HasPrecision(17, 8);

			modelBuilder.Entity<TblDetDocumentoValidacion>()
				.Property(e => e.IntCantidadDoc)
				.HasPrecision(17, 8);

			modelBuilder.Entity<TblDetDocumentoValidacion>()
				.Property(e => e.IntDiferencia)
				.HasPrecision(17, 8);

			modelBuilder.Entity<TblDetDocumentoValidacion>()
				.Property(e => e.IntValorUnitario)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetDocumentoValidacion>()
				.Property(e => e.IntPorDescuento)
				.HasPrecision(17, 10);

			modelBuilder.Entity<TblDetDocumentoValidacion>()
				.Property(e => e.IntValorUnitarioActual)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDeterioroCartera>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDeterioroCartera>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblDeterioroCartera>()
				.Property(e => e.IntSaldo)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDeterioroCartera>()
				.Property(e => e.IntPorcentaje)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDeterioroCartera>()
				.Property(e => e.IntDeteriorado)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDeterioroCartera>()
				.Property(e => e.IntDeterioroCal)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDeterioroCartera>()
				.Property(e => e.IntDeterioro)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDeterioroCartera>()
				.Property(e => e.StrDetalle)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetPedidosDocumento>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetPedidosDocumento>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetPedidosDocumento>()
				.Property(e => e.IntCantidad)
				.HasPrecision(17, 8);

			modelBuilder.Entity<TblDetPedidosDocumento>()
				.Property(e => e.StrUsuarioGra)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetPedidosDocumento>()
				.Property(e => e.IntEstado)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetPedidosDocumento>()
				.Property(e => e.StrDescripcion1)
				.IsUnicode(false);

			modelBuilder.Entity<TblDetPedidosDocumento>()
				.Property(e => e.IntValorUnitario)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDetPedidosDocumento>()
				.Property(e => e.IntValorTotal)
				.HasPrecision(20, 5);

			modelBuilder.Entity<TblDetPedidosDocumento>()
				.Property(e => e.IntEstadoVentas)
				.IsUnicode(false);

			modelBuilder.Entity<TblDiagnosticos>()
				.Property(e => e.StrIdDiagnostico)
				.IsUnicode(false);

			modelBuilder.Entity<TblDiagnosticos>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDiagnosticos>()
				.Property(e => e.StrObservacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDiasSinIva>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDireccionesComprador>()
				.Property(e => e.StrDireccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDireccionesComprador>()
				.Property(e => e.StrCiudad)
				.IsUnicode(false);

			modelBuilder.Entity<TblDireccionesComprador>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblDivipola>()
				.Property(e => e.StrIdCodigo)
				.IsUnicode(false);

			modelBuilder.Entity<TblDivipola>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDivipola>()
				.Property(e => e.StrDepartamento)
				.IsUnicode(false);

			modelBuilder.Entity<TblDivipola>()
				.Property(e => e.StrCiudad)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocPagos>()
				.Property(e => e.IntTipoRecibo)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocPagos>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocPagos>()
				.Property(e => e.IntVinculado)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocPagos>()
				.Property(e => e.StrVendedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocPagos>()
				.Property(e => e.StrMoneda)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocPagos>()
				.Property(e => e.IntRecibido)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocPagos>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocPagos>()
				.Property(e => e.StrBeneficiario)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocPagos>()
				.Property(e => e.IntPago)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocPagos>()
				.Property(e => e.IntDiferencia)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocPagos>()
				.Property(e => e.StrCopia)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocPagos>()
				.Property(e => e.StrUsuarioGra)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocPagos>()
				.Property(e => e.IntCaja)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocPagos>()
				.Property(e => e.StrParametroDoc)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocPagos>()
				.HasMany(e => e.TblDetallePagos)
				.WithRequired(e => e.TblDocPagos)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntTipoRecibo, e.IntRecibo });

			modelBuilder.Entity<TblDocPagos>()
				.HasMany(e => e.TblForPagos)
				.WithRequired(e => e.TblDocPagos)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntTipoRecibo, e.IntRecibo });

			modelBuilder.Entity<TblDocParametro1>()
				.Property(e => e.StrIdCodigo)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocParametro1>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocParametro1>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocParametro1>()
				.HasMany(e => e.TblDocPagos)
				.WithRequired(e => e.TblDocParametro1)
				.HasForeignKey(e => e.StrParametroDoc)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblDocParametro1>()
				.HasMany(e => e.TblDocumentos)
				.WithRequired(e => e.TblDocParametro1)
				.HasForeignKey(e => e.StrParametroDoc)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblDocParametro1>()
				.HasMany(e => e.TblRecaudos)
				.WithRequired(e => e.TblDocParametro1)
				.HasForeignKey(e => e.StrParametroDoc)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntVinculado)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrTerceroAux)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrOportunidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrDVendedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrTransportador)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntBodegaDes)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntBodega)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrClase)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrMoneda)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrProductoP)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrLoteP)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntCantidadP)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntBaseP)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrTipoEvento)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntTranAux)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntDocRef)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrLocal)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrReferencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrReferencia1)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrReferencia2)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrReferencia3)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrConceptoDocAdicional)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrPlazo)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrFormaDePagoDian)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntSubtotal)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntDDescuento)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntIva)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntVrImpuesto1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntFletes)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntIntereses)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.intPorIntereses)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntOtrosCobros)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntTotal)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntRetFte)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntRetCree)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntRetIva)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntRetIca)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntNeto)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntCostoAgregado)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntPago)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntCambio)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrCampo1)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntControl)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntPorDescuento)
				.HasPrecision(17, 10);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntPorDescuentoFin)
				.HasPrecision(17, 10);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntValDescuentoFin)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntPuntos)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntCaja)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntTCantidad)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntValor1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntValor2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntValor3)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntValor4)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntValorPar1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntValorPar2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntValorPar3)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntValorPar4)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrUsuarioGra)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrParametroDoc)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrFacturaECufe)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrTipoCartera)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.IntCosto1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentos>()
				.Property(e => e.StrMsjSincronizado)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentos>()
				.HasMany(e => e.TblCartera)
				.WithRequired(e => e.TblDocumentos)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntTransaccion, e.IntDocumento });

			modelBuilder.Entity<TblDocumentos>()
				.HasMany(e => e.TblDescuentoFin)
				.WithRequired(e => e.TblDocumentos)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntTransaccion, e.IntDocumento });

			modelBuilder.Entity<TblDocumentos>()
				.HasMany(e => e.TblDetalleDocumentos)
				.WithRequired(e => e.TblDocumentos)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntTransaccion, e.IntDocumento });

			modelBuilder.Entity<TblDocumentos>()
				.HasMany(e => e.TblDetalleDocumentosGastos)
				.WithRequired(e => e.TblDocumentos)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntTransaccion, e.IntDocumento });

			modelBuilder.Entity<TblDocumentos>()
				.HasMany(e => e.TblDetallePagos)
				.WithRequired(e => e.TblDocumentos)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntTransaccion, e.IntDocumento })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblDocumentos>()
				.HasMany(e => e.TblDocumentosAdquiriente)
				.WithRequired(e => e.TblDocumentos)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntTransaccion, e.IntDocumento });

			modelBuilder.Entity<TblDocumentos>()
				.HasMany(e => e.TblDocumentosCuotas)
				.WithRequired(e => e.TblDocumentos)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntTransaccion, e.IntDocumento });

			modelBuilder.Entity<TblDocumentos>()
				.HasMany(e => e.TblDocumentosPago)
				.WithRequired(e => e.TblDocumentos)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntTransaccion, e.IntDocumento });

			modelBuilder.Entity<TblDocumentos>()
				.HasMany(e => e.TblExtensionesDian)
				.WithRequired(e => e.TblDocumentos)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntTransaccion, e.IntDocumento });

			modelBuilder.Entity<TblDocumentos>()
				.HasOptional(e => e.TblFacturaE)
				.WithRequired(e => e.TblDocumentos)
				.WillCascadeOnDelete();

			modelBuilder.Entity<TblDocumentosAdquiriente>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentosAdquiriente>()
				.Property(e => e.IntDocAdquiriente)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentosAdquiriente>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentosAdquiriente>()
				.Property(e => e.StrProcesoDes)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentosAdquiriente>()
				.Property(e => e.StrMotivoRechazo)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentosAdquiriente>()
				.Property(e => e.StrRutaAcuse)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentosAdquiriente>()
				.Property(e => e.StrRutaXML)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentosAnexos>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentosAnexos>()
				.Property(e => e.StrArchivo)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentosAnexos>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentosCuotas>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentosCuotas>()
				.Property(e => e.IntPorcentaje)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentosCuotas>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentosCuotas>()
				.Property(e => e.IntInteres)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentosCuotas>()
				.Property(e => e.IntCapital)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentosGestion>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentosGestion>()
				.Property(e => e.StrUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentosGestion>()
				.Property(e => e.StrDetalle)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentosPago>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentosPago>()
				.Property(e => e.StrDocref)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentosPago>()
				.Property(e => e.StrBanco)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentosPago>()
				.Property(e => e.StrTransref)
				.IsUnicode(false);

			modelBuilder.Entity<TblDocumentosPago>()
				.Property(e => e.IntCant)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentosPago>()
				.Property(e => e.IntValorUni)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentosPago>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblDocumentosPago>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblDotacionEmpleados>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblDotacionEmpleados>()
				.Property(e => e.StrDotacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDotacionEmpleados>()
				.Property(e => e.StrTalla)
				.IsUnicode(false);

			modelBuilder.Entity<TblDotaciones>()
				.Property(e => e.StrIdDotacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblDotaciones>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceComprador>()
				.Property(e => e.StrTipoId)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceComprador>()
				.Property(e => e.IntIdentificacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceComprador>()
				.Property(e => e.StrNombres)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceComprador>()
				.Property(e => e.StrApellidos)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceComprador>()
				.Property(e => e.StrTelefono)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceComprador>()
				.Property(e => e.StrMail)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceComprador>()
				.Property(e => e.StrDireccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceComprador>()
				.Property(e => e.StrCodPostal)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceComprador>()
				.Property(e => e.StrCiudad)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceComprador>()
				.Property(e => e.StrClave)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceComprador>()
				.Property(e => e.StrCodClave)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceComprador>()
				.HasMany(e => e.TblEcommerceDoc)
				.WithOptional(e => e.TblEcommerceComprador)
				.HasForeignKey(e => e.GuidComprador);

			modelBuilder.Entity<TblEcommerceDoc>()
				.Property(e => e.StrDataComprador)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceDoc>()
				.Property(e => e.StrDataCarroCompras)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceDoc>()
				.Property(e => e.StrDataPagoE)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceDoc>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceDoc>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceEntrega>()
				.Property(e => e.StrTelefono)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceEntrega>()
				.Property(e => e.IdTransportadora)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceEntrega>()
				.Property(e => e.StrNumeroGuia)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceEntrega>()
				.Property(e => e.StrGuiaTransportadora)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceEntrega>()
				.Property(e => e.StrItemsAsociados)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceEntrega>()
				.Property(e => e.StrDireccionComprador)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceEntrega>()
				.Property(e => e.IntValorFlete)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEcommerceEntrega>()
				.Property(e => e.StrPdfRotulo)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceEntrega>()
				.Property(e => e.StrPdfGuia)
				.IsUnicode(false);

			modelBuilder.Entity<TblEcommerceEntrega>()
				.Property(e => e.StrEstadoEnvio)
				.IsUnicode(false);

			modelBuilder.Entity<TblEdiOc>()
				.Property(e => e.DatHora)
				.IsUnicode(false);

			modelBuilder.Entity<TblEdiOc>()
				.Property(e => e.StrOrden)
				.IsUnicode(false);

			modelBuilder.Entity<TblEdiOc>()
				.Property(e => e.StrProveedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblEdiOc>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblEdiOc>()
				.Property(e => e.StrDependencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblEdiOc>()
				.Property(e => e.StrSeccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEdiOc>()
				.Property(e => e.StrEntrega)
				.IsUnicode(false);

			modelBuilder.Entity<TblEdiOc>()
				.Property(e => e.StrFacturaA)
				.IsUnicode(false);

			modelBuilder.Entity<TblEdiOc>()
				.Property(e => e.StrCodigoBarras)
				.IsUnicode(false);

			modelBuilder.Entity<TblEdiOc>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEdiOc>()
				.Property(e => e.IntPrecio1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEdiOc>()
				.Property(e => e.IntPrecio2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEdiOc>()
				.Property(e => e.IntPrecio3)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEdiOc>()
				.Property(e => e.IntCantidad1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEdiOc>()
				.Property(e => e.IntEmbalaje)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEdiOc>()
				.Property(e => e.StrLocalizacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEdiOc>()
				.Property(e => e.IntCantidad2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEducacion>()
				.Property(e => e.strEducacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEducacion>()
				.HasMany(e => e.TblProfesiones)
				.WithOptional(e => e.TblEducacion)
				.HasForeignKey(e => e.IntEducacion);

			modelBuilder.Entity<TblEmpleadoEvaluacion>()
				.Property(e => e.StrPeriodo)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleadoEvaluacion>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleadoProfesion>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleadoProfesion>()
				.Property(e => e.IntProfesion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleadoProfesion>()
				.Property(e => e.StrInstitucion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleadoProfesion>()
				.Property(e => e.StrCiudad)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleadoProfesion>()
				.Property(e => e.StrTarjProfesional)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleadoProfesion>()
				.Property(e => e.StrDuracion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleadoProfesion>()
				.Property(e => e.StrAno)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleadoProfesion>()
				.Property(e => e.StrTermino)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleadoProfesion>()
				.Property(e => e.StrEstudia)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrIdEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrPApellido)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrSApellido)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrPNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrSNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrTipoId)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrIdentificacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrCiudadDoc)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.IntDv)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrDireccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrCiudadDir)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrTelefono1)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrTelefono2)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrTelefono3)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrFax)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrMail)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrBeeper)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrCelular)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrCiudadNac)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrCategoria)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.IntRegimen)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrTipoSalario)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrTipoSangre)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrConyugue)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrEscolaridad)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrCargo)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrFondoPensiones)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrFondoCesantias)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrFondoSalud)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrCiudadLab)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrPuesto)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrASF)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrTarifaArp)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrCodTarEspAFP)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrBeneficiarioPacto)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrEntidadF)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrCuentaBancaria)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrCiudadBanco)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrCodigoBanco)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.IntValorHora)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.IntPorcentajeRfP2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.IntAportePension)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.IntApoVolPension)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.IntMedPrepEdu)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.IntAporteAFC)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.IntEduViv)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.IntAporteSalud)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.IntPromedioRf)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrAnotaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrTipoIdAnt)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrIdentificacionAnt)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrCondicionEspecial)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrSubActividad)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrTipoIdBanco)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrIdentificacionBanco)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrTipoIDSeguridadSocial)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.Property(e => e.StrIdentificacionSeguridadSocial)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleados>()
				.HasMany(e => e.TblCesantiasAno)
				.WithRequired(e => e.TblEmpleados)
				.HasForeignKey(e => e.StrEmpleado)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEmpleados>()
				.HasMany(e => e.TblConceptoEmpleado)
				.WithRequired(e => e.TblEmpleados)
				.HasForeignKey(e => e.StrEmpleado)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEmpleados>()
				.HasMany(e => e.TblDeducciones)
				.WithRequired(e => e.TblEmpleados)
				.HasForeignKey(e => e.StrEmpleado)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEmpleados>()
				.HasMany(e => e.TblEmpleadoEvaluacion)
				.WithRequired(e => e.TblEmpleados)
				.HasForeignKey(e => e.StrEmpleado)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEmpleados>()
				.HasMany(e => e.TblEmpleadoProfesion)
				.WithRequired(e => e.TblEmpleados)
				.HasForeignKey(e => e.StrEmpleado)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEmpleados>()
				.HasMany(e => e.TblEmpleadosContratos)
				.WithRequired(e => e.TblEmpleados)
				.HasForeignKey(e => e.StrEmpleado)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEmpleados>()
				.HasMany(e => e.TblGestionDocumentos)
				.WithOptional(e => e.TblEmpleados)
				.HasForeignKey(e => e.StrEmpleado);

			modelBuilder.Entity<TblEmpleados>()
				.HasMany(e => e.TblLiquidacion)
				.WithRequired(e => e.TblEmpleados)
				.HasForeignKey(e => e.StrEmpleado)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEmpleados>()
				.HasMany(e => e.TblNetos)
				.WithRequired(e => e.TblEmpleados)
				.HasForeignKey(e => e.StrEmpleado)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEmpleados>()
				.HasMany(e => e.TblNovedadesG)
				.WithRequired(e => e.TblEmpleados)
				.HasForeignKey(e => e.StrEmpleado)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEmpleados>()
				.HasMany(e => e.TblNovedadesP)
				.WithRequired(e => e.TblEmpleados)
				.HasForeignKey(e => e.StrEmpleado)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEmpleados>()
				.HasMany(e => e.TblPagosEmpleado)
				.WithRequired(e => e.TblEmpleados)
				.HasForeignKey(e => e.StrEmpleado)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEmpleados>()
				.HasMany(e => e.TblPrestamos)
				.WithRequired(e => e.TblEmpleados)
				.HasForeignKey(e => e.StrEmpleado)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEmpleados>()
				.HasMany(e => e.TblPrimaSem)
				.WithRequired(e => e.TblEmpleados)
				.HasForeignKey(e => e.StrEmpleado)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEmpleados>()
				.HasMany(e => e.TblSalarios)
				.WithRequired(e => e.TblEmpleados)
				.HasForeignKey(e => e.StrEmpleado)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEmpleados>()
				.HasMany(e => e.TblTiempoLaborado)
				.WithRequired(e => e.TblEmpleados)
				.HasForeignKey(e => e.StrEmpleado)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEmpleados>()
				.HasMany(e => e.TblTurnoLaborado)
				.WithRequired(e => e.TblEmpleados)
				.HasForeignKey(e => e.StrEmpleado);

			modelBuilder.Entity<TblEmpleados>()
				.HasMany(e => e.TblVacaciones)
				.WithRequired(e => e.TblEmpleados)
				.HasForeignKey(e => e.StrEmpleado)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.StrTipoCotizante)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.StrTipoVinculacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.StrCargo)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.IntSalarioActual)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.IntSalarioHora)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.StrMotivoRetiro)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.IntLiqCesantias)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.IntLiqIntCesantias)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.IntLiqVacaciones)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.IntLiqPrima)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.IntLiqSalariosXPagar)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.IntLiqIndemnizacion)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.IntLiqOtrosPagos)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.IntLiqDeducciones)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.IntLiqPago)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.StrLiqCesantias)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.StrLiqIntCesantias)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.StrLiqVacaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.StrLiqPrima)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.StrLiqIndemnizacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.IntLiqCesantiasAnt)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.IntLiqIntCesantiasAnt)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.StrLiqCesantiasAnt)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.StrLiqIntCesantiasAnt)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.StrOtrosPagos)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpleadosContratos>()
				.Property(e => e.StrDeducciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpParametro1>()
				.Property(e => e.StrIdTParametro1)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpParametro1>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrEmpresa)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTipoId)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrNit)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrNombreComercial)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrDireccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrCiudad)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTelefono)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrFax)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrMail)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrWeb)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrEan)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.strResolContri)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrActividad)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrLogo)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTextoEstadoCuenta1)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTextoEstadoCuenta2)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrReferenciaIntereses)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.IntTasaInteres)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrCodProcredito)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrCodDatacredito)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTipoEntCifin)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrCodEntCifin)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrCargoCartera)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTipoCuenta)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrDetCarteraCtaGasto)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrDetCarteraCtaDeterioro)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrDescSerie)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrDescSerie1)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrDescSerie2)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrDescSerie3)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrValidaSerie)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrDesAutoRetencion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrValidaSerie1)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrValidaSerie2)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrValidaSerie3)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrNombreLote)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrInvDesTalla)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrInvDesColor)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrIvaGeneral)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrPBalanzaComPesa)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrPBalanzaComLector)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrConceptoComision)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrFormatoValor)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrFormatoValorD)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrFormatoPorcentaje)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrFormatoValorContable)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrFormatoValorN)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrFormatoCantidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrFormatoCantidadN)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrFormatoPrecio)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrFormatoFecha)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrCuentaInventario)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrNombreActParametro1)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrRepLegal)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrContador)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrRevisorFiscal)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrServidorRemoto)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrBDRemota)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrUsrRemoto)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrPwdRemoto)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrArp)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrNovedadProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrConceptoBasico)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrConceptoBasicoTurno)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrConceptoCesantias)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrConceptoIntCesantias)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrConceptoPrima)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrConceptoVacaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrConceptoVacacionesDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrConceptoVacacionesCom)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrConceptoVacacionesAnt)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrConceptoVacaAnticipada)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrConceptoIndemnizacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrConceptoEG)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrConceptoEGFinal)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrConceptoLM)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrConceptoLNR)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrConceptoAUS)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrConceptoAT)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrConceptoPriVac)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrCHorasOd)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrCHorasON)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrCHorasFD)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrCHorasFN)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrCHorasED)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrCHorasEN)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrCHorasEFD)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrCHorasEFN)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrEmpleadoParametro1)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTextoLiquidacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTextoVacaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblActividadDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblBarriosDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblBancosDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblBodegasDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblCCostoDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblCausasDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblCiudadesDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblClasesDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblConceptosPagoDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblConceptoPagoDFDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblConceptoPagoMVPDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblCptoCambioMoneda)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblDiagnosticosDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblEntidadesDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblEstadosDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblEstadosCierre)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblFormasDePAgoDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblFormaDefPagoPSE)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblFormaDefPagoTaCredito)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblFPAnticipoDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblGruposDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblImpuesto1Def)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblIvasDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblLineasDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblMonedasDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblNivelEventoDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblProdParametro1Def)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblProdParametro2Def)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblProductosDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblReferenciasDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblRegimenLabDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblRetencionFteDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblSectoresDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblSubCCostoDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblSucursalesDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblTercerosDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblTerParametro1Def)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblTerParametro2Def)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblTiposDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblTiposEventoDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblTiposTerceroDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblTransportadoresDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblUnidadesDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblVendedoresDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblTiposDocDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrFuenteNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrFuenteTamano)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrFuenteDocNom)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrFuenteDocTam)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrFuenteNombrePOS)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrFuenteTamanoPOS)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrFormatoIValor)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrFormatoICantidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrFormatoIPrecio)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrLinUtilidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.IntUtilidadP)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.IntUtilidadA)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.IntPorPrecio2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.IntPorPrecio3)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.IntPorPrecio4)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.IntPorPrecio5)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.IntPorPrecio6)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.IntPorPrecio7)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.IntPorPrecio8)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrDocParametro1)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrProductoParametro1)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrProductoParametro2)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrProductoParametro3)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrProductoParametro4)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrProductoParametro5)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrProductoParametro6)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrParam1Producto)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrParam2Producto)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrParam3Producto)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrF8Dato1)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrF8Dato2)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTerceroDato0)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTerceroDato1)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTerceroDato2)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTerceroDato3)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTerceroDato4)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTerceroDato5)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTerceroDato6)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTerceroDato7)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTerceroDatoN1)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTerceroDatoN2)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTerceroParametro1)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTerceroParametro2)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTerceroParametro3)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTerceroParametro4)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTerceroParametro5)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrCrmParametro1)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrCrmParametro2)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrCrmParametro3)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrDesFecha1)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrDesFecha2)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrDesFecha3)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrDesFecha4)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrNombreContactoTecnico1)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrNombreContactoTecnico2)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrNombreContactoTecnico3)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrNombreContactoTecnico4)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrNombreContactoTecnico5)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTerceroDian)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrRutaTempo)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrRutaCopias)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrRutaCDR)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrRutaImagenes)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrRutaDocumentos)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.IntIncentivoPorDia)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.IntIncentivoPorFestivo)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblIncentivoProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrObsListaPrecios)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrSerialFacturaE)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrSerialCloudServices)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTitulo1)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrBoton)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrPlantilla)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrRutaTerminos)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrRutaManual)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrRutaOtros)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrDescripcionOtros)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrInicioUsuarioExterno)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrInicioUsuarioInterno)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrCondicionEspecial)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrSeccionalDIAN)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrCrmParametro4)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblCajaDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.TblTrTactilDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTransaccionDocEcommerce)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTerceroDocEcommerce)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrVendedorDocEcommerce)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrBodegaDocEcommerce)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrRutaFisica)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrConceptoApoyoSostenimiento)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTransaccionDocCRM)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrParam4Producto)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrParam5Producto)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrParam6Producto)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrParam7Producto)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrParam8Producto)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrParam9Producto)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrPOSParametro1)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrPOSParametro2)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrPerfilCrmUsuarioExterno)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrUrlCrm)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrFacebook)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTwitter)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrInstagram)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrYouTube)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrLinkedIn)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrWhatsapp)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTextowhatsapp)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrAvisoPrivacidadEcommerce)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrTerminosEcommerce)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrGuiaUsoEcomerce)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrUrlEcomerce)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrProductoSeguridadSocial)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.Property(e => e.StrProdutoPrestacionesSociales)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresas>()
				.HasOptional(e => e.TblEmpresasCamposFormato)
				.WithRequired(e => e.TblEmpresas);

			modelBuilder.Entity<TblEmpresas>()
				.HasMany(e => e.TblFisico)
				.WithRequired(e => e.TblEmpresas)
				.HasForeignKey(e => e.IntEmpresa);

			modelBuilder.Entity<TblEmpresas>()
				.HasMany(e => e.TblParametrosCorreo)
				.WithRequired(e => e.TblEmpresas)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEmpresas>()
				.HasMany(e => e.TblPresupuesto)
				.WithRequired(e => e.TblEmpresas)
				.HasForeignKey(e => e.IntEmpresa)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEmpresas>()
				.HasMany(e => e.TblRetRegimen)
				.WithRequired(e => e.TblEmpresas)
				.HasForeignKey(e => e.IntEmpresa)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEmpresas>()
				.HasMany(e => e.TblSaldosBancos)
				.WithRequired(e => e.TblEmpresas)
				.HasForeignKey(e => e.IntEmpresa)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEmpresas>()
				.HasMany(e => e.TblVariablesDetalle)
				.WithRequired(e => e.TblEmpresas)
				.HasForeignKey(e => e.IntEmpresa)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEmpresasCamposFormato>()
				.Property(e => e.StrCampo1)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresasCamposFormato>()
				.Property(e => e.StrCampo2)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresasXPerfil>()
				.Property(e => e.Perfil)
				.IsUnicode(false);

			modelBuilder.Entity<TblEmpresasXUsuario>()
				.Property(e => e.Usuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncabezadoPagosE>()
				.Property(e => e.StrIdHgi)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncabezadoPagosE>()
				.Property(e => e.StrIdPlataforma)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncabezadoPagosE>()
				.Property(e => e.StrTicketId)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncabezadoPagosE>()
				.Property(e => e.StrTransaccionPago)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncabezadoPagosE>()
				.Property(e => e.StrCliente)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncabezadoPagosE>()
				.Property(e => e.StrCampo1)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncabezadoPagosE>()
				.Property(e => e.StrCampo2)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncabezadoPagosE>()
				.Property(e => e.StrCampo3)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncabezadoPagosE>()
				.Property(e => e.StrCodigoBanco)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncabezadoPagosE>()
				.Property(e => e.StrDescripcionBanco)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncabezadoPagosE>()
				.Property(e => e.StrCodigoFranquicia)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncabezadoPagosE>()
				.Property(e => e.IntValorPago)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEncabezadoPagosE>()
				.Property(e => e.StrMensaje)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncabezadoPagosE>()
				.Property(e => e.StrCodigoBancoPago)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncabezadoPagosE>()
				.Property(e => e.StrTransDocPago)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncCabeza>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncCabeza>()
				.Property(e => e.StrReferencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncCabeza>()
				.Property(e => e.StrUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncCabeza>()
				.Property(e => e.StrRespondio)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncCabeza>()
				.HasMany(e => e.TblEncDetalle)
				.WithRequired(e => e.TblEncCabeza)
				.HasForeignKey(e => new { e.IntEncuesta, e.IntNroEncuesta });

			modelBuilder.Entity<TblEncDetalle>()
				.Property(e => e.IntCalificacion)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEncDetalle>()
				.Property(e => e.StrObservacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncPreguntas>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncTipoEncuestas>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncTipoEncuestas>()
				.HasMany(e => e.TblEncuestas)
				.WithOptional(e => e.TblEncTipoEncuestas)
				.HasForeignKey(e => e.IntTipoEncuesta);

			modelBuilder.Entity<TblEncTipoPreguntas>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncTipoPreguntas>()
				.HasMany(e => e.TblEncPreguntas)
				.WithRequired(e => e.TblEncTipoPreguntas)
				.HasForeignKey(e => new { e.IntTipoEncuesta, e.IntTipoPregunta })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEncuestas>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEncuestas>()
				.HasMany(e => e.TblEncCabeza)
				.WithRequired(e => e.TblEncuestas)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEnsamble>()
				.Property(e => e.StrProductoPPal)
				.IsUnicode(false);

			modelBuilder.Entity<TblEnsamble>()
				.Property(e => e.StrProductoSecundario)
				.IsUnicode(false);

			modelBuilder.Entity<TblEnsamble>()
				.Property(e => e.StrUnidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblEnsamble>()
				.Property(e => e.StrBodega)
				.IsUnicode(false);

			modelBuilder.Entity<TblEnsamble>()
				.Property(e => e.IntCantidad)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEnsamble>()
				.Property(e => e.StrDetalle)
				.IsUnicode(false);

			modelBuilder.Entity<TblEntidades>()
				.Property(e => e.StrIdEntidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblEntidades>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEntidades>()
				.Property(e => e.StrCodigoAch)
				.IsUnicode(false);

			modelBuilder.Entity<TblEntidades>()
				.Property(e => e.StrCodigoAch1)
				.IsUnicode(false);

			modelBuilder.Entity<TblEntidades>()
				.HasMany(e => e.TblEmpleados)
				.WithOptional(e => e.TblEntidades)
				.HasForeignKey(e => e.StrEntidadF);

			modelBuilder.Entity<TblEscolaridad>()
				.Property(e => e.StrIdEscolaridad)
				.IsUnicode(false);

			modelBuilder.Entity<TblEscolaridad>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEstablecimientos>()
				.Property(e => e.StrIdEstablecimiento)
				.IsUnicode(false);

			modelBuilder.Entity<TblEstablecimientos>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEstablecimientos>()
				.HasMany(e => e.TblEstacionesPos)
				.WithRequired(e => e.TblEstablecimientos)
				.HasForeignKey(e => e.StrEstablecimiento)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEstacionesLic>()
				.Property(e => e.StrNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblEstacionesLic>()
				.Property(e => e.StrPIN)
				.IsUnicode(false);

			modelBuilder.Entity<TblEstacionesLic>()
				.Property(e => e.StrLog)
				.IsUnicode(false);

			modelBuilder.Entity<TblEstacionesLic>()
				.Property(e => e.IntVersionBd)
				.IsUnicode(false);

			modelBuilder.Entity<TblEstacionesLic>()
				.Property(e => e.StrObservacionVerificacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEstacionesPos>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEstacionesPos>()
				.Property(e => e.StrSerial)
				.IsUnicode(false);

			modelBuilder.Entity<TblEstacionesPos>()
				.Property(e => e.StrUbicacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEstacionesPos>()
				.Property(e => e.StrEstablecimiento)
				.IsUnicode(false);

			modelBuilder.Entity<TblEstado>()
				.Property(e => e.IntIdEstado)
				.IsUnicode(false);

			modelBuilder.Entity<TblEstado>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEstado>()
				.HasMany(e => e.TblEstadosXTipoEvento)
				.WithRequired(e => e.TblEstado)
				.HasForeignKey(e => e.StrEstado)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblEstado>()
				.HasMany(e => e.TblEventos)
				.WithOptional(e => e.TblEstado)
				.HasForeignKey(e => e.IntEstado);

			modelBuilder.Entity<TblEstado>()
				.HasMany(e => e.TblOportunidades)
				.WithOptional(e => e.TblEstado)
				.HasForeignKey(e => e.Estado);

			modelBuilder.Entity<TblEstadoCivil>()
				.Property(e => e.Strnombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblEstados>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEstadosXTipoEvento>()
				.Property(e => e.StrTipoEvento)
				.IsUnicode(false);

			modelBuilder.Entity<TblEstadosXTipoEvento>()
				.Property(e => e.StrEstado)
				.IsUnicode(false);

			modelBuilder.Entity<TblEvaluacion>()
				.Property(e => e.StrEvaluacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEvaluacion>()
				.HasMany(e => e.TblEmpleadoEvaluacion)
				.WithRequired(e => e.TblEvaluacion)
				.HasForeignKey(e => e.IntEvaluacion);

			modelBuilder.Entity<TblEventoParametro4>()
				.Property(e => e.StrParametro)
				.IsUnicode(false);

			modelBuilder.Entity<TblEventos>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEventos>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblEventos>()
				.Property(e => e.Oportunidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblEventos>()
				.Property(e => e.StrSolicito)
				.IsUnicode(false);

			modelBuilder.Entity<TblEventos>()
				.Property(e => e.StrRecibio)
				.IsUnicode(false);

			modelBuilder.Entity<TblEventos>()
				.Property(e => e.StrAtendio)
				.IsUnicode(false);

			modelBuilder.Entity<TblEventos>()
				.Property(e => e.StrUsuarioAsignado)
				.IsUnicode(false);

			modelBuilder.Entity<TblEventos>()
				.Property(e => e.StrUsuarioCerro)
				.IsUnicode(false);

			modelBuilder.Entity<TblEventos>()
				.Property(e => e.StrReferencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblEventos>()
				.Property(e => e.StrTipoEventoI)
				.IsUnicode(false);

			modelBuilder.Entity<TblEventos>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEventos>()
				.Property(e => e.StrDiagnostico)
				.IsUnicode(false);

			modelBuilder.Entity<TblEventos>()
				.Property(e => e.StrSolucion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEventos>()
				.Property(e => e.StrCausa)
				.IsUnicode(false);

			modelBuilder.Entity<TblEventos>()
				.Property(e => e.StrArea)
				.IsUnicode(false);

			modelBuilder.Entity<TblEventos>()
				.Property(e => e.StrTiempo)
				.IsUnicode(false);

			modelBuilder.Entity<TblEventos>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblEventos>()
				.Property(e => e.StrTipoEvento)
				.IsUnicode(false);

			modelBuilder.Entity<TblEventos>()
				.Property(e => e.IntEstado)
				.IsUnicode(false);

			modelBuilder.Entity<TblEventos>()
				.Property(e => e.StrVersion)
				.IsUnicode(false);

			modelBuilder.Entity<TblEventos>()
				.Property(e => e.StrParametro4)
				.IsUnicode(false);

			modelBuilder.Entity<TblEventos>()
				.HasMany(e => e.TblDetalleEventos)
				.WithRequired(e => e.TblEventos)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntEvento });

			modelBuilder.Entity<TblEventosAlerta>()
				.Property(e => e.StrTipoEvento)
				.IsUnicode(false);

			modelBuilder.Entity<TblEventosAlerta>()
				.Property(e => e.StrUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblEventosLlamada>()
				.Property(e => e.StrLlamada)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo1)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo2)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo3)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo4)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo5)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo6)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo7)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo8)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo9)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo10)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo11)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo12)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo13)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo14)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo15)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo16)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo17)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo18)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo19)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo20)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo21)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo22)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo23)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo24)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo25)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo26)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo27)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo28)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo29)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtensionesDian>()
				.Property(e => e.StrCampo30)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtracto>()
				.Property(e => e.StrBanco)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtracto>()
				.Property(e => e.StrDocumento)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtracto>()
				.Property(e => e.StrConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtracto>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblExtracto>()
				.Property(e => e.StrDetalle)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtractoMov>()
				.Property(e => e.StrBanco)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtractoMov>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtractoMov>()
				.Property(e => e.StrDocumento)
				.IsUnicode(false);

			modelBuilder.Entity<TblExtractoMov>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblFacturaE>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblFacturaE>()
				.Property(e => e.StrFacturaEGuid)
				.IsUnicode(false);

			modelBuilder.Entity<TblFacturaE>()
				.Property(e => e.StrProcesoDes)
				.IsUnicode(false);

			modelBuilder.Entity<TblFacturaE>()
				.Property(e => e.StrMotivoRechazo)
				.IsUnicode(false);

			modelBuilder.Entity<TblFacturaE>()
				.Property(e => e.StrRutaPDF)
				.IsUnicode(false);

			modelBuilder.Entity<TblFacturaE>()
				.Property(e => e.StrRutaXML)
				.IsUnicode(false);

			modelBuilder.Entity<TblFacturaE>()
				.Property(e => e.StrUrlAnexos)
				.IsUnicode(false);

			modelBuilder.Entity<TblFacturaE>()
				.Property(e => e.StrUrlAuditoria)
				.IsUnicode(false);

			modelBuilder.Entity<TblFacturaE>()
				.Property(e => e.Strmensaje)
				.IsUnicode(false);

			modelBuilder.Entity<TblFacturaE>()
				.Property(e => e.StrCodigoQR)
				.IsUnicode(false);

			modelBuilder.Entity<TblFacturaSerie>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblFacturaSerie>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblFacturaSerie>()
				.Property(e => e.StrLocal)
				.IsUnicode(false);

			modelBuilder.Entity<TblFacturaSerie>()
				.Property(e => e.StrSerie)
				.IsUnicode(false);

			modelBuilder.Entity<TblFacturaSerie>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblFacturaSerie>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblFacturaSerie>()
				.Property(e => e.StrSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblFacturaSerie>()
				.Property(e => e.IntCantidad)
				.HasPrecision(17, 8);

			modelBuilder.Entity<TblFacturaSerie>()
				.Property(e => e.IntFactor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblFacturaSerie>()
				.Property(e => e.IntDescuento)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblFestivos>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblFisico>()
				.Property(e => e.IntBodega)
				.IsUnicode(false);

			modelBuilder.Entity<TblFisico>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblFisico>()
				.Property(e => e.StrLote)
				.IsUnicode(false);

			modelBuilder.Entity<TblFisico>()
				.Property(e => e.StrTalla)
				.IsUnicode(false);

			modelBuilder.Entity<TblFisico>()
				.Property(e => e.StrColor)
				.IsUnicode(false);

			modelBuilder.Entity<TblFisico>()
				.Property(e => e.IntFisico)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblFisico>()
				.Property(e => e.IntEntradas)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblFisico>()
				.Property(e => e.IntSalidas)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblFisico>()
				.Property(e => e.IntCantidad)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblFisico>()
				.Property(e => e.IntInicial)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblFisico>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblFisico>()
				.Property(e => e.StrUbicacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblFisicoInf>()
				.Property(e => e.IntBodega)
				.IsUnicode(false);

			modelBuilder.Entity<TblFisicoInf>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblFisicoInf>()
				.Property(e => e.StrLote)
				.IsUnicode(false);

			modelBuilder.Entity<TblFisicoInf>()
				.Property(e => e.StrTalla)
				.IsUnicode(false);

			modelBuilder.Entity<TblFisicoInf>()
				.Property(e => e.StrColor)
				.IsUnicode(false);

			modelBuilder.Entity<TblFisicoInf>()
				.Property(e => e.IntExistencia)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblFisicoInf>()
				.Property(e => e.IntKardex)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblFisicoInf>()
				.Property(e => e.IntDiferencia)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblFisicoInf>()
				.Property(e => e.IntCosto)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblFisicoInf>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblFisicoInf>()
				.Property(e => e.StrUbicacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblFisicoTmp>()
				.Property(e => e.IntBodega)
				.IsUnicode(false);

			modelBuilder.Entity<TblFisicoTmp>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblFisicoTmp>()
				.Property(e => e.StrLote)
				.IsUnicode(false);

			modelBuilder.Entity<TblFisicoTmp>()
				.Property(e => e.StrTalla)
				.IsUnicode(false);

			modelBuilder.Entity<TblFisicoTmp>()
				.Property(e => e.StrColor)
				.IsUnicode(false);

			modelBuilder.Entity<TblFisicoTmp>()
				.Property(e => e.StrUsuarioGra)
				.IsUnicode(false);

			modelBuilder.Entity<TblFisicoTmp>()
				.Property(e => e.IntFisico)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblFletes>()
				.Property(e => e.StrTransportador)
				.IsUnicode(false);

			modelBuilder.Entity<TblFletes>()
				.Property(e => e.StrCiudad)
				.IsUnicode(false);

			modelBuilder.Entity<TblFletes>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblFondos>()
				.Property(e => e.StrIdFondo)
				.IsUnicode(false);

			modelBuilder.Entity<TblFondos>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblFondos>()
				.Property(e => e.StrNit)
				.IsUnicode(false);

			modelBuilder.Entity<TblFondos>()
				.Property(e => e.StrDv)
				.IsUnicode(false);

			modelBuilder.Entity<TblFondos>()
				.HasMany(e => e.TblEmpleados)
				.WithOptional(e => e.TblFondos)
				.HasForeignKey(e => e.StrFondoPensiones);

			modelBuilder.Entity<TblFormasdePago>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblFormasdePago>()
				.Property(e => e.IntDescuento)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblFormasdePago>()
				.Property(e => e.IntRetencion)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblFormasdePago>()
				.Property(e => e.IntComision)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblFormasdePago>()
				.Property(e => e.StrCodigoDIAN)
				.IsUnicode(false);

			modelBuilder.Entity<TblFormasdePago>()
				.Property(e => e.StrIdBancoFPago)
				.IsUnicode(false);

			modelBuilder.Entity<TblFormasdePago>()
				.HasMany(e => e.TblEmpleados)
				.WithRequired(e => e.TblFormasdePago)
				.HasForeignKey(e => e.InTFormaPago)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblFormasdePago>()
				.HasMany(e => e.TblForPagos)
				.WithRequired(e => e.TblFormasdePago)
				.HasForeignKey(e => e.IntForPago)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblFormasdePagoDIAN>()
				.Property(e => e.StrIdCodigo)
				.IsUnicode(false);

			modelBuilder.Entity<TblFormasdePagoDIAN>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblFormasdePagoDIAN>()
				.HasMany(e => e.TblDocumentos)
				.WithOptional(e => e.TblFormasdePagoDIAN)
				.HasForeignKey(e => e.StrFormaDePagoDian);

			modelBuilder.Entity<TblFormasUsuario>()
				.Property(e => e.StrUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblFormasUsuario>()
				.Property(e => e.StrForma)
				.IsUnicode(false);

			modelBuilder.Entity<TblFormasUsuario>()
				.Property(e => e.StrObjeto)
				.IsUnicode(false);

			modelBuilder.Entity<TblFormatosNet>()
				.Property(e => e.StrNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblFormatosNet>()
				.Property(e => e.StrMarcaAgua)
				.IsUnicode(false);

			modelBuilder.Entity<TblFormatosTransaccion>()
				.Property(e => e.StrTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblFormatosTransaccion>()
				.Property(e => e.StrLinea)
				.IsUnicode(false);

			modelBuilder.Entity<TblForPagos>()
				.Property(e => e.IntTipoRecibo)
				.IsUnicode(false);

			modelBuilder.Entity<TblForPagos>()
				.Property(e => e.StrBanco)
				.IsUnicode(false);

			modelBuilder.Entity<TblForPagos>()
				.Property(e => e.StrDocumento)
				.IsUnicode(false);

			modelBuilder.Entity<TblForPagos>()
				.Property(e => e.IntValor)
				.HasPrecision(18, 5);

			modelBuilder.Entity<TblForPagos>()
				.Property(e => e.IntSaldo)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblForPagos>()
				.Property(e => e.StrCaja)
				.IsUnicode(false);

			modelBuilder.Entity<TblForPagos>()
				.Property(e => e.IntTurno)
				.IsFixedLength();

			modelBuilder.Entity<TblFrecuencias>()
				.Property(e => e.StrIdFrecuencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblFrecuencias>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblFuentes>()
				.Property(e => e.IdFuente)
				.IsUnicode(false);

			modelBuilder.Entity<TblFuentes>()
				.Property(e => e.Descripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblFuentes>()
				.HasMany(e => e.TblOportunidadesEntradas)
				.WithOptional(e => e.TblFuentes)
				.HasForeignKey(e => e.StrFuente);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.StrLinea)
				.IsUnicode(false);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValor1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValor2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValor3)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValor4)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValor5)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValor6)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValor7)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValor8)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValor9)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValor10)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValor11)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValor12)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValor13)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValorAcumulado)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntPre1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntPre2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntPre3)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntPre4)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntPre5)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntPre6)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntPre7)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntPre8)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntPre9)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntPre10)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntPre11)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntPre12)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntPre13)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntPreAcumulado)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValorRep1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValorRep2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValorRep3)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValorRep4)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValorRep5)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValorRep6)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValorRep7)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValorRep8)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValorRep9)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValorRep10)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValorRep11)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValorRep12)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValorRep13)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntValorRepAcumulado)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntAH1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntAH2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntAV1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntAV2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntAV3)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGeneracionInforme>()
				.Property(e => e.IntAV4)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGestionDocumentos>()
				.Property(e => e.StrDocumento)
				.IsUnicode(false);

			modelBuilder.Entity<TblGestionDocumentos>()
				.Property(e => e.StrClaseDoc)
				.IsUnicode(false);

			modelBuilder.Entity<TblGestionDocumentos>()
				.Property(e => e.StrTipoDoc)
				.IsUnicode(false);

			modelBuilder.Entity<TblGestionDocumentos>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblGestionDocumentos>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblGestionDocumentos>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblGestionDocumentos>()
				.Property(e => e.StrArchivo)
				.IsUnicode(false);

			modelBuilder.Entity<TblGestionDocumentos>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblGrupoActivos>()
				.Property(e => e.StrIdGrupoActivo)
				.IsUnicode(false);

			modelBuilder.Entity<TblGrupoActivos>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblGrupoActivos>()
				.HasMany(e => e.TblConActivos)
				.WithRequired(e => e.TblGrupoActivos)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrGrupo })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblGrupos>()
				.Property(e => e.StrIdGrupo)
				.IsUnicode(false);

			modelBuilder.Entity<TblGrupos>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblGrupos>()
				.Property(e => e.StrLinea)
				.IsUnicode(false);

			modelBuilder.Entity<TblGrupos>()
				.Property(e => e.IntPorcentaje)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGrupos>()
				.Property(e => e.IntDescuento)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGrupos>()
				.Property(e => e.IntDescuentoMax)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblGrupos>()
				.Property(e => e.StrTexto)
				.IsUnicode(false);

			modelBuilder.Entity<TblGrupos>()
				.Property(e => e.Producto)
				.IsUnicode(false);

			modelBuilder.Entity<TblGrupos>()
				.Property(e => e.TipoGrupo)
				.IsUnicode(false);

			modelBuilder.Entity<TblGrupos>()
				.Property(e => e.StrConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblGrupos>()
				.HasMany(e => e.TblProductos)
				.WithOptional(e => e.TblGrupos)
				.HasForeignKey(e => e.StrGrupo);

			modelBuilder.Entity<TblGruposConcepto>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblGruposUGPP>()
				.Property(e => e.StrIdGrupoUGPP)
				.IsUnicode(false);

			modelBuilder.Entity<TblGruposUGPP>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblGruposUGPP>()
				.HasMany(e => e.TblConceptosNom)
				.WithRequired(e => e.TblGruposUGPP)
				.HasForeignKey(e => e.StrGrupoUGPP)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblHistoricoClics>()
				.Property(e => e.StrUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblHistoricoClics>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblHistoricoClics>()
				.Property(e => e.StrFiltroBusqueda)
				.IsUnicode(false);

			modelBuilder.Entity<TblHistoricoClics>()
				.Property(e => e.IntStockActual)
				.HasPrecision(17, 2);

			modelBuilder.Entity<TblHistoricoClics>()
				.Property(e => e.IntVentas)
				.HasPrecision(17, 2);

			modelBuilder.Entity<TblHistoricoClics>()
				.Property(e => e.IntCompras)
				.HasPrecision(17, 2);

			modelBuilder.Entity<TblHistoricoClics>()
				.Property(e => e.StrUsuarioInforme)
				.IsUnicode(false);

			modelBuilder.Entity<TblHistoricoClics>()
				.Property(e => e.StrIdentificadorClic)
				.IsUnicode(false);

			modelBuilder.Entity<TblHojas>()
				.Property(e => e.StrTexto)
				.IsUnicode(false);

			modelBuilder.Entity<TblImagenes>()
				.Property(e => e.StrTabla)
				.IsUnicode(false);

			modelBuilder.Entity<TblImagenes>()
				.Property(e => e.StrIdCodigo)
				.IsUnicode(false);

			modelBuilder.Entity<TblImagenes>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblImagenes>()
				.Property(e => e.StrArchivo)
				.IsUnicode(false);

			modelBuilder.Entity<TblImpresoras>()
				.Property(e => e.StrIdImpresora)
				.IsUnicode(false);

			modelBuilder.Entity<TblImpresoras>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblImpresoras>()
				.Property(e => e.StrRuta)
				.IsUnicode(false);

			modelBuilder.Entity<TblImpuesto1>()
				.Property(e => e.IntIdCodigo)
				.IsUnicode(false);

			modelBuilder.Entity<TblImpuesto1>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblImpuesto1>()
				.Property(e => e.intValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblImpuesto1>()
				.HasMany(e => e.TblProductos)
				.WithOptional(e => e.TblImpuesto1)
				.HasForeignKey(e => e.IntImpuesto1);

			modelBuilder.Entity<TblIncapacidades>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblIncapacidades>()
				.Property(e => e.StrDocumento)
				.IsUnicode(false);

			modelBuilder.Entity<TblIncapacidades>()
				.Property(e => e.StrFondo)
				.IsUnicode(false);

			modelBuilder.Entity<TblIncapacidades>()
				.Property(e => e.StrDiagnostico)
				.IsUnicode(false);

			modelBuilder.Entity<TblIncapacidades>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 2);

			modelBuilder.Entity<TblIncapacidades>()
				.Property(e => e.IntBase)
				.HasPrecision(17, 2);

			modelBuilder.Entity<TblIncapacidades>()
				.Property(e => e.IntPago)
				.HasPrecision(17, 2);

			modelBuilder.Entity<TblIncapacidades>()
				.Property(e => e.IntSaldo)
				.HasPrecision(17, 2);

			modelBuilder.Entity<TblInconsistencias>()
				.Property(e => e.StrUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblInconsistencias>()
				.Property(e => e.StrMensaje)
				.IsUnicode(false);

			modelBuilder.Entity<TblInconsistencias>()
				.Property(e => e.StrCampo1)
				.IsUnicode(false);

			modelBuilder.Entity<TblInconsistencias>()
				.Property(e => e.StrCampo2)
				.IsUnicode(false);

			modelBuilder.Entity<TblInformes>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblInformes>()
				.Property(e => e.StrLineaPor)
				.IsUnicode(false);

			modelBuilder.Entity<TblInformes>()
				.Property(e => e.StrFormato)
				.IsUnicode(false);

			modelBuilder.Entity<TblInformes>()
				.Property(e => e.StrLineaAV)
				.IsUnicode(false);

			modelBuilder.Entity<TblInformes>()
				.HasMany(e => e.TblDetalleInformes)
				.WithRequired(e => e.TblInformes)
				.HasForeignKey(e => e.IntInforme);

			modelBuilder.Entity<TblInformesMant>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblInformesMant>()
				.Property(e => e.StrLineaPor)
				.IsUnicode(false);

			modelBuilder.Entity<TblInstituciones>()
				.Property(e => e.StrNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblInteresesRangos>()
				.Property(e => e.IntPorcentaje)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblInterfaz>()
				.Property(e => e.StrComprobante)
				.IsUnicode(false);

			modelBuilder.Entity<TblInterfaz>()
				.Property(e => e.StrBanco)
				.IsUnicode(false);

			modelBuilder.Entity<TblInterfaz>()
				.Property(e => e.StrConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblInterfaz>()
				.Property(e => e.StrCuentaNIIF)
				.IsUnicode(false);

			modelBuilder.Entity<TblInterfaz>()
				.Property(e => e.StrCuentaPCGA)
				.IsUnicode(false);

			modelBuilder.Entity<TblInterfaz>()
				.Property(e => e.StrDocRef)
				.IsUnicode(false);

			modelBuilder.Entity<TblInterfaz>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblInterfaz>()
				.Property(e => e.StrTercero2)
				.IsUnicode(false);

			modelBuilder.Entity<TblInterfaz>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblInterfaz>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblInterfaz>()
				.Property(e => e.StrSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblInterfaz>()
				.Property(e => e.StrActivo)
				.IsUnicode(false);

			modelBuilder.Entity<TblInterfaz>()
				.Property(e => e.StrDetalle)
				.IsUnicode(false);

			modelBuilder.Entity<TblInterfaz>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblInterfaz>()
				.Property(e => e.IntBase)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblInterfaz>()
				.Property(e => e.IntBase2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblInterfaz>()
				.Property(e => e.StrUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblInventarioPeriodico>()
				.Property(e => e.IntInicial)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblInventarioPeriodico>()
				.Property(e => e.IntFinal)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblIvas>()
				.Property(e => e.IntIdIva)
				.IsUnicode(false);

			modelBuilder.Entity<TblIvas>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblIvas>()
				.Property(e => e.intValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblIvas>()
				.Property(e => e.intValor2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblIvas>()
				.HasMany(e => e.TblProductos)
				.WithRequired(e => e.TblIvas)
				.HasForeignKey(e => e.IntIva)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblLineas>()
				.Property(e => e.StrIdLinea)
				.IsUnicode(false);

			modelBuilder.Entity<TblLineas>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblLineas>()
				.Property(e => e.IntPorcentaje)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblLineas>()
				.Property(e => e.IntDescuento)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblLineas>()
				.Property(e => e.IntDescuentoMax)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblLineas>()
				.HasMany(e => e.TblListaChequeo)
				.WithRequired(e => e.TblLineas)
				.HasForeignKey(e => e.StrLinea)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblLineas>()
				.HasMany(e => e.TblProductos)
				.WithOptional(e => e.TblLineas)
				.HasForeignKey(e => e.StrLinea);

			modelBuilder.Entity<TblLineasXTercero>()
				.Property(e => e.StrLinea)
				.IsUnicode(false);

			modelBuilder.Entity<TblLineasXTercero>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblLiqConceptos>()
				.Property(e => e.StrConceptoPPal)
				.IsUnicode(false);

			modelBuilder.Entity<TblLiqConceptos>()
				.Property(e => e.StrConceptoLiq)
				.IsUnicode(false);

			modelBuilder.Entity<TblLiqDef>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblLiqDef>()
				.Property(e => e.StrConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblLiqDef>()
				.Property(e => e.IntValor)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TblLiqDef>()
				.Property(e => e.StrDetalle)
				.IsUnicode(false);

			modelBuilder.Entity<TblLiquidacion>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblLiquidacion>()
				.Property(e => e.StrConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblLiquidacion>()
				.Property(e => e.IntHorasW)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblLiquidacion>()
				.Property(e => e.intHoras)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblLiquidacion>()
				.Property(e => e.intValor)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblLiquidacion>()
				.Property(e => e.IntSaldo)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblLiquidacion>()
				.Property(e => e.IntCuota)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblLiquidacion>()
				.Property(e => e.IntSaldoAnt)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblLiquidacion>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblLiquidacion>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblLiquidacion>()
				.Property(e => e.StrSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblLiquidacion>()
				.Property(e => e.IntBase)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblLiquidacion>()
				.Property(e => e.intAcu)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblLiquidacion>()
				.Property(e => e.IntTasa)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblListaChequeo>()
				.Property(e => e.StrLinea)
				.IsUnicode(false);

			modelBuilder.Entity<TblListaChequeo>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblListaChequeo>()
				.HasMany(e => e.TblCaracteristicas)
				.WithRequired(e => e.TblListaChequeo)
				.HasForeignKey(e => new { e.StrLinea, e.IntItem })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.StrIdLocal)
				.IsUnicode(false);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.IntArea1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.IntArea2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.Matricula)
				.IsUnicode(false);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.StrPropietario)
				.IsUnicode(false);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.StrArrendatario)
				.IsUnicode(false);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.StrAdministrador)
				.IsUnicode(false);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.StrRepresentante)
				.IsUnicode(false);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.StrDelegado)
				.IsUnicode(false);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.StrUbicacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.StrCaracteristicas)
				.IsUnicode(false);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.IntVotos)
				.HasPrecision(17, 8);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.IntCoef1)
				.HasPrecision(17, 8);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.IntCoef2)
				.HasPrecision(17, 8);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.IntCoef3)
				.HasPrecision(17, 8);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.IntCoef4)
				.HasPrecision(17, 8);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.IntCoef5)
				.HasPrecision(17, 8);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.Dias1)
				.IsUnicode(false);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.Incentivo1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.Dias2)
				.IsUnicode(false);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.Incentivo2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.Dias3)
				.IsUnicode(false);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.Incentivo3)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblLocales>()
				.Property(e => e.IntFactor1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblLocales>()
				.HasMany(e => e.TblAsambleasDetalle)
				.WithRequired(e => e.TblLocales)
				.HasForeignKey(e => e.StrLocal);

			modelBuilder.Entity<TblLocales>()
				.HasMany(e => e.TblDocumentos)
				.WithRequired(e => e.TblLocales)
				.HasForeignKey(e => e.StrLocal)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblLocales>()
				.HasMany(e => e.TblFacturaSerie)
				.WithRequired(e => e.TblLocales)
				.HasForeignKey(e => e.StrLocal);

			modelBuilder.Entity<TblLocales>()
				.HasMany(e => e.TblLocalesApertura)
				.WithRequired(e => e.TblLocales)
				.HasForeignKey(e => e.Local);

			modelBuilder.Entity<TblLocales>()
				.HasMany(e => e.TblLocalesPropietarios)
				.WithRequired(e => e.TblLocales)
				.HasForeignKey(e => e.StrLocal);

			modelBuilder.Entity<TblLocalesApertura>()
				.Property(e => e.Local)
				.IsUnicode(false);

			modelBuilder.Entity<TblLocalesApertura>()
				.Property(e => e.HoraAp)
				.IsUnicode(false);

			modelBuilder.Entity<TblLocalesApertura>()
				.Property(e => e.Funcionario)
				.IsUnicode(false);

			modelBuilder.Entity<TblLocalesApertura>()
				.Property(e => e.Observaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblLocalesPropietarios>()
				.Property(e => e.StrLocal)
				.IsUnicode(false);

			modelBuilder.Entity<TblLocalesPropietarios>()
				.Property(e => e.StrPropietario)
				.IsUnicode(false);

			modelBuilder.Entity<TblLocalesPropietarios>()
				.Property(e => e.IntPorcentaje)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblLogCopias>()
				.Property(e => e.StrUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblLogCopias>()
				.Property(e => e.StrRutaCopias)
				.IsUnicode(false);

			modelBuilder.Entity<TblLogCopias>()
				.Property(e => e.StrAplicativo)
				.IsUnicode(false);

			modelBuilder.Entity<TblLotes>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblLotes>()
				.Property(e => e.StrLote)
				.IsUnicode(false);

			modelBuilder.Entity<TblLotes>()
				.Property(e => e.StrTalla)
				.IsUnicode(false);

			modelBuilder.Entity<TblLotes>()
				.Property(e => e.StrColor)
				.IsUnicode(false);

			modelBuilder.Entity<TblLotes>()
				.Property(e => e.IntDescuentoMax)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblLotes>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblLotes>()
				.Property(e => e.IntFactor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblLotes>()
				.Property(e => e.StrUbicacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblLotes>()
				.Property(e => e.StrUltUbicacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblLotes>()
				.Property(e => e.StrUsuarioUbico)
				.IsUnicode(false);

			modelBuilder.Entity<TblLotes>()
				.Property(e => e.IntPeso)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblLotes>()
				.Property(e => e.StrEAN)
				.IsUnicode(false);

			modelBuilder.Entity<TblLotes>()
				.Property(e => e.StrSKU)
				.IsUnicode(false);

			modelBuilder.Entity<TblLotes>()
				.Property(e => e.IntPrecio)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblLotes>()
				.HasMany(e => e.TblDetalleDocumentos)
				.WithRequired(e => e.TblLotes)
				.HasForeignKey(e => new { e.StrProducto, e.StrLote, e.StrTalla, e.StrColor })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblLotes>()
				.HasMany(e => e.TblFisico)
				.WithRequired(e => e.TblLotes)
				.HasForeignKey(e => new { e.StrProducto, e.StrLote, e.StrTalla, e.StrColor });

			modelBuilder.Entity<TblLotes>()
				.HasMany(e => e.TblFisicoTmp)
				.WithRequired(e => e.TblLotes)
				.HasForeignKey(e => new { e.StrProducto, e.StrLote, e.StrTalla, e.StrColor });

			modelBuilder.Entity<TblMaximoMinimo>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblMaximoMinimo>()
				.Property(e => e.IntBodega)
				.IsUnicode(false);

			modelBuilder.Entity<TblMaximoMinimo>()
				.Property(e => e.IntMaximo)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMaximoMinimo>()
				.Property(e => e.IntMinimo)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMaximoMinimo>()
				.Property(e => e.StrUbicacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblMaxMinInf>()
				.Property(e => e.StrUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblMaxMinInf>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblMaxMinInf>()
				.Property(e => e.IntBodega)
				.IsUnicode(false);

			modelBuilder.Entity<TblMaxMinInf>()
				.Property(e => e.IntSaldo)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMaxMinInf>()
				.Property(e => e.IntMaximo)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMaxMinInf>()
				.Property(e => e.IntMinimo)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMaxMinInf>()
				.Property(e => e.IntMenMin)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMaxMinInf>()
				.Property(e => e.IntMayMax)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMaxMinInf>()
				.Property(e => e.IntUnEmp)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMaxMinInf>()
				.Property(e => e.IntPromedio)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMaxMinInf>()
				.Property(e => e.IntTransito)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMaxMinInf>()
				.Property(e => e.StrProveedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblMaxMinInf>()
				.Property(e => e.IntPrecioCompra)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMaxMinInf>()
				.Property(e => e.IntReorden)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMaxMinInf>()
				.Property(e => e.StrMoneda)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMConceptos>()
				.Property(e => e.StrIdConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMConceptos>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMConceptos>()
				.HasMany(e => e.TblMMConceptosFormato)
				.WithRequired(e => e.TblMMConceptos)
				.HasForeignKey(e => e.StrConcepto);

			modelBuilder.Entity<TblMMConceptos>()
				.HasMany(e => e.TblMMParametros)
				.WithRequired(e => e.TblMMConceptos)
				.HasForeignKey(e => e.StrConcepto);

			modelBuilder.Entity<TblMMConceptosFormato>()
				.Property(e => e.StrConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMConceptosFormato>()
				.Property(e => e.StrFormato)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrFormato)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrTipoDoc)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrNit)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrDv)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrPApellido)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrSApellido)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrPNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrSNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrRazSocial)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrDireccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrDpto)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrMunicipio)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrPais)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrEmail)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor1)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor2)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor3)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor4)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor5)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor6)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor7)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor8)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor9)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor10)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor11)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor12)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor13)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor14)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor15)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor16)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor17)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor18)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrTipoDoc2)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrNit2)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrDv2)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrPApellido2)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrSApellido2)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrPNombre2)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrSNombre2)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrRazSocial2)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrDireccion2)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrDpto2)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrMunicipio2)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrPais2)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.StrDpto3)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor19)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor20)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor21)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor22)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor23)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor24)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor25)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatos>()
				.Property(e => e.IntValor26)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TblMMDatosEnca>()
				.Property(e => e.StrFormato)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMFormatos>()
				.Property(e => e.StrIdFormato)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMFormatos>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMFormatos>()
				.HasMany(e => e.TblMMConceptosFormato)
				.WithRequired(e => e.TblMMFormatos)
				.HasForeignKey(e => e.StrFormato);

			modelBuilder.Entity<TblMMFormatos>()
				.HasMany(e => e.TblMMParametros)
				.WithRequired(e => e.TblMMFormatos)
				.HasForeignKey(e => e.StrFormato);

			modelBuilder.Entity<TblMMFormatosValor>()
				.Property(e => e.StrFormato)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMFormatosValor>()
				.Property(e => e.StrCodigo)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMFormatosValor>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMParametros>()
				.Property(e => e.StrFormato)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMParametros>()
				.Property(e => e.StrConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMParametros>()
				.Property(e => e.StrCuenta)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMParametros>()
				.Property(e => e.StrCuentaF)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMParametros>()
				.Property(e => e.IntTope)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMMTemporal>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMTemporal>()
				.Property(e => e.StrConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblMMTemporal>()
				.Property(e => e.IntValorX)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMMTemporal>()
				.Property(e => e.IntBaseX)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMMTemporal>()
				.Property(e => e.IntDebitoX)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMMTemporal>()
				.Property(e => e.IntCreditoX)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMMTemporal>()
				.Property(e => e.IntValor1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMMTemporal>()
				.Property(e => e.IntValor2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMMTemporal>()
				.Property(e => e.IntValor3)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMMTemporal>()
				.Property(e => e.IntValor4)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMMTemporal>()
				.Property(e => e.IntValor5)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMMTemporal>()
				.Property(e => e.IntValor6)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMMTemporal>()
				.Property(e => e.IntValor7)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMMTemporal>()
				.Property(e => e.IntValor8)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMMTemporal>()
				.Property(e => e.IntValor9)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblModelos>()
				.Property(e => e.StrModelo)
				.IsUnicode(false);

			modelBuilder.Entity<TblModelos>()
				.Property(e => e.StrNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblMonedas>()
				.Property(e => e.StrIdMoneda)
				.IsUnicode(false);

			modelBuilder.Entity<TblMonedas>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblMonedas>()
				.Property(e => e.StrCodigoMonedaIso)
				.IsUnicode(false);

			modelBuilder.Entity<TblMonedas>()
				.HasMany(e => e.TblCambioMonedas)
				.WithRequired(e => e.TblMonedas)
				.HasForeignKey(e => e.StrMoneda);

			modelBuilder.Entity<TblMonedas>()
				.HasMany(e => e.TblDocumentos)
				.WithRequired(e => e.TblMonedas)
				.HasForeignKey(e => e.StrMoneda)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblMonedas>()
				.HasMany(e => e.TblProductos)
				.WithRequired(e => e.TblMonedas)
				.HasForeignKey(e => e.StrMoneda)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblMotivosRechCot>()
				.Property(e => e.StrCodMotivo)
				.IsUnicode(false);

			modelBuilder.Entity<TblMotivosRechCot>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblMovimientosCaja>()
				.Property(e => e.StrIdCaja)
				.IsUnicode(false);

			modelBuilder.Entity<TblMovimientosCaja>()
				.Property(e => e.StrIdUsuarioA)
				.IsUnicode(false);

			modelBuilder.Entity<TblMovimientosCaja>()
				.Property(e => e.StrIdUsuarioC)
				.IsUnicode(false);

			modelBuilder.Entity<TblMovimientosCaja>()
				.Property(e => e.IntBase)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMovimientosCaja>()
				.Property(e => e.IntVentas)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMovimientosCaja>()
				.Property(e => e.IntRecaudos)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMovimientosCaja>()
				.Property(e => e.IntRetiros)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMovimientosCaja>()
				.Property(e => e.IntSaldo)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblMovimientosCaja>()
				.HasMany(e => e.TblDetalleMovCaja)
				.WithOptional(e => e.TblMovimientosCaja)
				.HasForeignKey(e => e.IntIdRegCaja);

			modelBuilder.Entity<TblNetos>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblNetos>()
				.Property(e => e.intValorPagos)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNetos>()
				.Property(e => e.intValorDeducciones)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNetos>()
				.Property(e => e.intValorNetos)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNetos>()
				.Property(e => e.StrEntidadF)
				.IsUnicode(false);

			modelBuilder.Entity<TblNetos>()
				.Property(e => e.StrDocumento)
				.IsUnicode(false);

			modelBuilder.Entity<TblNetos>()
				.Property(e => e.StrValorLetras)
				.IsUnicode(false);

			modelBuilder.Entity<TblNetos>()
				.Property(e => e.StrBancoOr)
				.IsUnicode(false);

			modelBuilder.Entity<TblNetos>()
				.Property(e => e.IntSalario)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNivelEvento>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblNivelEvento>()
				.HasMany(e => e.TblEventos)
				.WithOptional(e => e.TblNivelEvento)
				.HasForeignKey(e => e.IntNivel);

			modelBuilder.Entity<TblNoLiquidables>()
				.Property(e => e.StrConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblNoLiquidables>()
				.Property(e => e.StrRegimen)
				.IsUnicode(false);

			modelBuilder.Entity<TblNoLiquidables>()
				.Property(e => e.StrCargo)
				.IsUnicode(false);

			modelBuilder.Entity<TblNoLiquidables>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblNoLiquidables>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblNoLiquidables>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblNoLiquidables>()
				.Property(e => e.StrSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblNominaDian>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblNominaDian>()
				.Property(e => e.StrDocumento)
				.IsUnicode(false);

			modelBuilder.Entity<TblNominaDian>()
				.Property(e => e.intValorPagos)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNominaDian>()
				.Property(e => e.intValorDeducciones)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNominaDian>()
				.Property(e => e.intValorNetos)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNominaDian>()
				.Property(e => e.StrRutaPDF)
				.IsUnicode(false);

			modelBuilder.Entity<TblNominaDian>()
				.Property(e => e.StrRutaXML)
				.IsUnicode(false);

			modelBuilder.Entity<TblNominaDian>()
				.Property(e => e.StrUrlAuditoria)
				.IsUnicode(false);

			modelBuilder.Entity<TblNominaDian>()
				.Property(e => e.StrNominaECude)
				.IsUnicode(false);

			modelBuilder.Entity<TblNominaDian>()
				.Property(e => e.Strmensaje)
				.IsUnicode(false);

			modelBuilder.Entity<TblNominaDian>()
				.Property(e => e.StrNominaDianGuid)
				.IsUnicode(false);

			modelBuilder.Entity<TblNominaDianAjuste>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblNominaDianAjuste>()
				.Property(e => e.StrDocumento)
				.IsUnicode(false);

			modelBuilder.Entity<TblNominaDianAjuste>()
				.Property(e => e.StrDocumentoPpal)
				.IsUnicode(false);

			modelBuilder.Entity<TblNominaDianAjuste>()
				.Property(e => e.intValorPagos)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNominaDianAjuste>()
				.Property(e => e.intValorDeducciones)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNominaDianAjuste>()
				.Property(e => e.intValorNetos)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNominaDianAjuste>()
				.Property(e => e.StrRutaPDF)
				.IsUnicode(false);

			modelBuilder.Entity<TblNominaDianAjuste>()
				.Property(e => e.StrRutaXML)
				.IsUnicode(false);

			modelBuilder.Entity<TblNominaDianAjuste>()
				.Property(e => e.StrUrlAuditoria)
				.IsUnicode(false);

			modelBuilder.Entity<TblNominaDianAjuste>()
				.Property(e => e.StrNominaECude)
				.IsUnicode(false);

			modelBuilder.Entity<TblNominaDianAjuste>()
				.Property(e => e.Strmensaje)
				.IsUnicode(false);

			modelBuilder.Entity<TblNominaDianAjuste>()
				.Property(e => e.StrNominaDianGuid)
				.IsUnicode(false);

			modelBuilder.Entity<TblNoServicio>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblNoServicio>()
				.Property(e => e.StrReferencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblNotasEF>()
				.Property(e => e.StrNota)
				.IsUnicode(false);

			modelBuilder.Entity<TblNotasEF>()
				.Property(e => e.StrTitulo)
				.IsUnicode(false);

			modelBuilder.Entity<TblNotasEF>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblNotasUGPP>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblNotasUGPP>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesDocumentos>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesDocumentos>()
				.Property(e => e.StrVinculado)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesDocumentos>()
				.Property(e => e.StrDoc)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesDocumentos>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesDocumentos>()
				.Property(e => e.StrLote)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesDocumentos>()
				.Property(e => e.StrSerie)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesDocumentos>()
				.Property(e => e.StrSerie1)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesDocumentos>()
				.Property(e => e.StrDocumentoRef)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesDocumentos>()
				.Property(e => e.IntCantidad)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNovedadesDocumentos>()
				.Property(e => e.IntFactor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNovedadesDocumentos>()
				.Property(e => e.IntCantidadAgrupada)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNovedadesDocumentos>()
				.Property(e => e.IntValorUnitario)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNovedadesDocumentos>()
				.Property(e => e.IntBase)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNovedadesDocumentos>()
				.Property(e => e.StrVendedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesDocumentos>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesDocumentos>()
				.Property(e => e.StrMoneda)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesDocumentos>()
				.Property(e => e.IntDescuento)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNovedadesDocumentos>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesG>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesG>()
				.Property(e => e.StrConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesG>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesG>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesG>()
				.Property(e => e.StrSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesG>()
				.Property(e => e.IntHorasW)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNovedadesG>()
				.Property(e => e.IntHoras)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNovedadesG>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNovedadesG>()
				.Property(e => e.IntAcu)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNovedadesG>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesP>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesP>()
				.Property(e => e.StrConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesP>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesP>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesP>()
				.Property(e => e.StrSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesP>()
				.Property(e => e.IntHorasW)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNovedadesP>()
				.Property(e => e.IntHoras)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNovedadesP>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNovedadesP>()
				.Property(e => e.IntAcu)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNovedadesP>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesTurnoG>()
				.Property(e => e.StrConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesTurnoG>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesTurnoG>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesTurnoG>()
				.Property(e => e.StrSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesTurnoG>()
				.Property(e => e.IntHorasW)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNovedadesTurnoG>()
				.Property(e => e.IntHoras)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNovedadesTurnoG>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNovedadesTurnoG>()
				.Property(e => e.IntAcu)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNovedadesTurnoG>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesTurnoP>()
				.Property(e => e.StrConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesTurnoP>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesTurnoP>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesTurnoP>()
				.Property(e => e.StrSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblNovedadesTurnoP>()
				.Property(e => e.IntHorasW)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNovedadesTurnoP>()
				.Property(e => e.IntHoras)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNovedadesTurnoP>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNovedadesTurnoP>()
				.Property(e => e.IntAcu)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblNovedadesTurnoP>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpcExtrasXPerfil>()
				.Property(e => e.Perfil)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpcExtrasXPerfil>()
				.Property(e => e.StrValor)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpcExtrasXUsuario>()
				.Property(e => e.Usuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpcExtrasXUsuario>()
				.Property(e => e.StrValor)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpciones>()
				.Property(e => e.IdOpcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpciones>()
				.Property(e => e.Descripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpciones>()
				.Property(e => e.Menu)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpciones>()
				.Property(e => e.control)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpciones>()
				.Property(e => e.OpcionPadre)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpciones>()
				.Property(e => e.StrUrl)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpciones>()
				.Property(e => e.StrClaseCss)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpciones>()
				.HasMany(e => e.TblOpcXPerfil)
				.WithRequired(e => e.TblOpciones)
				.HasForeignKey(e => new { e.Aplicacion, e.Opcion });

			modelBuilder.Entity<TblOpciones>()
				.HasMany(e => e.TblOpcXUsuario)
				.WithRequired(e => e.TblOpciones)
				.HasForeignKey(e => new { e.Aplicacion, e.Opcion });

			modelBuilder.Entity<TblOpcionesAyuda>()
				.Property(e => e.IdOpcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpcionesAyuda>()
				.Property(e => e.Descripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpcionesAyudaGuiada>()
				.Property(e => e.IdOpcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpcionesAyudaGuiada>()
				.Property(e => e.Descripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpcionesAyudaGuiada>()
				.Property(e => e.StrElement)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpcionesAyudaGuiada>()
				.Property(e => e.StrPath)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpcionesAyudaGuiada>()
				.Property(e => e.StrPlacement)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpcRapXUsuario>()
				.Property(e => e.Opcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpcRapXUsuario>()
				.Property(e => e.Usuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpcXPerfil>()
				.Property(e => e.Opcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpcXPerfil>()
				.Property(e => e.Perfil)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpcXUsuario>()
				.Property(e => e.Opcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblOpcXUsuario>()
				.Property(e => e.Usuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblOperaciones>()
				.Property(e => e.StrOperacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.IdOportunidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.Nombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.Direccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.Telefono)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.StrCelular)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.Email)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.Contacto)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.Cargo)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.Emailcontacto)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.Usuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.Interes)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.PrActual)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.Satisfaccion)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.Fuente)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.Vendedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.Parametro1)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.Parametro2)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.PrCompetidor)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.Estado)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.Resultado)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.Causa)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.Observaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.Contacto2)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.TelContacto2)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.StrCrmParametro1)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.Property(e => e.StrCrmParametro2)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidades>()
				.HasMany(e => e.TblDocumentos)
				.WithRequired(e => e.TblOportunidades)
				.HasForeignKey(e => e.StrOportunidad)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblOportunidades>()
				.HasMany(e => e.TblOportunidadesEntradas)
				.WithRequired(e => e.TblOportunidades)
				.HasForeignKey(e => e.StrOportunidad)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblOportunidadesEdades>()
				.Property(e => e.StrIdOportunidadesEdades)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidadesEdades>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidadesEdades>()
				.HasMany(e => e.TblOportunidadesEntradas)
				.WithRequired(e => e.TblOportunidadesEdades)
				.HasForeignKey(e => e.StrEdad)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblOportunidadesEntradas>()
				.Property(e => e.StrEdad)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidadesEntradas>()
				.Property(e => e.StrReferenciaLinea)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidadesEntradas>()
				.Property(e => e.StrReferenciaMarca)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidadesEntradas>()
				.Property(e => e.StrPresupuesto)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidadesEntradas>()
				.Property(e => e.StrVendedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidadesEntradas>()
				.Property(e => e.StrFuente)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidadesEntradas>()
				.Property(e => e.StrOportunidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidadesEntradas>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidadesPresupuesto>()
				.Property(e => e.StrIdOportunidadesPresupuesto)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidadesPresupuesto>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblOportunidadesPresupuesto>()
				.HasMany(e => e.TblOportunidadesEntradas)
				.WithRequired(e => e.TblOportunidadesPresupuesto)
				.HasForeignKey(e => e.StrPresupuesto)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblPagoEConfirmacion>()
				.Property(e => e.StrIdPlataforma)
				.IsUnicode(false);

			modelBuilder.Entity<TblPagoEConfirmacion>()
				.Property(e => e.StrIdHgi)
				.IsUnicode(false);

			modelBuilder.Entity<TblPagoEConfirmacion>()
				.Property(e => e.StrTicketID)
				.IsUnicode(false);

			modelBuilder.Entity<TblPagoEConfirmacion>()
				.Property(e => e.StrTransaccionPago)
				.IsUnicode(false);

			modelBuilder.Entity<TblPagoEConfirmacion>()
				.Property(e => e.StrCliente)
				.IsUnicode(false);

			modelBuilder.Entity<TblPagoEConfirmacion>()
				.Property(e => e.StrCampo1)
				.IsUnicode(false);

			modelBuilder.Entity<TblPagoEConfirmacion>()
				.Property(e => e.StrCampo2)
				.IsUnicode(false);

			modelBuilder.Entity<TblPagoEConfirmacion>()
				.Property(e => e.StrCampo3)
				.IsUnicode(false);

			modelBuilder.Entity<TblPagoEConfirmacion>()
				.Property(e => e.StrCodigoBanco)
				.IsUnicode(false);

			modelBuilder.Entity<TblPagoEConfirmacion>()
				.Property(e => e.StrCodigoFranquicia)
				.IsUnicode(false);

			modelBuilder.Entity<TblPagoEConfirmacion>()
				.Property(e => e.IntValorPago)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPagoEConfirmacion>()
				.Property(e => e.StrMensaje)
				.IsUnicode(false);

			modelBuilder.Entity<TblPagoEConfirmacion>()
				.Property(e => e.StrCodigoBancoPago)
				.IsUnicode(false);

			modelBuilder.Entity<TblPagoEDocumentos>()
				.Property(e => e.StrIdPlataforma)
				.IsUnicode(false);

			modelBuilder.Entity<TblPagoEDocumentos>()
				.Property(e => e.StrIdHgi)
				.IsUnicode(false);

			modelBuilder.Entity<TblPagoEDocumentos>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblPagoEDocumentos>()
				.Property(e => e.StrIdBanco)
				.IsUnicode(false);

			modelBuilder.Entity<TblPagoEDocumentos>()
				.Property(e => e.IntValorPago)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPagosEmpleado>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblParAjustesInflacion>()
				.Property(e => e.StrCAjustar)
				.IsUnicode(false);

			modelBuilder.Entity<TblParAjustesInflacion>()
				.Property(e => e.StrCDebito)
				.IsUnicode(false);

			modelBuilder.Entity<TblParAjustesInflacion>()
				.Property(e => e.StrCCredito)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosCia>()
				.Property(e => e.StrRutaPublica)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosCia>()
				.Property(e => e.StrUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosCia>()
				.Property(e => e.StrClave)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosCia>()
				.Property(e => e.StrUrlPlataformaServicios)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosCia>()
				.Property(e => e.StrUsuarioHgi)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosCia>()
				.Property(e => e.StrUsuarioEnvios)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosCia>()
				.Property(e => e.StrClaveEnvios)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosCia>()
				.Property(e => e.StrApiKey)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosCia>()
				.Property(e => e.StrUrlServiciosWeb)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosComisiones>()
				.Property(e => e.StrVendedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosComisiones>()
				.Property(e => e.StrTipo)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosComisiones>()
				.Property(e => e.IntValorVenta)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblParametrosComisiones>()
				.Property(e => e.IntComVenta)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblParametrosComisiones>()
				.Property(e => e.IntValorRecaudo)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblParametrosComisiones>()
				.Property(e => e.IntComRecaudo1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblParametrosComisiones>()
				.Property(e => e.IntComRecaudo2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblParametrosComisiones>()
				.Property(e => e.IntComRecaudo3)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblParametrosComisiones>()
				.Property(e => e.IntComRecaudo4)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblParametrosComisiones>()
				.Property(e => e.IntComRecaudo5)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblParametrosComisiones>()
				.Property(e => e.IntComRecaudo6)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblParametrosComisiones>()
				.Property(e => e.IntComRecaudo7)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblParametrosComisionFPago>()
				.Property(e => e.StrVendedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosComisionFPago>()
				.Property(e => e.StrTipo)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosComisionFPago>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblParametrosComisionFPago>()
				.Property(e => e.IntComision)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.IntValor)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.StrFPago)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.IntTipoTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.IntRegimenTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.IntResp05)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.StrParametro1Tercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.StrTarActividad)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.StrCartera)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.StrVendedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.StrLinea)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.StrIva)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.StrImpuesto1)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.StrIRetFte)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.StrSucursalF)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.StrCCostoF)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.IntPorcentaje)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.StrCuentaPCGA)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.StrCuentaNIIF)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.StrSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.StrDocumento)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.StrDocRef)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.StrNit)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.StrTercero2)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.StrAgrupar)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.StrDetalle)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.IntBase)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadAdm>()
				.Property(e => e.IntBase2)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadNom>()
				.Property(e => e.StrConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadNom>()
				.Property(e => e.IntValor)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadNom>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadNom>()
				.Property(e => e.StrCcosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadNom>()
				.Property(e => e.StrSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadNom>()
				.Property(e => e.StrEPPF)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadNom>()
				.Property(e => e.IntPorcentaje)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblParametrosContabilidadNom>()
				.Property(e => e.StrCuentaPCGA)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadNom>()
				.Property(e => e.StrCuentaNIIF)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadNom>()
				.Property(e => e.StrComprobante)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadNom>()
				.Property(e => e.StrDocumento)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadNom>()
				.Property(e => e.StrDocRef)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadNom>()
				.Property(e => e.StrNit)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadNom>()
				.Property(e => e.StrTercero2)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadNom>()
				.Property(e => e.StrSucursalCon)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadNom>()
				.Property(e => e.StrCcostoCon)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadNom>()
				.Property(e => e.StrSubCCostoCon)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadNom>()
				.Property(e => e.IntBase)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadNom>()
				.Property(e => e.IntRegimen)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadNom>()
				.Property(e => e.StrDetalle)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosContabilidadNom>()
				.Property(e => e.StrAgrupar)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosCorreo>()
				.Property(e => e.StrtipoCorreo)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosCorreo>()
				.Property(e => e.StrMailEnvio)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosCorreo>()
				.Property(e => e.StrMailEnvioNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosCorreo>()
				.Property(e => e.StrCuentaEnvio)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosCorreo>()
				.Property(e => e.StrPwdMailEnvio)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosCorreo>()
				.Property(e => e.StrHostEnvio)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosCorreo>()
				.Property(e => e.StrMailEnvioCCO)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosMesas>()
				.Property(e => e.StrMesa)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosMesas>()
				.Property(e => e.StrMesaUnida)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosMesas>()
				.Property(e => e.StrEstablecimiento)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosSms>()
				.Property(e => e.StrSerial)
				.IsUnicode(false);

			modelBuilder.Entity<TblParametrosSms>()
				.Property(e => e.StrHostEnvio)
				.IsUnicode(false);

			modelBuilder.Entity<TblParAperturaNIIF>()
				.Property(e => e.StrCuentaPCGA)
				.IsUnicode(false);

			modelBuilder.Entity<TblParAperturaNIIF>()
				.Property(e => e.StrCuentaNIIF)
				.IsUnicode(false);

			modelBuilder.Entity<TblParAperturaNIIF>()
				.Property(e => e.StrDetalle)
				.IsUnicode(false);

			modelBuilder.Entity<TblParCierreAnual>()
				.Property(e => e.StrCInicial)
				.IsUnicode(false);

			modelBuilder.Entity<TblParCierreAnual>()
				.Property(e => e.StrCFinal)
				.IsUnicode(false);

			modelBuilder.Entity<TblParCierreAnual>()
				.Property(e => e.StrCDestino)
				.IsUnicode(false);

			modelBuilder.Entity<TblParCierreAnual>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblParDeterioroCartera>()
				.Property(e => e.StrTipoTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblParDeterioroCartera>()
				.Property(e => e.StrClase)
				.IsUnicode(false);

			modelBuilder.Entity<TblParDeterioroCartera>()
				.Property(e => e.IntPorcentaje)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblParDiferidos>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblParDiferidos>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblParDiferidos>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblParDiferidos>()
				.Property(e => e.StrSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblParDiferidos>()
				.Property(e => e.StrDocumento)
				.IsUnicode(false);

			modelBuilder.Entity<TblParDiferidos>()
				.Property(e => e.StrCuentaDep)
				.IsUnicode(false);

			modelBuilder.Entity<TblParDiferidos>()
				.Property(e => e.StrCuentaGasto)
				.IsUnicode(false);

			modelBuilder.Entity<TblParDiferidos>()
				.Property(e => e.StrCuentaCredito)
				.IsUnicode(false);

			modelBuilder.Entity<TblParDiferidos>()
				.Property(e => e.StrDetalle)
				.IsUnicode(false);

			modelBuilder.Entity<TblParDiferidos>()
				.Property(e => e.IntVrDiferido)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblParDiferidos>()
				.Property(e => e.IntAmortizacion)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblParDiferidos>()
				.Property(e => e.IntAmortizacionMes)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblParDiferidos>()
				.Property(e => e.IntSaldo)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblParDisCosto>()
				.Property(e => e.StrCAjustar)
				.IsUnicode(false);

			modelBuilder.Entity<TblParDisCosto>()
				.Property(e => e.StrCAjusteC)
				.IsUnicode(false);

			modelBuilder.Entity<TblParDisCosto>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblParDisCosto>()
				.Property(e => e.StrCAjInfl)
				.IsUnicode(false);

			modelBuilder.Entity<TblParDisValores>()
				.Property(e => e.StrCAjustar)
				.IsUnicode(false);

			modelBuilder.Entity<TblParDisValores>()
				.Property(e => e.StrCAjusteC)
				.IsUnicode(false);

			modelBuilder.Entity<TblParentesco>()
				.Property(e => e.StrIdParentesco)
				.IsUnicode(false);

			modelBuilder.Entity<TblParentesco>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblParentesco>()
				.HasMany(e => e.TblContactos)
				.WithOptional(e => e.TblParentesco)
				.HasForeignKey(e => e.StrParentesco);

			modelBuilder.Entity<TblParIndirectos>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblParIndirectos>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblParIndirectos>()
				.Property(e => e.StrSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblParIndirectos>()
				.Property(e => e.StrCBase)
				.IsUnicode(false);

			modelBuilder.Entity<TblParIndirectos>()
				.Property(e => e.StrCDebito)
				.IsUnicode(false);

			modelBuilder.Entity<TblParIndirectos>()
				.Property(e => e.StrCCredito)
				.IsUnicode(false);

			modelBuilder.Entity<TblParIndirectos>()
				.Property(e => e.StrSucursalDes)
				.IsUnicode(false);

			modelBuilder.Entity<TblParIndirectos>()
				.Property(e => e.StrCCostoDes)
				.IsUnicode(false);

			modelBuilder.Entity<TblParIndirectos>()
				.Property(e => e.StrSubCCostoDes)
				.IsUnicode(false);

			modelBuilder.Entity<TblParIndirectos>()
				.Property(e => e.IntPorcentaje)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblParInstrumentosF>()
				.Property(e => e.StrCuentaOrigen)
				.IsUnicode(false);

			modelBuilder.Entity<TblParInstrumentosF>()
				.Property(e => e.IntTasa)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblParInstrumentosF>()
				.Property(e => e.StrCuentaDebito)
				.IsUnicode(false);

			modelBuilder.Entity<TblParInstrumentosF>()
				.Property(e => e.StrCuentaCredito)
				.IsUnicode(false);

			modelBuilder.Entity<TblParInstrumentosF>()
				.Property(e => e.StrDetalle)
				.IsUnicode(false);

			modelBuilder.Entity<TblPendientesDoc>()
				.Property(e => e.StrPendiente)
				.IsUnicode(false);

			modelBuilder.Entity<TblPerfiles>()
				.Property(e => e.IdPerfil)
				.IsUnicode(false);

			modelBuilder.Entity<TblPerfiles>()
				.Property(e => e.Descripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlanContableNIIF>()
				.Property(e => e.StrIdCuenta)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlanContableNIIF>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlanContableNIIF>()
				.Property(e => e.IntPorcentaje)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPlanContableNIIF>()
				.Property(e => e.StrCuentaEQ)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlanContableNIIF>()
				.HasMany(e => e.TblConDetalleDocumentos)
				.WithRequired(e => e.TblPlanContableNIIF)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrCuentaNIIF })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblPlanContableNIIF>()
				.HasMany(e => e.TblDetalleDocumentosGastos)
				.WithRequired(e => e.TblPlanContableNIIF)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrCuentaNIIF })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblPlanContableNIIF>()
				.HasMany(e => e.TblDetallePagos)
				.WithOptional(e => e.TblPlanContableNIIF)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrCuentaNIIF });

			modelBuilder.Entity<TblPlanContablePCGA>()
				.Property(e => e.StrIdCuenta)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlanContablePCGA>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlanContablePCGA>()
				.Property(e => e.IntPorcentaje)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPlanContablePCGA>()
				.Property(e => e.StrCuentaEQ)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlanContablePCGA>()
				.HasMany(e => e.TblConDetalleDocumentos)
				.WithRequired(e => e.TblPlanContablePCGA)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrCuentaPCGA })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblPlanContablePCGA>()
				.HasMany(e => e.TblDetalleDocumentosGastos)
				.WithRequired(e => e.TblPlanContablePCGA)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrCuentaPCGA })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblPlanContablePCGA>()
				.HasMany(e => e.TblDetallePagos)
				.WithOptional(e => e.TblPlanContablePCGA)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrCuentaPCGA });

			modelBuilder.Entity<TblPlanContablePCGA>()
				.HasMany(e => e.TblPresupuesto)
				.WithRequired(e => e.TblPlanContablePCGA)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrCuenta })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblPlantillaCorreo>()
				.Property(e => e.StrTitulo)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillaCorreo>()
				.Property(e => e.StrMensaje)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.Informe)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.Usuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.Plantilla)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.Titulo)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrFuenteNom)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.IntFuenteTam)
				.HasPrecision(5, 2);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrCampo1)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrCampo2)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrCampo3)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrCampo4)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrCampo5)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrCampo6)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrCampo7)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrCampo8)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrCampo9)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrOrden1)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrOrden2)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrOrden3)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrOrden4)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrOrden5)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrOrden6)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrOrden7)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrOrden8)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrOrden9)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrTexto1)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrTexto2)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrTexto3)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrTexto4)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrTexto5)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrTexto6)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrTexto7)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrTexto8)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrTexto9)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrCol1)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrCol2)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrCol3)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrCol4)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrCol5)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrCol6)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrCol7)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrCol8)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrCol9)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrCol10)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrTxt1)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrTxt2)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrTxt3)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrTxt4)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrTxt5)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrTxt6)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrTxt7)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrTxt8)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillas>()
				.Property(e => e.StrTxt9)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillasGr>()
				.Property(e => e.Grafico)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillasGr>()
				.Property(e => e.Usuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillasGr>()
				.Property(e => e.Plantilla)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillasGr>()
				.Property(e => e.Campo)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillasGr>()
				.Property(e => e.ValorCampo)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillasReportes>()
				.Property(e => e.StrUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillasReportes>()
				.Property(e => e.StrPlantilla)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillasReportes>()
				.Property(e => e.StrPlantillaFiltros)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlantillasReportes>()
				.Property(e => e.StrPlantillaCampos)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.StrTipoPlanilla)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.StrNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.ExoneracionParaf)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.ING)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.RET)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.TDE)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.TAE)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.TDP)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.TAP)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.VSP)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.VTE)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.VST)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.SLN)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntDiasSLN)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IGE)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntdiasIGE)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.LMA)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntDiasLMA)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.VAC)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.StrLicenciaRemunerada)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntDiasLicenciaRemunerada)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.AVP)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.VCP)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.StrCodAfp)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.StrCodAfpT)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.StrCodEps)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.StrCodEpsT)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.StrCodCCf)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntBasico)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IBCOtros)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntIBCP)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntIBCS)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntIBCRP)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntIBCCCF)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntIBCPF)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntTarP)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntCotP)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntApoVolCotP)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntApoVolEmpP)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntApoFspSSol)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntApoFspSSub)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntApovrNoRet)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntTarS)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntCotS)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntUpcAdic)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.StrAutIncEg)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntVrIncEg)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.StrAutIncLm)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntVrIncLm)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntTarRp)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntCtRP)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntCotRp)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntTarCC)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntCotCC)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntTarSena)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntCotSena)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntTarIcbf)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntCotIcbf)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntTarEsap)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntCotEsap)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntTarMen)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntCotMen)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.IntValorNoIBC)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.StrRiesgoAFP)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu2>()
				.Property(e => e.StrBeneficiarioPacto)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu4>()
				.Property(e => e.StrEps)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu4>()
				.Property(e => e.StrAutPI)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu4>()
				.Property(e => e.StrAutDLM)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu5>()
				.Property(e => e.StrArp)
				.IsUnicode(false);

			modelBuilder.Entity<TblPlu5>()
				.Property(e => e.StrAutPI)
				.IsUnicode(false);

			modelBuilder.Entity<TblPOSParametro1>()
				.Property(e => e.StrIdParametro)
				.IsUnicode(false);

			modelBuilder.Entity<TblPOSParametro1>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblPOSParametro2>()
				.Property(e => e.StrIdParametro)
				.IsUnicode(false);

			modelBuilder.Entity<TblPOSParametro2>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblPreciosXBodegas>()
				.Property(e => e.IntBodega)
				.IsUnicode(false);

			modelBuilder.Entity<TblPreciosXBodegas>()
				.Property(e => e.IntTipoTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblPreciosXBodegas>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblPreciosXBodegas>()
				.Property(e => e.IntValorUnitario)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPrecioUnitario>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblPresentacion>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblPresentacion>()
				.Property(e => e.StrUnidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblPresentacion>()
				.Property(e => e.IntCantidad)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresentacion>()
				.Property(e => e.IntPrecio1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresentacion>()
				.Property(e => e.IntPrecio2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresentacion>()
				.Property(e => e.IntPrecio3)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresentacion>()
				.Property(e => e.IntPrecio4)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresentacion>()
				.Property(e => e.IntPrecio5)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresentacion>()
				.Property(e => e.IntPrecio6)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresentacion>()
				.Property(e => e.IntPrecio7)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresentacion>()
				.Property(e => e.IntPrecio8)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresentacion>()
				.HasMany(e => e.TblDetalleDocumentos)
				.WithRequired(e => e.TblPresentacion)
				.HasForeignKey(e => new { e.StrProducto, e.StrUnidad })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblPrestaciones>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblPrestaciones>()
				.Property(e => e.IntCesantiasDiasBase)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPrestaciones>()
				.Property(e => e.IntCesantiasDias)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPrestaciones>()
				.Property(e => e.IntCesantiasValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPrestaciones>()
				.Property(e => e.IntCesantiasIntereses)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPrestaciones>()
				.Property(e => e.IntVacacionesDiasBase)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPrestaciones>()
				.Property(e => e.IntVacacionesDias)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPrestaciones>()
				.Property(e => e.IntVacacionesValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPrestamos>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblPrestamos>()
				.Property(e => e.StrConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblPrestamos>()
				.Property(e => e.IntTasa)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPrestamos>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblPrestamos>()
				.HasMany(e => e.TblSaldosNom)
				.WithRequired(e => e.TblPrestamos)
				.HasForeignKey(e => new { e.StrEmpleado, e.StrConcepto, e.IntDocumento })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblPresupuesto>()
				.Property(e => e.StrCuenta)
				.IsUnicode(false);

			modelBuilder.Entity<TblPresupuesto>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblPresupuesto>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblPresupuesto>()
				.Property(e => e.StrSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblPresupuesto>()
				.Property(e => e.IntTotal)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresupuesto>()
				.Property(e => e.IntValor1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresupuesto>()
				.Property(e => e.IntValor2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresupuesto>()
				.Property(e => e.IntValor3)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresupuesto>()
				.Property(e => e.IntValor4)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresupuesto>()
				.Property(e => e.IntValor5)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresupuesto>()
				.Property(e => e.IntValor6)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresupuesto>()
				.Property(e => e.IntValor7)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresupuesto>()
				.Property(e => e.IntValor8)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresupuesto>()
				.Property(e => e.IntValor9)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresupuesto>()
				.Property(e => e.IntValor10)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresupuesto>()
				.Property(e => e.IntValor11)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresupuesto>()
				.Property(e => e.IntValor12)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresupuesto>()
				.Property(e => e.IntValor13)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresupuestoCon>()
				.Property(e => e.StrCuenta)
				.IsUnicode(false);

			modelBuilder.Entity<TblPresupuestoCon>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblPresupuestoCon>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblPresupuestoCon>()
				.Property(e => e.StrSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblPresupuestoCon>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresupuestoVentas>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblPresupuestoVentas>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblPresupuestoVentas>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblPresupuestoVentas>()
				.Property(e => e.StrSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblPresupuestoVentas>()
				.Property(e => e.StrVendedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblPresupuestoVentas>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblPresupuestoVentas>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblPresupuestoVentas>()
				.Property(e => e.IntCantidad)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresupuestoVentas>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPresupuestoVentas>()
				.Property(e => e.StrDato0)
				.IsUnicode(false);

			modelBuilder.Entity<TblPresupuestoVentas>()
				.Property(e => e.StrLote)
				.IsUnicode(false);

			modelBuilder.Entity<TblPresupuestoVentas>()
				.Property(e => e.StrTalla)
				.IsUnicode(false);

			modelBuilder.Entity<TblPresupuestoVentas>()
				.Property(e => e.StrColor)
				.IsUnicode(false);

			modelBuilder.Entity<TblPrimaSem>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblPrimaSem>()
				.Property(e => e.IntSalario)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPrimaSem>()
				.Property(e => e.intValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPrioridadesEventos>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblPrioridadesEventos>()
				.HasMany(e => e.TblEventos)
				.WithOptional(e => e.TblPrioridadesEventos)
				.HasForeignKey(e => e.IntPrioridad);

			modelBuilder.Entity<TblProdActividad>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblProdActividad>()
				.Property(e => e.StrActividad)
				.IsUnicode(false);

			modelBuilder.Entity<TblProdActividad>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblProdParametro1>()
				.Property(e => e.StrIdPParametro1)
				.IsUnicode(false);

			modelBuilder.Entity<TblProdParametro1>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblProdParametro1>()
				.HasMany(e => e.TblProductos)
				.WithOptional(e => e.TblProdParametro1)
				.HasForeignKey(e => e.StrPParametro1);

			modelBuilder.Entity<TblProdParametro2>()
				.Property(e => e.StrIdPParametro)
				.IsUnicode(false);

			modelBuilder.Entity<TblProdParametro2>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblProdParametro2>()
				.HasMany(e => e.TblProductos)
				.WithOptional(e => e.TblProdParametro2)
				.HasForeignKey(e => e.StrPParametro2);

			modelBuilder.Entity<TblProdParametro3>()
				.Property(e => e.StrIdPParametro)
				.IsUnicode(false);

			modelBuilder.Entity<TblProdParametro3>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblProdParametro3>()
				.HasMany(e => e.TblProductos)
				.WithOptional(e => e.TblProdParametro3)
				.HasForeignKey(e => e.StrPParametro3);

			modelBuilder.Entity<TblProdParametro4>()
				.Property(e => e.StrIdPParametro)
				.IsUnicode(false);

			modelBuilder.Entity<TblProdParametro4>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblProdParametro4>()
				.HasMany(e => e.TblProductos)
				.WithOptional(e => e.TblProdParametro4)
				.HasForeignKey(e => e.StrPParametro4);

			modelBuilder.Entity<TblProdParametro5>()
				.Property(e => e.StrIdPParametro)
				.IsUnicode(false);

			modelBuilder.Entity<TblProdParametro5>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblProdParametro5>()
				.HasMany(e => e.TblProductos)
				.WithOptional(e => e.TblProdParametro5)
				.HasForeignKey(e => e.StrPParametro5);

			modelBuilder.Entity<TblProdParametro6>()
				.Property(e => e.StrIdPParametro)
				.IsUnicode(false);

			modelBuilder.Entity<TblProdParametro6>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblProdParametro6>()
				.HasMany(e => e.TblProductos)
				.WithOptional(e => e.TblProdParametro6)
				.HasForeignKey(e => e.StrPParametro6);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrIdProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.Strauxiliar)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrCodAlterno)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrProductoPpal)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrLinea)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrGrupo)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrClase)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrTipo)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrUnidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrUndCompra)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrMoneda)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrProveedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntPrecio1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntPrecio2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntPrecio3)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntPrecio4)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntPrecio5)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntPrecio6)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntPrecio7)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntPrecio8)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntPorDesc1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntPorDesc2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntPorDesc3)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntPorDesc4)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntPorDesc5)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntPorDesc6)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntPorDesc7)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntPorDesc8)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntImpConsumo)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntPrecioSug)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntPrecioCompra)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntIva)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntRetencion)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntImpuesto1)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntPorcentaje)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntPFactor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrDescripcion1)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrOrden)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrParam1)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrParam2)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrParam3)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrPParametro1)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrPParametro2)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrPParametro3)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrPParametro4)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrPParametro5)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrPParametro6)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntTotalCoef)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntDescuento)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntDescuentoMax)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntDescPromocion)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntControl)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.IntPeso)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrDescripcionCorta)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrConceptoPago)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrParam4)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrParam5)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrParam6)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrParam7)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrParam8)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrParam9)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.Property(e => e.StrDescripcionUrlEcomerce)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductos>()
				.HasMany(e => e.TblDetalleDocumentos)
				.WithRequired(e => e.TblProductos)
				.HasForeignKey(e => e.StrProducto)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblProductos>()
				.HasMany(e => e.TblEnsamble)
				.WithRequired(e => e.TblProductos)
				.HasForeignKey(e => e.StrProductoPPal)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblProductos>()
				.HasMany(e => e.TblEnsamble1)
				.WithRequired(e => e.TblProductos1)
				.HasForeignKey(e => e.StrProductoSecundario)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblProductos>()
				.HasMany(e => e.TblFacturaSerie)
				.WithRequired(e => e.TblProductos)
				.HasForeignKey(e => e.StrProducto);

			modelBuilder.Entity<TblProductos>()
				.HasMany(e => e.TblFisico)
				.WithRequired(e => e.TblProductos)
				.HasForeignKey(e => e.StrProducto);

			modelBuilder.Entity<TblProductos>()
				.HasMany(e => e.TblMaximoMinimo)
				.WithRequired(e => e.TblProductos)
				.HasForeignKey(e => e.StrProducto);

			modelBuilder.Entity<TblProductos>()
				.HasMany(e => e.TblNovedadesDocumentos)
				.WithRequired(e => e.TblProductos)
				.HasForeignKey(e => e.StrProducto);

			modelBuilder.Entity<TblProductos>()
				.HasMany(e => e.TblPresentacion)
				.WithRequired(e => e.TblProductos)
				.HasForeignKey(e => e.StrProducto);

			modelBuilder.Entity<TblProductos>()
				.HasMany(e => e.TblProductosEquivalentes)
				.WithRequired(e => e.TblProductos)
				.HasForeignKey(e => e.StrProducto);

			modelBuilder.Entity<TblProductos>()
				.HasMany(e => e.TblProductosXCategoria)
				.WithRequired(e => e.TblProductos)
				.HasForeignKey(e => e.StrProducto);

			modelBuilder.Entity<TblProductos>()
				.HasMany(e => e.TblRangosPrecio)
				.WithRequired(e => e.TblProductos)
				.HasForeignKey(e => e.StrProducto)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblProductos>()
				.HasMany(e => e.TblSaldoPedidos)
				.WithRequired(e => e.TblProductos)
				.HasForeignKey(e => e.StrProducto);

			modelBuilder.Entity<TblProductosEquivalentes>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductosEquivalentes>()
				.Property(e => e.StrEquivalente)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductosModelo>()
				.Property(e => e.StrModelo)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductosModelo>()
				.Property(e => e.StrIdTipo)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductosModelo>()
				.Property(e => e.StrIdProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductosTercero>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductosTercero>()
				.Property(e => e.StrLinea)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductosTercero>()
				.Property(e => e.StrGrupo)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductosTercero>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductosTercero>()
				.Property(e => e.StrVinculado)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductosTercero>()
				.Property(e => e.StrRefTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductosTercero>()
				.Property(e => e.IntPrecio)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductosTercero>()
				.Property(e => e.IntDescuento)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProductosTercero>()
				.Property(e => e.StrMoneda)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductosXCategoria>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblProductosXCategoria>()
				.Property(e => e.StrCategoria)
				.IsUnicode(false);

			modelBuilder.Entity<TblProfesiones>()
				.Property(e => e.IntIdProfesion)
				.IsUnicode(false);

			modelBuilder.Entity<TblProfesiones>()
				.Property(e => e.Strnombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblProfesiones>()
				.HasMany(e => e.TblCargoProfesion)
				.WithRequired(e => e.TblProfesiones)
				.HasForeignKey(e => e.IntProfesion)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblProfesiones>()
				.HasMany(e => e.TblContactos)
				.WithOptional(e => e.TblProfesiones)
				.HasForeignKey(e => e.StrProfesion);

			modelBuilder.Entity<TblProfesiones>()
				.HasMany(e => e.TblEmpleadoProfesion)
				.WithRequired(e => e.TblProfesiones)
				.HasForeignKey(e => e.IntProfesion)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblProgramacionPagos>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblProgramacionPagos>()
				.Property(e => e.IntDocRef)
				.IsUnicode(false);

			modelBuilder.Entity<TblProgramacionPagos>()
				.Property(e => e.StrParametroDoc)
				.IsUnicode(false);

			modelBuilder.Entity<TblProgramacionPagos>()
				.Property(e => e.IntSaldo)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProgramacionPagos>()
				.Property(e => e.IntPago)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblProgramacionPagos>()
				.Property(e => e.StrDetalle)
				.IsUnicode(false);

			modelBuilder.Entity<TblPromocion>()
				.Property(e => e.StrLinea)
				.IsUnicode(false);

			modelBuilder.Entity<TblPromocion>()
				.Property(e => e.StrGrupo)
				.IsUnicode(false);

			modelBuilder.Entity<TblPromocion>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblPromocion>()
				.Property(e => e.IntPrecio)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPromocion>()
				.Property(e => e.IntDescuento)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPromocion>()
				.Property(e => e.StrDescuento)
				.IsUnicode(false);

			modelBuilder.Entity<TblPromocion>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblPromocion>()
				.Property(e => e.IntTipoTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblPromocion>()
				.Property(e => e.StrClase)
				.IsUnicode(false);

			modelBuilder.Entity<TblPromocion>()
				.Property(e => e.StrTipo)
				.IsUnicode(false);

			modelBuilder.Entity<TblPromocion>()
				.Property(e => e.StrPParametro1)
				.IsUnicode(false);

			modelBuilder.Entity<TblPromocion>()
				.Property(e => e.StrBodega)
				.IsUnicode(false);

			modelBuilder.Entity<TblProvTecnologico>()
				.Property(e => e.StrNit)
				.IsUnicode(false);

			modelBuilder.Entity<TblProvTecnologico>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblPuesto>()
				.Property(e => e.StrIdPuesto)
				.IsUnicode(false);

			modelBuilder.Entity<TblPuesto>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblPuesto>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblPuesto>()
				.HasMany(e => e.TblEmpleados)
				.WithRequired(e => e.TblPuesto)
				.HasForeignKey(e => e.StrPuesto)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblPuesto>()
				.HasMany(e => e.TblTurnoLaboradoPeriodo)
				.WithRequired(e => e.TblPuesto)
				.HasForeignKey(e => e.StrPuesto)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblPuntos>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblPuntosColombia>()
				.Property(e => e.StrUrlFtp)
				.IsUnicode(false);

			modelBuilder.Entity<TblPuntosColombia>()
				.Property(e => e.StrUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblPuntosColombia>()
				.Property(e => e.StrClave)
				.IsUnicode(false);

			modelBuilder.Entity<TblPuntosXFPago>()
				.Property(e => e.IntValorTotal)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblPuntosXProductos>()
				.Property(e => e.StrTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblPuntosXProductos>()
				.Property(e => e.StrLinea)
				.IsUnicode(false);

			modelBuilder.Entity<TblPuntosXProductos>()
				.Property(e => e.StrGrupo)
				.IsUnicode(false);

			modelBuilder.Entity<TblPuntosXProductos>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblPuntosXProductos>()
				.Property(e => e.IntValorTotal)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblRangosPrecio>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblRangosPrecio>()
				.Property(e => e.IntCantidad)
				.HasPrecision(17, 8);

			modelBuilder.Entity<TblRangosPrecio>()
				.Property(e => e.IntValorUnitario)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblRecaudos>()
				.Property(e => e.StrBanco)
				.IsUnicode(false);

			modelBuilder.Entity<TblRecaudos>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblRecaudos>()
				.Property(e => e.StrReferencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblRecaudos>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 2);

			modelBuilder.Entity<TblRecaudos>()
				.Property(e => e.StrProcedencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblRecaudos>()
				.Property(e => e.StrMedios)
				.IsUnicode(false);

			modelBuilder.Entity<TblRecaudos>()
				.Property(e => e.StrCausalDev)
				.IsUnicode(false);

			modelBuilder.Entity<TblRecaudos>()
				.Property(e => e.StrReferencia1)
				.IsUnicode(false);

			modelBuilder.Entity<TblRecaudos>()
				.Property(e => e.StrDetalle)
				.IsUnicode(false);

			modelBuilder.Entity<TblRecaudos>()
				.Property(e => e.StrParametroDoc)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferenciaControl>()
				.Property(e => e.StrReferencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferenciaControl>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferenciaLinea>()
				.Property(e => e.StrIdReferenciaLinea)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferenciaLinea>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferenciaLinea>()
				.HasMany(e => e.TblOportunidadesEntradas)
				.WithRequired(e => e.TblReferenciaLinea)
				.HasForeignKey(e => e.StrReferenciaLinea)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblReferenciaLinea>()
				.HasMany(e => e.TblReferencias)
				.WithOptional(e => e.TblReferenciaLinea)
				.HasForeignKey(e => e.StrLinea);

			modelBuilder.Entity<TblReferenciaMarca>()
				.Property(e => e.StrIdReferenciaMarca)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferenciaMarca>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferenciaMarca>()
				.HasMany(e => e.TblOportunidadesEntradas)
				.WithRequired(e => e.TblReferenciaMarca)
				.HasForeignKey(e => e.StrReferenciaMarca)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblReferenciaMarca>()
				.HasMany(e => e.TblReferencias)
				.WithOptional(e => e.TblReferenciaMarca)
				.HasForeignKey(e => e.StrMarca);

			modelBuilder.Entity<TblReferencias>()
				.Property(e => e.StrIdReferencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferencias>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferencias>()
				.Property(e => e.StrMarca)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferencias>()
				.Property(e => e.StrModelo)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferencias>()
				.Property(e => e.StrSerie)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferencias>()
				.Property(e => e.StrMotor)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferencias>()
				.Property(e => e.StrChasis)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferencias>()
				.Property(e => e.StrCapacidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferencias>()
				.Property(e => e.StrMastil)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferencias>()
				.Property(e => e.StrProveedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferencias>()
				.Property(e => e.StrTipoCombustible)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferencias>()
				.Property(e => e.StrLinea)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferencias>()
				.Property(e => e.StrAnoFab)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferencias>()
				.HasMany(e => e.TblDocumentos)
				.WithOptional(e => e.TblReferencias)
				.HasForeignKey(e => e.StrReferencia);

			modelBuilder.Entity<TblReferencias>()
				.HasMany(e => e.TblEncCabeza)
				.WithOptional(e => e.TblReferencias)
				.HasForeignKey(e => e.StrReferencia)
				.WillCascadeOnDelete();

			modelBuilder.Entity<TblReferencias>()
				.HasMany(e => e.TblEventos)
				.WithOptional(e => e.TblReferencias)
				.HasForeignKey(e => e.StrReferencia);

			modelBuilder.Entity<TblReferencias>()
				.HasMany(e => e.TblReferenciasTercero)
				.WithRequired(e => e.TblReferencias)
				.HasForeignKey(e => e.StrReferencia);

			modelBuilder.Entity<TblReferenciasPendientes>()
				.Property(e => e.StrReferencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferenciasPendientes>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferenciasTercero>()
				.Property(e => e.StrReferencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferenciasTercero>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferenciasTercero>()
				.Property(e => e.StrCodLic)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferenciasTercero>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferenciasTercero>()
				.Property(e => e.StrComentario)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferenciasTercero>()
				.Property(e => e.StrEspecificaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferenciasTercero>()
				.Property(e => e.IntPorcentaje)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblReferenciasTercero>()
				.Property(e => e.StrVendedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferenciasTercero>()
				.Property(e => e.IntVinculado)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferenciasTercero>()
				.Property(e => e.IntValorContrato)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblReferenciaTipoEvento>()
				.Property(e => e.StrReferencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferenciaTipoEvento>()
				.Property(e => e.StrTipoEvento)
				.IsUnicode(false);

			modelBuilder.Entity<TblReferenciaTipoEvento>()
				.Property(e => e.IntControl)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblReferenciaTipoEvento>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblRegimenLab>()
				.Property(e => e.IntIdRegimen)
				.IsUnicode(false);

			modelBuilder.Entity<TblRegimenLab>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblRegimenLab>()
				.HasMany(e => e.TblEmpleados)
				.WithRequired(e => e.TblRegimenLab)
				.HasForeignKey(e => e.IntRegimen)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblRegimenTrib>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblRegimenTrib>()
				.Property(e => e.PorRetIva)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblRegimenTrib>()
				.Property(e => e.StrCodigoDian)
				.IsUnicode(false);

			modelBuilder.Entity<TblRegistro>()
				.Property(e => e.StrNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblRegistro>()
				.Property(e => e.StrRutaC)
				.IsUnicode(false);

			modelBuilder.Entity<TblRegistro>()
				.Property(e => e.IntVersionBd)
				.IsUnicode(false);

			modelBuilder.Entity<TblRegistro>()
				.Property(e => e.StrNit)
				.IsUnicode(false);

			modelBuilder.Entity<TblReportes>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblResponsabilidadesDIAN>()
				.Property(e => e.StrIdCodigo)
				.IsUnicode(false);

			modelBuilder.Entity<TblResponsabilidadesDIAN>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblResponsabilidadesDIAN>()
				.HasMany(e => e.TblResponsabilidadesTerceros)
				.WithRequired(e => e.TblResponsabilidadesDIAN)
				.HasForeignKey(e => e.StrResponsabilidad)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblResponsabilidadesTerceros>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblResponsabilidadesTerceros>()
				.Property(e => e.StrResponsabilidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblResultados>()
				.Property(e => e.IdResultado)
				.IsUnicode(false);

			modelBuilder.Entity<TblResultados>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblResultados>()
				.HasMany(e => e.TblOportunidades)
				.WithOptional(e => e.TblResultados)
				.HasForeignKey(e => e.Resultado);

			modelBuilder.Entity<TblRetencionFte>()
				.Property(e => e.IntIdRetencion)
				.IsUnicode(false);

			modelBuilder.Entity<TblRetencionFte>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblRetencionFte>()
				.Property(e => e.IntPorcentaje)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblRetencionFte>()
				.Property(e => e.IntPorcentajePn)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblRetencionFte>()
				.Property(e => e.IntPorcentajeIca)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblRetencionFte>()
				.HasMany(e => e.TblProductos)
				.WithOptional(e => e.TblRetencionFte)
				.HasForeignKey(e => e.IntRetencion);

			modelBuilder.Entity<TblRetencionIca>()
				.Property(e => e.StrActividadEco)
				.IsUnicode(false);

			modelBuilder.Entity<TblRetencionIca>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblRetencionIca>()
				.Property(e => e.IntPorcentajeIca)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblRetenedores>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblRetFuente>()
				.Property(e => e.StrIdCodigo)
				.IsUnicode(false);

			modelBuilder.Entity<TblRetFuente>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblRetFuente>()
				.Property(e => e.IntValor1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblRetFuente>()
				.Property(e => e.IntValor2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblRetFuente>()
				.Property(e => e.IntPorcentaje)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblRetMinFuente>()
				.Property(e => e.StrIdCodigo)
				.IsUnicode(false);

			modelBuilder.Entity<TblRetMinFuente>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblRetMinFuente>()
				.Property(e => e.IntBase)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblRetMinFuente>()
				.Property(e => e.IntRetencion)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblRetRegimen>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblRetRegimen>()
				.Property(e => e.IntRetIva)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblRetRegimen>()
				.Property(e => e.IntRetIvaSubTotal)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblSalarios>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblSalarios>()
				.Property(e => e.IntSalario)
				.HasPrecision(17, 2);

			modelBuilder.Entity<TblSaldoPedidos>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblSaldoPedidos>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblSaldoPedidos>()
				.Property(e => e.StrVinculado)
				.IsUnicode(false);

			modelBuilder.Entity<TblSaldoPedidos>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblSaldoPedidos>()
				.Property(e => e.StrSerie1)
				.IsUnicode(false);

			modelBuilder.Entity<TblSaldoPedidos>()
				.Property(e => e.StrLote)
				.IsUnicode(false);

			modelBuilder.Entity<TblSaldoPedidos>()
				.Property(e => e.StrTalla)
				.IsUnicode(false);

			modelBuilder.Entity<TblSaldoPedidos>()
				.Property(e => e.StrColor)
				.IsUnicode(false);

			modelBuilder.Entity<TblSaldoPedidos>()
				.Property(e => e.IntBodega)
				.IsUnicode(false);

			modelBuilder.Entity<TblSaldoPedidos>()
				.Property(e => e.IntDocumentoRef)
				.IsUnicode(false);

			modelBuilder.Entity<TblSaldoPedidos>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblSaldoPedidos>()
				.Property(e => e.IntPedidoInicial)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblSaldoPedidos>()
				.Property(e => e.IntSaldoAnterior)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblSaldoPedidos>()
				.Property(e => e.IntPorDescuento)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblSaldoPedidos>()
				.Property(e => e.IntValorTotal)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblSaldoPedidos>()
				.Property(e => e.IntFactor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblSaldosBancos>()
				.Property(e => e.StrBanco)
				.IsUnicode(false);

			modelBuilder.Entity<TblSaldosBancos>()
				.Property(e => e.IntSaldoI)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblSaldosBancos>()
				.Property(e => e.IntSaldoF)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblSaldosNom>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblSaldosNom>()
				.Property(e => e.StrConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblSaldosNom>()
				.Property(e => e.IntSaldoAnterior)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblSaldosNom>()
				.Property(e => e.IntIngresos)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblSaldosNom>()
				.Property(e => e.IntSalidas)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblSaldosNom>()
				.Property(e => e.IntSaldoActual)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblSaldosNom>()
				.Property(e => e.IntCuota)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblSaldosNom>()
				.Property(e => e.IntInteres)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblSaldosNomTmp>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblSaldosNomTmp>()
				.Property(e => e.StrConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblSaldosNomTmp>()
				.Property(e => e.IntSaldoAnterior)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblSaldosNomTmp>()
				.Property(e => e.IntIngresos)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblSaldosNomTmp>()
				.Property(e => e.InTSalidas)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblSaldosNomTmp>()
				.Property(e => e.IntSaldoActual)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblSaldosNomTmp>()
				.Property(e => e.IntCuota)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblSaldosNomTmp>()
				.Property(e => e.IntCuotaFija)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblSaldosNomTmp>()
				.Property(e => e.IntTasa)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblSectores>()
				.Property(e => e.StrIdSector)
				.IsUnicode(false);

			modelBuilder.Entity<TblSectores>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblSectores>()
				.HasMany(e => e.TblTerceros)
				.WithOptional(e => e.TblSectores)
				.HasForeignKey(e => e.StrSector);

			modelBuilder.Entity<TblSeguimientoGps>()
				.Property(e => e.StrUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblSeguimientoGps>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblSeguimientoGps>()
				.Property(e => e.StrLatitud)
				.IsUnicode(false);

			modelBuilder.Entity<TblSeguimientoGps>()
				.Property(e => e.StrLongitud)
				.IsUnicode(false);

			modelBuilder.Entity<TblSeguimientoGps>()
				.Property(e => e.StrPrecision)
				.IsUnicode(false);

			modelBuilder.Entity<TblSeguimientoGps>()
				.Property(e => e.StrAltura)
				.IsUnicode(false);

			modelBuilder.Entity<TblSeguimientoGps>()
				.Property(e => e.StrVelocidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblSeguimientoGps>()
				.Property(e => e.StrCurso)
				.IsUnicode(false);

			modelBuilder.Entity<TblSeguimientoGps>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblSeguimientoGps>()
				.Property(e => e.StrDeviceId)
				.IsUnicode(false);

			modelBuilder.Entity<TblSeguimientoGps>()
				.Property(e => e.StrImei)
				.IsUnicode(false);

			modelBuilder.Entity<TblSexos>()
				.Property(e => e.StrSexo)
				.IsUnicode(false);

			modelBuilder.Entity<TblSmsCampanias>()
				.Property(e => e.StrIdCampania)
				.IsUnicode(false);

			modelBuilder.Entity<TblSmsCampanias>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblSmsCampanias>()
				.Property(e => e.StrDetalle)
				.IsUnicode(false);

			modelBuilder.Entity<TblSMSEnviados>()
				.Property(e => e.StrUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblSMSEnviados>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblSMSEnviados>()
				.Property(e => e.StrCelular)
				.IsUnicode(false);

			modelBuilder.Entity<TblSMSEnviados>()
				.Property(e => e.StrEstacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblSMSEnviados>()
				.Property(e => e.StrResultado)
				.IsUnicode(false);

			modelBuilder.Entity<TblSmsEnvio>()
				.Property(e => e.StrCelular)
				.IsUnicode(false);

			modelBuilder.Entity<TblSmsEnvio>()
				.Property(e => e.StrCampania)
				.IsUnicode(false);

			modelBuilder.Entity<TblSmsEnvio>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblSmsEnvio>()
				.Property(e => e.StrApellido)
				.IsUnicode(false);

			modelBuilder.Entity<TblSmsEnvio>()
				.Property(e => e.StrNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblSmsEnvio>()
				.Property(e => e.StrEmpresa)
				.IsUnicode(false);

			modelBuilder.Entity<TblSmsEnvio>()
				.Property(e => e.StrResultado)
				.IsUnicode(false);

			modelBuilder.Entity<TblSmsEnvio>()
				.Property(e => e.StrIdServidor)
				.IsUnicode(false);

			modelBuilder.Entity<TblSocios>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblSubCCosto>()
				.Property(e => e.StrIdSubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblSubCCosto>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblSubCCosto>()
				.HasMany(e => e.TblConDetalleDocumentos)
				.WithRequired(e => e.TblSubCCosto)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrSubCCosto })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblSubCCosto>()
				.HasMany(e => e.TblDetalleDocumentos)
				.WithRequired(e => e.TblSubCCosto)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrSubCCosto })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblSubCCosto>()
				.HasMany(e => e.TblDetalleDocumentosGastos)
				.WithRequired(e => e.TblSubCCosto)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrSubCcosto })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblSubCCosto>()
				.HasMany(e => e.TblDetallePagos)
				.WithOptional(e => e.TblSubCCosto)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrSubCCosto });

			modelBuilder.Entity<TblSubCCosto>()
				.HasMany(e => e.TblDocumentos)
				.WithRequired(e => e.TblSubCCosto)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrSubCCosto })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblSubCCosto>()
				.HasMany(e => e.TblEmpleados)
				.WithOptional(e => e.TblSubCCosto)
				.HasForeignKey(e => new { e.IntEmpresaE, e.StrSubCCosto });

			modelBuilder.Entity<TblSubCCosto>()
				.HasMany(e => e.TblPresupuesto)
				.WithRequired(e => e.TblSubCCosto)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrSubCCosto })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblSubCCosto>()
				.HasMany(e => e.TblVariablesDetalle)
				.WithRequired(e => e.TblSubCCosto)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrSubCcosto })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblSucursales>()
				.Property(e => e.StrIdSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblSucursales>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblSucursales>()
				.HasMany(e => e.TblConDetalleDocumentos)
				.WithRequired(e => e.TblSucursales)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrSucursal })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblSucursales>()
				.HasMany(e => e.TblDetalleDocumentos)
				.WithRequired(e => e.TblSucursales)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrSucursal })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblSucursales>()
				.HasMany(e => e.TblDetalleDocumentosGastos)
				.WithRequired(e => e.TblSucursales)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrSucursal })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblSucursales>()
				.HasMany(e => e.TblDetallePagos)
				.WithOptional(e => e.TblSucursales)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrSucursal });

			modelBuilder.Entity<TblSucursales>()
				.HasMany(e => e.TblDocumentos)
				.WithRequired(e => e.TblSucursales)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrSucursal })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblSucursales>()
				.HasMany(e => e.TblEmpleados)
				.WithOptional(e => e.TblSucursales)
				.HasForeignKey(e => new { e.IntEmpresaE, e.StrSucursal });

			modelBuilder.Entity<TblSucursales>()
				.HasMany(e => e.TblPresupuesto)
				.WithRequired(e => e.TblSucursales)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrSucursal });

			modelBuilder.Entity<TblSucursales>()
				.HasMany(e => e.TblVariablesDetalle)
				.WithRequired(e => e.TblSucursales)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrSucursal })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTallas>()
				.Property(e => e.StrIdTalla)
				.IsUnicode(false);

			modelBuilder.Entity<TblTallas>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTareas>()
				.Property(e => e.StrIdTarea)
				.IsUnicode(false);

			modelBuilder.Entity<TblTareas>()
				.Property(e => e.StrIdTipoTarea)
				.IsUnicode(false);

			modelBuilder.Entity<TblTareas>()
				.Property(e => e.StrIdFrecuencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblTareas>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTareasEmailTerceros>()
				.Property(e => e.StrIdTarea)
				.IsUnicode(false);

			modelBuilder.Entity<TblTareasEmailTerceros>()
				.Property(e => e.StrIdTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblTareasEmailUsuarios>()
				.Property(e => e.StrIdTarea)
				.IsUnicode(false);

			modelBuilder.Entity<TblTareasEmailUsuarios>()
				.Property(e => e.StrIdUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblTareasParametros>()
				.Property(e => e.StrIdTarea)
				.IsUnicode(false);

			modelBuilder.Entity<TblTareasProgramacion>()
				.Property(e => e.StrIdTarea)
				.IsUnicode(false);

			modelBuilder.Entity<TblTareasTipos>()
				.Property(e => e.StrIdTipoTarea)
				.IsUnicode(false);

			modelBuilder.Entity<TblTareasTipos>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTareasTiposParametros>()
				.Property(e => e.StrIdTipoTarea)
				.IsUnicode(false);

			modelBuilder.Entity<TblTareasTiposParametros>()
				.Property(e => e.StrParametro)
				.IsUnicode(false);

			modelBuilder.Entity<TblTareasTiposParametros>()
				.Property(e => e.StrTipoDato)
				.IsUnicode(false);

			modelBuilder.Entity<TblTareasTiposParametros>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTarifasArp>()
				.Property(e => e.StrIdCodigo)
				.IsUnicode(false);

			modelBuilder.Entity<TblTarifasArp>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTarifasArp>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 10);

			modelBuilder.Entity<TblTarifasArp>()
				.Property(e => e.StrCodTrabajo)
				.IsUnicode(false);

			modelBuilder.Entity<TblTarifasArp>()
				.HasMany(e => e.TblEmpleados)
				.WithOptional(e => e.TblTarifasArp)
				.HasForeignKey(e => e.StrTarifaArp);

			modelBuilder.Entity<TblTarifasCree>()
				.Property(e => e.IntPorTar)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTarifasCree>()
				.HasMany(e => e.TblActividadEco)
				.WithOptional(e => e.TblTarifasCree)
				.HasForeignKey(e => e.IntTarifaCree);

			modelBuilder.Entity<TblTelefonos>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblTelefonos>()
				.Property(e => e.StrTelefono)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrIdTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrTipoId)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.IntIdentificacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrApellido1)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrApellido2)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrNombre1)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrNombre2)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrNombreComercial)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrDireccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrDireccion2)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrCodPostal)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrTelefono)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrCelular)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrFax)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.IntTipoTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrVendedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrCiudad)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrSector)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrBarrio)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrActividadEco)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrRepLegal)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrContactoComercal)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrContactoCartera)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrMail)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrMailFE)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrWeb)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.IntDescuento)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.IntPorGenDocAux)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrFechaNacComercial)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrFechaNacCartera)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrFechaNacRepLegal)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrContactoTecnico1)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrFechaNacTecnico1)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrContactoTecnico2)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrFechaNacTecnico2)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrCuenta)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrEntidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrCiudadBanco)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrCodigoBanco)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.IntTSaldoInicial)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.IntTSaldoFinal)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrParametro1)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrParametro2)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrParametro3)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrParametro4)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrParametro5)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.InTPuntos)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.IntDato0)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.IntDato1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.IntDato2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrDato0)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrDato1)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrDato2)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrDato3)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrDato4)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrDato5)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrDato6)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrDato7)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrOtrosDatos)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrRepresentante)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrProvTecnologico)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrEan)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrCausaRetiro)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrTarjetapuntos)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrCategoriaPuntos)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.Property(e => e.StrLineaNegocio)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblActividadEcoTercero)
				.WithRequired(e => e.TblTerceros)
				.HasForeignKey(e => e.StrTercero)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblAplicativosServidores)
				.WithRequired(e => e.TblTerceros)
				.HasForeignKey(e => e.StrTercero);

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblAsambleasDetalle)
				.WithRequired(e => e.TblTerceros)
				.HasForeignKey(e => e.StrAsistente);

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblCitas)
				.WithOptional(e => e.TblTerceros)
				.HasForeignKey(e => e.StrTercero)
				.WillCascadeOnDelete();

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblConActivos)
				.WithRequired(e => e.TblTerceros)
				.HasForeignKey(e => e.StrTercero)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblConDetalleDocumentos)
				.WithRequired(e => e.TblTerceros)
				.HasForeignKey(e => e.StrTercero)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblContactos)
				.WithRequired(e => e.TblTerceros)
				.HasForeignKey(e => e.StrTercero);

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblCorreosEnviados)
				.WithRequired(e => e.TblTerceros)
				.HasForeignKey(e => e.StrTercero)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblCorreosEnvio)
				.WithRequired(e => e.TblTerceros)
				.HasForeignKey(e => e.StrTercero)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblDetalleDocumentosGastos)
				.WithRequired(e => e.TblTerceros)
				.HasForeignKey(e => e.StrTercero)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblDetallePagos)
				.WithRequired(e => e.TblTerceros)
				.HasForeignKey(e => e.StrTercero)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblDocPagos)
				.WithRequired(e => e.TblTerceros)
				.HasForeignKey(e => e.StrTercero)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblDocParametro1)
				.WithRequired(e => e.TblTerceros)
				.HasForeignKey(e => e.StrTercero)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblDocumentos)
				.WithRequired(e => e.TblTerceros)
				.HasForeignKey(e => e.StrTercero)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblEncCabeza)
				.WithOptional(e => e.TblTerceros)
				.HasForeignKey(e => e.StrTercero);

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblEventos)
				.WithOptional(e => e.TblTerceros)
				.HasForeignKey(e => e.StrTercero)
				.WillCascadeOnDelete();

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblFacturaSerie)
				.WithRequired(e => e.TblTerceros)
				.HasForeignKey(e => e.StrTercero);

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblLocalesPropietarios)
				.WithRequired(e => e.TblTerceros)
				.HasForeignKey(e => e.StrPropietario)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblNovedadesDocumentos)
				.WithRequired(e => e.TblTerceros)
				.HasForeignKey(e => e.StrTercero)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblOportunidadesEntradas)
				.WithRequired(e => e.TblTerceros)
				.HasForeignKey(e => e.StrTercero)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblParDiferidos)
				.WithRequired(e => e.TblTerceros)
				.HasForeignKey(e => e.StrTercero)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblProductosTercero)
				.WithRequired(e => e.TblTerceros)
				.HasForeignKey(e => e.StrTercero);

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblReferenciasTercero)
				.WithRequired(e => e.TblTerceros)
				.HasForeignKey(e => e.StrTercero);

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblResponsabilidadesTerceros)
				.WithRequired(e => e.TblTerceros)
				.HasForeignKey(e => e.StrTercero);

			modelBuilder.Entity<TblTerceros>()
				.HasMany(e => e.TblVinculados)
				.WithRequired(e => e.TblTerceros)
				.HasForeignKey(e => e.StrTercero);

			modelBuilder.Entity<TblTercerosXEmpresa>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerParametro1>()
				.Property(e => e.StrIdParametro)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerParametro1>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerParametro1>()
				.HasMany(e => e.TblTerceros)
				.WithOptional(e => e.TblTerParametro1)
				.HasForeignKey(e => e.StrParametro1);

			modelBuilder.Entity<TblTerParametro2>()
				.Property(e => e.StrIdParametro)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerParametro2>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerParametro3>()
				.Property(e => e.StrIdParametro)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerParametro3>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerParametro3>()
				.HasMany(e => e.TblTerceros)
				.WithOptional(e => e.TblTerParametro3)
				.HasForeignKey(e => e.StrParametro3);

			modelBuilder.Entity<TblTerParametro4>()
				.Property(e => e.StrIdParametro)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerParametro4>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerParametro4>()
				.HasMany(e => e.TblTerceros)
				.WithOptional(e => e.TblTerParametro4)
				.HasForeignKey(e => e.StrParametro4);

			modelBuilder.Entity<TblTerParametro5>()
				.Property(e => e.StrIdParametro)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerParametro5>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTerParametro5>()
				.HasMany(e => e.TblTerceros)
				.WithOptional(e => e.TblTerParametro5)
				.HasForeignKey(e => e.StrParametro5);

			modelBuilder.Entity<TblTiempoLabBase>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiempoLaborado>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiempoLaboradoD>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiempoLaboradoD>()
				.Property(e => e.IntHorasOD)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTiempoLaboradoD>()
				.Property(e => e.IntHorasON)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTiempoLaboradoD>()
				.Property(e => e.IntHorasFD)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTiempoLaboradoD>()
				.Property(e => e.IntHorasFN)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTiempoLaboradoD>()
				.Property(e => e.IntHorasED)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTiempoLaboradoD>()
				.Property(e => e.IntHorasEN)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTiempoLaboradoD>()
				.Property(e => e.IntHorasEFD)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTiempoLaboradoD>()
				.Property(e => e.IntHorasEFN)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTiempoLaboradoP>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiempoLaboradoP>()
				.Property(e => e.IntHorasOD)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTiempoLaboradoP>()
				.Property(e => e.IntHorasON)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTiempoLaboradoP>()
				.Property(e => e.IntHorasFD)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTiempoLaboradoP>()
				.Property(e => e.IntHorasFN)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTiempoLaboradoP>()
				.Property(e => e.IntHorasED)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTiempoLaboradoP>()
				.Property(e => e.IntHorasEN)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTiempoLaboradoP>()
				.Property(e => e.IntHorasEFD)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTiempoLaboradoP>()
				.Property(e => e.IntHorasEFN)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTiempoLaboradoR>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiempoLaboradoR>()
				.Property(e => e.IntHoras)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTiempoLaboradoR>()
				.Property(e => e.StrTipo)
				.IsUnicode(false);

			modelBuilder.Entity<TblTipoConceptosNom>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTipoConceptosNom>()
				.HasMany(e => e.TblConceptosNom)
				.WithRequired(e => e.TblTipoConceptosNom)
				.HasForeignKey(e => e.IntTipoConcepto)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTipoContrato>()
				.Property(e => e.StrDescripcionTipoContrato)
				.IsUnicode(false);

			modelBuilder.Entity<TblTipoContrato>()
				.HasMany(e => e.TblEmpleadosContratos)
				.WithRequired(e => e.TblTipoContrato)
				.HasForeignKey(e => e.IntTipoContrato)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTipos>()
				.Property(e => e.StrIdTipo)
				.IsUnicode(false);

			modelBuilder.Entity<TblTipos>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTipos>()
				.Property(e => e.StrConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TblTipos>()
				.Property(e => e.StrConceptoAux)
				.IsUnicode(false);

			modelBuilder.Entity<TblTipos>()
				.HasMany(e => e.TblProductos)
				.WithOptional(e => e.TblTipos)
				.HasForeignKey(e => e.StrTipo);

			modelBuilder.Entity<TblTiposAnalisis>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiposAnalisis>()
				.Property(e => e.IntPonderacion)
				.HasPrecision(17, 2);

			modelBuilder.Entity<TblTiposAnalisis>()
				.HasMany(e => e.TblTiposCalificacionAnalisis)
				.WithRequired(e => e.TblTiposAnalisis)
				.HasForeignKey(e => e.IntTipoAnalisis)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTiposCalificacionAnalisis>()
				.Property(e => e.IntValorIgual)
				.HasPrecision(17, 2);

			modelBuilder.Entity<TblTiposCalificacionAnalisis>()
				.Property(e => e.IntValorDesde)
				.HasPrecision(17, 2);

			modelBuilder.Entity<TblTiposCalificacionAnalisis>()
				.Property(e => e.IntValorHasta)
				.HasPrecision(17, 2);

			modelBuilder.Entity<TblTiposCalificacionAnalisis>()
				.Property(e => e.IntCalificacion)
				.HasPrecision(17, 2);

			modelBuilder.Entity<TblTiposCartera>()
				.Property(e => e.StrIdTipoCartera)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiposCartera>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiposCorreo>()
				.Property(e => e.StrIdTipoCorreo)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiposCorreo>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiposCorreo>()
				.HasMany(e => e.TblParametrosCorreo)
				.WithRequired(e => e.TblTiposCorreo)
				.HasForeignKey(e => e.StrtipoCorreo)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTiposCotizantes>()
				.Property(e => e.StrIdTipo)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiposCotizantes>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiposCotizantes>()
				.HasMany(e => e.TblEmpleadosContratos)
				.WithRequired(e => e.TblTiposCotizantes)
				.HasForeignKey(e => e.StrTipoCotizante)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTiposDoc>()
				.Property(e => e.StrIdTipoDoc)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiposDoc>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiposEvento>()
				.Property(e => e.StrIdTipo)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiposEvento>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiposEvento>()
				.HasMany(e => e.TblDocumentos)
				.WithRequired(e => e.TblTiposEvento)
				.HasForeignKey(e => e.StrTipoEvento)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTiposEvento>()
				.HasMany(e => e.TblEstadosXTipoEvento)
				.WithRequired(e => e.TblTiposEvento)
				.HasForeignKey(e => e.StrTipoEvento)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTiposEvento>()
				.HasMany(e => e.TblEventos)
				.WithOptional(e => e.TblTiposEvento)
				.HasForeignKey(e => e.StrTipoEvento);

			modelBuilder.Entity<TblTiposInterfazAdm>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiposInterfazNom>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiposRecibo>()
				.Property(e => e.IntidTipoRecibo)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiposRecibo>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiposRecibo>()
				.Property(e => e.StrAbreviatura)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiposRecibo>()
				.Property(e => e.StrPrefijo)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiposRecibo>()
				.Property(e => e.IntTipoReciboAux)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiposRecibo>()
				.Property(e => e.IntRegistros)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiposTercero>()
				.Property(e => e.IntIdTipoTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiposTercero>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTiposTercero>()
				.Property(e => e.IntCantidadMinima)
				.HasPrecision(17, 8);

			modelBuilder.Entity<TblTiposTercero>()
				.Property(e => e.IntValorMinimo)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTiposTercero>()
				.HasMany(e => e.TblTerceros)
				.WithOptional(e => e.TblTiposTercero)
				.HasForeignKey(e => e.IntTipoTercero);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.IntIdTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrTextoReferencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrPrefijo)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrResolucion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrNumResolucion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrIdSetDian)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrClaveTecnicaDIAN)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.IntCantidadMinima)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrFactorTexto)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.IntFactorFactor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.IntTrEnsamble)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.IntTransaccionPedido)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.IntTipoComprobante)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.IntTipoReciboPago)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrConceptoPago)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrTipoCarteraDiferencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrNombreTerceroRef)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrTipoTerceroRef)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.IntTransaccionGenDocumento)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.IntPorcentajeGen)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrMonedaDocAux)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrTextoReferencia2)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrTextoReferencia3)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrCampania)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrBodegaDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrBodegaDDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrTerceroDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrClaseDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrFPAnticiposDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrCCostoDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrSubCCostoDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrSucursalesDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrTransaccionDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrFormaDePagoDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrConceptoDocAdicionalDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrTipoCarteraDef)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrFecha1)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrFecha2)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrFecha3)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrFecha4)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrFechaDif)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrValParametro1)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrValParametro2)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrValParametro3)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrValParametro4)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.IntPorValParametro1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.IntPorValParametro2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.IntPorValParametro3)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.IntPorValParametro4)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrDescDianVal1)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrDescDianVal2)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrDescDianVal3)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrDescDianVal4)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrTextoReferencia1)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrPagoAbr)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.IntTipoReciboAux)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrComprobante)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.Property(e => e.StrTextoFormatoMovil)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransacciones>()
				.HasMany(e => e.TblDocPagos)
				.WithRequired(e => e.TblTransacciones)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntTipoRecibo })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTransacciones>()
				.HasMany(e => e.TblDocumentos)
				.WithRequired(e => e.TblTransacciones)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntTransaccion })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTransacciones>()
				.HasMany(e => e.TblFormatosTransaccion)
				.WithRequired(e => e.TblTransacciones)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrTransaccion });

			modelBuilder.Entity<TblTransacciones>()
				.HasMany(e => e.TblParametrosContabilidadAdm)
				.WithRequired(e => e.TblTransacciones)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntTransaccion });

			modelBuilder.Entity<TblTransacciones>()
				.HasMany(e => e.TblRecaudos)
				.WithOptional(e => e.TblTransacciones)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntTransaccion });

			modelBuilder.Entity<TblTransacciones>()
				.HasMany(e => e.TblRetRegimen)
				.WithRequired(e => e.TblTransacciones)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntTransaccion });

			modelBuilder.Entity<TblTransacciones>()
				.HasMany(e => e.TblSaldoPedidos)
				.WithRequired(e => e.TblTransacciones)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntTransaccion })
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTransacciones>()
				.HasMany(e => e.TblTransaccionesCaja)
				.WithRequired(e => e.TblTransacciones)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntIdTransaccion });

			modelBuilder.Entity<TblTransacciones>()
				.HasMany(e => e.TblTransaccionesRestriccion)
				.WithRequired(e => e.TblTransacciones)
				.HasForeignKey(e => new { e.IntEmpresa, e.StrTransaccion });

			modelBuilder.Entity<TblTransacciones>()
				.HasMany(e => e.TblTransaccionUsuario)
				.WithRequired(e => e.TblTransacciones)
				.HasForeignKey(e => new { e.IntEmpresa, e.IntTransaccion });

			modelBuilder.Entity<TblTransaccionesCaja>()
				.Property(e => e.IntIdTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransaccionesCaja>()
				.Property(e => e.StrIdCaja)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransaccionesPuntosColombia>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransaccionesPuntosColombia>()
				.Property(e => e.IntValorTotal)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTransaccionesPuntosColombia>()
				.Property(e => e.IntpointsEarned)
				.HasPrecision(10, 0);

			modelBuilder.Entity<TblTransaccionesPuntosColombia>()
				.Property(e => e.IntTotalPrice)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblTransaccionesPuntosColombia>()
				.Property(e => e.IntBonuspointsEarned)
				.HasPrecision(12, 0);

			modelBuilder.Entity<TblTransaccionesPuntosColombia>()
				.Property(e => e.IntPointRedeemed)
				.HasPrecision(10, 0);

			modelBuilder.Entity<TblTransaccionesPuntosColombia>()
				.Property(e => e.InttotalCashRedeemed)
				.HasPrecision(10, 0);

			modelBuilder.Entity<TblTransaccionesRestriccion>()
				.Property(e => e.StrTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransaccionesRestriccion>()
				.Property(e => e.StrValor)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransaccionesRestriccion>()
				.Property(e => e.StrMensaje)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransaccionUsuario>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransaccionUsuario>()
				.Property(e => e.StrUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransportadoras>()
				.Property(e => e.StrCodigo)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransportadoras>()
				.Property(e => e.StrNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransportadoras>()
				.Property(e => e.StrLogo)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransportadores>()
				.Property(e => e.StrIdTransportador)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransportadores>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTransportadores>()
				.Property(e => e.IntVrSeguro)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTransportadores>()
				.Property(e => e.IntMinSeguro)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTransportadores>()
				.HasMany(e => e.TblDocumentos)
				.WithRequired(e => e.TblTransportadores)
				.HasForeignKey(e => e.StrTransportador)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTransportadores>()
				.HasMany(e => e.TblFletes)
				.WithRequired(e => e.TblTransportadores)
				.HasForeignKey(e => e.StrTransportador)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTurnoLaborado>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblTurnoLaboradoPeriodo>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblTurnoLaboradoPeriodo>()
				.Property(e => e.StrPuesto)
				.IsUnicode(false);

			modelBuilder.Entity<TblTurnos>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblTurnos>()
				.Property(e => e.IntHoraI)
				.IsUnicode(false);

			modelBuilder.Entity<TblTurnos>()
				.Property(e => e.IntHoraF)
				.IsUnicode(false);

			modelBuilder.Entity<TblTurnos>()
				.Property(e => e.IntHorasBase)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTurnos>()
				.Property(e => e.IntTiempoTurno)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblTurnos>()
				.HasMany(e => e.TblEmpleados)
				.WithRequired(e => e.TblTurnos)
				.HasForeignKey(e => e.IntTurno)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTurnos>()
				.HasMany(e => e.TblNovedadesTurnoG)
				.WithRequired(e => e.TblTurnos)
				.HasForeignKey(e => e.IntTurno)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblTurnos>()
				.HasMany(e => e.TblNovedadesTurnoP)
				.WithRequired(e => e.TblTurnos)
				.HasForeignKey(e => e.IntTurno)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblUbicaciones>()
				.Property(e => e.StrIdUbicacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblUbicaciones>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblUbicaciones>()
				.HasMany(e => e.TblConActivos)
				.WithRequired(e => e.TblUbicaciones)
				.HasForeignKey(e => e.StrUbicacion)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblUbicaciones>()
				.HasMany(e => e.TblMaximoMinimo)
				.WithRequired(e => e.TblUbicaciones)
				.HasForeignKey(e => e.StrUbicacion);

			modelBuilder.Entity<TblUGPP>()
				.Property(e => e.StrTipoCotizante)
				.IsUnicode(false);

			modelBuilder.Entity<TblUGPP>()
				.Property(e => e.StrcondicionespecialEmpresa)
				.IsUnicode(false);

			modelBuilder.Entity<TblUGPP>()
				.Property(e => e.IntExtranjeroNoCotizaPension)
				.IsUnicode(false);

			modelBuilder.Entity<TblUGPP>()
				.Property(e => e.IntColombianoExterior)
				.IsUnicode(false);

			modelBuilder.Entity<TblUGPP>()
				.Property(e => e.IntActividadAltoriesgo)
				.IsUnicode(false);

			modelBuilder.Entity<TblUGPP>()
				.Property(e => e.StrTipoId)
				.IsUnicode(false);

			modelBuilder.Entity<TblUGPP>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblUGPP>()
				.Property(e => e.TipoDocumentoPagodeaportes)
				.IsUnicode(false);

			modelBuilder.Entity<TblUGPP>()
				.Property(e => e.DocumentoPagoDeAportes)
				.IsUnicode(false);

			modelBuilder.Entity<TblUGPP>()
				.Property(e => e.StrNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblUGPP>()
				.Property(e => e.StrCargo)
				.IsUnicode(false);

			modelBuilder.Entity<TblUGPP>()
				.Property(e => e.IntSalarioIntegral)
				.IsUnicode(false);

			modelBuilder.Entity<TblUGPP>()
				.Property(e => e.StrNovedadIncapacidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblUGPP>()
				.Property(e => e.StrNovedadMaternidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblUGPP>()
				.Property(e => e.StrLicenciaRemunerada)
				.IsUnicode(false);

			modelBuilder.Entity<TblUGPP>()
				.Property(e => e.StrNovedadSuspencion)
				.IsUnicode(false);

			modelBuilder.Entity<TblUGPP>()
				.Property(e => e.StrNovedadVacaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblUGPP>()
				.Property(e => e.StrIngreso)
				.IsUnicode(false);

			modelBuilder.Entity<TblUGPP>()
				.Property(e => e.StrRetiro)
				.IsUnicode(false);

			modelBuilder.Entity<TblUGPP>()
				.Property(e => e.StrObserevaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblUnidades>()
				.Property(e => e.StrIdUnidad)
				.IsUnicode(false);

			modelBuilder.Entity<TblUnidades>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblUnidades>()
				.Property(e => e.StrCodigoDIAN)
				.IsUnicode(false);

			modelBuilder.Entity<TblUnidades>()
				.HasMany(e => e.TblConceptosNom)
				.WithRequired(e => e.TblUnidades)
				.HasForeignKey(e => e.StrUnidad)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblUnidades>()
				.HasMany(e => e.TblProductos)
				.WithOptional(e => e.TblUnidades)
				.HasForeignKey(e => e.StrUnidad);

			modelBuilder.Entity<TblUsuarios>()
				.Property(e => e.StrIdUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuarios>()
				.Property(e => e.StrNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuarios>()
				.Property(e => e.StrClave)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuarios>()
				.Property(e => e.StrMail)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuarios>()
				.Property(e => e.StrImpresora)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuarios>()
				.Property(e => e.StrMoneda)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuarios>()
				.Property(e => e.StrArea)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuarios>()
				.Property(e => e.StrVendedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuarios>()
				.Property(e => e.StrEstacionAd)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuarios>()
				.Property(e => e.StrEstacionCo)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuarios>()
				.Property(e => e.StrEstacionNo)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuarios>()
				.Property(e => e.StrEstacionPo)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuarios>()
				.Property(e => e.StrTerceroSmart)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuarios>()
				.Property(e => e.StrCelular)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuarios>()
				.Property(e => e.StrNombreRemitente)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuarios>()
				.Property(e => e.StrEmailRemitente)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuarios>()
				.HasMany(e => e.TblCitas)
				.WithRequired(e => e.TblUsuarios)
				.HasForeignKey(e => e.StrUsuario)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblUsuarios>()
				.HasMany(e => e.TblEncCabeza)
				.WithOptional(e => e.TblUsuarios)
				.HasForeignKey(e => e.StrUsuario)
				.WillCascadeOnDelete();

			modelBuilder.Entity<TblUsuarios>()
				.HasMany(e => e.TblHistoricoClics)
				.WithRequired(e => e.TblUsuarios)
				.HasForeignKey(e => e.StrUsuario)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblUsuarios>()
				.HasMany(e => e.TblOpcXUsuario)
				.WithRequired(e => e.TblUsuarios)
				.HasForeignKey(e => e.Usuario);

			modelBuilder.Entity<TblUsuarios>()
				.HasMany(e => e.TblUsuariosMesas)
				.WithRequired(e => e.TblUsuarios)
				.HasForeignKey(e => e.StrUsuario)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblUsuarios>()
				.HasMany(e => e.TblUsuariosXPerfil)
				.WithRequired(e => e.TblUsuarios)
				.HasForeignKey(e => e.Usuario);

			modelBuilder.Entity<TblUsuariosCaja>()
				.Property(e => e.StrIdCaja)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuariosCaja>()
				.Property(e => e.strIdUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuariosMesas>()
				.Property(e => e.StrMesa)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuariosMesas>()
				.Property(e => e.StrEstablecimiento)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuariosMesas>()
				.Property(e => e.StrUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuariosXPerfil>()
				.Property(e => e.Perfil)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuariosXPerfil>()
				.Property(e => e.Usuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuarioTerceros>()
				.Property(e => e.Usuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblUsuarioTerceros>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblVacaciones>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblVacaciones>()
				.Property(e => e.Borrar)
				.IsFixedLength();

			modelBuilder.Entity<TblVacaciones>()
				.Property(e => e.IntValor1)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TblVacaciones>()
				.Property(e => e.IntValorLab1)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TblVacaciones>()
				.Property(e => e.IntValorP11)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TblVacaciones>()
				.Property(e => e.IntValorP21)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TblVacaciones>()
				.Property(e => e.IntValorP31)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TblVacaciones>()
				.Property(e => e.IntBase1)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TblVacacionesDet>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TblVacacionesDet>()
				.Property(e => e.IntValor)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TblVacacionesDet>()
				.Property(e => e.IntValorAct)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TblVacacionesDet>()
				.Property(e => e.IntValorAnt)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TblVacacionesDet>()
				.Property(e => e.IntValorDis)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TblVacacionesDet>()
				.Property(e => e.IntValorCom)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TblVacacionesDet>()
				.Property(e => e.IntValorPV)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TblVacacionesDet>()
				.Property(e => e.IntValorP1)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TblVacacionesDet>()
				.Property(e => e.IntValorP2)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TblVacacionesDet>()
				.Property(e => e.IntValorP3)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TblVacacionesDet>()
				.Property(e => e.IntValorPC1)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TblVacacionesDet>()
				.Property(e => e.IntValorPC2)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TblVacacionesDet>()
				.Property(e => e.IntValorPC3)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TblVacacionesDet>()
				.Property(e => e.IntBase)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TblValores>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblValores>()
				.Property(e => e.IntCantidad)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblValorNetoR>()
				.Property(e => e.IntBodega)
				.IsUnicode(false);

			modelBuilder.Entity<TblValorNetoR>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblValorNetoR>()
				.Property(e => e.StrLote)
				.IsUnicode(false);

			modelBuilder.Entity<TblValorNetoR>()
				.Property(e => e.IntValorNeto)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblVariables>()
				.Property(e => e.IntIdVariable)
				.IsUnicode(false);

			modelBuilder.Entity<TblVariables>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblVariables>()
				.Property(e => e.StrDetalle)
				.IsUnicode(false);

			modelBuilder.Entity<TblVariables>()
				.Property(e => e.StrArea)
				.IsUnicode(false);

			modelBuilder.Entity<TblVariables>()
				.Property(e => e.StrFrecuencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblVariables>()
				.Property(e => e.StrFuente)
				.IsUnicode(false);

			modelBuilder.Entity<TblVariables>()
				.HasMany(e => e.TblVariablesDetalle)
				.WithRequired(e => e.TblVariables)
				.HasForeignKey(e => e.IntVariable)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblVariablesDetalle>()
				.Property(e => e.IntVariable)
				.IsUnicode(false);

			modelBuilder.Entity<TblVariablesDetalle>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblVariablesDetalle>()
				.Property(e => e.StrCcosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblVariablesDetalle>()
				.Property(e => e.StrSubCcosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblVariablesDetalle>()
				.Property(e => e.StrReferencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblVariablesDetalle>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblVariablesDetalle>()
				.Property(e => e.IntPresupuesto)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblVariablesDetalle>()
				.Property(e => e.StrAnalisisCausa)
				.IsUnicode(false);

			modelBuilder.Entity<TblVariablesDetalle>()
				.Property(e => e.StrPropuesta)
				.IsUnicode(false);

			modelBuilder.Entity<TblVendedores>()
				.Property(e => e.StrIdVendedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblVendedores>()
				.Property(e => e.StrNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblVendedores>()
				.Property(e => e.StrCargo)
				.IsUnicode(false);

			modelBuilder.Entity<TblVendedores>()
				.Property(e => e.StrCedula)
				.IsUnicode(false);

			modelBuilder.Entity<TblVendedores>()
				.Property(e => e.StrSupervisor)
				.IsUnicode(false);

			modelBuilder.Entity<TblVendedores>()
				.Property(e => e.StrReferencia)
				.IsUnicode(false);

			modelBuilder.Entity<TblVendedores>()
				.Property(e => e.StrPwd)
				.IsUnicode(false);

			modelBuilder.Entity<TblVendedores>()
				.Property(e => e.StrVendDato1)
				.IsUnicode(false);

			modelBuilder.Entity<TblVendedores>()
				.Property(e => e.StrSucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TblVendedores>()
				.HasMany(e => e.TblDocPagos)
				.WithRequired(e => e.TblVendedores)
				.HasForeignKey(e => e.StrVendedor)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblVendedores>()
				.HasMany(e => e.TblDocumentos)
				.WithRequired(e => e.TblVendedores)
				.HasForeignKey(e => e.StrDVendedor)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblVendedores>()
				.HasMany(e => e.TblOportunidadesEntradas)
				.WithRequired(e => e.TblVendedores)
				.HasForeignKey(e => e.StrVendedor)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblVendedores>()
				.HasMany(e => e.TblParametrosComisiones)
				.WithRequired(e => e.TblVendedores)
				.HasForeignKey(e => e.StrVendedor);

			modelBuilder.Entity<TblVendedores>()
				.HasMany(e => e.TblVinculados)
				.WithOptional(e => e.TblVendedores)
				.HasForeignKey(e => e.StrVendedor);

			modelBuilder.Entity<TblVendedoresTipo>()
				.Property(e => e.StrVendedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblVendedoresTipo>()
				.Property(e => e.StrTipo)
				.IsUnicode(false);

			modelBuilder.Entity<TblVentasPos>()
				.Property(e => e.StrUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblVentasPos>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblVentasPosDetalle>()
				.Property(e => e.StrUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TblVentasPosDetalle>()
				.Property(e => e.StrAutorizo)
				.IsUnicode(false);

			modelBuilder.Entity<TblVersiones>()
				.Property(e => e.StrIdVersion)
				.IsUnicode(false);

			modelBuilder.Entity<TblVersiones>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblVersiones>()
				.HasMany(e => e.TblAplicativosActualizacion)
				.WithRequired(e => e.TblVersiones)
				.HasForeignKey(e => e.StrVersion)
				.WillCascadeOnDelete(false);

			modelBuilder.Entity<TblVersiones>()
				.HasMany(e => e.TblEventos)
				.WithOptional(e => e.TblVersiones)
				.HasForeignKey(e => e.StrVersion);

			modelBuilder.Entity<TblVinculados>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblVinculados>()
				.Property(e => e.IntIdVinculado)
				.IsUnicode(false);

			modelBuilder.Entity<TblVinculados>()
				.Property(e => e.StrNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TblVinculados>()
				.Property(e => e.StrDireccion)
				.IsUnicode(false);

			modelBuilder.Entity<TblVinculados>()
				.Property(e => e.StrZona)
				.IsUnicode(false);

			modelBuilder.Entity<TblVinculados>()
				.Property(e => e.StrSector)
				.IsUnicode(false);

			modelBuilder.Entity<TblVinculados>()
				.Property(e => e.StrBarrio)
				.IsUnicode(false);

			modelBuilder.Entity<TblVinculados>()
				.Property(e => e.StrTelefono)
				.IsUnicode(false);

			modelBuilder.Entity<TblVinculados>()
				.Property(e => e.StrVendedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblVinculados>()
				.Property(e => e.IntTipoTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblVinculados>()
				.Property(e => e.StrContacto)
				.IsUnicode(false);

			modelBuilder.Entity<TblVinculados>()
				.Property(e => e.StrEan)
				.IsUnicode(false);

			modelBuilder.Entity<TblVinculados>()
				.Property(e => e.StrMail)
				.IsUnicode(false);

			modelBuilder.Entity<TblVinculados>()
				.Property(e => e.StrBodega)
				.IsUnicode(false);

			modelBuilder.Entity<TblVotaciones>()
				.Property(e => e.StrVotacion)
				.IsUnicode(false);

			modelBuilder.Entity<TblVotacionesDetalle>()
				.Property(e => e.StrInmueble)
				.IsUnicode(false);

			modelBuilder.Entity<TblVotacionesDetalle>()
				.Property(e => e.StrRespuesta)
				.IsUnicode(false);

			modelBuilder.Entity<TblWap>()
				.Property(e => e.StrDocumento)
				.IsUnicode(false);

			modelBuilder.Entity<TblWap>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TblWap>()
				.Property(e => e.StrCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TblWap>()
				.Property(e => e.StrVinculado)
				.IsUnicode(false);

			modelBuilder.Entity<TblWap>()
				.Property(e => e.StrVendedor)
				.IsUnicode(false);

			modelBuilder.Entity<TblWap>()
				.Property(e => e.StrObservaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TblWap>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TblWap>()
				.Property(e => e.IntPrecio)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblWap>()
				.Property(e => e.IntDescuento)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TblZonas>()
				.Property(e => e.StrIdZona)
				.IsUnicode(false);

			modelBuilder.Entity<TblZonas>()
				.Property(e => e.StrDescripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TblZonas>()
				.HasMany(e => e.TblCiudades)
				.WithOptional(e => e.TblZonas)
				.HasForeignKey(e => e.StrZona);

			modelBuilder.Entity<TmpAcumulados>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TmpAcumulados>()
				.Property(e => e.intValor1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpAcumulados>()
				.Property(e => e.intValor2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpAcumulados>()
				.Property(e => e.intValor3)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpAcumulados>()
				.Property(e => e.intValor4)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpAcumulados>()
				.Property(e => e.intValor5)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpAcumulados>()
				.Property(e => e.intValor6)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpAcumulados>()
				.Property(e => e.intValor7)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpAcumulados>()
				.Property(e => e.intValor8)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpAcumulados>()
				.Property(e => e.intValor9)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpAcumulados>()
				.Property(e => e.intValor10)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpCarteraEnvio>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TmpCarteraEnvio>()
				.Property(e => e.IntDocRef)
				.IsUnicode(false);

			modelBuilder.Entity<TmpCarteraEnvio>()
				.Property(e => e.StrTDeudor)
				.IsUnicode(false);

			modelBuilder.Entity<TmpCarteraEnvio>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TmpCarteraEnvio>()
				.Property(e => e.StrNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TmpCarteraEnvio>()
				.Property(e => e.StrDireccion)
				.IsUnicode(false);

			modelBuilder.Entity<TmpCarteraEnvio>()
				.Property(e => e.StrTelefono)
				.IsUnicode(false);

			modelBuilder.Entity<TmpCarteraEnvio>()
				.Property(e => e.StrVendedor)
				.IsUnicode(false);

			modelBuilder.Entity<TmpCarteraEnvio>()
				.Property(e => e.IntValorDocumento)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpCarteraEnvio>()
				.Property(e => e.IntValorTotalDocumento)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpCarteraEnvio>()
				.Property(e => e.IntValorSaldo)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpCarteraEnvio>()
				.Property(e => e.IntValorMora)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpCarteraEnvio>()
				.Property(e => e.IntValorPago)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpCarteraEnvio>()
				.Property(e => e.StrNovedad)
				.IsUnicode(false);

			modelBuilder.Entity<TmPConActivos>()
				.Property(e => e.StrIdActivo)
				.IsUnicode(false);

			modelBuilder.Entity<TmPConActivos>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpConsaldo>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TmpConsaldo>()
				.Property(e => e.IntSaldo)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpExtracto>()
				.Property(e => e.IntTipoRecibo)
				.IsUnicode(false);

			modelBuilder.Entity<TmpExtracto>()
				.Property(e => e.StrBanco)
				.IsUnicode(false);

			modelBuilder.Entity<TmpExtracto>()
				.Property(e => e.StrDocumentoM)
				.IsUnicode(false);

			modelBuilder.Entity<TmpExtracto>()
				.Property(e => e.StrDocumentoE)
				.IsUnicode(false);

			modelBuilder.Entity<TmpExtracto>()
				.Property(e => e.IntExtracto)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpExtracto>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpExtracto>()
				.Property(e => e.IntDiferencia)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpExtracto>()
				.Property(e => e.StrDetalle)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme>()
				.Property(e => e.Linea)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme>()
				.Property(e => e.usuario)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme>()
				.Property(e => e.Sucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme>()
				.Property(e => e.CCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme>()
				.Property(e => e.SubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme>()
				.Property(e => e.Ci)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme>()
				.Property(e => e.Descripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme>()
				.Property(e => e.Valor1)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpInforme>()
				.Property(e => e.Valor2)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpInforme>()
				.Property(e => e.Formato)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme>()
				.Property(e => e.StrNotas)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme1>()
				.Property(e => e.Linea)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme1>()
				.Property(e => e.usuario)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme1>()
				.Property(e => e.Sucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme1>()
				.Property(e => e.CCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme1>()
				.Property(e => e.SubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme1>()
				.Property(e => e.Descripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme1>()
				.Property(e => e.Valor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpInforme1>()
				.Property(e => e.Formato)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme1>()
				.Property(e => e.Ci)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme2>()
				.Property(e => e.Linea)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme2>()
				.Property(e => e.usuario)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme2>()
				.Property(e => e.Sucursal)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme2>()
				.Property(e => e.CCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme2>()
				.Property(e => e.SubCCosto)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme2>()
				.Property(e => e.Descripcion)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme2>()
				.Property(e => e.Valor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpInforme2>()
				.Property(e => e.Formato)
				.IsUnicode(false);

			modelBuilder.Entity<TmpInforme2>()
				.Property(e => e.Ci)
				.IsUnicode(false);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.IntSalarioActual)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.StrMotivoRetiro)
				.IsUnicode(false);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.IntLiqAuxTransporte)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.IntBaseCesantias)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.IntAnticipoCesantias)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.IntLiqCesantias)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.IntAnticipoIntCesantias)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.IntLiqIntCesantias)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.IntBaseVacaciones)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.IntLiqVacaciones)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.IntBasePrima)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.IntLiqPrima)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.IntLiqIndemnizacion)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.StrLiqCesantias)
				.IsUnicode(false);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.StrLiqIntCesantias)
				.IsUnicode(false);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.StrLiqVacaciones)
				.IsUnicode(false);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.StrLiqPrima)
				.IsUnicode(false);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.StrLiqIndemnizacion)
				.IsUnicode(false);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.IntBaseCesantiasAnt)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.IntAnticipoCesantiasAnt)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.IntLiqCesantiasAnt)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.IntAnticipoIntCesantiasAnt)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.IntLiqIntCesantiasAnt)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.StrLiqCesantiasAnt)
				.IsUnicode(false);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.StrLiqIntCesantiasAnt)
				.IsUnicode(false);

			modelBuilder.Entity<TMPLiquidacionEmpleados>()
				.Property(e => e.IntLiqPago)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpMovCaja>()
				.Property(e => e.IntDocumento)
				.IsUnicode(false);

			modelBuilder.Entity<TmpMovCaja>()
				.Property(e => e.IntValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpMovCaja>()
				.Property(e => e.Intsaldo)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpMovCaja>()
				.Property(e => e.StrObs)
				.IsUnicode(false);

			modelBuilder.Entity<TmpProductos>()
				.Property(e => e.StrUsuario)
				.IsUnicode(false);

			modelBuilder.Entity<TmpProductos>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TmpProductos>()
				.Property(e => e.IntSaldoI)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpProductos>()
				.Property(e => e.IntEntradas)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpProductos>()
				.Property(e => e.IntSalidas)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpProductos>()
				.Property(e => e.IntCantidadFinal)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpProductos>()
				.Property(e => e.IntValorFinal)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpProductos>()
				.Property(e => e.IntValorTotalFinal)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpRotacionInventario>()
				.Property(e => e.StrProducto)
				.IsUnicode(false);

			modelBuilder.Entity<TmpRotacionInventario>()
				.Property(e => e.IntVentasDia)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TmpRotacionInventario>()
				.Property(e => e.IntVentasMes)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TmpRotacionInventario>()
				.Property(e => e.IntVMesAnterior)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TmpRotacionInventario>()
				.Property(e => e.IntSaldo)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TmpRotacionInventario>()
				.Property(e => e.IntPromedio)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TmpRotacionInventario>()
				.Property(e => e.IntReorden)
				.HasPrecision(17, 0);

			modelBuilder.Entity<TmpRotacionInventario>()
				.Property(e => e.IntVrUltCompra)
				.HasPrecision(17, 2);

			modelBuilder.Entity<TmpRotacionInventario>()
				.Property(e => e.StrUsuarioGra)
				.IsUnicode(false);

			modelBuilder.Entity<TmpVacacionesMasiva>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TmpVacacionesMasiva>()
				.Property(e => e.StrNombre)
				.IsUnicode(false);

			modelBuilder.Entity<TmpVacacionesMasiva>()
				.Property(e => e.IntBasico)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TmpVacacionesMasiva>()
				.Property(e => e.IntPromedio)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TmpVacacionesMasiva>()
				.Property(e => e.IntValor)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TmpVacacionesMasiva>()
				.Property(e => e.IntValorAct)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TmpVacacionesMasiva>()
				.Property(e => e.IntValorAnt)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TmpVacacionesMasiva>()
				.Property(e => e.IntValorDis)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TmpVacacionesMasiva>()
				.Property(e => e.IntValorCom)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TmpVacacionesMasiva>()
				.Property(e => e.IntValorPV)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TmpVacacionesMasiva>()
				.Property(e => e.IntValorP1)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TmpVacacionesMasiva>()
				.Property(e => e.IntValorP2)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TmpVacacionesMasiva>()
				.Property(e => e.IntValorP3)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TmpVacacionesMasiva>()
				.Property(e => e.IntValorPC1)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TmpVacacionesMasiva>()
				.Property(e => e.IntValorPC2)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TmpVacacionesMasiva>()
				.Property(e => e.IntValorPC3)
				.HasPrecision(18, 0);

			modelBuilder.Entity<TmpVacacionesMasiva>()
				.Property(e => e.IntBase)
				.HasPrecision(18, 0);

			modelBuilder.Entity<cdr>()
				.Property(e => e.clid)
				.IsUnicode(false);

			modelBuilder.Entity<cdr>()
				.Property(e => e.src)
				.IsUnicode(false);

			modelBuilder.Entity<cdr>()
				.Property(e => e.dst)
				.IsUnicode(false);

			modelBuilder.Entity<cdr>()
				.Property(e => e.dcontext)
				.IsUnicode(false);

			modelBuilder.Entity<cdr>()
				.Property(e => e.channel)
				.IsUnicode(false);

			modelBuilder.Entity<cdr>()
				.Property(e => e.dstchannel)
				.IsUnicode(false);

			modelBuilder.Entity<cdr>()
				.Property(e => e.lastapp)
				.IsUnicode(false);

			modelBuilder.Entity<cdr>()
				.Property(e => e.lastdata)
				.IsUnicode(false);

			modelBuilder.Entity<cdr>()
				.Property(e => e.disposition)
				.IsUnicode(false);

			modelBuilder.Entity<cdr>()
				.Property(e => e.accountcode)
				.IsUnicode(false);

			modelBuilder.Entity<cdr>()
				.Property(e => e.userfield)
				.IsUnicode(false);

			modelBuilder.Entity<cdr>()
				.Property(e => e.uniqueid)
				.IsUnicode(false);

			modelBuilder.Entity<dtproperties>()
				.Property(e => e.property)
				.IsUnicode(false);

			modelBuilder.Entity<dtproperties>()
				.Property(e => e.value)
				.IsUnicode(false);

			modelBuilder.Entity<TmpSp_Cartera>()
				.Property(e => e.IntTransaccion)
				.IsUnicode(false);

			modelBuilder.Entity<TmpSp_Cartera>()
				.Property(e => e.StrTercero)
				.IsUnicode(false);

			modelBuilder.Entity<TmpSp_Cartera>()
				.Property(e => e.IntCuota)
				.IsUnicode(false);

			modelBuilder.Entity<TmpSp_Cartera>()
				.Property(e => e.StrGrupo)
				.IsUnicode(false);

			modelBuilder.Entity<TmpSp_Cartera>()
				.Property(e => e.IntSaldoI)
				.HasPrecision(38, 5);

			modelBuilder.Entity<TmpSp_Cartera>()
				.Property(e => e.IntSaldoF)
				.HasPrecision(38, 5);

			modelBuilder.Entity<TmpSp_Cartera>()
				.Property(e => e.StrTipoCartera)
				.IsUnicode(false);

			modelBuilder.Entity<TmpSp_Cartera>()
				.Property(e => e.IntDocRef)
				.IsUnicode(false);

			modelBuilder.Entity<TmpSp_Cartera>()
				.Property(e => e.StrClase)
				.IsUnicode(false);

			modelBuilder.Entity<TmpSp_Cartera>()
				.Property(e => e.IntVrDocumento)
				.HasPrecision(38, 5);

			modelBuilder.Entity<TmpSp_Cartera>()
				.Property(e => e.IntIngresos)
				.HasPrecision(38, 5);

			modelBuilder.Entity<TmpSp_Cartera>()
				.Property(e => e.IntPagos)
				.HasPrecision(38, 5);

			modelBuilder.Entity<TmpSp_Cartera>()
				.Property(e => e.StrLocal)
				.IsUnicode(false);

			modelBuilder.Entity<TmpSp_Cartera>()
				.Property(e => e.StrDescripcionLocal)
				.IsUnicode(false);

			modelBuilder.Entity<TmpSp_Cartera>()
				.Property(e => e.IntIntereses)
				.HasPrecision(38, 5);

			modelBuilder.Entity<TmpSp_Cartera>()
				.Property(e => e.StrIdVendedor)
				.IsUnicode(false);

			modelBuilder.Entity<TmpTemporal>()
				.Property(e => e.StrEmpleado)
				.IsUnicode(false);

			modelBuilder.Entity<TmpTemporal>()
				.Property(e => e.StrConcepto)
				.IsUnicode(false);

			modelBuilder.Entity<TmpTemporal>()
				.Property(e => e.intValor)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpTemporal>()
				.Property(e => e.IntValorbase)
				.HasPrecision(17, 5);

			modelBuilder.Entity<TmpTemporal>()
				.Property(e => e.IntHoras)
				.HasPrecision(17, 5);



		
			
		}

	}
}
