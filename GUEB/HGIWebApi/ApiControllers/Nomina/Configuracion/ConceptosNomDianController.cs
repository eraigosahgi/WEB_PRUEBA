using DevExtreme.AspNet.Mvc;
using HGICtrlNomina.Configuracion;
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

namespace HGIWebApi.ApiControllers.Nomina.Configuracion
{
    public class ConceptosNomDIANController : ApiController
    {
		private string CodigoOpcion = CodigosPermisos.ConceptosNomina;

		#region Consultar

		[JwtAuthentication]
		[HttpGet]
		[Route("api/ConceptosNomDIAN/Consultar")]
		public HttpResponseMessage Consultar(int operacion, bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_ConceptosNomDIAN ctrl_conceptos = new Ctrl_ConceptosNomDIAN(auth);
				List<TblConceptosNomDIAN> datos = ctrl_conceptos.Consultar(operacion);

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
							item.IdSeguridad,
							item.IntOperacion,
							item.StrDescripcion,
							item.StrIdCodigoDian
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = datos.Select(item => new
					{
						Codigo = item.StrIdCodigoDian,
						Descripcion = item.StrDescripcion
					});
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

        /// <summary>
        /// Método para obtener la lista de Conceptos DIAN con paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <param name="operacion"></param>
        /// <param name="valida_permiso"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/ConceptosNomDIAN/ConsultarNew")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, int operacion, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_ConceptosNomDIAN _conceptosDIAN = new Ctrl_ConceptosNomDIAN(auth);
                var resultado = _conceptosDIAN.Obtener(loadOptions, operacion);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Conceptos DIAN sin paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="operacion"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/ConceptosNomDIAN/ConsultarNew")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int operacion)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Ctrl_ConceptosNomDIAN _conceptosDIAN = new Ctrl_ConceptosNomDIAN(auth);
                var resultado = _conceptosDIAN.Obtener(loadOptions, operacion);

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
