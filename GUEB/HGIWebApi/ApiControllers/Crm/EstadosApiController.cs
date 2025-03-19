using DevExtreme.AspNet.Mvc;
using HGICtrlAdministrativo.Informes;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlAdministrativo.Movimientos.Herramientas;
using HGICtrlAdministrativo;
using HGICtrlGeneral;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;
using HGICtrlCrm;
using System.Drawing;
using HGIData.HGIServiciosWeb;

namespace HGIWebApi.ApiControllers
{
    [Route("api/Estados/{action}")]
    public class EstadosApiController : ApiController
    {

        //VERIFICAR QUE EXISTA EL CODIGO DE PERMISO
        //En caso de no existir crearlo con el nombre del controlador
        private string CodigoOpcion = CodigosPermisos.CrmEstados;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Estados };



        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblEstadoJS Objeto)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Estados _ctrl = new Ctrl_Estados(auth);

                TblEstado tabla_real = new TblEstado();

                tabla_real.IdSeguridad = Objeto.IdSeguridad;
                tabla_real.IntFecha = (short)Objeto.IntFecha;
                tabla_real.IntEditar = (short)Objeto.IntEditar;
                tabla_real.IntVisibilidad = (short)Objeto.IntVisibilidad;
                tabla_real.IntEstado = (short)Objeto.IntEstado;
                tabla_real.StrDescripcion = Objeto.StrDescripcion;
                tabla_real.IntIdEstado = Objeto.IntIdEstado;

                var color = validarColor(Objeto.IntColor);
                var rr = System.Drawing.Color.FromArgb(color.R, color.G, color.B); 
                var d = rr.ToArgb();

                tabla_real.IntColor = d;

                //Guardamos registro
                TblEstado tabla = _ctrl.Insertar(tabla_real);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(tabla)
                };
                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Actualizar
        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage Actualizar(TblEstadoJS Objeto)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Estados _ctrl = new Ctrl_Estados(auth);

                TblEstado tabla_real = new TblEstado();

                tabla_real.IdSeguridad = Objeto.IdSeguridad;
                tabla_real.IntFecha = (short)Objeto.IntFecha;
                tabla_real.IntEditar = (short)Objeto.IntEditar;
                tabla_real.IntVisibilidad = (short)Objeto.IntVisibilidad;
                tabla_real.IntEstado = (short)Objeto.IntEstado;
                tabla_real.StrDescripcion = Objeto.StrDescripcion;
                tabla_real.IntIdEstado = Objeto.IntIdEstado;

                var color = validarColor(Objeto.IntColor);
                var rr = System.Drawing.Color.FromArgb(color.R, color.G, color.B);
                var d = rr.ToArgb();

                tabla_real.IntColor = d;

                TblEstado tabla = _ctrl.Actualizar(tabla_real);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(tabla)
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Eliminar
        [JwtAuthentication]
        [HttpDelete]
        //VERIFICAR EL TIPO DE VARIABLE DEL PARAMETRO
        public HttpResponseMessage Eliminar(string codigo_ctrl)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Estados _ctrl = new Ctrl_Estados(auth);

                TblEstado tabla = _ctrl.Consultar(codigo_ctrl);

                tabla = _ctrl.Eliminar(tabla);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(tabla)
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Consultar
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Estados _ctrl = new Ctrl_Estados(auth);

                List<TblEstado> datos = _ctrl.Consultar();

                object resultado;

                resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(datos)
                };


                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Estados _objeto = new Ctrl_Estados(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Estados _objeto = new Ctrl_Estados(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Consulta lista de Estados de casos filtrados compatibles con el control de DevExtreme dxLookup
        /// </summary>
        /// <param name="loadOptions">Opción de carga</param>
        /// <param name="skip">Cantidad de elementos a ignorar</param>
        /// <param name="take">Cantidad de elementos a obtener</param>
        /// <param name="valida_permiso"></param>
        /// <returns>Lista con estados de caso</returns>
        /// <author>Walter Rodríguez C.</author>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto Ctrl_Estados
                Ctrl_Estados _ctrl = new Ctrl_Estados(auth);

                // Consultar datos
                var resultado = _ctrl.ObtenerLista(loadOptions);

                // Devolver resultado
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Consulta lista de Estados de casos sin filtrar compatibles con el control de DevExtreme dxLookup
        /// </summary>
        /// <param name="loadOptions">Opción de carga</param>
        /// <param name="valida_permiso"></param>
        /// <returns>Lista con estados de caso</returns>
        /// <author>Walter Rodríguez C.</author>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto Ctrl_Estados
                Ctrl_Estados _ctrl = new Ctrl_Estados(auth);

                // Consultar datos
                var resultado = _ctrl.ObtenerLista(loadOptions);

                // Devolver resultado
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Consulta estado cerrado que no permite edición de casos.
        /// </summary>
        /// <returns>Datos del estado cerrado.</returns>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarCerrado(string estado_evento, bool valida_permiso = false)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto de Ctrl_Estados
                Ctrl_Estados _ctrl = new Ctrl_Estados(auth);

                // Obtener estado cerrado
                TblEstado estado = _ctrl.ConsultarEstadoCerrado(estado_evento);

                // Armar objeto de respuesta
                object resultado;

                resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(estado)
                };

                // Devolver resultado
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }
        #endregion

        //Convertir
        #region Convertir

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">Lista de TblEstado</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblEstado> result)
        {

            object resultado = result.Select(res => new
            {
                res.IntIdEstado,
                res.StrDescripcion,
                res.IntEstado,
                res.IntVisibilidad,
                res.IntEditar,
                res.IntFecha,
                IntColor = "rgba(" + string.Format("{0}, {1}, {2}, {3}", System.Drawing.Color.FromArgb(res.IntColor).R, System.Drawing.Color.FromArgb(res.IntColor).G, System.Drawing.Color.FromArgb(res.IntColor).B, System.Drawing.Color.FromArgb(res.IntColor).A) + ")",
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblEstado</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblEstado res)
        {

            object resultado = new
            {
                res.IntIdEstado,
                res.StrDescripcion,
                res.IntEstado,
                res.IntVisibilidad,
                res.IntEditar,
                res.IntFecha,
                IntColor = "rgba(" + string.Format("{0}, {1}, {2}, {3}", System.Drawing.Color.FromArgb(res.IntColor).R, System.Drawing.Color.FromArgb(res.IntColor).G, System.Drawing.Color.FromArgb(res.IntColor).B, System.Drawing.Color.FromArgb(res.IntColor).A) + ")",
                res.IdSeguridad,
            };

            return resultado;
        }

        #endregion

        #region ConvertirColor
        public partial class TblEstadoJS
        {
            public string IntIdEstado { get; set; }
            public string StrDescripcion { get; set; }
            public int IntEstado { get; set; }
            public int IntVisibilidad { get; set; }
            public int IntEditar { get; set; }
            public int IntFecha { get; set; }
            public string IntColor { get; set; }
            public System.Guid IdSeguridad { get; set; }
        }

        private retorno_objeto validarColor(string color)
        {
            retorno_objeto resultado = new retorno_objeto();

            if (color.Contains("rgba"))
            {
                int IndexIni = color.IndexOf("(") + 1;
                int IndexFin = color.IndexOf(")") - IndexIni;

                string valoresStr = color.Substring(IndexIni, IndexFin);
                string[] valores = valoresStr.Split(',');

                resultado.R = int.Parse(valores[0]);
                resultado.G = int.Parse(valores[1]);
                resultado.B = int.Parse(valores[2]);

            }
            else
            {
                int IndexIni = color.IndexOf("R=") + 2;
                int IndexFin = color.IndexOf(",", IndexIni) - IndexIni;
                resultado.R = int.Parse(color.Substring(IndexIni, IndexFin));

                IndexIni = color.IndexOf("G=") + 2;
                IndexFin = color.IndexOf(",", IndexIni) - IndexIni;
                resultado.G = int.Parse(color.Substring(IndexIni, IndexFin));

                IndexIni = color.IndexOf("B=") + 2;
                IndexFin = color.IndexOf("]", IndexIni) - IndexIni;
                resultado.B = int.Parse(color.Substring(IndexIni, IndexFin));

            }

            return resultado;

        }
        private class retorno_objeto
        {
            public int R { get; set; }
            public int G { get; set; }
            public int B { get; set; }
        }
        #endregion

        #region Servicios 

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Estados/Obtener")]
        public HttpResponseMessage Obtener(string codigo_estado)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_estado))
                    throw new Exception("El Código del Estado es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Estados ctrl_Estados = new Ctrl_Estados(auth);
                List<TblEstado> datos = ctrl_Estados.ConsultarLista(codigo_estado);

                Estado status = new Estado();
                List<HGIData.HGIServiciosWeb.Estado> resultado = (from item in datos select status.Convertir(item)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        #endregion
    }

}
