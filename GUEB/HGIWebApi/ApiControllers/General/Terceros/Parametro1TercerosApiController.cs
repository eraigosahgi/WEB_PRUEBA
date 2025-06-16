using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral;
using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.General.Terceros
{
    [Route("api/TerParametro1/{action}")]
    public class Parametro1TercerosApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.Parametro1Tercero;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Parametros };
                
        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
			{
				case 26:
					CodigoOpcion = CodigosPermisos.PosParametro1Tercero;//Permiso POS
					break;
				case 27:
                    CodigoOpcion = CodigosPermisos.CrmParametro1Tercero;//Permiso CRM
                    break;
				case 28:
					CodigoOpcion = CodigosPermisos.WmsParametro1Tercero;//Permiso WMS
					break;
				default:
                    CodigoOpcion = CodigosPermisos.Parametro1Tercero; //Permiso administrativo
                    break;
            }
        }

        #region Consultar
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Parametro1Terceros _ctrl = new Ctrl_Parametro1Terceros(auth);

                List<TblTerParametro1> datos = _ctrl.Consultar();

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

        /// <summary>
        /// Método para obtener la lista de tipos de terceros de forma paginada.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Parametro1Terceros _objeto = new HGICtrlGeneral.Terceros.Ctrl_Parametro1Terceros(auth);

                var resultado = _objeto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de todos los tipos de terceros.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Parametro1Terceros _objeto = new HGICtrlGeneral.Terceros.Ctrl_Parametro1Terceros(auth);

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
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Parametro1Terceros _objeto = new Ctrl_Parametro1Terceros(auth);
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
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Parametro1Terceros _objeto = new Ctrl_Parametro1Terceros(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        #endregion

        #region Insertar

        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblTerParametro1 Objeto)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Parametro1Terceros _ctrl = new Ctrl_Parametro1Terceros(auth);

                Objeto.StrIdParametro = Objeto.StrIdParametro.Trim();

                //Guardamos registro
                TblTerParametro1 tabla = _ctrl.Insertar(Objeto);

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
        public HttpResponseMessage Actualizar(TblTerParametro1 Objeto)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Parametro1Terceros _ctrl = new Ctrl_Parametro1Terceros(auth);

                TblTerParametro1 tabla = _ctrl.Actualizar(Objeto);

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
        public HttpResponseMessage Eliminar(string codigo_ctrl)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Parametro1Terceros _ctrl = new Ctrl_Parametro1Terceros(auth);

                TblTerParametro1 tabla = _ctrl.Consultar(codigo_ctrl);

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

        #region Convertir

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">Lista de TblCajas</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblTerParametro1> result)
        {

            object resultado = result.Select(res => new
            {
                res.StrIdParametro,
                res.StrDescripcion,
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblCajas</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblTerParametro1 res)
        {

            object resultado = new
            {
                res.StrIdParametro,
                res.StrDescripcion,
                res.IdSeguridad,
            };

            return resultado;
        }

        #endregion

        #region Servicios Web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/ParametrosTercero/ObtenerParametros1")]
        public HttpResponseMessage ObtenerParametros1(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El código es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                List<TblTerParametro1> terceros_parametro1;
                Ctrl_Parametro1Terceros ctrl_Parametro1Terceros = new Ctrl_Parametro1Terceros(auth);
                Ctrl_Empresas ctrl_Empresas = new Ctrl_Empresas(auth);

                TblEmpresas empresa = ctrl_Empresas.Consultar(Convert.ToInt16(auth.App_Parametros.UsuarioCodigoEmpresa));

                string titulo = "";

                if (empresa != null)
                    titulo = empresa.StrTerceroParametro1;

                if (codigo.Equals("*"))
                {
                    terceros_parametro1 = ctrl_Parametro1Terceros.Consultar();
                }
                else
                {
                    terceros_parametro1 = ctrl_Parametro1Terceros.Obtener(codigo);
                }

                TerceroParametro1 new_tercero_parametro1 = new TerceroParametro1();
                List<TerceroParametro1> lista_prm1 = (from tercero_parametro1 in terceros_parametro1 select new_tercero_parametro1.Convertir(tercero_parametro1, titulo)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, lista_prm1);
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
