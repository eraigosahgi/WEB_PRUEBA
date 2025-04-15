using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.Contable;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIData.Objetos;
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

namespace HGIWebApi.ApiControllers.General.Contable
{

	public class PlanContableApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.ConPlandeCuentas;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Contable_PlanCuentas };


        private void ActualizarPermisoAplicacion()
		{
			int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

			switch (aplicacion)
			{

				case 23:
					CodigoOpcion = CodigosPermisos.AdminPlandeCuentas;// Permiso Administrativo
					break;
				default:
					CodigoOpcion = CodigosPermisos.ConPlandeCuentas; //Permiso Contable
					break;
			}
		}


		#region Consultar
		[JwtAuthentication]
		[HttpGet]
		[Route("api/PlanContable/ConsultarPCGA")]
		public HttpResponseMessage ConsultarPCGA(bool cuenta_movimiento = false, bool valida_permiso = true)
		{
			try
			{

				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_PlanContable _plancontable = new Ctrl_PlanContable(auth);

				List<PlanContable> plan = _plancontable.Consultar(ModoCon.PCGA.GetHashCode(), cuenta_movimiento);

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{

						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Datos = plan.Select(d => new
						{
							d.IdCuenta,
							d.Descripcion,
							d.Tercero,
							d.SaldoTercero,
							d.Tercero2,
							d.SaldoTercero2,
							d.Referencia,
							d.SaldoRef,
							d.Sucursal,
							d.SubCCosto,
							d.CCosto,
							d.ActivoFijo,
							d.Base,
							d.Porcentaje,
							d.Base2,
							d.Estado,
							d.CuentaEQ,
							d.Modo,
							d.CuentaMovimiento
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = plan.Select(d => new
					{
						Codigo = d.IdCuenta,
						Descripcion = d.Descripcion,
						CuentaMovimiento = d.CuentaMovimiento,
						d.CuentaEQ,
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

        /// <summary>
        /// Método para obtener la lista de Planes Contable (PCGA) con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/PlanContable/ConsultarPCGANew")]
        public HttpResponseMessage ConsultarPCGA(DataSourceLoadOptions loadOptions, int skip, int take, bool cuenta_movimiento, bool valida_permiso = false)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_PlanContable _planContable = new Ctrl_PlanContable(auth);
                List<PlanContable> plan = _planContable.Consultar(ModoCon.PCGA.GetHashCode(), cuenta_movimiento);

                var resultado = Obtener(loadOptions, plan);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Planes Contable (PCGA) sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/PlanContable/ConsultarPCGANew")]
        public HttpResponseMessage ConsultarPCGA(DataSourceLoadOptions loadOptions, bool cuenta_movimiento)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Ctrl_PlanContable _planContable = new Ctrl_PlanContable(auth);
                List<PlanContable> plan = _planContable.Consultar(ModoCon.PCGA.GetHashCode(), cuenta_movimiento);

                var resultado = Obtener(loadOptions, plan);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
		[HttpGet]
		[Route("api/PlanContable/ConsultarNIIF")]
		public HttpResponseMessage ConsultarNIIF(bool cuenta_movimiento = false, bool valida_permiso = true)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_PlanContable _plancontable = new Ctrl_PlanContable(auth);

				List<PlanContable> plan = _plancontable.Consultar(ModoCon.NIIF.GetHashCode(), cuenta_movimiento);

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{

						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Datos = plan.Select(d => new
						{
							d.IdCuenta,
							d.Descripcion,
							d.Tercero,
							d.SaldoTercero,
							d.Tercero2,
							d.SaldoTercero2,
							d.Referencia,
							d.SaldoRef,
							d.Sucursal,
							d.SubCCosto,
							d.CCosto,
							d.ActivoFijo,
							d.Base,
							d.Porcentaje,
							d.Base2,
							d.Estado,
							d.CuentaEQ,
							d.Modo,
							d.CuentaMovimiento
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = plan.Select(d => new
					{
						Codigo = d.IdCuenta,
						Descripcion = d.Descripcion,
						CuentaMovimiento = d.CuentaMovimiento,
						d.CuentaEQ,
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

        /// <summary>
        /// Método para obtener la lista de Planes Contable (NIIF) con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/PlanContable/ConsultarNIIFNew")]
        public HttpResponseMessage ConsultarNIIF(DataSourceLoadOptions loadOptions, int skip, int take, bool cuenta_movimiento, bool valida_permiso = false)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_PlanContable _planContable = new Ctrl_PlanContable(auth);
                List<PlanContable> plan = _planContable.Consultar(ModoCon.NIIF.GetHashCode(), cuenta_movimiento);

                var resultado = Obtener(loadOptions, plan);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Planes Contable (NIIF) sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/PlanContable/ConsultarNIIFNew")]
        public HttpResponseMessage ConsultarNIIF(DataSourceLoadOptions loadOptions, bool cuenta_movimiento)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Ctrl_PlanContable _planContable = new Ctrl_PlanContable(auth);
                List<PlanContable> plan = _planContable.Consultar(ModoCon.NIIF.GetHashCode(), cuenta_movimiento);

                var resultado = Obtener(loadOptions, plan);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        // GET: api/PlanContable
        [JwtAuthentication]
		[HttpGet]
		[Route("api/PlanContable/Consultar")]
		public HttpResponseMessage Consultar(bool cuenta_movimiento = false, bool valida_permiso = true)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_PlanContable _plancontable = new Ctrl_PlanContable(auth);

				List<PlanContable> plan = _plancontable.Consultar(auth.App_Parametros.UsuarioModoContable, cuenta_movimiento);

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{

						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Datos = plan.Select(d => new
						{
							d.IdCuenta,
							d.Descripcion,
							d.Tercero,
							d.SaldoTercero,
							d.Tercero2,
							d.SaldoTercero2,
							d.Referencia,
							d.SaldoRef,
							d.Sucursal,
							d.SubCCosto,
							d.CCosto,
							d.ActivoFijo,
							d.Base,
							d.Porcentaje,
							d.Base2,
							d.Estado,
							d.CuentaEQ,
							d.Modo,
							d.CuentaMovimiento
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = plan.Select(d => new
					{
						Codigo = d.IdCuenta,
						Descripcion = d.Descripcion,
						CuentaMovimiento = d.CuentaMovimiento,
						d.CuentaEQ,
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
        [Route("api/PlanContable/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_PlanContable _planContable = new Ctrl_PlanContable(auth);
                //List<PlanContable> plan = _planContable.Consultar(auth.App_Parametros.UsuarioModoContable, false);
                var resultado = _planContable.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/PlanContable/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_PlanContable _planContable = new Ctrl_PlanContable(auth);
                var resultado = _planContable.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
		[HttpGet]
		[Route("api/PlanContable/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(bool ModoActual = true, string codigo = "0")
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

				Ctrl_PlanContable _concepto = new Ctrl_PlanContable(auth);

				PlanContable concepto = new PlanContable();
				if (ModoActual)
				{
					concepto = _concepto.Consultar(codigo, auth.App_Parametros.UsuarioModoContable);
				}
				else
				{
					concepto = _concepto.ConsultarEQ(codigo, auth.App_Parametros.UsuarioModoContable);
				}

				var resultado = new
				{
					Codigo = concepto.IdCuenta,
					Descripcion = concepto.Descripcion,
					concepto.Sucursal,
					concepto.Base,
					concepto.Base2,
					concepto.CCosto,
					concepto.SubCCosto,
					concepto.CuentaEQ,
					concepto.ActivoFijo,
					concepto.Tercero,
					concepto.Referencia,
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

        [JwtAuthentication]
        [HttpGet]
        [Route("api/PlanContable/ConsultarPorCodigoMovimiento")]
        public HttpResponseMessage ConsultarPorCodigoMovimiento(bool ModoActual = true, string codigo = "0", bool cuenta_movimiento = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_PlanContable _cuenta = new Ctrl_PlanContable(auth);

                PlanContable cuenta = new PlanContable();

                if (ModoActual)
                {
                    cuenta = _cuenta.ConsultarCuentaMovimiento(codigo, auth.App_Parametros.UsuarioModoContable, cuenta_movimiento);
                }
                else
                {
                    cuenta = _cuenta.ConsultarCuentaMovimiento(codigo, auth.App_Parametros.UsuarioModoContable, cuenta_movimiento);
                }

                var resultado = new
                {
                    Codigo = cuenta.IdCuenta,
                    Descripcion = cuenta.Descripcion,
                    cuenta.Sucursal,
                    cuenta.Base,
                    cuenta.Base2,
                    cuenta.CCosto,
                    cuenta.SubCCosto,
                    cuenta.CuentaEQ,
                    cuenta.ActivoFijo,
                    cuenta.Tercero,
                    cuenta.Referencia,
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

        [JwtAuthentication]
		[HttpGet]
		[Route("api/PlanContable/ConsultarPorCodigoCausacion")]
		public HttpResponseMessage ConsultarPorCodigoCausacion(bool ModoActual = true, string codigo = "0")
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

				Ctrl_PlanContable _concepto = new Ctrl_PlanContable(auth);

				PlanContable concepto = new PlanContable();
				//if (ModoActual)
				//{
				//	concepto = _concepto.Consultar(codigo, auth.App_Parametros.UsuarioModoContable);
				//}
				//else
				//{
				//	concepto = _concepto.ConsultarEQ(codigo, auth.App_Parametros.UsuarioModoContable);
				//}
				concepto = _concepto.ConsultarCuenta(codigo, auth.App_Parametros.UsuarioModoContable, true);

				var resultado = new
				{
					Codigo = concepto.IdCuenta,
					Descripcion = concepto.Descripcion,
					concepto.Sucursal,
					concepto.Base,
					concepto.Base2,
					concepto.CCosto,
					concepto.SubCCosto,
					concepto.CuentaEQ,
					concepto.ActivoFijo,
					concepto.Tercero,
					concepto.Referencia,
					concepto.CuentaMovimiento,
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

		// GET: api/PlanContable
		[JwtAuthentication]
		[HttpGet]
		[Route("api/PlanContable/ConsultarCuentaEquivalente")]
		public HttpResponseMessage ConsultarCuentaEquivalente(bool cuenta_movimiento = false, bool valida_permiso = false)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_PlanContable _plancontable = new Ctrl_PlanContable(auth);

				List<PlanContable> plan = _plancontable.Consultar(((auth.App_Parametros.UsuarioModoContable == 1) ? 0 : 1), cuenta_movimiento);

				object resultado;
				//Resultado de validación con permisos


				if (valida_permiso)
				{
					resultado = plan.Select(d => new
					{
						d.IdCuenta,
						d.Descripcion,
						d.CuentaMovimiento
					});
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = plan.Select(d => new
					{
						Codigo = d.IdCuenta,
						Descripcion = d.Descripcion,
						CuentaMovimiento = d.CuentaMovimiento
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

        /// <summary>
        /// Método para obtener la lista de Cuentas Equivalentes con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/PlanContable/ConsultarCuentaEquivalenteNew")]
        public HttpResponseMessage ConsultarCuentaEquivalente(DataSourceLoadOptions loadOptions, int skip, int take, bool cuenta_movimiento, bool valida_permiso = false)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_PlanContable _cuentaEquivalente = new Ctrl_PlanContable(auth);
                List<PlanContable> cuentaEquivalente = _cuentaEquivalente.Consultar(((auth.App_Parametros.UsuarioModoContable == 1) ? 0 : 1), cuenta_movimiento);

                var resultado = Obtener(loadOptions, cuentaEquivalente);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Cuentas Equivalentes sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/PlanContable/ConsultarCuentaEquivalenteNew")]
        public HttpResponseMessage ConsultarCuentaEquivalente(DataSourceLoadOptions loadOptions, bool cuenta_movimiento)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Ctrl_PlanContable _cuentaEquivalente = new Ctrl_PlanContable(auth);
                List<PlanContable> cuentaEquivalente = _cuentaEquivalente.Consultar(((auth.App_Parametros.UsuarioModoContable == 1) ? 0 : 1), cuenta_movimiento);

                var resultado = Obtener(loadOptions, cuentaEquivalente);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        /// <summary>
        /// Método que permite obtener datos de servicios externos y usarlos en la lista filtrable de DevExpress.
        /// </summary>
        /// <returns></returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions, List<PlanContable> datos)
        {
            try
            {
                LoadResult resultado = new LoadResult();

                try
                {
                    resultado = DataSourceLoader.Load(datos, loadOptions);

                    return resultado;
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        #endregion

        #region Insertar
        [JwtAuthentication]
		[HttpPost]
		[Route("api/PlanContable/Insertar")]
		public HttpResponseMessage Insertar(PlanContable PlanContable)
		{

			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				Ctrl_PlanContable _plancontable = new Ctrl_PlanContable(auth);

                PlanContable.IdCuenta = PlanContable.IdCuenta.Trim();

                //Guardamos registro
                PlanContable datos = _plancontable.Insertar(PlanContable);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IdCuenta,
						datos.Descripcion,
						datos.Tercero,
						datos.SaldoTercero,
						datos.Tercero2,
						datos.SaldoTercero2,
						datos.Referencia,
						datos.SaldoRef,
						datos.Sucursal,
						datos.SubCCosto,
						datos.CCosto,
						datos.ActivoFijo,
						datos.Base,
						datos.Porcentaje,
						datos.Base2,
						datos.Estado,
						datos.CuentaEQ,
						datos.Modo,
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
        #endregion Insertar

        #region Actualizar

        [JwtAuthentication]
		[HttpPut]
		[Route("api/PlanContable/Actualizar")]
		public HttpResponseMessage Actualizar(PlanContable PlanContable)
		{

			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				Ctrl_PlanContable _plancontable = new Ctrl_PlanContable(auth);

				//Guardamos registro
				PlanContable datos = _plancontable.Actualizar(PlanContable);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IdCuenta,
						datos.Descripcion,
						datos.Tercero,
						datos.SaldoTercero,
						datos.Tercero2,
						datos.SaldoTercero2,
						datos.Referencia,
						datos.SaldoRef,
						datos.Sucursal,
						datos.SubCCosto,
						datos.CCosto,
						datos.ActivoFijo,
						datos.Base,
						datos.Porcentaje,
						datos.Base2,
						datos.Estado,
						datos.CuentaEQ,
						datos.Modo,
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

		#region Eliminar

		[JwtAuthentication]
		[HttpDelete]
		[Route("api/PlanContable/Eliminar")]
		public HttpResponseMessage Eliminar(string IdCuenta, int modo_contable)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				Ctrl_PlanContable _plancontable = new Ctrl_PlanContable(auth);

				PlanContable datos = _plancontable.ConsultarCuentaEliminar(IdCuenta, modo_contable);

                if (datos.CuentaMovimiento == false)
                {
                    throw new ApplicationException("No se puede eliminar la cuenta, ya que es de un nivel superior.");
                }

				_plancontable.Eliminar(datos);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IdCuenta,
						datos.Descripcion,
						datos.Tercero,
						datos.SaldoTercero,
						datos.Tercero2,
						datos.SaldoTercero2,
						datos.Referencia,
						datos.SaldoRef,
						datos.Sucursal,
						datos.SubCCosto,
						datos.CCosto,
						datos.ActivoFijo,
						datos.Base,
						datos.Porcentaje,
						datos.Base2,
						datos.Estado,
						datos.CuentaEQ,
						datos.Modo,
					}
				};
				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
                if (e.InnerException != null)
                {
                    if (e.InnerException.InnerException.Message.Contains("The DELETE statement conflicted with the REFERENCE"))
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se puede eliminar el plan contable porque ya se encuentra asociado");
                    }
                }

                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}

        #endregion

        #region Servicios web

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/PlanContable/ObtenerNIIF")]
        public HttpResponseMessage ObtenerNIIF(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El Código del Plan Contable es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_PlanContable_NIIF ctrl_PlanContable_NIIF = new Ctrl_PlanContable_NIIF(auth);
                List<TblPlanContableNIIF> datos = ctrl_PlanContable_NIIF.ConsultarCodigo(codigo);

                HGIData.HGIServiciosWeb.PlanContable plan_contable = new HGIData.HGIServiciosWeb.PlanContable();
                List<HGIData.HGIServiciosWeb.PlanContable> resultado = (from item in datos select plan_contable.Convertir(item)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/PlanContable/ObtenerPCGA")]
        public HttpResponseMessage ObtenerPCGA(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El Código del Plan Contable es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_PlanContable_PCGA ctrl_PlanContable_PCGA = new Ctrl_PlanContable_PCGA(auth);
                List<TblPlanContablePCGA> datos = ctrl_PlanContable_PCGA.ConsultarCodigo(codigo);

                HGIData.HGIServiciosWeb.PlanContable plan_contable = new HGIData.HGIServiciosWeb.PlanContable();
                List<HGIData.HGIServiciosWeb.PlanContable> resultado = (from item in datos select plan_contable.Convertir(item)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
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