using HGICtrlContable.Procesos;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Contable.Procesos
{
	public class ActualizaMovimientoApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.ConActualizaMovimiento;

		// GET: api/DocumentosApi
		[JwtAuthentication]
		[HttpPut]
		[Route("api/ActualizaMovimiento/Actualizar")]
		public HttpResponseMessage Actualizar()
		{
			try
			{
				//Si es Pedidos es el permiso original

				CodigoOpcion = CodigosPermisos.ConActualizaMovimiento;

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				//Proceso Pedidos
				try
				{
					Ctrl_ProcesosContable proceso = new Ctrl_ProcesosContable(auth);
					proceso.Actualizar_Movimiento();
				}
				catch (Exception ex)
				{
					List<MensajeResultado> lista_inconsistencias = new List<MensajeResultado>();

					MensajeResultado mensaje_resultado = new MensajeResultado();
					string datos = string.Empty;

					string[] resultado = ex.Message.Split('|');

					foreach (var item in resultado)
					{
						if (!item.Equals("Inconsistencia: "))
						{
							mensaje_resultado = new MensajeResultado();
							mensaje_resultado.Mensaje = item.Replace("\r\n", "<br>");
							lista_inconsistencias.Add(mensaje_resultado);
						}
					}
					var mensaje = JsonConvert.SerializeObject(lista_inconsistencias);
					return Request.CreateResponse(HttpStatusCode.OK, mensaje);
				}

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, "Proceso Realizado con Existo");
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}
		public class MensajeResultado
		{
			public string Mensaje { get; set; }

		}


	}
}