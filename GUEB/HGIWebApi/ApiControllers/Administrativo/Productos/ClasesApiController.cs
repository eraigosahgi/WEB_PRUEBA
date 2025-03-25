using DevExtreme.AspNet.Mvc;
using HGICtrlAdministrativo.Productos;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Administrativo.Productos
{
    public class ClasesApiController : ApiController
    {
        //Se debe ubicar el permiso real
        private string CodigoOpcion = CodigosPermisos.Clases;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Clases };

        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {

                case 26:
                    CodigoOpcion = CodigosPermisos.PosClases;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Clases; //Permiso administrativo
                    break;
            }
        }

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/Clases/Insertar")]
        public HttpResponseMessage Insertar(TblClases TblClases)
        {

            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_ProductosClase _ProductosClase = new Ctrl_ProductosClase(auth);

                TblClases.StrIdClase = TblClases.StrIdClase.Trim();

                //Guardamos registro
                TblClases TblClase = _ProductosClase.Insertar(TblClases);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {

                        TblClases.StrIdClase,
                        TblClases.StrDescripcion,
                        TblClases.StrConcepto,
                        TblClases.StrCuentaNIIF,
                        TblClases.StrCuentaPCGA,
                        TblClases.IntTipo,
                        TblClases.StrIdBanco,
                        TblClases.StrIdBancoTCredito,
                        TblClases.IdSeguridad,
                    }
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
        [Route("api/Clases/Actualizar")]
        public HttpResponseMessage Actualizar( TblClases TblClases, string codigo)
        {

            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_ProductosClase _ProductosClase = new Ctrl_ProductosClase(auth);

                //Guardamos registro
                TblClases TblClase = _ProductosClase.Actualizar(TblClases, codigo);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {

                        TblClases.StrIdClase,
                        TblClases.StrDescripcion,
                        TblClases.StrConcepto,
                        TblClases.StrCuentaNIIF,
                        TblClases.StrCuentaPCGA,
                        TblClases.IntTipo,
                        TblClases.StrIdBanco,
                        TblClases.StrIdBancoTCredito,
                        TblClases.IdSeguridad,
                    }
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

        #region Eliminar
        [JwtAuthentication]
        [HttpDelete]
        [Route("api/Clases/Eliminar")]
        public HttpResponseMessage Eliminar(string codigo_clase)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_ProductosClase _TblClases = new Ctrl_ProductosClase(auth);

                TblClases TblClases = _TblClases.Consultar(codigo_clase);

                TblClases = _TblClases.Eliminar(TblClases);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {

                        TblClases.StrIdClase,
                        TblClases.StrDescripcion,
                        TblClases.StrConcepto,
                        TblClases.StrCuentaNIIF,
                        TblClases.StrCuentaPCGA,
                        TblClases.IntTipo,
                        TblClases.StrIdBanco,
                        TblClases.StrIdBancoTCredito,
                        TblClases.IdSeguridad,
                    }
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                {
                    if (e.InnerException.InnerException.Message.Contains("The DELETE statement conflicted with the REFERENCE"))
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se puede eliminar la clase porque ya se encuentra asociada");
                    }
                }
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Consultar
        // GET: api/Clases
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Clases/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_ProductosClase _productoClase = new Ctrl_ProductosClase(auth);

                 List<TblClases> productoClase = _productoClase.Consultar();

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        auth.App_Opcion_Usuario.Imprimir,
                        Datos = productoClase.Select(productoClases => new

                        {
                         
                            productoClases.StrIdClase,
                            productoClases.StrDescripcion,
                            productoClases.StrConcepto,
                            productoClases.StrCuentaNIIF,
                            productoClases.StrCuentaPCGA,
                            productoClases.IntTipo,
                            productoClases.StrIdBanco,
                            productoClases.StrIdBancoTCredito,
                            productoClases.IdSeguridad,
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = productoClase.Select(d => new
                    {
                        Codigo = d.StrIdClase,
                        Descripcion = d.StrDescripcion,

                    });

                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }

		// GET: api/Clases
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Clases/ConsultarCausaciones")]
		public HttpResponseMessage ConsultarCausaciones(bool valida_permiso = true)
		{
			try
			{
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_ProductosClase _productoClase = new Ctrl_ProductosClase(auth);

				List<TblClases> productoClase = _productoClase.ConsultarCausaciones();

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						auth.App_Opcion_Usuario.Imprimir,
						Datos = productoClase.Select(productoClases => new

						{

							productoClases.StrIdClase,
							productoClases.StrDescripcion,
							productoClases.StrConcepto,
							productoClases.StrCuentaNIIF,
							productoClases.StrCuentaPCGA,
							productoClases.IntTipo,
							productoClases.StrIdBanco,
							productoClases.StrIdBancoTCredito,
							productoClases.IdSeguridad,
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = productoClase.Select(d => new
					{
						Codigo = d.StrIdClase,
						Descripcion = d.StrDescripcion,

					});

				}

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}


		}

		// GET: api/LineaApi
		[JwtAuthentication]
        [HttpGet]
        [Route("api/Clases/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(string codigo_clase)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_ProductosClase _productoClase = new Ctrl_ProductosClase(auth);

                TblClases productoClase = _productoClase.Consultar(codigo_clase);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        productoClase.StrIdClase,
                        productoClase.StrDescripcion,
                        productoClase.StrConcepto,
                        productoClase.StrCuentaNIIF,
                        productoClase.StrCuentaPCGA,
                        productoClase.IntTipo,
                        productoClase.StrIdBanco,
                        productoClase.StrIdBancoTCredito,
                        productoClase.IdSeguridad,
                    }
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
        #endregion

        /// <summary>
        /// Metodos para obtener listas
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Clases/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false, bool causacion = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_ProductosClase _productoClase = new Ctrl_ProductosClase(auth);

                var resultado = _productoClase.Obtener(loadOptions, causacion);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Clases/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, bool causacion = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_ProductosClase _productoClase = new Ctrl_ProductosClase(auth);

                var resultado = _productoClase.Obtener(loadOptions, causacion);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        #region Servicios web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Clases/Obtener")]
        public HttpResponseMessage Obtener(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El Código de la Clase es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_ProductosClase ctrl_ProductosClase = new Ctrl_ProductosClase(auth);
                List<TblClases> datos = ctrl_ProductosClase.ConsultarCodigo(codigo);

                List<HGIData.HGIServiciosWeb.Clase> resultado = (from item in datos select HGIData.HGIServiciosWeb.Clase.Convertir(item)).ToList();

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