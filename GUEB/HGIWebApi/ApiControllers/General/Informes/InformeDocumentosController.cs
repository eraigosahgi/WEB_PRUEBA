using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Informes;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi
{

	public class InformeDocumentosController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.InformesMovimiento;

		[JwtAuthentication]
		[HttpGet]
		[Route("api/InformeDocumentos/ConsultarCampos")]
		public HttpResponseMessage ConsultarCampos(string Informe, bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);


				var resultado = ListaCampos(Informe);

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
		[Route("api/InformeDocumentos/ConsultarInformes")]
		public HttpResponseMessage ConsultarInformes(string informe, bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);
				Ctrl_Permisos controlador_permisos = new Ctrl_Permisos(auth);

				var resultado = controlador_permisos.ConsultarListaInformes(auth.App_Usuario, informe);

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


		#region ListaCamposPorPermiso

		public List<ObjListaCampos> ListaCampos(string Informe)
		{

			List<ObjListaCampos> Lista = new List<ObjListaCampos>();
			switch (Informe)
			{
				//Documentos
				case "104111":
					Lista = ListaCampos104111();
					break;
			}
			return Lista;
		}

		private List<ObjListaCampos> ListaCampos104111()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { campo = "Año", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { campo = "Bodega", ruta_servicio = "TblBodegas" });
				//Lista.Add(new ObjListaCampos() { campo = "BodegaAux", ruta_servicio = "TblBodegas" });
				//Lista.Add(new ObjListaCampos() { campo = "Caja", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { campo = "Cartera", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { campo = "CCosto", ruta_servicio = "TblCCosto" });
				Lista.Add(new ObjListaCampos() { campo = "Ciudad", ruta_servicio = "api/Ciudades/Consultar" });
				//Lista.Add(new ObjListaCampos() { campo = "Clase", ruta_servicio = "TblClases" });
				//Lista.Add(new ObjListaCampos() { campo = "Dependencia", ruta_servicio = "TblDependencias" });
				Lista.Add(new ObjListaCampos() { campo = "Dia", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { campo = "DiaSem", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { campo = "Documento", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { campo = "DocRef", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { campo = "Fecha", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { campo = "Gestionado", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { campo = "Imprimir", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { campo = "Inmueble", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { campo = "Mes", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { campo = "Pedido", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { campo = "Regimen", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { campo = "Referencia", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { campo = "Referencia1", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { campo = "Referencia2", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { campo = "Referencia3", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { campo = "Sector", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { campo = "SectorDep", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { campo = "Sucursal", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { campo = "SubCCosto", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { campo = "Supervisor", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { campo = "Tercero", ruta_servicio = "api/Terceros/Consultar" });
				//Lista.Add(new ObjListaCampos() { campo = "TerceroAux", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { campo = "TipoEvento", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { campo = "TipoTercero", ruta_servicio = "TblTiposTercero" });
				Lista.Add(new ObjListaCampos() { campo = "Transaccion", ruta_servicio = "api/Transacciones/Consultar" });
				Lista.Add(new ObjListaCampos() { campo = "Usuario", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { campo = "Vendedor", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { campo = "Zona", ruta_servicio = "" });
				//Forma.GrupoReporte.ALista(37) = Cl_VariablesGlobales.DocParametro1
				//Forma.GrupoReporte.ALista(38) = Cl_VariablesGlobales.TerParametro1
				//Forma.GrupoReporte.ALista(39) = Cl_VariablesGlobales.TerParametro2
				//Forma.GrupoReporte.ALista(40) = Cl_VariablesGlobales.TerParametro3
				//Forma.GrupoReporte.ALista(41) = Cl_VariablesGlobales.TerParametro4
				//Forma.GrupoReporte.ALista(42) = Cl_VariablesGlobales.TerParametro5
				return Lista;
			}
			catch (Exception)
			{

				throw;
			}
		}

		#endregion

	}

}