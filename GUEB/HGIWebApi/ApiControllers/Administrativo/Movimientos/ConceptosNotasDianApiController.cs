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
	public class ConceptosNotasDianApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.Documentos;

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
                    CodigoOpcion = CodigosPermisos.PosDocumentos;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Documentos; //Permiso administrativo
                    break;
            }
        }
        #endregion

        // GET: api/DocumentosApi
        [JwtAuthentication]
		[HttpGet]
		[Route("api/ConceptosNotasDIAN/Consultar")]
		public HttpResponseMessage Consultar(int tipo_documento)
		{
			try
			{
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlAdministrativo.Movimientos.Ctrl_ConceptosNotasDIAN _conceptos = new HGICtrlAdministrativo.Movimientos.Ctrl_ConceptosNotasDIAN(auth);


				//Validacion para Nota Soporte
				if (tipo_documento == TipoDocumentoElectronico.NotaDocumetoSoporte.GetHashCode())
				{
					tipo_documento = TipoDocumentoElectronico.NotaCredito.GetHashCode();
				}

                //Validacion para Nota Credito No Referenciada
                if (tipo_documento == TipoDocumentoElectronico.NotaCreditoNoReferenciada.GetHashCode())
                {
                    tipo_documento = TipoDocumentoElectronico.NotaCredito.GetHashCode();
                }

                //Validacion para Nota POS electronico
                if (tipo_documento == TipoDocumentoElectronico.NotaPOSelectronico.GetHashCode())
                {
                    tipo_documento = TipoDocumentoElectronico.NotaCredito.GetHashCode();
                }

                List<TblConceptosNotasDIAN> conceptos = _conceptos.Consultar(tipo_documento);

				if (conceptos == null)
				{
					throw new ApplicationException("No se encontraron datos los conceptos DIAN");
				}

				object resultado;
				//Resultado de validación con permisos
				resultado = conceptos.Select(d => new
				{
					Codigo = d.IntIdCodigo.ToString(),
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
	}
}