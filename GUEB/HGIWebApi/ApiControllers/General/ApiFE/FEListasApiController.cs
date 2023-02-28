using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.General.ApiFE
{
	public class FEListasApiController : ApiController
	{
		// GET: api/FEListasApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/FEListasApi/Consultar")]
		public HttpResponseMessage Consultar(string codigo_lista)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				HGICtrlGeneral.ApiFE.Ctrl_FEListas _objeto = new HGICtrlGeneral.ApiFE.Ctrl_FEListas(auth);

				// obtiene el parámetro de configuración para consultar la URL de Plataforma
				string ruta_plataforma_servicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");

				List<HGInetFeAPI.ServicioListaFe.ListaFE> datos = _objeto.Consultar(ruta_plataforma_servicios, codigo_lista);

				//Resultado de validación sin permisos
				var resultado = datos.Select(d => new
				{
					Codigo = d.CodigoItem,
					Descripcion = d.DescripcionItem
				});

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

        /// <summary>
        /// Método para obtener datos desde la DIAN de forma paginada.
        /// </summary>
        /// <returns></returns>
		[JwtAuthentication]
		[HttpGet]
		[Route("api/FEListasApi/ConsultarListaNew")]
		public HttpResponseMessage Consultar(string codigo_lista, DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, valida_permiso, Crud.Consultar, User);

				HGICtrlGeneral.ApiFE.Ctrl_FEListas _objeto = new HGICtrlGeneral.ApiFE.Ctrl_FEListas(auth);

				// obtiene el parámetro de configuración para consultar la URL de Plataforma
				string ruta_plataforma_servicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");

				List<HGInetFeAPI.ServicioListaFe.ListaFE> datos = _objeto.Consultar(ruta_plataforma_servicios, codigo_lista);
	
				var  result = Obtener(loadOptions, datos);

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, result);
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

        /// <summary>
        /// Método para obtener la lista completa de datos desde la DIAN.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/FEListasApi/ConsultarListaNew")]
        public HttpResponseMessage Consultar(string codigo_lista, DataSourceLoadOptions loadOptions)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

                HGICtrlGeneral.ApiFE.Ctrl_FEListas _objeto = new HGICtrlGeneral.ApiFE.Ctrl_FEListas(auth);

                // obtiene el parámetro de configuración para consultar la URL de Plataforma
                string ruta_plataforma_servicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");

                List<HGInetFeAPI.ServicioListaFe.ListaFE> datos = _objeto.Consultar(ruta_plataforma_servicios, codigo_lista);

                var result = Obtener(loadOptions, datos);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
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

        public class ListaGenerica
		{
			public string Codigo { get; set; }
			public string Descripcion { get; set; }

		}

        /// <summary>
        /// Método que permite obtener datos servicios externos y usarlos en la lista filtrable de DevExpress.
        /// </summary>
        /// <returns></returns>
		public LoadResult Obtener(DataSourceLoadOptions loadOptions, List<HGInetFeAPI.ServicioListaFe.ListaFE> datos)
		{
			try
			{
				LoadResult resultado = new LoadResult();

				try
				{
					resultado = DataSourceLoader.Load(datos, loadOptions);

					return resultado;
				}
				catch (Exception ex)
				{
					throw new ApplicationException(ex.Message);
				}
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

	}
}
