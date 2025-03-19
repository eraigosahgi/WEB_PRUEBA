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
    [Route("api/NivelEvento/{action}")]
    public class NivelEventoApiController : ApiController
    {

        //VERIFICAR QUE EXISTA EL CODIGO DE PERMISO
        //En caso de no existir crearlo con el nombre del controlador
        private string CodigoOpcion = CodigosPermisos.CrmNiveles;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Niveles };



        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblNivelEvento Objeto)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_NivelEvento _ctrl = new Ctrl_NivelEvento(auth);


                //Guardamos registro
                TblNivelEvento tabla = _ctrl.Insertar(Objeto);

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
        public HttpResponseMessage Actualizar(TblNivelEvento Objeto)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_NivelEvento _ctrl = new Ctrl_NivelEvento(auth);

                TblNivelEvento tabla = _ctrl.Actualizar(Objeto);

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
        public HttpResponseMessage Eliminar(int codigo_ctrl)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_NivelEvento _ctrl = new Ctrl_NivelEvento(auth);

                TblNivelEvento tabla = _ctrl.Consultar(codigo_ctrl);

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

                Ctrl_NivelEvento _ctrl = new Ctrl_NivelEvento(auth);

                List<TblNivelEvento> datos = _ctrl.Consultar();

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
                Ctrl_NivelEvento _objeto = new Ctrl_NivelEvento(auth);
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
                Ctrl_NivelEvento _objeto = new Ctrl_NivelEvento(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        /// <summary>
        /// Consulta lista de niveles de caso filtrados compatibles con el control de DevExtreme dxLookup
        /// </summary>
        /// <param name="loadOptions">Opción de carga</param>
        /// <param name="skip">Cantidad de elementos a ignorar</param>
        /// <param name="take">Cantidad de elementos a obtener</param>
        /// <param name="valida_permiso"></param>
        /// <returns>Lista con niveles de caso</returns>
        /// <author>Walter Rodríguez C.</author>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto Ctrl_NivelEvento
                Ctrl_NivelEvento _ctrl = new Ctrl_NivelEvento(auth);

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
        /// Consulta lista de Niveles de caso sin filtrar compatibles con el control de DevExtreme dxLookup
        /// </summary>
        /// <param name="loadOptions">Opción de carga</param>
        /// <param name="valida_permiso"></param>
        /// <returns>Lista con niveles de caso</returns>
        /// <author>Walter Rodríguez C.</author>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto Ctrl_NivelEvento
                Ctrl_NivelEvento _ctrl = new Ctrl_NivelEvento(auth);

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
        #endregion

        //Convertir
        #region Convertir

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">Lista de TblNivelEvento</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblNivelEvento> result)
        {

            object resultado = result.Select(res => new
            {
                res.IntIdNivel,
                res.StrDescripcion,
                res.IntEstado,
                res.IntVisibilidad,
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblNivelEvento</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblNivelEvento res)
        {
            object resultado = new
            {
                res.IntIdNivel,
                res.StrDescripcion,
                res.IntEstado,
                res.IntVisibilidad,
                res.IdSeguridad,
            };

            return resultado;
        }
        #endregion

        #region Servicios web

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Niveles/Obtener")]
        public HttpResponseMessage Obtener(string codigo_nivel_evento)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_nivel_evento))
                    throw new Exception("El Código del Nivel del Evento es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_NivelEvento ctrl_NivelEvento = new Ctrl_NivelEvento(auth);
                List<TblNivelEvento> datos = ctrl_NivelEvento.ConsultarLista(codigo_nivel_evento);

                NivelEvento font = new NivelEvento();
                List<HGIData.HGIServiciosWeb.NivelEvento> resultado = (from item in datos select font.Convertir(item)).ToList();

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
