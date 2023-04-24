using HGICtrlGeneral;
using HGICtrlGeneral.Administrativo;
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
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Administrativo.Procesos
{

	public class PedidosApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.Pedidos;

		// GET: api/DocumentosApi
		[JwtAuthentication]
		[HttpPut]
		[Route("api/Pedidos/ProcesarPedidos")]
		public HttpResponseMessage ProcesarPedidos()
		{
			try
			{
				//Si es Pedidos es el permiso original

				CodigoOpcion = CodigosPermisos.Pedidos;

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);


				try
				{
					//	Actualmente happgi no maneja parametro de descarga pedido 
					//  con saldo cero esta en activo y happgi no lo maneja, por lo que se va a colocar en cero para que no lo haga
					//Se debe valida para que version se va a habilitar este parametro y se debe quitar de aqui.
					Ctrl_Empresas _empresa = new Ctrl_Empresas(auth);
					var datos = _empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);
					if (datos != null)
					{
						if (datos.IntPedidoCargaCeros == 1)
						{
							datos.IntPedidoCargaCeros = 0;
							_empresa.Edit(datos);
						}
					}

				}
				catch (Exception)
				{

				}


				//Proceso Pedidos
				try
				{
					Ctrl_Procesos proceso_Pedidos = new Ctrl_Procesos(auth);
					proceso_Pedidos.ProcesarPedidos();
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
