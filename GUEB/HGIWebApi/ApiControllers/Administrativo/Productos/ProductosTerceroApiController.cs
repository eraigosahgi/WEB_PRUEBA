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
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Administrativo.Productos
{
	public class ProductosTerceroApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.Productos;


        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {

                case 26:
                    CodigoOpcion = CodigosPermisos.PosProductos;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Productos; //Permiso administrativo
                    break;
            }
        }

        private void ActualizarPermisoMaestro(int maestro)
		{
			/*
			 1 = PRODUCTOS
			 2 = TERCEROS
			*/

			switch (maestro)
			{
				case 1:
                    //Metodo para actualizar el permiso según la aplicación
                    ActualizarPermisoAplicacion();
                    break;
				case 2:
					CodigoOpcion = CodigosPermisos.Terceros;
					break;
			}
		}

		#region Insertar
		[JwtAuthentication]
		[HttpPost]
		[Route("api/ProductosTercero/Insertar")]
		public HttpResponseMessage Insertar(TblProductosTercero TblProductosTercero, int maestro, bool completar = false)
		{
			try
			{
				ActualizarPermisoMaestro(maestro);

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				Ctrl_ProductosTercero ctrl_productos_tercero = new Ctrl_ProductosTercero(auth);
				TblProductosTercero datos = ctrl_productos_tercero.Insertar(TblProductosTercero, completar);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Imprimir,
					Datos = new
					{
						datos.IdSeguridad,
						datos.IntDescuento,
						datos.IntLista,
						datos.IntOrden,
						datos.IntPrecio,
						datos.StrGrupo,
						datos.StrLinea,
						datos.StrMoneda,
						datos.StrProducto,
						datos.StrRefTercero,
						datos.StrTercero,
						datos.StrVinculado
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
		[Route("api/ProductosTercero/Actualizar")]
		public HttpResponseMessage Actualizar(TblProductosTercero TblProductosTercero, int maestro, bool completar = false)
		{
			try
			{
				ActualizarPermisoMaestro(maestro);

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				Ctrl_ProductosTercero ctrl_productos_tercero = new Ctrl_ProductosTercero(auth);
				TblProductosTercero datos = ctrl_productos_tercero.Actualizar(TblProductosTercero, completar);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IdSeguridad,
						datos.IntDescuento,
						datos.IntLista,
						datos.IntOrden,
						datos.IntPrecio,
						datos.StrGrupo,
						datos.StrLinea,
						datos.StrMoneda,
						datos.StrProducto,
						datos.StrRefTercero,
						datos.StrTercero,
						datos.StrVinculado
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

		#region Eliminar
		[JwtAuthentication]
		[HttpDelete]
		[Route("api/ProductosTercero/Eliminar")]
		public HttpResponseMessage Eliminar(Guid IdSeguridad, int maestro)
		{
			try
			{
				ActualizarPermisoMaestro(maestro);

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				Ctrl_ProductosTercero ctrl_productos_tercero = new Ctrl_ProductosTercero(auth);
				TblProductosTercero datos = ctrl_productos_tercero.Eliminar(IdSeguridad);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IdSeguridad,
						datos.IntDescuento,
						datos.IntLista,
						datos.IntOrden,
						datos.IntPrecio,
						datos.StrGrupo,
						datos.StrLinea,
						datos.StrMoneda,
						datos.StrProducto,
						datos.StrRefTercero,
						datos.StrTercero,
						datos.StrVinculado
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
		[JwtAuthentication]
		[HttpGet]
		[Route("api/ProductosTercero/Consultar")]
		public HttpResponseMessage Consultar(string codigo_tercero, string codigo_producto, int maestro)
		{
			try
			{
				ActualizarPermisoMaestro(maestro);
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_ProductosTercero ctrl_productos_tercero = new Ctrl_ProductosTercero(auth);
				List<TblProductosTercero> datos = ctrl_productos_tercero.Consultar(codigo_tercero, codigo_producto);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = datos.Select(item => new
					{
						item.IdSeguridad,
						item.IntDescuento,
						item.IntLista,
						item.IntOrden,
						item.IntPrecio,
						item.StrGrupo,
						item.StrLinea,
						item.StrMoneda,
						item.StrProducto,
						item.StrRefTercero,
						item.StrTercero,
						item.StrVinculado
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
		}
		[JwtAuthentication]
		[HttpPost]
		[Route("api/ProductosTercero/Consultar")]
		public HttpResponseMessage Consultar(ObjProductosTercero productos_tercero)
		{
			try
			{
				ActualizarPermisoMaestro(productos_tercero.maestro);
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_ProductosTercero ctrl_productos_tercero = new Ctrl_ProductosTercero(auth);
				List<TblProductosTercero> datos = ctrl_productos_tercero.Consultar(productos_tercero.codigo_tercero, productos_tercero.codigo_producto);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = datos.Select(item => new
					{
						item.IdSeguridad,
						item.IntDescuento,
						item.IntLista,
						item.IntOrden,
						item.IntPrecio,
						item.StrGrupo,
						item.StrLinea,
						item.StrMoneda,
						item.StrProducto,
						item.StrRefTercero,
						item.StrTercero,
						item.StrVinculado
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
		}

		public class ObjProductosTercero
		{

			public string codigo_tercero { get; set; }
			public string codigo_producto { get; set; }
			public int maestro { get; set; }
		}
		#endregion

	}
}
