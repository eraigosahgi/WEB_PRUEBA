using HGICtrlGeneral.Utilitarios;
using HGIData.Modelo;
using HGICtrlUtilidades;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;
using HGICtrlGeneral;
using DevExtreme.AspNet.Mvc;
using System.Net.Http.Formatting;
using Newtonsoft.Json;
using HGICtrlAdministrativo.Movimientos;
using DevExpress.CodeParser;


namespace HGIWebApi.ApiControllers.General.Utilitarios
{
	public class ProductoCantidadDTO
	{
		public string CodigoProducto { get; set; }
		public decimal Cantidad { get; set; }
		public int TipoCodigo { get; set; }
	}

	public class ConsultaPorProductoRequest
	{
		public decimal Cantidad { get; set; }
		public List<string> Lineas { get; set; } = new List<string>();
		public List<string> Grupos { get; set; } = new List<string>();
	}
	public class ImprimirEtiquetasApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.PosImpresionEtiquetas;

		private void ActualizarPermisoAplicacion()
		{
			int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

			switch (aplicacion)
			{
				case 26:
					CodigoOpcion = CodigosPermisos.PosImpresionEtiquetas;
					break;
			}
		}

		[JwtAuthentication]
		[HttpGet]
		[Route("api/ImpresionEtiquetas/ConsultarDetalleDocumento")]
		public HttpResponseMessage ConsultarDetalleDocumento(string codigo_transaccion, int codigo_documento, bool valida_permiso = true)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_ImpresionEtiquetas _impEtiquetas = new Ctrl_ImpresionEtiquetas(auth);
				Ctrl_DocumentosDetalle _detalle = new Ctrl_DocumentosDetalle(auth);
				List<TblDetalleDocumentos> lista_detalle = new List<TblDetalleDocumentos>();
				lista_detalle = _detalle.Consultar(codigo_transaccion, codigo_documento);

				lista_detalle = _impEtiquetas.agruparPorProducto(lista_detalle);
				List<ProductoInfoDTO> resultado = new List<ProductoInfoDTO>();

				foreach (var detalle in lista_detalle)
				{
					string codigo = detalle.StrProducto;
					decimal cantidad = detalle.IntCantidadDoc;

					var productos = _impEtiquetas.ObtenerDatosProductoLista(codigo, cantidad);

					if (productos != null)
					{
						if (productos != null && productos.Count > 0)
							resultado.AddRange(productos);
					}
				}

				var respuesta = new
				{
					Permisos = new
					{
						Ingresar = auth.App_Opcion_Usuario.Ingresar,
						Editar = auth.App_Opcion_Usuario.Editar,
						Eliminar = auth.App_Opcion_Usuario.Eliminar,
						Imprimir = auth.App_Opcion_Usuario.Imprimir
					},
					Datos = resultado
				};


				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpPost]
		[Route("api/ImpresionEtiquetas/ConsultarProducto")]
		public HttpResponseMessage ConsultarProducto(List<ProductoCantidadDTO> listaProductos, bool valida_permiso = true)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_ImpresionEtiquetas _impEtiquetas = new Ctrl_ImpresionEtiquetas(auth);

				List<ProductoInfoDTO> resultado = new List<ProductoInfoDTO>();

				if (listaProductos == null)
					return null;

				foreach (var item in listaProductos)
				{
					var productos = _impEtiquetas.ObtenerDatosProductoLista(item.CodigoProducto, item.Cantidad, item.TipoCodigo);
					if (productos != null && productos.Count > 0)
						resultado.AddRange(productos);
				}

				var respuesta = new
				{
					Permisos = new
					{
						Ingresar = auth.App_Opcion_Usuario.Ingresar,
						Editar = auth.App_Opcion_Usuario.Editar,
						Eliminar = auth.App_Opcion_Usuario.Eliminar,
						Imprimir = auth.App_Opcion_Usuario.Imprimir
					},
					Datos = resultado
				};


				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpPost]
		[Route("api/ImpresionEtiquetas/ConsultaxLineaGrupo")]
		public HttpResponseMessage ConsultarxProducto(ConsultaPorProductoRequest req, bool valida_permiso = true)
		{
			try
			{
				string cadenaLineas = req.Lineas != null && req.Lineas.Any()
		? string.Join(",", req.Lineas.Select(l => $"\"{l}\""))
		: string.Empty;

				string cadenaGrupos = req.Grupos != null && req.Grupos.Any()
					? string.Join(",", req.Grupos.Select(g => $"\"{g}\""))
					: string.Empty;
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_ImpresionEtiquetas _impEtiquetas = new Ctrl_ImpresionEtiquetas(auth);

				List<ProductoInfoDTO> resultado = new List<ProductoInfoDTO>();

				resultado = _impEtiquetas.ObtenerDatosPorLineaGrupo(null, req.Cantidad, cadenaLineas, cadenaGrupos);

				var respuesta = new
				{
					Permisos = new
					{
						Ingresar = auth.App_Opcion_Usuario.Ingresar,
						Editar = auth.App_Opcion_Usuario.Editar,
						Eliminar = auth.App_Opcion_Usuario.Eliminar,
						Imprimir = auth.App_Opcion_Usuario.Imprimir
					},
					Datos = resultado
				};


				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}
	}


}