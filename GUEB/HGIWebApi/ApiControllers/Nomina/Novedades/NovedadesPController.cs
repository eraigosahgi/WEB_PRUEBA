using HGICtrlNomina.Novedades;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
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
		private string CodigoOpcion = CodigosPermisos.NovedadesPorEmpleado;
		private string CodigoOpcion2 = CodigosPermisos.NovedadesPorConcepto;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Nomina_Novedades };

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
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}
        #endregion

        #region Servicios Web
        [JwtAuthentication]
        [HttpPost]
        [Route("Api/Novedades/CrearNovedadesPeriodo")]
        public HttpResponseMessage CrearNovedadesPeriodo(List<Novedad> novedades)
        {
            try
            {     
                if (novedades == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (novedades.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_NovedadesP ctrl_NovedadesP = new Ctrl_NovedadesP(auth);
                List<Novedad> novedades_periodo_procesadas = ctrl_NovedadesP.Agregar(novedades);

                return Request.CreateResponse(HttpStatusCode.OK, novedades_periodo_procesadas);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.creacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPut]
        [Route("Api/Novedades/ActualizarNovedadesPeriodo")]
        public HttpResponseMessage ActualizarNovedadesPeriodo(List<Novedad> novedades)
        {
            try
            {
                if (novedades == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (novedades.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Actualizar, User);

                Ctrl_NovedadesP ctrl_NovedadesG = new Ctrl_NovedadesP(auth);
                List<Novedad> novedad_periodo_procesadas = ctrl_NovedadesG.Actualizar(novedades);

                return Request.CreateResponse(HttpStatusCode.OK, novedad_periodo_procesadas);

            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.actualizacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Novedades/ObtenerNovedadesPeriodo")]
        public HttpResponseMessage ObtenerNovedadesPeriodo(string ano, string periodo, string concepto, string empleado, string sucursal, string centro_costo, string subcentro_costo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ano))
                    throw new Exception("El Año es obligatorio.");
                if (string.IsNullOrWhiteSpace(periodo))
                    throw new Exception("El Periodo es obligatorio.");
                if (string.IsNullOrWhiteSpace(concepto))
                    throw new Exception("El Concepto es obligatorio.");
                if (string.IsNullOrWhiteSpace(empleado))
                    throw new Exception("El Empleado es obligatorio.");
                if (string.IsNullOrWhiteSpace(sucursal))
                    throw new Exception("La Sucursal es obligatoria.");
                if (string.IsNullOrWhiteSpace(centro_costo))
                    throw new Exception("El Centro de Costo es obligatorio.");
                if (string.IsNullOrWhiteSpace(subcentro_costo))
                    throw new Exception("El Subcentro de Costo es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_NovedadesP ctrl_NovedadesP = new Ctrl_NovedadesP(auth);
                List<TblNovedadesP> novedades_periodo = ctrl_NovedadesP.ConsultarLista(ano, periodo, concepto, empleado, sucursal, centro_costo, subcentro_costo);

                List<Novedad> lista_novedades = (from novedad in novedades_periodo select ctrl_NovedadesP.Convertir(novedad, true)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, lista_novedades);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }
        #endregion
    }
}
