using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Objects;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;
using HGICtrlGeneral.ImpuestosUnidades;

namespace HGIWebApi.ApiControllers
{
	public class TarifasRetencionesApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.TabladeRetenciónenlaFte;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_RetencionFuente, CodigosPermisosWS.Nomina_RetencionFuente };

        #region ActualizarPermisoAplicacion
        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 26:
                    CodigoOpcion = CodigosPermisos.PosTabladeRetenciónenlaFte;//Permiso POS
                    break;
                case 25:
                    CodigoOpcion = CodigosPermisos.NomTabladeRetenciónenlaFte;//Permiso Nomina
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.TabladeRetenciónenlaFte; //Permiso administrativo
                    break;
            }
        }
        #endregion

        #region Consultar
        // GET
        [JwtAuthentication]
		[HttpGet]
		[Route("api/TarifasRetencion/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasRetenciones _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasRetenciones(auth);

				List<TblRetencionFte> datos = _objeto.Consultar();

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Datos = datos.Select(d => new
						{
							d.IntIdRetencion,
							d.StrDescripcion,
							d.IntBase,
							d.IntPorcentaje,
							d.IntPorcentajePn,
							d.IntBaseIca,
							d.IntPorcentajeIca,							
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = datos.Select(d => new
					{
						Codigo = d.IntIdRetencion,
						Descripcion = d.StrDescripcion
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
        /// Método para obtener lista de Retención en la Fuente (RTE FTE) con paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <param name="valida_permiso"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/TarifasRetencion/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasRetenciones _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasRetenciones(auth);

                var resultado = _objeto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener lista de Retención en la Fuente (RTE FTE) sin paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/TarifasRetencion/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasRetenciones _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasRetenciones(auth);

                var resultado = _objeto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener lista de Retención en la Fuente (RTE FTE) con paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <param name="valida_permiso"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/TarifasRetencion/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasRetenciones _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasRetenciones(auth);

                var resultado = _objeto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener lista de Retención en la Fuente (RTE FTE) sin paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/TarifasRetencion/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasRetenciones _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasRetenciones(auth);

                var resultado = _objeto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        // GET: api/UnidadesApi
        [JwtAuthentication]
		[HttpGet]
		[Route("api/TarifasRetencion/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(string codigo)
		{
			try
			{
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasRetenciones _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasRetenciones(auth);

				TblRetencionFte datos = _objeto.Consultar(codigo);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IntBase,
						datos.IntBaseIca,
						datos.IntIdRetencion,
						datos.IntPorcentaje,
						datos.IntPorcentajeIca,
						datos.IntPorcentajePn,
						datos.StrDescripcion,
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

        #region Insertar
        [JwtAuthentication]
		[HttpPost]
		[Route("api/TarifasRetencion/Insertar")]
		public HttpResponseMessage Insertar(TblRetencionFte TblRetencionFte)
		{

			try
			{
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasRetenciones _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasRetenciones(auth);

                TblRetencionFte.IntIdRetencion = TblRetencionFte.IntIdRetencion.Trim();

                //Guardamos registro
                TblRetencionFte datos = _objeto.Insertar(TblRetencionFte);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IntIdRetencion,
						datos.StrDescripcion,
						datos.IntBase,
						datos.IntPorcentaje,
						datos.IntPorcentajePn,
						datos.IntBaseIca,
						datos.IntPorcentajeIca,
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
		[Route("api/TarifasRetencion/Actualizar")]
		public HttpResponseMessage Actualizar(TblRetencionFte TblRetencionFte, string codigo)
		{
			try
			{
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasRetenciones _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasRetenciones(auth);

				TblRetencionFte datos = _objeto.Actualizar(TblRetencionFte, codigo);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IntIdRetencion,
						datos.StrDescripcion,
						datos.IntBase,
						datos.IntPorcentaje,
						datos.IntPorcentajePn,
						datos.IntBaseIca,
						datos.IntPorcentajeIca,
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
		[Route("api/TarifasRetencion/Eliminar")]
		public HttpResponseMessage Eliminar(string codigo)
		{
			try
			{
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasRetenciones _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasRetenciones(auth);

				TblRetencionFte datos = _objeto.Consultar(codigo);

				datos = _objeto.Eliminar(datos);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IntIdRetencion,
						datos.StrDescripcion,
						datos.IntBase,
						datos.IntPorcentaje,
						datos.IntPorcentajePn,
						datos.IntBaseIca,
						datos.IntPorcentajeIca,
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
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se puede eliminar la tarifa de retención porque ya se encuentra asociada");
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
        [Route("Api/TarifasRetencion/Obtener")]
        public HttpResponseMessage Obtener(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El Código de la Tarifa de Retención es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_TarifasRetenciones ctrl_TarifasRetenciones = new Ctrl_TarifasRetenciones(auth);
                List<TblRetencionFte> datos = ctrl_TarifasRetenciones.ConsultarLista(codigo);

                List<HGIData.HGIServiciosWeb.RetencionFuente> resultado = (from item in datos select HGIData.HGIServiciosWeb.RetencionFuente.Convertir(item)).ToList();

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
