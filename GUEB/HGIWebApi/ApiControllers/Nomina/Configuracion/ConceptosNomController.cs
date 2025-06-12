using DevExtreme.AspNet.Mvc;
using HGICtrlNomina.Configuracion;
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
using System.Web.Http;
using WebApi.Jwt.Filters;
using static HGICtrlNomina.Configuracion.Ctrl_Conceptos;

namespace HGIWebApi.ApiControllers.Nomina.Configuracion
{
	public class ConceptosNomController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.ConceptosNomina;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Nomina_Conceptos };

        #region Consultar

        [JwtAuthentication]
		[HttpGet]
		[Route("api/ConceptosNom/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_Conceptos ctrl_conceptos = new Ctrl_Conceptos(auth);
				List<TblConceptosNom> datos = ctrl_conceptos.Consultar();

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Datos = datos.Select(item => new
						{
							item.IdSeguridad,
							item.IntBase,
							item.IntControlSaldo,
							item.IntCtaCte,
							item.IntEstado,
							item.IntFormaLiquida,
							IntFormaLiquidaDescripcion = (item.IntFormaLiquida > 0) ? Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoLiquidacion>(item.IntFormaLiquida)) : "",
							item.IntGrupo,
							item.IntHaceBase1,
							item.IntHaceBase10,
							item.IntHaceBase11,
							item.IntHaceBase2,
							item.IntHaceBase3,
							item.IntHaceBase4,
							item.IntHaceBase5,
							item.IntHaceBase6,
							item.IntHaceBase7,
							item.IntHaceBase8,
							item.IntHaceBase9,
							item.IntHaceBaseFestivos,
							item.IntHaceBaseH1,
							item.IntHaceBaseH10,
							item.IntHaceBaseH11,
							item.IntHaceBaseH2,
							item.IntHaceBaseH3,
							item.IntHaceBaseH4,
							item.IntHaceBaseH5,
							item.IntHaceBaseH6,
							item.IntHaceBaseH7,
							item.IntHaceBaseH8,
							item.IntHaceBaseH9,
							item.IntHaceBaseOtrosIBC,
							item.IntLiquidaPorEmpleado,
							item.IntOperacion,
							item.IntOperacionHoras,
							item.IntPeriodicidad,
							item.IntPorBaseParaFiscales,
							item.IntPorcentajeBase,
							item.IntPrioridad,
							item.IntRecargo,
							item.IntRecargoFestivo,
							item.IntRestaHorasBase,
							IntTipoAusentismo = item.IntTipoAusentismo.ToString(),
							item.IntTipoConcepto,
							IntTipoConceptoDescripcion = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoConcepto>(item.IntTipoConcepto)),
							item.IntValor,
							IntValorBase = item.IntValorBase.ToString(),
							item.StrBeneficiarioPago,
							item.StrConceptoDed,
							item.StrDescripcion,
							item.StrDescripcionPago,
							item.StrGrupoUGPP,
							item.StrIdConcepto,
							item.StrPeriodicidad,
							item.StrUnidad,
							item.StrCodigoDian
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = datos.Where(x => x.IntEstado == 1).Select(item => new
					{
						Codigo = item.StrIdConcepto,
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

        /// <summary>
        /// Método para obtener lista de Conceptos con paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <param name="valida_permiso"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/ConceptosNom/ConsultarNew")]
        public HttpResponseMessage Consultar(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Conceptos ctrl_conceptos = new Ctrl_Conceptos(auth);
                var resultado = ctrl_conceptos.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener lista de Conceptos sin paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/ConceptosNom/ConsultarNew")]
        public HttpResponseMessage Consultar(DataSourceLoadOptions loadOptions)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Conceptos ctrl_conceptos = new Ctrl_Conceptos(auth);
                var resultado = ctrl_conceptos.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
		[HttpGet]
		[Route("api/ConceptosNom/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(string codigo_objeto)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);
				Ctrl_Conceptos ctrl_conceptos = new Ctrl_Conceptos(auth);
				TblConceptosNom datos = ctrl_conceptos.Consultar(codigo_objeto);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = Convertir(datos)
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
		[Route("api/ConceptosNom/ConsultarListas")]
		public HttpResponseMessage ConsultarListas(string codigo_objeto)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);
				Ctrl_Conceptos ctrl_conceptos = new Ctrl_Conceptos(auth);
				List<List<LiqConcepto>> datos = ctrl_conceptos.ConsultarListas(codigo_objeto);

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

		#region Insertar

		[JwtAuthentication]
		[HttpPost]
		[Route("api/ConceptosNom/Insertar")]
		public HttpResponseMessage Insertar(TblConceptosNom TblConceptosNom)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);
				Ctrl_Conceptos ctrl_conceptos = new Ctrl_Conceptos(auth);
				TblConceptosNom datos = ctrl_conceptos.Insertar(TblConceptosNom);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = Convertir(datos)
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
		[Route("api/ConceptosNom/Actualizar")]
		public HttpResponseMessage Actualizar(TblConceptosNom TblConceptosNom)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);
				Ctrl_Conceptos ctrl_conceptos = new Ctrl_Conceptos(auth);
				Ctrl_LiqConceptos ctrl_liq_concepts = new Ctrl_LiqConceptos(auth);

				List<TblLiqConceptos> lista_liq_conceptos = ctrl_liq_concepts.Actualizar(TblConceptosNom.StrIdConcepto, TblConceptosNom.TblLiqConceptos.ToList());

				TblConceptosNom datos = ctrl_conceptos.Actualizar(TblConceptosNom);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = Convertir(datos)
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
		[Route("api/ConceptosNom/Eliminar")]
		public HttpResponseMessage Eliminar(Guid IdSeguridad)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);
				Ctrl_Conceptos ctrl_conceptos = new Ctrl_Conceptos(auth);
				TblConceptosNom datos = ctrl_conceptos.Eliminar(IdSeguridad);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = Convertir(datos)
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

		[JwtAuthentication]
		[HttpGet]
		[Route("api/ConceptosNom/CargarDefecto")]
		public HttpResponseMessage CargarDefecto()
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);
				Ctrl_Conceptos ctrl_conceptos = new Ctrl_Conceptos(auth);

				ctrl_conceptos.CargarDefecto();

				return Request.CreateResponse(HttpStatusCode.OK, "Proceso ejecutado con Exito");
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}

		private static object Convertir(TblConceptosNom item)
		{

			object resultado = new
			{
				item.IdSeguridad,
				item.IntBase,
				item.IntControlSaldo,
				item.IntCtaCte,
				item.IntEstado,
				item.IntFormaLiquida,
				IntFormaLiquidaDescripcion = (item.IntFormaLiquida > 0) ? Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoLiquidacion>(item.IntFormaLiquida)) : "",
				item.IntGrupo,
				item.IntHaceBase1,
				item.IntHaceBase10,
				item.IntHaceBase11,
				item.IntHaceBase2,
				item.IntHaceBase3,
				item.IntHaceBase4,
				item.IntHaceBase5,
				item.IntHaceBase6,
				item.IntHaceBase7,
				item.IntHaceBase8,
				item.IntHaceBase9,
				item.IntHaceBaseFestivos,
				item.IntHaceBaseH1,
				item.IntHaceBaseH10,
				item.IntHaceBaseH11,
				item.IntHaceBaseH2,
				item.IntHaceBaseH3,
				item.IntHaceBaseH4,
				item.IntHaceBaseH5,
				item.IntHaceBaseH6,
				item.IntHaceBaseH7,
				item.IntHaceBaseH8,
				item.IntHaceBaseH9,
				item.IntHaceBaseOtrosIBC,
				item.IntLiquidaPorEmpleado,
				item.IntOperacion,
				item.IntOperacionHoras,
				IntPeriodicidad = item.IntPeriodicidad.ToString(),
				item.IntPorBaseParaFiscales,
				item.IntPorcentajeBase,
				item.IntPrioridad,
				item.IntRecargo,
				item.IntRecargoFestivo,
				item.IntRestaHorasBase,
				item.IntTipoAusentismo,
				item.IntTipoConcepto,
				IntTipoConceptoDescripcion = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoConcepto>(item.IntTipoConcepto)),
				item.IntValor,
				IntValorBase = item.IntValorBase.ToString(),
				item.StrBeneficiarioPago,
				item.StrConceptoDed,
				item.StrDescripcion,
				item.StrDescripcionPago,
				item.StrGrupoUGPP,
				item.StrIdConcepto,
				item.StrPeriodicidad,
				item.StrUnidad,
				item.StrCodigoDian
			};

			return resultado;
		}

        #region Servicios Web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/ConceptosNomina/Obtener")]
        public HttpResponseMessage Obtener(string codigo_concepto, string codigo_grupo, string tipo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_concepto))
                    throw new Exception("El Código del Concepto es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_grupo))
                    throw new Exception("El Código del Grupo es obligatorio.");
                if (string.IsNullOrWhiteSpace(tipo))
                    throw new Exception("El Tipo es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Conceptos ctrl_Conceptos = new Ctrl_Conceptos(auth);
                List<TblConceptosNom> conceptos = ctrl_Conceptos.ObtenerConceptos(codigo_concepto, codigo_grupo, tipo);

                Concepto new_concepto = new Concepto();
                List<Concepto> lista_tipos = (from concepto in conceptos select new_concepto.Convertir(concepto)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, lista_tipos);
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
