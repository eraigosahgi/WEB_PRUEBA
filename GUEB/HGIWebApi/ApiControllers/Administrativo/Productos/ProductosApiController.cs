using HGICtrlAdministrativo.Productos;
using HGICtrlUtilidades;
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

namespace HGIWebApi.ApiControllers.Administrativo.Productos
{
	public class ProductosApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.Productos;


		#region Insertar
		[JwtAuthentication]
		[HttpPost]
		[Route("api/Productos/Insertar")]
		public HttpResponseMessage Insertar(TblProductos TblProducto)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlAdministrativo.Productos.Ctrl_Productos _producto = new HGICtrlAdministrativo.Productos.Ctrl_Productos(auth);

				//Guardamos registro
				TblProductos producto = _producto.Insertar(TblProducto);



				#region Creacion Informacion Adicional
				try
				{
					TblPresentacion presentacion = new TblPresentacion();
					presentacion.StrProducto = TblProducto.StrIdProducto;
					presentacion.StrUnidad = TblProducto.StrUnidad;
					presentacion.IntCantidad = 1;
					HGICtrlAdministrativo.Productos.Ctrl_ProductosPresentacion _presentacion = new HGICtrlAdministrativo.Productos.Ctrl_ProductosPresentacion(auth);
					presentacion = _presentacion.Insertar(presentacion);

					TblProducto.TblPresentacion = new List<TblPresentacion>();
					TblProducto.TblPresentacion.Add(presentacion);

					TblLotes lote = new TblLotes();
					lote.StrProducto = TblProducto.StrIdProducto;
					lote.StrLote = "0";
					lote.StrTalla = "0";
					lote.StrColor = "0";
					lote.StrUbicacion = "0";
					lote.StrUltUbicacion = "0";
					lote.StrUsuarioUbico = "0";
					HGICtrlAdministrativo.Productos.Ctrl_ProductosLote _lote = new HGICtrlAdministrativo.Productos.Ctrl_ProductosLote(auth);
					lote = _lote.Insertar(lote);

					TblProductosXCategoria categoria = new TblProductosXCategoria();
					categoria.StrProducto = TblProducto.StrIdProducto;
					categoria.StrCategoria = "0";
					categoria.IntValor = false;
					HGICtrlAdministrativo.Productos.Ctrl_ProductosCategoria _categoria = new HGICtrlAdministrativo.Productos.Ctrl_ProductosCategoria(auth);
					categoria = _categoria.Insertar(categoria);


					TblProducto.TblProductosXCategoria = new List<TblProductosXCategoria>();
					TblProducto.TblProductosXCategoria.Add(categoria);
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
				#endregion



				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						producto.StrIdProducto,
						producto.StrDescripcion,
						producto.StrUnidad,
						producto.IntIva,
						producto.IntRetencion,
						producto.IntImpuesto1,
						producto.Strauxiliar,
						producto.IntPrecio1,
						producto.IntImpConsumo,
						producto.IntAIU,
					}
				};
				//Respuesta correcta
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
		#endregion

		#region Actualizar
		[JwtAuthentication]
		[HttpPut]
		[Route("api/Productos/Actualizar")]
		public HttpResponseMessage Actualizar(TblProductos TblProductos)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				HGICtrlAdministrativo.Productos.Ctrl_Productos _producto = new HGICtrlAdministrativo.Productos.Ctrl_Productos(auth);

				TblProductos producto = _producto.Actualizar(TblProductos);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						producto.StrIdProducto,
						producto.StrDescripcion,
						producto.StrUnidad,
						producto.IntIva,
						producto.IntRetencion,
						producto.IntImpuesto1,
						producto.Strauxiliar,
						producto.IntPrecio1,
						producto.IntImpConsumo,
						producto.IntAIU,
					}
				};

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
		#endregion

		#region Eliminar
		[JwtAuthentication]
		[HttpDelete]
		[Route("api/Productos/Eliminar")]
		public HttpResponseMessage Eliminar(string codigo_producto)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlAdministrativo.Productos.Ctrl_Productos _producto = new HGICtrlAdministrativo.Productos.Ctrl_Productos(auth);

				TblProductos producto = _producto.Consultar(codigo_producto);

				producto = _producto.Eliminar(producto);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						producto.StrIdProducto,
						producto.StrDescripcion,
						producto.StrUnidad,
						producto.IntIva,
						producto.IntRetencion,
						producto.IntImpuesto1,
						producto.Strauxiliar,
						producto.IntPrecio1,
						producto.IntImpConsumo,
						producto.IntAIU,
					}
				};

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
		#endregion

		#region Consultar
		// GET: api/ProductosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Productos/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				HGICtrlAdministrativo.Productos.Ctrl_Productos _producto = new HGICtrlAdministrativo.Productos.Ctrl_Productos(auth);

				List<TblProductos> productos = _producto.Consultar();

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Datos = productos.Select(producto => new
						{
							producto.StrIdProducto,
							producto.StrDescripcion,
							producto.StrUnidad,
							producto.IntIva,
							producto.IntRetencion,
							producto.IntImpuesto1,
							producto.Strauxiliar,
							producto.IntPrecio1,
							producto.IntImpConsumo,
							producto.IntAIU,
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = productos.Select(d => new
					{
						Codigo = d.StrIdProducto,
						Descripcion = d.StrDescripcion,
						Precio = d.IntPrecio1
					});

				}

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


		// GET: api/ProductosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Productos/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(string codigo_producto)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlAdministrativo.Productos.Ctrl_Productos _producto = new HGICtrlAdministrativo.Productos.Ctrl_Productos(auth);

				TblProductos producto = _producto.Consultar(codigo_producto);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						producto.StrIdProducto,
						producto.StrDescripcion,
						producto.StrUnidad,
						producto.IntIva,
						producto.IntRetencion,
						producto.IntImpuesto1,
						producto.Strauxiliar,
						producto.IntPrecio1,
						producto.IntImpConsumo,
						producto.IntAIU,
					}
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

			//select datos).OrderByDescending(x => x.DatFechaDocumento).Skip(Desde).Take(Hasta).ToList();			
		}

		// GET: api/ProductosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Productos/ConsultarConPaginacion")]
		public HttpResponseMessage ConsultarConPaginacion(int desde, int hasta)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlAdministrativo.Productos.Ctrl_Productos _producto = new HGICtrlAdministrativo.Productos.Ctrl_Productos(auth);

				List<TblProductos> productos = _producto.ConsultarConPaginacion(desde, hasta);
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = productos.Select(producto => new
					{
						producto.StrIdProducto,
						producto.StrDescripcion,
						producto.StrUnidad,
						producto.IntIva,
						producto.IntRetencion,
						producto.IntImpuesto1,
						producto.Strauxiliar,
						producto.IntPrecio1,
						producto.IntImpConsumo,
						producto.IntAIU,
					})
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

			//select datos).OrderByDescending(x => x.DatFechaDocumento).Skip(Desde).Take(Hasta).ToList();			
		}



		[JwtAuthentication]
		[HttpGet]
		[Route("api/Productos/ConsultarEcommerce")]
		public HttpResponseMessage ConsultarEcommerce(string codigo_producto, string codigo_categoria, string codigo_parametro1, string ip_imagenes, int cantidad_registros, int cantidad_omision, bool filtra_precios = false, decimal menor_precio = 0, decimal mayor_precio = 0, int tipo_filtro = 0, string texto_filtro = "", int orden_datos = 0, bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, valida_permiso, Crud.Consultar, User);

				HGICtrlAdministrativo.Productos.Ctrl_Productos _producto = new HGICtrlAdministrativo.Productos.Ctrl_Productos(auth);

				var resultado = _producto.ConsultarEcommerce(codigo_producto, codigo_categoria, codigo_parametro1, ip_imagenes, cantidad_registros, cantidad_omision, filtra_precios, menor_precio, mayor_precio, tipo_filtro, texto_filtro, orden_datos);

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



		#endregion


		#region Ecommerce

		// GET: api/ProductosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Productos/ConsultarPorId")]
		public HttpResponseMessage ConsultarPorId(string codigo_producto)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlAdministrativo.Productos.Ctrl_Productos _producto = new HGICtrlAdministrativo.Productos.Ctrl_Productos(auth);

				TblProductos producto = _producto.Consultar(codigo_producto);

				Ctrl_Imagenes _imagenes = new Ctrl_Imagenes(auth);

				List<TblImagenes> lista_imagenes = _imagenes.ConsultarPorTablayCodigo("TblProductos", codigo_producto);

				string ruta_publica = "";
				if (lista_imagenes != null)
				{
					//Esta ruta se debe agregar en la licencia
					ruta_publica = Cl_Dms.ObtenerUrl("http://localhost:51000/", auth.Empresa_Identificacion, "1", 1, Cl_Dms.DmsTipo.ProductoImagen);
				}

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						producto.StrIdProducto,
						producto.StrDescripcion,
						producto.StrUnidad,
						producto.IntIva,
						producto.IntRetencion,
						producto.IntImpuesto1,
						producto.Strauxiliar,
						producto.IntPrecio1,
						producto.IntImpConsumo,
						producto.IntAIU,
						producto.IdSeguridad,
						producto.StrDescripcionCorta,
						imagenes = lista_imagenes.Select(d => new
						{
							d.IntOrden,
							imagen = string.Format("{0}/{1}.png", ruta_publica, d.IdSeguridad)
						}
						)
					}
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

			//select datos).OrderByDescending(x => x.DatFechaDocumento).Skip(Desde).Take(Hasta).ToList();			
		}

		#endregion


	}
}