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
//using HGICtrlGeneral.Localizacion;
using WebApi.Jwt.Filters;
using static HGICtrlGeneral.Terceros.Ctrl_Terceros;

namespace HGIWebApi.ApiControllers
{
	public class TerceroApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.Terceros;
		/// <summary>
		/// actualiza el permiso según la aplicación actual del Token
		/// </summary>
		private void ActualizarPermisoAplicacion()
		{
			int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

			switch (aplicacion)
			{
				case 24:
					CodigoOpcion = CodigosPermisos.ConTerceros;//Permiso Contable
					break;
				default:
					CodigoOpcion = CodigosPermisos.Terceros; //Permiso administrativo
					break;
			}
		}

		#region Consultar
		// GET: api/TercerosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Terceros/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

				List<TblTerceros> terceros = new List<TblTerceros>();
				object terceros_genericos = null;

				object resultado;

				if (valida_permiso)
				{
					terceros = _tercero.Consultar();
				}
				else
				{
					terceros_genericos = _tercero.ConsultarControlGenerico();
				}


				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Datos = terceros.Select(d => new
						{
							d.IdSeguridad,
							d.StrIdTercero,
							d.IntDv,
							Identificacion = string.Format("{0} {1}", d.StrTipoId, d.StrIdTercero),
							d.StrApellido1,
							d.StrApellido2,
							d.StrNombre,
							d.StrNombre1,
							d.StrNombre2,
							d.StrNombreComercial,
							d.DatFechaIngreso,
							d.DatFechaAct,
							d.StrDireccion,
							d.StrTelefono,
							d.StrCelular,
							d.IntTipoTercero,
							d.StrVendedor,
							d.StrCiudad,
							//Nombre_ciudad = d.TblCiudades.StrDescripcion,
							d.StrTipoId,
							d.IntTipoPersona,
							d.StrMailFE,
							d.StrMail,
							d.StrWeb,
							d.StrCodPostal,
							d.IntRegimen,
							d.StrActividadEco,
							d.IntResp05,
							d.IntResp07,
							d.IntResp09,
							d.IntResp35,
							d.IntAutoRetenedor,
							d.IntGranContribuyente,
							d.StrParametro1,
							d.IntTEstado,
							d.StrLineaNegocio

						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = terceros_genericos;
				}

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}


		}


		// GET: api/TercerosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Terceros/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(string codigo_identificacion, bool valida_permiso = true)
		{
			try
			{

				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

				TblTerceros tercero = _tercero.Consultar(codigo_identificacion);

				object resultado;

				if (valida_permiso)
				{
					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Datos = new
						{
							tercero.IdSeguridad,
							tercero.StrIdTercero,
							tercero.IntDv,
							Identificacion = string.Format("{0} {1}", tercero.StrTipoId, tercero.StrIdTercero),
							tercero.StrApellido1,
							tercero.StrApellido2,
							tercero.StrNombre,
							tercero.StrNombre1,
							tercero.StrNombre2,
							tercero.StrNombreComercial,
							tercero.DatFechaIngreso,
							tercero.DatFechaAct,
							tercero.StrDireccion,
							tercero.StrTelefono,
							tercero.StrCelular,
							tercero.IntTipoTercero,
							tercero.StrVendedor,
							tercero.StrCiudad,
							//Nombre_ciudad = tercero.TblCiudades.StrDescripcion,
							tercero.StrTipoId,
							tercero.IntTipoPersona,
							tercero.StrMailFE,
							tercero.StrMail,
							tercero.StrWeb,
							tercero.StrCodPostal,
							tercero.IntRegimen,
							tercero.StrActividadEco,
							tercero.IntResp05,
							tercero.IntResp07,
							tercero.IntResp09,
							tercero.IntResp35,
							tercero.IntAutoRetenedor,
							tercero.IntGranContribuyente,
							tercero.StrParametro1,
							tercero.IntTEstado,
							tercero.StrLineaNegocio
						}
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = new
					{
						Codigo = tercero.StrIdTercero,
						Descripcion = tercero.StrNombre,
						IdSeguridad = tercero.IdSeguridad
					};

				}

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}


		}



		// GET: api/TercerosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Terceros/ConsultarConPaginacion")]
		public HttpResponseMessage ConsultarConPaginacion(int desde, int hasta)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

				List<TblTerceros> Terceros = _tercero.ConsultarConPaginacion(desde, hasta);
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = Terceros.Select(d => new
					{
						d.IdSeguridad,
						d.StrIdTercero,
						Identificacion = string.Format("{0} {1}", d.StrTipoId, d.StrIdTercero),
						d.IntDv,
						StrApellido1 = (string.IsNullOrEmpty(d.StrApellido1)) ? string.Empty : d.StrApellido1,
						StrApellido2 = (string.IsNullOrEmpty(d.StrApellido2)) ? string.Empty : d.StrApellido2,
						d.StrNombre,
						StrNombre1 = (string.IsNullOrEmpty(d.StrNombre1)) ? string.Empty : d.StrNombre1,
						StrNombre2 = (string.IsNullOrEmpty(d.StrNombre2)) ? string.Empty : d.StrNombre2,
						d.StrNombreComercial,
						d.DatFechaIngreso,
						d.DatFechaAct,
						d.StrDireccion,
						d.StrTelefono,
						d.StrCelular,
						d.IntTipoTercero,
						d.StrVendedor,
						d.StrCiudad,
						//Nombre_ciudad = d.TblCiudades.StrDescripcion,
						d.StrTipoId,
						d.IntTipoPersona,
						d.StrMailFE,
						d.StrMail,
						d.StrWeb,
						d.StrCodPostal,
						d.IntRegimen,
						d.StrActividadEco,
						d.IntResp05,
						d.IntResp07,
						d.IntResp09,
						d.IntResp35,
						d.IntAutoRetenedor,
						d.IntGranContribuyente,
						d.StrParametro1,
						d.IntTEstado,
						d.StrLineaNegocio

					})
				};

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

			//select datos).OrderByDescending(x => x.DatFechaDocumento).Skip(Desde).Take(Hasta).ToList();			
		}
		#endregion

		#region Actualizar
		[JwtAuthentication]
		[HttpPut]
		[Route("api/Terceros/Actualizar")]
		public HttpResponseMessage Actualizar(TblTerceros TblTercero)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);


				//Guardamos registro
				TblTerceros tercero = _tercero.Actualizar(TblTercero);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						tercero.IdSeguridad,
						tercero.StrIdTercero,
						tercero.IntDv,
						Identificacion = string.Format("{0} {1}", tercero.StrTipoId, tercero.StrIdTercero),
						tercero.StrApellido1,
						tercero.StrApellido2,
						tercero.StrNombre,
						tercero.StrNombre1,
						tercero.StrNombre2,
						tercero.StrNombreComercial,
						tercero.DatFechaIngreso,
						tercero.DatFechaAct,
						tercero.StrDireccion,
						tercero.StrTelefono,
						tercero.StrCelular,
						tercero.IntTipoTercero,
						tercero.StrVendedor,
						tercero.StrCiudad,
						//Nombre_ciudad = tercero.TblCiudades.StrDescripcion,
						tercero.StrTipoId,
						tercero.IntTipoPersona,
						tercero.StrMailFE,
						tercero.StrMail,
						tercero.StrWeb,
						tercero.StrCodPostal,
						tercero.IntRegimen,
						tercero.StrActividadEco,
						tercero.IntResp05,
						tercero.IntResp07,
						tercero.IntResp09,
						tercero.IntResp35,
						tercero.IntAutoRetenedor,
						tercero.IntGranContribuyente,
						tercero.StrParametro1,
						tercero.IntTEstado,
						tercero.StrLineaNegocio
					}
				};

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}
		#endregion


		[JwtAuthentication]
		[HttpPost]
		[Route("api/Terceros/Insertar")]
		public HttpResponseMessage Insertar(TblTerceros TblTercero)
		{

			try
			{

				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

				//Guardamos registro
				TblTerceros tercero = _tercero.Insertar(TblTercero);

				HGICtrlGeneral.Localizacion.Ctrl_Ciudades _ciudad = new HGICtrlGeneral.Localizacion.Ctrl_Ciudades(auth);
				TblCiudades ciudad = _ciudad.Consultar(TblTercero.StrCiudad);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						tercero.StrIdTercero,
						tercero.IdSeguridad,
						tercero.IntDv,
						Identificacion = string.Format("{0} {1}", tercero.StrTipoId, tercero.StrIdTercero),
						tercero.StrApellido1,
						tercero.StrApellido2,
						tercero.StrNombre,
						tercero.StrNombre1,
						tercero.StrNombre2,
						tercero.StrNombreComercial,
						tercero.DatFechaIngreso,
						tercero.DatFechaAct,
						tercero.StrDireccion,
						tercero.StrTelefono,
						tercero.StrCelular,
						tercero.IntTipoTercero,
						tercero.StrVendedor,
						tercero.StrCiudad,
						Nombre_ciudad = ciudad.StrDescripcion,
						tercero.StrTipoId,
						tercero.IntTipoPersona,
						tercero.StrMailFE,
						tercero.StrMail,
						tercero.StrWeb,
						tercero.StrCodPostal,
						tercero.IntRegimen,
						tercero.StrActividadEco,
						tercero.IntResp05,
						tercero.IntResp07,
						tercero.IntResp09,
						tercero.IntResp35,
						tercero.IntAutoRetenedor,
						tercero.IntGranContribuyente,
						tercero.StrParametro1,
						tercero.IntTEstado,
						tercero.StrLineaNegocio
					}
				};
				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}


		[JwtAuthentication]
		[HttpDelete]
		[Route("api/Terceros/Eliminar")]
		public HttpResponseMessage Eliminar(string codigo_identificacion)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

				TblTerceros tercero = _tercero.Consultar(codigo_identificacion);

				tercero = _tercero.Eliminar(tercero);

				if (tercero == null)
					throw new ApplicationException(string.Format("No se eliminó el registro {0}", codigo_identificacion));

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						tercero.IdSeguridad,
						tercero.StrIdTercero,
						tercero.IntDv,
						Identificacion = string.Format("{0} {1}", tercero.StrTipoId, tercero.StrIdTercero),
						tercero.StrApellido1,
						tercero.StrApellido2,
						tercero.StrNombre,
						tercero.StrNombre1,
						tercero.StrNombre2,
						tercero.StrNombreComercial,
						tercero.DatFechaIngreso,
						tercero.DatFechaAct,
						tercero.StrDireccion,
						tercero.StrTelefono,
						tercero.StrCelular,
						tercero.IntTipoTercero,
						tercero.StrVendedor,
						tercero.StrCiudad,
						////Nombre_ciudad = tercero.TblCiudades.StrDescripcion,
						tercero.StrTipoId,
						tercero.IntTipoPersona,
						tercero.StrMailFE,
						tercero.StrMail,
						tercero.StrWeb,
						tercero.StrCodPostal,
						tercero.IntRegimen,
						tercero.StrActividadEco,
						tercero.IntResp05,
						tercero.IntResp07,
						tercero.IntResp09,
						tercero.IntResp35,
						tercero.IntAutoRetenedor,
						tercero.IntGranContribuyente,
						tercero.StrParametro1,
						tercero.IntTEstado,
						tercero.StrLineaNegocio
					}
				};

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}


		// GET: api/TercerosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Terceros/ConfiguracionTerceroDocumento")]
		public HttpResponseMessage ConfiguracionTerceroDocumento(string codigo_identificacion)
		{
			try
			{

				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

				TblTerceros tercero = _tercero.Consultar(codigo_identificacion);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						tercero.StrIdTercero,
						tercero.StrNombre,
					}
				};

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}


		}

		// GET: api/TercerosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Terceros/ConsultarConPaginacionCG")]
		public HttpResponseMessage ConsultarConPaginacionCG(int desde, int hasta)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

				List<TblTerceros> Terceros = _tercero.ConsultarConPaginacion(desde, hasta);
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = Terceros.Select(d => new
					{
						d.IdSeguridad,
						d.StrIdTercero,
						Identificacion = string.Format("{0} {1}", d.StrTipoId, d.StrIdTercero),
						d.IntDv,
						StrApellido1 = (string.IsNullOrEmpty(d.StrApellido1)) ? string.Empty : d.StrApellido1,
						StrApellido2 = (string.IsNullOrEmpty(d.StrApellido2)) ? string.Empty : d.StrApellido2,
						d.StrNombre,
						StrNombre1 = (string.IsNullOrEmpty(d.StrNombre1)) ? string.Empty : d.StrNombre1,
						StrNombre2 = (string.IsNullOrEmpty(d.StrNombre2)) ? string.Empty : d.StrNombre2,
						d.StrNombreComercial,
						d.DatFechaIngreso,
						d.DatFechaAct,
						d.StrDireccion,
						d.StrTelefono,
						d.StrCelular,
						d.IntTipoTercero,
						d.StrVendedor,
						d.StrCiudad,
						//Nombre_ciudad = d.TblCiudades.StrDescripcion,
						d.StrTipoId,
						d.IntTipoPersona,
						d.StrMailFE,
						d.StrMail,
						d.StrWeb,
						d.StrCodPostal,
						d.IntRegimen,
						d.StrActividadEco,
						d.IntResp05,
						d.IntResp07,
						d.IntResp09,
						d.IntResp35,
						d.IntAutoRetenedor,
						d.IntGranContribuyente,
						d.StrParametro1,
						d.IntTEstado,
						d.StrLineaNegocio

					})
				};

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

			//select datos).OrderByDescending(x => x.DatFechaDocumento).Skip(Desde).Take(Hasta).ToList();			
		}


		// GET: api/TercerosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Terceros/CalcularDv")]
		public HttpResponseMessage CalcularDv(string codigo_identificacion)
		{
			try
			{

				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				var resultado = new
				{
					dv = Cl_Generales.CalculoDv(codigo_identificacion)
				};

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}


		}


	}
}