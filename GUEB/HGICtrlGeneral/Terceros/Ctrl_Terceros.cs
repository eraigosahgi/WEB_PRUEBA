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

                    //Condiciones Comerciales
                    objeto_retorno.IntDescuento = objeto.IntDescuento;
                    objeto_retorno.IntPorGenDocAux = objeto.IntPorGenDocAux;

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
                objeto.IntPlazo = 0;
                objeto.IntDiasGracia = 0;
                objeto.IntDvC = 0;
                objeto.IntCupo = 0;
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
            }        }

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
        /// <returns>Tercero por código</returns>
        public List<TblTerceros> ConsultarPorCodigo(string codigo_tercero)
        {
            try
            {
                var resultado = (from item in context.TblTerceros
                                 where (item.StrIdTercero.Equals(codigo_tercero) || codigo_tercero.Equals("*"))
                                 select item);

                return resultado.ToList();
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
                                &&  (tercero.IntTEstado == new_codigo_estado || codigo_estado.Equals("*"))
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

        #endregion

    }
}
