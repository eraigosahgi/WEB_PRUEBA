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

namespace HGIWebApi.ApiControllers.Administrativo.Movimientos
{
	public class ConceptosDocAdicionalDIANApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.Documentos;

        #region Consultar
        [JwtAuthentication]
		[HttpGet]
		[Route("api/ConceptosDocAdicionalDIAN/Consultar")]
		public HttpResponseMessage Consultar()
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlAdministrativo.Movimientos.Ctrl_ConceptosDocAdicionalDIAN _conceptos = new HGICtrlAdministrativo.Movimientos.Ctrl_ConceptosDocAdicionalDIAN(auth);

				List<TblConceptosDocAdicionalDIAN> conceptos = _conceptos.Consultar();

				if (conceptos == null)
				{
					throw new ApplicationException("No se encontraron datos los conceptos Adicionales DIAN");
				}

				object resultado;
				//Resultado de validación con permisos
				resultado = conceptos.Select(d => new
				{
					Codigo = d.StrIdCodigo.ToString(),
					Descripcion = d.StrDescripcion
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
        /// Método para obtener la lista de Conceptos de documento adicional DIAN con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/ConceptosDocAdicionalDIAN/ConsultarNew")]
        public HttpResponseMessage Consultar(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                HGICtrlAdministrativo.Movimientos.Ctrl_ConceptosDocAdicionalDIAN _conceptos = new HGICtrlAdministrativo.Movimientos.Ctrl_ConceptosDocAdicionalDIAN(auth);
                var resultado = _conceptos.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Conceptos de documento adicional DIAN sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/ConceptosDocAdicionalDIAN/ConsultarNew")]
        public HttpResponseMessage Consultar(DataSourceLoadOptions loadOptions)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                HGICtrlAdministrativo.Movimientos.Ctrl_ConceptosDocAdicionalDIAN _conceptos = new HGICtrlAdministrativo.Movimientos.Ctrl_ConceptosDocAdicionalDIAN(auth);
                var resultado = _conceptos.Obtener(loadOptions);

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