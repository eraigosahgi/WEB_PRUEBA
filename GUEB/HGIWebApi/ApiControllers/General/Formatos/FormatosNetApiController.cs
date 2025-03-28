using DevExtreme.AspNet.Mvc;
using HGICtrlFormatos;
using HGICtrlGeneral;
using HGICtrlUtilidades;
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

namespace HGIWebApi.ApiControllers.General.Formatos
{
	public class FormatosNetApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.Formatos;

		/// <summary>
		/// actualiza el permiso según la aplicación actual del Token
		/// </summary>
		private void ActualizarPermisoAplicacion()
		{
			int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

			switch (aplicacion)
			{
                case 26:
                    CodigoOpcion = CodigosPermisos.PosFormatos;//Permiso POS
                    break;
                case 25:
					CodigoOpcion = CodigosPermisos.NomFormatos;//Permiso Contable
					break;
				case 24:
					CodigoOpcion = CodigosPermisos.ConFormatos;//Permiso Contable
					break;
				default:
					CodigoOpcion = CodigosPermisos.Formatos; //Permiso administrativo
					break;
			}
		}

		#region Consultar
		// GET: api/FormatosNetApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/FormatosNet/ConsultarTodo")]
		public HttpResponseMessage ConsultarTodo(bool valida_permiso = true)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_FormatosNet _formatosNet = new Ctrl_FormatosNet(auth);

