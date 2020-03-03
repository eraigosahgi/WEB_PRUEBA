using HGICtrlGeneral;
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

namespace HGIWebApi.ApiControllers.General.Formatos
{
	public class FormatosNetApiController : ApiController
	{

		// GET: api/FormatosNetApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/FormatosNet/Consultar")]
		public HttpResponseMessage Consultar(string codigo, string tipo)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_FormatosNet _formatosNet = new Ctrl_FormatosNet(auth);

				List<TblFormatosNet> formatos = _formatosNet.Consultar(codigo, tipo);

				object resultado;
				resultado = formatos.Select(d => new
				{

				});

				resultado = new
				{
					//auth.App_Opcion_Usuario.Ingresar,
					//auth.App_Opcion_Usuario.Editar,
					//auth.App_Opcion_Usuario.Eliminar,
					Datos = formatos.Select(d => new
					{
						d.BitDetalleGrupo,
						d.BitImprimeCartera,
						d.BitSeparaDoc,
						d.ByteFormato,
						d.ByteFormato1,
						d.ByteFormato2,
						d.IntActualizaValores,
						d.IntAgrupa,
						d.IntAgrupaDetalle,
						d.IntAnexoSoloTr,
						d.IntDestino,
						d.IntIdFormato,
						d.IntImprimeImagenes,
						d.IntNrCopias,
						d.IntNroRegistros,
						d.IntStickers,
						d.IntTipo,
						d.IntTipoCartera,
						d.StrMarcaAgua,
						d.StrNombre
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
		}


	}
}
