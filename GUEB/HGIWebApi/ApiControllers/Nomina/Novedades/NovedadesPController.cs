using HGICtrlNomina.Novedades;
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

namespace HGIWebApi.ApiControllers.Nomina.Novedades
{
	public class NovedadesPController : ApiController
	{
		//
		private string CodigoOpcion = CodigosPermisos.NovedadesPorEmpleado;
		private string CodigoOpcion2 = CodigosPermisos.NovedadesPorConcepto;

		#region Consultar
		[JwtAuthentication]
		[HttpGet]
		[Route("api/NovedadesP/ConsultarPorEmpleado")]
		public HttpResponseMessage ConsultarPorEmpleado(string empleado, int tipo, bool valida_permiso = true)
		{
			try
			{

				if (string.IsNullOrEmpty(empleado))
				{
					throw new ApplicationException("Debe Seleccionar el Empleado");
				}

				ModeloAutenticacion auth = null;

				try
				{
					auth = ValidacionesToken.ValidarPermisos(CodigosPermisos.NovedadesPorEmpleado, valida_permiso, Crud.Consultar, User);
				}
				catch (Exception)
				{
					auth = ValidacionesToken.ValidarPermisos(CodigosPermisos.NovedadesPorConcepto, valida_permiso, Crud.Consultar, User);
				}


				List<TblNovedadesP> novedadesP = new List<TblNovedadesP>();

				List<TblNovedadesG> novedadesG = new List<TblNovedadesG>();

				if (tipo == 0)
				{
					Ctrl_NovedadesP _novedadesP = new Ctrl_NovedadesP(auth);
					novedadesP = _novedadesP.ConsultarPorEmpleado(empleado);
				}
				else
				{
					Ctrl_NovedadesG _novedadesG = new Ctrl_NovedadesG(auth);
					novedadesG = _novedadesG.ConsultarPorEmpleado(empleado);
				}

				object resultado;

				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Edicion = auth.App_Edicion_Codigo,
						Datos = (tipo == 0) ? ConvertirPorPeriodo(novedadesP) : ConvertirGeneral(novedadesG)
					};
				}
				else
				{
					return Request.CreateResponse(HttpStatusCode.InternalServerError, "Usuario no tiene Permisos");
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


		[JwtAuthentication]
		[HttpGet]
		[Route("api/NovedadesP/ConsultarPorConcepto")]
		public HttpResponseMessage ConsultarPorConcepto(string concepto, int tipo, bool valida_permiso = true)
		{
			try
			{

				if (string.IsNullOrEmpty(concepto))
				{
					throw new ApplicationException("Debe Seleccionar el Concepto");
				}

				ModeloAutenticacion auth = null;

				try
				{
					auth =  ValidacionesToken.ValidarPermisos(CodigosPermisos.NovedadesPorConcepto, valida_permiso, Crud.Consultar, User);
				}
				catch (Exception)
				{
					auth =  ValidacionesToken.ValidarPermisos(CodigosPermisos.NovedadesPorEmpleado, valida_permiso, Crud.Consultar, User);
				}


				List<TblNovedadesP> novedadesP = new List<TblNovedadesP>();

				List<TblNovedadesG> novedadesG = new List<TblNovedadesG>();

				if (tipo == 0)
				{
					Ctrl_NovedadesP _novedadesP = new Ctrl_NovedadesP(auth);
					novedadesP = _novedadesP.ConsultarPorConcepto(concepto);
				}
				else
				{
					Ctrl_NovedadesG _novedadesG = new Ctrl_NovedadesG(auth);
					novedadesG = _novedadesG.ConsultarPorConcepto(concepto);
				}

				object resultado;

				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Edicion = auth.App_Edicion_Codigo,
						Datos = (tipo == 0) ? ConvertirPorPeriodo(novedadesP) : ConvertirGeneral(novedadesG)
					};
				}
				else
				{
					return Request.CreateResponse(HttpStatusCode.InternalServerError, "Usuario no tiene Permisos");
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
		private static object ConvertirPorPeriodo(List<TblNovedadesP> novedades)
		{
			object resultado = novedades.Select(d => new
			{
				d.DatFecha,
				d.DatFechaFinal,
				d.DatFechaInicial,
				d.IdSeguridad,
				d.IntAcu,
				d.IntAno,
				d.IntContrato,
				d.IntEmpresa,
				d.IntHoras,
				d.IntHorasW,
				d.IntNomina,
				d.IntOrigen,
				d.IntPeriodo,
				d.IntProceso,
				d.IntValor,
				d.StrCCosto,
				d.StrConcepto,
				d.StrEmpleado,
				d.StrObservaciones,
				d.StrSubCCosto,
				d.StrSucursal,
				d.IntDocumento
			});

			return resultado;
		}

		private static object ConvertirGeneral(List<TblNovedadesG> novedades)
		{
			object resultado = novedades.Select(d => new
			{
				d.DatFecha,
				d.DatFechaFinal,
				d.DatFechaInicial,
				d.IdSeguridad,
				d.IntAcu,
				d.IntAno,
				d.IntContrato,
				d.IntEmpresa,
				d.IntHoras,
				d.IntHorasW,
				d.IntOrigen,
				d.IntPeriodo,
				d.IntProceso,
				d.IntValor,
				d.StrCCosto,
				d.StrConcepto,
				d.StrEmpleado,
				d.StrObservaciones,
				d.StrSubCCosto,
				d.StrSucursal,
				d.IntDocumento
			});

			return resultado;
		}
		#endregion


		#region Insertar
		[JwtAuthentication]
		[HttpPost]
		[Route("api/NovedadesP/Insertar")]
		public HttpResponseMessage Insertar(int tipo, dynamic novedad)
		{

			try
			{
				//ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				ModeloAutenticacion auth = null;

				try
				{
					auth = ValidacionesToken.ValidarPermisos(CodigosPermisos.NovedadesPorConcepto, true, Crud.Insertar, User);
				}
				catch (Exception)
				{
					auth = ValidacionesToken.ValidarPermisos(CodigosPermisos.NovedadesPorEmpleado, true, Crud.Insertar, User);
				}

				List<TblNovedadesP> lista_novedadesP = new List<TblNovedadesP>();

				List<TblNovedadesG> lista_novedadesG = new List<TblNovedadesG>();

				//Convertimos objeto a Json
				var datos = JsonConvert.SerializeObject(novedad);

				if (tipo == 0)
				{
					//Periodo
					Ctrl_NovedadesP _novedadesP = new Ctrl_NovedadesP(auth);
					TblNovedadesP novedadesP = new TblNovedadesP();
					novedadesP = _novedadesP.Insertar(JsonConvert.DeserializeObject<TblNovedadesP>(datos));
					lista_novedadesP.Add(novedadesP);
				}
				else
				{
					//General
					Ctrl_NovedadesG _novedadesG = new Ctrl_NovedadesG(auth);
					TblNovedadesG novedadesG = new TblNovedadesG();
					novedadesG = _novedadesG.Insertar(JsonConvert.DeserializeObject<TblNovedadesG>(datos));
					lista_novedadesG.Add(novedadesG);
				}

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Imprimir,
					Datos = (tipo == 0) ? ConvertirPorPeriodo(lista_novedadesP) : ConvertirGeneral(lista_novedadesG)
				};

				//Respuesta correcta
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

		#region Actualizar
		[JwtAuthentication]
		[HttpPut]
		[Route("api/NovedadesP/Actualizar")]
		public HttpResponseMessage Actualizar(Guid idseguridad, int tipo, dynamic novedad)
		{
			try
			{

				//ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);


				ModeloAutenticacion auth = null;

				try
				{
					auth = ValidacionesToken.ValidarPermisos(CodigosPermisos.NovedadesPorConcepto, true, Crud.Actualizar, User);
				}
				catch (Exception)
				{
					auth = ValidacionesToken.ValidarPermisos(CodigosPermisos.NovedadesPorEmpleado, true, Crud.Actualizar, User);
				}
				//Convertimos objeto a Json
				var datos = JsonConvert.SerializeObject(novedad);

				List<TblNovedadesP> lista_novedadesP = new List<TblNovedadesP>();

				List<TblNovedadesG> lista_novedadesG = new List<TblNovedadesG>();



				if (tipo == 0)
				{
					//Periodo
					Ctrl_NovedadesP _novedadesP = new Ctrl_NovedadesP(auth);
					TblNovedadesP novedadesP = JsonConvert.DeserializeObject<TblNovedadesP>(datos);
					novedadesP.IdSeguridad = idseguridad;
					novedadesP = _novedadesP.Actualizar(novedadesP);
					lista_novedadesP.Add(novedadesP);
				}
				else
				{
					//General
					Ctrl_NovedadesG _novedadesG = new Ctrl_NovedadesG(auth);
					TblNovedadesG novedadesG = JsonConvert.DeserializeObject<TblNovedadesG>(datos);
					novedadesG.IdSeguridad = idseguridad;
					novedadesG = _novedadesG.Actualizar(novedadesG);
					lista_novedadesG.Add(novedadesG);
				}

				//TblNovedadesP NovedadesP = _novedadesP.Actualizar(novedad);
				//List<TblNovedadesP> Lista_NovedadesP = new List<TblNovedadesP>();
				//Lista_NovedadesP.Add(NovedadesP);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Imprimir,
					Datos = (tipo == 0) ? ConvertirPorPeriodo(lista_novedadesP) : ConvertirGeneral(lista_novedadesG)
				};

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

		#region Eliminar
		[JwtAuthentication]
		[HttpDelete]
		[Route("api/NovedadesP/Eliminar")]
		public HttpResponseMessage Eliminar(int tipo, Guid idseguridad)
		{
			try
			{
				//ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);
				ModeloAutenticacion auth = null;

				try
				{
					auth = ValidacionesToken.ValidarPermisos(CodigosPermisos.NovedadesPorConcepto, true, Crud.Eliminar, User);
				}
				catch (Exception)
				{
					auth = ValidacionesToken.ValidarPermisos(CodigosPermisos.NovedadesPorEmpleado, true, Crud.Eliminar, User);
				}

				List<TblNovedadesP> lista_novedadesP = new List<TblNovedadesP>();
				List<TblNovedadesG> lista_novedadesG = new List<TblNovedadesG>();

				if (tipo == 0)
				{
					//Periodo
					Ctrl_NovedadesP _novedadesP = new Ctrl_NovedadesP(auth);
					TblNovedadesP NovedadesP = _novedadesP.Consultar(idseguridad);
					NovedadesP = _novedadesP.Eliminar(NovedadesP);
					lista_novedadesP.Add(NovedadesP);
				}
				else
				{
					//General
					Ctrl_NovedadesG _novedadesG = new Ctrl_NovedadesG(auth);
					TblNovedadesG NovedadesG = _novedadesG.Consultar(idseguridad);
					NovedadesG = _novedadesG.Eliminar(NovedadesG);
					lista_novedadesG.Add(NovedadesG);
				}

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Imprimir,
					Datos = (tipo == 0) ? ConvertirPorPeriodo(lista_novedadesP) : ConvertirGeneral(lista_novedadesG)
				};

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