				List<TblFormatosNet> datos = _formatosNet.Consultar();

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Datos = datos.Select(item => new
						{
							item.BitDetalleGrupo,
							item.BitImprimeCartera,
							item.BitSeparaDoc,
							item.ByteFormato,
							item.ByteFormato1,
							item.ByteFormato2,
							item.IntActualizaValores,
							item.IntAgrupa,
							item.IntAgrupaDetalle,
							item.IntAnexoSoloTr,
							item.IntDestino,
							item.IntIdFormato,
							item.IntImprimeImagenes,
							item.IntNrCopias,
							item.IntNroRegistros,
							item.IntStickers,
							item.IntTipo,
							item.IntTipoCartera,
							item.StrMarcaAgua,
							item.StrNombre,
							item.ByteFormatoWeb,
							item.IdSeguridad,
							item.IntTipoDiseno,
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = datos.Select(item => new
					{
						Codigo = item.IntIdFormato.ToString(),
						Descripcion = item.StrNombre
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

        /// <summary>
		/// Método para obtener la lista de Formatos con paginación.
		/// </summary>
		/// <returns></returns>
		[JwtAuthentication]
        [HttpGet]
        [Route("api/FormatosNet/ConsultarTodoNew")]
        public HttpResponseMessage ConsultarTodo(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_FormatosNet _formatosNet = new Ctrl_FormatosNet(auth);
                var resultado = _formatosNet.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
		/// Método para obtener la lista de Formatos sin paginación.
		/// </summary>
		/// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/FormatosNet/ConsultarTodoNew")]
        public HttpResponseMessage ConsultarTodo(DataSourceLoadOptions loadOptions)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Ctrl_FormatosNet _formatosNet = new Ctrl_FormatosNet(auth);
                var resultado = _formatosNet.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        /// <summary>
        /// Método para obtener la lista de Formatos por tipo con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/FormatosNet/ConsultarTipoNew")]
        public HttpResponseMessage ConsultarTipo(DataSourceLoadOptions loadOptions, int tipo, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_FormatosNet _formatosNet = new Ctrl_FormatosNet(auth);
                var resultado = _formatosNet.ObtenerTipo(loadOptions, tipo);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
		/// Método para obtener la lista de Formatos por tipo sin paginación.
		/// </summary>
		/// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/FormatosNet/ConsultarTipoNew")]
        public HttpResponseMessage ConsultarTipo(DataSourceLoadOptions loadOptions, int tipo)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Ctrl_FormatosNet _formatosNet = new Ctrl_FormatosNet(auth);
                var resultado = _formatosNet.ObtenerTipo(loadOptions, tipo);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        // GET: api/FormatosNetApi
        [JwtAuthentication]
		[HttpGet]
		[Route("api/FormatosNet/Consultar")]
		public HttpResponseMessage Consultar(string codigo, string tipo, bool valida_permiso = true)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_FormatosNet _formatosNet = new Ctrl_FormatosNet(auth);

				List<TblFormatosNet> datos = _formatosNet.Consultar(codigo, tipo);

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Datos = datos.Select(item => new
						{
							item.BitDetalleGrupo,
							item.BitImprimeCartera,
							item.BitSeparaDoc,
							item.ByteFormato,
							item.ByteFormato1,
							item.ByteFormato2,
							item.IntActualizaValores,
							item.IntAgrupa,
							item.IntAgrupaDetalle,
							item.IntAnexoSoloTr,
							item.IntDestino,
							item.IntIdFormato,
							item.IntImprimeImagenes,
							item.IntNrCopias,
							item.IntNroRegistros,
							item.IntStickers,
							item.IntTipo,
							item.IntTipoCartera,
							item.StrMarcaAgua,
							item.StrNombre,
							item.ByteFormatoWeb,
							item.IdSeguridad,
							item.IntTipoDiseno
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = datos.Select(item => new
					{
						Codigo = item.IntIdFormato.ToString(),
						Descripcion = item.StrNombre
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

        /// <summary>
		/// Método para obtener la lista de Formatos con paginación.
		/// </summary>
		/// <returns></returns>
		[JwtAuthentication]
        [HttpGet]
        [Route("api/FormatosNet/ConsultarNew")]
        public HttpResponseMessage Consultar(DataSourceLoadOptions loadOptions, int skip, int take, string codigo, string tipo, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_FormatosNet _formatosNet = new Ctrl_FormatosNet(auth);
                var resultado = _formatosNet.Consultar(loadOptions, codigo, tipo);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
		/// Método para obtener la lista de Formatos sin paginación.
		/// </summary>
		/// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/FormatosNet/ConsultarNew")]
        public HttpResponseMessage Consultar(DataSourceLoadOptions loadOptions, string codigo, string tipo)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Ctrl_FormatosNet _formatosNet = new Ctrl_FormatosNet(auth);
                var resultado = _formatosNet.Consultar(loadOptions, codigo, tipo);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        // GET: api/FormatosNetApi
        [JwtAuthentication]
		[HttpGet]
		[Route("api/FormatosNet/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(int codigo)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_FormatosNet _formatosNet = new Ctrl_FormatosNet(auth);

				TblFormatosNet datos = _formatosNet.Consultar(codigo);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.BitDetalleGrupo,
						datos.BitImprimeCartera,
						datos.BitSeparaDoc,
						datos.ByteFormato,
						datos.ByteFormato1,
						datos.ByteFormato2,
						datos.IntActualizaValores,
						datos.IntAgrupa,
						datos.IntAgrupaDetalle,
						datos.IntAnexoSoloTr,
						datos.IntDestino,
						datos.IntIdFormato,
						datos.IntImprimeImagenes,
						datos.IntNrCopias,
						datos.IntNroRegistros,
						datos.IntStickers,
						datos.IntTipo,
						datos.IntTipoCartera,
						datos.StrMarcaAgua,
						datos.StrNombre,
						datos.ByteFormatoWeb,
						datos.IdSeguridad,
						datos.IntTipoDiseno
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

		// GET: api/FormatosNetApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/FormatosNet/ConsultarIdSeguridad")]
		public HttpResponseMessage ConsultarIdSeguridad(Guid IdSeguridad)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_FormatosNet _formatosNet = new Ctrl_FormatosNet(auth);

				TblFormatosNet datos = _formatosNet.Consultar(IdSeguridad);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.BitDetalleGrupo,
						datos.BitImprimeCartera,
						datos.BitSeparaDoc,
						datos.ByteFormato,
						datos.ByteFormato1,
						datos.ByteFormato2,
						datos.IntActualizaValores,
						datos.IntAgrupa,
						datos.IntAgrupaDetalle,
						datos.IntAnexoSoloTr,
						datos.IntDestino,
						datos.IntIdFormato,
						datos.IntImprimeImagenes,
						datos.IntNrCopias,
						datos.IntNroRegistros,
						datos.IntStickers,
						datos.IntTipo,
						datos.IntTipoCartera,
						datos.StrMarcaAgua,
						datos.StrNombre,
						datos.ByteFormatoWeb,
						datos.IdSeguridad,
						datos.IntTipoDiseno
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

		// GET: api/FormatosNetApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/FormatosNet/ConsultarFormatoXml")]
		public HttpResponseMessage ConsultarFormatoXml(Guid IdSeguridad)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_FormatosNet _formatosNet = new Ctrl_FormatosNet(auth);

				string formato_xml = _formatosNet.ObtenerFormatoXml(IdSeguridad);

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, formato_xml);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		#endregion

		#region Insertar

		// POST: api/FormatosNetApi
		[JwtAuthentication]
		[HttpPost]
		[Route("api/FormatosNet/Insertar")]
		public HttpResponseMessage Insertar(TblFormatosNet TblFormatosNet)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				Ctrl_FormatosNet _objeto = new Ctrl_FormatosNet(auth);

				//Guardamos registro
				TblFormatosNet datos = _objeto.Insertar(TblFormatosNet);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.BitDetalleGrupo,
						datos.BitImprimeCartera,
						datos.BitSeparaDoc,
						datos.ByteFormato,
						datos.ByteFormato1,
						datos.ByteFormato2,
						datos.IntActualizaValores,
						datos.IntAgrupa,
						datos.IntAgrupaDetalle,
						datos.IntAnexoSoloTr,
						datos.IntDestino,
						datos.IntIdFormato,
						datos.IntImprimeImagenes,
						datos.IntNrCopias,
						datos.IntNroRegistros,
						datos.IntStickers,
						datos.IntTipo,
						datos.IntTipoCartera,
						datos.StrMarcaAgua,
						datos.StrNombre,
						datos.ByteFormatoWeb,
						datos.IdSeguridad,
						datos.IntTipoDiseno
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

		// Put: api/FormatosNetApi
		[JwtAuthentication]
		[HttpPut]
		[Route("api/FormatosNet/Actualizar")]
		public HttpResponseMessage Actualizar(TblFormatosNet TblFormatosNet)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				Ctrl_FormatosNet _objeto = new Ctrl_FormatosNet(auth);

				TblFormatosNet datos = _objeto.Actualizar(TblFormatosNet);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.BitDetalleGrupo,
						datos.BitImprimeCartera,
						datos.BitSeparaDoc,
						datos.ByteFormato,
						datos.ByteFormato1,
						datos.ByteFormato2,
						datos.IntActualizaValores,
						datos.IntAgrupa,
						datos.IntAgrupaDetalle,
						datos.IntAnexoSoloTr,
						datos.IntDestino,
						datos.IntIdFormato,
						datos.IntImprimeImagenes,
						datos.IntNrCopias,
						datos.IntNroRegistros,
						datos.IntStickers,
						datos.IntTipo,
						datos.IntTipoCartera,
						datos.StrMarcaAgua,
						datos.StrNombre,
						datos.ByteFormatoWeb,
						datos.IdSeguridad,
						datos.IntTipoDiseno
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


		#endregion

		#region Eliminar

		// DELETE: api/FormatosNetApi
		[JwtAuthentication]
		[HttpDelete]
		[Route("api/FormatosNet/Eliminar")]
		public HttpResponseMessage Eliminar(Guid IdSeguridad)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				Ctrl_FormatosNet _objeto = new Ctrl_FormatosNet(auth);

				TblFormatosNet datos = _objeto.Eliminar(IdSeguridad);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.BitDetalleGrupo,
						datos.BitImprimeCartera,
						datos.BitSeparaDoc,
						datos.ByteFormato,
						datos.ByteFormato1,
						datos.ByteFormato2,
						datos.IntActualizaValores,
						datos.IntAgrupa,
						datos.IntAgrupaDetalle,
						datos.IntAnexoSoloTr,
						datos.IntDestino,
						datos.IntIdFormato,
						datos.IntImprimeImagenes,
						datos.IntNrCopias,
						datos.IntNroRegistros,
						datos.IntStickers,
						datos.IntTipo,
						datos.IntTipoCartera,
						datos.StrMarcaAgua,
						datos.StrNombre,
						datos.ByteFormatoWeb,
						datos.IdSeguridad,
						datos.IntTipoDiseno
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

        #endregion

        #region Formatos Centralizados
        [JwtAuthentication]
        [HttpGet]
        [Route("api/FormatosNet/ConsultarFormatosCen")]
        public HttpResponseMessage ConsultarReportesPlantillas()
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                var edicion = auth.App_Edicion_Codigo;
                string empresa_identificacion = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_empresa_identificacion");
                string url_central = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_url");

                List<TblFormatosNet> obj_retorno = new List<TblFormatosNet>();

                Cl_ClienteRest<List<TblFormatosNet>> cliente_rest = new Cl_ClienteRest<List<TblFormatosNet>>(string.Format("{0}/api/FormatosNet/ConsultarFormatosCentralizado?empresa_identificacion={1}", url_central, empresa_identificacion), 1, "");
                try
                {
                    obj_retorno = cliente_rest.GET();
                }
                catch (Exception ex)
                {
                }

                Ctrl_FormatosNet Ctrl = new Ctrl_FormatosNet(auth);

                List<TblFormatosNet> formatos = new List<TblFormatosNet>();

                formatos.AddRange(obj_retorno);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = formatos.Select(datos => new
                    {
                        datos.BitDetalleGrupo,
                        datos.BitImprimeCartera,
                        datos.BitSeparaDoc,
                        datos.ByteFormato,
                        datos.ByteFormato1,
                        datos.ByteFormato2,
                        datos.IntActualizaValores,
                        datos.IntAgrupa,
                        datos.IntAgrupaDetalle,
                        datos.IntAnexoSoloTr,
                        datos.IntDestino,
                        datos.IntIdFormato,
                        datos.IntImprimeImagenes,
                        datos.IntNrCopias,
                        datos.IntNroRegistros,
                        datos.IntStickers,
                        datos.IntTipo,
                        datos.IntTipoCartera,
                        datos.StrMarcaAgua,
                        datos.StrNombre,
                        datos.ByteFormatoWeb,
                        datos.IdSeguridad,
                        datos.IntTipoDiseno
                    })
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
        /// Método para obtener la lista de Formatos con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/FormatosNet/ConsultarFormatosCentralizado")]
        public HttpResponseMessage ConsultarFormatosCentralizado(DataSourceLoadOptions loadOptions, int skip, int take, string empresa_identificacion, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ObtenerModeloFormatos();

                Ctrl_FormatosNet _formatosNet = new Ctrl_FormatosNet(auth);
                var resultado = _formatosNet.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
		/// Método para obtener la lista de Formatos sin paginación.
		/// </summary>
		/// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/FormatosNet/ConsultarFormatosCentralizado")]
        public HttpResponseMessage ConsultarFormatosCentralizado(DataSourceLoadOptions loadOptions, string empresa_identificacion, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ObtenerModeloFormatos();

                Ctrl_FormatosNet _formatosNet = new Ctrl_FormatosNet(auth);
                var resultado = _formatosNet.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Retorna el modelo de autenticacion para el manejo de los reportes
        /// </summary>
        /// <returns>ModeloAutenticacion</returns>
        public ModeloAutenticacion ObtenerModeloFormatos()
        {

            string formato_empresa_identificacion = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_empresa_identificacion");
            string formato_bd_servidor = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_servidor");
            string formato_bd_nombre = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_nombre");
            string formato_bd_usuario = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_usuario");
            string formato_bd_clave = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_clave");

            ModeloAutenticacion auth;
            MotorBd motor = new MotorBd();
            auth = new ModeloAutenticacion(formato_empresa_identificacion, formato_bd_servidor, formato_bd_nombre, formato_bd_usuario, formato_bd_clave, 1, 1, "1", motor);

            return auth;

        }


        #endregion
    }
}
