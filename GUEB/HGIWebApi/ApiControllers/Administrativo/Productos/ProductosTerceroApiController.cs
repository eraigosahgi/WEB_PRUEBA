using DevExtreme.AspNet.Mvc;
using HGICtrlAdministrativo;
using HGICtrlAdministrativo.Productos;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;
using System.Net.Http.Formatting;

namespace HGIWebApi.ApiControllers.Administrativo.Productos
{
    [Route("api/ProductosTercero/{action}")]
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

  //      private void ActualizarPermisoMaestro(int maestro)
		//{
		//	/*
		//	 1 = PRODUCTOS
		//	 2 = TERCEROS
		//	*/

		//	switch (maestro)
		//	{
		//		case 1:
  //                  //Metodo para actualizar el permiso según la aplicación
  //                  ActualizarPermisoAplicacion();
  //                  break;
		//		case 2:
		//			CodigoOpcion = CodigosPermisos.Terceros;
		//			break;
		//	}
		//}

		#region Insertar
		[JwtAuthentication]
		[HttpPost]
		public HttpResponseMessage Insertar(FormDataCollection form, string param_filtro)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_ProductosTercero _ctrl = new Ctrl_ProductosTercero(auth);

                var values = form.Get("values");

                var newRegistro = new TblProductosTercero();

                newRegistro.StrProducto = param_filtro;

                JsonConvert.PopulateObject(values, newRegistro);

                //Le damos un valor por defecto a los campos que no se guardan en la grid
                newRegistro.StrLinea = "*";
                newRegistro.StrGrupo = "*";
                newRegistro.StrVinculado = "0";
                newRegistro.IntLista = 0;
                newRegistro.IntDescuento = 0;

                //Guardamos registro
                _ctrl.Insertar(newRegistro);

                //Respuesta correcta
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
		#endregion

		#region Actualizar
		[JwtAuthentication]
		[HttpPut]
		public HttpResponseMessage Actualizar(TblProductosTercero Objeto)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				Ctrl_ProductosTercero _ctrl = new Ctrl_ProductosTercero(auth);

                TblProductosTercero tabla = _ctrl.Actualizar(Objeto);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = Convertir(tabla)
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

        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage ActualizarNew(FormDataCollection form)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Guid key = Guid.Parse(form.Get("key"));
                var values = form.Get("values");

                Ctrl_ProductosTercero _ctrl = new Ctrl_ProductosTercero(auth);

                var registro = _ctrl.Consultar(key);

                if (registro == null)
                {
                    throw new ApplicationException("No se encontro registro" + key);
                }

                JsonConvert.PopulateObject(values, registro);

                _ctrl.Actualizar(registro);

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
        #endregion

        #region Eliminar
        [JwtAuthentication]
		[HttpDelete]
		public HttpResponseMessage Eliminar(FormDataCollection form)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_ProductosTercero _ctrl = new Ctrl_ProductosTercero(auth);

                var key = Guid.Parse(form.Get("key"));

                _ctrl.Eliminar(key);

                return Request.CreateResponse(HttpStatusCode.OK);
			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
                if (e.InnerException.InnerException.Message.Contains("conflict"))
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se pudo eliminar el registro, es posible que ya este asociado a un producto");
                }

                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}
		#endregion

		#region Consultar
		[JwtAuthentication]
		[HttpGet]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_ProductosTercero _ctrl = new Ctrl_ProductosTercero(auth);

                List<TblProductosTercero> datos = _ctrl.Consultar();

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
		public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
				Ctrl_ProductosTercero _objeto = new Ctrl_ProductosTercero(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_ProductosTercero _objeto = new Ctrl_ProductosTercero(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        public class ObjProductosTercero
		{

			public string codigo_tercero { get; set; }
			public string codigo_producto { get; set; }
			public int maestro { get; set; }
		}
        #endregion

        #region Convertir
        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">Lista de TblProductosTercero</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblProductosTercero> result)
        {

            object resultado = result.Select(res => new
            {
                res.StrTercero,
                res.StrLinea,
                res.StrGrupo,
                res.StrProducto,
                res.StrVinculado,
                res.IntPrecio,
                res.IntLista,
                res.IntDescuento,
                res.StrMoneda,
                res.StrRefTercero,
                res.IntOrden,
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblProductosTercero</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblProductosTercero res)
        {

            object resultado = new
            {
                res.StrTercero,
                res.StrLinea,
                res.StrGrupo,
                res.StrProducto,
                res.StrVinculado,
                res.IntPrecio,
                res.IntLista,
                res.IntDescuento,
                res.StrMoneda,
                res.StrRefTercero,
                res.IntOrden,
                res.IdSeguridad,
            };

            return resultado;
        }

        #endregion

    }
}
