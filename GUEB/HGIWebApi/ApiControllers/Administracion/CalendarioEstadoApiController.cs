using HGICtrlGeneral.Administracion;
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

namespace HGIWebApi.ApiControllers.Administracion
{
	public class CalendarioEstadoApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.AbrirPeriodo;


		[JwtAuthentication]
		[HttpGet]
		[Route("api/CalendarioEstado/Consultar")]
		public HttpResponseMessage Consultar(short anyo, short periodo, short empresa)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

				Ctrl_CalendarioEstado _parametros = new Ctrl_CalendarioEstado(auth);

				TblCalendarioEstado datos = _parametros.Consultar(anyo, periodo, empresa, auth.App_Codigo);

				if (datos == null)
					datos = new TblCalendarioEstado();

				object resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Activado,
					Datos = new
					{
						datos.IntEmpresa,
						datos.IntAno,
						datos.IntPeriodo,
						datos.IntAplicativo,
						IntCerrado = (datos.IntCerrado.HasValue) ? datos.IntCerrado : 1,
					}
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


		[JwtAuthentication]
		[HttpPut]
		[Route("api/CalendarioEstado/CerrarCalendario")]
		public HttpResponseMessage CerrarCalendario(TblCalendarioEstado TblCalendarioEstado)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_CalendarioEstado _parametros = new Ctrl_CalendarioEstado(auth);

				TblCalendarioEstado.IntAplicativo = (short)auth.App_Parametros.UsuarioModulo;
				TblCalendarioEstado datos = _parametros.CerrarCalendario(TblCalendarioEstado);

				object resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Activado,
					Datos = new
					{
						datos.IntEmpresa,
						datos.IntAno,
						datos.IntPeriodo,
						datos.IntAplicativo,
						IntCerrado = (datos.IntCerrado.HasValue) ? datos.IntCerrado : 1,
					}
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
