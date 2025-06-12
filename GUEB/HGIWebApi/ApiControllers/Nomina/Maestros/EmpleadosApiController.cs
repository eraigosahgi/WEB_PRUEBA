using DevExtreme.AspNet.Mvc;
using HGICtrlNomina.Maestros;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Nomina.Maestros
{
	public class EmpleadosApiController : ApiController
	{
		//Se debe ubicar el permiso real
		private string CodigoOpcion = CodigosPermisos.Empleados;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Nomina_Empleados};


        #region Consultar   
        // GET: api/Empleados
        [JwtAuthentication]
		[HttpGet]
		[Route("api/Empleados/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_Empleados _Empleado = new Ctrl_Empleados(auth);

				List<TblEmpleados> Empleado = _Empleado.Consultar();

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
						Datos = Empleado.Select(Empleados => new
						{
							Empleados.IdSeguridad,
							Empleados.StrIdEmpleado,
							Empleados.StrNombre,
							Empleados.StrTipoId,
							StrPApellido = (string.IsNullOrEmpty(Empleados.StrPApellido)) ? string.Empty : Empleados.StrPApellido,
							StrSApellido = (string.IsNullOrEmpty(Empleados.StrSApellido)) ? string.Empty : Empleados.StrSApellido,
							StrPNombre = (string.IsNullOrEmpty(Empleados.StrPNombre)) ? string.Empty : Empleados.StrPNombre,
							StrSNombre = (string.IsNullOrEmpty(Empleados.StrSNombre)) ? string.Empty : Empleados.StrSNombre,
							Empleados.StrDireccion,
							Empleados.IntEstado,
							Empleados.BolSexo,
                            Empleados.StrMail,
							Empleados.IntTurno,
							Empleados.StrCiudadLab,
							Empleados.IntHorasDia,
							Empleados.StrTipoSalario,
							Empleados.IntContratoActual,
							Empleados.IntSubTipoCotizante,
							Empleados.IntSalarioIntegral,
							Empleados.IntPagaTransporte,
							Empleados.IntRiesgoAFP,
							Empleados.InTFormaPago,
							Empleados.StrCuentaBancaria,
							Empleados.IntTipoCuenta,
							Empleados.StrEntidadF,
                            Empleados.StrCiudadDoc,
                            Empleados.StrMailCorporativo,
                            Empleados.DatFechaExpedicionDoc,

                        })
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = Empleado.Select(d => new
					{
						Codigo = d.StrIdEmpleado,
						Descripcion = d.StrNombre,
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

        #region Lista control DevExpress (dxLookup)
        /// <summary>
        /// Método para obtener lista de Empleados con paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <param name="valida_permiso"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Empleados/ConsultarNew")]
        public HttpResponseMessage Consultar(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Empleados ctrl_empleados = new Ctrl_Empleados(auth);
                var resultado = ctrl_empleados.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener lista de Empleados sin paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Empleados/ConsultarNew")]
        public HttpResponseMessage Consultar(DataSourceLoadOptions loadOptions)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Empleados ctrl_empleados = new Ctrl_Empleados(auth);
                var resultado = ctrl_empleados.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        #endregion

        #region ConsultarPorCodigo
        // GET: api/EmpleadoApi
        [JwtAuthentication]
		[HttpGet]
		[Route("api/Empleados/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(string codigo_Empleado, bool valida_permiso = true)
		{
			try
			{

				if (string.IsNullOrEmpty(codigo_Empleado))
				{
					throw new ApplicationException("Empleado no encontrado en la petición");
				}

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_Empleados _Empleado = new Ctrl_Empleados(auth);

				TblEmpleados Empleado = _Empleado.Consultar(codigo_Empleado);

				if (Empleado == null)
				{
					throw new ApplicationException("Empleado no encontrado");
				}

				object resultado;
				if (valida_permiso)
				{
					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						auth.App_Opcion_Usuario.Imprimir,
						Datos = new
						{
							Empleado.IdSeguridad,
							Empleado.StrIdEmpleado,
							Empleado.StrNombre,
							Empleado.StrTipoId,
							Empleado.StrPApellido,
							Empleado.StrSApellido,
							Empleado.StrPNombre,
							Empleado.StrSNombre,
							Empleado.StrDireccion,
							Empleado.IntEstado,
							Empleado.BolSexo,
                            Empleado.IntTurno,
                            Empleado.StrCiudadLab,
							Empleado.IntHorasDia,
							Empleado.StrTipoSalario,
							Empleado.IntContratoActual,
							Empleado.IntSubTipoCotizante,
							Empleado.IntSalarioIntegral,
							Empleado.IntPagaTransporte,
							Empleado.IntRiesgoAFP,
							Empleado.InTFormaPago,
							Empleado.StrCuentaBancaria,
							Empleado.IntTipoCuenta,
							Empleado.StrEntidadF
						}
					};

					//R
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = new
					{
						Codigo = Empleado.StrIdEmpleado,
						Descripcion = Empleado.StrNombre,
						IdSeguridad = Empleado.IdSeguridad,
						Contrato = Empleado.IntContratoActual
					};

				}



				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
			#endregion
		}

		#region ObtenerCodigo_Descripcion
		// GET: api/Empleados
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Empleados/ObtenerCodigo_Descripcion")]
		public HttpResponseMessage ObtenerCodigo_Descripcion(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_Empleados _Empleado = new Ctrl_Empleados(auth);

				List<TblEmpleados> Empleado = _Empleado.Consultar();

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
						Datos = Empleado.Select(Empleados => new
						{
							Empleados.IdSeguridad,
							Empleados.StrIdEmpleado,
							Empleados.StrNombre,
							Empleados.StrTipoId,
							StrPApellido = (string.IsNullOrEmpty(Empleados.StrPApellido)) ? string.Empty : Empleados.StrPApellido,
							StrSApellido = (string.IsNullOrEmpty(Empleados.StrSApellido)) ? string.Empty : Empleados.StrSApellido,
							StrPNombre = (string.IsNullOrEmpty(Empleados.StrPNombre)) ? string.Empty : Empleados.StrPNombre,
							StrSNombre = (string.IsNullOrEmpty(Empleados.StrSNombre)) ? string.Empty : Empleados.StrSNombre,
							Empleados.StrDireccion,
							Empleados.IntEstado,
							Empleados.BolSexo,
                            Empleados.StrMail,
							Empleados.IntTurno,
							Empleados.StrCiudadLab,
							Empleados.IntHorasDia,
							Empleados.StrTipoSalario,
							Empleados.IntContratoActual,
							Empleados.IntSubTipoCotizante,
							Empleados.IntSalarioIntegral,
							Empleados.IntPagaTransporte,
							Empleados.IntRiesgoAFP,
							Empleados.InTFormaPago,
							Empleados.StrCuentaBancaria,
							Empleados.IntTipoCuenta,
							Empleados.StrEntidadF,

						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = Empleado.Select(d => new
					{


                        Codigo = d.StrIdEmpleado,
                        Descripcion = string.Format("{0} {1}", d.StrIdEmpleado, d.StrNombre),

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
		#endregion		
		#endregion

		#region Insertar
		[JwtAuthentication]
		[HttpPost]
		[Route("api/Empleados/Insertar")]
		public HttpResponseMessage Insertar(TblEmpleados TblEmpleado)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);
				Ctrl_Empleados _Empleados = new Ctrl_Empleados(auth);
				TblEmpleado.StrIdEmpleado = TblEmpleado.StrIdEmpleado.Replace(" ", "");
				//Guardamos registro
				TblEmpleados TblEmpleados = _Empleados.Insertar(TblEmpleado);
				
				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Imprimir,
					Datos = new
					{
						TblEmpleados.IdSeguridad,
						TblEmpleados.StrIdEmpleado,
						TblEmpleados.StrNombre,
						TblEmpleados.StrTipoId,
						TblEmpleados.StrPApellido,
						TblEmpleados.StrSApellido,
						TblEmpleados.StrPNombre,
						TblEmpleados.StrSNombre,
						TblEmpleados.StrDireccion,
						TblEmpleados.IntEstado,
                        TblEmpleados.BolSexo,
                        TblEmpleados.StrMail,
						TblEmpleados.IntTurno,
						TblEmpleados.StrCiudadLab,
						TblEmpleados.IntHorasDia,
						TblEmpleados.StrTipoSalario,
						TblEmpleados.IntContratoActual,
						TblEmpleados.IntSubTipoCotizante,
						TblEmpleados.IntSalarioIntegral,
						TblEmpleados.IntPagaTransporte,
						TblEmpleados.IntRiesgoAFP,
						TblEmpleados.InTFormaPago,
						TblEmpleados.StrCuentaBancaria,
						TblEmpleados.IntTipoCuenta,
						TblEmpleados.StrEntidadF,
                        TblEmpleados.StrCiudadDoc,
                        TblEmpleados.StrMailCorporativo,
                        TblEmpleados.DatFechaExpedicionDoc,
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
		[Route("api/Empleados/Actualizar")]
		public HttpResponseMessage Actualizar(TblEmpleados TblEmpleado)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);
				Ctrl_Empleados _TblEmpleados = new Ctrl_Empleados(auth);
				TblEmpleados TblEmpleados = _TblEmpleados.Actualizar(TblEmpleado);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Imprimir,
					Datos = new
					{
						TblEmpleados.IdSeguridad,
						TblEmpleados.StrIdEmpleado,
						TblEmpleados.StrNombre,
						TblEmpleados.StrTipoId,
						TblEmpleados.StrPApellido,
						TblEmpleados.StrSApellido,
						TblEmpleados.StrPNombre,
						TblEmpleados.StrSNombre,
						TblEmpleados.StrDireccion,
						TblEmpleados.IntEstado,
                        TblEmpleados.BolSexo,
                        TblEmpleados.StrMail,
						TblEmpleados.IntTurno,
						TblEmpleados.StrCiudadLab,
						TblEmpleados.IntHorasDia,
						TblEmpleados.StrTipoSalario,
						TblEmpleados.IntContratoActual,
						TblEmpleados.IntSubTipoCotizante,
						TblEmpleados.IntSalarioIntegral,
						TblEmpleados.IntPagaTransporte,
						TblEmpleados.IntRiesgoAFP,
						TblEmpleados.InTFormaPago,
						TblEmpleados.StrCuentaBancaria,
						TblEmpleados.IntTipoCuenta,
						TblEmpleados.StrEntidadF,
                        TblEmpleados.StrCiudadDoc,
                        TblEmpleados.StrMailCorporativo,
                        TblEmpleados.DatFechaExpedicionDoc,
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
		[Route("api/Empleados/Eliminar")]
		public HttpResponseMessage Eliminar(string codigo_empleado)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);
				Ctrl_Empleados _TblEmpleados = new Ctrl_Empleados(auth);
				TblEmpleados TblEmpleados = _TblEmpleados.Consultar(codigo_empleado);

				TblEmpleados = _TblEmpleados.Eliminar(TblEmpleados);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Imprimir,
					Datos = new
					{
						TblEmpleados.IdSeguridad,
						TblEmpleados.StrIdEmpleado,
						TblEmpleados.StrNombre,
						TblEmpleados.StrTipoId,
						TblEmpleados.StrPApellido,
						TblEmpleados.StrSApellido,
						TblEmpleados.StrPNombre,
						TblEmpleados.StrSNombre,
						TblEmpleados.StrDireccion,
						TblEmpleados.IntEstado,
						TblEmpleados.BolSexo,
                        TblEmpleados.StrMail,
						TblEmpleados.IntTurno,
						TblEmpleados.StrCiudadLab,
						TblEmpleados.IntHorasDia,
						TblEmpleados.StrTipoSalario,
						TblEmpleados.IntContratoActual,
						TblEmpleados.IntSubTipoCotizante,
						TblEmpleados.IntSalarioIntegral,
						TblEmpleados.IntPagaTransporte,
						TblEmpleados.IntRiesgoAFP,
						TblEmpleados.InTFormaPago,
						TblEmpleados.StrCuentaBancaria,
						TblEmpleados.IntTipoCuenta,
						TblEmpleados.StrEntidadF,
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

        #region Servicios Web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Empleados/Obtener")]
        public HttpResponseMessage Obtener(string codigo, string sucursal, string centro_costo, bool incluir_foto, string solo_activos)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El Código es obligatorio.");
                if (string.IsNullOrWhiteSpace(sucursal))
                    throw new Exception("La Sucursal es obligatoria.");
                if (string.IsNullOrWhiteSpace(centro_costo))
                    throw new Exception("El Centro de Costo es obligatorio.");
                if (incluir_foto == null)
                    throw new Exception("El valor de 'Incluir Foto' es obligatorio.");
                if (string.IsNullOrWhiteSpace(solo_activos))
                    throw new Exception("El valor de 'Solo Activos' es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Empleados ctrl_Empleados = new Ctrl_Empleados(auth);
                List<TblEmpleados> empleados = ctrl_Empleados.ObtenerEmpleados(codigo, sucursal, centro_costo, solo_activos);

                Empleado new_empleado = new Empleado();
                List<Empleado> lista_empleados = (from empleado in empleados select new_empleado.Convertir(empleado, incluir_foto)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, lista_empleados);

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