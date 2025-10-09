using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.Localizacion;
using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.Recursos;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral
{
    public class Ctrl_Empresas : BaseObject<TblEmpresas>
    {
        #region Constructores 
        public Ctrl_Empresas(ModeloAutenticacion autenticacion) : base(autenticacion) { }
        #endregion

        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblEmpresas Insertar(TblEmpresas objeto, int numero_empresa_licencia)
        {

            List<TblEmpresas> empresas = Consultar();

            int empresa_disponibles = empresas.Where(e => e.IntApl1.Equals(1)).Count();

            if ((empresa_disponibles + 1) > numero_empresa_licencia)
                throw new ApplicationException("Cantidad de Empresas no soportada por la licencia");

            TblEmpresas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto = Completar(objeto);

                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdEmpresa);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }


        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <param name="codigo">código actual</param>
        /// <returns>objeto</returns>
        public TblEmpresas Actualizar(TblEmpresas objeto)
        {
            TblEmpresas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");



                objeto_retorno = Consultar(objeto.IntIdEmpresa);
                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");


                objeto_retorno.IntApl1 = objeto.IntApl1;
                objeto_retorno.IntApl2 = objeto.IntApl2;
                objeto_retorno.IntApl3 = objeto_retorno.IntApl3;
                objeto_retorno.IntApl4 = objeto_retorno.IntApl4;
                objeto_retorno.IntAutoRetenedor = objeto.IntAutoRetenedor;
                objeto_retorno.IntGranContribuyente = objeto.IntGranContribuyente;
                objeto_retorno.IntRegimen = objeto.IntRegimen;
                objeto_retorno.IntResp05 = objeto.IntResp05;
                objeto_retorno.IntResp07 = objeto.IntResp07;
                objeto_retorno.IntResp09 = objeto.IntResp09;
                objeto_retorno.IntResp35 = objeto.IntResp35;
                objeto_retorno.IntTipoPersona = objeto.IntTipoPersona;
                objeto_retorno.StrActividad = objeto.StrActividad;
                objeto_retorno.StrCiudad = objeto.StrCiudad;
                objeto_retorno.StrDireccion = objeto.StrDireccion;
                objeto_retorno.StrDV = objeto.StrDV;
                objeto_retorno.StrEan = objeto.StrEan;
                objeto_retorno.StrEmpresa = objeto.StrEmpresa;
                objeto_retorno.StrFax = objeto.StrFax;
                objeto_retorno.StrMail = objeto.StrMail;
                objeto_retorno.StrNit = objeto.StrNit;
                objeto_retorno.StrSerialCloudServices = objeto.StrSerialCloudServices;
                objeto_retorno.StrSerialFacturaE = objeto.StrSerialFacturaE;
                objeto_retorno.StrTelefono = objeto.StrTelefono;
                objeto_retorno.StrTipoId = objeto.StrTipoId;
                objeto_retorno.StrWeb = objeto.StrWeb;
                objeto_retorno.strResolContri = objeto.strResolContri;

                objeto_retorno = this.Edit(objeto_retorno);
            }
            catch (Exception e)
            {
                throw e;
            }

            return objeto_retorno;
        }


        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <param name="codigo">código actual</param>
        /// <returns>objeto</returns>
        public void ActualizarLogo(int id_empresa, byte[] imagen)
        {
            try
            {
                DataTable dt = new DataTable();

                string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                string hex = (imagen == null || imagen.Length == 0) ? "NULL" : "0x" + BitConverter.ToString(imagen).Replace("-", string.Empty);

                string StrSql = "";
                StrSql += "UPDATE TblEmpresas" + Environment.NewLine;
                StrSql += "   SET Logo = " + hex + Environment.NewLine;
                StrSql += " WHERE IntIdEmpresa = " + id_empresa + ";" + Environment.NewLine;

                HGICtrlUtilidades.Funciones.Cl_Funciones.EjecutaInstruccion(StrSql, 1, conexion_sql);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }


        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblEmpresas Eliminar(TblEmpresas objeto)
        {
            TblEmpresas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);
                objeto_retorno = objeto;
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdEmpresa);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }


        #region Consultar

        /// <summary>
        /// Obtiene la lista de empresas.
        /// </summary>
        /// <returns></returns>
        public List<TblEmpresas> Consultar()
        {
            try
            {
                var datos_empresas = (from item in context.TblEmpresas
                                      select item).ToList();

                return datos_empresas;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Obtiene los datos de la compañía por código
        /// </summary>
        /// <param name="StrNit">identificación de la empresa</param>
        /// <returns></returns>
        public TblEmpresas Consultar(int IntIdEmpresa)
        {
            try
            {
                var datos_empresas = (from item in context.TblEmpresas
                                      where item.IntIdEmpresa == IntIdEmpresa
                                      select item).FirstOrDefault();

                return datos_empresas;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        public int ConsultarKardexAut(int IntIdEmpresa)
        {
            try
            {
                var datos_empresas = (from item in context.TblEmpresas
                                      where item.IntIdEmpresa == IntIdEmpresa
                                      select item.IntKardexAut).FirstOrDefault();

                return datos_empresas;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblEmpresas, loadOptions);

                    return resultado;
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion


        #region Completar 

        public static TblEmpresas Completar(TblEmpresas objeto)
        {
            try
            {
                objeto.IntTiempoTareas = 60;
                objeto.IntDiasCopia = 5;
                objeto.LogoEnInformes = 1;
                objeto.IntPlantillaDefault = 1;
                objeto.IntPlantillaEcomerce = 1;
                objeto.BitAutoGuardar = true;
                objeto.IntProcesosAdm = 1;
                objeto.BitEdadXFDoc = false;
                objeto.IntFechaActualDoc = 0;
                objeto.IntInfColumna1_1 = 30;
                objeto.IntInfColumna2 = 30;
                objeto.IntInfColumna2_1 = 60;
                objeto.IntInfColumna3 = 60;
                objeto.IntInfColumna3_1 = 90;
                objeto.IntInfColumna4 = 90;
                objeto.IntInfColumna4_1 = 120;
                objeto.IntInfColumna5 = 120;
                objeto.IntInfColumna5_1 = 180;
                objeto.IntInfColumna6 = 180;
                if (objeto.StrDescSerie == string.Empty)
                {
                    objeto.StrDescSerie = "Serie";
                }

                if (objeto.StrDescSerie1 == string.Empty)
                {
                    objeto.StrDescSerie1 = "Serie1";
                }

                if (objeto.StrDescSerie2 == string.Empty)
                {
                    objeto.StrDescSerie2 = "Serie2";
                }

                if (objeto.StrDescSerie3 == string.Empty)
                {
                    objeto.StrDescSerie3 = "Serie3";
                }
                objeto.StrDesAutoRetencion = "Aut. Rete Fte";
                //objeto.StrNombreLote = "Lote";
                //objeto.StrInvDesTalla = "Talla";
                //objeto.StrInvDesColor = "Color";
                objeto.IntCasoAuto = 1;
                if (objeto.StrIvaGeneral == string.Empty)
                {
                    objeto.StrIvaGeneral = "1";
                }
                objeto.IntPCajon = 1;
                objeto.IntPCajonBS = 9600;
                objeto.IntPCajonBDatos = 8;
                objeto.IntPBalanzaBParada = 1;
                objeto.IntPBalanzaFactor = 1;
                objeto.StrPBalanzaComPesa = "S11";
                objeto.StrPBalanzaComLector = "S08F";
                objeto.StrConceptoComision = "01";
                //objeto.StrFormatoValor = "n";
                //objeto.StrFormatoValorD = "n";
                //objeto.StrFormatoPorcentaje = "p";
                //objeto.StrFormatoValorContable = "n";
                //objeto.StrFormatoValorN = "n";
                //objeto.StrFormatoCantidad = "n";
                //objeto.StrFormatoCantidadN = "n";
                //objeto.StrFormatoPrecio = "n";
                //objeto.IntDecimalesCan = 2;
                //objeto.IntDecimalesPrecio = 2;
                //objeto.IntDecimalesPorcentaje = 2;
                objeto.StrNombreActParametro1 = "Aula";
                objeto.IntBloqueoDocumentoInterfaz = 1;
                objeto.StrRepLegal = "0";
                objeto.StrContador = "0";
                objeto.StrRevisorFiscal = "0";
                objeto.IntPedidosSoloTercero = 1;
                //objeto.IntPeriodosNom = 24;
                objeto.StrNovedadProducto = "0";
                //objeto.StrConceptoBasico = "0";
                //objeto.StrConceptoBasicoTurno = "0";
                //objeto.StrConceptoCesantias = "0";
                //objeto.StrConceptoIntCesantias = "0";
                //objeto.StrConceptoPrima = "0";
                //objeto.StrConceptoVacaciones = "0";
                objeto.StrConceptoVacacionesDef = "0";
                //objeto.StrConceptoVacacionesCom = "0";
                objeto.StrConceptoVacacionesAnt = "0";
                objeto.StrConceptoVacaAnticipada = "0";
                objeto.StrConceptoIndemnizacion = "0";
                objeto.StrConceptoEG = "0";
                objeto.StrConceptoEGFinal = "0";
                objeto.IntDiasEGInicial = 2;
                objeto.StrConceptoLM = "0";
                objeto.StrConceptoLNR = "0";
                objeto.StrConceptoAUS = "0";
                objeto.StrConceptoAT = "0";
                objeto.StrConceptoPriVac = "0";
                objeto.IntPrimaAuxTte = 1;
                objeto.IntCesantiasAuxTte = 1;
                objeto.IntTipoAportante = 1;
                objeto.IntFormulasLiqDef = 1;
                objeto.IntVlrFondoSolidaridad = 1;
                objeto.StrEmpleadoParametro1 = "Parametro 1";
                objeto.IntFestivosVacComp = 1;
                objeto.IntVacAnticipadas = 1;
                objeto.IntVacacionesNomina = 1;
                objeto.IntRecargoNovedad = 1;
                objeto.IntDeduccionRteFte = 1;
                //objeto.TblActividadDef = "0";
                //objeto.TblBarriosDef = "0";
                objeto.TblBancosDef = "0";
                objeto.TblBodegasDef = "0";
                //objeto.TblCCostoDef = "0";
                //objeto.TblCausasDef = "0";
                //objeto.TblCiudadesDef = "0";
                objeto.TblClasesDef = "0";
                objeto.TblConceptosPagoDef = "0";
                objeto.TblConceptosPagoDef = "0";
                objeto.TblConceptoPagoMVPDef = "0";
                objeto.TblCptoCambioMoneda = "0";
                //objeto.TblDiagnosticosDef = "0";
                //objeto.TblEntidadesDef = "0";
                //objeto.TblEstadosDef = "0";
                //objeto.TblEstadosCierre = "0";
                //objeto.TblFormasDePAgoDef = "0";
                objeto.TblFormaDefPagoPSE = "0";
                objeto.TblFormaDefPagoTaCredito = "0";
                objeto.TblFPAnticipoDef = "0";
                //objeto.TblGruposDef = "0";
                objeto.TblImpuesto1Def = "0";
                //objeto.TblIvasDef = "0";
                //objeto.TblLineasDef = "0";
                objeto.TblMonedasDef = "0";
                //objeto.TblNivelEventoDef = "0";
                objeto.TblProdParametro1Def = "0";
                objeto.TblProdParametro2Def = "0";
                objeto.TblProductosDef = "0";
                //objeto.TblReferenciasDef = "0";
                objeto.TblRegimenLabDef = "0";
                objeto.TblRetencionFteDef = "0";
                //objeto.TblSectoresDef = "0";
                //objeto.TblSubCCostoDef = "0";
                //objeto.TblSucursalesDef = "0";
                //objeto.TblTercerosDef = "0";
                objeto.TblTerParametro1Def = "0";
                objeto.TblTerParametro2Def = "0";
                objeto.TblTiposDef = "0";
                //objeto.TblTiposEventoDef = "0";
                //objeto.TblTiposTerceroDef = "0";
                objeto.TblTransportadoresDef = "0";
                //objeto.TblUnidadesDef = "0";
                //objeto.TblVendedoresDef = "0";
                //objeto.IntTipoPersonaDef = 1;
                //objeto.IntRegimenDef = 1;
                objeto.TblTiposDocDef = "01";
                objeto.IntPermiteDatoCero = 1;
                objeto.IntPermiteDatoCeroTbl = 1;
                objeto.CausacionImpuestos = true;
                objeto.FotoAgenda = true;
                objeto.StrFuenteNombre = "Arial";
                objeto.StrFuenteTamano = 6.75000M;
                objeto.StrFuenteDocNom = "Tahoma";
                objeto.StrFuenteDocTam = 8.25000M;
                objeto.StrFuenteNombrePOS = "Tahoma";
                objeto.StrFuenteTamanoPOS = 28.00000M;
                objeto.IntMargenSup = 25;
                objeto.IntMargenInf = 25;
                objeto.IntMargenDer = 25;
                objeto.IntMargenIzq = 25;
                objeto.IntGridAltoTit = 30;
                objeto.IntGridAltoFila = 20;
                objeto.IntGridAltoAnchar = true;
                //objeto.StrFormatoIValor = "#,###";
                //objeto.StrFormatoICantidad = "#,###";
                //objeto.StrFormatoIPrecio = "#,###";
                if (objeto.StrDocParametro1 == string.Empty)
                {
                    objeto.StrDocParametro1 = "Parametro 1";
                }

                if (objeto.StrProductoParametro1 == string.Empty)
                {
                    objeto.StrProductoParametro1 = "Parametro 1";
                }
                if (objeto.StrProductoParametro2 == string.Empty)
                {
                    objeto.StrProductoParametro2 = "Parametro 2";
                }
                if (objeto.StrProductoParametro3 == string.Empty)
                {
                    objeto.StrProductoParametro3 = "Parametro 3";
                }
                if (objeto.StrProductoParametro4 == string.Empty)
                {
                    objeto.StrProductoParametro4 = "Parametro 4";
                }
                if (objeto.StrProductoParametro5 == string.Empty)
                {
                    objeto.StrProductoParametro5 = "Parametro 5";
                }
                if (objeto.StrProductoParametro6 == string.Empty)
                {
                    objeto.StrProductoParametro6 = "Parametro 6";
                }


                if (objeto.StrTerceroParametro1 == string.Empty)
                {
                    objeto.StrTerceroParametro1 = "Parametro 1";
                }
                if (objeto.StrTerceroParametro2 == string.Empty)
                {
                    objeto.StrTerceroParametro2 = "Parametro 2";
                }
                if (objeto.StrTerceroParametro3 == string.Empty)
                {
                    objeto.StrTerceroParametro3 = "Parametro 3";
                }
                if (objeto.StrTerceroParametro4 == string.Empty)
                {
                    objeto.StrTerceroParametro4 = "Parametro 4";
                }
                if (objeto.StrTerceroParametro5 == string.Empty)
                {
                    objeto.StrTerceroParametro5 = "Parametro 5";
                }

                //objeto.StrCrmParametro1 = "Parametro1";
                //objeto.StrCrmParametro2 = "Parametro2";
                //objeto.StrCrmParametro3 = "Parametro3";
                //objeto.IntFecha1 = 1;
                //objeto.IntFecha2 = 1;
                //objeto.StrDesFecha1 = "FechaPr";
                //objeto.StrDesFecha2 = "Fecha2";
                //objeto.StrDesFecha3 = "Fecha3";
                //objeto.StrDesFecha4 = "Fecha4";

                if (objeto.StrNombreContactoTecnico1 == string.Empty)
                {
                    objeto.StrNombreContactoTecnico1 = "Tecnico 1";
                }

                if (objeto.StrNombreContactoTecnico2 == string.Empty)
                {
                    objeto.StrNombreContactoTecnico2 = "Tecnico 2";
                }

                if (objeto.StrNombreContactoTecnico3 == string.Empty)
                {
                    objeto.StrNombreContactoTecnico3 = "Tecnico 3";
                }

                if (objeto.StrNombreContactoTecnico4 == string.Empty)
                {
                    objeto.StrNombreContactoTecnico4 = "Tecnico 4";
                }

                if (objeto.StrNombreContactoTecnico5 == string.Empty)
                {
                    objeto.StrNombreContactoTecnico5 = "Tecnico 5";
                }

                objeto.StrTerceroDian = "Nit de La dian";
                objeto.IntConcatenaNombreTercero = 1;
                objeto.PhFacturaxInmueble = 1;
                objeto.IntPhTiempoAsamblea = 30;
                objeto.TblIncentivoProducto = "0";
                objeto.IntEdiDocPedido = 1;
                objeto.IntEdiCambiaPrecio = 1;
                objeto.IntEdiCantidadPedido = 2;
                objeto.StrTitulo1 = "AUTENTICACIÓN";
                objeto.StrBoton = "INGRESAR";
                objeto.IntMovilCampo1 = 0;
                objeto.IntMovilCampo2 = 0;
                objeto.IntMovilCampo3 = 0;
                objeto.IntMovilCampo4 = 0;
                objeto.IntMostrarSaldoCero = 1;
                objeto.IntPedidosEnCupoCartera = 0;
                objeto.IntInformacionXempresa = 1;
                objeto.IntMaestrosXempresa = 0;
                objeto.StrCargoCartera = "0";
                objeto.StrDetCarteraCtaDeterioro = "0";
                objeto.StrDetCarteraCtaGasto = "0";
                //objeto.StrIvaGeneral = "0";
                objeto.StrPBalanzaComPesa = "";
                objeto.StrPBalanzaComLector = "";
                objeto.StrNombreActParametro1 = "";
                objeto.StrTitulo1 = "";
                objeto.StrBoton = string.Empty;

                objeto.StrTransaccionDocEcommerce = string.Empty;
                objeto.StrTerceroDocEcommerce = string.Empty;
                objeto.StrVendedorDocEcommerce = string.Empty;
                objeto.StrBodegaDocEcommerce = string.Empty;
                objeto.StrTransaccionDocCRM = string.Empty;
                objeto.StrPerfilCrmUsuarioExterno = string.Empty;
                objeto.StrUrlCrm = string.Empty;

                if (objeto.StrPOSParametro1 == string.Empty)
                {
                    objeto.StrPOSParametro1 = "Parametro 1 Pos";
                }

                if (objeto.StrPOSParametro2 == string.Empty)
                {
                    objeto.StrPOSParametro2 = "Parametro 2 Pos";
                }



                return objeto;
            }
            catch (Exception)
            {

                throw;
            }
        }

        #endregion


        #region ParametrosGenerales

        public TblEmpresas ActualizarParametros(TblEmpresas objeto)
        {
            TblEmpresas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IntIdEmpresa);
                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //Campos pestaña General
                objeto_retorno.IntModoGral = objeto.IntModoGral;
                objeto_retorno.StrFormatoIValor = objeto.StrFormatoIValor;
                objeto_retorno.StrFormatoICantidad = objeto.StrFormatoICantidad;
                objeto_retorno.StrFormatoIPrecio = objeto.StrFormatoIPrecio;

                //Campos pestaña Admin/General
                objeto_retorno.StrFormatoValor = objeto.StrFormatoValor;
                objeto_retorno.StrFormatoValorD = objeto.StrFormatoValorD;
                objeto_retorno.StrFormatoPrecio = objeto.StrFormatoPrecio;
                objeto_retorno.StrFormatoCantidad = objeto.StrFormatoCantidad;
                objeto_retorno.StrFormatoPorcentaje = objeto.StrFormatoPorcentaje;
                objeto_retorno.IntDecimalesAdm = objeto.IntDecimalesAdm;
                objeto_retorno.IntDecimalesAdmD = objeto.IntDecimalesAdmD;
                objeto_retorno.IntDecimalesPrecio = objeto.IntDecimalesPrecio;
                objeto_retorno.IntDecimalesCan = objeto.IntDecimalesCan;
                objeto_retorno.IntDecimalesPorcentaje = objeto.IntDecimalesPorcentaje;
                //Campos pestada Admin/Documentos
                objeto_retorno.StrIvaGeneral = objeto.StrIvaGeneral;

                #region Happgi Plus

                if (autenticacion.App_Edicion_Codigo >= 1)
                {
                    objeto_retorno.KardexDef = objeto.KardexDef;
                    objeto_retorno.IntProcesaPEntradas = objeto.IntProcesaPEntradas;
                    objeto_retorno.IntSaldoCero = objeto.IntSaldoCero;
                    objeto_retorno.IntValidaCosteoSalidas = objeto.IntValidaCosteoSalidas;
                    objeto_retorno.IntValuacionInventario = objeto.IntValuacionInventario;
                    objeto_retorno.IntKardexAut = objeto.IntKardexAut;
                    objeto_retorno.IntIncluyeDescuentoEnCosto = objeto.IntIncluyeDescuentoEnCosto;
                    objeto_retorno.IntFormaCosteo = objeto.IntFormaCosteo;
                    objeto_retorno.IntPorUtilidadSobreVenta = objeto.IntPorUtilidadSobreVenta;
                    //objeto_retorno.IntActualizaPrecio1 = objeto.IntActualizaPrecio1;
                    //objeto_retorno.IntActualizaPrecioAuto = objeto.IntActualizaPrecioAuto;
                    //objeto_retorno.IntReordenar = objeto.IntReordenar;
                    objeto_retorno.IntMostrarBanco = objeto.IntMostrarBanco;
                    objeto_retorno.TblFormasDePAgoDef = objeto.TblFormasDePAgoDef;
                }

                if (autenticacion.App_Edicion_Codigo > 1)
                {

                    //Campos pestaña general 
                    objeto_retorno.IntMargenSup = objeto.IntMargenSup;
                    objeto_retorno.IntMargenInf = objeto.IntMargenInf;
                    objeto_retorno.IntMargenIzq = objeto.IntMargenIzq;
                    objeto_retorno.IntMargenDer = objeto.IntMargenDer;
                    objeto_retorno.BitAgrupaSeccion = objeto.BitAgrupaSeccion;
                    objeto_retorno.IntConcatenaNombreTercero = objeto.IntConcatenaNombreTercero;
                    objeto_retorno.IntSeguridadEnCampos = objeto.IntSeguridadEnCampos;
                    objeto_retorno.BitConsultaInactivos = objeto.BitConsultaInactivos;
                    //objeto_retorno.PhFacturaxInmueble = objeto.PhFacturaxInmueble;
                    //objeto_retorno.IntPhTerceroAux = objeto.IntPhTerceroAux;
                    //objeto_retorno.IntPhTiempoAsamblea = objeto.IntPhTiempoAsamblea;
                    //objeto_retorno.IntSepararIntereses = objeto.IntSepararIntereses;
                    //objeto_retorno.IntFacturaxIva = objeto.IntFacturaxIva;
                    //objeto_retorno.IntIncentivoModo = objeto.IntIncentivoModo;
                    //objeto_retorno.IntIncentivoPorDia = objeto.IntIncentivoPorDia;
                    //objeto_retorno.IntIncentivoPorFestivo = objeto.IntIncentivoPorFestivo;
                    //objeto_retorno.IntOperacionIncentivo = objeto.IntOperacionIncentivo;
                    //objeto_retorno.TblIncentivoProducto = objeto.TblIncentivoProducto;
                    //objeto_retorno.IntDecimalesVotos = objeto.IntDecimalesVotos;
                    //objeto_retorno.IntPh = objeto.IntPh;
                    //objeto_retorno.IntDecimalesEnsamble = objeto.IntDecimalesEnsamble;
                    //objeto_retorno.IntInformacionXempresa = objeto.IntInformacionXempresa;
                    objeto_retorno.IntCostoSaldoNegativo = objeto.IntCostoSaldoNegativo;
                    objeto_retorno.IntCostoBodega = objeto.IntCostoBodega;
                    objeto_retorno.IntInvUbicacion = objeto.IntInvUbicacion;
                    objeto_retorno.IntUbicacionLote = objeto.IntUbicacionLote;
                    objeto_retorno.IntUltUbicacionLote = objeto.IntUltUbicacionLote;
                    objeto_retorno.IntUsuarioLote = objeto.IntUsuarioLote;
                    objeto_retorno.IntPesoLote = objeto.IntPesoLote;

                    //Campos pestaña Parametros
                    //Columna Terceros
                    objeto_retorno.StrTerceroDato0 = objeto.StrTerceroDato0;
                    objeto_retorno.StrTerceroDato1 = objeto.StrTerceroDato1;
                    objeto_retorno.StrTerceroDato2 = objeto.StrTerceroDato2;
                    objeto_retorno.StrTerceroDato3 = objeto.StrTerceroDato3;
                    objeto_retorno.StrTerceroDato4 = objeto.StrTerceroDato4;
                    objeto_retorno.StrTerceroDato5 = objeto.StrTerceroDato5;
                    objeto_retorno.StrTerceroDato6 = objeto.StrTerceroDato6;
                    objeto_retorno.StrTerceroDato7 = objeto.StrTerceroDato7;
                    objeto_retorno.StrTerceroDato7 = objeto.StrTerceroDato7;
                    objeto_retorno.StrTerceroDatoN1 = objeto.StrTerceroDatoN1;
                    objeto_retorno.StrTerceroDatoN2 = objeto.StrTerceroDatoN2;
                    objeto_retorno.IntTerceroAnchoDato0 = objeto.IntTerceroAnchoDato0;
                    objeto_retorno.IntTerceroAnchoDato1 = objeto.IntTerceroAnchoDato1;
                    objeto_retorno.IntTerceroAnchoDato2 = objeto.IntTerceroAnchoDato2;
                    objeto_retorno.IntTerceroAnchoDato3 = objeto.IntTerceroAnchoDato3;
                    objeto_retorno.IntTerceroAnchoDato4 = objeto.IntTerceroAnchoDato4;
                    objeto_retorno.IntTerceroAnchoDato5 = objeto.IntTerceroAnchoDato5;
                    objeto_retorno.IntTerceroAnchoDato6 = objeto.IntTerceroAnchoDato6;
                    objeto_retorno.IntTerceroAnchoDato7 = objeto.IntTerceroAnchoDato7;
                    objeto_retorno.IntTerceroAnchoDatoN1 = objeto.IntTerceroAnchoDatoN1;
                    objeto_retorno.IntTerceroAnchoDatoN2 = objeto.IntTerceroAnchoDatoN2;
                    objeto_retorno.StrNombreContactoTecnico1 = objeto.StrNombreContactoTecnico1;
                    objeto_retorno.StrNombreContactoTecnico2 = objeto.StrNombreContactoTecnico2;
                    objeto_retorno.StrNombreContactoTecnico3 = objeto.StrNombreContactoTecnico3;
                    objeto_retorno.StrNombreContactoTecnico4 = objeto.StrNombreContactoTecnico4;
                    objeto_retorno.StrNombreContactoTecnico5 = objeto.StrNombreContactoTecnico5;
                    objeto_retorno.StrTerceroParametro1 = objeto.StrTerceroParametro1;
                    objeto_retorno.StrTerceroParametro2 = objeto.StrTerceroParametro2;
                    objeto_retorno.StrTerceroParametro3 = objeto.StrTerceroParametro3;
                    objeto_retorno.StrTerceroParametro4 = objeto.StrTerceroParametro4;
                    objeto_retorno.StrTerceroParametro5 = objeto.StrTerceroParametro5;
                    objeto_retorno.BitTerceroConsultaDato1 = objeto.BitTerceroConsultaDato1;
                    objeto_retorno.IntMaestrosMemoria = objeto.IntMaestrosMemoria;

                    //Columna Productos
                    objeto_retorno.StrParam1Producto = objeto.StrParam1Producto;
                    objeto_retorno.StrParam2Producto = objeto.StrParam2Producto;
                    objeto_retorno.StrParam3Producto = objeto.StrParam3Producto;
                    objeto_retorno.StrParam4Producto = objeto.StrParam4Producto;
                    objeto_retorno.StrParam5Producto = objeto.StrParam5Producto;
                    objeto_retorno.StrParam6Producto = objeto.StrParam6Producto;
                    objeto_retorno.StrParam7Producto = objeto.StrParam7Producto;
                    objeto_retorno.StrParam8Producto = objeto.StrParam8Producto;
                    objeto_retorno.StrParam9Producto = objeto.StrParam9Producto;
                    objeto_retorno.IntParam1ProductoAncho = objeto.IntParam1ProductoAncho;
                    objeto_retorno.IntParam2ProductoAncho = objeto.IntParam2ProductoAncho;
                    objeto_retorno.IntParam3ProductoAncho = objeto.IntParam3ProductoAncho;
                    objeto_retorno.IntParam4ProductoAncho = objeto.IntParam4ProductoAncho;
                    objeto_retorno.IntParam5ProductoAncho = objeto.IntParam5ProductoAncho;
                    objeto_retorno.IntParam6ProductoAncho = objeto.IntParam6ProductoAncho;
                    objeto_retorno.IntParam7ProductoAncho = objeto.IntParam7ProductoAncho;
                    objeto_retorno.IntParam8ProductoAncho = objeto.IntParam8ProductoAncho;
                    objeto_retorno.IntParam9ProductoAncho = objeto.IntParam9ProductoAncho;
                    objeto_retorno.StrProductoParametro1 = objeto.StrProductoParametro1;
                    objeto_retorno.StrProductoParametro2 = objeto.StrProductoParametro2;
                    objeto_retorno.StrProductoParametro3 = objeto.StrProductoParametro3;
                    objeto_retorno.StrProductoParametro4 = objeto.StrProductoParametro4;
                    objeto_retorno.StrProductoParametro5 = objeto.StrProductoParametro5;
                    objeto_retorno.StrProductoParametro6 = objeto.StrProductoParametro6;
                    objeto_retorno.BitProductoConsultaCodAlt = objeto.BitProductoConsultaCodAlt;
                    objeto_retorno.IntLabel1Doc = objeto.IntLabel1Doc;
                    objeto_retorno.IntLabel2Doc = objeto.IntLabel2Doc;
                    objeto_retorno.IntLabel3Doc = objeto.IntLabel3Doc;
                    objeto_retorno.StrDocParametro1 = objeto.StrDocParametro1;
                    objeto_retorno.IntF4ListasDePrecio = objeto.IntF4ListasDePrecio;
                    objeto_retorno.StrF4Dato1 = objeto.StrF4Dato1;
                    objeto_retorno.StrF4Dato2 = objeto.StrF4Dato2;
                    objeto_retorno.IntF4TodasListas = objeto.IntF4TodasListas;
                    objeto_retorno.StrF8Dato1 = objeto.StrF8Dato1;
                    objeto_retorno.StrF8Dato2 = objeto.StrF8Dato2;
                    objeto_retorno.IntF8SoloBodega = objeto.IntF8SoloBodega;
                    objeto_retorno.IntF6TodasListas = objeto.IntF6TodasListas;
                    objeto_retorno.IntF6ProdutosSinSaldo = objeto.IntF6ProdutosSinSaldo;

                    //Campos pestaña Admin/General
                    objeto_retorno.StrFormatoValor = objeto.StrFormatoValor;
                    objeto_retorno.StrFormatoValorD = objeto.StrFormatoValorD;
                    objeto_retorno.StrFormatoPrecio = objeto.StrFormatoPrecio;
                    objeto_retorno.LogoEnInformes = objeto.LogoEnInformes;
                    objeto_retorno.IntPlantillaDefault = objeto.IntPlantillaDefault;
                    objeto_retorno.IntPermiteDatoCero = objeto.IntPermiteDatoCero;
                    objeto_retorno.IntPermiteDatoCeroTbl = objeto.IntPermiteDatoCeroTbl;
                    objeto_retorno.BitMaximizaConsulta = objeto.BitMaximizaConsulta;
                    objeto_retorno.IntProcesosAdm = objeto.IntProcesosAdm;
                    objeto_retorno.IntImagenes = objeto.IntImagenes;
                    objeto_retorno.bitEliminaAuditoria = objeto.bitEliminaAuditoria;
                    objeto_retorno.IntMesesEliminacionAu = objeto.IntMesesEliminacionAu;
                    objeto_retorno.IntTiempoTareas = objeto.IntTiempoTareas;
                    objeto_retorno.IntDiasCopia = objeto.IntDiasCopia;
                    objeto_retorno.IntGridAltoTit = objeto.IntGridAltoTit;
                    objeto_retorno.IntGridAltoFila = objeto.IntGridAltoFila;
                    objeto_retorno.IntGridAltoAnchar = objeto.IntGridAltoAnchar;
                    objeto_retorno.StrFormatoCantidad = objeto.StrFormatoCantidad;
                    objeto_retorno.StrFormatoPorcentaje = objeto.StrFormatoPorcentaje;
                    objeto_retorno.IntDecimalesAdm = objeto.IntDecimalesAdm;
                    objeto_retorno.IntDecimalesAdmD = objeto.IntDecimalesAdmD;
                    objeto_retorno.IntDecimalesPrecio = objeto.IntDecimalesPrecio;
                    objeto_retorno.IntDecimalesCan = objeto.IntDecimalesCan;
                    objeto_retorno.IntDecimalesPorcentaje = objeto.IntDecimalesPorcentaje;

                    objeto_retorno.KardexDef = objeto.KardexDef;
                    objeto_retorno.IntProcesaPEntradas = objeto.IntProcesaPEntradas;
                    objeto_retorno.IntSaldoCero = objeto.IntSaldoCero;
                    objeto_retorno.IntValidaCosteoSalidas = objeto.IntValidaCosteoSalidas;
                    objeto_retorno.IntValuacionInventario = objeto.IntValuacionInventario;
                    objeto_retorno.IntKardexAut = objeto.IntKardexAut;
                    objeto_retorno.IntIncluyeDescuentoEnCosto = objeto.IntIncluyeDescuentoEnCosto;
                    objeto_retorno.IntFormaCosteo = objeto.IntFormaCosteo;
                    objeto_retorno.IntPorUtilidadSobreVenta = objeto.IntPorUtilidadSobreVenta;
                    objeto_retorno.IntActualizaPrecio1 = objeto.IntActualizaPrecio1;
                    objeto_retorno.IntActualizaPrecioAuto = objeto.IntActualizaPrecioAuto;
                    objeto_retorno.IntReordenar = objeto.IntReordenar;

                    objeto_retorno.IntInventarioLote = objeto.IntInventarioLote;
                    objeto_retorno.IntInvTalla = objeto.IntInvTalla;
                    objeto_retorno.IntInvColor = objeto.IntInvColor;
                    objeto_retorno.StrNombreLote = objeto.StrNombreLote;
                    objeto_retorno.StrInvDesTalla = objeto.StrInvDesTalla;
                    objeto_retorno.StrInvDesColor = objeto.StrInvDesColor;
                    objeto_retorno.IntFechaLote = objeto.IntFechaLote;
                    objeto_retorno.IntCostoLote = objeto.IntCostoLote;
                    objeto_retorno.IntFactorLote = objeto.IntFactorLote;

                    objeto_retorno.StrIvaGeneral = objeto.StrIvaGeneral;
                    objeto_retorno.IntDescLista = objeto.IntDescLista;
                    objeto_retorno.IntFactorLote = objeto.IntFactorLote;
                    objeto_retorno.StrDescSerie = objeto.StrDescSerie;
                    objeto_retorno.StrDescSerie1 = objeto.StrDescSerie1;
                    objeto_retorno.StrDescSerie2 = objeto.StrDescSerie2;
                    objeto_retorno.StrDescSerie3 = objeto.StrDescSerie3;
                    objeto_retorno.IntCasoValidaContrato = objeto.IntCasoValidaContrato;
                    objeto_retorno.IntFormatoTerceroPuntos = objeto.IntFormatoTerceroPuntos;

                    //Campos pestaña Admin/Cartera
                    objeto_retorno.IntCalculaCartera = objeto.IntCalculaCartera;
                    objeto_retorno.IntFormaCarteraCXP = objeto.IntFormaCarteraCXP;
                    objeto_retorno.IntControlDiasCartera = objeto.IntControlDiasCartera;
                    objeto_retorno.IntDiasBloqueoCartera = objeto.IntDiasBloqueoCartera;

                    //Campos pestaña Admin/CRM
                    objeto_retorno.StrCrmParametro1 = objeto.StrCrmParametro1;
                    objeto_retorno.StrCrmParametro2 = objeto.StrCrmParametro2;
                    objeto_retorno.IntMostrarTransDoc = objeto.IntMostrarTransDoc;
                    objeto_retorno.IntMostrarFecVen = objeto.IntMostrarFecVen;
                    objeto_retorno.IntModFechas = objeto.IntModFechas;
                    objeto_retorno.IntFecha1 = objeto.IntFecha1;
                    objeto_retorno.IntFecha2 = objeto.IntFecha2;
                    objeto_retorno.IntFecha3 = objeto.IntFecha3;
                    objeto_retorno.IntFecha4 = objeto.IntFecha4;
                    objeto_retorno.StrDesFecha1 = objeto.StrDesFecha1;
                    objeto_retorno.StrDesFecha2 = objeto.StrDesFecha2;
                    objeto_retorno.StrDesFecha3 = objeto.StrDesFecha3;
                    objeto_retorno.StrDesFecha4 = objeto.StrDesFecha4;
                    objeto_retorno.StrCrmParametro3 = objeto.StrCrmParametro3;
                    objeto_retorno.StrCrmParametro4 = objeto.StrCrmParametro4;
                    objeto_retorno.IntColorEstado = objeto.IntColorEstado;

                    //Campos pestaña Contable
                    objeto_retorno.IntInterfazLinea = objeto.IntInterfazLinea;
                    objeto_retorno.IntConCuadra = objeto.IntConCuadra;
                    objeto_retorno.IntDescuadreInterfaz = objeto.IntDescuadreInterfaz;
                    objeto_retorno.IntDecimalesCon = objeto.IntDecimalesCon;
                    objeto_retorno.StrFormatoValorContable = objeto.StrFormatoValorContable;
                    objeto_retorno.IntFormatoDocumentoCon = objeto.IntFormatoDocumentoCon;

                    //Campos Pestaña Nómina/General
                    objeto_retorno.IntInTerValo = objeto.IntInTerValo;
                    objeto_retorno.IntPeriodosNom = objeto.IntPeriodosNom;
                    objeto_retorno.StrFormatoCantidadN = objeto.StrFormatoCantidadN;
                    objeto_retorno.StrFormatoValorN = objeto.StrFormatoValorN;
                    objeto_retorno.IntDecimalesNom = objeto.IntDecimalesNom;
                    objeto_retorno.IntFormatoDocumentoNom = objeto.IntFormatoDocumentoNom;

                    //Campos Pestaña Nómina/Conceptos
                    objeto_retorno.StrConceptoBasico = objeto.StrConceptoBasico;
                    objeto_retorno.StrConceptoBasicoTurno = objeto.StrConceptoBasicoTurno;
                    objeto_retorno.StrCHorasOd = objeto.StrCHorasOd;
                    objeto_retorno.StrCHorasON = objeto.StrCHorasON;
                    objeto_retorno.StrCHorasFD = objeto.StrCHorasFD;
                    objeto_retorno.StrCHorasFN = objeto.StrCHorasFN;
                    objeto_retorno.StrCHorasED = objeto.StrCHorasED;
                    objeto_retorno.StrCHorasEN = objeto.StrCHorasEN;
                    objeto_retorno.StrCHorasEFD = objeto.StrCHorasEFD;
                    objeto_retorno.StrCHorasEFN = objeto.StrCHorasEFN;
                    objeto_retorno.StrConceptoCesantias = objeto.StrConceptoCesantias;
                    objeto_retorno.StrConceptoIntCesantias = objeto.StrConceptoIntCesantias;
                    objeto_retorno.StrConceptoPrima = objeto.StrConceptoPrima;
                    objeto_retorno.StrConceptoVacaciones = objeto.StrConceptoVacaciones;
                    objeto_retorno.StrConceptoVacacionesCom = objeto.StrConceptoVacacionesCom;
                    objeto_retorno.StrConceptoApoyoSostenimiento = objeto.StrConceptoApoyoSostenimiento;

                    //Campos Pestaña Pos
                    objeto_retorno.IntMostrarBanco = objeto.IntMostrarBanco;
                    objeto_retorno.IntModificaFPago = objeto.IntModificaFPago;
                    objeto_retorno.IntCreaMaestroPV = objeto.IntCreaMaestroPV;
                    objeto_retorno.IntTempxUsuario = objeto.IntTempxUsuario;
                    objeto_retorno.BitAutoGuardarPos = objeto.BitAutoGuardarPos;
                    objeto_retorno.StrPOSParametro1 = objeto.StrPOSParametro1;
                    objeto_retorno.StrPOSParametro2 = objeto.StrPOSParametro2;
                    objeto_retorno.IntFormatoRetiroPos = objeto.IntFormatoRetiroPos;

                    objeto_retorno.IntPBalanza = objeto.IntPBalanza;
                    objeto_retorno.IntPBalanzaBS = objeto.IntPBalanzaBS;
                    objeto_retorno.IntPBalanzaBDatos = objeto.IntPBalanzaBDatos;
                    objeto_retorno.IntPBalanzaParidad = objeto.IntPBalanzaParidad;
                    objeto_retorno.IntPBalanzaBParada = objeto.IntPBalanzaBParada;


                    //Campos pestaña Defecto
                    objeto_retorno.TblTiposTerceroDef = objeto.TblTiposTerceroDef;
                    objeto_retorno.TblTiposDef = objeto.TblTiposDef;
                    objeto_retorno.TblVendedoresDef = objeto.TblVendedoresDef;
                    objeto_retorno.TblCiudadesDef = objeto.TblCiudadesDef;
                    objeto_retorno.TblSectoresDef = objeto.TblSectoresDef;
                    objeto_retorno.TblBarriosDef = objeto.TblBarriosDef;
                    objeto_retorno.TblEntidadesDef = objeto.TblEntidadesDef;
                    objeto_retorno.TblSucursalesDef = objeto.TblSucursalesDef;
                    objeto_retorno.StrTerTipoIdDef = objeto.StrTerTipoIdDef;
                    objeto_retorno.StrTerTelefonoDef = objeto.StrTerTelefonoDef;
                    objeto_retorno.TblCCostoDef = objeto.TblCCostoDef;
                    objeto_retorno.TblSubCCostoDef = objeto.TblSubCCostoDef;
                    objeto_retorno.TblLineasDef = objeto.TblLineasDef;
                    objeto_retorno.TblGruposDef = objeto.TblGruposDef;
                    objeto_retorno.TblUnidadesDef = objeto.TblUnidadesDef;
                    objeto_retorno.TblIvasDef = objeto.TblIvasDef;
                    objeto_retorno.TblActividadDef = objeto.TblActividadDef;
                    objeto_retorno.TblCausasDef = objeto.TblCausasDef;
                    objeto_retorno.TblDiagnosticosDef = objeto.TblDiagnosticosDef;
                    objeto_retorno.TblNivelEventoDef = objeto.TblNivelEventoDef;
                    objeto_retorno.TblTiposEventoDef = objeto.TblTiposEventoDef;
                    objeto_retorno.TblEstadosDef = objeto.TblEstadosDef;
                    objeto_retorno.TblReferenciasDef = objeto.TblReferenciasDef;
                    objeto_retorno.TblEstadosCierre = objeto.TblEstadosCierre;
                    objeto_retorno.TblFormasDePAgoDef = objeto.TblFormasDePAgoDef;
                    objeto_retorno.StrTerDireccionDef = objeto.StrTerDireccionDef;
                    objeto_retorno.StrTerCodPostalDef = objeto.StrTerCodPostalDef;
                    objeto_retorno.StrTerMailDef = objeto.StrTerMailDef;
                    objeto_retorno.IntTerDireccionDef = objeto.IntTerDireccionDef;
                    objeto_retorno.IntTerTelefonoDef = objeto.IntTerTelefonoDef;
                    objeto_retorno.IntTerCodPostalDef = objeto.IntTerCodPostalDef;
                    objeto_retorno.IntTerMailDef = objeto.IntTerMailDef;
                    objeto_retorno.TblTercerosDef = objeto.TblTercerosDef;
                    objeto_retorno.IntRegimenDef = objeto.IntRegimenDef;
                    objeto_retorno.IntTipoPersonaDef = objeto.IntTipoPersonaDef;
                }
                else
                {
                    if (this.autenticacion.App_Codigo == 23)
                    {
                        ////Campos pestaña Admin/General
                        //objeto_retorno.StrFormatoValor = objeto.StrFormatoValor;
                        //objeto_retorno.StrFormatoValorD = objeto.StrFormatoValorD;
                        //objeto_retorno.StrFormatoPrecio = objeto.StrFormatoPrecio;
                        //objeto_retorno.StrFormatoCantidad = objeto.StrFormatoCantidad;
                        //objeto_retorno.StrFormatoPorcentaje = objeto.StrFormatoPorcentaje;
                        //objeto_retorno.IntDecimalesAdm = objeto.IntDecimalesAdm;
                        //objeto_retorno.IntDecimalesAdmD = objeto.IntDecimalesAdmD;
                        //objeto_retorno.IntDecimalesPrecio = objeto.IntDecimalesPrecio;
                        //objeto_retorno.IntDecimalesCan = objeto.IntDecimalesCan;
                        //objeto_retorno.IntDecimalesPorcentaje = objeto.IntDecimalesPorcentaje;
                        ////Campos pestada Admin/Documentos
                        //objeto_retorno.StrIvaGeneral = objeto.StrIvaGeneral;

                        ////Campos pestaña Defecto
                        objeto_retorno.TblTiposTerceroDef = objeto.TblTiposTerceroDef;
                        objeto_retorno.TblTiposDef = objeto.TblTiposDef;
                        objeto_retorno.TblVendedoresDef = objeto.TblVendedoresDef;
                        objeto_retorno.TblCiudadesDef = objeto.TblCiudadesDef;
                        objeto_retorno.TblSectoresDef = objeto.TblSectoresDef;
                        objeto_retorno.TblBarriosDef = objeto.TblBarriosDef;
                        objeto_retorno.TblEntidadesDef = objeto.TblEntidadesDef;
                        objeto_retorno.TblSucursalesDef = objeto.TblSucursalesDef;
                        objeto_retorno.StrTerTipoIdDef = objeto.StrTerTipoIdDef;
                        objeto_retorno.StrTerTelefonoDef = objeto.StrTerTelefonoDef;
                        objeto_retorno.TblCCostoDef = objeto.TblCCostoDef;
                        objeto_retorno.TblSubCCostoDef = objeto.TblSubCCostoDef;
                        objeto_retorno.TblLineasDef = objeto.TblLineasDef;
                        objeto_retorno.TblGruposDef = objeto.TblGruposDef;
                        objeto_retorno.TblUnidadesDef = objeto.TblUnidadesDef;
                        objeto_retorno.TblIvasDef = objeto.TblIvasDef;
                        objeto_retorno.StrTerDireccionDef = objeto.StrTerDireccionDef;
                        objeto_retorno.StrTerCodPostalDef = objeto.StrTerCodPostalDef;
                        objeto_retorno.StrTerMailDef = objeto.StrTerMailDef;
                        objeto_retorno.IntTerDireccionDef = objeto.IntTerDireccionDef;
                        objeto_retorno.IntTerTelefonoDef = objeto.IntTerTelefonoDef;
                        objeto_retorno.IntTerCodPostalDef = objeto.IntTerCodPostalDef;
                        objeto_retorno.IntTerMailDef = objeto.IntTerMailDef;
                        objeto_retorno.TblTercerosDef = objeto.TblTercerosDef;
                        objeto_retorno.IntRegimenDef = objeto.IntRegimenDef;
                        objeto_retorno.IntTipoPersonaDef = objeto.IntTipoPersonaDef;

                        //#region Happgi Plus

                        //if (autenticacion.App_Edicion_Codigo >= 1)
                        //{
                        //    objeto_retorno.KardexDef = objeto.KardexDef;
                        //    objeto_retorno.IntProcesaPEntradas = objeto.IntProcesaPEntradas;
                        //    objeto_retorno.IntSaldoCero = objeto.IntSaldoCero;
                        //    objeto_retorno.IntValidaCosteoSalidas = objeto.IntValidaCosteoSalidas;
                        //    objeto_retorno.IntValuacionInventario = objeto.IntValuacionInventario;
                        //    objeto_retorno.IntKardexAut = objeto.IntKardexAut;
                        //    objeto_retorno.IntIncluyeDescuentoEnCosto = objeto.IntIncluyeDescuentoEnCosto;
                        //    objeto_retorno.IntFormaCosteo = objeto.IntFormaCosteo;
                        //    objeto_retorno.IntPorUtilidadSobreVenta = objeto.IntPorUtilidadSobreVenta;
                        //    //objeto_retorno.IntActualizaPrecio1 = objeto.IntActualizaPrecio1;
                        //    //objeto_retorno.IntActualizaPrecioAuto = objeto.IntActualizaPrecioAuto;
                        //    //objeto_retorno.IntReordenar = objeto.IntReordenar;
                        //    objeto_retorno.IntMostrarBanco = objeto.IntMostrarBanco;
                        //    objeto_retorno.TblFormasDePAgoDef = objeto.TblFormasDePAgoDef;
                        //}
                        #endregion

                    }
                    else if (this.autenticacion.App_Codigo == 24)
                    {
                        //Campos pestaña Contable
                        objeto_retorno.IntInterfazLinea = objeto.IntInterfazLinea;
                        objeto_retorno.IntConCuadra = objeto.IntConCuadra;
                        objeto_retorno.IntDescuadreInterfaz = objeto.IntDescuadreInterfaz;
                        objeto_retorno.IntDecimalesCon = objeto.IntDecimalesCon;
                        objeto_retorno.StrFormatoValorContable = objeto.StrFormatoValorContable;
                        objeto_retorno.IntFormatoDocumentoCon = objeto.IntFormatoDocumentoCon;

                        ////Campos pestaña Defecto
                        objeto_retorno.TblTiposTerceroDef = objeto.TblTiposTerceroDef;
                        objeto_retorno.TblTiposDef = objeto.TblTiposDef;
                        objeto_retorno.TblVendedoresDef = objeto.TblVendedoresDef;
                        objeto_retorno.TblCiudadesDef = objeto.TblCiudadesDef;
                        objeto_retorno.TblSectoresDef = objeto.TblSectoresDef;
                        objeto_retorno.TblBarriosDef = objeto.TblBarriosDef;
                        objeto_retorno.TblEntidadesDef = objeto.TblEntidadesDef;
                        objeto_retorno.TblSucursalesDef = objeto.TblSucursalesDef;
                        objeto_retorno.StrTerTipoIdDef = objeto.StrTerTipoIdDef;
                        objeto_retorno.StrTerTelefonoDef = objeto.StrTerTelefonoDef;
                        objeto_retorno.TblCCostoDef = objeto.TblCCostoDef;
                        objeto_retorno.TblSubCCostoDef = objeto.TblSubCCostoDef;
                        objeto_retorno.TblLineasDef = objeto.TblLineasDef;
                        objeto_retorno.TblGruposDef = objeto.TblGruposDef;
                        objeto_retorno.TblUnidadesDef = objeto.TblUnidadesDef;
                        objeto_retorno.TblIvasDef = objeto.TblIvasDef;
                        objeto_retorno.StrTerDireccionDef = objeto.StrTerDireccionDef;
                        objeto_retorno.StrTerCodPostalDef = objeto.StrTerCodPostalDef;
                        objeto_retorno.StrTerMailDef = objeto.StrTerMailDef;
                        objeto_retorno.IntTerDireccionDef = objeto.IntTerDireccionDef;
                        objeto_retorno.IntTerTelefonoDef = objeto.IntTerTelefonoDef;
                        objeto_retorno.IntTerCodPostalDef = objeto.IntTerCodPostalDef;
                        objeto_retorno.IntTerMailDef = objeto.IntTerMailDef;
                        objeto_retorno.TblTercerosDef = objeto.TblTercerosDef;
                        objeto_retorno.IntRegimenDef = objeto.IntRegimenDef;
                        objeto_retorno.IntTipoPersonaDef = objeto.IntTipoPersonaDef;

                        if (autenticacion.App_Edicion_Codigo >= 1)
                        {
                            objeto_retorno.TblFormasDePAgoDef = objeto.TblFormasDePAgoDef;
                        }
                    }
                    else if (this.autenticacion.App_Codigo == 25)
                    {
                        //Campos Pestaña Nómina/General
                        objeto_retorno.IntInTerValo = objeto.IntInTerValo;
                        objeto_retorno.IntPeriodosNom = objeto.IntPeriodosNom;
                        objeto_retorno.StrFormatoCantidadN = objeto.StrFormatoCantidadN;
                        objeto_retorno.StrFormatoValorN = objeto.StrFormatoValorN;
                        objeto_retorno.IntDecimalesNom = objeto.IntDecimalesNom;
                        objeto_retorno.IntFormatoDocumentoNom = objeto.IntFormatoDocumentoNom;

                        //Campos Pestaña Nómina/Conceptos
                        objeto_retorno.StrConceptoBasico = objeto.StrConceptoBasico;
                        objeto_retorno.StrConceptoBasicoTurno = objeto.StrConceptoBasicoTurno;
                        objeto_retorno.StrCHorasOd = objeto.StrCHorasOd;
                        objeto_retorno.StrCHorasON = objeto.StrCHorasON;
                        objeto_retorno.StrCHorasFD = objeto.StrCHorasFD;
                        objeto_retorno.StrCHorasFN = objeto.StrCHorasFN;
                        objeto_retorno.StrCHorasED = objeto.StrCHorasED;
                        objeto_retorno.StrCHorasEN = objeto.StrCHorasEN;
                        objeto_retorno.StrCHorasEFD = objeto.StrCHorasEFD;
                        objeto_retorno.StrCHorasEFN = objeto.StrCHorasEFN;
                        objeto_retorno.StrConceptoCesantias = objeto.StrConceptoCesantias;
                        objeto_retorno.StrConceptoIntCesantias = objeto.StrConceptoIntCesantias;
                        objeto_retorno.StrConceptoPrima = objeto.StrConceptoPrima;
                        objeto_retorno.StrConceptoVacaciones = objeto.StrConceptoVacaciones;
                        objeto_retorno.StrConceptoVacacionesCom = objeto.StrConceptoVacacionesCom;
                        objeto_retorno.StrConceptoApoyoSostenimiento = objeto.StrConceptoApoyoSostenimiento;
                    }
                    else if (this.autenticacion.App_Codigo == 26)
                    {
                        //Campos pestaña Parametros
                        //Columna Terceros
                        //objeto_retorno.StrTerceroDato0 = objeto.StrTerceroDato0;
                        //objeto_retorno.StrTerceroDato1 = objeto.StrTerceroDato1;
                        //objeto_retorno.StrTerceroDato2 = objeto.StrTerceroDato2;
                        //objeto_retorno.StrTerceroDato3 = objeto.StrTerceroDato3;
                        //objeto_retorno.StrTerceroDato4 = objeto.StrTerceroDato4;
                        //objeto_retorno.StrTerceroDato5 = objeto.StrTerceroDato5;
                        //objeto_retorno.StrTerceroDato6 = objeto.StrTerceroDato6;
                        //objeto_retorno.StrTerceroDato7 = objeto.StrTerceroDato7;
                        //objeto_retorno.StrTerceroDato7 = objeto.StrTerceroDato7;
                        //objeto_retorno.StrTerceroDatoN1 = objeto.StrTerceroDatoN1;
                        //objeto_retorno.StrTerceroDatoN2 = objeto.StrTerceroDatoN2;
                        //objeto_retorno.IntTerceroAnchoDato0 = objeto.IntTerceroAnchoDato0;
                        //objeto_retorno.IntTerceroAnchoDato1 = objeto.IntTerceroAnchoDato1;
                        //objeto_retorno.IntTerceroAnchoDato2 = objeto.IntTerceroAnchoDato2;
                        //objeto_retorno.IntTerceroAnchoDato3 = objeto.IntTerceroAnchoDato3;
                        //objeto_retorno.IntTerceroAnchoDato4 = objeto.IntTerceroAnchoDato4;
                        //objeto_retorno.IntTerceroAnchoDato5 = objeto.IntTerceroAnchoDato5;
                        //objeto_retorno.IntTerceroAnchoDato6 = objeto.IntTerceroAnchoDato6;
                        //objeto_retorno.IntTerceroAnchoDato7 = objeto.IntTerceroAnchoDato7;
                        //objeto_retorno.IntTerceroAnchoDatoN1 = objeto.IntTerceroAnchoDatoN1;
                        //objeto_retorno.IntTerceroAnchoDatoN2 = objeto.IntTerceroAnchoDatoN2;
                        //objeto_retorno.StrNombreContactoTecnico1 = objeto.StrNombreContactoTecnico1;
                        //objeto_retorno.StrNombreContactoTecnico2 = objeto.StrNombreContactoTecnico2;
                        //objeto_retorno.StrNombreContactoTecnico3 = objeto.StrNombreContactoTecnico3;
                        //objeto_retorno.StrNombreContactoTecnico4 = objeto.StrNombreContactoTecnico4;
                        //objeto_retorno.StrNombreContactoTecnico5 = objeto.StrNombreContactoTecnico5;
                        //objeto_retorno.StrTerceroParametro1 = objeto.StrTerceroParametro1;
                        //objeto_retorno.StrTerceroParametro2 = objeto.StrTerceroParametro2;
                        //objeto_retorno.StrTerceroParametro3 = objeto.StrTerceroParametro3;
                        //objeto_retorno.StrTerceroParametro4 = objeto.StrTerceroParametro4;
                        //objeto_retorno.StrTerceroParametro5 = objeto.StrTerceroParametro5;
                        //objeto_retorno.BitTerceroConsultaDato1 = objeto.BitTerceroConsultaDato1;
                        //objeto_retorno.IntMaestrosMemoria = objeto.IntMaestrosMemoria;

                        //Columna Productos
                        //objeto_retorno.StrParam1Producto = objeto.StrParam1Producto;
                        //objeto_retorno.StrParam2Producto = objeto.StrParam2Producto;
                        //objeto_retorno.StrParam3Producto = objeto.StrParam3Producto;
                        //objeto_retorno.StrParam4Producto = objeto.StrParam4Producto;
                        //objeto_retorno.StrParam5Producto = objeto.StrParam5Producto;
                        //objeto_retorno.StrParam6Producto = objeto.StrParam6Producto;
                        //objeto_retorno.StrParam7Producto = objeto.StrParam7Producto;
                        //objeto_retorno.StrParam8Producto = objeto.StrParam8Producto;
                        //objeto_retorno.StrParam9Producto = objeto.StrParam9Producto;
                        //objeto_retorno.IntParam1ProductoAncho = objeto.IntParam1ProductoAncho;
                        //objeto_retorno.IntParam2ProductoAncho = objeto.IntParam2ProductoAncho;
                        //objeto_retorno.IntParam3ProductoAncho = objeto.IntParam3ProductoAncho;
                        //objeto_retorno.IntParam4ProductoAncho = objeto.IntParam4ProductoAncho;
                        //objeto_retorno.IntParam5ProductoAncho = objeto.IntParam5ProductoAncho;
                        //objeto_retorno.IntParam6ProductoAncho = objeto.IntParam6ProductoAncho;
                        //objeto_retorno.IntParam7ProductoAncho = objeto.IntParam7ProductoAncho;
                        //objeto_retorno.IntParam8ProductoAncho = objeto.IntParam8ProductoAncho;
                        //objeto_retorno.IntParam9ProductoAncho = objeto.IntParam9ProductoAncho;
                        //objeto_retorno.StrProductoParametro1 = objeto.StrProductoParametro1;
                        //objeto_retorno.StrProductoParametro2 = objeto.StrProductoParametro2;
                        //objeto_retorno.StrProductoParametro3 = objeto.StrProductoParametro3;
                        //objeto_retorno.StrProductoParametro4 = objeto.StrProductoParametro4;
                        //objeto_retorno.StrProductoParametro5 = objeto.StrProductoParametro5;
                        //objeto_retorno.StrProductoParametro6 = objeto.StrProductoParametro6;
                        //objeto_retorno.BitProductoConsultaCodAlt = objeto.BitProductoConsultaCodAlt;
                        //objeto_retorno.IntLabel1Doc = objeto.IntLabel1Doc;
                        //objeto_retorno.IntLabel2Doc = objeto.IntLabel2Doc;
                        //objeto_retorno.IntLabel3Doc = objeto.IntLabel3Doc;
                        objeto_retorno.StrDocParametro1 = objeto.StrDocParametro1;
                        //objeto_retorno.IntF4ListasDePrecio = objeto.IntF4ListasDePrecio;
                        //objeto_retorno.StrF4Dato1 = objeto.StrF4Dato1;
                        //objeto_retorno.StrF4Dato2 = objeto.StrF4Dato2;
                        //objeto_retorno.IntF4TodasListas = objeto.IntF4TodasListas;
                        //objeto_retorno.StrF8Dato1 = objeto.StrF8Dato1;
                        //objeto_retorno.StrF8Dato2 = objeto.StrF8Dato2;
                        //objeto_retorno.IntF8SoloBodega = objeto.IntF8SoloBodega;
                        //objeto_retorno.IntF6TodasListas = objeto.IntF6TodasListas;
                        //objeto_retorno.IntF6ProdutosSinSaldo = objeto.IntF6ProdutosSinSaldo;

                        //Campos Pestaña Pos
                        objeto_retorno.IntMostrarBanco = objeto.IntMostrarBanco;
                        objeto_retorno.IntModificaFPago = objeto.IntModificaFPago;
                        objeto_retorno.IntCreaMaestroPV = objeto.IntCreaMaestroPV;
                        objeto_retorno.IntTempxUsuario = objeto.IntTempxUsuario;
                        //objeto_retorno.BitAutoGuardarPos = objeto.BitAutoGuardarPos;
                        //objeto_retorno.StrPOSParametro1 = objeto.StrPOSParametro1;
                        //objeto_retorno.StrPOSParametro2 = objeto.StrPOSParametro2;
                        objeto_retorno.IntFormatoRetiroPos = objeto.IntFormatoRetiroPos;

                        ////Campos pestaña Defecto
                        objeto_retorno.TblTiposTerceroDef = objeto.TblTiposTerceroDef;
                        objeto_retorno.TblTiposDef = objeto.TblTiposDef;
                        objeto_retorno.TblVendedoresDef = objeto.TblVendedoresDef;
                        objeto_retorno.TblCiudadesDef = objeto.TblCiudadesDef;
                        objeto_retorno.TblSectoresDef = objeto.TblSectoresDef;
                        objeto_retorno.TblBarriosDef = objeto.TblBarriosDef;
                        objeto_retorno.TblEntidadesDef = objeto.TblEntidadesDef;
                        objeto_retorno.TblSucursalesDef = objeto.TblSucursalesDef;
                        objeto_retorno.StrTerTipoIdDef = objeto.StrTerTipoIdDef;
                        objeto_retorno.StrTerTelefonoDef = objeto.StrTerTelefonoDef;
                        objeto_retorno.TblCCostoDef = objeto.TblCCostoDef;
                        objeto_retorno.TblSubCCostoDef = objeto.TblSubCCostoDef;
                        objeto_retorno.TblLineasDef = objeto.TblLineasDef;
                        objeto_retorno.TblGruposDef = objeto.TblGruposDef;
                        objeto_retorno.TblUnidadesDef = objeto.TblUnidadesDef;
                        objeto_retorno.TblIvasDef = objeto.TblIvasDef;
                        objeto_retorno.StrTerDireccionDef = objeto.StrTerDireccionDef;
                        objeto_retorno.StrTerCodPostalDef = objeto.StrTerCodPostalDef;
                        objeto_retorno.StrTerMailDef = objeto.StrTerMailDef;
                        objeto_retorno.IntTerDireccionDef = objeto.IntTerDireccionDef;
                        objeto_retorno.IntTerTelefonoDef = objeto.IntTerTelefonoDef;
                        objeto_retorno.IntTerCodPostalDef = objeto.IntTerCodPostalDef;
                        objeto_retorno.IntTerMailDef = objeto.IntTerMailDef;
                        objeto_retorno.TblFormasDePAgoDef = objeto.TblFormasDePAgoDef;
                        objeto_retorno.TblTercerosDef = objeto.TblTercerosDef;
                        objeto_retorno.IntRegimenDef = objeto.IntRegimenDef;
                        objeto_retorno.IntTipoPersonaDef = objeto.IntTipoPersonaDef;
                    }
                }

                objeto_retorno = this.Edit(objeto_retorno);
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdEmpresa);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }

        #endregion

        #region Servicios web

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene objeto de base de datos convertido a objeto de servicios y se le agrega 
        /// los controladores que el objeto no puede tener que si tiene en serviciosweb.
        /// </summary>
        /// <param name="codigo_empresa"></param>
        /// <returns>Objeto completo de Empresa</returns>
        public List<TblEmpresas> ConsultarLista(string codigo_empresa)
        {
            try
            {
                short new_enterprise = 0;
                short.TryParse(codigo_empresa, out new_enterprise);

                List<TblEmpresas> datos_empresas = (from item in context.TblEmpresas
                                                    where (item.IntIdEmpresa == new_enterprise || codigo_empresa.Equals("*"))
                                                    select item).ToList();

                return datos_empresas;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las Empresas por Código
        /// </summary>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <returns>Obtiene las Empresas por Código</returns>
        public List<TblEmpresas> ConsultarListaNueva(string codigo_empresa)
        {
            try
            {
                short new_enterprise = 0;
                short.TryParse(codigo_empresa, out new_enterprise);


                var datos = (from item in context.TblEmpresas
                             where (item.IntIdEmpresa == new_enterprise || codigo_empresa.Equals("*"))
                             select item).ToList();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los parametros de la Empresas, es para la validación del PSE en Crl_PagosE.
        /// </summary>
        /// <returns>Parametros de la Empresa</returns>
        public TblEmpresas ConsultarEmpresa()
        {
            try
            {
                var datos_empresas = (from item in context.TblEmpresas
                                      select item).FirstOrDefault();

                return datos_empresas;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de los datos de la empresa utilizados por el móvil
        /// </summary>
        /// <returns>Obtiene la lista de los datos de la empresa utilizados por el móvil</returns>
        public List<ParametrosMovil> ObtenerLista()
        {
            ParametrosMovil parametros_movil = new ParametrosMovil();
            try
            {
                List<TblEmpresas> empresa = (from usuario in context.TblEmpresas
                                             where (usuario.IntIdEmpresa.Equals(autenticacion.App_Parametros.UsuarioCodigoEmpresa))
                                             select usuario).ToList();

                return (from retorno in empresa select parametros_movil.Convertir(retorno)).ToList();


            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
                return null;
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los parametros del Smart
        /// </summary>
        /// <returns></returns>
        public TblEmpresas ConsultarParametros()
        {
            try
            {
                var _parametros = from usuario in context.TblEmpresas
                                  where (usuario.IntIdEmpresa.Equals(autenticacion.App_Parametros.UsuarioCodigoEmpresa))
                                  select usuario;

                return _parametros.FirstOrDefault();
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Obtiene los parámetros generales de la pestaña General de la empresa
        /// </summary>
        /// <returns>parametros_general</returns>
        public General ObtenerParametrosGeneral()
        {
            try
            {
                General parametros_general = null;

                TblEmpresas empresa = ConsultarEmpresa();

                if (empresa != null)
                {
                    parametros_general = new General();
                    parametros_general.IntPermiteDatoCero = empresa.IntPermiteDatoCero;
                    parametros_general.IntModoGral = empresa.IntModoGral;
                }

                return parametros_general;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de las imagen por empresa
        /// </summary>
        /// <param name="tabla">tabla</param>
        /// <param name="empresa">empresa</param>
        /// <returns>Lista de las imagen por empresa</returns>
        public List<ProductoImagen> ObtenerPorEmpresa(string tabla, short empresa)
        {
            try
            {
                ProductoImagen producto_imagen = new ProductoImagen();

                var imagenes = from imagen in context.TblImagenes
                               where (imagen.StrTabla.Equals(tabla))
                               && (imagen.IntEmpresa == empresa)
                               select imagen;

                return (from img in imagenes select (producto_imagen.Convertir(img))).ToList();
            }
            catch (Exception)
            {

                throw;
            }
        }

        ///estacomentado porque falta algo que tiene que ver con la clave que no esta llegando en la autenticación 
        public ParametrosSmart ObtenerParametros(string rutaWS, string nit)
        {
            try
            {
                List<string> _img_retorno = new List<string>();
                Cl_Colores cl_Colores = new Cl_Colores();

                ParametrosSmart parametros = (from _parametros in context.TblEmpresas
                                              where (_parametros.IntIdEmpresa.Equals(autenticacion.App_Parametros.UsuarioCodigoEmpresa))
                                              select new ParametrosSmart
                                              {
                                                  CodigoEmpresa = _parametros.IntIdEmpresa,
                                                  Color = cl_Colores.ConvertirColor(_parametros.IntColorSmart),
                                                  Logo = _parametros.LogoSmart,
                                                  Plantilla = _parametros.StrPlantilla,
                                                  TextoBoton = (_parametros.StrBoton != null) ? _parametros.StrBoton : "INGRESAR",
                                                  TituloFormulario = (_parametros.StrTitulo1 != null) ? _parametros.StrTitulo1 : "AUTENTICACIÓN",
                                                  VisibilidadCompania = _parametros.IntVisibleCodCom,
                                                  VisibilidadDocTercero = _parametros.IntVisibleDocTer,
                                                  VisibilidadEmpresa = _parametros.IntVisibleCodEmp,
                                                  VisibilidadImagenes = _parametros.IntCargaVisible,
                                                  RutaTerminos = _parametros.StrRutaTerminos,
                                                  TiempoDesplazamiento = (_parametros.IntTiempo != null) ? (_parametros.IntTiempo * 1000) : 10000,
                                                  UrlUsuarioExterno = (_parametros.StrInicioUsuarioExterno != null) ? _parametros.StrInicioUsuarioExterno : string.Empty,
                                                  UrlUsuarioInterno = (_parametros.StrInicioUsuarioInterno != null) ? _parametros.StrInicioUsuarioInterno : string.Empty,
                                                  RutaOtros = _parametros.StrRutaOtros,
                                                  DescripcionOtros = _parametros.StrDescripcionOtros,
                                                  RutaManual = _parametros.StrRutaManual,
                                                  PlantillaEcommerce = (_parametros.IntPlantillaEcomerce != null || _parametros.IntPlantillaEcomerce > 0) ? _parametros.IntPlantillaEcomerce : (short)1
                                              }).FirstOrDefault();

                if (parametros != null)
                {
                    // Obtiene la ubicación fisica de los archivos.
                    string ruta_almacenamiento = Cl_Dms.ObtenerCarpeta("", nit, autenticacion.Codigo_Cia, autenticacion.App_Parametros.UsuarioCodigoEmpresa, Cl_Dms.DmsTipo.Login);

                    List<ProductoImagen> _imagenes = ObtenerPorEmpresa("TblEmpresas", Convert.ToInt16(autenticacion.App_Parametros.UsuarioCodigoEmpresa));

                    foreach (var item in _imagenes)
                    {
                        if (item.Imagen != null)
                        {
                            byte[] item_array = (byte[])(item.Imagen).ToArray();
                            string b64_item = Convert.ToBase64String(item_array);

                            _img_retorno.Add(b64_item);
                        }
                    }

                    if (parametros.Logo != null)
                    {
                        byte[] logo_array = (byte[])(parametros.Logo).ToArray();
                        string b64_logo = Convert.ToBase64String(logo_array);
                        parametros.UrlLogo = b64_logo;
                    }

                    //Reparar AlmacenarArchivos falta "Constantes"
                    //ParametrosSmart archivos_almacenamiento = AlmacenarArchivos(parametros, ruta_almacenamiento, rutaWS, nit);
                    //parametros.RutaTerminos = archivos_almacenamiento.RutaTerminos;
                    //parametros.RutaOtros = archivos_almacenamiento.RutaOtros;
                    //parametros.RutaManual = archivos_almacenamiento.RutaManual;

                    // Valida la actualización de los achivos
                    //bool actualizar = ValidarActualizacion();

                    /*if (actualizar)
                    {
                        ParametrosSmart archivos_almacenamiento = AlmacenarArchivos(parametros, ruta_almacenamiento, rutaWS, nit);
                        parametros.UrlLogo = archivos_almacenamiento.UrlLogo;
                        parametros.RutaTerminos = archivos_almacenamiento.RutaTerminos;
                        parametros.RutaOtros = archivos_almacenamiento.RutaOtros;
                        parametros.RutaManual = archivos_almacenamiento.RutaManual;
                        _img_retorno = archivos_almacenamiento.Imagenes;
                    }
                    else
                    {
                        ParametrosSmart archivos_locales = ObtenerArchivosLocales(parametros, ruta_almacenamiento, rutaWS, nit);
                        parametros.UrlLogo = archivos_locales.UrlLogo;
                        parametros.RutaTerminos = archivos_locales.RutaTerminos;
                        parametros.RutaOtros = archivos_locales.RutaOtros;
                        parametros.RutaManual = archivos_locales.RutaManual;
                        _img_retorno = archivos_locales.Imagenes;
                    }*/

                    //valida el tipo de visibilidad de las imagenes (0: aleatoria - 1: desplazamiento)
                    if (parametros.VisibilidadImagenes == 0 && _img_retorno != null)
                    {
                        if (_img_retorno.Count() > 0)
                        {
                            Random rnd = new Random();
                            int r = rnd.Next(_img_retorno.Count);
                            List<string> _img = new List<string>();
                            _img.Add(_img_retorno[r]);
                            parametros.Imagenes = _img;
                        }
                    }
                    else if (parametros.VisibilidadImagenes == 1)
                    {
                        parametros.Imagenes = _img_retorno;
                    }

                    parametros.Actualiza = false;
                    parametros.Logo = null;
                    return parametros;
                }
                else throw new ArgumentException(string.Format("No se encontraron datos."));
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
                return null;
            }
        }

        //Reparar AlmacenarArchivos falta "Constantes"  
        //public ParametrosSmart AlmacenarArchivos(ParametrosSmart parametros, string ruta_almacenamiento, string rutaWS, string nit)
        //{
        //    try
        //    {
        //        ParametrosSmart retorno = new ParametrosSmart();
        //        Cl_Directorio.BorrarArchivos(ruta_almacenamiento);
        //        /*ProductoImagenBD _imagen = new ProductoImagenBD();
        //        _imagen.Model_db = this.Model_db;

        //        ParametrosSmart retorno = new ParametrosSmart();
        //        List<string> img_retorno = new List<string>();

        //        //Obtiene las imagenes de TblImagenes
        //        List<ProductoImagen> _imagenes = _imagen.ObtenerPorEmpresa("TblEmpresas", Convert.ToInt16(this.CodigoEmpresa));

        //        LibreriaGlobalHGInet.General.Imagen img = new LibreriaGlobalHGInet.General.Imagen();
        //        bool almacenamiento = false;

        //        // borrar las imágenes del directorio si existe
        //        Directorio.BorrarArchivos(ruta_almacenamiento);

        //        if (_imagenes.Count() > 0)
        //        {
        //            //retorna las url de las imagenes de slide.
        //            foreach (ProductoImagen item in _imagenes)
        //            {
        //                if (item.Imagen != null)
        //                {
        //                    byte[] array = (byte[])(item.Imagen).ToArray();

        //                    almacenamiento = img.GuardarRutaEspecifica(array, item.Descripcion, ruta_almacenamiento, ImageFormat.Png);

        //                    if (almacenamiento)
        //                    {
        //                        string url_imagen = (string.Format("{0}/{1}.{2}", LibreriaGlobalHGInet.Dms.ObtenerUrl(rutaWS, nit, this.CodigoCompania, this.CodigoEmpresa, LibreriaGlobalHGInet.Dms.DmsTipo.Login), item.Descripcion, ImageFormat.Png));
        //                        img_retorno.Add(url_imagen);
        //                    }
        //                }
        //            }

        //            retorno.Imagenes = img_retorno;
        //        }

        //        //Retorna la url del logo de autenticación
        //        if (parametros.Logo != null)
        //        {
        //            byte[] logo_array = (byte[])(parametros.Logo).ToArray();
        //            almacenamiento = img.GuardarRutaEspecifica(logo_array, "logo", ruta_almacenamiento, ImageFormat.Png);
        //            retorno.UrlLogo = string.Format("{0}/{1}.{2}", LibreriaGlobalHGInet.Dms.ObtenerUrl(rutaWS, nit, this.CodigoCompania, this.CodigoEmpresa, LibreriaGlobalHGInet.Dms.DmsTipo.Login), "logo", ImageFormat.Png);
        //        }*/
        //        //Almacena el documento de términos y condiciones.
        //        if (!string.IsNullOrWhiteSpace(parametros.RutaTerminos))
        //        {
        //            byte[] bytes = System.IO.File.ReadAllBytes(parametros.RutaTerminos);
        //            string nombre = Constantes.ArchivoTerminosYCondiciones;
        //            File.WriteAllBytes(System.IO.Path.Combine(ruta_almacenamiento, nombre), bytes);

        //            retorno.RutaTerminos = string.Format("{0}/{1}", Cl_Dms.ObtenerUrl(rutaWS, nit, compania, empresa, Cl_Dms.DmsTipo.Login), nombre);
        //        }
        //        //Almacena el documento de términos adicionales
        //        if (!string.IsNullOrWhiteSpace(parametros.RutaOtros))
        //        {
        //            byte[] bytes = System.IO.File.ReadAllBytes(parametros.RutaOtros);
        //            string nombre = Constantes.ArchivoTerminosAdicionales;
        //            File.WriteAllBytes(System.IO.Path.Combine(ruta_almacenamiento, nombre), bytes);

        //            retorno.RutaOtros = string.Format("{0}/{1}", Cl_Dms.ObtenerUrl(rutaWS, nit, compania, empresa, Cl_Dms.DmsTipo.Login), nombre);
        //        }
        //        //Almacena el manual de usuario del cliente.
        //        if (!string.IsNullOrWhiteSpace(parametros.RutaManual))
        //        {
        //            byte[] bytes = System.IO.File.ReadAllBytes(parametros.RutaManual);
        //            string nombre = Constantes.ArchivoManualUsuario;
        //            File.WriteAllBytes(System.IO.Path.Combine(ruta_almacenamiento, nombre), bytes);

        //            retorno.RutaManual = string.Format("{0}/{1}", Cl_Dms.ObtenerUrl(rutaWS, nit, compania, empresa, Cl_Dms.DmsTipo.Login), nombre);
        //        }

        //        return retorno;
        //    }
        //    catch (Exception excepcion)
        //    {
        //        throw new ApplicationException(excepcion.Message, excepcion.InnerException);
        //    }
        //}

        #endregion

        #region Convertir HGI Servicios web 
        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="_objeto" type="TblEmpresas">objeto de base de datos</param>
        /// <returns type="Empresa">objeto de servicios</returns>
        public Empresa Convertir(TblEmpresas objeto_bd)
        {
            try
            {
                Empresa retorno = new Empresa();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblEmpresas", "Empresa"));

                retorno.IdEmpresa = objeto_bd.IntIdEmpresa;
                retorno.Nombre = objeto_bd.StrEmpresa;
                retorno.TipoId = objeto_bd.StrTipoId;
                retorno.Nit = objeto_bd.StrNit;
                retorno.Dv = objeto_bd.StrDV;
                retorno.NombreComercial = objeto_bd.StrNombreComercial;
                retorno.Direccion = objeto_bd.StrDireccion;
                retorno.Telefono = objeto_bd.StrTelefono;
                retorno.Fax = objeto_bd.StrFax;
                retorno.Mail = objeto_bd.StrMail;
                retorno.Web = objeto_bd.StrWeb;
                retorno.Ean = objeto_bd.StrEan;
                retorno.Regimen = objeto_bd.IntRegimen;
                retorno.TipoPersona = objeto_bd.IntTipoPersona;
                retorno.ActividadCaso = objeto_bd.TblActividadDef;
                retorno.Sucursal = objeto_bd.TblSucursalesDef;
                retorno.CentroCosto = objeto_bd.TblCCostoDef;
                retorno.SubCentroCosto = objeto_bd.TblSubCCostoDef;
                retorno.Concepto = objeto_bd.TblConceptosPagoDef;
                retorno.FormaPago = objeto_bd.TblFormasDePAgoDef;
                retorno.FechaActualizacion = (objeto_bd.DatFechaAct.HasValue) ? objeto_bd.DatFechaAct.Value : new DateTime(1990, 1, 1);
                retorno.FechaConsulta = (objeto_bd.DatFechaSmart.HasValue) ? objeto_bd.DatFechaSmart.Value : new DateTime(1990, 1, 1);
                retorno.FormaPagoPSE = objeto_bd.TblFormaDefPagoPSE;
                retorno.FormaPagoTarjetaCredito = objeto_bd.TblFormaDefPagoTaCredito;
                retorno.PersonalizacionPh = objeto_bd.IntPh;
                retorno.ProductoDescripcionPrm1 = objeto_bd.StrProductoParametro1;

                retorno.TransaccionDocEcommerce = objeto_bd.StrTransaccionDocEcommerce;
                retorno.BodegaDocEcommerce = objeto_bd.StrBodegaDocEcommerce;
                retorno.VendedorDocEcommerce = objeto_bd.StrVendedorDocEcommerce;
                retorno.TerceroDocEcommerce = objeto_bd.StrTerceroDocEcommerce;

                retorno.TransaccionDocCRM = objeto_bd.StrTransaccionDocCRM;
                retorno.SeguridadEnCampos = objeto_bd.IntSeguridadEnCampos;

                retorno.NotificaVendedorEcommerce = objeto_bd.IntNotificaVendedorEcommerce;
                retorno.ResumenCompraEcommerce = objeto_bd.IntResumenCompraEcommerce;

                string imgBase64 = string.Empty;
                if (objeto_bd.Logo != null)
                {
                    imgBase64 = Convert.ToBase64String(objeto_bd.Logo.ToArray());
                }
                retorno.Logo = imgBase64;

                //valida la existencia de la ciudad
                if (!string.IsNullOrWhiteSpace(objeto_bd.StrCiudad))
                {
                    Ctrl_Ciudades ctrl_Ciudades = new Ctrl_Ciudades(autenticacion);
                    Ciudad objt_ciudad = new Ciudad();

                    TblCiudades ciudad = ctrl_Ciudades.Consultar(objeto_bd.StrCiudad);

                    if (ciudad == null)
                        throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el código de la ciudad", objeto_bd.StrCiudad));

                    retorno.Ciudad = objt_ciudad.Convertir(ciudad);
                }

                //valida la existencia de la actividad económica
                if (string.IsNullOrWhiteSpace(objeto_bd.StrActividad))
                {
                    Ctrl_ActividadesEconomicas ctrl_ActividadesEconomicas = new Ctrl_ActividadesEconomicas(autenticacion);

                    TblActividadEco actividad_economica = ctrl_ActividadesEconomicas.Consultar(objeto_bd.StrActividad);

                    if (actividad_economica == null)
                        throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el código de la actividad económica", objeto_bd.StrActividad));

                    retorno.ActividadEconomica = ctrl_ActividadesEconomicas.Convertir(actividad_economica);
                }

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="objeto_ws" type="Empresa">objeto de servicios</param>
        /// <returns type="TblEmpresas">objeto de base de datos</returns>
        public TblEmpresas Convertir(Empresa objeto_ws)
        {
            try
            {
                TblEmpresas retorno = new TblEmpresas();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Empresa", "TblEmpresas"));

                //objeto_ws.Validar();
                retorno.IntIdEmpresa = objeto_ws.IdEmpresa;
                retorno.StrEmpresa = objeto_ws.Nombre;
                retorno.StrTipoId = objeto_ws.TipoId;
                retorno.StrNit = objeto_ws.Nit;
                retorno.StrDV = objeto_ws.Dv;
                retorno.StrNombreComercial = objeto_ws.NombreComercial;
                retorno.StrDireccion = objeto_ws.Direccion;
                retorno.StrTelefono = objeto_ws.Telefono;
                retorno.StrFax = objeto_ws.Fax;
                retorno.StrMail = objeto_ws.Mail;
                retorno.StrWeb = objeto_ws.Web;
                retorno.StrEan = objeto_ws.Ean;
                retorno.IntRegimen = objeto_ws.Regimen;
                retorno.IntTipoPersona = objeto_ws.TipoPersona;
                retorno.TblActividadDef = objeto_ws.ActividadCaso;
                retorno.TblSucursalesDef = objeto_ws.Sucursal;
                retorno.TblCCostoDef = objeto_ws.CentroCosto;
                retorno.TblSubCCostoDef = objeto_ws.SubCentroCosto;
                retorno.TblConceptosPagoDef = objeto_ws.Concepto;
                retorno.TblFormasDePAgoDef = objeto_ws.FormaPago;
                retorno.DatFechaAct = objeto_ws.FechaActualizacion;
                retorno.DatFechaSmart = objeto_ws.FechaConsulta;
                retorno.IntInvColor = objeto_ws.InventarioManejaColor;
                retorno.StrInvDesColor = objeto_ws.InventarioDescripcionColor;
                retorno.IntInvTalla = objeto_ws.InventarioManejaTalla;
                retorno.StrInvDesTalla = objeto_ws.InventarioDescripcionTalla;
                retorno.IntInventarioLote = objeto_ws.InventarioManejaLote;
                retorno.StrNombreLote = objeto_ws.InventarioDescripcionLote;
                retorno.TblFormaDefPagoPSE = objeto_ws.FormaPagoPSE;
                retorno.TblFormaDefPagoTaCredito = objeto_ws.FormaPagoTarjetaCredito;
                retorno.IntPh = objeto_ws.PersonalizacionPh;

                retorno.StrTransaccionDocEcommerce = objeto_ws.TransaccionDocEcommerce;
                retorno.StrBodegaDocEcommerce = objeto_ws.BodegaDocEcommerce;
                retorno.StrVendedorDocEcommerce = objeto_ws.VendedorDocEcommerce;
                retorno.StrTerceroDocEcommerce = objeto_ws.TerceroDocEcommerce;

                retorno.StrTransaccionDocCRM = objeto_ws.TransaccionDocCRM;
                retorno.IntNotificaVendedorEcommerce = objeto_ws.NotificaVendedorEcommerce;
                retorno.IntResumenCompraEcommerce = objeto_ws.ResumenCompraEcommerce;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        #endregion
    }
}
