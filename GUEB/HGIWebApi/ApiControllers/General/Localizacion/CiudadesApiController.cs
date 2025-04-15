using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.Localizacion;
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

namespace HGIWebApi.ApiControllers
{
	public class CiudadesApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.Ciudades;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Ciudades, CodigosPermisosWS.Nomina_Ciudades, CodigosPermisosWS.Contable_Ciudades };

        #region ActualizarPermisoAplicacion
        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
		{
			int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

			switch (aplicacion)
			{               
				case 24:
					CodigoOpcion = CodigosPermisos.ConCiudades; //Permiso Contabilidad
					break;
				case 25:
					CodigoOpcion = CodigosPermisos.NomCiudades;//Permiso Nomina
					break;
				case 26:
					CodigoOpcion = CodigosPermisos.PosCiudades;//Permiso POS
					break;
				case 27:
					CodigoOpcion = CodigosPermisos.CrmCiudades;//Permiso CRM
					break;
				default:
					CodigoOpcion = CodigosPermisos.Ciudades; //Permiso administrativo
					break;
				
			}
		}
		#endregion

		#region Ecommerce
		// GET: api/CiudadesApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/CiudadesEcommerce/ConsultarCiudades")]
		public HttpResponseMessage ConsultarCiudades()
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				HGICtrlGeneral.Localizacion.Ctrl_Ciudades _ciudad = new HGICtrlGeneral.Localizacion.Ctrl_Ciudades(auth);

				List<TblCiudades> ciudades = _ciudad.Consultar();

				object resultado;

				resultado = ciudades.Select(d => new
				{
					Codigo = d.StrIdCiudad,
					Descripcion = d.StrDescripcion,
				});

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
		[Route("api/CiudadesEcommerce/ConsultarDepartamentosEcommerce")]
		public HttpResponseMessage ConsultarDepartamentosEcommerce()
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_Departamentos _objeto = new Ctrl_Departamentos(auth);

				List<TblDepartamento> datos = _objeto.Consultar();
				var resultado =
					datos.Select(d => new
					{
						Codigo = d.StrIdCodigo,
						Descripcion = d.StrDescripcion,
					});

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		// GET: api/CiudadesApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/CiudadesEcommerce/ConsultarPorDepartamento")]
		public HttpResponseMessage ConsultarPorDepartamento(string departamento)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				HGICtrlGeneral.Localizacion.Ctrl_Ciudades _ciudad = new HGICtrlGeneral.Localizacion.Ctrl_Ciudades(auth);

				List<TblCiudades> ciudades = _ciudad.ConsultarPorDepartamento(departamento);

				object resultado;

				resultado = ciudades.Select(d => new
				{
					Codigo = d.StrIdCiudad,
					Descripcion = d.StrDescripcion,
					Divipola = d.StrDivipola,
				});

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

		#region Consultar
		// GET: api/CiudadesApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Ciudades/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				HGICtrlGeneral.Localizacion.Ctrl_Ciudades _ciudad = new HGICtrlGeneral.Localizacion.Ctrl_Ciudades(auth);

				List<TblCiudades> ciudades = _ciudad.Consultar();

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Datos = ciudades.Select(d => new
						{
							d.StrIdCiudad,
							d.StrDescripcion,
							d.StrZona,
							d.StrDivipola,
							d.StrMunicipio,
							d.StrDepartamento,
							d.StrPais,
							d.StrCodigoPaisIso,
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = ciudades.Select(d => new
					{
						Codigo = d.StrIdCiudad,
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

        /// <summary>
        /// Método para obtener la lista de Ciudades con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Ciudades/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                HGICtrlGeneral.Localizacion.Ctrl_Ciudades _objeto = new HGICtrlGeneral.Localizacion.Ctrl_Ciudades(auth);
                var resultado = _objeto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Ciudades sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Ciudades/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                HGICtrlGeneral.Localizacion.Ctrl_Ciudades _objeto = new HGICtrlGeneral.Localizacion.Ctrl_Ciudades(auth);
                var resultado = _objeto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Ciudades con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Ciudades/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                HGICtrlGeneral.Localizacion.Ctrl_Ciudades _objeto = new HGICtrlGeneral.Localizacion.Ctrl_Ciudades(auth);
                var resultado = _objeto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Ciudades sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Ciudades/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                HGICtrlGeneral.Localizacion.Ctrl_Ciudades _objeto = new HGICtrlGeneral.Localizacion.Ctrl_Ciudades(auth);
                var resultado = _objeto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        // GET: api/CiudadesApi
        [JwtAuthentication]
		[HttpGet]
		[Route("api/Ciudades/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(string codigo_ciudad)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.Localizacion.Ctrl_Ciudades _ciudad = new HGICtrlGeneral.Localizacion.Ctrl_Ciudades(auth);

				TblCiudades ciudad = _ciudad.Consultar(codigo_ciudad);
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						ciudad.StrIdCiudad,
						ciudad.StrDescripcion,
						ciudad.StrCodigoPaisIso,
						ciudad.StrDepartamento,
						ciudad.StrDivipola,
						ciudad.StrMunicipio,
						ciudad.StrPais,
						ciudad.StrZona,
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

		[JwtAuthentication]
		[HttpGet]
		[Route("api/Ciudades/ConsultarDivisionesPoliticas")]
		public HttpResponseMessage ConsultarDivisionesPoliticas()
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

				Ctrl_Divipola _objeto = new Ctrl_Divipola(auth);

				List<TblDivipola> datos = _objeto.Consultar();
				var resultado = datos.Select(d => new
				{
					Codigo = d.StrIdCodigo,
					Descripcion = d.StrDescripcion,
				});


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
        /// Método para obtener la lista de Ciudades con Divisiones Políticas con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Ciudades/ConsultarDivisionesPoliticasNew")]
        public HttpResponseMessage ConsultarDivisionesPoliticas(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Divipola _objeto = new Ctrl_Divipola(auth);
                var resultado = _objeto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Ciudades con Divisiones Políticas sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Ciudades/ConsultarDivisionesPoliticasNew")]
        public HttpResponseMessage ConsultarDivisionesPoliticas(DataSourceLoadOptions loadOptions)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Ctrl_Divipola _objeto = new Ctrl_Divipola(auth);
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
		[Route("api/Ciudades/ConsultarDepartamentos")]
		public HttpResponseMessage ConsultarDepartamentos()
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

				Ctrl_Departamentos _objeto = new Ctrl_Departamentos(auth);

				List<TblDepartamento> datos = _objeto.Consultar();
				var resultado =
					datos.Select(d => new
					{
						Codigo = d.StrIdCodigo,
						Descripcion = d.StrDescripcion,
					});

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
        /// Método para obtener la lista de Departamentos con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Ciudades/ConsultarDepartamentosNew")]
        public HttpResponseMessage ConsultarDepartamentos(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Departamentos _objeto = new Ctrl_Departamentos(auth);
                var resultado = _objeto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Departamentos sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Ciudades/ConsultarDepartamentosNew")]
        public HttpResponseMessage ConsultarDepartamentos(DataSourceLoadOptions loadOptions)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Ctrl_Departamentos _objeto = new Ctrl_Departamentos(auth);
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
		[Route("api/Ciudades/ConsultarDivipolaPorCodigo")]
		public HttpResponseMessage ConsultarDivipolaPorCodigo(string codigo_ciudad)
		{
			try
			{


				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

				Ctrl_Divipola _objeto = new Ctrl_Divipola(auth);

				TblDivipola datos = _objeto.Consultar(codigo_ciudad);
				var resultado = new
				{
					Codigo = datos.StrIdCodigo,
					Descripcion = datos.StrDescripcion,
					datos.StrDepartamento,
					datos.StrCiudad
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


		#region Insertar

		[JwtAuthentication]
		[HttpPost]
		[Route("api/Ciudades/Insertar")]
		public HttpResponseMessage Insertar(TblCiudades TblCiudades)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				Ctrl_Ciudades _objeto = new Ctrl_Ciudades(auth);

                TblCiudades.StrIdCiudad = TblCiudades.StrIdCiudad.Trim();

                //Guardamos registro
                TblCiudades datos = _objeto.Insertar(TblCiudades);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.StrIdCiudad,
						datos.StrDescripcion,
						datos.StrZona,
						datos.StrDivipola,
						datos.StrMunicipio,
						datos.StrDepartamento,
						datos.StrPais,
						datos.StrCodigoPaisIso,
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
		[Route("api/Ciudades/Actualizar")]
		public HttpResponseMessage Actualizar(TblCiudades TblCiudades)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				Ctrl_Ciudades _objeto = new Ctrl_Ciudades(auth);

				TblCiudades datos = _objeto.Actualizar(TblCiudades);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.StrIdCiudad,
						datos.StrDescripcion,
						datos.StrZona,
						datos.StrDivipola,
						datos.StrMunicipio,
						datos.StrDepartamento,
						datos.StrPais,
						datos.StrCodigoPaisIso,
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

		[JwtAuthentication]
		[HttpDelete]
		[Route("api/Ciudades/Eliminar")]
		public HttpResponseMessage Eliminar(string StrIdCiudad)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				Ctrl_Ciudades _objeto = new Ctrl_Ciudades(auth);

				TblCiudades datos = _objeto.Consultar(StrIdCiudad);

				datos = _objeto.Eliminar(datos);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.StrIdCiudad,
						datos.StrDescripcion,
						datos.StrZona,
						datos.StrDivipola,
						datos.StrMunicipio,
						datos.StrDepartamento,
						datos.StrPais,
						datos.StrCodigoPaisIso,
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
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se puede eliminar la ciudad porque ya se encuentra asociada");
                    }
                }
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}

        #endregion

        #region Servicios web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Ciudades/Obtener")]
        public HttpResponseMessage Obtener(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El Código de la Ciudad es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Ciudades ctrl_Ciudades = new Ctrl_Ciudades(auth);
                List<TblCiudades> datos = ctrl_Ciudades.ConsultarCodigo(codigo);

                List<HGIData.HGIServiciosWeb.Ciudad> resultado = (from item in datos select HGIData.HGIServiciosWeb.Ciudad.Convertir(item)).ToList();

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