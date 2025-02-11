using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.HGIErp_Funciones
{
    public class Cl_FuncionesErp : BaseObject<TblEmpresas>
    {
        public Cl_FuncionesErp(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        public void MensajePeriodoGuardado(int PAno, int PPeriodo, int PAplicacion)
        {
            try
            {
                int IdAplicativo = Cl_VariablesGlobales.IdAplicativo;

                switch (PAplicacion)
                {
                    case 1:
                        throw new ApplicationException(string.Format("El periodo Administrativo {0} de {1} se encuentra guardado", PPeriodo, PAno));

                    case 2:
                        throw new ApplicationException(string.Format("El periodo Contable {0} de {1} se encuentra guardado", PPeriodo, PAno));

                    case 23:
                        throw new ApplicationException(string.Format("El periodo Administrativo {0} de {1} se encuentra guardado", PPeriodo, PAno));

                    case 24:
                        throw new ApplicationException(string.Format("El periodo Contable {0} de {1} se encuentra guardado", PPeriodo, PAno));

                    case 25:
                        throw new ApplicationException("El periodo " + PPeriodo + " de " + PAno + " Esta Guardado");

                    case 26:
                        throw new ApplicationException("El periodo " + PPeriodo + " de " + PAno + " Esta Guardado");

                    default:
                        break;
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public void TablaCampo(ref string Ptabla, ref string[] PArrclave, ref string Pdes, ref string Pdes1, ref int PAncho)
        {
            string PClave = "";
            PAncho = 45;

            string PlanContable = autenticacion.App_Parametros.UsuarioModoContable == 1 ? "TblPlanContableNIIF" : "TblPlanContablePCGA";

            switch (Ptabla.ToLower())
            {
                case "tblplancontable":
                    Ptabla = "PlanContable";
                    break;
            }

            switch (Ptabla.ToLower())
            {
                case "sysaudit":
                    PClave = "IntId";
                    Pdes = "IntId";
                    break;

                case "tblacciones":
                    PClave = "IntIdAccion";
                    Pdes = "StrDescripcion";
                    break;

                case "tblactividades":
                case "tblactividadescaso":
                case "tblactividadesoportunidad":
                case "tblactividadesgestionter":
                    PClave = "StrIdActividad";
                    Pdes = "StrDescripcion";
                    break;

                case "tblactividadeco":
                    PClave = "StrIdActividadEco";
                    Pdes = "StrDescripcion";
                    break;

                case "tblagendaestados":
                    //PClave = "StrIdArea";
                    PClave = "IntCodigo";
                    //Pdes = "StrDescripcion";
                    Pdes = "StrNombre";
                    break;

                case "tblanimales":
                    PClave = "IdAnimal";
                    Pdes = "Nombre";
                    break;

                case "tblareas":
                    PClave = "StrIdArea";
                    Pdes = "StrDescripcion";
                    break;

                case "tblactparametro1":
                    PClave = "StrIdParametro1";
                    Pdes = "StrDescripcion";
                    break;

                case "tblbancos":
                    PClave = "StrIdBanco";
                    Pdes = "StrDescripcion";
                    break;

                case "tblbarrios":
                    PClave = "StrIdBarrio";
                    Pdes = "StrDescripcion";
                    break;

                case "tblbloques":
                    PClave = "StrIdBloque";
                    Pdes = "StrDescripcion";
                    break;

                case "tblbodegas":
                    PClave = "IntIdBodega";
                    Pdes = "StrBodega";
                    break;

                case "tblcajas":
                case "tblcajasu":
                    PClave = "TblCajas.StrIdCaja";
                    Pdes = "StrDescripcion";
                    break;

                case "tblcaracteristicas":
                    Pdes = "StrDescripcion";
                    PArrclave = new string[4];
                    PArrclave[0] = "StrIdCaracteristica";
                    PArrclave[1] = "IntCaracteristica";
                    PArrclave[2] = "StrLinea";
                    PArrclave[3] = "IntItem";
                    break;

                case "tblcargos":
                    PClave = "StrIdCargo";
                    Pdes = "StrNombre";
                    break;

                case "tblcategoriasprod":
                    PClave = "StrIdCategoria";
                    Pdes = "StrDescripcion";
                    break;

                case "tblcategoriapuntos":
                    PClave = "StrIdCategoriaPuntos";
                    Pdes = "StrDescripcion";
                    break;

                case "tblcausas":
                case "tblcausascaso":
                case "tblcausasoportunidad":
                case "tblcausastercero":
                    PClave = "StrIdCausa";
                    Pdes = "StrDescripcion";
                    break;

                case "tblccosto":
                    PArrclave = new string[2];
                    PArrclave[0] = "StrIdCCosto";
                    PArrclave[1] = "IntEmpresa";
                    Pdes = "StrDescripcion";
                    break;

                case "tblciudades":
                    PClave = "StrIdCiudad";
                    Pdes = "StrDescripcion";
                    break;

                case "tblclases":
                case "tblclasesproductos":
                case "tblclasescausaciones":
                    PClave = "StrIdClase";
                    Pdes = "StrDescripcion";
                    break;

                case "tblcolores":
                    PClave = "StrIdColor";
                    Pdes = "TblColores.StrDescripcion";
                    break;

                case "tblcoloresdoc":
                    PClave = "TblColores.StrIdColor";
                    Pdes = "TblColores.StrDescripcion";
                    break;

                case "tblclasesdoc":
                    PClave = "StrIdClaseDoc";
                    Pdes = "StrDescripcion";
                    break;

                case "tblcompetidores":
                    PClave = "IdCompetidor";
                    Pdes = "StrDescripcion";
                    break;

                case "tblcomprobantes":
                    PArrclave = new string[2];
                    PArrclave[0] = "StrIdComprobante";
                    PArrclave[1] = "IntEmpresa";
                    Pdes = "StrDescripcion";
                    break;

                case "tblconactivos":
                    PArrclave = new string[2];
                    PArrclave[0] = "StrIdActivo";
                    PArrclave[1] = "IntEmpresa";
                    Pdes = "StrDescripcion";
                    break;

                case "tblconceptosdocadicionaldian":
                    PClave = "StrIdCodigo";
                    Pdes = "StrDescripcion";
                    break;

                case "tblconceptosnom":
                    PClave = "StrIdConcepto";
                    Pdes = "StrDescripcion";
                    break;

                case "tblconceptosnomdian":
                    PArrclave = new string[2];
                    PArrclave[0] = "StrIdCodigoDian";
                    PArrclave[1] = "IntOperacion";
                    Pdes = "StrDescripcion";
                    break;

                case "tblconceptospago":
                    PClave = "StrIdConceptoPago";
                    Pdes = "StrDescripcion";
                    break;

                case "tblconceptosnotasdian":
                    PClave = "IntidCodigo";
                    Pdes = "StrDescripcion";
                    break;

                case "tblcondocumentos":
                    PArrclave = new string[3];
                    PArrclave[0] = "IntEmpresa";
                    PArrclave[1] = "StrComprobante";
                    PArrclave[2] = "IntDocumento";
                    break;

                case "tblcondetalledocumentos":
                    PArrclave = new string[4];
                    PArrclave[0] = "IntEmpresa";
                    PArrclave[1] = "StrComprobante";
                    PArrclave[2] = "IntDocumento";
                    PArrclave[3] = "IntId";
                    break;

                case "tblcongrupos":
                    PArrclave = new string[2];
                    PArrclave[0] = "IntIdConGrupo";
                    PArrclave[1] = "IntEmpresa";
                    Pdes = "StrDescripcion";
                    break;

                case "tblconsultas":
                    PClave = "StrIdConsulta";
                    Pdes = "StridConsulta";
                    break;

                case "tblcorreosbloqueados":
                    PClave = "StrMail";
                    Pdes = "StrDescripcion";
                    break;

                case "tblcorreosenvio":
                    PArrclave = new string[2];
                    PArrclave[0] = "StrIdMail";
                    PArrclave[1] = "StrCampania";
                    break;

                case "tblcontactos":
                    PArrclave = new string[2];
                    PArrclave[0] = "StrIdContacto";
                    PArrclave[1] = "StrTercero";
                    break;

                case "tblcontactoscargo":
                    PArrclave = new string[3];
                    PArrclave[0] = "StrTercero";
                    PArrclave[1] = "StrContacto";
                    PArrclave[2] = "StrCargo";
                    break;

                case "tblcontactosreferencia":
                    PArrclave = new string[3];
                    PArrclave[0] = "StrTercero";
                    PArrclave[1] = "StrContacto";
                    PArrclave[2] = "StrReferencia";
                    break;

                case "tblcorreoscampanias":
                    PClave = "StrIdCampania";
                    Pdes = "StrDescripcion";
                    break;

                case "tblcrmparametro1":
                    PClave = "StrIdParametro";
                    Pdes = "StrDescripcion";
                    break;

                case "tblcrmparametro2":
                    PClave = "StrIdParametro";
                    Pdes = "StrDescripcion";
                    break;

                case "tblcrmparametro3":
                    PClave = "StrIdParametro";
                    Pdes = "StrDescripcion";
                    break;

                case "tblcrmparametro4":
                    PClave = "StrIdParametro";
                    Pdes = "StrDescripcion";
                    break;

                case "tbldenominaciones":
                    PClave = "StrIdDenominacion";
                    Pdes = "StrDescripcion";
                    break;

                case "tbldependencias":
                    PClave = "IntIdVinculado";
                    Pdes = "StrNombre";
                    break;

                case "tbldepartamento":
                    PClave = "StrIdCodigo";
                    Pdes = "StrDescripcion";
                    break;

                case "tbldetalledocumentos":
                    PArrclave = new string[10];
                    PArrclave[0] = "IntEmpresa";
                    PArrclave[1] = "IntTransaccion";
                    PArrclave[2] = "IntDocumento";
                    PArrclave[3] = "StrProducto";
                    PArrclave[4] = "StrLote";
                    PArrclave[5] = "StrTalla";
                    PArrclave[6] = "StrColor";
                    PArrclave[7] = "IntBodega";
                    PArrclave[8] = "StrSerie";
                    PArrclave[9] = "StrSerie1";
                    break;

                case "tbldetalledocumentosgastos":
                    PArrclave = new string[4];
                    PArrclave[0] = "IntEmpresa";
                    PArrclave[1] = "IntTransaccion";
                    PArrclave[2] = "IntDocumento";
                    PArrclave[3] = "IntRegistro";
                    break;

                case "tbldetalleinformes":
                    PArrclave = new string[3];
                    PArrclave[0] = "IntInforme";
                    PArrclave[1] = "StrLinea";
                    PArrclave[2] = "IntEmpresa";
                    Pdes = "StrLinea";
                    break;

                case "tbldiagnosticos":
                case "tbldiagnosticocaso":
                case "tbldiagnosticosincap":
                    PClave = "StrIdDiagnostico";
                    Pdes = "StrDescripcion";
                    break;

                case "tbldispositivos":
                    PClave = "StrIdDispositivo";
                    Pdes = "StrDescripcion";
                    break;

                case "tbldivipola":
                    PClave = "StrIdCodigo";
                    Pdes = "StrDescripcion";
                    break;

                case "tbldescuentos":
                    PClave = "StrIdDescuento";
                    Pdes = "StrDescripcion";
                    break;

                case "tbldocumentos":
                case "tblfacturae":
                    PArrclave = new string[3];
                    PArrclave[0] = "IntEmpresa";
                    PArrclave[1] = "IntTransaccion";
                    PArrclave[2] = "IntDocumento";
                    break;

                case "tbldocumentoscuotas":
                    PArrclave = new string[4];
                    PArrclave[0] = "IntEmpresa";
                    PArrclave[1] = "IntTransaccion";
                    PArrclave[2] = "IntDocumento";
                    PArrclave[3] = "IntCuota";
                    break;

                case "tbldocumentospago":
                    PArrclave = new string[5];
                    PArrclave[0] = "IntEmpresa";
                    PArrclave[1] = "IntTransaccion";
                    PArrclave[2] = "IntDocumento";
                    PArrclave[3] = "IntForPago";
                    PArrclave[4] = "StrDocref";
                    break;

                case "tbldocpagos":
                    PArrclave = new string[3];
                    PArrclave[0] = "IntEmpresa";
                    PArrclave[1] = "IntTipoRecibo";
                    PArrclave[2] = "IntRecibo";
                    break;

                case "tbldotaciones":
                    PClave = "StrIdDotacion";
                    Pdes = "StrDescripcion";
                    break;

                case "tblempresas":
                    PClave = "IntIdEmpresa";
                    Pdes = "StrEmpresa";
                    break;

                case "tblenctipoencuestas":
                    PClave = "IntIdTipoEncuesta";
                    Pdes = "StrDescripcion";
                    //PAncho = 80;
                    break;

                case "tblenctipopreguntas":
                    PClave = "IntIdTipoPregunta";
                    Pdes = "StrDescripcion";
                    //PAncho = 80;
                    break;

                case "tblensamble":
                    PArrclave = new string[4];
                    PArrclave[0] = "IntEmpresa";
                    PArrclave[1] = "StrProductoPPal";
                    PArrclave[2] = "StrProductoSecundario";
                    PArrclave[3] = "IntTipo";
                    break;

                case "tblestablecimientos":
                    PClave = "StrIdEstablecimiento";
                    Pdes = "StrDescripcion";
                    break;

                case "tblextensionesdian":
                    PArrclave = new string[3];
                    PArrclave[0] = "IntEmpresa";
                    PArrclave[1] = "IntTransaccion";
                    PArrclave[2] = "IntDocumento";
                    break;

                case "tblfacturaserie":
                    PArrclave = new string[4];
                    PArrclave[0] = "StrTercero";
                    PArrclave[1] = "StrProducto";
                    PArrclave[2] = "StrLocal";
                    PArrclave[3] = "StrSerie";
                    break;

                case "tblforpagos":
                case "tbldetallepagos":
                    PArrclave = new string[4];
                    PArrclave[0] = "IntEmpresa";
                    PArrclave[1] = "IntTipoRecibo";
                    PArrclave[2] = "IntRecibo";
                    PArrclave[3] = "IntRegistro";
                    break;

                case "tblformatosnet":
                    PClave = "IntIdFormato";
                    Pdes = "StrNombre";
                    PAncho = 80;
                    break;

                case "tblempleados":
                    PClave = "StrIdEmpleado";
                    Pdes = "StrNombre";
                    PAncho = 80;
                    break;

                case "tblempleadoscontratos":
                    PClave = "StrEmpleado";
                    Pdes = "IntContrato";
                    break;

                case "tblentidades":
                    PClave = "StrIdEntidad";
                    Pdes = "StrDescripcion";
                    break;

                case "tblescolaridad":
                    PClave = "StrIdEscolaridad";
                    Pdes = "StrDescripcion";
                    break;

                case "tblestado":
                    PClave = "IntIdEstado";
                    Pdes = "StrDescripcion";
                    break;

                case "tblestados":
                    PClave = "IntIdEstado";
                    Pdes = "StrDescripcion";
                    break;

                case "tblevaluacion":
                    PClave = "IntIdEvaluacion";
                    Pdes = "StrEvaluacion";
                    break;

                case "tbleventos":
                    PClave = "IntIdEvento";
                    Pdes = "IntIdEvento";
                    break;

                case "tblfisico":
                    PArrclave = new string[8];
                    PArrclave[0] = "IntEmpresa";
                    PArrclave[1] = "IntAno";
                    PArrclave[2] = "IntPeriodo";
                    PArrclave[3] = "IntBodega";
                    PArrclave[4] = "StrProducto";
                    PArrclave[5] = "StrLote";
                    PArrclave[6] = "StrTalla";
                    PArrclave[7] = "StrColor";
                    break;

                case "tblfisicofecha":
                    PArrclave = new string[9];
                    PArrclave[0] = "IntEmpresa";
                    PArrclave[1] = "IntAno";
                    PArrclave[2] = "IntPeriodo";
                    PArrclave[3] = "IntBodega";
                    PArrclave[4] = "DatFecha";
                    PArrclave[5] = "StrProducto";
                    PArrclave[6] = "StrLote";
                    PArrclave[7] = "StrTalla";
                    PArrclave[8] = "StrColor";
                    break;

                case "tblfondos":
                case "tblfondospension":
                case "tblfondoscesantias":
                case "tblfondossalud":
                case "tblfondosccf":
                case "tblfondosriesgos":
                    PClave = "StrIdFondo";
                    Pdes = "StrDescripcion";
                    break;

                case "tblformasdepago":
                    PClave = "IntIdFormaPago";
                    Pdes = "StrDescripcion";
                    break;

                case "tblformasdepagodian":
                    PClave = "StrIdCodigo";
                    Pdes = "StrDescripcion";
                    break;

                case "tblfuentes":
                    PClave = "IdFuente";
                    Pdes = "Descripcion";
                    break;

                case "tblgrupos":
                    PClave = "StrIdGrupo";
                    Pdes = "StrDescripcion";
                    break;

                case "tblgrupos1":
                    PClave = "IdGrupo1";
                    Pdes = "Descripcion";
                    break;

                case "tblgrupos2":
                    PClave = "IdGrupo2";
                    Pdes = "Descripcion";
                    break;

                case "tblgrupoactivos":
                    PArrclave = new string[2];
                    PArrclave[0] = "StrIdGrupoActivo";
                    PArrclave[1] = "IntEmpresa";
                    Pdes = "StrDescripcion";
                    break;

                case "tblgruposconcepto":
                    PClave = "IntIdGrupo";
                    Pdes = "StrDescripcion";
                    break;

                case "tblgruposugpp":
                    PClave = "StrIdGrupoUGPP";
                    Pdes = "StrDescripcion";
                    break;

                case "tblimagenes":
                    PArrclave = new string[4];
                    PArrclave[0] = "IntEmpresa";
                    PArrclave[1] = "StrTabla";
                    PArrclave[2] = "StrIdCodigo";
                    PArrclave[3] = "IntOrden";
                    break;

                case "tblimpuesto1":
                    PClave = "IntIdCodigo";
                    Pdes = "StrDescripcion";
                    break;

                case "tblinformes":
                    PArrclave = new string[2];
                    PArrclave[0] = "IntIdInforme";
                    PArrclave[1] = "IntEmpresa";
                    Pdes = "StrDescripcion";
                    break;

                case "tblivas":
                    PClave = "IntIdIva";
                    Pdes = "StrDescripcion";
                    break;

                case "tblmaximominimo":
                    PArrclave = new string[2];
                    PArrclave[0] = "StrProducto";
                    PArrclave[1] = "IntBodega";
                    break;

                case "tblmodelosref":
                    PClave = "StrModelo";
                    Pdes = "StrNombre";
                    break;

                case "tbllineas":
                    PClave = "StrIdLinea";
                    Pdes = "StrDescripcion";
                    break;

                case "tbllineasref":
                    PClave = "IdReferenciaLinea";
                    Pdes = "StrDescripcion";
                    break;

                case "tbllistachequeo":
                    Pdes = "StrDescripcion";
                    PArrclave = new string[2];
                    PArrclave[0] = "IntIdItem";
                    PArrclave[1] = "StrLinea";
                    break;

                case "tbllocales":
                    PClave = "StrIdLocal";
                    Pdes = "StrDescripcion";
                    break;

                case "tbllotes":
                    // PClave = "StrLote";  // Descomentarlo si se necesita
                    Pdes = "DatVencimiento";
                    PArrclave = new string[4];
                    PArrclave[0] = "StrProducto";
                    PArrclave[1] = "StrLote";
                    PArrclave[2] = "StrTalla";
                    PArrclave[3] = "StrColor";
                    break;

                case "qrylotes":
                case "tbllotescant":
                    PClave = "StrLote";
                    try
                    {
                        if (context.TblEmpresas.Where(x => x.IntIdEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).Select(x => x.IntFechaLote).FirstOrDefault() == 0)
                        {
                            Pdes = "DatProduccion";
                        }
                        else
                        {
                            Pdes = "DatVencimiento";
                        }
                    }
                    catch (Exception ex)
                    {
                        // Manejar la excepción si es necesario
                    }
                    break;

                case "tbllotesg":
                    PClave = "IdLote";
                    Pdes = "Descripcion";
                    break;

                case "tblmarcasref":
                    PClave = "StrIdReferenciaMarca";
                    Pdes = "StrDescripcion";
                    break;

                case "tblmmconceptos":
                    PClave = "StrIdConcepto";
                    Pdes = "StrDescripcion";
                    break;

                case "tblmmformatos":
                    PClave = "StrIdFormato";
                    Pdes = "StrDescripcion";
                    break;

                case "tblmmformatosvalor":
                    PClave = "IntValor";
                    Pdes = "StrCodigo";
                    Pdes1 = "StrDescripcion";
                    break;

                case "tblmonedas":
                    PClave = "StrIdMoneda";
                    Pdes = "StrDescripcion";
                    break;

                case "tblnivenevento":
                    PClave = "IntIdNivel";
                    Pdes = "StrDescripcion";
                    break;

                case "tblopciones":
                    PClave = "IdOpcion";
                    Pdes = "Descripcion";
                    PAncho = 80;
                    break;

                case "tbloportunidades":
                    PClave = "IdOportunidad";
                    Pdes = "Nombre";
                    PAncho = 80;
                    break;

                case "tblparametroscontabilidadadm":
                    PArrclave = new string[4];
                    PArrclave[0] = "IntEmpresa";
                    PArrclave[1] = "IntTransaccion";
                    PArrclave[2] = "IntCabeza";
                    PArrclave[3] = "IntId";
                    break;

                case "tblparametroscontabilidadnom":
                    PArrclave = new string[3];
                    PArrclave[0] = "IntId";
                    PArrclave[1] = "IntEmpresa";
                    PArrclave[2] = "IntTipo";
                    break;

                case "tblparentesco":
                    PClave = "StrIdParentesco";
                    Pdes = "StrDescripcion";
                    break;

                case "tblpendientes":
                    PArrclave = new string[2];
                    PArrclave[0] = "IntEmpresa";
                    PArrclave[1] = "IntDocumento";
                    break;

                case "tblperfiles":
                    PClave = "IdPerfil";
                    Pdes = "Descripcion";
                    break;

                case "tblparametrosmesas":
                    PClave = "StrEstablecimiento";
                    Pdes = "StrMesa";
                    break;

                case "tblplancontable":
                case "tblplancontablepcga":
                case "tblplancontableneiif":
                    PArrclave = new string[2];
                    PArrclave[0] = "StrIdCuenta";
                    PArrclave[1] = "IntEmpresa";
                    Pdes = "StrDescripcion";
                    PAncho = 70;
                    break;

                case "tblposparametro1":
                    PClave = "StrIdParametro";
                    Pdes = "StrDescripcion";
                    break;

                case "tblposparametro2":
                    PClave = "StrIdParametro";
                    Pdes = "StrDescripcion";
                    break;

                case "tblpresentacion":
                    PClave = "StrUnidad";
                    Pdes = "IntCantidad";
                    PArrclave = new string[2];
                    PArrclave[0] = "StrProducto";
                    PArrclave[1] = "StrUnidad";
                    break;

                case "tblprodactividad":
                    PArrclave = new string[3];
                    PArrclave[0] = "StrProducto";
                    PArrclave[1] = "IntDias";
                    PArrclave[2] = "StrActividad";
                    break;

                case "tblpromocion":
                    PArrclave = new string[5];
                    PArrclave[0] = "DatFechaI";
                    PArrclave[1] = "DatFechaF";
                    PArrclave[2] = "StrLinea";
                    PArrclave[3] = "StrGrupo";
                    PArrclave[4] = "StrProducto";
                    break;

                case "qrypresentacion":
                case "qrypresentacione":
                    PClave = "StrUnidad";
                    Pdes = "IntCantidad";
                    break;

                case "tblprodparametro1":
                    PClave = "StrIdPParametro1";
                    Pdes = "StrDescripcion";
                    break;

                case "tblproductos":
                    PClave = "StrIdProducto";
                    Pdes = "StrDescripcion";
                    break;

                case "tblproductostercero":
                    PArrclave = new string[4];
                    PArrclave[0] = "StrProducto";
                    PArrclave[1] = "StrTercero";
                    PArrclave[2] = "StrLinea";
                    PArrclave[3] = "StrGrupo";
                    PArrclave[4] = "StrVinculado"; // Replaced the duplicate index with "StrVinculado"
                    Pdes = "StrDescripcion";
                    break;

                case "tblproductosequivalentes":
                    PArrclave = new string[2];
                    PArrclave[0] = "StrProducto";
                    PArrclave[1] = "StrEquivalente";
                    Pdes = "StrEquivalente";
                    break;

                case "tblprofesiones":
                    PClave = "IntIdProfesion";
                    Pdes = "StrNombre";
                    break;

                case "tblprovtecnologico":
                    PClave = "StrNit";
                    Pdes = "StrDescripcion";
                    break;

                case "tblprioridadeseventos":
                    PClave = "IntIdCodigo";
                    Pdes = "StrDescripcion";
                    break;

                case "tblpuesto":
                    PClave = "StrIdPuesto";
                    Pdes = "StrDescripcion";
                    break;

                case "tblsmscampanias":
                    PClave = "StrIdCampania";
                    Pdes = "StrDescripcion";
                    break;

                case "tblrazas":
                    PClave = "IdRaza";
                    Pdes = "Descripcion";
                    break;

                case "tblreferencias":
                    PClave = "StrIdReferencia";
                    Pdes = "StrDescripcion";
                    break;

                case "tblreferenciatercero":
                    PClave = "StrIdReferencia";
                    Pdes = "StrDescripcion";
                    break;

                case "tblreferencialinea":
                    PClave = "StrIdReferenciaLinea";
                    Pdes = "StrDescripcion";
                    break;

                case "tblreferenciamarca":
                    PClave = "StrIdReferenciaMarca";
                    Pdes = "StrDescripcion";
                    break;

                case "tblregimenlab":
                    PClave = "IntIdRegimen";
                    Pdes = "StrDescripcion";
                    break;

                case "tblregimentrib":
                    PClave = "IntIdRegimen";
                    Pdes = "StrDescripcion";
                    break;

                case "tblresponsabilidadesdian":
                    PClave = "StrIdCodigo";
                    Pdes = "StrDescripcion";
                    break;

                case "tblresultados":
                    PClave = "IdResultado";
                    Pdes = "StrDescripcion";
                    break;

                case "tblretencionfte":
                    PClave = "IntIdRetencion";
                    Pdes = "StrDescripcion";
                    break;

                case "tblsectores":
                    PClave = "StrIdSector";
                    Pdes = "StrDescripcion";
                    break;

                case "tblsubccosto":
                    PArrclave = new string[2];
                    PArrclave[0] = "StrIdSubCCosto";
                    PArrclave[1] = "IntEmpresa";
                    Pdes = "StrDescripcion";
                    break;

                case "tblsucursales":
                    PArrclave = new string[2];
                    PArrclave[0] = "StrIdSucursal";
                    PArrclave[1] = "IntEmpresa";
                    Pdes = "StrDescripcion";
                    break;

                case "tbltallas":
                    PClave = "StrIdTalla";
                    Pdes = "TblTallas.StrDescripcion";
                    break;

                case "tbltallasdoc":
                    PClave = "TblTallas.StrIdTalla";
                    Pdes = "TblTallas.StrDescripcion";
                    break;

                case "tbltareas":
                    PClave = "StrIdTarea";
                    Pdes = "StrDescripcion";
                    break;

                case "tbltareastipos":
                    PClave = "StrIdTipoTarea";
                    Pdes = "StrDescripcion";
                    break;

                case "tbltareastiposparametros":
                    PClave = "IntIdParametro";
                    Pdes = "StrParametro";
                    break;

                case "tbltarifasarp":
                    PClave = "StrIdCodigo";
                    Pdes = "StrDescripcion";
                    break;

                case "tbltarifascree":
                    PClave = "IntIdTarifaCree";
                    Pdes = "StrDescripcion";
                    break;

                case "tbltelefonos":
                    PArrclave = new string[2];
                    PArrclave[0] = "StrTercero";
                    PArrclave[1] = "StrTelefono";
                    break;

                case "tblterceros":
                case "tblterceros2":
                case "tbltercerosaux":
                case "tbltercerosmaestro":
                    PClave = "StrIdTercero";
                    Pdes = "StrNombre";
                    PAncho = 80;
                    break;

                case "tblterparametro1":
                case "tblterparametro2":
                case "tblterparametro3":
                case "tblterparametro4":
                case "tblterparametro5":
                    PClave = "StrIdParametro";
                    Pdes = "StrDescripcion";
                    break;

                case "tbltipos":
                    PClave = "StrIdTipo";
                    Pdes = "StrDescripcion";
                    break;

                case "tbltiposanimal":
                    PClave = "IdTipo";
                    Pdes = "Descripcion";
                    break;

                case "tbltiposcartera":
                    PClave = "StrIdTipoCartera";
                    Pdes = "StrDescripcion";
                    break;

                case "tbltipocontrato":
                    PClave = "IntIdTipoContrato";
                    Pdes = "StrDescripcionTipoContrato";
                    break;

                case "tbltiposcorreo":
                    PClave = "StrIdTipoCorreo";
                    Pdes = "StrDescripcion";
                    break;

                case "tbltiposcotizantes":
                    PClave = "StrIdTipo";
                    Pdes = "StrDescripcion";
                    break;

                case "tbltiposdoc":
                    PClave = "StrIdTipoDoc";
                    Pdes = "StrDescripcion";
                    break;

                case "tbltiposevento":
                    PClave = "StrIdTipo";
                    Pdes = "StrDescripcion";
                    break;

                case "tbltipostercero":
                    PClave = "IntIdTipoTercero";
                    Pdes = "StrDescripcion";
                    break;

                case "tbldescuentosdian":
                    PClave = "StrIdCodigo";
                    Pdes = "StrDescripcion";
                    break;

                case "tbltransaccionesactivar":
                    Pdes = "StrDescripcion";
                    Ptabla = "TblTransaccionesActivar";
                    PArrclave = new string[2];
                    PArrclave[0] = "IntIdTransaccion";
                    PArrclave[1] = "IntEmpresa";
                    break;

                case "tbltransacciones":
                case "tbltransaccionesdoc":
                case "tbltransaccionespag":
                case "tbltransaccionescau":
                    Pdes = "StrDescripcion";
                    if (Ptabla != "TblTransaccionesDoc")
                    {
                        Ptabla = "TblTransacciones";
                    }
                    PArrclave = new string[2];
                    PArrclave[0] = "IntIdTransaccion";
                    PArrclave[1] = "IntEmpresa";
                    break;

                case "tbltransportadores":
                    PClave = "StrIdTransportador";
                    Pdes = "StrDescripcion";
                    break;

                case "tblturnos":
                    PClave = "IntIdTurno";
                    Pdes = "StrDescripcion";
                    break;

                case "tblturnolaboradoperiodo":
                    PArrclave = new string[5];
                    PArrclave[0] = "IntEmpresa";
                    PArrclave[1] = "IntAno";
                    PArrclave[2] = "IntPeriodo";
                    PArrclave[3] = "StrEmpleado";
                    PArrclave[4] = "StrPuesto";
                    break;

                case "tblubicaciones":
                    PClave = "StrIdUbicacion";
                    Pdes = "StrDescripcion";
                    break;

                case "tblunidades":
                    PClave = "StrIdUnidad";
                    Pdes = "StrDescripcion";
                    break;

                case "tblusuarios":
                    PClave = "StrIdUsuario";
                    Pdes = "StrNombre";
                    break;

                case "tblvariables":
                    PClave = "IntIdVariable";
                    Pdes = "StrDescripcion";
                    break;

                case "tblvendedores":
                    PClave = "StrIdVendedor";
                    Pdes = "StrNombre";
                    break;

                case "tblversiones":
                    PClave = "StrIdVersion";
                    Pdes = "StrDescripcion";
                    break;

                case "tblvinculados":
                    PClave = "IntIdVinculado";
                    Pdes = "StrNombre";
                    PArrclave = new string[2];
                    PArrclave[0] = "IntIdVinculado";
                    PArrclave[1] = "StrTercero";
                    break;

                case "tblvotaciones":
                    PClave = "IntIdVotacion";
                    Pdes = "StrVotacion";
                    PArrclave = new string[2];
                    PArrclave[0] = "IntIdVotacion";
                    PArrclave[1] = "DatFecha";
                    break;

                case "qrytaract":
                    PClave = "StrIdCodigo";
                    Pdes = "StrDescripcion";
                    break;

                case "qrytipoaportes":
                case "qryaplicativos":
                case "qryediciones":
                case "qrytipoausentismo":
                    PClave = "Codigo";
                    Pdes = "Descripcion";
                    break;

                // TABLAS DE JET
                case "tblcompanias":
                case "tblcompanias2":
                    PClave = "StrIdCompania";
                    Pdes = "StrCompania";
                    break;

                case "tblaplicativos":
                    PClave = "IdAplicativo";
                    Pdes = "Aplicatvo";
                    break;

                case "tblediciones":
                    PClave = "IdEdicion";
                    Pdes = "Edicion";
                    break;

                case "tblproductospr":
                case "tblproductosped":
                case "tblpresupuesto":
                    PArrclave = new string[7];
                    PArrclave[0] = "IntEmpresa";
                    PArrclave[1] = "IntAno";
                    PArrclave[2] = "StrCuenta";
                    PArrclave[3] = "StrSucursal";
                    PArrclave[4] = "StrCCosto";
                    PArrclave[5] = "StrSubCCosto";
                    PArrclave[6] = "StrCuentaNiif";
                    break;

                case "tblvalornetor":
                    PArrclave = new string[6];
                    PArrclave[0] = "IntEmpresa";
                    PArrclave[1] = "IntAno";
                    PArrclave[2] = "IntPeriodo";
                    PArrclave[3] = "IntBodega";
                    PArrclave[4] = "StrProducto";
                    PArrclave[5] = "StrLote";
                    break;

                case "qryconsaldos":
                case "qryconsaldosniif":
                case "qryconsaldospcga":
                    PClave = "StrReferencia";
                    Pdes = "DatFecha";
                    break;

                case "tbldocparametro1":
                    PClave = "StrIdCodigo";
                    Pdes = "StrDescripcion";
                    break;

                case "tbloportunidadesedades":
                    PClave = "StrIdOportunidadesEdades";
                    Pdes = "StrDescripcion";
                    break;

                case "tbloportunidadespresupuesto":
                    PClave = "StrIdOportunidadesPresupuesto";
                    Pdes = "StrDescripcion";
                    break;

                case "tblprodparametro2":
                case "tblprodparametro3":
                case "tblprodparametro4":
                case "tblprodparametro5":
                case "tblprodparametro6":
                    PClave = "StrIdPParametro";
                    Pdes = "StrDescripcion";
                    break;

                case "productostercero":
                    PArrclave = new string[4];
                    PArrclave[0] = "StrTercero";
                    PArrclave[1] = "StrDescripcion";
                    PArrclave[2] = "IntPrecio";
                    PArrclave[3] = "StrMoneda";
                    break;

                case "tblestacionespos":
                    PClave = "StrIdEstacion";
                    Pdes = "StrDescripcion";
                    break;

                case "tblzonas":
                    PClave = "StrIdZona";
                    Pdes = "StrDescripcion";
                    break;

                case "tblresponsabilidaddesterceros":
                    PClave = "StrTercero";
                    Pdes = "StrResponsabilidad";
                    break;

                case "tbltipoprocesopuntoscolombia":
                    PClave = "IntTipoTransaccion";
                    Pdes = "StrDescripcion";
                    break;

                case "tblmovimientoscaja":
                    PClave = "IntIdRegistroCaja";
                    Pdes = "StrIdCaja";
                    break;

                default:
                    Ptabla = Ptabla;
                    PClave = "";
                    Pdes = "";
                    break;
            }

            if (PClave != "")
            {
                if (PArrclave[0] == "" || PArrclave[0] == null)
                    PArrclave[0] = PClave;
            }
        }

    }
}
