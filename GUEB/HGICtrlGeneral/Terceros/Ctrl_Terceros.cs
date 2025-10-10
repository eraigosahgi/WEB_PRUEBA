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
using HGICtrlAdministrativo.Productos;
using HGICtrlGeneral.Localizacion;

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

        public LoadResult ObtenerGrid(DataSourceLoadOptions loadOptions, bool todos = false)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblTerceros, loadOptions);

                    if (todos && loadOptions.Skip == 0)
                    {
                        var todosItem = new
                        {
                            StrIdTercero = "*",
                            StrNombre = "Todos",
                            IdSeguridad = Guid.NewGuid(),
                        };

                        var tercerosList = (resultado.data as IEnumerable<object>)?.ToList() ?? new List<object>();
                        tercerosList.Insert(0, todosItem);

                        resultado.data = tercerosList;
                        resultado.totalCount = tercerosList.Count;

                    }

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

        public class ObjGenericoTercero
        {
            public string Codigo { get; set; }
            public string Descripcion { get; set; }
            public string Dato1 { get; set; }
            public Guid IdSeguridad { get; set; }
        }

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public object ConsultarControlGenerico()
        {
            context.Configuration.LazyLoadingEnabled = false;

            var datos = (from item in context.TblTerceros.AsNoTracking()
                         where item.IntTEstado == 1
                         select new ObjGenericoTercero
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
            
            var datos = (from item in context.TblTerceros
                         where item.StrIdTercero.Equals(identificacion) 
                         select item).FirstOrDefault();

            return datos;
        }

        public TblTerceros Consultar(Guid identificacion)
        {            
            var datos = (from item in context.TblTerceros
                         where item.IdSeguridad == identificacion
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


                objeto_retorno = Consultar(objeto.IdSeguridad);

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
                objeto.IntCupo = objeto.IntCupo != null ? objeto.IntCupo : 0;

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
        /// Insertar los terceros en la base de datos
        /// </summary>
        /// <param name="terceros">terceros</param>
        /// <returns>datos de los terceros creados</returns>
        public List<Tercero> Agregar(List<Tercero> terceros)
        {
            try
            {
                foreach (var item in terceros)
                {
                    try
                    {
                        // agrega el tercero
                        TblTerceros tmp_tercero = Agregar(item);
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;
                    }
                }

                return terceros;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Insertar el tercero en la base de datos
        /// </summary>
        /// <param name="tercero">datos del documento</param>
        /// <returns>datos del tercero creado</returns>
        public TblTerceros Agregar(Tercero tercero)
        {
            try
            {
                // valida que el objeto no contenga error
                Ctrl_Terceros new_tercero = new Ctrl_Terceros(autenticacion);

                if (tercero.Error != null)
                    return new_tercero.ConvertirWS(tercero);

                // valida los datos del tercero
                tercero = Validar(tercero, Crud.Insertar);

                // convertir el objeto a base de datos
                TblTerceros ter = new_tercero.ConvertirWS(tercero, false);

                // inserta el tercero en la base de datos
                var flag_datos = ter;
                this.Add(ter);

                return ter;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza los terceros en la base de datos
        /// </summary>
        /// <param name="terceros">terceros</param>
        /// <returns>Lista de terceros actualizados</returns>
        public List<Tercero> Actualizar(List<Tercero> terceros)
        {
            try
            {
                foreach (var item in terceros)
                {
                    try
                    {
                        // actualiza el encabezado del documento
                        TblTerceros tmp_tercero = Actualizar(item);
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_EDITAR, excepcion);
                        item.Error = error;
                    }
                }

                return terceros;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza el tercero en la base de datos
        /// </summary>
        /// <param name="tercero">tercero</param>
        /// <returns>Tercero actualizado</returns>
        public TblTerceros Actualizar(Tercero tercero)
        {
            try
            {
                // valida que el objeto no contenga error
                if (tercero.Error != null)
                    return ConvertirWS(tercero, false);

                // valida los datos del tercero
                tercero = Validar(tercero, Crud.Actualizar);

                // convertir el objeto a base de datos
                TblTerceros ter = ConvertirWS(tercero, false);

                // actualiza el tercero en la base de datos
                this.Edit(ter);

                return ter;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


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
                    tercero = ConvertirWS(respuesta, true);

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


                foreach (var item in _tercero)
                {
                    obj_vendedor = ctrl_Vendedores.ObtenerVendedor(item.StrVendedor);
                    lista_retorno.Add(ConvertirWS(item, true, "*", codigo_vendedor, "*", obj_vendedor));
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
                    datos_retorno = ConvertirWS(datos_tercero, tercero_completo);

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
                    resumen.NumeroProductos = ObtenerPorTercero(numero_identificacion).Count();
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
                                     select documento).GroupBy(x => new { x.IntEmpresa, x.IntTransaccion, x.IntDocumento }).ToList();

                if (total_compras.Count() > 0)
                {
                    total_compra = total_compras.Sum(grupo => grupo.Sum(doc => doc.IntTotal));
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
                                    select documento).GroupBy(x => new { x.IntEmpresa, x.IntTransaccion, x.IntDocumento }).ToList();

                if (devoluciones.Count > 0)
                {
                    total_devoluciones = devoluciones.Sum(grupo => grupo.Sum(doc => doc.IntTotal));
                }

                var ventas = (from transaccion in context.TblTransacciones
                              join documento in context.TblDocumentos on transaccion.IntIdTransaccion equals documento.IntTransaccion
                              where documento.StrTercero.Equals(numero_identificacion) && transaccion.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                              && transaccion.IntFactura == 1 && transaccion.IntUtilidad == 1
                              select documento).GroupBy(x => new { x.IntEmpresa, x.IntTransaccion, x.IntDocumento }).ToList();

                if (ventas.Count > 0)
                {
                    TblDocumentos tabla_documentos = new TblDocumentos();
                    total_compras = ventas.Sum(grupo => grupo.Sum(ven => ven.IntTotal));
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

                    Tercero datos_tercero = ConvertirWS(item, true, "*", codigo_vendedor, "*", datos_vendedor);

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
                    Tercero tercero_tmp = ConvertirWS(item, true, "*", "*", "*", ctrl_Vendedores.ObtenerVendedor(item.StrVendedor));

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

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el estado
        /// </summary>
        /// <param name="estado">estado</param>
        /// <returns>Estado</returns>
        TblEstados ConsultarEstado(short estado)
        {
            try
            {
                TblEstados datos = (from item in context.TblEstados
                                    where item.IntIdEstado == estado
                                    select item).FirstOrDefault();

                return datos;
            }

            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #region Validadores
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Validar la información del tercero 
        /// </summary>
        /// <param name="tercero">tercero</param>
        /// <param name="operacion">operacion</param>
        /// <returns>El objeto Validado</returns>
        public Tercero Validar(Tercero tercero, Crud operacion)
        {
            #region Validaciones
            ValidarObligatorios(tercero);

            // valida objeto recibido
            if (tercero == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "tercero", "Tercero"));

            // valida la existencia del tercero según sea para insertar o actualizar
            Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(autenticacion);
            if (operacion == Crud.Insertar && ctrl_Terceros.ValidarExistenciaTerceroSinEstado(tercero.NumeroIdentificacion))
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectExistError, "el tercero", tercero.NumeroIdentificacion));

            else if (operacion == Crud.Actualizar)
            {

                TblTerceros tercero_bd = ConsultarPorCodigo(tercero.NumeroIdentificacion);
                //valida la existencia del código del tercero
                if (tercero_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el tercero", tercero.NumeroIdentificacion));

                if (tercero_bd.IdSeguridad == null || tercero_bd.IdSeguridad == Guid.Empty)
                    tercero.IdSeguridad = Guid.NewGuid();

                tercero.FechaActualizacion = Cl_Fecha.GetFecha();
            }
            else
            {
                tercero.IdSeguridad = Guid.NewGuid();
            }

            //Calcula DV
            byte digito_verificacion = Cl_Generales.CalculoDv(tercero.NumeroIdentificacion);
            tercero.DigitoVerificacion = digito_verificacion;

            // valida la existencia del tipo de tercero
            Ctrl_TiposTercero _tercero_tipo = new Ctrl_TiposTercero(autenticacion);
            TblTiposTercero tbl_tipo_tercero = _tercero_tipo.ConsultarTipo(tercero.CodigoTipoTercero).FirstOrDefault();

            if (tbl_tipo_tercero == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "CodigoTipoTercero", tercero.CodigoTipoTercero));

            // valida la existencia de la ciudad
            Ctrl_Ciudades _ciudad = new Ctrl_Ciudades(autenticacion);

            TblCiudades tbl_ciudades = _ciudad.Consultar(tercero.CodigoCiudad);
            if (tbl_ciudades == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "CodigoCiudad", tercero.CodigoCiudad));

            // valida la existencia del sector
            Ctrl_Sectores _sector = new Ctrl_Sectores(autenticacion);
            TblSectores tbl_sector = _sector.Consultar(tercero.CodigoSector);

            if (tbl_sector == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "CodigoSector", tercero.CodigoSector));

            // valida la existencia del barrio
            Ctrl_Barrios _barrio = new Ctrl_Barrios(autenticacion);
            TblBarrios tbl_barrio = _barrio.Consultar(tercero.CodigoBarrio);

            if (tbl_barrio == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "CodigoBarrio", tercero.CodigoBarrio));

            // valida la existencia de la sucursal
            Ctrl_Sucursales _sucursal = new Ctrl_Sucursales(autenticacion);
            TblSucursales tbl_sucursales = _sucursal.Consultar(tercero.CodigoSucursal);

            if (tbl_sucursales == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "CodigoSucursal", tercero.CodigoSucursal));

            // valida la existencia del vendedor
            Ctrl_Vendedores _vendedor = new Ctrl_Vendedores(autenticacion);
            TblVendedores tbl_vendedor = _vendedor.ConsultarCodigo(tercero.CodigoVendedor).FirstOrDefault();

            if (tbl_vendedor == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "CodigoVendedor", tercero.CodigoVendedor));

            // valida el valor del tipo de cuenta (1:Corriente - 2:Ahorro)
            if (tercero.CodigoTipoCuentaBancaria < 0 || tercero.CodigoTipoCuentaBancaria > 2)
                throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el tipo de cuenta", tercero.CodigoTipoCuentaBancaria));

            // valida la existencia del estado
            ValidarExistenciaEstado(tercero.Estado);

            // valida la existencia de la causa de retiro
            Ctrl_Causas _causa = new Ctrl_Causas(autenticacion);
            Causa causa = _causa.ObtenerCausa(tercero.CodigoCausaRetiro);
            if (causa == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "CodigoCausaRetiro", tercero.CodigoCausaRetiro));

            // valida la existencia de la actividad económica
            Ctrl_ActividadesEconomicas _actividad = new Ctrl_ActividadesEconomicas(autenticacion);
            TblActividadEco tbl_actividad_eco = _actividad.Consultar(tercero.CodigoActividadEconomica);
            if (tbl_actividad_eco == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "CodigoActividadEconomica", tercero.CodigoActividadEconomica));

            // valida la existencia del representante legal
            Ctrl_Terceros _representante_legal = new Ctrl_Terceros(autenticacion);
            TblTerceros tbl_representante_legal = _representante_legal.Consultar(tercero.CodigoRepresentanteLegal);
            if (tbl_representante_legal == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "CodigoRepresentanteLegal", tercero.CodigoRepresentanteLegal));

            // valida la existencia del parámetro 1 del tercero
            Ctrl_Parametro1Terceros _parametro1 = new Ctrl_Parametro1Terceros(autenticacion);
            TblTerParametro1 tbl_prm1 = _parametro1.Obtener(tercero.CodigoParametro1).FirstOrDefault();
            if (tbl_prm1 == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "CodigoParametro1", tercero.CodigoParametro1));

            // valida la existencia del parámetro 2 del tercero         
            TblTerParametro1 tbl_prm2 = _parametro1.Obtener(tercero.CodigoParametro2).FirstOrDefault();
            if (tbl_prm2 == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "CodigoParametro2", tercero.CodigoParametro2));

            #endregion

            #region Validar dato cero en maestros
            // obtener los parámetros de configuración general
            Ctrl_Empresas _empresa = new Ctrl_Empresas(autenticacion);           
            General parametros_general = _empresa.ObtenerParametrosGeneral();

            // validar que el objeto no permita datos en cero
            if (parametros_general.IntPermiteDatoCero == 0)
                ValidarDatosCero(tercero);

            #endregion

            return tercero;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida la Existencia del Tercero con estado 1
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
        /// Valida la Existencia del Tercero
        /// </summary>
        /// <param name="terceroCodigo">terceroCodigo</param>
        /// <returns>Bool</returns>
        public bool ValidarExistenciaTerceroSinEstado(string terceroCodigo)
        {
            if (string.IsNullOrEmpty(terceroCodigo))
                throw new ApplicationException("No se encontró el código del tercero.");

            var tercero_validado = Consultar(terceroCodigo);

            if (tercero_validado != null)
                return true;

            else if (tercero_validado == null)
                return false;

            else
                throw new ApplicationException("El tercero no existe o no está activo.");
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida las propiedades de tercero
        /// </summary>
        /// <param name="tercero">tercero</param>
        /// <returns>Propiedades del tercero validadas</returns>
        public void ValidarObligatorios(Tercero tercero)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tercero.NumeroIdentificacion))
                    throw new ApplicationException("La propiedad NumeroIdentificacion debe tener un valor");

                if (string.IsNullOrWhiteSpace(tercero.Nombre))
                    throw new ApplicationException("La propiedad Nombre debe tener un valor");

                if (string.IsNullOrWhiteSpace(tercero.CodigoTipoTercero))
                    throw new ApplicationException("La propiedad CodigoTipoTercero debe tener un valor");

                if (string.IsNullOrWhiteSpace(tercero.CodigoCiudad))
                    throw new ApplicationException("La propiedad CodigoCiudad debe tener un valor");

                if (string.IsNullOrWhiteSpace(tercero.CodigoSector))
                    throw new ApplicationException("La propiedad CodigoSector debe tener un valor");

                if (string.IsNullOrWhiteSpace(tercero.CodigoBarrio))
                    throw new ApplicationException("La propiedad CodigoBarrio debe tener un valor");

                if (string.IsNullOrWhiteSpace(tercero.CodigoSucursal))
                    throw new ApplicationException("La propiedad CodigoSucursal debe tener un valor");

                if (string.IsNullOrWhiteSpace(tercero.CodigoVendedor))
                    throw new ApplicationException("La propiedad CodigoVendedor debe tener un valor");

                if (string.IsNullOrWhiteSpace(tercero.CodigoCausaRetiro))
                    throw new ApplicationException("La propiedad CodigoCausaRetiro debe tener un valor");

                if (string.IsNullOrWhiteSpace(tercero.CodigoActividadEconomica))
                    throw new ApplicationException("La propiedad CodigoActividadEconomica debe tener un valor");

                if (string.IsNullOrWhiteSpace(tercero.CodigoRepresentanteLegal))
                    throw new ApplicationException("La propiedad CodigoRepresentanteLegal debe tener un valor");

                if (string.IsNullOrWhiteSpace(tercero.CodigoParametro1))
                    throw new ApplicationException("La propiedad CodigoParametro1 debe tener un valor");

                if (string.IsNullOrWhiteSpace(tercero.CodigoParametro2))
                    throw new ApplicationException("La propiedad CodigoParametro2 debe tener un valor");
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida al existencia del estado
        /// </summary>
        /// <param name="estado">estado</param>
        /// <returns>Bool</returns>
        public bool ValidarExistenciaEstado(short estado)
        {
            if (estado <= 0)
                throw new ApplicationException("No se encontró el estado.");           

            var estado_validado = ConsultarEstado(estado);

            if (estado_validado != null)
                return true;
            else
                throw new ApplicationException("El estado no existe.");
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida los datos que no pueden estar con valor cero
        /// </summary>
        /// <param name="tercero">tercero</param>
        public void ValidarDatosCero(Tercero tercero)
        {
            if (tercero.CodigoTipoTercero.Equals("0"))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "tipo tercero", tercero.CodigoTipoTercero));

            if (tercero.CodigoCiudad.Equals("0"))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "ciudad", tercero.CodigoCiudad));

            if (tercero.CodigoBarrio.Equals("0"))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "barrio", tercero.CodigoBarrio));

            if (tercero.CodigoSector.Equals("0"))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "sector", tercero.CodigoSector));

            if (tercero.CodigoVendedor.Equals("0"))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "vendedor", tercero.CodigoVendedor));

            if (tercero.CodigoEntidadBancaria.Equals("0"))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "entidad bancaria", tercero.CodigoEntidadBancaria));

            if (tercero.Estado.Equals("0"))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "estado", tercero.Estado));

            if (tercero.CodigoCausaRetiro.Equals("0"))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "causa de retiro", tercero.CodigoCausaRetiro));

            if (tercero.CodigoParametro1.Equals("0"))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "parámetro 1", tercero.CodigoParametro1));

            if (tercero.CodigoParametro2.Equals("0"))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "parámetro 2", tercero.CodigoParametro2));
        }

        #endregion

        #region Convertir
        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblTerceros">objeto de base de datos</param>
        /// <param name="objeto_bd" type="bool">objeto de base de datos</param>
        /// <returns type="Tercero">objeto de servicios</returns>
        public Tercero ConvertirWS(TblTerceros objeto_bd, bool objeto_completo = false, string codigo_vinculado = "*", string codigo_vendedor_vinculado = "*", string codigo_ciudad_vinculado = "*", Vendedor obj_vendedor = null)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Terceros", "TblTerceros"));

                Tercero retorno = new Tercero();
                Ctrl_Vinculados tercero_vinculado = new Ctrl_Vinculados(autenticacion);

                retorno.NumeroIdentificacion = objeto_bd.StrIdTercero.FormatString();
                retorno.Nombre = objeto_bd.StrNombre.FormatString();
                retorno.TipoIdentificacion = objeto_bd.StrTipoId.FormatString();
                retorno.CodigoAuxiliar = objeto_bd.IntIdentificacion.FormatString();
                retorno.DigitoVerificacion = (objeto_bd.IntDv.HasValue) ? objeto_bd.IntDv.Value : (short)0;
                retorno.Apellido1 = objeto_bd.StrApellido1.FormatString();
                retorno.Apellido2 = objeto_bd.StrApellido2.FormatString();
                retorno.Nombre1 = objeto_bd.StrNombre1.FormatString();
                retorno.Nombre2 = objeto_bd.StrNombre2.FormatString();
                retorno.NombreComercial = objeto_bd.StrNombreComercial.FormatString();
                retorno.Direccion = objeto_bd.StrDireccion.FormatString();
                retorno.DireccionAlterna = objeto_bd.StrDireccion2.FormatString();
                retorno.Telefono = objeto_bd.StrTelefono.FormatString();
                retorno.Celular = objeto_bd.StrCelular.FormatString();
                retorno.Fax = objeto_bd.StrFax.FormatString();
                retorno.CodigoTipoTercero = objeto_bd.IntTipoTercero.FormatString();
                retorno.Plazo = (objeto_bd.IntPlazo.HasValue) ? objeto_bd.IntPlazo.Value : (short)0;
                retorno.CodigoVendedor = objeto_bd.StrVendedor.FormatString();
                retorno.CodigoCiudad = objeto_bd.StrCiudad.FormatString();
                retorno.CodigoBarrio = objeto_bd.StrBarrio.FormatString();
                retorno.CodigoSector = objeto_bd.StrSector.FormatString();
                retorno.CodigoActividadEconomica = objeto_bd.StrActividadEco.FormatString();
                retorno.CodigoTipoPersona = objeto_bd.IntTipoPersona;
                retorno.CodigoRegimenTributario = objeto_bd.IntRegimen;
                retorno.Responsabilidad05 = objeto_bd.IntResp05;
                retorno.Responsabilidad07 = objeto_bd.IntResp07;
                retorno.Responsabilidad09 = objeto_bd.IntResp09;
                retorno.Responsabilidad35 = objeto_bd.IntResp35;
                retorno.AutoRetenedor = (objeto_bd.IntAutoRetenedor.HasValue) ? objeto_bd.IntAutoRetenedor.Value : (short)0;
                retorno.RepresentanteLegal = objeto_bd.StrRepLegal.FormatString();
                retorno.ContactoComercial = objeto_bd.StrContactoComercal.FormatString();
                retorno.ContactoCartera = objeto_bd.StrContactoCartera.FormatString();
                retorno.Email = objeto_bd.StrMail.FormatString();
                retorno.PaginaWeb = objeto_bd.StrWeb.FormatString();
                retorno.Cupo = (objeto_bd.IntCupo.HasValue) ? objeto_bd.IntCupo.Value : 0;
                retorno.Descuento = objeto_bd.IntDescuento;
                retorno.Contacto1 = objeto_bd.StrContactoTecnico1.FormatString();
                retorno.Contacto2 = objeto_bd.StrContactoTecnico2.FormatString();
                retorno.Estado = (objeto_bd.IntTEstado.HasValue) ? objeto_bd.IntTEstado.Value : (short)0;
                retorno.FechaIngreso = (objeto_bd.DatFechaIngreso.HasValue) ? objeto_bd.DatFechaIngreso.Value : new DateTime();
                retorno.FechaUltimaNegociacion = (objeto_bd.DatFechaUNegocio.HasValue) ? objeto_bd.DatFechaUNegocio.Value : new DateTime();
                retorno.ManejaBaseRteFte = (objeto_bd.IntNoManejaBases.HasValue) ? objeto_bd.IntNoManejaBases.Value : (short)0;
                retorno.ManejaBaseRteIva = (objeto_bd.IntNoManejaBasesReteIva.HasValue) ? objeto_bd.IntNoManejaBasesReteIva.Value : (short)0;
                retorno.CodigoTipoCuentaBancaria = (objeto_bd.IntTipoCuenta.HasValue) ? objeto_bd.IntTipoCuenta.Value : (short)0;
                retorno.NumeroCuentaBancaria = objeto_bd.StrCuenta.FormatString();
                retorno.CodigoEntidadBancaria = objeto_bd.StrEntidad.FormatString();
                retorno.ManejaRteIca = (objeto_bd.IntRetenedorIca.HasValue) ? objeto_bd.IntRetenedorIca.Value : (short)0;
                retorno.CodigoParametro1 = objeto_bd.StrParametro1.FormatString();
                retorno.CodigoParametro2 = objeto_bd.StrParametro2.FormatString();
                retorno.Puntos = objeto_bd.InTPuntos;
                retorno.Marcado = (objeto_bd.IntMarcado.HasValue) ? objeto_bd.IntMarcado.Value : (short)0;
                retorno.DatoN1 = objeto_bd.IntDato1;
                retorno.DatoN2 = objeto_bd.IntDato2;
                retorno.DatoTexto0 = objeto_bd.StrDato0.FormatString();
                retorno.DatoTexto1 = objeto_bd.StrDato1.FormatString();
                retorno.DatoTexto2 = objeto_bd.StrDato2.FormatString();
                retorno.DatoTexto3 = objeto_bd.StrDato3.FormatString();
                retorno.DatoTexto4 = objeto_bd.StrDato4.FormatString();
                retorno.DatoTexto5 = objeto_bd.StrDato5.FormatString();
                retorno.DatoTexto6 = objeto_bd.StrDato6.FormatString();
                retorno.DatoTexto7 = objeto_bd.StrDato7.FormatString();
                retorno.ActualizaNombre = (objeto_bd.IntActualizaNombre.HasValue) ? objeto_bd.IntActualizaNombre.Value : (short)0;
                retorno.CodigoRepresentanteLegal = objeto_bd.StrRepresentante.FormatString();
                retorno.CodigoEan = objeto_bd.StrEan.FormatString();
                retorno.Observaciones = objeto_bd.StrOtrosDatos.FormatString();
                retorno.IdSeguridad = (objeto_bd.IdSeguridad != null) ? objeto_bd.IdSeguridad : Guid.Empty;
                retorno.FechaCambioEstado = objeto_bd.DatFechaActEstado;

                retorno.CodigoPostal = (objeto_bd.StrCodPostal != null) ? objeto_bd.StrCodPostal : string.Empty;
                retorno.EmailFacturaElectronica = (objeto_bd.StrMailFE != null) ? objeto_bd.StrMailFE : string.Empty;

                if (objeto_bd.TblCiudades != null)
                    retorno.DescripcionCiudad = objeto_bd.TblCiudades.StrDescripcion.FormatString();

                retorno.FechaRetiro = objeto_bd.DatFechaRetiro;
                retorno.CodigoCausaRetiro = objeto_bd.StrCausaRetiro.FormatString();
                retorno.FechaActualizacion = objeto_bd.DatFechaAct;
                retorno.CategoriaPuntos = objeto_bd.StrCategoriaPuntos.FormatString();
                retorno.DescuentoAuxiliar = objeto_bd.IntPorGenDocAux;
                retorno.ContratoEstabilidad = (objeto_bd.IntContratoEstabilidad.HasValue) ? objeto_bd.IntContratoEstabilidad.Value : (short)0;
                retorno.GranContribuyente = (objeto_bd.IntGranContribuyente.HasValue) ? objeto_bd.IntGranContribuyente.Value : (short)0;

                if (!codigo_vendedor_vinculado.Equals("*") && obj_vendedor != null && obj_vendedor.Dato1.Equals("*"))
                    codigo_vendedor_vinculado = "*";

                if (objeto_bd.TblVinculados.Any() && objeto_completo == true)
                {
                    // filtro para los vinculados del tercero
                    if (!codigo_vinculado.Equals("*") || !codigo_ciudad_vinculado.Equals("*") || !codigo_vendedor_vinculado.Equals("*"))
                    {
                        List<TblVinculados> vinculados_filtro = objeto_bd.TblVinculados.Where(_filtro =>
                        (_filtro.IntIdVinculado.Equals(codigo_vinculado) || codigo_vinculado.Equals("*") || codigo_vinculado.Equals("0"))
                        && (_filtro.StrVendedor.Equals(codigo_vendedor_vinculado) || _filtro.StrVendedor.Equals("0") || codigo_vendedor_vinculado.Equals("*") || codigo_vendedor_vinculado.Equals("0"))
                        && (_filtro.StrZona.Equals(codigo_ciudad_vinculado) || codigo_ciudad_vinculado.Equals("*") || codigo_ciudad_vinculado.Equals("0"))).ToList();

                        retorno.Vinculados = (from vinculado in vinculados_filtro select tercero_vinculado.Convertir(vinculado)).ToList();
                    }
                    else
                        // carga todos los vinculados del tercero sin filtro
                        retorno.Vinculados = (from vinculado in objeto_bd.TblVinculados select tercero_vinculado.Convertir(vinculado)).ToList();
                }

                // convierte los precios del tercero
                if (objeto_bd.TblProductosTercero != null && objeto_bd.TblProductosTercero.Any() && objeto_completo == true)
                {
                    retorno.ProductosPrecios = (from prod in objeto_bd.TblProductosTercero select TerceroProducto.Convertir(prod)).ToList();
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
        /// <param name="objeto_ws" type="Tercero">objeto de servicios</param>
        /// <returns type="TblTerceros">objeto de base de datos</returns>
        public TblTerceros ConvertirWS(Tercero objeto_ws, bool objeto_completo = false)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Tercero", "Tercero"));

                //objeto_ws.Validar();

                TblTerceros retorno = new TblTerceros();

                retorno.StrIdTercero = objeto_ws.NumeroIdentificacion.FormatString();
                retorno.StrNombre = objeto_ws.Nombre.FormatString();
                retorno.StrTipoId = objeto_ws.TipoIdentificacion.FormatString();
                retorno.IntIdentificacion = objeto_ws.CodigoAuxiliar.FormatString();
                retorno.IntDv = objeto_ws.DigitoVerificacion;
                retorno.StrApellido1 = objeto_ws.Apellido1.FormatString();
                retorno.StrApellido2 = objeto_ws.Apellido2.FormatString();
                retorno.StrNombre1 = objeto_ws.Nombre1.FormatString();
                retorno.StrNombre2 = objeto_ws.Nombre2.FormatString();
                retorno.StrNombreComercial = objeto_ws.NombreComercial.FormatString();
                retorno.StrDireccion = objeto_ws.Direccion.FormatString();
                retorno.StrDireccion2 = objeto_ws.DireccionAlterna.FormatString();
                retorno.StrTelefono = objeto_ws.Telefono.FormatString();
                retorno.StrCelular = objeto_ws.Celular.FormatString();
                retorno.StrFax = objeto_ws.Fax.FormatString();
                retorno.IntTipoTercero = objeto_ws.CodigoTipoTercero.FormatString();
                retorno.IntPlazo = objeto_ws.Plazo;
                retorno.StrVendedor = objeto_ws.CodigoVendedor.FormatString();
                retorno.StrCiudad = objeto_ws.CodigoCiudad.FormatString();
                retorno.StrBarrio = objeto_ws.CodigoBarrio.FormatString();
                retorno.StrSector = objeto_ws.CodigoSector.FormatString();
                retorno.StrSucursal = objeto_ws.CodigoSucursal.FormatString();
                retorno.StrActividadEco = objeto_ws.CodigoActividadEconomica.FormatString();
                retorno.IntTipoPersona = objeto_ws.CodigoTipoPersona;
                retorno.IntRegimen = objeto_ws.CodigoRegimenTributario;
                retorno.IntResp05 = objeto_ws.Responsabilidad05;
                retorno.IntResp07 = objeto_ws.Responsabilidad07;
                retorno.IntResp09 = objeto_ws.Responsabilidad09;
                retorno.IntResp35 = objeto_ws.Responsabilidad35;
                retorno.IntAutoRetenedor = objeto_ws.AutoRetenedor;
                retorno.StrRepLegal = objeto_ws.RepresentanteLegal.FormatString();
                retorno.StrContactoComercal = objeto_ws.ContactoComercial.FormatString();
                retorno.StrContactoCartera = objeto_ws.ContactoCartera.FormatString();
                retorno.StrMail = objeto_ws.Email.FormatString();
                retorno.StrWeb = objeto_ws.PaginaWeb.FormatString();
                retorno.IntCupo = objeto_ws.Cupo;
                retorno.IntDescuento = objeto_ws.Descuento;
                retorno.StrContactoTecnico1 = objeto_ws.Contacto1.FormatString();
                retorno.StrContactoTecnico2 = objeto_ws.Contacto2.FormatString();
                retorno.IntTEstado = objeto_ws.Estado;
                retorno.DatFechaIngreso = objeto_ws.FechaIngreso;
                retorno.DatFechaUNegocio = objeto_ws.FechaUltimaNegociacion;
                retorno.IntNoManejaBases = objeto_ws.ManejaBaseRteFte;
                retorno.IntNoManejaBasesReteIva = objeto_ws.ManejaBaseRteIva;
                retorno.IntTipoCuenta = objeto_ws.CodigoTipoCuentaBancaria;
                retorno.StrCuenta = objeto_ws.NumeroCuentaBancaria.FormatString();
                retorno.StrEntidad = objeto_ws.CodigoEntidadBancaria.FormatString();
                retorno.IntRetenedorIca = objeto_ws.ManejaRteIca;
                retorno.StrParametro1 = objeto_ws.CodigoParametro1.FormatString();
                retorno.StrParametro2 = objeto_ws.CodigoParametro2.FormatString();
                retorno.InTPuntos = objeto_ws.Puntos;
                retorno.IntMarcado = objeto_ws.Marcado;
                retorno.IntDato1 = objeto_ws.DatoN1;
                retorno.IntDato2 = objeto_ws.DatoN2;
                retorno.StrDato0 = objeto_ws.DatoTexto0.FormatString();
                retorno.StrDato1 = objeto_ws.DatoTexto1.FormatString();
                retorno.StrDato2 = objeto_ws.DatoTexto2.FormatString();
                retorno.StrDato3 = objeto_ws.DatoTexto3.FormatString();
                retorno.StrDato4 = objeto_ws.DatoTexto4.FormatString();
                retorno.StrDato5 = objeto_ws.DatoTexto5.FormatString();
                retorno.StrDato6 = objeto_ws.DatoTexto6.FormatString();
                retorno.StrDato7 = objeto_ws.DatoTexto7.FormatString();
                retorno.IntActualizaNombre = objeto_ws.ActualizaNombre;
                retorno.StrRepresentante = objeto_ws.CodigoRepresentanteLegal.FormatString();
                retorno.StrEan = objeto_ws.CodigoEan.FormatString();
                retorno.DatFechaRetiro = objeto_ws.FechaRetiro;
                retorno.StrCausaRetiro = objeto_ws.CodigoCausaRetiro.FormatString();
                retorno.DatFechaAct = objeto_ws.FechaActualizacion;
                retorno.StrOtrosDatos = objeto_ws.Observaciones.FormatString();
                retorno.StrCategoriaPuntos = (string.IsNullOrEmpty(objeto_ws.CategoriaPuntos)) ? (objeto_ws.CategoriaPuntos) : "0";
                retorno.IntPorGenDocAux = objeto_ws.DescuentoAuxiliar;
                retorno.StrProvTecnologico = (!string.IsNullOrEmpty(objeto_ws.ProveedorTecnologico)) ? (objeto_ws.ProveedorTecnologico) : "0";
                retorno.IdSeguridad = objeto_ws.IdSeguridad;
                retorno.DatFechaActEstado = objeto_ws.FechaCambioEstado;
                retorno.IntContratoEstabilidad = (objeto_ws.ContratoEstabilidad != null) ? objeto_ws.ContratoEstabilidad : (short)0;

                retorno.StrCodPostal = (!string.IsNullOrEmpty(objeto_ws.CodigoPostal)) ? objeto_ws.CodigoPostal : string.Empty;
                retorno.StrMailFE = (!string.IsNullOrEmpty(objeto_ws.EmailFacturaElectronica)) ? objeto_ws.EmailFacturaElectronica : string.Empty;
                retorno.IntGranContribuyente = (objeto_ws.GranContribuyente != null) ? objeto_ws.GranContribuyente : (short)0;

                Ctrl_Vinculados ctrl_Vinculados = new Ctrl_Vinculados(autenticacion);

                if (objeto_ws.Vinculados != null && objeto_ws.Vinculados.Count() > 0)
                {
                    foreach (var vinculado in objeto_ws.Vinculados)
                    {
                        var convertido = ctrl_Vinculados.Convertir(vinculado);
                        retorno.TblVinculados.Add(convertido);
                    }
                }

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="_objeto">_objeto</param>
        /// <returns>objeto de servicios</returns>
        public TerceroCompleto ConvertirCompleto(TblTerceros _objeto, bool objeto_completo = false, string codigo_vinculado = "*", string codigo_vendedor_vinculado = "*", string codigo_ciudad_vinculado = "*")
        {
            try
            {
                if (_objeto == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "_objeto", "TblTerceros"));

                TerceroCompleto retorno = new TerceroCompleto();

                retorno.NumeroIdentificacion = _objeto.StrIdTercero;
                retorno.Nombre = _objeto.StrNombre;
                retorno.TipoIdentificacion = _objeto.StrTipoId;
                retorno.CodigoAuxiliar = _objeto.IntIdentificacion;
                retorno.DigitoVerificacion = (_objeto.IntDv.HasValue) ? _objeto.IntDv.Value : (short)0;
                retorno.Apellido1 = _objeto.StrApellido1;
                retorno.Apellido2 = _objeto.StrApellido2;
                retorno.Nombre1 = _objeto.StrNombre1;
                retorno.Nombre2 = _objeto.StrNombre2;
                retorno.NombreComercial = _objeto.StrNombreComercial;
                retorno.Direccion = _objeto.StrDireccion;
                retorno.DireccionAlterna = _objeto.StrDireccion2;
                retorno.Telefono = _objeto.StrTelefono;
                retorno.Celular = _objeto.StrCelular;
                retorno.Fax = _objeto.StrFax;
                retorno.CodigoTipoTercero = _objeto.IntTipoTercero;
                retorno.Plazo = (_objeto.IntPlazo.HasValue) ? _objeto.IntPlazo.Value : (short)0;
                retorno.CodigoVendedor = _objeto.StrVendedor;
                retorno.CodigoCiudad = _objeto.StrCiudad;
                retorno.DescripcionCiudad = _objeto.TblCiudades.StrDescripcion;
                retorno.CodigoBarrio = _objeto.StrBarrio;
                retorno.CodigoSector = _objeto.StrSector;
                retorno.CodigoSucursal = _objeto.StrSucursal;
                retorno.CodigoActividadEconomica = _objeto.StrActividadEco;
                retorno.CodigoTipoPersona = _objeto.IntTipoPersona;
                retorno.CodigoRegimenTributario = _objeto.IntRegimen;
                retorno.Responsabilidad05 = _objeto.IntResp05;
                retorno.Responsabilidad07 = _objeto.IntResp07;
                retorno.Responsabilidad09 = _objeto.IntResp09;
                retorno.Responsabilidad35 = _objeto.IntResp35;
                retorno.AutoRetenedor = (_objeto.IntAutoRetenedor.HasValue) ? _objeto.IntAutoRetenedor.Value : (short)0;
                retorno.RepresentanteLegal = _objeto.StrRepLegal;
                retorno.ContactoComercial = _objeto.StrContactoComercal;
                retorno.ContactoCartera = _objeto.StrContactoCartera;
                retorno.Email = _objeto.StrMail;
                retorno.PaginaWeb = _objeto.StrWeb;
                retorno.Cupo = (_objeto.IntCupo.HasValue) ? _objeto.IntCupo.Value : 0;
                retorno.Descuento = _objeto.IntDescuento;
                retorno.Contacto1 = _objeto.StrContactoTecnico1;
                retorno.Contacto2 = _objeto.StrContactoTecnico2;
                retorno.Estado = (_objeto.IntTEstado.HasValue) ? _objeto.IntTEstado.Value : (short)0;
                retorno.FechaIngreso = (_objeto.DatFechaIngreso.HasValue) ? _objeto.DatFechaIngreso.Value : new DateTime();
                retorno.FechaUltimaNegociacion = (_objeto.DatFechaUNegocio.HasValue) ? _objeto.DatFechaUNegocio.Value : new DateTime();
                retorno.ManejaBaseRteFte = (_objeto.IntNoManejaBases.HasValue) ? _objeto.IntNoManejaBases.Value : (short)0;
                retorno.ManejaBaseRteIva = (_objeto.IntNoManejaBasesReteIva.HasValue) ? _objeto.IntNoManejaBasesReteIva.Value : (short)0;
                retorno.CodigoTipoCuentaBancaria = (_objeto.IntTipoCuenta.HasValue) ? _objeto.IntTipoCuenta.Value : (short)0;
                retorno.NumeroCuentaBancaria = _objeto.StrCuenta;
                retorno.CodigoEntidadBancaria = _objeto.StrEntidad;
                retorno.ManejaRteIca = (_objeto.IntRetenedorIca.HasValue) ? _objeto.IntRetenedorIca.Value : (short)0;
                retorno.CodigoParametro1 = _objeto.StrParametro1;
                retorno.CodigoParametro2 = _objeto.StrParametro2;
                retorno.Puntos = _objeto.InTPuntos;
                retorno.Marcado = (_objeto.IntMarcado.HasValue) ? _objeto.IntMarcado.Value : (short)0;
                retorno.DatoN1 = _objeto.IntDato1;
                retorno.DatoN2 = _objeto.IntDato2;
                retorno.DatoTexto0 = _objeto.StrDato0;
                retorno.DatoTexto1 = _objeto.StrDato1;
                retorno.DatoTexto2 = _objeto.StrDato2;
                retorno.DatoTexto3 = _objeto.StrDato3;
                retorno.DatoTexto4 = _objeto.StrDato4;
                retorno.DatoTexto5 = _objeto.StrDato5;
                retorno.DatoTexto6 = _objeto.StrDato6;
                retorno.DatoTexto7 = _objeto.StrDato7;
                retorno.ActualizaNombre = (_objeto.IntActualizaNombre.HasValue) ? _objeto.IntActualizaNombre.Value : (short)0;
                retorno.CodigoRepresentanteLegal = _objeto.StrRepresentante;
                retorno.CodigoEan = _objeto.StrEan;
                retorno.Observaciones = _objeto.StrOtrosDatos;
                retorno.DescuentoAuxiliar = _objeto.IntPorGenDocAux;

                retorno.FechaRetiro = _objeto.DatFechaRetiro;
                retorno.CodigoCausaRetiro = _objeto.StrCausaRetiro;
                retorno.FechaActualizacion = _objeto.DatFechaAct;
                retorno.CategoriaPuntos = _objeto.StrCategoriaPuntos;

                retorno.CodigoPostal = (_objeto.StrCodPostal != null) ? _objeto.StrCodPostal : string.Empty;
                retorno.EmailFacturaElectronica = (_objeto.StrMailFE != null) ? _objeto.StrMailFE : string.Empty;
                retorno.ContratoEstabilidad = (_objeto.IntContratoEstabilidad.HasValue) ? _objeto.IntContratoEstabilidad.Value : (short)0;

                if (_objeto.TblVinculados.Any() && objeto_completo == true)
                {
                    Ctrl_Vinculados ctrl_Vinculados = new Ctrl_Vinculados(autenticacion);

                    // filtro para los vinculados del tercero
                    if (!codigo_vinculado.Equals("*") || !codigo_ciudad_vinculado.Equals("*") || !codigo_vendedor_vinculado.Equals("*"))
                    {
                        List<TblVinculados> vinculados_filtro = _objeto.TblVinculados.Where(_filtro => (_filtro.IntIdVinculado.Equals(codigo_vinculado) || codigo_vinculado.Equals("*") || codigo_vinculado.Equals("0")) && (_filtro.StrVendedor.Equals(codigo_vendedor_vinculado) || codigo_vendedor_vinculado.Equals("*") || codigo_vendedor_vinculado.Equals("0")) && (_filtro.StrZona.Equals(codigo_ciudad_vinculado) || codigo_ciudad_vinculado.Equals("*") || codigo_ciudad_vinculado.Equals("0"))).ToList();

                        retorno.Vinculados = (from vinculado in vinculados_filtro select ctrl_Vinculados.ConvertirWS(vinculado)).ToList();
                    }
                    else
                        // carga todos los vinculados del tercero sin filtro
                        retorno.Vinculados = (from vinculado in _objeto.TblVinculados select ctrl_Vinculados.ConvertirWS(vinculado)).ToList();
                }

                if (_objeto.TblContactos.Any() && objeto_completo == true)
                {
                    // carga todos los vinculados del tercero sin filtro 
                    TerceroContacto contact = new TerceroContacto();
                    retorno.Contactos = (from contacto in _objeto.TblContactos select contact.Convertir(contacto)).ToList();
                }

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
