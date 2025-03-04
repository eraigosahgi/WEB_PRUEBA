using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.ImpuestosUnidades;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;
using HGICtrlGeneral.Usuarios;
using HGICtrlGeneral.Configuracion;


namespace HGIWebApi.ApiControllers.General.ImpuestosUnidades
{
	public class BancosApiController : ApiController
	{
        private string CodigoOpcion = CodigosPermisos.Bancos;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Bancos, CodigosPermisosWS.Nomina_Bancos, CodigosPermisosWS.Contable_Bancos };

        #region ActualizarPermisoAplicacion
        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
		{
			int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

			switch (aplicacion)
			{
                case 26:
                    CodigoOpcion = CodigosPermisos.PosBancos;//Permiso POS
                    break;
                case 25:
					CodigoOpcion = CodigosPermisos.NomBancos;//Permiso Nomina
					break;
                case 24:
                    CodigoOpcion = CodigosPermisos.ConBancos; //Permiso Contabilidad
                    break;
                default:
					CodigoOpcion = CodigosPermisos.Bancos; //Permiso administrativo
					break;

			}
		}
        #endregion

        #region Consultar
        //GET: api/BancosApi
        [JwtAuthentication]
		[HttpGet]
		[Route("api/Bancos/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ActualizarPermisoAplicacion();
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos(auth);

				List<TblBancos> datos = _objeto.Consultar();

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

						Datos = datos.Select(data => new
						{
							data.StrIdBanco,
							data.StrDescripcion,
							data.StrCuentaNIIF,
							data.StrCuentaPCGA,
							data.StrCCosto,
							data.IntConsecutivo,
							data.IntIncrementa,
							data.IntConsElectronica,
							data.IntTipoCuenta,
							data.StrEntidad,
							data.IntAch,
							data.StrTercero,
							data.StrNumCuenta,
							data.IdSeguridad
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = datos.Select(item => new
					{
						Codigo = item.StrIdBanco.ToString(),
						Descripcion = item.StrDescripcion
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
        [Route("api/Bancos/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos _banco = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos(auth);
                var resultado = _banco.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Bancos/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos _banco = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos(auth);
                var resultado = _banco.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
		[HttpGet]
		[Route("api/Bancos/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(string codigo, bool valida_permiso = false)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_Bancos _banco = new Ctrl_Bancos(auth);

				TblBancos data = _banco.Consultar(codigo);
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
							StrIdBanco = data.StrIdBanco.ToString(),
							data.StrDescripcion,
							data.StrCuentaNIIF,
							data.StrCuentaPCGA,
							data.StrCCosto,
							data.IntConsecutivo,
							data.IntIncrementa,
							data.IntConsElectronica,
							data.IntTipoCuenta,
							data.StrEntidad,
							data.IntAch,
							data.StrTercero,
							data.StrNumCuenta,
							data.IdSeguridad
						}
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = new
					{
						Codigo = data.StrIdBanco.ToString(),
						Descripcion = data.StrDescripcion
					};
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

		//GET: api/BancosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Bancos/ConsultarSaldos")]
		public HttpResponseMessage ConsultarSaldos(string id_banco, bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos(auth);

				var datos = _objeto.ConsultarSaldos(id_banco);

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, datos);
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
        [Route("Api/Bancos/Obtener")]
        public HttpResponseMessage Obtener(string codigo_banco)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_banco))
                    throw new Exception("El Código del Bancos es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Bancos ctrl_bancos = new Ctrl_Bancos(auth);
                List<TblBancos> datos = ctrl_bancos.ConsultarCodigo(codigo_banco);

                List<HGIData.HGIServiciosWeb.Banco> resultado = (from item in datos select HGIData.HGIServiciosWeb.Banco.Convertir(item)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        #endregion

        #region Insertar
        [JwtAuthentication]
		[HttpPost]
		[Route("api/Bancos/Insertar")]
		public HttpResponseMessage Insertar(TblBancos TblBancos)
		{
			try
			{
				ActualizarPermisoAplicacion();
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos(auth);

                TblBancos.StrIdBanco = TblBancos.StrIdBanco.Trim();

                //Guardamos registro
                TblBancos datos = _objeto.Insertar(TblBancos);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Imprimir,

					Datos = new
					{
						datos.StrIdBanco,
						datos.StrDescripcion,
						datos.StrCuentaNIIF,
						datos.StrCuentaPCGA,
						datos.StrCCosto,
						datos.IntConsecutivo,
						datos.IntIncrementa,
						datos.IntConsElectronica,
						datos.IntTipoCuenta,
						datos.StrEntidad,
						datos.IntAch,
						datos.StrTercero,
						datos.StrNumCuenta,
						datos.IdSeguridad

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
		[Route("api/Bancos/Actualizar")]
		public HttpResponseMessage Actualizar(TblBancos TblBancos, string StrIdBanco)
		{
			try
			{
				ActualizarPermisoAplicacion();
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos(auth);

				TblBancos datos = _objeto.Actualizar(TblBancos, StrIdBanco);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Imprimir,

					Datos = new
					{
						datos.StrIdBanco,
						datos.StrDescripcion,
						datos.StrCuentaNIIF,
						datos.StrCuentaPCGA,
						datos.StrCCosto,
						datos.IntConsecutivo,
						datos.IntIncrementa,
						datos.IntConsElectronica,
						datos.IntTipoCuenta,
						datos.StrEntidad,
						datos.IntAch,
						datos.StrTercero,
						datos.StrNumCuenta,
						datos.IdSeguridad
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
		[Route("api/Bancos/Eliminar")]
		public HttpResponseMessage Eliminar(string StrIdBanco)
		{
			try
			{
				ActualizarPermisoAplicacion();
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos(auth);

				TblBancos datos = _objeto.Consultar(StrIdBanco);

				datos = _objeto.Eliminar(datos);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Imprimir,

					Datos = new
					{
						datos.StrIdBanco,
						datos.StrDescripcion,
						datos.StrCuentaNIIF,
						datos.StrCuentaPCGA,
						datos.StrCCosto,
						datos.IntConsecutivo,
						datos.IntIncrementa,
						datos.IntConsElectronica,
						datos.IntTipoCuenta,
						datos.StrEntidad,
						datos.IntAch,
						datos.StrTercero,
						datos.StrNumCuenta,
						datos.IdSeguridad
					}
				};

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
                if (e.InnerException != null)
                {
                    if (e.InnerException.InnerException.Message.Contains("The DELETE statement conflicted with the REFERENCE"))
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se puede eliminar el banco porque ya se encuentra asociado");
                    }
                }
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}

		#endregion
	}
}




