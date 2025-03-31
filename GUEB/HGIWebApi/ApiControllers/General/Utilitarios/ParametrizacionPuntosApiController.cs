using HGICtrlGeneral.Utilitarios;
using HGIData.Modelo;
using HGICtrlUtilidades;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;
using HGICtrlGeneral;
using DevExtreme.AspNet.Mvc;
using System.Net.Http.Formatting;
using Newtonsoft.Json;

namespace HGIWebApi.ApiControllers.General.Utilitarios
{
	public class ParametrizacionPuntosApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.AdminParametrizacionPuntos;

		/// <summary>
		/// actualiza el permiso según la aplicación actual del Token
		/// </summary>
		private void ActualizarPermisoAplicacion()
		{
			int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

			switch (aplicacion)
			{

				case 26:
					CodigoOpcion = CodigosPermisos.PosParametrizacionPuntos;//Permiso POS
					break;
				default:
					CodigoOpcion = CodigosPermisos.AdminParametrizacionPuntos; //Permiso administrativo
					break;
			}
		}

		#region TblPuntosXFormaPago

		#region Consultar
		// GET: api/ParametrizacionPuntos
		[JwtAuthentication]
		[HttpGet]
		[Route("api/PrmPuntosFormaPago/Consultar")]
		public HttpResponseMessage ConsultarPrmFormaPago(int tipo_registro, bool valida_permiso = true)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_ParametrizacionPuntos _PrmPuntos = new Ctrl_ParametrizacionPuntos(auth);

				List<TblPuntosXFPago> PrmPuntos = _PrmPuntos.Consultar(tipo_registro);

				object resultado;

				if (PrmPuntos.Count == 0)
				{
					TblPuntosXFPago TblPuntosXFPago = new TblPuntosXFPago();
					Ctrl_Empresas _empresa = new Ctrl_Empresas(auth);

					TblEmpresas empresa = _empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);

					TblPuntosXFPago.IntFormaPago = Convert.ToInt16(empresa.TblFormasDePAgoDef);
					TblPuntosXFPago.IntPuntos = 0;
					TblPuntosXFPago.IntValorTotal = 0;
					TblPuntosXFPago.IntTipo = tipo_registro;

					Insertar(TblPuntosXFPago);

