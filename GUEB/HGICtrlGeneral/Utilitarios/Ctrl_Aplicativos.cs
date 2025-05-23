using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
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

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene todas las Licencias de los Aplicativo con el objeto de base de datos convertido a objeto de servicios y se le agrega 
        /// los controladores que el objeto no puede tener
        /// </summary>
        /// <param name="tercero">tercero</param>
        /// <param name="aplicativo">aplicativo</param>
        /// <returns>Objeto completo de AplicacionesDetallada y las Licencias de los Aplicativos.</returns>
        public List<AplicacionesDetallada> ConsultarLista(string tercero, string aplicativo)
        {
            List<AplicacionesDetallada> aplicaciones = (from aplicacion in context.TblAplicativos
                                                        where (aplicacion.IntAplicativo.Equals(aplicativo) || aplicativo.Equals("*"))
                                                           && (aplicacion.StrTercero.Equals(tercero) || tercero.Equals("*"))
                                                        select aplicacion)
                                                       .AsEnumerable()
                                                       .Select(aplicacion =>
                                                       {
                                                           AplicacionesDetallada aplicaciones_detallada = new AplicacionesDetallada().Convertir(aplicacion);
                                                           return CompletarDatosObjeto(aplicaciones_detallada, aplicacion.StrTercero);
                                                       }).ToList();

            return aplicaciones;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el objeto de terceros convertido para agregar las propiedades
        /// que se necesitan de este en AplicacionesDetallada y no puede ser agregadas en el objeto
        /// debido a que en ellos no se pueden agregar métodos de controlador.
        /// </summary>
        /// <param name="aplicacionDetallada">aplicacionDetallada</param>
        /// <param name="strTercero">strTercero</param>
        /// <returns>Propiedades de terceros para el objeto AplicacionesDetallada</returns>
        private AplicacionesDetallada CompletarDatosObjeto(AplicacionesDetallada aplicacionDetallada, string strTercero)
        {
            if (!string.IsNullOrWhiteSpace(strTercero))
            {
                Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(autenticacion);

                Tercero tercero = ctrl_Terceros.ObtenerTercero(string.IsNullOrEmpty(strTercero) ? "0" : strTercero);
                if (tercero != null)
                {
                    aplicacionDetallada.Tercero = tercero;
                    aplicacionDetallada.TipoIdentificacion = tercero.TipoIdentificacion;
                    aplicacionDetallada.RazonSocial = tercero.NombreComercial;
                    aplicacionDetallada.Dv = tercero.DigitoVerificacion;
                    aplicacionDetallada.NitTercero = tercero.NumeroIdentificacion;
                }
            }

            return aplicacionDetallada;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene todos las Licencias que se encuentran Vigentes con el objeto convertido para agregar las propiedades
        /// que se necesitan de en AplicacionesDetallada y no puede ser agregadas en el objeto
        /// debido a que en ellos no se pueden agregar métodos de controlador.
        /// </summary>
        /// <param name="aplicacionDetallada">aplicacionDetallada</param>
        /// <param name="strTercero">strTercero</param>
        /// <returns>>Objeto completo de AplicacionesDetallada y tidas las Licencias de los Aplicativos vigentes</returns>
        public List<AplicacionesDetallada> ObtenerAplicativosVigentes(string tercero, string aplicativo)
        {
            DateTime fechaActual = Cl_Fecha.GetFecha().Date;

            List<AplicacionesDetallada> aplicaciones = (from aplicacion in context.TblAplicativos
                                                        join contrato in context.TblReferenciasTercero on aplicacion.IntAplicativo.ToString() equals contrato.StrReferencia
                                                        where (aplicacion.IntAplicativo.Equals(aplicativo) || aplicativo.Equals("*"))
                                                        && (aplicacion.StrTercero.Equals(tercero) || tercero.Equals("*"))
                                                        && (contrato.DatFechaF <= fechaActual)
                                                        select aplicacion)
                                                       .AsEnumerable()
                                                       .Select(aplicacion =>
                                                       {
                                                           AplicacionesDetallada aplicaciones_detallada = new AplicacionesDetallada().Convertir(aplicacion);
                                                           return CompletarDatosObjeto(aplicaciones_detallada, aplicacion.StrTercero);

                                                       }).ToList();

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

    }
}
