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
	public class TarifasIvaApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.TarifasdeIva;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_TarifasIva };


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
                    CodigoOpcion = CodigosPermisos.PosTarifasdeIva;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.TarifasdeIva; //Permiso administrativo
                    break;
            }
        }
        #endregion

        // GET
        [JwtAuthentication]
		[HttpGet]
		[Route("api/TarifasIva/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{

                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva(auth);

				List<TblIvas> datos = _objeto.Consultar();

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
							d.IntIdIva,
							d.StrDescripcion,
							intValor = d.intValor,
							intValor2 = d.intValor2,
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = datos.Select(d => new
					{
						Codigo = d.IntIdIva,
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

        #region ObtenerLista

        [JwtAuthentication]
        [HttpGet]
        [Route("api/TarifasIva/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva(auth);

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
        [Route("api/TarifasIva/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva(auth);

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
        [Route("api/TarifasIva/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva(auth);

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
        [Route("api/TarifasIva/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva(auth);

                var resultado = _objeto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        #endregion

        #region Consultar
        // GET: api/UnidadesApi
        [JwtAuthentication]
		[HttpGet]
		[Route("api/TarifasIva/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(string codigo)
		{
			try
			{
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva(auth);

				TblIvas datos = _objeto.Consultar(codigo);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IntIdIva,
						datos.StrDescripcion,
						intValor = datos.intValor,
						intValor2 = datos.intValor2,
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
		[Route("api/TarifasIva/Insertar")]
		public HttpResponseMessage Insertar(TblIvas objeto)
		{

			try
			{
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva(auth);

                objeto.IntIdIva = objeto.IntIdIva.Trim();

                //Guardamos registro
                TblIvas datos = _objeto.Insertar(objeto);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IntIdIva,
						datos.StrDescripcion,
						intValor = datos.intValor,
						intValor2 = datos.intValor2,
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
		[Route("api/TarifasIva/Actualizar")]
		public HttpResponseMessage Actualizar(TblIvas objeto, string codigo)
		{
			try
			{
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva(auth);

				TblIvas datos = _objeto.Actualizar(objeto, codigo);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IntIdIva,
						datos.StrDescripcion,
						intValor = datos.intValor,
						intValor2 = datos.intValor2,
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
		[Route("api/TarifasIva/Eliminar")]
		public HttpResponseMessage Eliminar(string codigo)
		{
			try
			{
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva(auth);

				TblIvas datos = _objeto.Consultar(codigo);

				datos = _objeto.Eliminar(datos);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IntIdIva,
						datos.StrDescripcion,
						intValor = datos.intValor,
						intValor2 = datos.intValor2,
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
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se puede eliminar la tarifa de iva porque ya se encuentra asociada");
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
        [Route("Api/TarifasIva/Obtener")]
        public HttpResponseMessage Obtener(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El Código de la Tarifa Iva es obligatorio.");


                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_TarifasIva ctrl_TarifasIva = new Ctrl_TarifasIva(auth);
                List<TblIvas> datos = ctrl_TarifasIva.ConsultarCodigo(codigo);

                List<HGIData.HGIServiciosWeb.Iva> resultado = (from item in datos select HGIData.HGIServiciosWeb.Iva.Convertir(item)).ToList();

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