					PrmPuntos = _PrmPuntos.Consultar(tipo_registro);
				}

				//Resultado de validación con permisos
				resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Imprimir,
					Datos = PrmPuntos.Select(d => new
					{
						d.IntFormaPago,
						d.IntValorTotal,
						d.IntPuntos,
						d.IntTipo,
						d.IdSeguridad

					})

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
        [Route("api/PrmPuntosFormaPago/ConsultarPuntosFPago")]
        public HttpResponseMessage ConsultarPuntosFPago(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_ParametrizacionPuntos _objeto = new Ctrl_ParametrizacionPuntos(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [Route("api/PrmPuntosFormaPago/ConsultarPuntosFPago")]
        [HttpGet]
        public HttpResponseMessage ConsultarPuntosFPago(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_ParametrizacionPuntos _objeto = new Ctrl_ParametrizacionPuntos(auth);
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
		[Route("api/PrmPuntosFormaPago/Insertar")]
		public HttpResponseMessage Insertar(TblPuntosXFPago TblPuntosXFPago)
		{

			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				Ctrl_ParametrizacionPuntos _PrmPuntos = new Ctrl_ParametrizacionPuntos(auth);

				//Guardamos registro
				TblPuntosXFPago PrmPuntos = _PrmPuntos.Insertar(TblPuntosXFPago);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Imprimir,
					Datos = new
					{
						TblPuntosXFPago.IntFormaPago,
						TblPuntosXFPago.IntValorTotal,
						TblPuntosXFPago.IntPuntos,
						TblPuntosXFPago.IntTipo,
						TblPuntosXFPago.IdSeguridad
					}
				};
				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}

        [JwtAuthentication]
        [HttpPost]
        [Route("api/PrmPuntosFormaPago/InsertarPuntosFPago")]
        public HttpResponseMessage InsertarPuntosFPago(FormDataCollection form)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_ParametrizacionPuntos _ctrl = new Ctrl_ParametrizacionPuntos(auth);

                var values = form.Get("values");

                var newRegistro = new TblPuntosXFPago();

                JsonConvert.PopulateObject(values, newRegistro);

                //Guardamos registro
                _ctrl.Insertar(newRegistro);

                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK);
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
		[Route("api/PrmPuntosFormaPago/Actualizar")]
		public HttpResponseMessage Actualizar(TblPuntosXFPago TblPuntosXFPago)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				Ctrl_ParametrizacionPuntos _TblPuntosXFPago = new Ctrl_ParametrizacionPuntos(auth);

				TblPuntosXFPago = _TblPuntosXFPago.Actualizar(TblPuntosXFPago);


				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						TblPuntosXFPago.IntFormaPago,
						TblPuntosXFPago.IntValorTotal,
						TblPuntosXFPago.IntPuntos,
						TblPuntosXFPago.IntTipo,
						TblPuntosXFPago.IdSeguridad
					}
				};

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

        [JwtAuthentication]
        [HttpPut]
        [Route("api/PrmPuntosFormaPago/ActualizarPuntosFPago")]
        public HttpResponseMessage ActualizarPuntosFPago(FormDataCollection form)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Guid key = Guid.Parse(form.Get("key"));
                var values = form.Get("values");

                Ctrl_ParametrizacionPuntos _ctrl = new Ctrl_ParametrizacionPuntos(auth);

                var registro = _ctrl.ConsultarIdSeguridad(key);

                if (registro == null)
                {
                    throw new ApplicationException("No se encontro registro" + key);
                }

                JsonConvert.PopulateObject(values, registro);

                _ctrl.ActualizarAll(registro);

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Eliminar

        /// <summary>
        /// Método para eliminar registro de toma física por ID de seguridad
        /// </summary>
        /// <param name="IdSeguridad">ID de seguridad del registro a eliminar.</param>
        /// <returns>Objeto con los datos del registro eliminado.</returns>
        [JwtAuthentication]
		[HttpDelete]
		[Route("api/Parametrizacion/Eliminacion_Individual")]
		public HttpResponseMessage Eliminacion_Individual(Guid IdSeguridad)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				Ctrl_ParametrizacionPuntos _TblPuntosXFPago = new Ctrl_ParametrizacionPuntos(auth);

				TblPuntosXFPago TblPuntosXFPago = _TblPuntosXFPago.Eliminacion_Individual(IdSeguridad);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Imprimir,
					Datos = new
					{
						TblPuntosXFPago.IntFormaPago,
						TblPuntosXFPago.IntValorTotal,
						TblPuntosXFPago.IntPuntos,
						TblPuntosXFPago.IntTipo,
						TblPuntosXFPago.IdSeguridad

					}
				};

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}

		/// <summary>
		/// Método para eliminar registros de la parametrización de puntos.
		/// </summary>
		/// <param name="intIdPago">Código del registro a eliminar.</param>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpPut]
		[Route("api/PrmPuntosFormaPago/EliminarCodigos")]
		public HttpResponseMessage EliminarCodigos(List<Guid> lista_codigos)
		{
			try
			{
				ActualizarPermisoAplicacion();

				// Validar permisos
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				// Instanciar objeto 
				Ctrl_ParametrizacionPuntos PrmPuntos = new Ctrl_ParametrizacionPuntos(auth);
				List<TblPuntosXFPago> datos = PrmPuntos.Eliminar(lista_codigos);

				// Armar objeto respuesta
				var result = datos.Select(TblPuntosXFPago => new
				{
					TblPuntosXFPago.IntFormaPago,
					TblPuntosXFPago.IntValorTotal,
					TblPuntosXFPago.IntPuntos,
					TblPuntosXFPago.IntTipo,
					TblPuntosXFPago.IdSeguridad
				});

				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

        [JwtAuthentication]
        [HttpDelete]
        [Route("api/PrmPuntosFormaPago/EliminarPuntosFPago")]
        public HttpResponseMessage EliminarPuntosFPago(FormDataCollection form)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_ParametrizacionPuntos _ctrl = new Ctrl_ParametrizacionPuntos(auth);

                var key = Guid.Parse(form.Get("key"));

                _ctrl.Eliminacion_Individual(key);

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }
        #endregion

        #endregion

        #region TblPuntosXProducto

        #region Consultar
        [JwtAuthentication]
		[HttpGet]
		[Route("api/PrmPuntosPorProducto/Consultar")]
		public HttpResponseMessage ConsultarPrmProducto(string codigo_linea, string codigo_grupo, bool valida_permiso = true)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_PrmPuntosProducto _PrmPuntos = new Ctrl_PrmPuntosProducto(auth);

				List<TblPuntosXProductos> PrmPuntos = _PrmPuntos.ConsultarPuntosProducto(codigo_linea, codigo_grupo);

				object resultado;
				//Resultado de validación con permisos
				resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Imprimir,
					Datos = PrmPuntos.Select(d => new
					{
						d.StrTransaccion,
						d.StrLinea,
						d.StrGrupo,
						d.IntValorTotal,
						d.IntCantidad,
						d.IntPuntos,
						d.IdSeguridad

					})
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
        [Route("api/PrmPuntosPorProducto/ConsultarPuntosProducto")]
        public HttpResponseMessage ConsultarPuntosProducto(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_PrmPuntosProducto _objeto = new Ctrl_PrmPuntosProducto(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [Route("api/PrmPuntosPorProducto/ConsultarPuntosProducto")]
        [HttpGet]
        public HttpResponseMessage ConsultarPuntosProducto(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_PrmPuntosProducto _objeto = new Ctrl_PrmPuntosProducto(auth);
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
		[Route("api/PrmPuntosPorProducto/Insertar")]
		public HttpResponseMessage InsertarPrmProducto(TblPuntosXProductos TblPuntosXProductos)
		{

			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				Ctrl_PrmPuntosProducto _PrmPuntos = new Ctrl_PrmPuntosProducto(auth);

				//Guardamos registro
				TblPuntosXProductos PrmPuntos = _PrmPuntos.Insertar(TblPuntosXProductos);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Imprimir,
					Datos = new
					{

						TblPuntosXProductos.StrTransaccion,
						TblPuntosXProductos.StrLinea,
						TblPuntosXProductos.StrGrupo,
						TblPuntosXProductos.IntValorTotal,
						TblPuntosXProductos.IntCantidad,
						TblPuntosXProductos.IntPuntos,
						TblPuntosXProductos.IdSeguridad
					}
				};
				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}

        [JwtAuthentication]
        [HttpPost]
        [Route("api/PrmPuntosPorProducto/InsertarPuntosProducto")]
        public HttpResponseMessage InsertarPuntosProducto(FormDataCollection form)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_PrmPuntosProducto _ctrl = new Ctrl_PrmPuntosProducto(auth);

                var values = form.Get("values");

                var newRegistro = new TblPuntosXProductos();

                JsonConvert.PopulateObject(values, newRegistro);

                //Guardamos registro
                _ctrl.Insertar(newRegistro);

                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK);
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
		[Route("api/PrmPuntosPorProducto/Actualizar")]
		public HttpResponseMessage ActualizarPrmProducto(TblPuntosXProductos TblPuntosXProductos)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				Ctrl_PrmPuntosProducto _TblPuntosXProductos = new Ctrl_PrmPuntosProducto(auth);

				TblPuntosXProductos = _TblPuntosXProductos.Actualizar(TblPuntosXProductos);


				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						TblPuntosXProductos.StrTransaccion,
						TblPuntosXProductos.StrLinea,
						TblPuntosXProductos.StrGrupo,
						TblPuntosXProductos.IntValorTotal,
						TblPuntosXProductos.IntCantidad,
						TblPuntosXProductos.IntPuntos,
						TblPuntosXProductos.IdSeguridad
					}
				};

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

        [JwtAuthentication]
        [HttpPut]
        [Route("api/PrmPuntosPorProducto/ActualizarPuntosProducto")]
        public HttpResponseMessage ActualizarPuntosProducto(FormDataCollection form)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Guid key = Guid.Parse(form.Get("key"));
                var values = form.Get("values");

                Ctrl_PrmPuntosProducto _ctrl = new Ctrl_PrmPuntosProducto(auth);

                var registro = _ctrl.ConsultarIdSeguridad(key);

                if (registro == null)
                {
                    throw new ApplicationException("No se encontro registro" + key);
                }

                JsonConvert.PopulateObject(values, registro);

                _ctrl.ActualizarAll(registro);

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Eliminar
        /// <summary>
        /// Método para eliminar registro de toma física por ID de seguridad
        /// </summary>
        /// <param name="IdSeguridad">ID de seguridad del registro a eliminar.</param>
        /// <returns>Objeto con los datos del registro eliminado.</returns>
        [JwtAuthentication]
		[HttpDelete]
		[Route("api/PrmPuntosPorProducto/Eliminacion_Individual")]
		public HttpResponseMessage Eliminacion_IndividualPrmProducto(Guid IdSeguridad)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				Ctrl_PrmPuntosProducto _TblPuntosXProductos = new Ctrl_PrmPuntosProducto(auth);

				TblPuntosXProductos TblPuntosXProductos = _TblPuntosXProductos.Eliminacion_Individual(IdSeguridad);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Imprimir,
					Datos = new
					{
						TblPuntosXProductos.StrTransaccion,
						TblPuntosXProductos.StrLinea,
						TblPuntosXProductos.StrGrupo,
						TblPuntosXProductos.IntValorTotal,
						TblPuntosXProductos.IntCantidad,
						TblPuntosXProductos.IntPuntos,
						TblPuntosXProductos.IdSeguridad
					}
				};

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}

		/// <summary>
		/// Método para eliminar registros de la parametrización de puntos.
		/// </summary>
		/// <param name="intIdPago">Código del registro a eliminar.</param>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpDelete]
		[Route("api/PrmPuntosPorProducto/EliminarCodigos")]
		public HttpResponseMessage EliminarCodigosPrmProducto(List<Guid> lista_codigos)
		{
			try
			{
				ActualizarPermisoAplicacion();

				// Validar permisos
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				// Instanciar objeto 
				Ctrl_PrmPuntosProducto PrmPuntos = new Ctrl_PrmPuntosProducto(auth);
				List<TblPuntosXProductos> datos = PrmPuntos.Eliminar(lista_codigos);

				// Armar objeto respuesta
				var result = datos.Select(TblPuntosXProductos => new
				{
					TblPuntosXProductos.StrTransaccion,
					TblPuntosXProductos.StrLinea,
					TblPuntosXProductos.StrGrupo,
					TblPuntosXProductos.IntValorTotal,
					TblPuntosXProductos.IntCantidad,
					TblPuntosXProductos.IntPuntos,
					TblPuntosXProductos.IdSeguridad
				});

				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

        [JwtAuthentication]
        [HttpDelete]
        [Route("api/PrmPuntosPorProducto/EliminarPuntosProducto")]
        public HttpResponseMessage EliminarPuntosProducto(FormDataCollection form)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_PrmPuntosProducto _ctrl = new Ctrl_PrmPuntosProducto(auth);

                var key = Guid.Parse(form.Get("key"));

                _ctrl.Eliminacion_Individual(key);

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }
        #endregion

        #endregion


    }
}


