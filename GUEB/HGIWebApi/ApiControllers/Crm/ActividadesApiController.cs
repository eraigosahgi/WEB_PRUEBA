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
using HGIData.HGIServiciosWeb;

namespace HGIWebApi.ApiControllers.Crm
{
    [Route("api/Actividades/{action}")]
    public class ActividadesApiController : ApiController
    {

        //VERIFICAR QUE EXISTA EL CODIGO DE PERMISO
        //En caso de no existir crearlo con el nombre del controlador
        private string CodigoOpcion = CodigosPermisos.CrmActividades;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Oportunidades };

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblActividades Objeto)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Actividades _ctrl = new Ctrl_Actividades(auth);


                //Guardamos registro
                TblActividades tabla = _ctrl.Insertar(Objeto);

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
        public HttpResponseMessage Actualizar(TblActividades Objeto)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Actividades _ctrl = new Ctrl_Actividades(auth);

                TblActividades tabla = _ctrl.Actualizar(Objeto);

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

                Ctrl_Actividades _ctrl = new Ctrl_Actividades(auth);

                TblActividades tabla = _ctrl.Consultar(codigo_ctrl);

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

                Ctrl_Actividades _ctrl = new Ctrl_Actividades(auth);

                List<TblActividades> datos = _ctrl.Consultar();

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
                Ctrl_Actividades _objeto = new Ctrl_Actividades(auth);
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
                Ctrl_Actividades _objeto = new Ctrl_Actividades(auth);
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
        public HttpResponseMessage ConsultarActCasos(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true, bool oportunidad = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Actividades _objeto = new Ctrl_Actividades(auth);
                var resultado = _objeto.ObtenerFiltrado(loadOptions, oportunidad);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarActividadesPorTipo(string tipo)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Ctrl_Actividades _objeto = new Ctrl_Actividades(auth);
                var resultado = _objeto.ConsultarActividadesPorTipo(tipo);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }



        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarActCasos(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Actividades _objeto = new Ctrl_Actividades(auth);
                var resultado = _objeto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        #endregion

        //Convertir
        #region Convertir

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">Lista de TblActividades</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblActividades> result)
        {

            object resultado = result.Select(res => new
            {
                res.StrIdActividad,
                res.StrDescripcion,
                res.IntTipo,
                res.IntEstado,
                res.IntVisibilidad,
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblActividades</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblActividades res)
        {

            object resultado = new
            {
                res.StrIdActividad,
                res.StrDescripcion,
                res.IntTipo,
                res.IntEstado,
                res.IntVisibilidad,
                res.IdSeguridad,
            };

            return resultado;
        }

        #endregion

        #region Servicios Web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/ActividadesCrm/Obtener")]
        public HttpResponseMessage Obtener(string codigo_actividad, string tipo_actividad)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_actividad))
                    throw new Exception("El Código de la Actividad es obligatorio.");
                if (string.IsNullOrWhiteSpace(tipo_actividad))
                    throw new Exception("El Tipo de Actividad es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Actividades ctrl_Actividades = new Ctrl_Actividades(auth);
                List<TblActividades> actividades = ctrl_Actividades.ObtenerCodigo(codigo_actividad, tipo_actividad);

                Actividad actividad = new Actividad();
                List<Actividad> lista_actividades = (from item in actividades select actividad.Convertir(item)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, lista_actividades);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/ActividadesCrm/ObtenerPorTipo")]
        public HttpResponseMessage ObtenerPorTipo(string codigo_actividad, string tipo_actividad, string codigo_tipo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_actividad))
                    throw new Exception("El Código de la Actividad es obligatorio.");
                if (string.IsNullOrWhiteSpace(tipo_actividad))
                    throw new Exception("El Tipo de Actividad es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Actividades ctrl_Actividades = new Ctrl_Actividades(auth);
                List<Actividad> lista_actividades = ctrl_Actividades.ObtenerPorTipo(codigo_actividad, tipo_actividad, codigo_tipo);

                return Request.CreateResponse(HttpStatusCode.OK, lista_actividades);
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
