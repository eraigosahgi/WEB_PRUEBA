using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGIData.ControllerSql;
using HGICtrlUtilidades;
using System.Data.SqlClient;
using HGICtrlUtilidades.Objetos.Generales;
using DevExtreme.AspNet.Mvc;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Data;
using Newtonsoft.Json;
using HGIData.HGIServiciosWeb;
using HGICtrlUtilidades.Recursos;
using HGICtrlGeneral.Usuarios;
using HGICtrlAdministrativo;
using HGICtrlUtilidades.Funciones;
using HGICtrlGeneral.HGIErp_Funciones;
using HGIDataMigraciones;
using HGIData.HGIServiciosWeb.Objetos.Terceros;

namespace HGICtrlGeneral.Terceros
{
    public class Ctrl_Terceros : BaseObject<TblTerceros>
    {

        #region Constructores 

        public Ctrl_Terceros(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    using (var transaction = context.Database.BeginTransaction(System.Data.IsolationLevel.ReadUncommitted))
                    {
                        resultado = DataSourceLoader.Load(
                            context.TblTerceros.Where(x => x.IntTEstado != 0),
                            loadOptions
                        );

                        transaction.Commit();
                    }

                    //if ("Condicion")
                    //{
                    //resultado = DataSourceLoader.Load(context.TblTerceros.Where(x => x.IntTEstado != 0), loadOptions);
                    //}
                    //else
                    //{
                    //	resultado = DataSourceLoader.Load(context.TblTerceros.Where(x => x.StrIdTercero.Equals("Condicion")), loadOptions);
                    //}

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

        public LoadResult ObtenerGrid(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblTerceros, loadOptions);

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

        /// <summary>
        /// Obtiene lista de terceros segun su fecha de actualización
        /// </summary>
        /// <param name="desde">numero entero que indica desde que registro empieza a obtener información</param>
        /// <param name="hasta">numero entero que indica hasta que registro empieza a obtener información</param>
        /// <param name="fecha_actualizacion">fecha de actualizacion</param>
        /// <returns>Lista de TblTerceros</returns>
        public List<TblTerceros> ConsultarConPaginacion(int desde, int hasta, DateTime fecha_actualizacion)
        {
            var datos = (from item in context.TblTerceros
                         where (item.DatFechaAct >= fecha_actualizacion
                         || item.DatFechaAct == null)
                         select item).OrderBy(x => x.DatFechaAct).Skip(desde).Take(hasta).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblTerceros> Consultar()
        {
            context.Configuration.LazyLoadingEnabled = false;

            var datos = (from item in context.TblTerceros.AsNoTracking()
                         where item.IntTEstado == 1
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public string ConsultarObservaciones(string tercero)
        {
            context.Configuration.LazyLoadingEnabled = false;

            var datos = (from item in context.TblTerceros
                         where item.StrIdTercero == tercero
                         select item).FirstOrDefault();

            return datos.StrOtrosDatos;
        }

        #region Consulta Control Generico
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public object ConsultarControlGenerico()
        {
            context.Configuration.LazyLoadingEnabled = false;

            var datos = (from item in context.TblTerceros.AsNoTracking()
                         where item.IntTEstado == 1
                         select new ObjComboTabla
                         {
                             Codigo = item.StrIdTercero,
                             Descripcion = item.StrNombre,
                             Dato1 = item.StrDato1,
                             IdSeguridad = item.IdSeguridad
                         });

            return datos;
        }

        #endregion

        /// <summary>
        /// Otiene todos los datos paginados
        /// </summary>
        /// <param name="desde"></param>
        /// <param name="hasta"></param>
        /// <returns></returns>
        public List<TblTerceros> ConsultarConPaginacion(int desde, int hasta)
        {

            context.Configuration.LazyLoadingEnabled = false;
            var datos = (from item in context.TblTerceros.AsNoTracking()
                         select item).OrderBy(x => x.StrIdTercero).Skip(desde).Take(hasta).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblTerceros Consultar(string identificacion)
        {

            //context.Configuration.LazyLoadingEnabled = false;
            if (string.IsNullOrEmpty(identificacion))
                throw new ApplicationException("No se encontró el código.");

            Guid Id_seguridad = new Guid();
            try
            {
                Id_seguridad = new Guid(identificacion);
            }
            catch (Exception)
            {
            }

            var datos = (from item in context.TblTerceros
                         where item.StrIdTercero.Equals(identificacion) ||
                               item.IdSeguridad == Id_seguridad
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// obtiene el tercero por tipo y # de identificación
        /// </summary>
        /// <param name="tipo_id"></param>
        /// <param name="identificacion"></param>
        /// <returns></returns>
        public TblTerceros Consultar(string tipo_id, string identificacion)
        {
            var datos = (from item in context.TblTerceros
                         where item.StrTipoId.Equals(tipo_id)
                         && item.StrIdTercero.Equals(identificacion)
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene datos de la dian
        /// </summary>
        /// <param name="tipo_id"></param>
        /// <param name="identificacion"></param>
        /// <returns></returns>
        public HGInetFeAPI.ServicioEmpresas.Empresa ConsultarDatosDian(string IdentificacionAdquiriente, string TipoIdentificacionAdquiriente)
        {
            HGInetFeAPI.ServicioEmpresas.Empresa respuesta_Fe = null;
            Cl_Configuraciones clase_configuraciones = new Cl_Configuraciones();

            //Proceso para Obtener ruta de la plataforma segun el ambiente
            AmbientesUrl ambiente_prod = Cl_Enumeracion.GetEnumObjectByValue<AmbientesUrl>(1);
            AmbientesUrl ambiente_hab = Cl_Enumeracion.GetEnumObjectByValue<AmbientesUrl>(2);

            // obtiene el parámetro de configuración para consultar la URL de Plataforma
            string ruta_plataforma_servicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");

            // obtiene numero segun el tipo de identificacion del adquiriente
            int TipoIdentificacion = Convert.ToInt32(Cl_Enumeracion.GetValueFromAmbiente<TipoIdentificacion>(TipoIdentificacionAdquiriente));

            //Obtengo el serial de FE de la empresa
            Ctrl_Empresas _empresa = new Ctrl_Empresas(autenticacion);
            TblEmpresas empresa = _empresa.Consultar(this.autenticacion.App_Parametros.UsuarioCodigoEmpresa);

            if (empresa == null || string.IsNullOrEmpty(empresa.StrSerialFacturaE))
                throw new ApplicationException("No se encontro Serial de FE configurado en la Empresa");

            try
            {
                respuesta_Fe = HGInetFeAPI.Ctl_Empresas.ConsultarAdquiriente(clase_configuraciones.ObtenerUrl(ruta_plataforma_servicios, ambiente_prod, 1), empresa.StrSerialFacturaE, empresa.StrNit, IdentificacionAdquiriente, TipoIdentificacion);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("DataKey"))
                {
                    respuesta_Fe = HGInetFeAPI.Ctl_Empresas.ConsultarAdquiriente(clase_configuraciones.ObtenerUrl(ruta_plataforma_servicios, ambiente_hab, 1), empresa.StrSerialFacturaE, empresa.StrNit, IdentificacionAdquiriente, TipoIdentificacion);
                }
                else
                {
                    throw new ApplicationException(ex.Message, ex.InnerException);
                }
            }

            return respuesta_Fe;
        }

        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblTerceros Insertar(TblTerceros objeto)
        {
            TblTerceros objeto_retorno = null;


            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (objeto.StrTipoId.Equals(Cl_Enumeracion.GetAmbiente(TipoIdentificacion.CC)) && objeto.IntTipoPersona == TipoPersona.Juridica.GetHashCode())
                    throw new ApplicationException("Las Personas juridicas no deben tener como tipo de documento una cedula");

                if (objeto.StrTipoId.Equals(Cl_Enumeracion.GetAmbiente(TipoIdentificacion.NI)) && objeto.IntTipoPersona == TipoPersona.Juridica.GetHashCode() && objeto.IntRegimen.Equals(1))
                    throw new ApplicationException("El Régimen No Responsable de IVA solo aplica para personas Naturales");

                objeto = Convertir(objeto);

                if (autenticacion.App_Edicion_Codigo == -1)
                {
                    objeto.IntTipoTercero = "0";
                }

                if (this.autenticacion.App_Codigo == 25 || this.autenticacion.App_Codigo == 30)
                {


                    objeto.IntTipoTercero = "0";
                    objeto.StrVendedor = "0";
                    objeto.IntTEstado = 1;
                    objeto.StrActividadEco = "01";

                    if (autenticacion.App_Edicion_Codigo == 1 || this.autenticacion.App_Codigo == 30)
                    {

                        objeto.StrSucursal = "0";
                        objeto.StrVendedor = "0";
                        objeto.StrSector = "0";
                        objeto.StrBarrio = "0";
                        objeto.IntContratoEstabilidad = 0;
                        objeto.IntNoManejaBases = 0;
                        objeto.IntNoManejaBasesReteIva = 0;
                        objeto.IntTipoCuenta = 1;
                        objeto.StrEntidad = "0";
                        objeto.StrCiudadBanco = "0";
                        objeto.StrCodigoBanco = "0";
                        objeto.IntRetenedorIca = (objeto.IntRetenedorIca == null) ? 0 : objeto.IntRetenedorIca;
                        objeto.DatFechaRetiro = Convert.ToDateTime("1900-01-01 00:00:00.000");
                        objeto.StrCausaRetiro = "0";

                    }

                    if (autenticacion.App_Edicion_Codigo > 1 || this.autenticacion.App_Codigo == 30)
                    {

                        objeto.StrParametro1 = "0";
                        objeto.StrDato1 = "0";

                    }

                }


                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblTerceros Eliminar(TblTerceros objeto)
        {
            TblTerceros objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);
                objeto_retorno = objeto;
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <param name="codigo">código actual</param>
        /// <returns>objeto</returns>
        public TblTerceros Actualizar(TblTerceros objeto)
        {
            TblTerceros objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");


                objeto_retorno = Consultar(objeto.IdSeguridad.ToString());

                //objeto = Convertir(objeto);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //if (this.autenticacion.App_Codigo == 25)
                //{
                objeto_retorno.StrNombre = ((string.IsNullOrEmpty(objeto.StrApellido1)) ? " " : objeto.StrApellido1) + ((string.IsNullOrEmpty(objeto.StrApellido2)) ? " " : (" " + objeto.StrApellido2)) + ((string.IsNullOrEmpty(objeto.StrNombre1)) ? " " : (" " + objeto.StrNombre1)) + ((string.IsNullOrEmpty(objeto.StrNombre2)) ? " " : (" " + objeto.StrNombre2));

                //}
                //else
                //{
                //    objeto_retorno.StrNombre = ((string.IsNullOrEmpty(objeto.StrNombre1)) ? " " : (" " + objeto.StrNombre1)) + ((string.IsNullOrEmpty(objeto.StrNombre2)) ? " " : (" " + objeto.StrNombre2)) + ((string.IsNullOrEmpty(objeto.StrApellido1)) ? " " : (" " + objeto.StrApellido1)) + ((string.IsNullOrEmpty(objeto.StrApellido2)) ? " " : (" " + objeto.StrApellido2));
                //}


                //Falta poner los campos que se actualizan
                objeto_retorno.IntDv = objeto.IntDv;
                objeto_retorno.StrApellido1 = (string.IsNullOrEmpty(objeto.StrApellido1)) ? string.Empty : objeto.StrApellido1;
                objeto_retorno.StrApellido2 = (string.IsNullOrEmpty(objeto.StrApellido2)) ? string.Empty : objeto.StrApellido2;
                objeto_retorno.StrNombre1 = (string.IsNullOrEmpty(objeto.StrNombre1)) ? string.Empty : objeto.StrNombre1;
                objeto_retorno.StrNombre2 = (string.IsNullOrEmpty(objeto.StrNombre2)) ? string.Empty : objeto.StrNombre2;
                objeto_retorno.StrNombreComercial = objeto.StrNombreComercial;
                objeto_retorno.DatFechaIngreso = objeto.DatFechaIngreso;
                objeto_retorno.StrDireccion = objeto.StrDireccion;
                objeto_retorno.IntTipoTercero = objeto.IntTipoTercero;
                objeto_retorno.StrTelefono = objeto.StrTelefono;
                objeto_retorno.StrCelular = objeto.StrCelular;
                objeto_retorno.IntTipoPersona = objeto.IntTipoPersona;
                objeto_retorno.StrActividadEco = objeto.StrActividadEco;
                objeto_retorno.StrCiudad = objeto.StrCiudad;
                objeto_retorno.StrTipoId = objeto.StrTipoId;
                objeto_retorno.StrWeb = objeto.StrWeb;
                objeto_retorno.StrFax = objeto.StrFax;
                objeto_retorno.IntRegimen = objeto.IntRegimen;
                objeto_retorno.StrMailFE = (objeto.StrMailFE != null) ? objeto.StrMailFE : string.Empty;
                objeto_retorno.StrMail = objeto.StrMail;
                objeto_retorno.StrCodPostal = objeto.StrCodPostal;
                objeto_retorno.IntAutoRetenedor = objeto.IntAutoRetenedor;
                objeto_retorno.IntGranContribuyente = objeto.IntGranContribuyente;
                objeto_retorno.IntResp05 = objeto.IntResp05;
                objeto_retorno.IntResp07 = objeto.IntResp07;
                objeto_retorno.IntResp09 = objeto.IntResp09;
                objeto_retorno.IntResp35 = objeto.IntResp35;
                objeto.DatFechaAct = (DateTime)Cl_Fecha.GetFecha();
                objeto_retorno.IntTEstado = objeto.IntTEstado;
                objeto_retorno.StrLineaNegocio = objeto.StrLineaNegocio;
                //Otros
                objeto_retorno.IntRetenedorIca = objeto.IntRetenedorIca;

                #region Validar Edición 1 Happgi Plus 
                //Si la edición es mayor a 1 entonces podemos actualizar ese campo, de lo contrario
                //es mejor dejar el campo con su valor por defecto ya que la vista enviaria un null o undefined
                if (autenticacion.App_Edicion_Codigo >= 1)
                {
                    //Datos Generales.
                    objeto_retorno.StrSector = objeto.StrSector;
                    objeto_retorno.StrSucursal = objeto.StrSucursal;
                    objeto_retorno.StrBarrio = objeto.StrBarrio;
                    objeto_retorno.StrVendedor = objeto.StrVendedor;
                    objeto_retorno.StrCuenta = objeto.StrCuenta;
                    objeto_retorno.StrEntidad = objeto.StrEntidad;
                    objeto_retorno.StrCiudadBanco = objeto.StrCiudadBanco;
                    objeto_retorno.StrCodigoBanco = objeto.StrCodigoBanco;
                    objeto_retorno.IntTipoCuenta = objeto.IntTipoCuenta;
                    objeto_retorno.StrDireccion2 = objeto.StrDireccion2;
                    objeto_retorno.DatFechaRetiro = objeto.DatFechaRetiro;
                    //objeto_retorno.IntMarcado = objeto.IntMarcado;
                    objeto_retorno.StrCausaRetiro = objeto.StrCausaRetiro;

                    //objeto_retorno.IntActualizaNombre = objeto.IntActualizaNombre;

                    //Información Tributaria

                    //objeto_retorno.IntRegimenFiscal = objeto.IntRegimenFiscal;

                    //Habeas Data
                    //objeto_retorno.IntSms = objeto.IntSms;
                    //objeto_retorno.IntMail = objeto.IntMail;
                    //objeto_retorno.IntTelefono = objeto.IntTelefono;
                    //objeto_retorno.IntDireccion = objeto.IntDireccion;

                    //Otros					
                    objeto_retorno.IntNoManejaBasesReteIva = objeto.IntNoManejaBasesReteIva;
                    objeto_retorno.IntNoManejaBases = objeto.IntNoManejaBases;
                    objeto_retorno.IntContratoEstabilidad = objeto.IntContratoEstabilidad;

                    //Parámetros
                    objeto_retorno.StrOtrosDatos = objeto.StrOtrosDatos;

                }

                if (autenticacion.App_Edicion_Codigo > 1)
                {
                    //Condiciones Comerciales
                    objeto_retorno.IntDescuento = objeto.IntDescuento;
                    objeto_retorno.IntPorGenDocAux = objeto.IntPorGenDocAux;
                    objeto_retorno.IntCupo = objeto.IntCupo;
                    objeto_retorno.IntNoBloqueaxCupo = objeto.IntNoBloqueaxCupo;
                    objeto_retorno.IntPlazo = objeto.IntPlazo;
                    objeto_retorno.IntDiasGracia = objeto.IntDiasGracia;

                    objeto_retorno.StrDato0 = objeto.StrDato0;
                    objeto_retorno.StrDato1 = objeto.StrDato1;
                    objeto_retorno.StrDato2 = objeto.StrDato2;
                    objeto_retorno.StrDato3 = objeto.StrDato3;
                    objeto_retorno.StrDato4 = objeto.StrDato4;
                    objeto_retorno.StrDato5 = objeto.StrDato5;
                    objeto_retorno.StrDato6 = objeto.StrDato6;
                    objeto_retorno.StrDato7 = objeto.StrDato7;
                    objeto_retorno.StrContactoTecnico1 = objeto.StrContactoTecnico1;
                    objeto_retorno.StrContactoTecnico2 = objeto.StrContactoTecnico2;
                    objeto_retorno.StrRepLegal = objeto.StrRepLegal;
                    objeto_retorno.StrContactoComercal = objeto.StrContactoComercal;
                    objeto_retorno.StrContactoCartera = objeto.StrContactoCartera;
                    objeto_retorno.StrEan = objeto.StrEan;
                    objeto_retorno.IntDato1 = objeto.IntDato1;
                    objeto_retorno.IntDato2 = objeto.IntDato2;
                    objeto_retorno.StrRepresentante = objeto.StrRepresentante;
                    objeto_retorno.StrProvTecnologico = objeto.StrProvTecnologico;
                    objeto_retorno.StrParametro1 = objeto.StrParametro1;
                    objeto_retorno.StrParametro2 = objeto.StrParametro2;
                    objeto_retorno.StrParametro3 = objeto.StrParametro3;
                    objeto_retorno.StrParametro4 = objeto.StrParametro4;
                    objeto_retorno.StrParametro5 = objeto.StrParametro5;
                    objeto_retorno.StrCategoriaPuntos = objeto.StrCategoriaPuntos;

                }

                #endregion


                objeto_retorno = this.Edit(objeto_retorno);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }


        public TblTerceros Convertir(TblTerceros objeto)
        {
            try
            {
                if (autenticacion.App_Edicion_Codigo == -1)
                {

                    objeto.StrSucursal = "0";
                    objeto.StrVendedor = "0";
                    objeto.StrSector = "0";
                    objeto.StrBarrio = "0";
                    objeto.IntContratoEstabilidad = 0;
                    objeto.IntNoManejaBases = 0;
                    objeto.IntNoManejaBasesReteIva = 0;
                    objeto.IntTipoCuenta = 1;
                    objeto.StrEntidad = "0";
                    objeto.StrCiudadBanco = "0";
                    objeto.StrCodigoBanco = "0";
                    objeto.DatFechaRetiro = Convert.ToDateTime("1900-01-01 00:00:00.000");
                    objeto.StrCausaRetiro = "0";

                }

                if (autenticacion.App_Edicion_Codigo <= 1)
                {

                    objeto.StrParametro1 = "0";
                    objeto.StrParametro2 = "0";
                    objeto.StrParametro3 = "0";
                    objeto.StrParametro4 = "0";
                    objeto.StrParametro5 = "0";
                    objeto.StrProvTecnologico = "0";
                    objeto.StrRepresentante = "0";

                    //Condiciones Comerciales
                    objeto.IntCupo = 0;
                    objeto.IntPlazo = 0;
                    objeto.IntDiasGracia = 0;
                }

                //Se debe actualizar sin importar la edición
                objeto.StrTarjetapuntos = "0";
                objeto.IntSms = 0;
                objeto.IntTelefono = 0;
                objeto.IntMail = 0;
                objeto.IntDireccion = 0;
                objeto.IntMarcado = 0;
                objeto.IntActualizaNombre = 0;
                objeto.IntFacturaSerie = 0;
                objeto.IntDvC = 0;

                objeto.DatFechaUNegocio = (DateTime)Cl_Fecha.GetFecha();
                objeto.DatFechaAct = (DateTime)Cl_Fecha.GetFecha();
                objeto.StrCategoriaPuntos = "0";

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto;

        }

        #region Servicios web

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el Parametro2 por codigo
        /// </summary>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <returns>Tercero</returns>
        public Tercero ObtenerTercero(string codigo_tercero)
        {
            try
            {
                Tercero tercero = new Tercero();
                TblTerceros respuesta = new TblTerceros();

                if (!string.IsNullOrWhiteSpace(codigo_tercero))
                    respuesta = ObtenerCodigoTercero(codigo_tercero, "*", "*", "*", "*", "*").FirstOrDefault();
                //Valida si la consulta recupero información de la consulta.
                if (respuesta != null)
                    tercero = tercero.Convertir(respuesta, true);

                return tercero;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los terceros por filtros
        /// </summary>
        /// <param name="numero_identificacion">numero_identificacion</param>
        /// <param name="codigo_auxiliar">codigo_auxiliar</param>
        /// <param name="codigo_estado">codigo_estado</param>
        /// <param name="tipo_tercero">tipo_tercero</param>
        /// <param name="codigo_ciudad">codigo_ciudad</param>
        /// <param name="codigo_vendedor">codigo_vendedor</param>
        /// <param name="tercero_vinculado">tercero_vinculado</param>
        /// <returns>Enumerable de tipo TblTerceros</returns>
        public List<TblTerceros> ObtenerCodigoTercero(string numero_identificacion, string codigo_auxiliar, string codigo_estado, string tipo_tercero, string codigo_ciudad, string codigo_vendedor, bool tercero_vinculado = true)
        {
            try
            {
                List<TblTerceros> nuevosterceros = null;
                short id_estado = -1;
                short.TryParse(codigo_estado, out id_estado);

                List<string> terceros = new List<string> { numero_identificacion };

                var _tercero = (from tercero in context.TblTerceros
                                where
                                (terceros.Contains(tercero.StrIdTercero) || numero_identificacion.Equals("*"))
                                && (tercero.IntIdentificacion.Equals(codigo_auxiliar) || codigo_auxiliar.Equals("*"))
                                && (tercero.IntTEstado == id_estado || codigo_estado.Equals("*"))
                                && (tercero.IntTipoTercero.Equals(tipo_tercero) || tipo_tercero.Equals("*"))
                                && (tercero.StrCiudad.Equals(codigo_ciudad) || codigo_ciudad.Equals("*"))
                                && (tercero.StrVendedor.Equals(codigo_vendedor) || codigo_vendedor.Equals("*")
                                || ((tercero_vinculado) ? tercero.TblVinculados.Where(_v => _v.StrVendedor.Equals(codigo_vendedor)).Any() : false))
                                select tercero).ToList();


                if (_tercero.Any())
                {
                    if (!codigo_vendedor.Equals("*"))
                    {
                        // obtiene el usuario de acuerdo con el vendedor asignado
                        Ctrl_Usuarios usuarios = new Ctrl_Usuarios(autenticacion);

                        TblUsuarios usuario = new TblUsuarios();
                        usuario = usuarios.ObtenerUsuarioPorVendedor(codigo_vendedor);

                        string cod_usuario = "";

                        if (usuario != null)
                            cod_usuario = usuario.StrIdUsuario;

                        // obtiene los tipos de terceros asociados a un usuario o a su perfil
                        Ctrl_TiposTercero tiposterceros = new Ctrl_TiposTercero(autenticacion);
                        List<TerceroTipo> listaTipo = tiposterceros.ObtenerPorUsuario(cod_usuario, Convert.ToString(autenticacion.App_Parametros.UsuarioCodigoEmpresa));

                        // filtra los terceros de acuerdo con los tipos de terceros asociados al usuario y asignados al vendedor
                        if (listaTipo.Any())
                        {
                            List<string> tipotercero = listaTipo.Select(_x => _x.Codigo).ToList();

                            nuevosterceros = _tercero.Where(x => tipotercero.Contains(x.IntTipoTercero)).ToList();

                            return nuevosterceros;
                        }
                    }
                }

                return _tercero;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el Tercero por código
        /// </summary>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <returns>Lista Tercero por código</returns>
        public TblTerceros ConsultarPorCodigo(string codigo_tercero)
        {
            try
            {
                var datos = (from item in context.TblTerceros
                             where (item.StrIdTercero.Equals(codigo_tercero) || codigo_tercero.Equals("*"))
                             select item).FirstOrDefault();

                return datos;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Busca Terceros donde contenga el texto en Nombre, Mail, Identificación, Teléfono
        /// </summary>
        /// <param name="texto">texto</param>
        /// <returns>Busca Terceros</returns>
        public List<TblTerceros> Busqueda(string texto)
        {
            try
            {
                List<TblTerceros> terceros = (from tercero in context.TblTerceros
                                              where (tercero.StrNombre.Contains(texto) || texto.Equals("*"))
                                              || (tercero.StrMail.Contains(texto) || texto.Equals("*"))
                                              || (tercero.StrIdTercero.Contains(texto) || texto.Equals("*"))
                                              || (tercero.StrTelefono.Contains(texto) || texto.Equals("*"))
                                              select tercero).ToList();

                return terceros;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los terceros por fecha de actualización,
        /// si el campo DatFechaAct es igual a null, la consulta
        /// se ejecuta por el campo DatFechaIngreso
        /// </summary>
        /// <param name="numero_identificacion">numero_identificacion</param>
        /// <param name="codigo_auxiliar">codigo_auxiliar</param>
        /// <param name="codigo_estado">codigo_estado</param>
        /// <param name="tipo_tercero">tipo_tercero</param>
        /// <param name="codigo_ciudad">codigo_ciudad</param>
        /// <param name="codigo_vendedor">codigo_vendedor</param>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <returns>Lista de Tercero por Fecha</returns>
        public List<Tercero> ObtenerPorFecha(string numero_identificacion, string codigo_auxiliar, string codigo_estado, string tipo_tercero, string codigo_ciudad, string codigo_vendedor, DateTime fecha_inicial, DateTime fecha_final)
        {
            try
            {
                List<Tercero> lista_retorno = new List<Tercero>();
                Ctrl_Vendedores ctrl_Vendedores = new Ctrl_Vendedores(autenticacion);


                short new_codigo_estado = 0;
                short.TryParse(codigo_estado, out new_codigo_estado);

                var _tercero = from tercero in context.TblTerceros
                               where (tercero.StrIdTercero.Equals(numero_identificacion) || numero_identificacion.Equals("*"))
                                && (tercero.IntIdentificacion.Equals(codigo_auxiliar) || codigo_auxiliar.Equals("*"))
                                && (tercero.IntTEstado == new_codigo_estado || codigo_estado.Equals("*"))
                                && (tercero.IntTipoTercero.Equals(tipo_tercero) || tipo_tercero.Equals("*"))
                                && (tercero.StrCiudad.Equals(codigo_ciudad) || codigo_ciudad.Equals("*"))
                                && (tercero.StrVendedor.Equals(codigo_vendedor) || codigo_vendedor.Equals("*") || tercero.TblVinculados.Where(_v => _v.StrVendedor.Equals(codigo_vendedor)).Any())
                                && ((tercero.DatFechaAct != null) ? tercero.DatFechaAct >= fecha_inicial && tercero.DatFechaAct <= fecha_final : tercero.DatFechaIngreso >= fecha_inicial && tercero.DatFechaIngreso <= fecha_final)
                               select tercero;

                Vendedor obj_vendedor = new Vendedor();
                Tercero terceros = new Tercero();

                foreach (var item in _tercero)
                {
                    obj_vendedor = ctrl_Vendedores.ObtenerVendedor(item.StrVendedor);
                    lista_retorno.Add(terceros.Convertir(item, true, "*", codigo_vendedor, "*", obj_vendedor));
                }

                return lista_retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el tercero por id de Seguridad
        /// </summary>
        /// <param name="id_seguridad">id_seguridad</param>
        /// <param name="tercero_completo">tercero_completo</param>
        /// <returns>Tercero por id de Seguridad</returns>
        public Tercero ObtenerDetalladoIdSeguridad(Guid id_seguridad, bool tercero_completo = false)
        {
            try
            {
                var datos_tercero = (from tercero in context.TblTerceros
                                     where tercero.IdSeguridad.Equals(id_seguridad)
                                     select tercero).FirstOrDefault();

                Tercero datos_retorno = new Tercero();

                if (datos_tercero != null)
                    datos_retorno = datos_retorno.Convertir(datos_tercero, tercero_completo);

                return datos_retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los terceros para listas desplegables por filtros
        /// </summary>
        /// <param name="numero_identificacion"></param>
        /// <param name="codigo_auxiliar"></param>
        /// <param name="codigo_estado"></param>
        /// <param name="tipo_tercero"></param>
        /// <param name="codigo_ciudad"></param>
        /// <param name="codigo_vendedor"></param>
        /// <returns>Terceros para listas desplegables por filtros</returns>
        public List<TerceroLista> ObtenerLista(string numero_identificacion, string codigo_auxiliar, string codigo_estado, string tipo_tercero, string codigo_ciudad, string codigo_vendedor)
        {
            try
            {
                short id_estado = -1;
                short.TryParse(codigo_estado, out id_estado);

                char separador = ',';
                List<string> terceros = Cl_Coleccion.ConvertirLista(numero_identificacion, separador);

                List<TerceroLista> _tercero = (from tercero in context.TblTerceros
                                               where
                                               (terceros.Contains(tercero.StrIdTercero) || numero_identificacion.Equals("*"))
                                               && (tercero.IntIdentificacion.Equals(codigo_auxiliar) || codigo_auxiliar.Equals("*"))
                                               && (tercero.IntTEstado == id_estado || codigo_estado.Equals("*"))
                                               && (tercero.IntTipoTercero.Equals(tipo_tercero) || tipo_tercero.Equals("*"))
                                               && (tercero.StrCiudad.Equals(codigo_ciudad) || codigo_ciudad.Equals("*"))
                                               && (tercero.StrVendedor.Equals(codigo_vendedor) || codigo_vendedor.Equals("*") || tercero.TblVinculados.Where(_v => _v.StrVendedor.Equals(codigo_vendedor)).Any())
                                               select new TerceroLista { NumeroIdentificacion = tercero.StrIdTercero, Nombre = tercero.StrNombre, Vendedor = tercero.StrVendedor }).ToList();

                return _tercero;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los Valores de un Tercero
        /// </summary>
        /// <param name="numero_identificacion">numero_identificacion</param>
        /// <returns>Valores de un Tercero</returns>
        public TerceroValores ObtenerResumen(string numero_identificacion)
        {
            double totalCartera = 0;


            try
            {
                if (numero_identificacion.Equals("*"))
                    throw new Exception("No es posible obtener el resumen de todos los terceros.");

                TerceroValores resumen = new TerceroValores();

                // obtiene tercero
                Tercero tercero = ObtenerTercero(numero_identificacion);

                if (tercero != null)
                {
                    DateTime fecha_actual = Cl_Fecha.GetFecha();

                    resumen.NumeroIdentificacion = tercero.NumeroIdentificacion;
                    resumen.CantidadCasos = ObtenerCantidad(numero_identificacion);

                    Producto _producto = new Producto();
                    Cl_FuncionesBDErp cl_funBDErp = new Cl_FuncionesBDErp(autenticacion);

                    resumen.FechaIngreso = tercero.FechaIngreso;
                    resumen.DiasAntiguedad = (int)Math.Floor((fecha_actual - resumen.FechaIngreso).TotalDays);
                    resumen.ValorTotalDevoluciones = ObtenerTotalDevoluciones(numero_identificacion);
                    resumen.ValorTotalCompras = ObtenerTotalCompras(numero_identificacion);
                    resumen.FrecuenciaCompra = ObtenerFrecuencia(numero_identificacion);


                    List<DateTime> ultima_fecha = ObtenerUltimaFecha(numero_identificacion);
                    if (ultima_fecha.Count > 0)
                    {
                        resumen.FechaUltimaCompra = ultima_fecha.FirstOrDefault();
                    }
                    else
                    {
                        resumen.FechaUltimaCompra = null;
                    }


                    if (resumen.FechaUltimaCompra.HasValue)
                    {
                        resumen.DiasUltimaCompra = (int)Math.Floor((fecha_actual - resumen.FechaUltimaCompra.Value).TotalDays);
                    }
                    else
                    {
                        resumen.DiasUltimaCompra = 0;
                    }
                    resumen.ValorCompraMaxima = ObtenerMontoMaximoComprado(numero_identificacion);
                    resumen.NumeroFacturas = ObtenerCantidadFacturas(numero_identificacion);
                    resumen.NumeroProductos = (from producto in ObtenerPorTercero(numero_identificacion) select _producto.Convertir(producto)).ToList().Count;
                    resumen.PromedioPorcentajeDescuento = ObtenerPromedioDescuento(numero_identificacion);
                    resumen.ValorCompraNeta = ObtenerVentasNetas(numero_identificacion);
                    resumen.NumeroCompras = cantidadVentas(numero_identificacion);
                    resumen.CupoAsignado = tercero.Cupo;

                    resumen.ValorTotalCartera = Convert.ToDecimal(cl_funBDErp.GetCarteraSaldo("*", 0, "0", numero_identificacion, "0", 1, 1));
                    resumen.CupoDisponible = resumen.CupoAsignado - Convert.ToDouble(resumen.ValorTotalCartera);
                    resumen.DiaMayor = Convert.ToInt32(cl_funBDErp.GetCarteraEdad(1, numero_identificacion));

                    // obtiene los pagos realizados por el tercero
                    List<TblDocPagos> pagos_tercero = HistorialPagos("*", "*", numero_identificacion, new DateTime(2000, 1, 1), Cl_Fecha.GetFecha(), 1);

                    if (pagos_tercero.Any())
                        resumen.ValorTotalPagos = pagos_tercero.Sum(_pago => (_pago.IntPago.HasValue) ? _pago.IntPago.Value : 0);

                    List<QrySaldosPuntos> saldo_puntos = ObtenerPuntos(numero_identificacion);
                    foreach (var item in saldo_puntos)
                    {
                        //inicial + periodo - redimidos - vencidos
                        resumen.PuntosDisponibles += Convert.ToInt32(item.saldoFinal);
                        resumen.PuntosRedimidos += Convert.ToInt32(item.IntPuntosRedimidos);
                        resumen.PuntosVencidos += Convert.ToInt32(item.IntPuntosvencidos);
                    }
                }

                return resumen;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion);
            }
        }

        //******* MÉTODO SERVICIOS WEB*******
        // Estos metodos son usados por ObtenerResumen
        // Api/Terceros/ObtenerResumen

        #region Métodos de ObtenerResumen
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la cantidad total de Casos por Tercero
        /// </summary>
        /// <param name="numero_identificacion">numero_identificacion</param>
        /// <returns>Total de Casos por Tercero</returns>
        public int ObtenerCantidad(string numero_identificacion)
        {
            try
            {
                int casos = (from eventos in context.TblEventos
                             where eventos.StrTercero.Equals(numero_identificacion)
                             select eventos.IntIdEvento).Count();

                return casos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el total en dinero de las devuluciones que a realizado el tercero para saber si es devolucion, 
        /// la transaccion debe ser factura y el tipo de transaccion debe entrada
        /// </summary>
        /// <param name="numero_identificacion">numero_identificacion</param>
        /// <returns>Total en dinero de las devulucione</returns>
        public decimal ObtenerTotalDevoluciones(string numero_identificacion)
        {
            try
            {
                decimal total_devoluciones = 0;
                var totales = (from transacciones in context.TblTransacciones
                               join documento in context.TblDocumentos on transacciones.IntIdTransaccion equals documento.IntTransaccion
                               where transacciones.IntFactura == 1 && transacciones.IntUtilidad == -1 && transacciones.IntTipoTransaccion == 1
                               && documento.StrTercero.Equals(numero_identificacion) && transacciones.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               select documento).GroupBy(x => x.IntEmpresa + x.IntTransaccion + x.IntDocumento).ToList();

                if (totales.Count() > 0)
                {
                    TblDocumentos tabla_documentos = new TblDocumentos();
                    total_devoluciones = totales.Sum(total => tabla_documentos.IntTotal);
                }
                return total_devoluciones;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el total de compras realizadas por el tercero
        /// </summary>
        /// <param name="numero_identificacion">numero_identificacion</param>
        /// <returns>Compras realizadas por el tercero</returns>
        public decimal ObtenerTotalCompras(string numero_identificacion)
        {
            try
            {
                decimal total_compra = 0;

                var total_compras = (from transaccion in context.TblTransacciones
                                     join documento in context.TblDocumentos on transaccion.IntIdTransaccion equals documento.IntTransaccion
                                     where transaccion.IntFactura == 1 && transaccion.IntUtilidad == 1
                                     && documento.StrTercero.Equals(numero_identificacion) && transaccion.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                     select documento).GroupBy(x => x.IntEmpresa + x.IntTransaccion + x.IntDocumento).ToList();

                if (total_compras.Count() > 0)
                {
                    TblDocumentos tabla_documentos = new TblDocumentos();
                    total_compra = total_compras.Sum(total => tabla_documentos.IntTotal);
                }

                return total_compra;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la frecuencia de compras por tercero en dias
        /// </summary>
        /// <param name="numero_identificacion">numero_identificacion</param>
        /// <returns>Frecuencia de compras por tercero en dias</returns>
        public int ObtenerFrecuencia(string numero_identificacion)
        {
            try
            {
                int promedioDias = 0;
                double numero_dias = 0;
                int numero_opcion_lista = 0;

                List<DateTime> listaFechas = (from transaccion in context.TblTransacciones
                                              join documentos in context.TblDocumentos on transaccion.IntIdTransaccion equals documentos.IntTransaccion
                                              where transaccion.IntFactura == 1 && documentos.StrTercero.Equals(numero_identificacion)
                                              && transaccion.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                              && documentos.DatFecha != null
                                              select documentos.DatFecha).AsEnumerable().Select(fecha => fecha.Date).Distinct().OrderByDescending(fecha => fecha).ToList();

                if (listaFechas.Count > 0)
                {
                    for (int i = 0; i <= (listaFechas.Count() - 1); i++)
                    {
                        if (numero_opcion_lista == (listaFechas.Count() - 1))
                        {
                            break;
                        }
                        else
                        {
                            DateTime fecha1 = listaFechas.ElementAt(i);
                            DateTime fecha2 = listaFechas.ElementAt(i + 1);
                            TimeSpan direfencia_tiempo = fecha1 - fecha2;
                            numero_dias += direfencia_tiempo.TotalDays;// Diferecia en dias.
                        }
                        numero_opcion_lista++;
                    }
                    promedioDias = (Convert.ToInt32(numero_dias / listaFechas.Count()));
                }
                return promedioDias;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la ultima fecha en que compro el Tercero 
        /// </summary>
        /// <param name="numero_identificacion">numero_identificacion</param>
        /// <returns>Ultima Fecha en que compro el Tercero </returns>
        public List<DateTime> ObtenerUltimaFecha(string numero_identificacion)
        {
            try
            {
                List<DateTime> listaFechas = (from transaccion in context.TblTransacciones
                                              join documento in context.TblDocumentos on transaccion.IntIdTransaccion equals documento.IntTransaccion
                                              where transaccion.IntFactura == 1 && documento.StrTercero.Equals(numero_identificacion)
                                              && transaccion.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                              && documento.DatFecha != null
                                              select documento.DatFecha).OrderByDescending(fecha => fecha).ToList();

                return listaFechas;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el monto maximo comprado por el Tercero 
        /// </summary>
        /// <param name="numero_identificacion">numero_identificacion</param>
        /// <returns>Monto maximo comprado</returns>
        public decimal ObtenerMontoMaximoComprado(string numero_identificacion)
        {
            try
            {
                decimal monto_maximo = 0;
                var monto_maximo_comprado = (from transaccion in context.TblTransacciones
                                             join documento in context.TblDocumentos on transaccion.IntIdTransaccion equals documento.IntTransaccion
                                             where transaccion.IntFactura == 1 && documento.StrTercero.Equals(numero_identificacion)
                                             && transaccion.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                             orderby documento.IntTotal descending
                                             select documento.IntTotal).ToList();


                if (monto_maximo_comprado.Count() > 0)
                {
                    monto_maximo = monto_maximo_comprado.FirstOrDefault();
                }
                return monto_maximo;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la cantidad de facturas del Tercero
        /// </summary>
        /// <param name="numero_identificacion">numero_identificacion</param>
        /// <returns>Cantidad de facturas del Tercero</returns>
        public int ObtenerCantidadFacturas(string numero_identificacion)
        {
            try
            {
                var facturas = (from transaccion in context.TblTransacciones
                                join documento in context.TblDocumentos on transaccion.IntIdTransaccion equals documento.IntTransaccion
                                where transaccion.IntFactura == 1 && transaccion.IntUtilidad == 1
                                && documento.StrTercero.Equals(numero_identificacion) && transaccion.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                select documento).GroupBy(x => x.IntEmpresa + x.IntTransaccion + x.IntDocumento).ToList();

                return facturas.Count();
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el Promedio de Descuento en Porcentaje
        /// </summary>
        /// <param name="numero_identificacion">numero_identificacion</param>
        /// <returns>Promedio de Descuento en Porcentaje</returns>
        public decimal ObtenerPromedioDescuento(string numero_identificacion)
        {
            try
            {
                decimal promedio = 0;
                decimal total_descuento = 0;
                decimal porcentaje = 0;

                List<TblDocumentos> documentos = (from tercero in context.TblTerceros
                                                  join documento in context.TblDocumentos on tercero.StrIdTercero equals documento.StrTercero
                                                  join transaccion in context.TblTransacciones on documento.IntTransaccion equals transaccion.IntIdTransaccion
                                                  where tercero.StrIdTercero.Equals(numero_identificacion) && documento.IntDDescuento > 0
                                                    && transaccion.IntFactura == 1 && transaccion.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                                  select documento).ToList();

                for (int i = 0; i < documentos.Count; i++)
                {
                    if (documentos[i].IntDDescuento > 0 && documentos[i].IntValor > 0)
                        porcentaje = (documentos[i].IntDDescuento / documentos[i].IntValor) * 100;
                    total_descuento += porcentaje;
                }

                if (total_descuento != 0)
                {
                    promedio = total_descuento / documentos.Count;
                }

                return promedio;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las ventas menos la devoluciones
        /// </summary>
        /// <param name="numero_identificacion">numero_identificacion</param>
        /// <returns>Ventas menos la devoluciones</returns>
        public decimal ObtenerVentasNetas(string numero_identificacion)
        {
            try
            {
                decimal total_compras = 0;
                decimal total_devoluciones = 0;
                decimal ventas_netas = 0;

                var devoluciones = (from transaccion in context.TblTransacciones
                                    join documento in context.TblDocumentos on transaccion.IntIdTransaccion equals
                                        documento.IntTransaccion
                                    join tercero in context.TblTerceros on documento.StrTercero equals tercero.StrIdTercero
                                    where tercero.StrIdTercero.Equals(numero_identificacion) && transaccion.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                          && transaccion.IntFactura == 1 && transaccion.IntTipoTransaccion == 1
                                          && transaccion.IntUtilidad == -1
                                    select documento).GroupBy(x => x.IntEmpresa + x.IntTransaccion + x.IntDocumento).ToList();

                if (devoluciones.Count > 0)
                {
                    TblDocumentos tabla_documentos = new TblDocumentos();
                    total_devoluciones = devoluciones.Sum(x => tabla_documentos.IntTotal);
                }

                var ventas = (from transaccion in context.TblTransacciones
                              join documento in context.TblDocumentos on transaccion.IntIdTransaccion equals documento.IntTransaccion
                              where documento.StrTercero.Equals(numero_identificacion) && transaccion.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                              && transaccion.IntFactura == 1 && transaccion.IntUtilidad == 1
                              select documento).GroupBy(x => x.IntEmpresa + x.IntTransaccion + x.IntDocumento).ToList();

                if (ventas.Count > 0)
                {
                    TblDocumentos tabla_documentos = new TblDocumentos();
                    total_compras = ventas.Sum(x => tabla_documentos.IntTotal);
                }

                ventas_netas = total_compras - total_devoluciones;
                return ventas_netas;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la cantidad de compras que ha realizado el tercero
        /// </summary>
        /// <param name="numero_identificacion">numero_identificacion</param>
        /// <returns>Cantidad de compras que ha realizado el tercero</returns>
        public int cantidadVentas(string numero_identificacion)
        {
            try
            {
                var numero_venta = (from transaccion in context.TblTransacciones
                                    join documento in context.TblDocumentos on transaccion.IntIdTransaccion equals documento.IntTransaccion
                                    where transaccion.IntFactura == 1 && documento.StrTercero.Equals(numero_identificacion)
                                    && transaccion.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                    select documento).GroupBy(x => x.IntEmpresa + x.IntTransaccion + x.IntDocumento).ToList();

                return numero_venta.Count;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los Productos adquiridos por Tercero
        /// </summary>
        /// <param name="numero_identificacion">numero_identificacion</param>
        /// <returns></returns>
        public List<TblProductos> ObtenerPorTercero(string numero_identificacion)
        {
            var datos = (from producto in context.TblProductos
                         join detalledoc in context.TblDetalleDocumentos on producto.StrIdProducto equals detalledoc.StrProducto
                         join documento in context.TblDocumentos on new { detalledoc.IntEmpresa, detalledoc.IntDocumento, detalledoc.IntTransaccion }
                         equals new { documento.IntEmpresa, documento.IntDocumento, documento.IntTransaccion }
                         join transaccion in context.TblTransacciones on documento.IntTransaccion equals transaccion.IntIdTransaccion
                         where documento.StrTercero.Equals(numero_identificacion) && transaccion.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && transaccion.IntFactura == 1
                         select producto).GroupBy(x => x.StrIdProducto).Select(g => g.FirstOrDefault()).ToList();

            return datos;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el historial de pagos
        /// </summary>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <param name="tercero">tercero"</param>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha inicial</param>
        /// <param name="tipo_pago">1: CXC - 2: CxP</param>
        /// <returns>Historial de Pagos</returns>
        public List<TblDocPagos> HistorialPagos(string codigo_transaccion, string numero_documento, string tercero, DateTime fecha_inicial, DateTime fecha_final, int tipo_pago)
        {
            try
            {
                int id_documento = -1;
                int.TryParse(numero_documento, out id_documento);

                DateTime fechaFinalAjustada = fecha_final.Date.AddDays(1);

                var doc_pago = (from pagos in context.TblDocPagos
                                join detalle_pago in context.TblDetallePagos on new { pagos.IntTipoRecibo, pagos.IntRecibo } equals new { detalle_pago.IntTipoRecibo, detalle_pago.IntRecibo }
                                join transaccion in context.TblTransacciones on detalle_pago.IntTipoRecibo equals transaccion.IntIdTransaccion
                                where (pagos.IntRecibo == id_documento || numero_documento.Equals("*"))
                                && (pagos.IntTipoRecibo.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                                && (detalle_pago.StrTercero.Equals(tercero) || tercero.Equals("*"))
                                && (pagos.DatFechaPago >= fecha_inicial.Date && pagos.DatFechaPago <= fechaFinalAjustada)
                                && (transaccion.IntTipoPago == tipo_pago)
                                orderby pagos.IntRecibo
                                select pagos);

                return doc_pago.Distinct().ToList();
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los puntos del tercero
        /// </summary>
        /// <param name="numero_identificacion">numero_identificacion</param>
        /// <returns>Puntos del tercero</returns>
        public List<QrySaldosPuntos> ObtenerPuntos(string numero_identificacion)
        {
            try
            {
                var saldo_puntos = (from puntos in context.QrySaldosPuntos
                                    where puntos.StrTercero.Equals(numero_identificacion)
                                    select puntos).ToList();

                return saldo_puntos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion);
            }
        }

        #endregion

        /// <summary>
        /// /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los Terceros para Móvil.     
        /// </summary>
        /// <param name="codigo_usuario">codigo_usuario</param>
        /// <param name="numero_identificacion">numero_identificacion</param>
        /// <param name="codigo_auxiliar">codigo_auxiliar</param>
        /// <param name="codigo_estado">codigo_estado</param>
        /// <param name="tipo_tercero">tipo_tercero</param>
        /// <param name="codigo_ciudad">codigo_ciudad</param>
        /// <param name="codigo_vendedor">codigo_vendedor</param>
        /// <param name="numero_registros">numero_registros</param>
        /// <param name="numero_pagina">numero_pagina</param>
        /// <param name="fecha_actualizacion">fecha_actualizacion</param>
        /// <param name="tercero_vinculado">tercero_vinculado</param>
        /// <returns>Terceros para Móvil</returns>
        public List<Tercero> ConsultarLista(string codigo_usuario, string numero_identificacion, string codigo_auxiliar, string codigo_estado, string tipo_tercero, string codigo_ciudad, string codigo_vendedor, int numero_registros, int numero_pagina, DateTime fecha_actualizacion, bool tercero_vinculado = true)
        {
            try
            {
                List<TblTerceros> terceros_movil = new List<TblTerceros>();

                if (!codigo_vendedor.Equals("*"))
                {
                    // obtiene los tipos de terceros asociados a un usuario o a su perfil
                    Ctrl_TiposTercero ctrl_TiposTerceros = new Ctrl_TiposTercero(autenticacion);
                    List<string> listaTipo = ctrl_TiposTerceros.ObtenerPorUsuario(codigo_usuario, Convert.ToString(autenticacion.App_Parametros.UsuarioCodigoEmpresa)).Select(x => x.Codigo).ToList();

                    // filtra los terceros de acuerdo con los tipos de terceros asociados al usuario y asignados al vendedor
                    if (listaTipo.Any())
                    {
                        string lista_tipos = Cl_Coleccion.ConvertirListToString(listaTipo, ",");

                        List<TblTerceros> temporales = ObtenerInfo(numero_identificacion, codigo_auxiliar, codigo_estado, lista_tipos, codigo_ciudad, codigo_vendedor, numero_registros, numero_pagina, fecha_actualizacion, tercero_vinculado);

                        if (temporales.Any())
                            terceros_movil.AddRange(temporales);

                        return TercerosRetorno(terceros_movil, codigo_vendedor);
                    }
                }
                else
                    terceros_movil = ObtenerInfo(numero_identificacion, codigo_auxiliar, codigo_estado, tipo_tercero, codigo_ciudad, codigo_vendedor, numero_registros, numero_pagina, fecha_actualizacion, tercero_vinculado);


                return TercerosRetorno(terceros_movil, codigo_vendedor);
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        ///  ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la Información de Terceros incluyendo paginación
        /// </summary>
        /// <param name="numero_identificacion">numero_identificacion</param>
        /// <param name="codigo_auxiliar">codigo_auxiliar</param>
        /// <param name="codigo_estado">codigo_estado</param>
        /// <param name="tipo_tercero">tipo_tercero</param>
        /// <param name="codigo_ciudad">codigo_ciudad</param>
        /// <param name="codigo_vendedor">codigo_vendedor</param>
        /// <param name="numero_registros">numero_registros</param>
        /// <param name="numero_pagina">numero_pagina</param>
        /// <param name="fecha_actualizacion">fecha_actualizacion</param>
        /// <param name="tercero_vinculado">tercero_vinculado</param>
        /// <returns>Información de Terceros</returns>
        public List<TblTerceros> ObtenerInfo(string numero_identificacion, string codigo_auxiliar, string codigo_estado, string tipo_tercero, string codigo_ciudad, string codigo_vendedor, int numero_registros, int numero_pagina, DateTime fecha_actualizacion, bool tercero_vinculado = true)
        {
            try
            {
                if (numero_pagina <= 0)
                    numero_pagina = 1;

                // si es negativo no retorna datos
                if (numero_registros < 0)
                    numero_registros = 0;

                //Calcula la cantidad de registros a omitir al inicio, según el # de la página.					
                int cantidad_omitidos = numero_pagina * numero_registros - numero_registros;

                char separador = ',';
                List<string> terceros = Cl_Coleccion.ConvertirLista(numero_identificacion, separador);
                List<string> tipos_tercero = Cl_Coleccion.ConvertirLista(tipo_tercero, separador);

                short id_estado = 0;
                short.TryParse(codigo_estado, out id_estado);

                List<TblTerceros> terceros_movil = (from tercero in context.TblTerceros
                                                    where
                                                    ((terceros.Contains(tercero.StrIdTercero) || numero_identificacion.Equals("*"))
                                                    && (tercero.IntIdentificacion.Equals(codigo_auxiliar) || codigo_auxiliar.Equals("*"))
                                                            && (tercero.IntTEstado == id_estado || codigo_estado.Equals("*"))
                                                    && (tipos_tercero.Contains(tercero.IntTipoTercero) || tipo_tercero.Equals("*"))
                                                    && (tercero.StrCiudad.Equals(codigo_ciudad) || codigo_ciudad.Equals("*"))
                                                    && (tercero.DatFechaAct >= fecha_actualizacion.Date || !tercero.DatFechaAct.HasValue)
                                                    && (tercero.StrVendedor.Equals(codigo_vendedor) || codigo_vendedor.Equals("*") || ((tercero_vinculado) ? tercero.TblVinculados.Where(_v => _v.StrVendedor.Equals(codigo_vendedor)).Any() : false)))
                                                    || (tercero.DatFechaActEstado >= fecha_actualizacion.Date)
                                                    select tercero).OrderBy(t => t.StrIdTercero).Skip(cantidad_omitidos).Take(numero_registros).ToList();

                return terceros_movil;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Retorna la lista de terceros que contengan vinculados
        /// </summary>
        /// <param name="lista_terceros">lista_terceros</param>
        /// <param name="codigo_vendedor">codigo_vendedor</param>
        /// <returns>Lista de terceros</returns>
        public List<Tercero> TercerosRetorno(List<TblTerceros> lista_terceros, string codigo_vendedor)
        {
            try
            {
                Ctrl_Vendedores ctrl_Vendedores = new Ctrl_Vendedores(autenticacion);
                Vendedor datos_vendedor = new Vendedor();

                if (!codigo_vendedor.Equals("*"))
                    datos_vendedor = ctrl_Vendedores.ObtenerVendedor(codigo_vendedor);

                List<Tercero> terceros_retorno = new List<Tercero>();

                foreach (TblTerceros item in lista_terceros)
                {
                    if (codigo_vendedor.Equals("*"))
                        datos_vendedor = ctrl_Vendedores.ObtenerVendedor(item.StrVendedor);
                    Tercero new_terceros = new Tercero();
                    Tercero datos_tercero = new_terceros.Convertir(item, true, "*", codigo_vendedor, "*", datos_vendedor);

                    if (datos_tercero.Vinculados != null && datos_tercero.Vinculados.Count > 0)
                        terceros_retorno.Add(datos_tercero);
                }

                return terceros_retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los Terceros actualizados apartir de una fecha especifica
        /// </summary>
        /// <param name="numero_registros">numero_registros</param>
        /// <param name="numero_pagina">numero_pagina</param>
        /// <param name="fecha_actualizacion">fecha_actualizacion</param>
        /// <returns>Terceros actualizados apartir de una Fecha especifica</returns>
        public List<Tercero> ObtenerActualizados(int numero_registros, int numero_pagina, DateTime fecha_actualizacion)
        {
            try
            {
                if (numero_pagina <= 0)
                    numero_pagina = 1;

                // si es negativo no retorna datos
                if (numero_registros < 0)
                    numero_registros = 0;

                //Calcula la cantidad de registros a omitir al inicio, según el # de la página.					
                int cantidad_omitidos = numero_pagina * numero_registros - numero_registros;


                List<TblTerceros> lista_terceros = (from tercero in context.TblTerceros
                                                    where (tercero.DatFechaActEstado >= fecha_actualizacion.Date)
                                                    || (tercero.DatFechaAct >= fecha_actualizacion.Date)
                                                    select tercero).OrderBy(t => t.StrIdTercero).Skip(cantidad_omitidos).Take(numero_registros).ToList();

                Ctrl_Vendedores ctrl_Vendedores = new Ctrl_Vendedores(autenticacion);
                List<Tercero> terceros_retorno = new List<Tercero>();

                foreach (TblTerceros item in lista_terceros)
                {
                    Tercero new_tercero = new Tercero();
                    Tercero tercero_tmp = new_tercero.Convertir(item, true, "*", "*", "*", ctrl_Vendedores.ObtenerVendedor(item.StrVendedor));

                    if (tercero_tmp.Vinculados != null && tercero_tmp.Vinculados.Count > 0)
                        terceros_retorno.Add(tercero_tmp);

                }

                return terceros_retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Valida la Existencia del Tercero
        /// </summary>
        /// <param name="terceroCodigo">terceroCodigo</param>
        /// <returns>Existencia del Tercero</returns>
        public bool ValidarExistenciaTercero(string terceroCodigo)
        {
            if (string.IsNullOrEmpty(terceroCodigo))
                throw new ApplicationException("No se encontró el código del tercero.");

            var tercero_validado = Consultar(terceroCodigo);

            if (tercero_validado != null && tercero_validado.IntTEstado == 1)
                return true;
            else
                throw new ApplicationException("El tercero no existe o no está activo.");
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Busqueda completa del tercero
        /// </summary>
        /// <param name="filtro_busqueda">filtro_busqueda</param>
        /// <returns>El tercero completo</returns>
        public TerceroCompleto ConvertirFiltroCompleto(string filtro_busqueda)
        {
            try
            {
                Ctrl_Vinculados ctrl_Vinculados = new Ctrl_Vinculados(autenticacion);

                var datos = (from item in context.TblTerceros
                             where (item.StrIdTercero.Equals(filtro_busqueda) || filtro_busqueda.Equals("*"))
                             select item)
                            .AsEnumerable()
                            .Select(item =>
                            {
                                TerceroCompleto objeto_servicios = new TerceroCompleto().ConvertirCompleto(item, true);

                                /*Se instancia la tabla TblVinculados para obtener las propiedades de vinculado para la consulta la consulta de los controladores en 
                                CompletarDatosObjetoTerceroVinculado donde se completan las propiedades faltantes de TerceroCompleto en objeto_servicios*/

                                TblVinculados consulta_tbl_objeto_vinculado = item.TblVinculados.FirstOrDefault();
                                TerceroVinculado property_aggregator = new TerceroVinculado().Convertir(consulta_tbl_objeto_vinculado);

                                List<TerceroVinculado> datos_faltantes_objeto_servicios = ctrl_Vinculados.CompletarDatosObjetoTerceroVinculado(property_aggregator);
                                objeto_servicios.Vinculados = datos_faltantes_objeto_servicios;

                                return objeto_servicios;

                            }).FirstOrDefault();

                return datos;

            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los datos del tercero por transaccion y documento
        /// </summary>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="transaccion">transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <returns>Datos del tercero por transaccion y documento</returns>
        public TblTerceros ConsultarPorDocumento(int codigo_empresa, string transaccion, int numero_documento)
        {
            try
            {
                var _tercero = (from tercero in context.TblTerceros
                                join documento in context.TblDocumentos on tercero.StrIdTercero equals documento.StrTercero
                                where documento.IntTransaccion.Equals(transaccion)
                                      && documento.IntDocumento == numero_documento
                                      && documento.IntEmpresa == codigo_empresa
                                select tercero).FirstOrDefault();

                return _tercero;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}
