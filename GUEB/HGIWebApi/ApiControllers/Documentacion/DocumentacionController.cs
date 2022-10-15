using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Text;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Documentacion
{
	public class DocumentacionApiController : ApiController
	{

		string CodigoOpcion = "239999911";

		[JwtAuthentication]
		[HttpGet]
		[Route("Api/DocumentacionApi/Consultar")]
		public HttpResponseMessage Consultar()
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

				var resultado = ObtenerDocumentacion(auth);

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception excepcion)
			{

				return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
			}
		}


		//Metodo Clientes
		[JwtAuthentication]
		[HttpGet]
		[Route("Api/DocumentacionApi/ConsultarXId")]
		public HttpResponseMessage ConsultarXId(string IdMenu)
		{

			try
			{
				//ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

				TblOpcionesAyuda ayuda = new TblOpcionesAyuda();
				//objeto_ayuda
				#region Ayuda
				try
				{

					ModeloAutenticacion auth = ObtenerModeloAyuda();
					Ctrl_OpcionesAyuda ctrl_ayuda = new Ctrl_OpcionesAyuda(auth);
					ayuda = ctrl_ayuda.ConsultarPorId(IdMenu);

				}
				catch (Exception ex)
				{
					string s = ex.Message;
				}
				#endregion
				//***************


				return Request.CreateResponse(HttpStatusCode.OK, ayuda);
			}
			catch (Exception excepcion)
			{

				return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
			}
		}


		[JwtAuthentication]
		[HttpPost]
		[Route("Api/DocumentacionApi/Insertar")]
		public HttpResponseMessage Insertar(FormDataCollection form)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Insertar, User);


				Ctrl_OpcionesAyuda ctrl_ayuda = new Ctrl_OpcionesAyuda(auth);

				TblOpcionesAyuda ayuda = new TblOpcionesAyuda();

				var key = Convert.ToInt32(form.Get("key"));
				var values = form.Get("values");

				JsonConvert.PopulateObject(values, ayuda);

				ctrl_ayuda.Insertar(ayuda);

				return Request.CreateResponse(HttpStatusCode.Created, ayuda);

			}
			catch (Exception e)
			{

				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}


		}

		[JwtAuthentication]
		[HttpPut]
		[Route("Api/DocumentacionApi/Actualizar")]
		public HttpResponseMessage Actualizar(FormDataCollection form)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Actualizar, User);

				Ctrl_OpcionesAyuda ctrl_ayuda = new Ctrl_OpcionesAyuda(auth);

				TblOpcionesAyuda ayuda = ctrl_ayuda.ConsultarPorId(form.Get("key"));

				var key = Convert.ToInt32(form.Get("key"));
				var values = form.Get("values");

				if (ayuda == null)
				{
					return Request.CreateResponse(HttpStatusCode.InternalServerError, "Opcion de menu no encontrada");
				}

				JsonConvert.PopulateObject(values, ayuda);

				ctrl_ayuda.Actualizar(ayuda);

				return Request.CreateResponse(HttpStatusCode.OK, ayuda);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}


		[JwtAuthentication]
		[HttpDelete]
		[Route("Api/DocumentacionApi/Eliminar")]
		public HttpResponseMessage Eliminar(FormDataCollection form)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Actualizar, User);

				Ctrl_OpcionesAyuda ctrl_ayuda = new Ctrl_OpcionesAyuda(auth);

				TblOpcionesAyuda ayuda = ctrl_ayuda.ConsultarPorId(form.Get("key"));
					
				if (ayuda == null)
				{
					return Request.CreateResponse(HttpStatusCode.InternalServerError, "Opcion de menu no encontrada");
				}

				

				ctrl_ayuda.Eliminar(ayuda);

				return Request.CreateResponse(HttpStatusCode.OK, ayuda);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpDelete]
		public void Delete(FormDataCollection form)
		{
			var key = Convert.ToInt32(form.Get("key"));

		}

		public List<TblOpcionesAyuda> ObtenerDocumentacion(ModeloAutenticacion auth)
		{
			//objeto_ayuda
			#region Ayuda
			try
			{
				Ctrl_OpcionesAyuda ctrl_ayuda = new Ctrl_OpcionesAyuda(auth);
				return ctrl_ayuda.Consultar();

			}
			catch (Exception ex)
			{
				throw;
			}
			#endregion
			//***************
		}



		/// <summary>
		/// Retorna el modelo de autenticacion para el manejo de la Ayuda
		/// </summary>
		/// <returns>ModeloAutenticacion</returns>
		public ModeloAutenticacion ObtenerModeloAyuda()
		{

			string reporte_empresa_identificacion = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_empresa_identificacion");
			string reporte_bd_servidor = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_servidor");
			string reporte_bd_nombre = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_nombre");
			string reporte_bd_usuario = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_usuario");
			string reporte_bd_clave = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_clave");

			ModeloAutenticacion auth;
			MotorBd motor = new MotorBd();
			auth = new ModeloAutenticacion(reporte_empresa_identificacion, reporte_bd_servidor, reporte_bd_nombre, reporte_bd_usuario, reporte_bd_clave, 1, 1, "1", motor);

			return auth;

		}



	}
}
