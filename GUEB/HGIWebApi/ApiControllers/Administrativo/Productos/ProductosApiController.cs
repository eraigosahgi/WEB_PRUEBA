using DevExpress.CodeParser.Diagnostics;
using DevExtreme.AspNet.Mvc;
using FworkHgi;
using HGICtrlAdministrativo.Informes;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlAdministrativo.Movimientos.Herramientas;
using HGICtrlAdministrativo.Productos;
using HGICtrlGeneral;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.HGIErp_Funciones;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIData.Objetos;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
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
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Productos };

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

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/Productos/Insertar")]
        public HttpResponseMessage Insertar(TblProductos TblProducto)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                HGICtrlAdministrativo.Productos.Ctrl_Productos _producto = new HGICtrlAdministrativo.Productos.Ctrl_Productos(auth);

                TblProducto.StrIdProducto = TblProducto.StrIdProducto.Trim();

                //Guardamos registro
                TblProductos producto = _producto.Insertar(TblProducto);
                #region Creacion Informacion Adicional
                try
                {
                    TblPresentacion presentacion = new TblPresentacion();
                    presentacion.StrProducto = TblProducto.StrIdProducto;
                    presentacion.StrUnidad = TblProducto.StrUnidad;
                    presentacion.IntCantidad = 1;
                    HGICtrlAdministrativo.Ctrl_ProductosPresentacion _presentacion = new HGICtrlAdministrativo.Ctrl_ProductosPresentacion(auth);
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
            catch (Exception e)
            {
                if (e.InnerException != null)
                {
                    if (e.InnerException.InnerException.Message.Contains("PRIMARY KEY"))
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "Ya existe un registro con código '" + TblProducto.StrIdProducto + "'.");
                    }
                }
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [JwtAuthentication]
        [HttpPost]
        [Route("api/Productos/SubirImagenPresentacion")]
        public HttpResponseMessage SubirImagenPresentacion(string codigo_producto)
        {
            try
            {

                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                byte[] bytes = null;

                var file = HttpContext.Current.Request.Files.Count > 0 ? HttpContext.Current.Request.Files[0] : null;

                if (file != null && file.ContentLength > 0)
                {
                    Ctrl_Imagenes _ctrl = new Ctrl_Imagenes(auth);

                    using (var stream = new MemoryStream())
                    {
                        file.InputStream.CopyTo(stream);
                        bytes = stream.ToArray();
                    }

                    TblImagenes imagen = _ctrl.ActualizarImagenPresentacion(codigo_producto, bytes);

                }
                else
                {
                    throw new ApplicationException("Debe cargar una imagen");
                }

                string Resultado = Convert.ToBase64String(bytes);


                return Request.CreateResponse(HttpStatusCode.OK, Resultado);
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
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
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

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
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                HGICtrlAdministrativo.Productos.Ctrl_Productos _producto = new HGICtrlAdministrativo.Productos.Ctrl_Productos(auth);

                TblProductos producto = _producto.Consultar(codigo_producto);

                producto = _producto.Eliminar(producto);

                Ctrl_ProductosLote _producto_lote = new Ctrl_ProductosLote(auth);

                _producto_lote.EliminarAllProducto(codigo_producto);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(producto)
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                {
                    if (e.InnerException.InnerException.Message.Contains("The DELETE statement conflicted with the REFERENCE") || e.InnerException.InnerException.Message.Contains("Instrucción DELETE en conflicto con la restricción REFERENCE"))
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se puede eliminar el producto porque ya tiene movimientos asociados");
                    }
                }
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [JwtAuthentication]
        [HttpDelete]
        [Route("api/Productos/EliminarImagenPresentacion")]
        public HttpResponseMessage EliminarImagenPresentacion(string codigo_producto)
        {
            try
            {

                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Eliminar, User);

                Ctrl_Imagenes _ctrl = new Ctrl_Imagenes(auth);

                _ctrl.EliminarPresentacionProducto(codigo_producto);

                return Request.CreateResponse(HttpStatusCode.OK, true);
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
        [Route("api/Productos/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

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
                    terceros_genericos = _producto.ConsultarControlGenerico("*", "*", "*", "*");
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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/ConsultaProductosGeneral")]
        public HttpResponseMessage ConsultaProductosGeneral(string codigo_producto)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                
                string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(auth.BD_Servidor, auth.BD_Nombre, 1, auth.BD_Usuario, auth.BD_Clave, 1, auth.App_Usuario);


                string StrSql = string.Empty;
                decimal cantidad_total = 0m;
                DataTable dt_saldos_bodega = new DataTable();
                string imagen_prod = "";

                StrSql += "SELECT " + Environment.NewLine;
                StrSql += "    IntMuestraImagenPv, " + Environment.NewLine;
                StrSql += "    IntMuestraListaPrPv, " + Environment.NewLine;
                StrSql += "    IntListaPrecioPv, " + Environment.NewLine;
                StrSql += "    IntMuestraExistenciaTotalPv, " + Environment.NewLine;
                StrSql += "    IntMuestraBodegaPv " + Environment.NewLine;
                StrSql += "FROM TblUsuarios " + Environment.NewLine;
                StrSql += "WHERE StrIdUsuario = '" + auth.App_Usuario + "'" + Environment.NewLine;

                var CMD1 = new HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL(1, auth.BD_Servidor, auth.BD_Nombre, 1, auth.BD_Usuario, auth.BD_Clave, auth.App_Codigo, auth.App_Usuario);
                DataTable dt_usuario = CMD1.SelectSqlDataSet(StrSql, "TB1").Tables["TB1"];

                short muestraImagen = 0;
                if (dt_usuario.Rows.Count > 0 && dt_usuario.Rows[0]["IntMuestraImagenPv"] != DBNull.Value)
                {
                    muestraImagen = Convert.ToInt16(dt_usuario.Rows[0]["IntMuestraImagenPv"]);
                }

                short puedeVerExistTotal = 0;
                if (dt_usuario.Rows.Count > 0 && dt_usuario.Rows[0]["IntMuestraExistenciaTotalPv"] != DBNull.Value)
                {
                    puedeVerExistTotal = Convert.ToInt16(dt_usuario.Rows[0]["IntMuestraExistenciaTotalPv"]);
                }

                short noMuestraBodega = 0;
                if (dt_usuario.Rows.Count > 0 && dt_usuario.Rows[0]["IntMuestraBodegaPv"] != DBNull.Value)
                {
                    puedeVerExistTotal = Convert.ToInt16(dt_usuario.Rows[0]["IntMuestraBodegaPv"]);
                }

                int listaPrecio = 1;
                if (dt_usuario.Rows.Count > 0 && dt_usuario.Rows[0]["IntListaPrecioPv"] != DBNull.Value)
                {
                    listaPrecio = Convert.ToInt32(dt_usuario.Rows[0]["IntListaPrecioPv"]);
                }

                string colPrecio = "IntPrecio" + listaPrecio;

                StrSql = string.Empty;
                StrSql += "SELECT " + Environment.NewLine;
                StrSql += "    StrIdProducto, " + Environment.NewLine;
                StrSql += "    StrDescripcion, " + Environment.NewLine;
                StrSql += "    StrLinea, " + Environment.NewLine;
                StrSql += "    " + colPrecio + " AS PrecioLista " + Environment.NewLine;
                StrSql += "FROM TblProductos " + Environment.NewLine;
                StrSql += "WHERE StrIdProducto = '" + codigo_producto + "'" + Environment.NewLine;

                var CMD2 = new HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL(1, auth.BD_Servidor, auth.BD_Nombre, 1, auth.BD_Usuario, auth.BD_Clave, auth.App_Codigo, auth.App_Usuario);
                DataTable dt_producto = CMD2.SelectSqlDataSet(StrSql, "TB2").Tables["TB2"];

                if (puedeVerExistTotal == 1)
                {
                    StrSql = string.Empty;

                    StrSql += "SELECT " + Environment.NewLine;
                    StrSql += "    ISNULL(SUM(CASE WHEN x.CantidadFinal > 0 THEN x.CantidadFinal ELSE 0 END), 0) AS CantidadTotalPositiva " + Environment.NewLine;
                    StrSql += "FROM ( " + Environment.NewLine;
                    StrSql += "    SELECT q.IntBodega, SUM(q.IntCantidadFinal) AS CantidadFinal " + Environment.NewLine;
                    StrSql += "    FROM QrySaldosInvCant q " + Environment.NewLine;
                    StrSql += "    INNER JOIN TblBodegas b " + Environment.NewLine;
                    StrSql += "        ON TRY_CONVERT(int, b.IntIdBodega) = q.IntBodega " + Environment.NewLine;
                    StrSql += "       AND ISNULL(b.IntVisibleEnConsulta, 0) = 1 " + Environment.NewLine;
                    StrSql += "       AND ISNULL(b.IntEstado, 0) = 0 " + Environment.NewLine;
                    StrSql += "    WHERE q.IntEmpresa = " + auth.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                    StrSql += "      AND q.IntAno      = " + auth.App_Parametros.UsuarioAnyo + Environment.NewLine;
                    StrSql += "      AND q.IntPeriodo  = " + auth.App_Parametros.UsuarioPeriodo + Environment.NewLine;
                    StrSql += "      AND q.StrProducto = '" + codigo_producto + "'" + Environment.NewLine;
                    StrSql += "    GROUP BY q.IntBodega " + Environment.NewLine;
                    StrSql += ") x " + Environment.NewLine;

                    cantidad_total = Convert.ToDecimal(HGICtrlUtilidades.Funciones.Cl_FuncionesBD.RetornaSql(StrSql, conexion_sql, true)); 
                }

                if (noMuestraBodega != 0)
                {
                    StrSql = string.Empty;

                    StrSql += "SELECT " + Environment.NewLine;
                    StrSql += "    q.IntBodega, " + Environment.NewLine;
                    StrSql += "    b.StrBodega AS Bodega, " + Environment.NewLine;
                    StrSql += "    SUM(q.IntCantidadFinal) AS CantidadFinal " + Environment.NewLine;
                    StrSql += "FROM QrySaldosInvCant q " + Environment.NewLine;
                    StrSql += "INNER JOIN TblBodegas b " + Environment.NewLine;
                    StrSql += "    ON TRY_CONVERT(int, b.IntIdBodega) = q.IntBodega " + Environment.NewLine;
                    StrSql += "   AND ISNULL(b.IntVisibleEnConsulta, 0) = 1 " + Environment.NewLine;
                    StrSql += "   AND ISNULL(b.IntEstado, 0) = 0 " + Environment.NewLine;
                    StrSql += "WHERE q.IntEmpresa = " + auth.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                    StrSql += "  AND q.IntAno      = " + auth.App_Parametros.UsuarioAnyo + Environment.NewLine;
                    StrSql += "  AND q.IntPeriodo  = " + auth.App_Parametros.UsuarioPeriodo + Environment.NewLine;
                    StrSql += "  AND q.StrProducto = '" + codigo_producto + "'" + Environment.NewLine;
                    StrSql += "GROUP BY q.IntBodega, b.StrBodega " + Environment.NewLine;
                    StrSql += "ORDER BY q.IntBodega " + Environment.NewLine;

                    var CMD3 = new HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL(1, auth.BD_Servidor, auth.BD_Nombre, 1, auth.BD_Usuario, auth.BD_Clave, auth.App_Codigo, auth.App_Usuario);
                    dt_saldos_bodega = CMD3.SelectSqlDataSet(StrSql, "TB3").Tables["TB3"]; 
                }

                if (muestraImagen == 1)
                {

                    Ctrl_Imagenes _ctrl = new Ctrl_Imagenes(auth);
                    TblImagenes imagen = _ctrl.ConsultarPorTablaCodigoOrden("TblProductos", codigo_producto, 0);
                    if (imagen != null)
                    {
                        imagen_prod = (imagen.Imagen != null) ? Convert.ToBase64String(imagen.Imagen) : "";
                    } 
                }

                var resp = new
                {
                    dt_producto,
                    cantidad_total,
                    dt_saldos_bodega,
                    imagen_prod
                };

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resp);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/ConsultarPorId")]
        public HttpResponseMessage ConsultarPorId(string codigo_producto)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

            //select datos).OrderByDescending(x => x.DatFechaDocumento).Skip(Desde).Take(Hasta).ToList();			
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(string codigo_producto, bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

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
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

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
        public HttpResponseMessage ConsultarExistenciaAdmin(string codigo_producto, string transaccion, string bodega = "0", string lote = "0", string talla = "0", string color = "0", short Pxlotes = 0)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                decimal inventario = 0;
                decimal saldo = 0;
                bool maneja_kardex = false;

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Productos _productos = new Ctrl_Productos(auth);

                TblProductos productos = new TblProductos();

                productos = _productos.Consultar(codigo_producto);

                if (productos != null)
                {
                    if (productos.IntKardex == 1)
                    {
                        maneja_kardex = true;
                        Ctrl_Inventarios ctrl_inventarios = new Ctrl_Inventarios(auth);
                        Cl_FuncionesBDErp ctrl_erp = new Cl_FuncionesBDErp(auth);

                        try
                        {
                            inventario = ctrl_inventarios.ConsultarInventario(codigo_producto, bodega, lote, talla, color, Pxlotes);
                            saldo = inventario - ctrl_erp.GetSaldoPedidoTotalXProducto(transaccion, codigo_producto);
                        }
                        catch (Exception)
                        {
                        }
                    }
                }

                object respuesta = new
                {
                    inventario,
                    saldo,
                    maneja_kardex,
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
        [HttpGet]
        [Route("api/Productos/ConsultarExistenciaPorBodegas")]
        public HttpResponseMessage ConsultarExistenciaPorBodegas(string codigo_producto, string bodega)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Productos _productos = new Ctrl_Productos(auth);
                //TblProductos productos = new TblProductos();

                //productos = _productos.Consultar(codigo_producto);

                //if (productos.IntKardex == 1)
                //{

                Ctrl_Inventarios ctrl_inventarios = new Ctrl_Inventarios(auth);
                List<Sp_Inventario_Result> inventario = new List<Sp_Inventario_Result>();
                try
                {
                    inventario = ctrl_inventarios.Consultar(codigo_producto, bodega, "*", "*", "*");
                }
                catch (Exception)
                {
                }
                //}
                //else
                //{
                //    throw new ApplicationException("Producto no maneja kardex");
                //}


                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, inventario);
            }

            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/ConsultarConPaginacion")]
        public HttpResponseMessage ConsultarConPaginacion(int desde, int hasta)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

            //select datos).OrderByDescending(x => x.DatFechaDocumento).Skip(Desde).Take(Hasta).ToList();			
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/ConsultarSaldos")]
        public HttpResponseMessage ConsultarSaldos(string id_producto, bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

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
                    Costo = d.Costo,
                    d.Ubicacion
                });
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
        [Route("api/Productos/ConsultarEntradas")]
        public HttpResponseMessage ConsultarEntradas(string id_producto, bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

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
                    Costo = d.Costo,
                    d.Serie,
                    Lote = (empresa.IntInventarioLote == 1) ? d.Lote : ""
                });

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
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
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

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
                    Costo = d.Costo,
                    d.Serie,
                    Lote = (empresa.IntInventarioLote == 1) ? d.Lote : ""
                });
                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/Obtener")]
        public HttpResponseMessage Obtener(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true, bool todos = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Productos _objeto = new Ctrl_Productos(auth);

                var resultado = _objeto.Obtener(loadOptions, todos);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/Obtener")]
        public HttpResponseMessage Obtener(DataSourceLoadOptions loadOptions, bool valida_permiso = true, bool todos = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Productos _objeto = new Ctrl_Productos(auth);

                var resultado = _objeto.Obtener(loadOptions, todos);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false, bool todos = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Productos ctrl_productos = new Ctrl_Productos(auth);
                var resultado = ctrl_productos.Obtener(loadOptions, todos);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de productos con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false, bool todos = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Productos ctrl_productos = new Ctrl_Productos(auth);
                var resultado = ctrl_productos.Obtener(loadOptions, todos);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/ObtenerPermisos")]
        public HttpResponseMessage ObtenerPermisos()
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Permisos ctrl = new Ctrl_Permisos(auth);

                var resultado = ctrl.ConsultarPorUsuario(auth.App_Usuario, CodigoOpcion, auth.Periodo_de_gracia);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/ConsultarProductoKardex")]
        public HttpResponseMessage ConsultarProductoKardex(string bodega, int cantidad)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlAdministrativo.Productos.Ctrl_Productos _producto = new HGICtrlAdministrativo.Productos.Ctrl_Productos(auth);

                //Consultamos los productos con Kardex
                List<TblProductos> productos = _producto.ConsultarKardex();

                Ctrl_TomaFisica _toma = new Ctrl_TomaFisica(auth);

                //Esa lista de productos con Kardex se insertan uno a uno en toma fisica
                //en el periodo del usuario, año y bodega con la cantidad que el usuario
                // desea cargar la tabla
                foreach (var item in productos)
                {
                    try
                    {
                        TblFisico fisico = new TblFisico();

                        fisico.IntBodega = bodega;
                        fisico.StrProducto = item.StrIdProducto;
                        fisico.IntCantidad = cantidad;
                        fisico.IntFisico = cantidad;
                        fisico.IntPeriodo = auth.App_Parametros.UsuarioPeriodo;
                        fisico.IntAno = auth.App_Parametros.UsuarioAnyo;
                        fisico.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;

                        _toma.Insertar(fisico);
                    }
                    catch (Exception e)
                    {
                        //Aqui debemos colocar el objeto con el que se va a responder
                        ////return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
                    }
                }

                //Luego consultamos la tabla de toma fisica con los datos insertados, 
                //para ese periodo, año y bodega en la que esta el usuario
                List<TblFisico> tabla_fisico = _toma.ConsultarBodega(bodega, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Edicion = auth.App_Edicion_Codigo,
                    //Datos = ConvertirTomaFisico(fisico)

                    Datos = tabla_fisico.Select(fisico => new
                    {
                        StrProducto = fisico.StrProducto,
                        IntFisico = fisico.IntCantidad,
                        IntImprimir = false,
                        IdSeguridad = fisico.IdSeguridad,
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

            //select datos).OrderByDescending(x => x.DatFechaDocumento).Skip(Desde).Take(Hasta).ToList();			
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/ConsultarCosto")]
        public HttpResponseMessage ConsultarCosto(string producto, string bodega, string lote = "0")
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_ProcesosAdmin _controlador = new HGICtrlAdministrativo.Movimientos.Ctrl_ProcesosAdmin(auth);

                var resultado = _controlador.ObtenerCostoProducto(producto, lote, bodega);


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
        [Route("api/Productos/ConsultarPorListaP")]
        public HttpResponseMessage ConsultarPorListaP(string identificacion_tercero, string bodega, string transaccion, string codigo_producto, string vinculado)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                HGICtrlAdministrativo.Productos.Ctrl_Productos _producto = new HGICtrlAdministrativo.Productos.Ctrl_Productos(auth);

                if (string.IsNullOrWhiteSpace(identificacion_tercero))
                    identificacion_tercero = "*";

                if (string.IsNullOrWhiteSpace(bodega))
                    bodega = "*";

                if (string.IsNullOrWhiteSpace(codigo_producto))
                    codigo_producto = "*";

                if (string.IsNullOrWhiteSpace(vinculado))
                    vinculado = "0";

                if (string.IsNullOrWhiteSpace(transaccion))
                    transaccion = "0";

                object productos_genericos = _producto.ConsultarControlGenerico(identificacion_tercero, bodega, codigo_producto, vinculado, transaccion);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, productos_genericos);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/ConsultarProductoItem")]
        public HttpResponseMessage ConsultarProductoItem(string item, string tercero = "")
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                HGICtrlAdministrativo.Productos.Ctrl_Productos _producto = new HGICtrlAdministrativo.Productos.Ctrl_Productos(auth);

                List<TblProductos> productos = new List<TblProductos>();

                //HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
                //ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                //obj_variables_globales = proceso_admin.EstablecerConexion(auth.App_Codigo, auth.Empresa_Identificacion, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Usuario, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, "1");

                //string codigo_producto = FworkHgi.Cl_FuncionesBD.GetProductoItem(item,ref obj_variables_globales);
                string codigo_producto = _producto.GetProductoItem(item, tercero);

                ObjLoteProducto Respuesta = new ObjLoteProducto();

                if (!string.IsNullOrEmpty(codigo_producto))
                {
                    //Si el producto existe, entonces validamos que este vigente
                    TblProductos tabla_producto = _producto.ConsultarProductoVigente(codigo_producto);
                    if (tabla_producto == null)
                    {
                        return Request.CreateResponse(HttpStatusCode.OK, Respuesta);
                    }
                    else
                    {
                        TblLotes Lotes = new TblLotes();

                        if (codigo_producto != tabla_producto.StrIdProducto && codigo_producto != tabla_producto.Strauxiliar)
                        {
                            Ctrl_ProductosLote _productos_lote = new Ctrl_ProductosLote(auth);

                            Lotes = _productos_lote.Consultar(codigo_producto, item, item);

                            Respuesta = new ObjLoteProducto
                            {
                                codigo_producto = Lotes.StrProducto,
                                Lote = Lotes.StrLote,
                                Talla = Lotes.StrTalla,
                                Color = Lotes.StrColor,
                                Factor = Lotes.IntFactor,
                                Precio = Lotes.IntPrecio,
                                IdSeguridad = Lotes.IdSeguridad
                            };

                            return Request.CreateResponse(HttpStatusCode.OK, Respuesta);

                        }
                        else
                        {
                            Respuesta.codigo_producto = tabla_producto.StrIdProducto;
                            return Request.CreateResponse(HttpStatusCode.OK, Respuesta);
                        }
                    }
                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.OK, Respuesta);
                }

                //Respuesta exitosa
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }

        public class ObjLoteProducto
        {
            public string codigo_producto { get; set; }
            public string Lote { get; set; }
            public string Talla { get; set; }
            public string Color { get; set; }
            public decimal Factor { get; set; }
            public decimal Precio { get; set; }
            public Guid IdSeguridad { get; set; }

        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/ConsultarPrecioLista")]
        public HttpResponseMessage ConsultarPrecioLista(string item, int lista)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                HGICtrlAdministrativo.Productos.Ctrl_Productos _producto = new HGICtrlAdministrativo.Productos.Ctrl_Productos(auth);

                TblProductos producto = new TblProductos();

                producto = _producto.Consultar(item);

                decimal precio = 0;

                switch (lista)
                {
                    case 1:
                        precio = producto.IntPrecio1;
                        break;
                    case 2:
                        precio = producto.IntPrecio2;
                        break;
                    case 3:
                        precio = producto.IntPrecio3;
                        break;
                    case 4:
                        precio = producto.IntPrecio4;
                        break;
                    case 5:
                        precio = producto.IntPrecio5;
                        break;
                    case 6:
                        precio = producto.IntPrecio6;
                        break;
                    case 7:
                        precio = producto.IntPrecio7;
                        break;
                    case 8:
                        precio = producto.IntPrecio8;
                        break;
                    default:
                        break;
                }


                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, precio);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/ConsultarValorUnitario")]
        public HttpResponseMessage ConsultarValorUnitario(string bodega, string tercero, string vinculado, string producto, string lote, string talla, string color, decimal cantidad, DateTime fecha, string transaccion)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Cl_FuncionesDocErp _ctrl = new Cl_FuncionesDocErp(auth);

                decimal precio = _ctrl.ProductoVrUnitario(bodega, tercero, vinculado, producto, lote, talla, color, cantidad, fecha, transaccion);
                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, precio);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/ConsultarPorcentajeDescuento")]
        public HttpResponseMessage ConsultarPorcentajeDescuento(string tercero, string vinculado, string producto, string transaccion, decimal descuento_doc, decimal descuento_detalle, string bodega = "")
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Cl_FuncionesBDErp _ctrl = new Cl_FuncionesBDErp(auth);

                decimal porcentaje_descuento = _ctrl.GetPorcentajeDescuentoAplicar(tercero, vinculado, producto, transaccion, descuento_doc, descuento_detalle, bodega);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, porcentaje_descuento);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/ConsultarValidaDescuentoMaximo")]
        public HttpResponseMessage ConsultarValidaDescuentoMaximo(short valida_descuento, decimal porcentaje, string tercero, string producto, string lote, string transaccion)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Cl_FuncionesDocErp _ctrl = new Cl_FuncionesDocErp(auth);

                decimal descuento_max = 0;
                bool valida_descuento_max = _ctrl.ValidaDescuentoMaximo(valida_descuento, porcentaje, tercero, producto, lote, transaccion, ref descuento_max);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, new
                {
                    es_valido = valida_descuento_max,
                    descuento_maximo = descuento_max
                });
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/ConsultarImagenPresentacion")]
        public HttpResponseMessage ConsultarImagenPresentacion(string producto)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Ctrl_Imagenes _ctrl = new Ctrl_Imagenes(auth);

                TblImagenes imagen = _ctrl.ConsultarPorTablaCodigoOrden("TblProductos", producto, 0);

                string imagen_prod = "";

                if (imagen != null)
                {
                    imagen_prod = (imagen.Imagen != null) ? Convert.ToBase64String(imagen.Imagen) : "";
                }

                return Request.CreateResponse(HttpStatusCode.OK, imagen_prod);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        #endregion

        #region Ecommerce

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/ConsultarEcommerce")]
        public HttpResponseMessage ConsultarEcommerce(Guid id_comprador, string codigo_producto, string codigo_categoria, string codigo_parametro1, string ip_imagenes, int cantidad_registros, int cantidad_omision, bool filtra_precios = false, decimal menor_precio = 0, decimal mayor_precio = 0, int tipo_filtro = 0, string texto_filtro = "", int orden_datos = 0, bool precio_tercero = false, string descripcion_url_ecomerce = "*")
        {
            try
            {

                Utilitario.Almacenar("api/Productos/ConsultarEcommerce", "8888");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

                HGICtrlAdministrativo.Productos.Ctrl_Productos _producto = new HGICtrlAdministrativo.Productos.Ctrl_Productos(auth);

                var resultado = _producto.ConsultarEcommerce(id_comprador, codigo_producto, codigo_categoria, codigo_parametro1, ip_imagenes, cantidad_registros, cantidad_omision, filtra_precios, menor_precio, mayor_precio, tipo_filtro, texto_filtro, orden_datos, precio_tercero, 0, descripcion_url_ecomerce);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                Utilitario.Almacenar("Error: api/Productos/ConsultarEcommerce" + e.Message, "8888");
                Utilitario.Almacenar("Error: api/Productos/ConsultarEcommerce" + e.StackTrace, "8888");
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Productos/ConsultarEcommerceURL")]
        public HttpResponseMessage ConsultarEcommerceURL(Guid id_comprador, string codigo_producto, string codigo_categoria, string codigo_parametro1, string ip_imagenes, int cantidad_registros, int cantidad_omision, bool filtra_precios = false, decimal menor_precio = 0, decimal mayor_precio = 0, int tipo_filtro = 0, string texto_filtro = "", int orden_datos = 0, bool precio_tercero = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

                HGICtrlAdministrativo.Productos.Ctrl_Productos _producto = new HGICtrlAdministrativo.Productos.Ctrl_Productos(auth);

                var resultado = _producto.ConsultarEcommerce(id_comprador, codigo_producto, codigo_categoria, codigo_parametro1, ip_imagenes, cantidad_registros, cantidad_omision, filtra_precios, menor_precio, mayor_precio, tipo_filtro, texto_filtro, orden_datos, precio_tercero);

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
        [Route("api/Productos/ConsultarEcommercePlugin")]
        public HttpResponseMessage ConsultarEcommercePlugin(Guid id_comprador, string codigo_producto, string codigo_categoria, string codigo_parametro1, string ip_imagenes, int cantidad_registros, int cantidad_omision, string bodegas = "", bool filtra_precios = false, decimal menor_precio = 0, decimal mayor_precio = 0, int tipo_filtro = 0, string texto_filtro = "", int orden_datos = 0, bool precio_tercero = false, string descripcion_url_ecomerce = "*")
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

                HGICtrlAdministrativo.Productos.Ctrl_Productos _producto = new HGICtrlAdministrativo.Productos.Ctrl_Productos(auth);

                var resultado = _producto.ConsultarEcommercePlugin(id_comprador, codigo_producto, codigo_categoria, codigo_parametro1, ip_imagenes, cantidad_registros, cantidad_omision, bodegas, filtra_precios, menor_precio, mayor_precio, tipo_filtro, texto_filtro, orden_datos, precio_tercero, 0, descripcion_url_ecomerce);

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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        [JwtAuthentication]
        [HttpPost]
        [Route("api/Productos/InsertarDesdeEcommerce")]
        public HttpResponseMessage InsertarDesdeEcommerce(List<ProductoEcommerce> lista_ecommerce)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Insertar, User);

                Ctrl_Productos _producto = new Ctrl_Productos(auth);

                var resultado = _producto.InsertarDesdeEcommerce(lista_ecommerce);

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
                producto.IntImpuesto2,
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
                producto.IntPorDesc1,
                producto.IntPorDesc2,
                producto.IntPorDesc3,
                producto.IntPorDesc4,
                producto.IntPorDesc5,
                producto.IntPorDesc6,
                producto.IntPorDesc7,
                producto.IntPorDesc8,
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
                producto.IntDescuentoMax,
                producto.IntImpPlastico,
                producto.IntProductoExcluido,
                producto.IntPeso,
                producto.IdSeguridad,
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
                producto.IntImpuesto2,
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
                producto.IntPorDesc1,
                producto.IntPorDesc2,
                producto.IntPorDesc3,
                producto.IntPorDesc4,
                producto.IntPorDesc5,
                producto.IntPorDesc6,
                producto.IntPorDesc7,
                producto.IntPorDesc8,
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
                producto.IntDescuentoMax,
                producto.StrParam1,
                producto.StrParam2,
                producto.StrParam3,
                producto.StrParam4,
                producto.StrParam5,
                producto.StrParam6,
                producto.StrParam7,
                producto.StrParam8,
                producto.StrParam9,
                producto.StrPParametro1,
                producto.StrPParametro2,
                producto.StrPParametro3,
                producto.StrPParametro4,
                producto.StrPParametro5,
                producto.StrPParametro6,
                producto.StrConceptoPago,
                producto.IntImpPlastico,
                producto.IntProductoExcluido,
                producto.IntPeso,

            };

            return resultado;
        }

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
        #endregion

        #region Servicios Web
        [JwtAuthentication]
        [HttpPost]
        [Route("Api/Productos/Crear")]
        public HttpResponseMessage Crear(List<HGIData.HGIServiciosWeb.Producto> lista_datos)
        {
            try
            {
                if (lista_datos == null)
                    throw new ArgumentException("La Petición se encuentra vacía.");

                if (!lista_datos.Any())
                    throw new ArgumentException("La Petición se encuentra vacía.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_Productos ctrl_Productos = new Ctrl_Productos(auth);
                List<HGIData.HGIServiciosWeb.Producto> lista_registros = ctrl_Productos.Agregar(lista_datos);

                return Request.CreateResponse(HttpStatusCode.OK, lista_registros);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.creacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        //[JwtAuthentication]
        //[HttpPut]
        //[Route("Api/Productos/Actualizar")]
        //public HttpResponseMessage Actualizar(List<HGIData.HGIServiciosWeb.Producto> lista_datos)
        //{
        //    try
        //    {
        //        if (lista_datos == null)
        //            throw new ArgumentException("La petición se encuentra vacía.");
        //        if (lista_datos.Count() == 0)
        //            throw new ArgumentException(string.Format("La petición se encuentra vacía."));

        //        ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Actualizar, User);

        //        Ctrl_Productos ctrl_Productos = new Ctrl_Productos(auth);
        //        List<HGIData.HGIServiciosWeb.Producto> lista_registros = ctrl_Productos.ActualizarWs(lista_datos);

        //        return Request.CreateResponse(HttpStatusCode.OK, lista_registros);

        //    }
        //    catch (Exception excepcion)
        //    {
        //        Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.actualizacion);
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
        //    }
        //}

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Productos/Obtener")]
        public HttpResponseMessage Obtener(string codigo_producto, bool incluir_foto, string ruta_ws = "")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new Exception("El código del Producto es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Productos ctrl_Productos = new Ctrl_Productos(auth);
                List<HGIData.HGIServiciosWeb.Producto> resultado = ctrl_Productos.ConsultarLista(codigo_producto, incluir_foto, ruta_ws, auth.Empresa_Identificacion);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Productos/ObtenerEcommerce")]
        public HttpResponseMessage ObtenerEcommerce(string codigo_producto, string ruta_WS, string nit)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new Exception("El código del Producto es obligatorio.");
                if (string.IsNullOrWhiteSpace(nit))
                    throw new Exception("El Nit es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Productos ctrl_Productos = new Ctrl_Productos(auth);
                List<HGIData.HGIServiciosWeb.Producto> productos = ctrl_Productos.ConsultarProductoEcommerce(codigo_producto, ruta_WS, nit);

                return Request.CreateResponse(HttpStatusCode.OK, productos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Productos/ObtenerEcommerce")]
        public HttpResponseMessage ObtenerEcommerce(string codigo_producto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new Exception("El código del Producto es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Productos ctrl_Productos = new Ctrl_Productos(auth);
                List<HGIData.HGIServiciosWeb.Producto> productos = ctrl_Productos.ConsultarProductoEcommerce(codigo_producto);

                return Request.CreateResponse(HttpStatusCode.OK, productos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Productos/ObtenerProductos")]
        public HttpResponseMessage ObtenerProductos(string codigo_producto, string movil, string ecommerce, string estado, string kardex, bool incluir_foto, string ruta_ws = "")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new Exception("El código del Producto es obligatorio.");
                if (string.IsNullOrWhiteSpace(movil))
                    throw new Exception("El filtro Móvil es obligatorio.");
                if (string.IsNullOrWhiteSpace(ecommerce))
                    throw new Exception("El filtro Ecommerce es obligatorio.");
                if (string.IsNullOrWhiteSpace(estado))
                    throw new Exception("El filtro Estado es obligatorio.");
                if (string.IsNullOrWhiteSpace(kardex))
                    throw new Exception("El filtro Kardex es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Productos ctrl_Productos = new Ctrl_Productos(auth);
                List<HGIData.HGIServiciosWeb.Producto> datos = ctrl_Productos.ConsultarListaProductos(codigo_producto, ecommerce, estado, kardex, movil, incluir_foto, ruta_ws, auth.Empresa_Identificacion);

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Productos/ObtenerPorCategoria")]
        public HttpResponseMessage ObtenerPorCategoria(string codigo_categoria, bool incluir_foto, string ruta_ws = "")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_categoria))
                    throw new Exception("El código de la Categoría es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Productos ctrl_Productos = new Ctrl_Productos(auth);
                List<HGIData.HGIServiciosWeb.Producto> productos = ctrl_Productos.ConsultarListaPorCategoria(codigo_categoria, incluir_foto, ruta_ws, auth.Empresa_Identificacion);

                return Request.CreateResponse(HttpStatusCode.OK, productos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Productos/ObtenerPorCategorias")]
        public HttpResponseMessage ObtenerPorCategorias(string codigo_categoria, bool incluir_foto, string ruta_WS, string nit)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_categoria))
                    throw new Exception("El código de la Categoría es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Productos ctrl_Productos = new Ctrl_Productos(auth);
                List<HGIData.HGIServiciosWeb.Producto> productos = ctrl_Productos.ConsultarListaPorCategoria(codigo_categoria, incluir_foto, ruta_WS, nit);


                return Request.CreateResponse(HttpStatusCode.OK, productos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Productos/ObtenerPorTercero")]
        public HttpResponseMessage ObtenerPorTercero(string numero_identificacion)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(numero_identificacion))
                    throw new Exception("El Número de Identificación es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Productos ctrl_Productos = new Ctrl_Productos(auth);
                List<TblProductos> productos = ctrl_Productos.ConsultarListaPorTercero(numero_identificacion);

                List<HGIData.HGIServiciosWeb.Producto> datos = (from producto in productos select ctrl_Productos.Convertir(producto)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Productos/ObtenerPorParametro1")]
        public HttpResponseMessage ObtenerPorParametro1(string codigo_parametro, bool incluir_foto, string ruta_ws = "")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_parametro))
                    throw new Exception("El Código del Parametro es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Productos ctrl_Productos = new Ctrl_Productos(auth);
                List<HGIData.HGIServiciosWeb.Producto> datos = ctrl_Productos.ConsultarListaPorParametro1(codigo_parametro, incluir_foto, ruta_ws, auth.Empresa_Identificacion);

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Productos/ObtenerPorParametros1")]
        public HttpResponseMessage ObtenerPorParametros1(string codigo_parametro, bool incluir_foto, string ruta_WS, string nit)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_parametro))
                    throw new Exception("El Código del Parametro es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Productos ctrl_Productos = new Ctrl_Productos(auth);
                List<HGIData.HGIServiciosWeb.Producto> productos = ctrl_Productos.ConsultarListaPorParametro1(codigo_parametro, incluir_foto, ruta_WS, nit);

                return Request.CreateResponse(HttpStatusCode.OK, productos);

            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Productos/ObtenerPorPrecio")]
        public HttpResponseMessage ObtenerPorPrecio(decimal precio_minimo, decimal precio_maximo, int lista_precio, bool incluir_foto, string ruta_ws = "")
        {
            try
            {
                if (lista_precio <= 0 || lista_precio > 8)
                    throw new Exception("El Código de la Lista es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Productos ctrl_Productos = new Ctrl_Productos(auth);
                List<HGIData.HGIServiciosWeb.Producto> productos = ctrl_Productos.ConsultarListaPorPrecio(precio_minimo, precio_maximo, lista_precio, incluir_foto, ruta_ws, auth.Empresa_Identificacion);

                return Request.CreateResponse(HttpStatusCode.OK, productos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Productos/ObtenerPorPrecios")]
        public HttpResponseMessage ObtenerPorPrecios(decimal precio_minimo, decimal precio_maximo, int lista_precio, bool incluir_foto, string ruta_WS, string nit)
        {
            try
            {
                if (lista_precio <= 0 || lista_precio > 8)
                    throw new Exception("El Código de la Lista es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Productos ctrl_Productos = new Ctrl_Productos(auth);
                List<HGIData.HGIServiciosWeb.Producto> productos = ctrl_Productos.ConsultarListaPorPrecio(precio_minimo, precio_maximo, lista_precio, incluir_foto, ruta_WS, nit);

                return Request.CreateResponse(HttpStatusCode.OK, productos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Productos/ObtenerPorLote")]
        public HttpResponseMessage ObtenerProductosLote(string codigo_producto, string lote, string codigo_color, string codigo_talla, string ean, string sku)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new Exception("El código del Producto es obligatorio.");
                if (string.IsNullOrWhiteSpace(lote))
                    throw new Exception("El filtro Lote es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_color))
                    throw new Exception("El filtro Color es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_talla))
                    throw new Exception("El filtro Talla es obligatorio.");
                if (string.IsNullOrWhiteSpace(ean))
                    throw new Exception("El filtro EAN es obligatorio.");
                if (string.IsNullOrWhiteSpace(sku))
                    throw new Exception("El filtro SKU es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Productos ctrl_Productos = new Ctrl_Productos(auth);
                List<HGIData.HGIServiciosWeb.Producto> productos = ctrl_Productos.ConsultarListaProductosLote(codigo_producto, lote, codigo_color, codigo_talla, ean, sku);

                return Request.CreateResponse(HttpStatusCode.OK, productos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Productos/ObtenerPorFecha")]
        public HttpResponseMessage ObtenerProductoPorFecha(string codigo_producto, string movil, string ecommerce, string estado, string kardex, bool incluir_foto, DateTime fecha_inicial, DateTime fecha_final, string ruta_WS)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new Exception("El código del Producto es obligatorio.");
                if (string.IsNullOrWhiteSpace(movil))
                    throw new Exception("El filtro Móvil es obligatorio.");
                if (string.IsNullOrWhiteSpace(ecommerce))
                    throw new Exception("El filtro Ecommerce es obligatorio.");
                if (string.IsNullOrWhiteSpace(estado))
                    throw new Exception("El filtro Estado es obligatorio.");
                if (string.IsNullOrWhiteSpace(kardex))
                    throw new Exception("El filtro Kardex es obligatorio.");
                if (fecha_inicial == null)
                    throw new Exception("La Fecha Inicial es obligatoria.");
                if (fecha_final == null)
                    throw new Exception("La Fecha Final es obligatoria.");
                if (fecha_inicial > fecha_final)
                    throw new ApplicationException("La Fecha Inicial debe ser menor o igual a la Fecha Final.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Productos ctrl_Productos = new Ctrl_Productos(auth);
                List<HGIData.HGIServiciosWeb.Producto> productos = ctrl_Productos.ConsultarListaProductoPorFecha(codigo_producto, movil, ecommerce, estado, kardex, incluir_foto, fecha_inicial, fecha_final, ruta_WS, auth.Empresa_Identificacion);

                return Request.CreateResponse(HttpStatusCode.OK, productos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Productos/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(string codigo_producto, string movil, string ecommerce, string estado, string kardex)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new Exception("El código del Producto es obligatorio.");
                if (string.IsNullOrWhiteSpace(movil))
                    throw new Exception("El filtro Móvil es obligatorio.");
                if (string.IsNullOrWhiteSpace(ecommerce))
                    throw new Exception("El filtro Ecommerce es obligatorio.");
                if (string.IsNullOrWhiteSpace(estado))
                    throw new Exception("El filtro Estado es obligatorio.");
                if (string.IsNullOrWhiteSpace(kardex))
                    throw new Exception("El filtro Kardex es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Productos ctrl_Productos = new Ctrl_Productos(auth);
                List<HGIData.HGIServiciosWeb.ProductoLista> datos = ctrl_Productos.ObtenerLista(codigo_producto, movil, ecommerce, estado, kardex);

                return Request.CreateResponse(HttpStatusCode.OK, datos);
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
