using HGICtrlAdministrativo.Movimientos;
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

namespace HGIWebApi.ApiControllers.Administrativo.Movimientos
{
	public class DocPagosApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.Documentos;//Se dee crear la opcion de DocPagos

		[JwtAuthentication]
		[HttpGet]
		[Route("api/DocPagos/ConsultaGeneral")]
		public HttpResponseMessage ConsultaGeneral(string codigo_transaccion, DateTime fecha_inicial, DateTime fecha_final, string numero_documento, string tercero)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_DocPagos _documento = new Ctrl_DocPagos(auth);

				List<TblDocPagos> documentos = _documento.ConsultarGeneral(codigo_transaccion, fecha_inicial, fecha_final, numero_documento, tercero);

				object resultado;
				//Resultado de validación con permisos
				resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Imprimir,
					Datos = documentos.Select(d => new
					{
						d.IdSeguridad,
						IntTransaccion = string.Format("{0}-{1}", d.IntTipoRecibo, d.TblTransacciones.StrDescripcion),
						StrTransaccion = d.IntTipoRecibo,
						IntDocumento = string.Format("{0}{1}", (string.IsNullOrEmpty(d.TblTransacciones.StrPrefijo) ? "" : string.Format("{0} - ", d.TblTransacciones.StrPrefijo)), d.IntPago),
						d.DatFecha,
						//d.DatVencimiento,
						//d.IntDocRef,
						d.StrTercero,
						Nombre_Tercero = (d.TblTerceros != null) ? d.TblTerceros.StrNombre : "",
						//IntValor = d.IntValor * d.TblTransacciones.IntOperacionDoc,
						//IntTotal = d.IntTotal * d.TblTransacciones.IntOperacionDoc,
						//IntValor1 = d.IntValor1 * d.TblTransacciones.IntOperacionDoc,
						//IntValor2 = d.IntValor2 * d.TblTransacciones.IntOperacionDoc,
						//IntValor3 = d.IntValor3 * d.TblTransacciones.IntOperacionDoc,
						//IntValor4 = d.IntValor4 * d.TblTransacciones.IntOperacionDoc,
						//IntSubtotal = d.IntSubtotal * d.TblTransacciones.IntOperacionDoc,
						//IntIva = d.IntIva * d.TblTransacciones.IntOperacionDoc,
						//IntRetIva = d.IntRetIva * d.TblTransacciones.IntOperacionDoc,
						//IntRetIca = d.IntRetIca * d.TblTransacciones.IntOperacionDoc,
						//IntRetFte = d.IntRetFte * d.TblTransacciones.IntOperacionDoc,
						//d.StrPlazo,
						//d.StrFormaDePagoDian,
						//d.IntPorDescuento,
						//IntDDescuento = d.IntDDescuento * d.TblTransacciones.IntOperacionDoc,
						//IntVrImpuesto1 = d.IntVrImpuesto1 * d.TblTransacciones.IntOperacionDoc,
						//IntNeto = d.IntNeto * d.TblTransacciones.IntOperacionDoc,
						//d.StrReferencia1,


					})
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


	}
}
