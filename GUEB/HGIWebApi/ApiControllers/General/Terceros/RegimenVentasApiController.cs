using DevExtreme.AspNet.Mvc;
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

namespace HGIWebApi.ApiControllers.General.Terceros
{
	public class RegimenVentasApiController : ApiController
	{
		#region Consultar
		// GET: api/RegimenVentasApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/RegimenVentas/Consultar")]
		public HttpResponseMessage Consultar()
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				HGICtrlGeneral.Terceros.Ctrl_RegimenVentas _regimenventa = new HGICtrlGeneral.Terceros.Ctrl_RegimenVentas(auth);

				List<TblRegimenTrib> regimenventas = _regimenventa.Consultar();

				object resultado = regimenventas.Select(d => new
					{
						
						d.StrCodigoDian,
						d.PorRetIva,
						Codigo =d.IntIdRegimen.ToString(),
						Descripcion = d.StrDescripcion,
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
        /// Método para obtener la lista de los Régimenes de Venta con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/RegimenVentas/ConsultarNew")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, valida_permiso, Crud.Consultar, User);
                HGICtrlGeneral.Terceros.Ctrl_RegimenVentas _regimenVenta = new HGICtrlGeneral.Terceros.Ctrl_RegimenVentas(auth);
                var resultado = _regimenVenta.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de los Régimenes de Venta sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/RegimenVentas/ConsultarNew")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);
                HGICtrlGeneral.Terceros.Ctrl_RegimenVentas _regimenVenta = new HGICtrlGeneral.Terceros.Ctrl_RegimenVentas(auth);
                var resultado = _regimenVenta.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        #endregion
    }
}