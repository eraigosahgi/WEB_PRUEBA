using HGICtrlAdministrativo.Productos;
using HGICtrlGeneral.ImpuestosUnidades;
using HGICtrlGeneral.Localizacion;
using HGICtrlGeneral.Terceros;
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

namespace HGIWebApi.ApiControllers.Herramientas.Interfaz
{
	public class InterfazContableApiController : ApiController
	{
		//Aqui debe ir el permiso de interfaz
		private string CodigoOpcion = CodigosPermisos.Documentos;

		#region Consultar
		[JwtAuthentication]
		[HttpGet]
		[Route("api/InterfazContable/Consultar")]
		public HttpResponseMessage Consultar(string Maestros, bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				//Tipos terceros
				List<TblTiposTercero> ListaTiposTerceros = new List<TblTiposTercero>();
				if (Maestros.Contains("TblTiposTercero"))
				{
					Ctrl_TiposTercero _TiposTerceros = new Ctrl_TiposTercero(auth);
					ListaTiposTerceros = _TiposTerceros.Consultar();
				}

				//Parametro1
				List<TblTerParametro1> ListaParametro1Terceros = new List<TblTerParametro1>();
				if (Maestros.Contains("TblTerParametro1"))
				{
					Ctrl_Parametro1Terceros Parametro1Terceros = new Ctrl_Parametro1Terceros(auth);
					ListaParametro1Terceros = Parametro1Terceros.Consultar();
				}

				//Sucursales
				List<TblSucursales> ListaSucursales = new List<TblSucursales>();
				if (Maestros.Contains("TblSucursales"))
				{
					Ctrl_Sucursales Sucursales = new Ctrl_Sucursales(auth);
					ListaSucursales = Sucursales.Consultar();
				}
				//Centros de costo
				List<TblCCosto> ListaCentrosCosto = new List<TblCCosto>();
				if (Maestros.Contains("TblCCosto"))
				{
					Ctrl_CentrosCostos CentrosCostos = new Ctrl_CentrosCostos(auth);
					ListaCentrosCosto = CentrosCostos.Consultar();
				}

				//Sub Centros de costo
				List<TblSubCCosto> ListaSubCentrosCostos = new List<TblSubCCosto>();
				if (Maestros.Contains("TblSubCCosto"))
				{
					Ctrl_SubcentrosCostos SubCentrosCostos = new Ctrl_SubcentrosCostos(auth);
					ListaSubCentrosCostos = SubCentrosCostos.Consultar();
				}

				//Clases
				List<TblClases> ListaClases = new List<TblClases>();
				if (Maestros.Contains("TblClases"))
				{
					Ctrl_ProductosClase Clases = new Ctrl_ProductosClase(auth);
					ListaClases = Clases.Consultar();
				}

				//tarifas de Iva
				List<TblIvas> ListaTarifasIva = new List<TblIvas>();
				if (Maestros.Contains("TblIvas"))
				{
					Ctrl_TarifasIva TarifasIva = new Ctrl_TarifasIva(auth);
					ListaTarifasIva = TarifasIva.Consultar();
				}
				//Tarifas Impuesto 1
				List<TblImpuesto1> ListaImpuesto1 = new List<TblImpuesto1>();
				if (Maestros.Contains("TblImpuesto1"))
				{
					Ctrl_TarifasImpto1 Impuesto1 = new Ctrl_TarifasImpto1(auth);
					ListaImpuesto1 = Impuesto1.Consultar();
				}
				//Tarifas de retencion en la fuente		
				List<TblRetencionFte> ListaTarifasRetenciones = new List<TblRetencionFte>();
				if (Maestros.Contains("TblRetencionFte"))
				{
					Ctrl_TarifasRetenciones TarifasRetenciones = new Ctrl_TarifasRetenciones(auth);
					ListaTarifasRetenciones = TarifasRetenciones.Consultar();
				}
				//Formas de Pago
				List<TblFormasdePago> ListaFormasPago = new List<TblFormasdePago>();
				if (Maestros.Contains("TblFormasdePago"))
				{
					Ctrl_FormasPago FormasPago = new Ctrl_FormasPago(auth);
					ListaFormasPago = FormasPago.Consultar();
				}





				var resultado = new
				{
					TblTiposTercero = ListaTiposTerceros.Select(d => new
					{
						d.IntIdTipoTercero,
						d.StrDescripcion
					}),
					TblTerParametro1 = ListaParametro1Terceros.Select(d => new
					{
						d.StrIdParametro,
						d.StrDescripcion
					}),

					TblSucursales = ListaSucursales.Select(d => new
					{
						d.StrIdSucursal,
						d.StrDescripcion,
						d.IntEstado,
					}),

					TblCCosto = ListaCentrosCosto.Select(d => new
					{
						d.StrIdCCosto,
						d.StrDescripcion,
						d.IntEstado,
					}),

					TblSubCCosto = ListaSubCentrosCostos.Select(d => new
					{
						d.StrIdSubCCosto,
						d.StrDescripcion,
						d.IntEstado,
					}),
					TblClases = ListaClases.Select(d => new
					{
						d.StrIdClase,
						d.StrDescripcion						
					}),

					TblIvas = ListaTarifasIva.Select(d => new
					{
						d.IntIdIva,
						d.StrDescripcion,
						d.intValor,
						d.intValor2,
					}),
					TblImpuesto1 = ListaImpuesto1.Select(d => new
					{
						d.IntIdCodigo,
						d.StrDescripcion,
						d.intValor,

					}),
					TblRetencionFte = ListaTarifasRetenciones.Select(d => new
					{
						d.IntIdRetencion,
						d.StrDescripcion,
					}),
					TblFormasdePago = ListaFormasPago.Select(d => new
					{
						d.IntIdFormaPago,
						d.StrDescripcion,
					}),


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
		[HttpGet]
		[Route("api/InterfazContable/ConsultarTerceros")]
		public HttpResponseMessage ConsultarTerceros(int desde, int hasta, DateTime fecha_actualizacion)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				//Tipos terceros				
				List<TblTerceros> ListaTerceros = new List<TblTerceros>();
				Ctrl_Terceros _Terceros = new Ctrl_Terceros(auth);
				ListaTerceros = _Terceros.ConsultarConPaginacion(desde, hasta, fecha_actualizacion);


				var TblTerceros = ListaTerceros.Select(d => new
				{
					d.StrIdTercero,
					d.StrNombre,
					d.StrTipoId,
					d.IntDv,
					d.StrApellido1,
					d.StrApellido2,
					d.StrNombre1,
					d.StrNombre2,
					d.StrDireccion,
					d.StrCodPostal,
					d.StrTelefono,
					d.StrCelular,
					d.IntTipoTercero,
					d.StrCiudad,
					d.IntTipoPersona,
					d.IntRegimen,
					d.IntRegimenFiscal,
					d.IntResp05,
					d.IntResp07,
					d.IntResp09,
					d.IntResp35,
					d.IntAutoRetenedor,
					d.IntGranContribuyente,
					d.StrMail,
					d.StrMailFE,
					d.StrParametro1,
					d.IdSeguridad
				});


				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, TblTerceros);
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


		[JwtAuthentication]
		[HttpPost]
		[Route("api/InterfazContable/ImportarPlanContablePCGA")]
		public HttpResponseMessage ImportarPlanContablePCGA(List<TblPlanContablePCGA> PlanContablePCGA)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				HGICtrlGeneral.Contable.Ctrl_PlanContable_PCGA _plancontable_PCGA = new HGICtrlGeneral.Contable.Ctrl_PlanContable_PCGA(auth);

				List<TblPlanContablePCGA> pcga_local = _plancontable_PCGA.Consultar();

				//Se busca que cuentas no existen en el plan local para solo insertar esas
				var query = from l1 in PlanContablePCGA
							join l2 in pcga_local on l1.StrIdCuenta equals l2.StrIdCuenta into gj
							from l3 in gj.DefaultIfEmpty()
							where l3 == null
							select l1;

				foreach (TblPlanContablePCGA item in query)
				{
					try
					{
						item.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;
						_plancontable_PCGA.Insertar(item);
					}
					catch (Exception)
					{
					}
				}

				return Request.CreateResponse(HttpStatusCode.OK);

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
		[HttpPost]
		[Route("api/InterfazContable/ImportarPlanContableNIIF")]
		public HttpResponseMessage ImportarPlanContableNIIF(List<TblPlanContableNIIF> PlanContableNIIF)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				HGICtrlGeneral.Contable.Ctrl_PlanContable_NIIF _plancontable_NIIF = new HGICtrlGeneral.Contable.Ctrl_PlanContable_NIIF(auth);

				List<TblPlanContableNIIF> niif_local = _plancontable_NIIF.Consultar();

				//Se busca que cuentas no existen en el plan local para solo insertar esas
				var query = from l1 in PlanContableNIIF
							join l2 in niif_local on l1.StrIdCuenta equals l2.StrIdCuenta into gj
							from l3 in gj.DefaultIfEmpty()
							where l3 == null
							select l1;

				foreach (TblPlanContableNIIF item in query)
				{
					try
					{
						item.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;
						_plancontable_NIIF.Insertar(item);
					}
					catch (Exception)
					{
					}
				}

				return Request.CreateResponse(HttpStatusCode.OK);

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

