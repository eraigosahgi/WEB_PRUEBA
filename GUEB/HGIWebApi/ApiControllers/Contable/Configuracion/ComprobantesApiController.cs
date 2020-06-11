using HGICtrlContable.Configuracion;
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

namespace HGIWebApi.ApiControllers.Contable.Configuracion
{
	public class ComprobantesApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.Configuración;

		#region Consultar

		// GET: api/ComprobantesApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Comprobantes/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_Comprobantes ctrl_comprobantes = new Ctrl_Comprobantes(auth);
				List<TblComprobantes> datos = ctrl_comprobantes.Consultar();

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
							item.IntConsecutivo,
							item.IntContFecha,
							item.IntDiferencia,
							item.IntEmpresa,
							item.IntFinal,
							item.IntInicial,
							item.IntManConsecutivo,
							item.IntRegistros,
							item.StrDescripcion,
							item.StrIdComprobante
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = datos.Select(item => new
					{
						Codigo = item.StrIdComprobante,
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

		#endregion


	}
}
