using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.Administracion;
using HGICtrlNomina.Configuracion;
using HGICtrlNomina.Maestros;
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

namespace HGIWebApi.ApiControllers.Nomina.Configuracion

{
	public class CalendarioNomApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.CalendarioNom;

		#region Consultar
		// GET: api/CalendarioNom
		[JwtAuthentication]
		[HttpGet]
		[Route("api/CalendarioNom/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_CalendarioNom _CalendarioNom = new Ctrl_CalendarioNom(auth);

				List<TblCalendarioNom> CalendarioNom = _CalendarioNom.Consultar();

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						auth.App_Opcion_Usuario.Imprimir,
						Datos = CalendarioNom.Select(d => new
						{

							d.IntEmpresa,
							d.IntAno,
							d.IntPeriodo,
							d.DatFechaInicial,
							d.DatFechaFinal,
							d.IntHoras,
							d.IntMes,
							d.IntEvento,
							d.IntDias,
							d.IntFestivos,
							StrTexto1 = (!string.IsNullOrEmpty(d.StrTexto1)) ? d.StrTexto1 : "",
							d.IntNovedadesP,
							d.IdSeguridad

						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = CalendarioNom.Select(d => new
					{
						Codigo = d.IntPeriodo.ToString(),
						Descripcion = d.IntPeriodo.ToString(),

					});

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
		[Route("api/CalendarioNom/ConsultarAnyo")]
		public HttpResponseMessage ConsultarAnyo(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_CalendarioNom _clase = new Ctrl_CalendarioNom(auth);

				var datos = _clase.Consultar().GroupBy(x => x.IntAno);

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Datos = datos.Select(d => new
						{
							d.Key
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = datos.Select(d => new
					{
						Codigo = d.Key.ToString(),
						Descripcion = d.Key.ToString(),
					});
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

		#region ConsultarAño
		[JwtAuthentication]
		[HttpGet]
		[Route("api/CalendarioNom/Consultar")]
		public HttpResponseMessage Consultar(short anyo, bool valida_permiso = true)
		{
			try
			{


				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_CalendarioNom _CalendarioNom = new Ctrl_CalendarioNom(auth);

				List<TblCalendarioNom> datos = _CalendarioNom.Consultar(anyo);

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Datos = datos.Select(d => new
						{

                            IdCalendarioNom = string.Format("{0}-{1}", d.IntAno, d.IntPeriodo),
                            d.IntEmpresa,
							d.IntAno,
							d.IntPeriodo,
							d.DatFechaInicial,
							d.DatFechaFinal,
							d.IntHoras,
							d.IntMes,
							d.IntEvento,
							d.IntDias,
							d.IntFestivos,
							StrTexto1 = (!string.IsNullOrEmpty(d.StrTexto1)) ? d.StrTexto1 : "",
							d.IntNovedadesP,

                        })
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = datos.Select(d => new
					{
						Codigo = d.IntPeriodo.ToString(),
						Descripcion = d.IntPeriodo.ToString(),
					});
				}
				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

			#endregion

		}

		#region ConsultarAñoYPeriodo
		// GET: api/CalendarioNomApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/CalendarioNom/ConsultarPorCodigos")]
		public HttpResponseMessage ConsultarPorCodigos(short anyo, short periodo)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_CalendarioNom _CalendarioNom = new Ctrl_CalendarioNom(auth);

				List<TblCalendarioNom> datos = _CalendarioNom.Consultar(anyo);

				object resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = datos.Select(d => new
					{

						d.IntEmpresa,
						d.IntAno,
						d.IntPeriodo,
						d.DatFechaInicial,
						d.DatFechaFinal,
						d.IntHoras,
						d.IntMes,
						d.IntEvento,
						d.IntDias,
						d.IntFestivos,
						StrTexto1 = (!string.IsNullOrEmpty(d.StrTexto1)) ? d.StrTexto1 : "",
						d.IntNovedadesP,
						d.IdSeguridad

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
			#endregion

		}

		[JwtAuthentication]
		[HttpGet]
		[Route("api/CalendarioNom/ObtenerLista")]
		public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_CalendarioNom ctrl_calendario = new Ctrl_CalendarioNom(auth);
				var resultado = ctrl_calendario.Obtener(loadOptions);

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception ex)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
			}
		}

		[JwtAuthentication]
		[HttpGet]
		[Route("api/CalendarioNom/ObtenerLista")]
		public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

				Ctrl_CalendarioNom ctrl_calendario = new Ctrl_CalendarioNom(auth);
				var resultado = ctrl_calendario.Obtener(loadOptions);

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception ex)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
			}
		}

        [JwtAuthentication]
        [HttpGet]
        [Route("api/CalendarioNom/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_CalendarioNom ctrl_calendario = new Ctrl_CalendarioNom(auth);
                var resultado = ctrl_calendario.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/CalendarioNom/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_CalendarioNom ctrl_calendario = new Ctrl_CalendarioNom(auth);
                var resultado = ctrl_calendario.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
		[HttpGet]
		[Route("api/CalendarioNom/ObtenerPeriodos")]
		public HttpResponseMessage ObtenerPeriodos(DataSourceLoadOptions loadOptions, int skip, int take, int anyo, bool valida_permiso = false)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_CalendarioNom ctrl_calendario = new Ctrl_CalendarioNom(auth);
				var resultado = ctrl_calendario.Obtener(loadOptions, anyo);

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception ex)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
			}
		}

		[JwtAuthentication]
		[HttpGet]
		[Route("api/CalendarioNom/ObtenerPeriodos")]
		public HttpResponseMessage ObtenerPeriodos(DataSourceLoadOptions loadOptions, int anyo)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

				Ctrl_CalendarioNom ctrl_calendario = new Ctrl_CalendarioNom(auth);
				var resultado = ctrl_calendario.Obtener(loadOptions, anyo);

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception ex)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
			}
		}

		#endregion

		#region Insertar
		[JwtAuthentication]
		[HttpPost]
		[Route("api/CalendarioNom/Insertar")]
		public HttpResponseMessage Insertar(TblCalendarioNom TblCalendarioNom)
		{
			try
			{


				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				Ctrl_CalendarioNom _objeto = new Ctrl_CalendarioNom(auth);

				//Guardamos registro
				TblCalendarioNom datos = _objeto.Insertar(TblCalendarioNom);

                TblCalendarioEstado datos_estado = new TblCalendarioEstado();
                datos_estado.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;
                datos_estado.IntAno = TblCalendarioNom.IntAno;
                datos_estado.IntPeriodo = TblCalendarioNom.IntPeriodo;
                datos_estado.IntAplicativo = Convert.ToInt16(auth.App_Codigo);
                datos_estado.IntCerrado = 0;

                Ctrl_CalendarioEstado _parametros = new Ctrl_CalendarioEstado(auth);

                _parametros.CerrarCalendario(datos_estado);

                short aplicativo_local = 1;

                switch (datos_estado.IntAplicativo)
                {
                    case 23:
                    case 27:
                    case 28:
                        aplicativo_local = 1;
                        break;
                    case 24:
                        aplicativo_local = 2;
                        break;
                    case 25:
                        aplicativo_local = 3;
                        break;
                    case 26:
                        aplicativo_local = 4;
                        break;
                    default:
                        break;
                }

                TblCalendarioEstado datos_local = new TblCalendarioEstado();
                datos_local.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;
                datos_local.IntAno = TblCalendarioNom.IntAno;
                datos_local.IntPeriodo = TblCalendarioNom.IntPeriodo;
                datos_local.IntAplicativo = aplicativo_local;
                datos_local.IntCerrado = 0;

                _parametros.CerrarCalendario(datos_local);

                //Generamos respuesta de la petición
                var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{

                        IdCalendarioNom = string.Format("{0}-{1}", datos.IntAno, datos.IntPeriodo),
                        TblCalendarioNom.IntEmpresa,
						TblCalendarioNom.IntAno,
						TblCalendarioNom.IntPeriodo,
						TblCalendarioNom.DatFechaInicial,
						TblCalendarioNom.DatFechaFinal,
						TblCalendarioNom.IntHoras,
						TblCalendarioNom.IntMes,
						TblCalendarioNom.IntEvento,
						TblCalendarioNom.IntDias,
						TblCalendarioNom.IntFestivos,
						StrTexto1 = (!string.IsNullOrEmpty(TblCalendarioNom.StrTexto1)) ? TblCalendarioNom.StrTexto1 : "",
						TblCalendarioNom.IntNovedadesP,

                    }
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
		[Route("api/CalendarioNom/Actualizar")]
		public HttpResponseMessage Actualizar(TblCalendarioNom TblCalendarioNom, short anyo, short periodo)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				Ctrl_CalendarioNom _objeto = new Ctrl_CalendarioNom(auth);

				TblCalendarioNom datos = _objeto.Actualizar(TblCalendarioNom, anyo, periodo);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IntEmpresa,
						datos.IntAno,
						datos.IntPeriodo,
						datos.DatFechaInicial,
						datos.DatFechaFinal,
						datos.IntHoras,
						datos.IntMes,
						datos.IntEvento,
						datos.IntDias,
						datos.IntFestivos,
						StrTexto1 = (!string.IsNullOrEmpty(datos.StrTexto1)) ? datos.StrTexto1 : "",
						datos.IntNovedadesP,
						IdCalendarioNom = string.Format("{0}-{1}", datos.IntAno, datos.IntPeriodo),

                    }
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
		[Route("api/CalendarioNom/Eliminar")]
		public HttpResponseMessage Eliminar(short IntAno, short IntPeriodo)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				Ctrl_CalendarioNom _objeto = new Ctrl_CalendarioNom(auth);

				TblCalendarioNom datos = _objeto.Consultar(IntAno, IntPeriodo);

                Ctrl_Festivos _ctrlFestivos = new Ctrl_Festivos(auth);

                List<TblFestivos> festivosRelacionados = _ctrlFestivos.ConsultarFestivoEntreFechas((DateTime)datos.DatFechaInicial, (DateTime)datos.DatFechaFinal);

                foreach (var Festivo in festivosRelacionados)
                {
                    _ctrlFestivos.EliminarRelacionados(Festivo);   
                }

				datos = _objeto.Eliminar(datos);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{

                        IdCalendarioNom = string.Format("{0}-{1}", datos.IntAno, datos.IntPeriodo),
                        datos.IntEmpresa,
						datos.IntAno,
						datos.IntPeriodo,
						datos.DatFechaInicial,
						datos.DatFechaFinal,
						datos.IntHoras,
						datos.IntMes,
						datos.IntEvento,
						datos.IntDias,
						datos.IntFestivos,
						StrTexto1 = (!string.IsNullOrEmpty(datos.StrTexto1)) ? datos.StrTexto1 : "",
						datos.IntNovedadesP,                       

                    }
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


	}
}



