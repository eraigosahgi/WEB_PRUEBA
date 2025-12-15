using FworkHgi;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace HGIWebApi.Controllers
{
	public class TestApiController : ApiController
	{

		[HttpGet]
		[Route("api/Test")]
		public HttpResponseMessage Test()
		{
			try
			{

				if (ProbarParametrosDeConexion())
				{
					var datos = Cl_FuncionesBD.GetTransacciones();

					if (datos == null)
					{
						return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se pudo establecer la conexión, por favor revise que los parametros de conexión en el archivo web.config sean correctos");
					}
					//Respuesta exitosa
					return Request.CreateResponse(HttpStatusCode.OK, "Prueba Exitosa, con parametros y conexión.");
				}
				else
				{
					return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se pudo establecer la conexión, por favor revise que los parametros de conexión en el archivo web.config sean correctos");
				}
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}


		/// <summary>
		/// Probar parametros de conexion
		/// </summary>
		/// <returns></returns>
		public bool ProbarParametrosDeConexion()
		{
			try
			{
				Cl_VariablesGlobales.ServidorSQL = ConfigurationManager.AppSettings["Servidor_BD"].ToString();
			}
			catch (Exception)
			{
				throw new ApplicationException("Error: Revisar parametro Servidor_BD");
			}
			try
			{
				Cl_VariablesGlobales.BaseDatosSql = ConfigurationManager.AppSettings["BD"].ToString();
			}
			catch (Exception)
			{
				throw new ApplicationException("Error: Revisar parametro BD");
			}

			try
			{
				Cl_VariablesGlobales.UsrSql = ConfigurationManager.AppSettings["UserBD"].ToString();
			}
			catch (Exception)
			{
				throw new ApplicationException("Error: Revisar parametro BD");
			}

			try
			{
				Cl_VariablesGlobales.PwdSql = ConfigurationManager.AppSettings["PassBD"].ToString();
			}
			catch (Exception)
			{
				throw new ApplicationException("Error: Revisar parametro PassBD");
			}

			Cl_VariablesGlobales.ModoAut = 1;
			Cl_VariablesGlobales.IdAplicativo = 23;
			return true;
		}

	}
}
