using HGICtrlGeneral;
using HGICtrlGeneral.Configuracion;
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

namespace HGIWebApi.ApiControllers.Contable.Configuracion
{
	public class ParametrosContabilidadAdmApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.ConComprobantes;

		// GET: api/ComprobantesApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/ParametrosContabilidadAdm/Consultar")]
		public HttpResponseMessage Consultar(string codigo_transaccion, int tipo)
		{
			try
			{

				//1:documentos  activa
				//0:
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_ParametrosContabilidadAdm ctrl_parametrosadm = new Ctrl_ParametrosContabilidadAdm(auth);
				List<TblParametrosContabilidadAdm> datos = ctrl_parametrosadm.Consultar(codigo_transaccion, tipo);

				Ctrl_Transacciones ctrl_transaccion = new Ctrl_Transacciones(auth);

				TblTransacciones transaccion = ctrl_transaccion.Consultar(codigo_transaccion);


				Ctrl_Empresas controlador_empresa = new Ctrl_Empresas(auth);
				TblEmpresas datos_empresa = controlador_empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);

				var resultado = new
				{
					tipo = transaccion.IntCausacion,
					modo_contable_usuario = (datos_empresa.IntModoGral == 2) ? auth.App_Parametros.UsuarioModoContable : datos_empresa.IntModoGral,
					modo_contable_empresa = datos_empresa.IntModoGral,
					Datos = datos.Select(e => new
					{
						e.IntTipo,
						e.IdSeguridad,
                        e.IntId,
						e.IntValor,
						e.IntResp05,
						e.IntRegimenTercero,
						e.StrIva,
						e.StrImpuesto1,
                        e.StrImpuesto2,
                        e.StrIRetFte,
						e.StrNaturaleza,
						e.IntPorcentaje,
						e.StrCuentaPCGA,
						e.StrCuentaNIIF,
						e.StrDocumento,
						e.StrDocRef,
						e.StrNit,
						e.IntBase,
						e.StrDetalle,
						e.StrAgrupar,
						e.IntCabeza,
						e.StrLinea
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
		}

		[JwtAuthentication]
		[HttpPut]
		[Route("api/ParametrosContabilidadAdm/Actualizar")]
		public HttpResponseMessage Actualizar(TblParametrosContabilidadAdm parametro_contable)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_ParametrosContabilidadAdm ctrl_comprobantes = new Ctrl_ParametrosContabilidadAdm(auth);
				TblParametrosContabilidadAdm datos = ctrl_comprobantes.Actualizar(parametro_contable);


				var resultado = new
				{

					datos.IdSeguridad,
					datos.IntValor,
					datos.IntResp05,
					datos.StrIva,
					datos.StrImpuesto1,
                    datos.StrImpuesto2,
                    datos.StrIRetFte,
					datos.IntRegimenTercero,
					datos.StrNaturaleza,
					datos.IntPorcentaje,
					datos.StrCuentaPCGA,
					datos.StrCuentaNIIF,
					datos.StrDocumento,
					datos.StrDocRef,
					datos.StrNit,
					datos.IntBase,
					datos.StrDetalle,
					datos.StrAgrupar,
					datos.IntCabeza,
					datos.StrLinea
					//e.grupo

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


		#region Insertar

		[JwtAuthentication]
		[HttpPost]
		[Route("api/ParametrosContabilidadAdm/Insertar")]
		public HttpResponseMessage Insertar(TblParametrosContabilidadAdm parametro_contable)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_ParametrosContabilidadAdm ctrl_comprobantes = new Ctrl_ParametrosContabilidadAdm(auth);
				TblParametrosContabilidadAdm datos = ctrl_comprobantes.Insertar(parametro_contable);


				var resultado = new
				{

					datos.IdSeguridad,
					datos.IntValor,
					datos.IntResp05,
					datos.StrIva,
					datos.StrImpuesto1,
                    datos.StrImpuesto2,
                    datos.StrIRetFte,
					datos.IntRegimenTercero,
					datos.StrNaturaleza,
					datos.IntPorcentaje,
					datos.StrCuentaPCGA,
					datos.StrCuentaNIIF,
					datos.StrDocumento,
					datos.StrDocRef,
					datos.StrNit,
					datos.IntBase,
					datos.StrDetalle,
					datos.StrAgrupar,
					datos.IntCabeza,
					datos.StrLinea
					//e.grupo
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

		#region Eliminar
		[JwtAuthentication]
		[HttpDelete]
		[Route("api/ParametrosContabilidadAdm/Eliminar")]
		public HttpResponseMessage Eliminar(Guid IdSeguridad)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				Ctrl_ParametrosContabilidadAdm ctrl_comprobantes = new Ctrl_ParametrosContabilidadAdm(auth);
				TblParametrosContabilidadAdm datos = ctrl_comprobantes.Eliminar(IdSeguridad);


				var resultado = new
				{

					datos.IdSeguridad,
					datos.IntValor,
					datos.IntResp05,
					datos.StrIva,
					datos.StrImpuesto1,
                    datos.StrImpuesto2,
                    datos.StrIRetFte,
					datos.IntRegimenTercero,
					datos.StrNaturaleza,
					datos.IntPorcentaje,
					datos.StrCuentaPCGA,
					datos.StrCuentaNIIF,
					datos.StrDocumento,
					datos.StrDocRef,
					datos.StrNit,
					datos.IntBase,
					datos.StrDetalle,
					datos.StrAgrupar,
					datos.IntCabeza,
					datos.StrLinea
					//e.grupo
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

        [JwtAuthentication]
        [HttpDelete]
        [Route("api/ParametrosContabilidadAdm/Eliminar")]
        public HttpResponseMessage Eliminar(int Codigo)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_ParametrosContabilidadAdm ctrl_comprobantes = new Ctrl_ParametrosContabilidadAdm(auth);
                TblParametrosContabilidadAdm datos = ctrl_comprobantes.Eliminar(Codigo);


                var resultado = new
                {

                    datos.IdSeguridad,
                    datos.IntValor,
                    datos.IntResp05,
                    datos.StrIva,
                    datos.StrImpuesto1,
                    datos.StrImpuesto2,
                    datos.StrIRetFte,
                    datos.IntRegimenTercero,
                    datos.StrNaturaleza,
                    datos.IntPorcentaje,
                    datos.StrCuentaPCGA,
                    datos.StrCuentaNIIF,
                    datos.StrDocumento,
                    datos.StrDocRef,
                    datos.StrNit,
                    datos.IntBase,
                    datos.StrDetalle,
                    datos.StrAgrupar,
                    datos.IntCabeza,
                    datos.StrLinea
                    //e.grupo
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

    }
}
