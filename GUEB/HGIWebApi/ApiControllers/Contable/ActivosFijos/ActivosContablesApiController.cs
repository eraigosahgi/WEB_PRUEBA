using HGICtrlContable.ActivosFijos;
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

namespace HGIWebApi.ApiControllers.Contable.ActivosFijos
{
	public class ActivosContablesApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.Contabilidad;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Contable_Activos };

        #region Consultar

        // GET: api/TiposTercerosApi
        [JwtAuthentication]
		[HttpGet]
		[Route("api/ActivosContables/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_Activos _objeto = new Ctrl_Activos(auth);

				List<TblConActivos> datos = _objeto.Consultar();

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
							d.DatFecha,
							d.DatFechaRetiro,
							d.IdSeguridad,
							d.IntEmpresa,
							d.IntEstado,
							d.IntMetodoNiif,
							d.IntTiempo,
							d.IntValor,
							d.IntValorNiif,
							d.IntVariableNiif,
							d.IntVidaUtilNiif,
							d.IntVrAdquisicion,
							d.IntVrDepPeriodo,
							d.IntVrDepPeriodoNiif,
							d.IntVrDepreciacion,
							d.IntVrDepreciacionNiif,
							d.IntVrDesmantelamientoNiif,
							d.IntVrPorDepreciar,
							d.IntVrPorDepreciarNiif,
							d.IntVrResidualNiif,
							d.StrActivoPpal,
							d.StrCCosto,
							d.StrCuentaActivo,
							d.StrCuentaActivoNiif,
							d.StrCuentaDep,
							d.StrCuentaDepNiif,
							d.StrCuentaDesmantelamientoGastoNiif,
							d.StrCuentaDesmantelamientoNiif,
							d.StrCuentaGasto,
							d.StrCuentaGastoNiif,
							d.StrDescripcion,
							d.StrGarantia,
							d.StrGrupo,
							d.StrIdActivo,
							d.StrObservaciones,
							d.StrParametro1,
							d.StrPignoracion,
							d.StrResponsable,
							d.StrSerie,
							d.StrSubCCosto,
							d.StrSucursal,
							d.StrTercero,
							d.StrUbicacion
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = datos.Select(d => new
					{
						Codigo = d.StrIdActivo,
						Descripcion = d.StrDescripcion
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
		[Route("api/ActivosContables/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(string codigo_objeto)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_Activos _objeto = new Ctrl_Activos(auth);

				TblConActivos d = _objeto.Consultar(codigo_objeto);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						d.DatFecha,
						d.DatFechaRetiro,
						d.IdSeguridad,
						d.IntEmpresa,
						d.IntEstado,
						d.IntMetodoNiif,
						d.IntTiempo,
						d.IntValor,
						d.IntValorNiif,
						d.IntVariableNiif,
						d.IntVidaUtilNiif,
						d.IntVrAdquisicion,
						d.IntVrDepPeriodo,
						d.IntVrDepPeriodoNiif,
						d.IntVrDepreciacion,
						d.IntVrDepreciacionNiif,
						d.IntVrDesmantelamientoNiif,
						d.IntVrPorDepreciar,
						d.IntVrPorDepreciarNiif,
						d.IntVrResidualNiif,
						d.StrActivoPpal,
						d.StrCCosto,
						d.StrCuentaActivo,
						d.StrCuentaActivoNiif,
						d.StrCuentaDep,
						d.StrCuentaDepNiif,
						d.StrCuentaDesmantelamientoGastoNiif,
						d.StrCuentaDesmantelamientoNiif,
						d.StrCuentaGasto,
						d.StrCuentaGastoNiif,
						d.StrDescripcion,
						d.StrGarantia,
						d.StrGrupo,
						d.StrIdActivo,
						d.StrObservaciones,
						d.StrParametro1,
						d.StrPignoracion,
						d.StrResponsable,
						d.StrSerie,
						d.StrSubCCosto,
						d.StrSucursal,
						d.StrTercero,
						d.StrUbicacion
					}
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
		[Route("api/ActivosContables/ConsultarPorIdSeguridad")]
		public HttpResponseMessage ConsultarPorIdSeguridad(Guid IdSeguridad)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_Activos _objeto = new Ctrl_Activos(auth);

				TblConActivos d = _objeto.Consultar(IdSeguridad);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						d.DatFecha,
						d.DatFechaRetiro,
						d.IdSeguridad,
						d.IntEmpresa,
						d.IntEstado,
						d.IntMetodoNiif,
						d.IntTiempo,
						d.IntValor,
						d.IntValorNiif,
						d.IntVariableNiif,
						d.IntVidaUtilNiif,
						d.IntVrAdquisicion,
						d.IntVrDepPeriodo,
						d.IntVrDepPeriodoNiif,
						d.IntVrDepreciacion,
						d.IntVrDepreciacionNiif,
						d.IntVrDesmantelamientoNiif,
						d.IntVrPorDepreciar,
						d.IntVrPorDepreciarNiif,
						d.IntVrResidualNiif,
						d.StrActivoPpal,
						d.StrCCosto,
						d.StrCuentaActivo,
						d.StrCuentaActivoNiif,
						d.StrCuentaDep,
						d.StrCuentaDepNiif,
						d.StrCuentaDesmantelamientoGastoNiif,
						d.StrCuentaDesmantelamientoNiif,
						d.StrCuentaGasto,
						d.StrCuentaGastoNiif,
						d.StrDescripcion,
						d.StrGarantia,
						d.StrGrupo,
						d.StrIdActivo,
						d.StrObservaciones,
						d.StrParametro1,
						d.StrPignoracion,
						d.StrResponsable,
						d.StrSerie,
						d.StrSubCCosto,
						d.StrSucursal,
						d.StrTercero,
						d.StrUbicacion
					}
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

		#endregion

		#region Insertar

		[JwtAuthentication]
		[HttpPost]
		[Route("api/ActivosContables/Insertar")]
		public HttpResponseMessage Insertar(TblConActivos TblConActivos)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				Ctrl_Activos _objeto = new Ctrl_Activos(auth);

				//Guardamos registro
				TblConActivos d = _objeto.Insertar(TblConActivos);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						d.DatFecha,
						d.DatFechaRetiro,
						d.IdSeguridad,
						d.IntEmpresa,
						d.IntEstado,
						d.IntMetodoNiif,
						d.IntTiempo,
						d.IntValor,
						d.IntValorNiif,
						d.IntVariableNiif,
						d.IntVidaUtilNiif,
						d.IntVrAdquisicion,
						d.IntVrDepPeriodo,
						d.IntVrDepPeriodoNiif,
						d.IntVrDepreciacion,
						d.IntVrDepreciacionNiif,
						d.IntVrDesmantelamientoNiif,
						d.IntVrPorDepreciar,
						d.IntVrPorDepreciarNiif,
						d.IntVrResidualNiif,
						d.StrActivoPpal,
						d.StrCCosto,
						d.StrCuentaActivo,
						d.StrCuentaActivoNiif,
						d.StrCuentaDep,
						d.StrCuentaDepNiif,
						d.StrCuentaDesmantelamientoGastoNiif,
						d.StrCuentaDesmantelamientoNiif,
						d.StrCuentaGasto,
						d.StrCuentaGastoNiif,
						d.StrDescripcion,
						d.StrGarantia,
						d.StrGrupo,
						d.StrIdActivo,
						d.StrObservaciones,
						d.StrParametro1,
						d.StrPignoracion,
						d.StrResponsable,
						d.StrSerie,
						d.StrSubCCosto,
						d.StrSucursal,
						d.StrTercero,
						d.StrUbicacion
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
		[Route("api/ActivosContables/Actualizar")]
		public HttpResponseMessage Actualizar(TblConActivos TblConActivos)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				Ctrl_Activos _objeto = new Ctrl_Activos(auth);

				TblConActivos d = _objeto.Actualizar(TblConActivos);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						d.DatFecha,
						d.DatFechaRetiro,
						d.IdSeguridad,
						d.IntEmpresa,
						d.IntEstado,
						d.IntMetodoNiif,
						d.IntTiempo,
						d.IntValor,
						d.IntValorNiif,
						d.IntVariableNiif,
						d.IntVidaUtilNiif,
						d.IntVrAdquisicion,
						d.IntVrDepPeriodo,
						d.IntVrDepPeriodoNiif,
						d.IntVrDepreciacion,
						d.IntVrDepreciacionNiif,
						d.IntVrDesmantelamientoNiif,
						d.IntVrPorDepreciar,
						d.IntVrPorDepreciarNiif,
						d.IntVrResidualNiif,
						d.StrActivoPpal,
						d.StrCCosto,
						d.StrCuentaActivo,
						d.StrCuentaActivoNiif,
						d.StrCuentaDep,
						d.StrCuentaDepNiif,
						d.StrCuentaDesmantelamientoGastoNiif,
						d.StrCuentaDesmantelamientoNiif,
						d.StrCuentaGasto,
						d.StrCuentaGastoNiif,
						d.StrDescripcion,
						d.StrGarantia,
						d.StrGrupo,
						d.StrIdActivo,
						d.StrObservaciones,
						d.StrParametro1,
						d.StrPignoracion,
						d.StrResponsable,
						d.StrSerie,
						d.StrSubCCosto,
						d.StrSucursal,
						d.StrTercero,
						d.StrUbicacion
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
		[Route("api/ActivosContables/Eliminar")]
		public HttpResponseMessage Eliminar(Guid IdSeguridad)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				Ctrl_Activos _objeto = new Ctrl_Activos(auth);

				TblConActivos d = _objeto.Eliminar(IdSeguridad);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						d.DatFecha,
						d.DatFechaRetiro,
						d.IdSeguridad,
						d.IntEmpresa,
						d.IntEstado,
						d.IntMetodoNiif,
						d.IntTiempo,
						d.IntValor,
						d.IntValorNiif,
						d.IntVariableNiif,
						d.IntVidaUtilNiif,
						d.IntVrAdquisicion,
						d.IntVrDepPeriodo,
						d.IntVrDepPeriodoNiif,
						d.IntVrDepreciacion,
						d.IntVrDepreciacionNiif,
						d.IntVrDesmantelamientoNiif,
						d.IntVrPorDepreciar,
						d.IntVrPorDepreciarNiif,
						d.IntVrResidualNiif,
						d.StrActivoPpal,
						d.StrCCosto,
						d.StrCuentaActivo,
						d.StrCuentaActivoNiif,
						d.StrCuentaDep,
						d.StrCuentaDepNiif,
						d.StrCuentaDesmantelamientoGastoNiif,
						d.StrCuentaDesmantelamientoNiif,
						d.StrCuentaGasto,
						d.StrCuentaGastoNiif,
						d.StrDescripcion,
						d.StrGarantia,
						d.StrGrupo,
						d.StrIdActivo,
						d.StrObservaciones,
						d.StrParametro1,
						d.StrPignoracion,
						d.StrResponsable,
						d.StrSerie,
						d.StrSubCCosto,
						d.StrSucursal,
						d.StrTercero,
						d.StrUbicacion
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

        #region Servicios web

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Activos/Obtener")]
        public HttpResponseMessage Obtener(string empresa, string codigo_activo, string serie_activo, string sucursal)
        {        
            try
            {
                if (string.IsNullOrWhiteSpace(empresa))
                    throw new Exception("La empresa es obligatoria.");
                if (string.IsNullOrWhiteSpace(codigo_activo))
                    throw new Exception("El código de activo es obligatorio.");
                if (string.IsNullOrWhiteSpace(serie_activo))
                    throw new Exception("La serie del activo es obligatoria.");
                if (string.IsNullOrWhiteSpace(sucursal))
                    throw new Exception("La sucursal es obligatoria.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Activos ctrl_Activos = new Ctrl_Activos(auth);
                List<TblConActivos> datos = ctrl_Activos.ConsultarCodigo(empresa, codigo_activo, serie_activo, sucursal);

                List<HGIData.HGIServiciosWeb.ActivoFijo> resultado = (from item in datos select HGIData.HGIServiciosWeb.ActivoFijo.Convertir(item)).ToList();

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
