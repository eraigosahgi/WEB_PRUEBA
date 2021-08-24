using HGICtrlAdministrativo.Informes;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlAdministrativo.Productos;
using HGICtrlGeneral;
using HGICtrlGeneral.Usuarios;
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
using static HGICtrlAdministrativo.Productos.Ctrl_Productos;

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
                    Datos = Convertir(producto)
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
                    Datos = Convertir(producto)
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
                    Datos = Convertir(producto)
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


                List<TblProductos> productos = new List<TblProductos>();
                object terceros_genericos = null;

                object resultado;

                if (valida_permiso)
                {
                    productos = _producto.Consultar();
                }
                else
                {
                    terceros_genericos = _producto.ConsultarControlGenerico();
                }

                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Edicion = auth.App_Edicion_Codigo,
                        Datos = Convertir(productos)
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = terceros_genericos;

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
        public HttpResponseMessage ConsultarPorCodigo(string codigo_producto, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlAdministrativo.Productos.Ctrl_Productos _producto = new HGICtrlAdministrativo.Productos.Ctrl_Productos(auth);

                TblProductos producto = _producto.Consultar(codigo_producto);

                object resultado;

                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Datos = Convertir(producto)
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = new
                    {
                        Codigo = producto.StrIdProducto,
                        Descripcion = producto.StrDescripcion,
                        IdSeguridad = producto.IdSeguridad
                    };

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

            //select datos).OrderByDescending(x => x.DatFechaDocumento).Skip(Desde).Take(Hasta).ToList();			
        }


        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/ConsultarExistencia")]
        public HttpResponseMessage ConsultarExistencia(string codigo_producto)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Inventarios ctrl_inventarios = new Ctrl_Inventarios(auth);
                List<Sp_Inventario_Result> saldos_producto = ctrl_inventarios.Consultar(codigo_producto, "0", "*", "*", "*");

                decimal inventario = 0;

                foreach (var item_saldo in saldos_producto)
                {
                    if (item_saldo.IntCantidadFinal.Value > 0)
                        inventario = inventario + ((item_saldo.IntCantidadFinal.HasValue) ? item_saldo.IntCantidadFinal.Value : 0);
                }



                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, inventario);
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

        /// <summary>
        /// Es el mismo consultar existencia, solo que este es para el administrativo y debe mostar el valor negativo
        /// </summary>
        /// <param name="codigo_producto">Codigo de Producto</param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/ConsultarExistenciaAdmin")]
        public HttpResponseMessage ConsultarExistenciaAdmin(string codigo_producto)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Inventarios ctrl_inventarios = new Ctrl_Inventarios(auth);
                List<Sp_Inventario_Result> saldos_producto = ctrl_inventarios.Consultar(codigo_producto, "0", "*", "*", "*");

                decimal inventario = 0;

                foreach (var item_saldo in saldos_producto)
                {
                    inventario = inventario + ((item_saldo.IntCantidadFinal.HasValue) ? item_saldo.IntCantidadFinal.Value : 0);
                }



                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, inventario);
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
                    Edicion = auth.App_Edicion_Codigo,
                    Datos = Convertir(productos)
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

        //GET: api/SaldosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/ConsultarSaldos")]
        public HttpResponseMessage ConsultarSaldos(string id_producto, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Productos _objeto = new Ctrl_Productos(auth);
                //Consultamos el saldo
                var datos = _objeto.ConsultarSaldos(id_producto);

                //Ctrl_Permisos permiso = new Ctrl_Permisos(auth);
                ////Validamos si tiene permiso para ver el costo del producto
                //TblOpcXUsuario opcion = permiso.Consultar(auth.App_Usuario, CodigosPermisos.Costo);

                Ctrl_Empresas _empresa = new Ctrl_Empresas(auth);
                //Validamos si en los parametros generales, estan habilitados algunos campos como talla,lote y color
                var empresa = _empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);

                var resultado = datos.Select(d => new
                {
                    Mostrar_Costo = true, //(opcion.Activado) ? true : false,
                    d.Empresa,
                    d.Bodega,
                    Lote = (empresa.IntInventarioLote == 1) ? d.Lote : "",
                    Talla = (empresa.IntInvTalla == 1) ? d.Talla : "",
                    Color = (empresa.IntInvColor == 1) ? d.Color : "",
                    d.Saldo,
                    Costo = 1,//(opcion.Activado) ? d.Costo : 0,
                    d.Ubicacion
                });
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
        [Route("api/Productos/ConsultarEntradas")]
        public HttpResponseMessage ConsultarEntradas(string id_producto, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Productos _objeto = new Ctrl_Productos(auth);

                //Consultamos las entradas
                var datos = _objeto.ConsultarEntradas(id_producto);

                //Ctrl_Permisos permiso = new Ctrl_Permisos(auth);
                ////Validamos si tiene permiso para ver el costo del producto
                //TblOpcXUsuario opcion = permiso.Consultar(auth.App_Usuario, CodigosPermisos.Costo);

                Ctrl_Empresas _empresa = new Ctrl_Empresas(auth);
                //Validamos si en los parametros generales, estan habilitados algunos campos como talla,lote y color
                var empresa = _empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);

                var result = datos.Select(d => new
                {
                    Mostrar_Costo = true,//(opcion.Activado) ? true : false,
                    d.Tr,
                    d.Descripcion,
                    d.Doc,
                    d.Fecha,
                    d.Tercero,
                    d.Nombre,
                    d.Cantidad,
                    d.Valor,
                    Costo = 1,// (opcion.Activado) ? d.Costo : 0,
                    d.Serie,
                    Lote = (empresa.IntInventarioLote == 1) ? d.Lote : ""
                });

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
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
        [Route("api/Productos/ConsultarSalidas")]
        public HttpResponseMessage ConsultarSalidas(string id_producto, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Productos _objeto = new Ctrl_Productos(auth);
                //Consultaos los datos de salida
                var datos = _objeto.ConsultarSalidas(id_producto);

                //Ctrl_Permisos permiso = new Ctrl_Permisos(auth);
                ////Validamos si tiene permiso para ver el costo del producto
                //TblOpcXUsuario opcion = permiso.Consultar(auth.App_Usuario, CodigosPermisos.Costo);

                Ctrl_Empresas _empresa = new Ctrl_Empresas(auth);
                //Validamos si en los parametros generales, estan habilitados algunos campos como talla,lote y color
                var empresa = _empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);

                var result = datos.Select(d => new
                {
                    Mostrar_Costo = true,// (opcion.Activado) ? true : false,
                    d.Tr,
                    d.Descripcion,
                    d.Doc,
                    d.Fecha,
                    d.Tercero,
                    d.Nombre,
                    d.Cantidad,
                    d.Valor,
                    Costo = 1,//(opcion.Activado) ? d.Costo : 0,
                    d.Serie,
                    Lote = (empresa.IntInventarioLote == 1) ? d.Lote : ""
                });
                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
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

        #region Consultar_Producto_Kardex
        // GET: api/ProductosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/ConsultarProductoKardex")]
        public HttpResponseMessage ConsultarProductoKardex()
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlAdministrativo.Productos.Ctrl_Productos _producto = new HGICtrlAdministrativo.Productos.Ctrl_Productos(auth);

                List<TblProductos> productos = _producto.ConsultarKardex();
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Edicion = auth.App_Edicion_Codigo,
                    //Datos = ConvertirTomaFisico(fisico)



                    Datos = productos.Select(producto => new
                    {
                        StrProducto = producto.StrIdProducto,
                        IntFisico = 0,
                        IntImprimir = false,
                        IdSeguridad = producto.IdSeguridad,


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
		[Route("api/Productos/ConsultarCosto")]
		public HttpResponseMessage ConsultarCosto(string producto, string bodega)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

				Ctrl_ProcesosAdmin _controlador = new Ctrl_ProcesosAdmin(auth);

				var resultado = HGIErp.Ctrl_Administrativo.ObtenerCostoProducto(producto, "0", bodega);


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


        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/ConsultarEcommerce")]
        public HttpResponseMessage ConsultarEcommerce(Guid id_comprador, string codigo_producto, string codigo_categoria, string codigo_parametro1, string ip_imagenes, int cantidad_registros, int cantidad_omision, bool filtra_precios = false, decimal menor_precio = 0, decimal mayor_precio = 0, int tipo_filtro = 0, string texto_filtro = "", int orden_datos = 0, bool precio_tercero = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

                HGICtrlAdministrativo.Productos.Ctrl_Productos _producto = new HGICtrlAdministrativo.Productos.Ctrl_Productos(auth);

                var resultado = _producto.ConsultarEcommerce(id_comprador, codigo_producto, codigo_categoria, codigo_parametro1, ip_imagenes, cantidad_registros, cantidad_omision, filtra_precios, menor_precio, mayor_precio, tipo_filtro, texto_filtro, orden_datos, precio_tercero);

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
        [Route("api/Productos/ValidarCantProductoEcommerce")]
        public HttpResponseMessage ProcesarProductoEcommerce(ProductoEcommerce producto)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

                Ctrl_Productos _producto = new Ctrl_Productos(auth);

                var resultado = _producto.ValidarCantProductoEcommerce(producto);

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
        [Route("api/Productos/ValidarListaEcommerce")]
        public HttpResponseMessage ValidarListaEcommerce(List<ProductoEcommerce> lista_ecommerce)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

                Ctrl_Productos _producto = new Ctrl_Productos(auth);

                var resultado = _producto.ValidarListaEcommerce(lista_ecommerce);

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




        //Convertir
        #region Convertir
        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="productos">Lista de TblProductos</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblProductos> productos)
        {

            object resultado = productos.Select(producto => new
            {
                producto.StrIdProducto,
                producto.StrDescripcion,
                producto.StrUnidad,
                producto.IntIva,
                producto.IntRetencion,
                producto.IntImpuesto1,
                producto.Strauxiliar,
                producto.StrLinea,
                producto.StrGrupo,
                producto.StrClase,
                producto.StrTipo,
                producto.StrUndCompra,
                producto.StrMoneda,
                producto.StrProveedor,
                producto.StrCodAlterno,
                producto.StrOrden,
                producto.StrProductoPpal,
                producto.IntPrecio1,
                producto.IntPrecio2,
                producto.IntPrecio3,
                producto.IntPrecio4,
                producto.IntPrecio5,
                producto.IntPrecio6,
                producto.IntPrecio7,
                producto.IntPrecio8,
                producto.IntImpConsumo,
                producto.IntPrecioCompra,
                producto.IntCapturaCantidad,
                producto.IntAIU,
                producto.IntKardex,
                producto.IntMovil,
                producto.IntMarcado,
                producto.IntPuntos,
                producto.IntIca,
                producto.IntVigente,
                producto.IntManLote,
                producto.IntIvaMonofasico,
                producto.IntActualizaPrecio,
                producto.IntListaChequeo,
                producto.IntDescuento,
                producto.IdSeguridad
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="producto">TblProductos</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblProductos producto)
        {

            object resultado = new
            {
                producto.StrIdProducto,
                producto.StrDescripcion,
                producto.StrUnidad,
                producto.IntIva,
                producto.IntRetencion,
                producto.IntImpuesto1,
                producto.Strauxiliar,
                producto.StrLinea,
                producto.StrGrupo,
                producto.StrClase,
                producto.StrTipo,
                producto.StrUndCompra,
                producto.StrMoneda,
                producto.StrProveedor,
                producto.StrCodAlterno,
                producto.StrOrden,
                producto.StrProductoPpal,
                producto.IntPrecio1,
                producto.IntPrecio2,
                producto.IntPrecio3,
                producto.IntPrecio4,
                producto.IntPrecio5,
                producto.IntPrecio6,
                producto.IntPrecio7,
                producto.IntPrecio8,
                producto.IntImpConsumo,
                producto.IntPrecioCompra,
                producto.IntCapturaCantidad,
                producto.IntAIU,
                producto.IntKardex,
                producto.IntMovil,
                producto.IntMarcado,
                producto.IntPuntos,
                producto.IntIca,
                producto.IntVigente,
                producto.IntManLote,
                producto.IntIvaMonofasico,
                producto.IntActualizaPrecio,
                producto.IntListaChequeo,
                producto.IntDescuento

            };

            return resultado;
        }



        #endregion




        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="fisico">TblProductos</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object ConvertirTomaFisico(TblFisico fisico)
        {

            object resultado = new
            {
                fisico.IntImprimir,
                fisico.StrObservaciones,

            };

            return resultado;
        }








    }
}