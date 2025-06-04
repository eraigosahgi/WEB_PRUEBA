using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.HGIServiciosWeb.Objetos.Utilitarios;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Utilitarios
{
    public class Ctrl_Aplicativos : BaseObject<TblAplicativos>
    {
        #region Constructores 

        public Ctrl_Aplicativos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Servicios web 

        ///// <summary>
        ///// ******* MÉTODO SERVICIOS WEB *******
        ///// Obtiene todas las Licencias de los Aplicativo 
        ///// </summary>
        ///// <param name="tercero">tercero</param>
        ///// <param name="aplicativo">aplicativo</param>
        ///// <returns>las Licencias de los Aplicativos.</returns>
        public List<TblAplicativos> ConsultarLista(string tercero, string aplicativo)
        {
            List<TblAplicativos> aplicaciones = (from aplicacion in context.TblAplicativos
                                                        where (aplicacion.IntAplicativo.Equals(aplicativo) || aplicativo.Equals("*"))
                                                           && (aplicacion.StrTercero.Equals(tercero) || tercero.Equals("*"))
                                                        select aplicacion).ToList();
            return aplicaciones;
        }

        ///// <summary>
        ///// ******* MÉTODO SERVICIOS WEB *******
        ///// Obtiene todos las Licencias que se encuentran Vigentes con el objeto convertido para agregar las propiedades
        ///// que se necesitan de en AplicacionesDetallada y no puede ser agregadas en el objeto
        ///// debido a que en ellos no se pueden agregar métodos de controlador.
        ///// </summary>
        ///// <param name="aplicacionDetallada">aplicacionDetallada</param>
        ///// <param name="strTercero">strTercero</param>
        ///// <returns>>Objeto completo de AplicacionesDetallada y tidas las Licencias de los Aplicativos vigentes</returns>
        public List<TblAplicativos> ObtenerAplicativosVigentes(string tercero, string aplicativo)
        {
            DateTime fechaActual = Cl_Fecha.GetFecha().Date;

            List<TblAplicativos> aplicaciones = (from aplicacion in context.TblAplicativos
                                                        join contrato in context.TblReferenciasTercero on aplicacion.IntAplicativo.ToString() equals contrato.StrReferencia
                                                        where (aplicacion.IntAplicativo.Equals(aplicativo) || aplicativo.Equals("*"))
                                                        && (aplicacion.StrTercero.Equals(tercero) || tercero.Equals("*"))
                                                        && (contrato.DatFechaF <= fechaActual)
                                                        select aplicacion).ToList();

            return aplicaciones;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene todas las licencias detallada de los aplicativos.
        /// </summary>
        /// <param name="tercero">tercero</param>
        /// <param name="aplicativo">aplicativo</param>
        /// <returns>Licencias Detallada de los Aplicativos</returns>
        public List<AplicacionesDetallada> ObtenerDetallado(string tercero, string aplicativo)
        {
            Estaciones stations = new Estaciones();
            Ctrl_Terceros ctrl_terceros = new Ctrl_Terceros(autenticacion);

            List<AplicacionesDetallada> aplicaciones = (from aplicacion in context.TblAplicativos
                                                        where (aplicacion.IntAplicativo.Equals(aplicativo) || aplicativo.Equals("*"))
                                                           && (aplicacion.StrTercero.Equals(tercero) || tercero.Equals("*"))
                                                        select aplicacion).AsEnumerable().Select(aplicacion => new AplicacionesDetallada
                                                        {
                                                            Aplicativo = aplicacion.IntAplicativo,
                                                            Codigo = aplicacion.StrCod,
                                                            CodigoAplicativo = aplicacion.IntIdAplicativo,
                                                            NombreAplicativo = ObtenerNombreAplicacion(Convert.ToInt32(aplicacion.IntAplicativo)),
                                                            Edicion = aplicacion.IntEdicion,
                                                            NombreEdicion = ObtenerNombreEdicion(aplicacion.IntEdicion),
                                                            Empresa = (aplicacion.IntEmpresa.HasValue) ? aplicacion.IntEmpresa.Value : 0,
                                                            Estado = aplicacion.IntEstado,
                                                            Sesion = aplicacion.IntEtapa,
                                                            FechaRegistro = aplicacion.DatFecha,
                                                            FechaRetiro = aplicacion.DatFechaFin,
                                                            Ip = aplicacion.StrIp,
                                                            NumeroAccesos = aplicacion.IntNroAccesos,
                                                            NumeroCompanias = aplicacion.IntNroCompanias,
                                                            NumeroEmpresas = aplicacion.IntNroEmpresas,
                                                            NumeroEstaciones = aplicacion.IntNroEstaciones,
                                                            Serial = aplicacion.StrSerial,
                                                            Tercero = ctrl_terceros.ObtenerTercero(aplicacion.StrTercero),
                                                            Tipo = aplicacion.IntTipo,
                                                            Estaciones = (from estacion in aplicacion.TblEstacionesLic select stations.Convertir(estacion)).ToList()

                                                        }).ToList();

            return aplicaciones;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el Nombre del Aplicativo
        /// </summary>
        /// <param name="id_aplicativo">id_aplicativo</param>
        /// <returns>Nombre del Aplicativo</returns>
        public static string ObtenerNombreAplicacion(int id_aplicativo)
        {
            string aplicativo = string.Empty;

            try
            {
                switch (id_aplicativo)
                {
                    case 1:
                        aplicativo = "HGInet Administrativo"; break;

                    case 2:
                        aplicativo = "HGInet Contable"; break;

                    case 3:
                        aplicativo = "HGInet Nómina"; break;

                    case 4:
                        aplicativo = "HGInet Pos"; break;

                    case 6:
                        aplicativo = "HGInet Ganadero"; break;

                    case 10:
                        aplicativo = "HGInet Móvil"; break;

                    case 11:
                        aplicativo = "HGInet Servicios Web"; break;

                    case 12:
                        aplicativo = "HGInet Smart"; break;

                    case 13:
                        aplicativo = "HGInet Ecommerce Magento"; break;

                    default:
                        throw new Exception(string.Format("El aplicativo con id {0} no se encuentra registrado.", id_aplicativo));
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }

            return aplicativo;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el Nombre de la Edición
        /// </summary>
        /// <param name="id_edicion">id_edicion</param>
        /// <returns>Nombre de la Edición</returns>
        public static string ObtenerNombreEdicion(int id_edicion)
        {
            string edicion = string.Empty;

            try
            {
                switch (id_edicion)
                {
                    case 1:
                        edicion = "Edición Básica"; break;

                    case 2:
                        edicion = "Edición Estándar"; break;

                    case 3:
                        edicion = "Edición Avanzada"; break;

                    case 4:
                        edicion = "Edición Contador"; break;

                    default:
                        throw new Exception(string.Format("El id {0} de edición no se encuentra registrado.", id_edicion));
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }

            return edicion;
        }


        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida la licencia y el contrato vigente de la aplicación por tercero y estacion
        /// </summary>
        /// <param name="tercero">tercero</param>
        /// <param name="aplicativo">aplicativo</param>
        /// <param name="pin_estacion">pin_estacion</param>
        /// <returns>Valida la Licencia y el Contrato Vigente de la Aplicación></returns>
        public List<TblAplicativos> ObtenerVigentesPorEstacion(string tercero, string aplicativo, string pin_estacion)
        {
            try
            {
                DateTime hoy = Cl_Fecha.GetFecha().Date;

                int id_aplicativo = -1;
                int.TryParse(aplicativo, out id_aplicativo);

                var aplicaciones = from aplicacion in context.TblAplicativos
                                   join estaciones in context.TblEstacionesLic on aplicacion.IntIdAplicativo equals estaciones.IntIdAplicativo
                                   join contrato in context.TblReferenciasTercero on aplicacion.StrTercero equals contrato.StrTercero

                                   where (aplicacion.IntIdAplicativo.Equals(id_aplicativo) || aplicativo.Equals("*"))
                                      && (aplicacion.StrTercero.Equals(tercero) || tercero.Equals("*"))
                                      && (estaciones.StrPIN.Equals(pin_estacion) || pin_estacion.Equals("*"))
                                      && (hoy >= contrato.DatFechaI && hoy <= contrato.DatFechaF)
                                      && (contrato.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                      && (contrato.StrReferencia.Equals(aplicativo) || aplicativo.Equals("*"))
                                   select aplicacion;

                return aplicaciones.Distinct().ToList();
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida la licencia de la aplicación por tercero y estación; no tiene en cuenta contrato vigente
        /// </summary>
        /// <param name="tercero"></param>
        /// <param name="aplicativo"></param>
        /// <param name="pin_estacion"></param>
        /// <returns>Validación de la licencia de la aplicación</returns>
        public List<TblAplicativos> ObtenerPorEstacion(string tercero, string aplicativo, string pin_estacion)
        {
            try
            {
                int id_aplicativo = -1;
                int.TryParse(aplicativo, out id_aplicativo);

                var aplicaciones = (from aplicacion in context.TblAplicativos
                                    join estaciones in context.TblEstacionesLic on aplicacion.IntIdAplicativo equals estaciones.IntIdAplicativo
                                    where (aplicacion.IntIdAplicativo.Equals(id_aplicativo) || aplicativo.Equals("*"))

                                       && (aplicacion.StrTercero.Equals(tercero) || tercero.Equals("*"))
                                       && (estaciones.StrPIN.Equals(pin_estacion) || pin_estacion.Equals("*"))
                                    select aplicacion).Distinct().ToList();

                return aplicaciones;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #region Convertir HGI Servicios web 

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios 
        /// </summary>
        /// <param name="objeto_bd">objeto de servicios</param>
        /// <returns type="TblAplicativos">objeto de base de datos</returns>
        public AplicacionesDetallada Convertir(TblAplicativos objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "aplicaciones", "TblAplicativos"));

                AplicacionesDetallada objeto = new AplicacionesDetallada();

                string pin_estacion = "*";

                objeto.Aplicativo = objeto_bd.IntAplicativo;
                objeto.Codigo = objeto_bd.StrCod;
                objeto.Edicion = objeto_bd.IntEdicion;
                objeto.CodigoAplicativo = objeto_bd.IntIdAplicativo;
                objeto.Empresa = (objeto_bd.IntEmpresa.HasValue) ? objeto_bd.IntEmpresa.Value : 0;
                objeto.Estado = objeto_bd.IntEstado;
                objeto.Sesion = objeto_bd.IntEtapa;
                objeto.FechaRegistro = objeto_bd.DatFecha;
                objeto.FechaRetiro = objeto_bd.DatFechaFin;
                objeto.Ip = objeto_bd.StrIp;
                objeto.NumeroAccesos = objeto_bd.IntNroAccesos;
                objeto.NumeroCompanias = objeto_bd.IntNroCompanias;
                objeto.NumeroEmpresas = objeto_bd.IntNroEmpresas;
                objeto.NumeroEstaciones = objeto_bd.IntNroEstaciones;
                objeto.Serial = objeto_bd.StrSerial;
                objeto.Tipo = objeto_bd.IntTipo;
                objeto.NombreEdicion = Cl_Version.ObtenerNombreEdicion(objeto_bd.IntEdicion);
                objeto.NombreAplicativo = Cl_Version.ObtenerNombreAplicacion(Convert.ToInt32(objeto_bd.IntAplicativo));

                Ctrl_Terceros tercero = new Ctrl_Terceros(autenticacion);
                objeto.Tercero = tercero.ObtenerTercero(objeto_bd.StrTercero);

                objeto.TipoIdentificacion = objeto.Tercero.TipoIdentificacion;
                objeto.RazonSocial = objeto.Tercero.NombreComercial;
                objeto.Dv = objeto.Tercero.DigitoVerificacion;
                objeto.NitTercero = objeto.Tercero.NumeroIdentificacion;

                Estaciones estaciones = new Estaciones();

                if (objeto_bd.TblEstacionesLic.Any())
                {
                    objeto.Estaciones = (from estacion in objeto_bd.TblEstacionesLic
                                         where estacion.StrPIN.Equals(pin_estacion) || pin_estacion.Equals("*")
                                         select estaciones.Convertir(estacion)).ToList();
                }

                return objeto;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios 
        /// </summary>
        /// <param name="_objeto_serv" type="AreaBD">objeto de servicios</param>
        /// <returns type="TblEventos">objeto de base de datos</returns>
        public TblAplicativos Convertir(Aplicativos _objeto_serv)
        {
            try
            {
                if (_objeto_serv == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "_objeto_serv", "Aplicaciones"));

                TblAplicativos aplicaciones = new TblAplicativos();

                aplicaciones.IntAplicativo = _objeto_serv.Aplicativo;
                aplicaciones.StrCod = _objeto_serv.Codigo;
                aplicaciones.IntIdAplicativo = _objeto_serv.CodigoAplicativo;
                aplicaciones.IntEdicion = _objeto_serv.Edicion;
                aplicaciones.IntEmpresa = _objeto_serv.Empresa;
                aplicaciones.IntEstado = _objeto_serv.Estado;
                aplicaciones.IntEtapa = _objeto_serv.Sesion;
                aplicaciones.DatFecha = _objeto_serv.FechaRegistro;
                aplicaciones.DatFechaFin = _objeto_serv.FechaRetiro;
                aplicaciones.StrIp = _objeto_serv.Ip;
                aplicaciones.IntNroAccesos = _objeto_serv.NumeroAccesos;
                aplicaciones.IntNroCompanias = _objeto_serv.NumeroCompanias;
                aplicaciones.IntNroEmpresas = _objeto_serv.NumeroEmpresas;
                aplicaciones.IntNroEstaciones = _objeto_serv.NumeroEstaciones;
                aplicaciones.StrSerial = _objeto_serv.Serial;
                aplicaciones.StrTercero = _objeto_serv.Tercero;
                aplicaciones.IntTipo = _objeto_serv.Tipo;


                Estaciones estaciones = new Estaciones();

                foreach (var estacion in _objeto_serv.Estaciones)
                {
                    aplicaciones.TblEstacionesLic.Add(estaciones.Convertir(estacion));
                }

                if (_objeto_serv.Estaciones != null && _objeto_serv.Estaciones.Any())
                {
                    var estacionesConvertidas = _objeto_serv.Estaciones
                        .Select(estacion => estaciones.Convertir(estacion))
                        .ToList();

                    foreach (var estacion in estacionesConvertidas)
                    {
                        aplicaciones.TblEstacionesLic.Add(estacion);
                    }
                }

                return aplicaciones;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}
