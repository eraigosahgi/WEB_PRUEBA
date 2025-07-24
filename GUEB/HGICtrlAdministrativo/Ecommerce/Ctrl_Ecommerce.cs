using HGICtrlAdministrativo.Productos;
using HGICtrlGeneral;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.HGIErp_Funciones;
using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.HGIServiciosWeb.Objetos.Productos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlGeneral.Usuarios;
using System.IO;
using HGICtrlGeneral.Correos;
using HGICtrlUtilidades.Enumerables.Ecommerce;
using HGICtrlUtilidades.Recursos;
using HGInetControladores;

namespace HGICtrlAdministrativo.Ecommerce
{
    public class Ctrl_Ecommerce : BaseObject<TblProductos>
    {
        #region Constructores 

        public Ctrl_Ecommerce(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Servicios web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los productos habilitados para E-commerce
        /// </summary>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="codigo_categoria">codigo_categoria</param>
        /// <param name="ruta_ws">"ruta_ws</param>
        /// <param name="fecha_inicio">fecha_inicio</param>
        /// <param name="fecha_fin">fecha_fin</param>
        /// <returns>productos habilitados para E-commerce</returns>
        public List<ProductoEcommerce> ConsultarFiltro(string codigo_producto, string codigo_categoria, string ruta_ws, DateTime fecha_inicio, DateTime fecha_fin)
        {
            try
            {
                if (fecha_inicio == null)
                    fecha_inicio = new DateTime(2000, 01, 01);

                if (fecha_fin == null)
                    fecha_fin = Cl_Fecha.GetFecha();

                char separador = ',';

                List<string> codigos_categorias = Cl_Coleccion.ConvertirLista(codigo_categoria, separador);
                List<string> codigos_productos = Cl_Coleccion.ConvertirLista(codigo_producto, separador);

                List<ProductoEcommerce> productosEcommerce = new List<ProductoEcommerce>();

                List<TblProductos> _productos = (from producto in context.TblProductos
                                                 join categoria in context.TblProductosXCategoria on producto.StrIdProducto equals categoria.StrProducto
                                                 where producto.IntHabilitarProd == 1 && producto.IntVigente == 1 && categoria.IntValor.Value == true
                                                 && (codigos_productos.Contains(producto.StrIdProducto) || codigo_producto.Equals("*"))
                                                 && (codigos_categorias.Contains(categoria.StrCategoria) || codigo_categoria.Equals("*"))
                                                 select producto).ToList().Where(producto => producto.DatFechaAct.HasValue &&
                                                    producto.DatFechaAct.Value.Date >= fecha_inicio.Date &&
                                                    producto.DatFechaAct.Value.Date <= fecha_fin.Date).GroupBy(p => p.StrIdProducto)
                                                 .Select(g => g.First()).ToList();

                List<TblProductos> productos_filtro = new List<TblProductos>();

                // validación para filtros del tipo  (1020&1021&999 donde el producto esté en todas las categorías indicadas
                if (codigo_categoria.Contains("&") && codigo_categoria.Contains("("))
                {
                    codigo_categoria = "(" + String.Join("&", codigos_categorias.OrderBy(x => x).Select(x => x));

                    foreach (TblProductos item in _productos)
                    {
                        string categorias = "(" + String.Join("&", item.TblProductosXCategoria.Where(x => x.IntValor == true).OrderBy(x => x.StrCategoria).Select(x => x.StrCategoria));

                        if (codigo_categoria.Equals(categorias))
                            productos_filtro.Add(item);
                    }
                    //añade los productos filtrados por las categorías a la lista de productos principal.
                    _productos = productos_filtro;
                }

                // obtener las imágenes de los productos por código
                Ctrl_ProductoImagen _imagen = new Ctrl_ProductoImagen(autenticacion);
                ProductoEcommerce prod_ecommerce = new ProductoEcommerce();

                foreach (TblProductos item in _productos)
                {
                    //Obtiene las imagenes del producto.
                    List<TblImagenes> imagenes = _imagen.ObtenerProductoImagen(item.StrIdProducto).ToList();
                    //Convierte el item y lo añade a la lista de retorno.
                    productosEcommerce.Add(Convertir(item, imagenes, autenticacion.Empresa_Identificacion, ruta_ws));
                }

                return productosEcommerce;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Realiza el envío del mail del documento
        /// </summary>
        /// <param name="informacion_envio"></param>
        /// <returns></returns>
        public bool EnviarNotificacion(NotificacionEcommerce informacion_envio)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(informacion_envio.CodigoTransaccion))
                    throw new ApplicationException("La transacción de la petición es inválida.");

                if (string.IsNullOrWhiteSpace(informacion_envio.NumeroDocumento))
                    throw new ApplicationException("El número de documento de la petición es inválida.");

                if (informacion_envio.CorreosDestino == null)
                    throw new ApplicationException("La lista de correos de destino de la petición es inválida.");


                string codigo_campania = string.Empty;
                string asunto = string.Empty;
                string contenido_html = string.Empty;
                List<string> rutas_adjuntos = new List<string>();

                Ctrl_Transacciones clase_transaccion = new Ctrl_Transacciones(autenticacion);
                Ctrl_Documentos clase_documento = new Ctrl_Documentos(autenticacion);


                TblDocumentos datos_documento = clase_documento.ObtenerDocumento(Convert.ToInt16(autenticacion.App_Parametros.UsuarioCodigoEmpresa), informacion_envio.CodigoTransaccion, Convert.ToInt32(informacion_envio.NumeroDocumento));

                if (datos_documento == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el documento", string.Format("{0}-{1}", informacion_envio.CodigoTransaccion, informacion_envio.NumeroDocumento)));

                //Obtiene los datos de la transacción.
                TblTransacciones datos_transaccion = clase_transaccion.ConsultarTransaccion(autenticacion.App_Parametros.UsuarioCodigoEmpresa, informacion_envio.CodigoTransaccion);

                if (datos_transaccion == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "la Transacción", informacion_envio.CodigoTransaccion));

                if (string.IsNullOrWhiteSpace(datos_transaccion.StrCampania))
                    throw new ApplicationException("La transacción no tiene una campaña configurada para el envío del email.");

                //Obtiene los datos de la campaña.
                Campanias datos_campania = ObtenerCampania(datos_transaccion.StrCampania).FirstOrDefault();

                if (datos_transaccion == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "la Campaña", datos_transaccion.StrCampania));

                if (string.IsNullOrWhiteSpace(datos_campania.Asunto))
                    throw new ApplicationException("La campaña no tiene un asunto configurado.");

                asunto = datos_campania.Asunto;

                if (string.IsNullOrWhiteSpace(datos_campania.Detalle))
                    throw new ApplicationException("La campaña no tiene un contenido configurado.");

                if (!datos_campania.Detalle.Contains("{ContenidoDetallesDocumento}"))
                    throw new ApplicationException("El contenido de la campaña debe contener la etiqueta {ContenidoDetallesDocumento}.");

                contenido_html = datos_campania.Detalle;

                List<TblDetalleDocumentos> detalles_documento = datos_documento.TblDetalleDocumentos.ToList();

                if (detalles_documento == null || detalles_documento.Count() == 0)
                {
                    Ctrl_DocumentosDetalle clase_detalle_doc = new Ctrl_DocumentosDetalle(autenticacion);
                  
                    detalles_documento = clase_detalle_doc.ObtenerDetallesDocumento(Convert.ToInt16(autenticacion.App_Parametros.UsuarioCodigoEmpresa), informacion_envio.CodigoTransaccion, Convert.ToInt32(informacion_envio.NumeroDocumento));

                    if (detalles_documento == null || detalles_documento.Count() == 0)
                        throw new ApplicationException(string.Format("No se encontraron detalles para el documento #{0}-{1}", informacion_envio.CodigoTransaccion, informacion_envio.NumeroDocumento));
                }

                string contenido_html_detalle = string.Empty;
                string detalles_html = string.Empty;

                Ctrl_ProductoImagen _imagen = new Ctrl_ProductoImagen(autenticacion);

                string ruta_plantilla_html = string.Format("{0}{1}", Cl_Directorio.ObtenerDirectorioRaiz(), "AppEmails\\plantilla_detalle_mail_ecommerce.html");

                if (!string.IsNullOrWhiteSpace(ruta_plantilla_html))
                {
                    FileInfo file = new FileInfo(ruta_plantilla_html);

                    contenido_html_detalle = file.OpenText().ReadToEnd();
                }

                foreach (TblDetalleDocumentos item in detalles_documento)
                {
                    string ImagenPrincipalUrl = string.Empty;

                    //Obtiene las imagenes del producto.
                    List<TblImagenes> imagenes = _imagen.ObtenerProductoImagen(item.StrProducto).ToList();

                    if (imagenes.Count() > 0)
                    {
                        Ctrl_ProductoImagen clase_imagenes = new Ctrl_ProductoImagen(autenticacion);

                        List<ProductoImagenUrl> imagenes_procesadas = new List<ProductoImagenUrl>();
                        imagenes_procesadas = clase_imagenes.GestionImagenes(imagenes, item.StrProducto, informacion_envio.RutaWS, autenticacion.Empresa_Identificacion);

                        if (imagenes_procesadas.Count() > 0)
                            ImagenPrincipalUrl = imagenes_procesadas.FirstOrDefault().Url;
                    }

                    string item_detalle = "<tr><td width=\"50\">";

                    if (!string.IsNullOrWhiteSpace(ImagenPrincipalUrl))
                        item_detalle = item_detalle + "<img data-imagetype=\"External\" src=\"" + ImagenPrincipalUrl + "\" height =\"80px\" width=\"80%\" alt=\"\" style=\"display: block; height: auto; max-height: 70px; margin-left: auto; margin-right: auto; max-width: 100\">";

                    item_detalle = item_detalle + "</td>";
                    item_detalle = item_detalle + "<td width=\"10px\"></td><td>";
                    item_detalle = item_detalle + "<p style=\"color: #303336; line-height: 1; letter-spacing: -0.5; font-size: 14px; text-decoration: none\">" + item.TblProductos.StrDescripcion + "</p>";
                    item_detalle = item_detalle + "<p style=\"color: #6b6f72; line-height: 1; letter-spacing: -0.5; font-size: 14px\">" + item.IntCantidad.ToString("#####") + " " + item.StrUnidad + "</p></td>";
                    item_detalle = item_detalle + "<td style=\"text-align: right;\">";

                    //decimal total_item = item.IntValorTotal + item.IntValorIva - item.IntValorDescuento;

                    item_detalle = item_detalle + "<p style=\"color: #303336; line-height: 1; letter-spacing: -0.5; font-size: 14px\">" + string.Format("$ {0:###,##0.}", item.IntValorTotal) + "</p>";
                    item_detalle = item_detalle + "<p style=\"color: #9fa2a2; line-height: 1; letter-spacing: -0.5; font-size: 14px\">" + string.Format("$ {0:###,##0.}", item.IntValorUnitario) + " c/u</p></td>";
                    item_detalle = item_detalle + "</tr>";

                    detalles_html = detalles_html + item_detalle;
                }

                contenido_html_detalle = contenido_html_detalle.Replace("{DetallesDocumento}", detalles_html);
                contenido_html_detalle = contenido_html_detalle.Replace("{SubtotalDocumento}", string.Format("$ {0:###,##0.##}", datos_documento.IntSubtotal));
                contenido_html_detalle = contenido_html_detalle.Replace("{IvaDocumento}", string.Format("$ {0:###,##0.##}", datos_documento.IntIva));
                contenido_html_detalle = contenido_html_detalle.Replace("{DescuentoDocumento}", string.Format("$ {0:###,##0.##}", datos_documento.IntDDescuento));
                contenido_html_detalle = contenido_html_detalle.Replace("{TotalDocumento}", string.Format("$ {0:###,##0.##}", datos_documento.IntTotal));

                contenido_html = contenido_html.Replace("{ContenidoDetallesDocumento}", contenido_html_detalle);


                if (datos_transaccion.IntSmartPdfAdjunto == 1)
                {
                    string ruta_pdf = string.Empty;

                    try
                    {
                        Cl_VariablesGlobales.RutaDocumentos = string.Empty;
                        Cl_VariablesGlobales.MostrarBarraEstado = false;

                        Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(autenticacion);
                        var tbl_oldsw_doc = ctrl_Documentos.MapByReflection<TblDocumentos, ConexionDatosHGInet.TblDocumentos>(datos_documento);
                        var transaccion_conexion = ctrl_Documentos.MapByReflection<TblTransacciones, ConexionDatosHGInet.TblTransacciones>(datos_transaccion);

                        ruta_pdf = Cl_FuncionesGenerales.GeneraDocumentosPdf(tbl_oldsw_doc, transaccion_conexion);
                        rutas_adjuntos.Add(ruta_pdf);
                    }
                    catch (Exception)
                    {
                    }
                }             

                bool uno_a_uno = false;
                bool cont_html = true;

                List<HGIData.HGIServiciosWeb.DestinatarioEmail> origen = informacion_envio.CorreosDestino;

                List<HGICtrlUtilidades.DestinatarioEmail> destino = origen
                    .Select(d => new HGICtrlUtilidades.DestinatarioEmail
                    {
                        Nombre = d.Nombre,
                        Email = d.Email
                    }).ToList();

                List<HGIData.HGIServiciosWeb.DestinatarioEmail> origen_copia = informacion_envio.CorreosCopia;

                List<HGICtrlUtilidades.DestinatarioEmail> destino_copia = origen_copia
                    .Select(d => new HGICtrlUtilidades.DestinatarioEmail
                    {
                        Nombre = d.Nombre,
                        Email = d.Email
                    }).ToList();

                // envía el correo electrónico
                Ctrl_Mail _mail = new Ctrl_Mail(autenticacion);               
                _mail.EnviarEmails(uno_a_uno, contenido_html, asunto, cont_html, destino, destino_copia, null, "", "", rutas_adjuntos);

                return true;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de los datos de la campaña por código ó las obtiene todas, si el código es igual a asterisco (*).
        /// </summary>
        /// <param name="codigo_campania">codigo_campania</param>
        /// <returns>Lista campanias</returns>
        public List<Campanias> ObtenerCampania(string codigo_campania)
        {
            try
            {
                List<Campanias> lista_campanias = (from item in context.TblCorreosCampanias
                                                   where item.StrIdCampania.Equals(codigo_campania) || codigo_campania.Equals("*")
                                                   select new Campanias
                                                   {
                                                       IdCampania = item.StrIdCampania,
                                                       Asunto = item.StrAsunto,
                                                       Descripcion = item.StrDescripcion,
                                                       Detalle = item.StrDetalle,
                                                   }).ToList();

                return lista_campanias;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los saldos de inventario de los productos E-commerce con manejo de kardex
        /// </summary>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="codigo_bodega">codigo_bodega</param>
        /// <param name="codigo_lote">codigo_lote</param>
        /// <param name="codigo_talla">codigo_talla</param>
        /// <param name="codigo_color">codigo_color</param>
        /// <param name="codigo_sku">codigo_sku</param>
        /// <param name="codigo_ean">codigo_ean</param>
        /// <returns>Saldos de inventario de los productos E-commerce con kardex</returns>
        public List<Saldo> ConsultarSaldosEcommerce(string codigo_producto, string codigo_bodega, string codigo_lote, string codigo_talla, string codigo_color, string codigo_sku, string codigo_ean)
        {
            try
            {
                List<Saldo> saldos_producto = new List<Saldo>();

                int mes = Cl_Fecha.GetFecha().Month;
                int anyo = Cl_Fecha.GetFecha().Year;

                var saldos = (from saldo in context.Sp_Inventario(autenticacion.Codigo_Cia.ToString(), anyo, mes, codigo_producto, codigo_bodega, codigo_lote, codigo_talla, codigo_color, codigo_sku, codigo_ean)
                              join prod in context.TblProductos on saldo.StrIdProducto equals prod.StrIdProducto
                              where prod.IntHabilitarProd == 1
                              && prod.IntVigente == 1
                              && prod.IntKardex == 1
                              orderby saldo.IntBodega, saldo.StrLote
                              select saldo).ToList();

                if (saldos.Any())
                {
                    // obtener el maestro de colores
                    Ctrl_Colores _color = new Ctrl_Colores(autenticacion);
                    List<Color> colores = _color.ConsultarColor("*");

                    // obtener el maestro de tallas
                    Ctrl_Tallas _talla = new Ctrl_Tallas(autenticacion);
                    List<Talla> tallas = _talla.ConsultarTallas("*");

                    foreach (var item in saldos)
                    {
                        string talla_descripcion = string.Empty;
                        string color_descripcion = string.Empty;

                        try
                        {
                            talla_descripcion = tallas.Where(_t => _t.Codigo.Equals(item.StrTalla)).FirstOrDefault().Descripcion;
                            color_descripcion = colores.Where(_c => _c.Codigo.Equals(item.StrColor)).FirstOrDefault().Descripcion;
                        }
                        catch
                        {
                        }

                        saldos_producto.Add(new Saldo(
                            item.IntEmpresa.Value,
                            item.StrIdProducto,
                            item.IntBodega,
                            (!string.IsNullOrEmpty(item.StrLote)) ? (item.StrLote) : "0",
                            item.IntAno.Value,
                            item.IntPeriodo.Value,
                            (!string.IsNullOrEmpty(item.StrTalla)) ? (item.StrTalla) : "0",
                            (!string.IsNullOrEmpty(item.StrColor)) ? (item.StrColor) : "0",
                            (item.IntCantidadFinal.HasValue) ? item.IntCantidadFinal.Value : 0,
                            (item.IntValorFinal.HasValue) ? item.IntValorFinal.Value : 0,
                            (!string.IsNullOrEmpty(item.StrSKU)) ? (item.StrSKU) : "",
                            (!string.IsNullOrEmpty(item.StrEAN)) ? (item.StrEAN) : "",
                            talla_descripcion,
                            color_descripcion,
                            item.VencimientoLote.Value
                            ));
                    }
                }

                return saldos_producto;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las imagenes para los productos ecommerce.
        /// </summary>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="codigo_categoria">codigo_producto</param>
        /// <param name="ruta_ws">ruta_ws</param>
        /// <param name="fecha_inicio">ruta_ws</param>
        /// <param name="fecha_fin">fecha_fin</param>
        /// <returns>Imagenes para los productos Ecommerce</returns>
        public List<ProductoImagenUrl> ConsultarImagenesProducto(string codigo_producto, string codigo_categoria, string ruta_ws, DateTime fecha_inicio, DateTime fecha_fin)
        {
            try
            {
                if (fecha_inicio == null)
                    fecha_inicio = new DateTime(2000, 01, 01);

                if (fecha_fin == null)
                    fecha_fin = Cl_Fecha.GetFecha();

                char separador = ',';

                List<string> codigos_categorias = Cl_Coleccion.ConvertirLista(codigo_categoria, separador);
                List<string> codigos_productos = Cl_Coleccion.ConvertirLista(codigo_producto, separador);


                List<ProductoEcommerce> productosEcommerce = new List<ProductoEcommerce>();

                List<TblProductos> _productos = (from producto in context.TblProductos
                                                 join categoria in context.TblProductosXCategoria on producto.StrIdProducto equals categoria.StrProducto
                                                 where producto.IntHabilitarProd == 1 && producto.IntVigente == 1 && categoria.IntValor.Value == true
                                                 && (codigos_productos.Contains(producto.StrIdProducto) || codigo_producto.Equals("*"))
                                                 && (codigos_categorias.Contains(categoria.StrCategoria) || codigo_categoria.Equals("*"))
                                                 select producto).ToList().Where(producto => producto.DatFechaAct.HasValue &&
                                                    producto.DatFechaAct.Value.Date >= fecha_inicio.Date &&
                                                    producto.DatFechaAct.Value.Date <= fecha_fin.Date).GroupBy(p => p.StrIdProducto)
                                                    .Select(g => g.First()).ToList();


                List<ProductoImagenUrl> datos_retorno = new List<ProductoImagenUrl>();

                List<TblProductos> productos_filtro = new List<TblProductos>();

                // validación para filtros del tipo  (1020&1021&999 donde el producto esté en todas las categorías indicadas
                if (codigo_categoria.Contains("&") && codigo_categoria.Contains("("))
                {
                    codigo_categoria = "(" + String.Join("&", codigos_categorias.OrderBy(x => x).Select(x => x));

                    foreach (TblProductos item in _productos)
                    {
                        string categorias = "(" + String.Join("&", item.TblProductosXCategoria.Where(x => x.IntValor == true).OrderBy(x => x.StrCategoria).Select(x => x.StrCategoria));

                        if (codigo_categoria.Equals(categorias))
                            productos_filtro.Add(item);
                    }
                    //añade los productos filtrados por las categorías a la lista de productos principal.
                    _productos = productos_filtro;
                }

                // obtener las imágenes de los productos por código
                Ctrl_ProductoImagen _imagen = new Ctrl_ProductoImagen(autenticacion);
                ProductoEcommerce prod_ecommerce = new ProductoEcommerce();

                foreach (TblProductos item in _productos)
                {
                    //Obtiene las imagenes del producto.
                    List<TblImagenes> imagenes = _imagen.ObtenerProductoImagen(item.StrIdProducto).ToList();
                    //Convierte el item y lo añade a la lista de retorno.
                    datos_retorno.AddRange(_imagen.GestionImagenes(imagenes, item.StrIdProducto, ruta_ws, autenticacion.Empresa_Identificacion, true));
                }

                return datos_retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los productos del Ecommerce por Bloques.
        /// </summary>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="codigo_categoria">codigo_categoria</param>
        /// <param name="codigo_parametro1">codigo_parametro1</param>
        /// <param name="ruta_ws">ruta_ws</param>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <param name="tipo_tercero">tipo_tercero</param>
        /// <param name="calcula_precio">calcula_precio</param>
        /// <param name="cantidad_registros">cantidad_registros</param>
        /// <param name="cantidad_omision">cantidad_omision</param>
        /// <param name="filtra_precios">filtra_precios</param>
        /// <param name="menor_precio">menor_precio</param>
        /// <param name="mayor_precio">mayor_precio</param>
        /// <param name="cargar_todo">cargar_todo</param>
        /// <param name="tipo_filtro">tipo_filtro</param>
        /// <param name="texto_filtro">texto_filtro</param>
        /// <param name="incluye_imagenes">incluye_imagenes</param>
        /// <param name="orden_datos">orden_datos</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <returns>Productos del Ecommerce por Bloques</returns>

        public List<DetallesResumenEcommerce> ConsultarResumen(string codigo_producto, string codigo_categoria, string codigo_parametro1, string ruta_ws, string codigo_tercero, string tipo_tercero, bool calcula_precio, int cantidad_registros,
        int cantidad_omision, bool filtra_precios = false, decimal menor_precio = 0, decimal mayor_precio = 0, bool cargar_todo = false, int tipo_filtro = 0, string texto_filtro = "", bool incluye_imagenes = true, int orden_datos = 0, string codigo_transaccion = "")
        {
            try
            {
                List<DetallesResumenEcommerce> datos_retorno = new List<DetallesResumenEcommerce>();

                Ctrl_Empresas ctrl_empresas = new Ctrl_Empresas(autenticacion);

                Ctrl_Transacciones ctrl_transaccion = new Ctrl_Transacciones(autenticacion);
                TblEmpresas datos_empresa = ctrl_empresas.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                TblTransacciones tran_doc = new TblTransacciones();

                //Obtiene la transacción configurada en los parametros cia para ecommerce, para obtener el valor del producto aplicando descuentos.
                if (calcula_precio)
                {
                    if (string.IsNullOrWhiteSpace(codigo_tercero) || codigo_tercero.Equals("*"))
                        throw new ApplicationException("Debe ingresar la identificación de un tercero específico para obtener el precio del producto.");


                    if (string.IsNullOrWhiteSpace(codigo_transaccion) || codigo_transaccion.Equals("*"))
                    {

                        if (!string.IsNullOrEmpty(datos_empresa.StrTransaccionDocEcommerce))
                            codigo_transaccion = datos_empresa.StrTransaccionDocEcommerce;
                        else
                            throw new ApplicationException("No se encontró una transacción configurada para el usuario en los parámetros de la compañía.");
                    }

                    tran_doc = ctrl_transaccion.ConsultarTransaccion(autenticacion.App_Parametros.UsuarioCodigoEmpresa, codigo_transaccion);

                    if (tran_doc == null)
                        throw new ApplicationException(string.Format("No se encontró la transacción {0}.", codigo_transaccion));
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(tipo_tercero) || tipo_tercero.Equals("*"))
                        throw new ApplicationException("Debe ingresar un tipo de tercero específico para obtener el precio del producto.");
                }

                char separador = ',';

                List<string> codigos_categorias = Cl_Coleccion.ConvertirLista(codigo_categoria, separador);
                List<string> codigos_productos = Cl_Coleccion.ConvertirLista(codigo_producto, separador);
                List<string> codigos_parametros1 = Cl_Coleccion.ConvertirLista(codigo_parametro1, separador);

                Ctrl_Productos clase_producto = new Ctrl_Productos(autenticacion);

                // obtener las imágenes de los productos por código
                Ctrl_ProductoImagen _imagen = new Ctrl_ProductoImagen(autenticacion);

                IEnumerable<TblProductos> productos = null;
                TblTiposTercero tbl_tipo = null;

                if (!cargar_todo)
                {
                    string filtro = string.Empty;

                    if (orden_datos == 1)
                        filtro = "StrIdProducto ASC";
                    else if (orden_datos == 2)
                        filtro = "StrDescripcion ASC";
                    else if (orden_datos == 3)
                    {
                        Ctrl_TiposTercero ctrl_tipo_tercero = new Ctrl_TiposTercero(autenticacion);

                        if (!tipo_tercero.Equals("*"))
                        {
                            tbl_tipo = ctrl_tipo_tercero.Consultar(tipo_tercero);
                        }
                        else
                        {
                            Ctrl_Terceros clase_tercero = new Ctrl_Terceros(autenticacion);
                            TblTerceros tercero = clase_tercero.Consultar(codigo_tercero);
                            tbl_tipo = ctrl_tipo_tercero.Consultar(tercero.IntTipoTercero);
                        }

                        if (tbl_tipo.IntPrecio == 0)
                            tbl_tipo.IntPrecio = 1;

                        filtro = string.Format("IntPrecio{0} ASC", tbl_tipo.IntPrecio);
                    }

                    //Construye la lista de categorias, incluyendo las dependencias
                    if (!codigo_categoria.Equals("*"))
                    {
                        Ctrl_Categorias clase_categorias = new Ctrl_Categorias(autenticacion);

                        List<string> categorias_adicionales = new List<string>();

                        foreach (var item in codigos_categorias)
                        {
                            List<TblCategoriasProd> dependencias = clase_categorias.ObtenerDependencias(item);
                            categorias_adicionales.AddRange(dependencias.Select(x => x.StrIdCategoria));
                        }

                        codigos_categorias.AddRange(categorias_adicionales);
                    }
                    productos = (from producto in context.TblProductos
                                 join categoria in context.TblProductosXCategoria on producto.StrIdProducto equals categoria.StrProducto
                                 join parametro1 in context.TblProdParametro1 on producto.StrPParametro1 equals parametro1.StrIdPParametro1
                                 where producto.IntHabilitarProd == 1 && producto.IntVigente == 1 && categoria.IntValor.Value == true
                                 && (codigos_productos.Contains(producto.StrIdProducto) || codigo_producto.Equals("*"))
                                 && (codigos_categorias.Contains(categoria.StrCategoria) || codigo_categoria.Equals("*"))
                                 && (codigos_parametros1.Contains(parametro1.StrIdPParametro1) || codigo_parametro1.Equals("*"))
                                 && ((tipo_filtro == 1) ? producto.StrIdProducto.Contains(texto_filtro) : (tipo_filtro == 2) ? producto.StrDescripcion.Contains(texto_filtro) : producto.StrIdProducto != null)
                                 select producto).GroupBy(p => p.StrIdProducto).Select(g => g.FirstOrDefault()).OrderBy(filtro).Skip(cantidad_omision).Take(cantidad_registros);
                }
                else
                {
                    productos = (from producto in context.TblProductos
                                 join categoria in context.TblProductosXCategoria on producto.StrIdProducto equals categoria.StrProducto
                                 join parametro1 in context.TblProdParametro1 on producto.StrPParametro1 equals parametro1.StrIdPParametro1
                                 where producto.IntHabilitarProd == 1 && producto.IntVigente == 1 && categoria.IntValor.Value == true
                                 && (codigos_productos.Contains(producto.StrIdProducto) || codigo_producto.Equals("*"))
                                 && (codigos_categorias.Contains(categoria.StrCategoria) || codigo_categoria.Equals("*"))
                                 && (codigos_parametros1.Contains(parametro1.StrIdPParametro1) || codigo_parametro1.Equals("*"))
                                 && ((tipo_filtro == 1) ? producto.StrIdProducto.Contains(texto_filtro) : (tipo_filtro == 2) ? producto.StrDescripcion.Contains(texto_filtro) : producto.StrIdProducto != null)
                                 select producto).GroupBy(p => p.StrIdProducto).Select(g => g.FirstOrDefault());
                }

                List<TblProductos> productos_filtro = new List<TblProductos>();

                // validación para filtros del tipo  (1020&1021&999 donde el producto esté en todas las categorías indicadas
                if (codigo_categoria.Contains("&") && codigo_categoria.Contains("("))
                {
                    codigo_categoria = "(" + String.Join("&", codigos_categorias.OrderBy(x => x).Select(x => x));

                    foreach (TblProductos item in productos)
                    {
                        string categorias = "(" + String.Join("&", item.TblProductosXCategoria.Where(x => x.IntValor == true).OrderBy(x => x.StrCategoria).Select(x => x.StrCategoria));

                        if (codigo_categoria.Equals(categorias))
                            productos_filtro.Add(item);
                    }
                    //añade los productos filtrados por las categorías a la lista de productos principal.
                    productos = productos_filtro;
                }


                foreach (TblProductos item in productos)
                {
                    DetallesResumenEcommerce datos_producto = new DetallesResumenEcommerce();

                    datos_producto.CodigoProducto = item.StrIdProducto;
                    datos_producto.DescripcionProducto = item.StrDescripcion;
                    datos_producto.IvaProducto = (item.TblIvas.intValor.HasValue) ? item.TblIvas.intValor.Value : 0;
                    datos_producto.CodigoUnidadPrincipal = item.StrUnidad;

                    if (incluye_imagenes)
                    {
                        //Obtiene las imagenes del producto.
                        List<TblImagenes> imagenes = _imagen.ObtenerProductoImagen(item.StrIdProducto).ToList();

                        if (imagenes.Count() > 0)
                        {

                            TblImagenes img_seleccion = imagenes.Where(x => x.Imagen != null).FirstOrDefault();

                            if (img_seleccion != null)
                            {
                                if (img_seleccion.Imagen != null)
                                {
                                    byte[] img_producto = (byte[])(img_seleccion.Imagen).ToArray();
                                    string b64_img = Convert.ToBase64String(img_producto);
                                    datos_producto.ImagenPrincipalUrl = b64_img;
                                }
                            }
                        }
                    }

                    if (calcula_precio)
                    {
                        ValoresProducto valores = (clase_producto.ProcesoPrecioVenta(item, codigo_tercero, "0", "", "", "", "", tran_doc));
                        datos_producto.PrecioBase = Convert.ToDecimal(valores.PrecioBase);
                        datos_producto.PrecioProducto = Convert.ToDecimal(valores.PrecioFinal);
                        datos_producto.ValorIva = valores.ValorIva;
                        datos_producto.ValorDescuento = valores.ValorDescuento;
                    }
                    else
                        datos_producto.PrecioProducto = clase_producto.ConsultarPrecioProducto(item, tipo_tercero);

                    datos_retorno.Add(datos_producto);
                }

                if (filtra_precios)
                    datos_retorno = datos_retorno.Where(x => x.PrecioProducto >= menor_precio && x.PrecioProducto <= mayor_precio).ToList();

                //Ordena la información según el filtro indicado.

                return datos_retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el saldo de la lista de productos seleccionados en ecommerce.
        /// </summary>
        /// <param name="detalles">detalles</param>
        /// <returns>Retorna CantidadExistencia</returns>
        public List<DetallesResumenEcommerce> ValidarInventario(List<DetallesResumenEcommerce> detalles)
        {
            try
            {
                List<DetallesResumenEcommerce> respuesta = new List<DetallesResumenEcommerce>();

                Ctrl_Saldo saldo_bd = new Ctrl_Saldo(autenticacion);

                foreach (DetallesResumenEcommerce item in detalles)
                {
                    DetallesResumenEcommerce nuevo_item = new DetallesResumenEcommerce();
                    nuevo_item = item;

                    Saldo saldo_producto = saldo_bd.ValidarSaldoEcommerce(item.CodigoProducto, "*", "*", "*").FirstOrDefault();

                    if (saldo_producto != null)
                        nuevo_item.CantidadExistencia = saldo_producto.Cantidad;
                    else
                        nuevo_item.CantidadExistencia = 0;

                    respuesta.Add(nuevo_item);
                }

                return respuesta;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }


        /// <summary>
        ///  ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los datos para cargar los filtros del e-commerce y la cantidad de registros
        /// </summary>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="codigo_categoria">codigo_categoria</param>
        /// <param name="codigo_parametro1">codigo_parametro1</param>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <param name="tipo_tercero">tipo_tercero</param>
        /// <param name="filtra_precios">filtra_precios</param>
        /// <param name="menor_precio">menor_precio"</param>
        /// <param name="mayor_precio">mayor_precio</param>
        /// <param name="tipo_filtro">tipo_filtro</param>
        /// <param name="texto_filtro">texto_filtro</param>
        /// <param name="incluir_filtros">incluir_filtros</param>
        /// <returns>Los datos para cargar los filtros del e-commerce</returns>
        public EncabezadoResumenEcommerce EncabezadoResumenEcommerce(string codigo_producto, string codigo_categoria, string codigo_parametro1, string codigo_tercero, string tipo_tercero, bool filtra_precios, decimal menor_precio, decimal mayor_precio, int tipo_filtro, string texto_filtro, bool incluir_filtros)
        {
            try
            {
                EncabezadoResumenEcommerce datos_retorno = new EncabezadoResumenEcommerce();

                int cantidad_productos = 0;
                cantidad_productos = ConsultarResumen(codigo_producto, codigo_categoria, codigo_parametro1, "", codigo_tercero, tipo_tercero, filtra_precios, 0, 0, filtra_precios, menor_precio, mayor_precio, true, tipo_filtro, texto_filtro, false).Count;

                datos_retorno.CantidadProductos = cantidad_productos;

                if (incluir_filtros)
                {
                    Ctrl_Categorias clase_categoria = new Ctrl_Categorias(autenticacion);
                    List<TblCategoriasProd> categorias = clase_categoria.ConsultarPorEstadoMenu("true", "true");

                    Ctrl_ProdParametro1 clase_param1 = new Ctrl_ProdParametro1(autenticacion);
                    List<TblProdParametro1> parametros = clase_param1.Consultar();


                    datos_retorno.CategoriasProductos = new List<Categoria>();
                    datos_retorno.CategoriasProductos = (from categoria in categorias select Categoria.Convertir(categoria)).ToList();
                    datos_retorno.Parametros1Productos = new List<Parametro1Producto>();

                    Parametro1Producto para1_pro = new Parametro1Producto();
                    datos_retorno.Parametros1Productos = (from parametro in parametros select para1_pro.Convertir(parametro)).ToList();
                }

                return datos_retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Envía una notificación de pedido al correo registrado en el usuario asociado al vendedor del tercero.
        /// </summary>
        /// <param name="transaccion">transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <returns>Notificación de pedido</returns>
        public bool NotificarVendedorTercero(string transaccion, int numero_documento)
        {
            try
            {
                #region Consultas

                Ctrl_Empresas ctrl_empresa = new Ctrl_Empresas(autenticacion);
                TblEmpresas datos_empresa = ctrl_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                Ctrl_Documentos ctrl_documentos = new Ctrl_Documentos(autenticacion);
                TblDocumentos datos_documento = ctrl_documentos.ObtenerDocumento(autenticacion.App_Parametros.UsuarioCodigoEmpresa, transaccion, numero_documento);

                Ctrl_Terceros ctrl_terceros = new Ctrl_Terceros(autenticacion);
                TblTerceros datos_tercero = ctrl_terceros.Consultar(datos_documento.StrTercero);

                Ctrl_Vendedores ctrl_vendedores = new Ctrl_Vendedores(autenticacion);
                TblVendedores datos_vendedor = ctrl_vendedores.Consultar(datos_tercero.StrVendedor);

                Ctrl_Usuarios ctrl_usuarios = new Ctrl_Usuarios(autenticacion);
                TblUsuarios datos_usuario = ctrl_usuarios.ObtenerUsuarioPorVendedor(datos_vendedor.StrIdVendedor);

                #endregion

                if (datos_usuario == null)
                    throw new ApplicationException(string.Format("El vendedor {0}, no se encuentra asociado a un usuario.", datos_vendedor.StrIdVendedor));

                if (string.IsNullOrWhiteSpace(datos_usuario.StrMail))
                    throw new ApplicationException(string.Format("El usuario {0} no tiene asociado un correo electrónico.", datos_usuario.StrIdUsuario));
                else
                {
                    string ruta_plantilla_html = string.Format("{0}{1}", Cl_Directorio.ObtenerDirectorioRaiz(), "AppEmails\\plantilla_notificacion_vendedor_ecommerce.html");
                    string contenido_html = string.Empty;

                    if (!string.IsNullOrWhiteSpace(ruta_plantilla_html))
                    {
                        FileInfo file = new FileInfo(ruta_plantilla_html);
                        contenido_html = file.OpenText().ReadToEnd();

                        if (file != null)
                        {
                            contenido_html = contenido_html.Replace("{NombreVendedor}", datos_vendedor.StrNombre);
                            contenido_html = contenido_html.Replace("{NombreAplicativo}", Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<CodigosAplicativo>(CodigosAplicativo.HGInetSmart.GetHashCode())));

                            contenido_html = contenido_html.Replace("{NumeroDocumento}", datos_documento.IntDocumento.ToString());
                            contenido_html = contenido_html.Replace("{FechaPedido}", datos_documento.DatFecha.ToString("yyyy-MM-dd"));
                            contenido_html = contenido_html.Replace("{ValorPedido}", datos_documento.IntTotal.ToString("#,##0"));

                            contenido_html = contenido_html.Replace("{IdCliente}", datos_tercero.IntIdentificacion);
                            contenido_html = contenido_html.Replace("{NombreCliente}", datos_tercero.StrNombre);
                            contenido_html = contenido_html.Replace("{EmailCliente}", datos_tercero.StrMail);
                            contenido_html = contenido_html.Replace("{ContactoCliente}", datos_tercero.StrTelefono);

                            Ctrl_DocumentosDetalle ctrl_documentos_detalle = new Ctrl_DocumentosDetalle(autenticacion);
                            DocumentoDetalle document_detail = new DocumentoDetalle();

                            List<TblDetalleDocumentos> lista_detalles_bd = new List<TblDetalleDocumentos>();
                            lista_detalles_bd = ctrl_documentos_detalle.ObtenerDocumento(datos_documento.IntEmpresa, datos_documento.IntTransaccion, datos_documento.IntDocumento);

                            string tabla_detalles_html = "<table id=\"tabla_detalles\" style=\"margin: 0 auto;\"> <caption style=\"padding-top: 12px; padding-bottom: 12px; text-align: center; background-color: #000000; color: white;\">Detalles del Pedido</caption> <tr> <th>Cod.Producto</th> <th>Producto</th> <th>Cantidad</th> <th>Valor Unitario</th> <th>Total</th></tr>";

                            List<DocumentoDetalle> lista_detalles = (from documento_detalle in lista_detalles_bd select document_detail.Convertir(documento_detalle)).ToList();

                            foreach (var item in lista_detalles)
                            {
                                string item_detalle_html = "<tr>";
                                item_detalle_html = item_detalle_html + "<td style=\"text-align:left\">" + item.Producto + "</td>";
                                item_detalle_html = item_detalle_html + "<td style=\"text-align:left\">" + item.ProductoDescripcion + "</td>";
                                item_detalle_html = item_detalle_html + "<td style=\"text-align:left\">" + string.Format("{0} {1}", item.Cantidad.ToString("#,##0"), item.Unidad) + "</td>";
                                item_detalle_html = item_detalle_html + "<td style=\"text-align:left\">" + item.ValorUnitario.ToString("#,##0") + "</td>";
                                item_detalle_html = item_detalle_html + "<td style=\"text-align:left\">" + item.ValorTotal.ToString("#,##0") + "</td>";
                                item_detalle_html = item_detalle_html + "</tr>";

                                tabla_detalles_html = tabla_detalles_html + item_detalle_html;
                            }

                            tabla_detalles_html = tabla_detalles_html + "</table>";

                            contenido_html = contenido_html.Replace("{DetallesPedido}", tabla_detalles_html);
                        }
                    }

                    string asunto = string.Format("Has Recibido un Pedido {0}", Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<CodigosAplicativo>(CodigosAplicativo.HGInetSmart.GetHashCode())));

                    List<HGICtrlUtilidades.DestinatarioEmail> lista_destinatario = new List<HGICtrlUtilidades.DestinatarioEmail>();

                    HGICtrlUtilidades.DestinatarioEmail destinatario = new HGICtrlUtilidades.DestinatarioEmail();
                    destinatario.Email = datos_usuario.StrMail;
                    destinatario.Nombre = datos_vendedor.StrNombre;
                    destinatario.Tipo = TipoDestinatario.Para;
                    lista_destinatario.Add(destinatario);

                    Ctrl_Mail _mail = new Ctrl_Mail(autenticacion);
                    _mail.Enviar(datos_empresa.IntIdEmpresa, datos_empresa.StrNit, "Has Recibido un Pedido", contenido_html, string.Empty, lista_destinatario, null, true, "notificaciones@hgi.com.co", CodigosAplicativo.HGInetSmart);

                    return true;
                }

                return false;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de compras.
        /// </summary>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <param name="estado_compra">estado_compra</param>
        /// <param name="tercero">tercero</param>
        /// <param name="transaccion">transaccion</param>
        /// <returns>Lista de compras</returns>
        public List<Documento> HistorialCompras(DateTime fecha_inicial, DateTime fecha_final, string numero_documento, string estado_compra, string tercero, string transaccion)
        {
            try
            {
                int id_documento = -1;
                int.TryParse(numero_documento, out id_documento);

                int id_estado = -1;
                int.TryParse(estado_compra, out id_estado);

                char separador = ',';

                List<string> terceros = Cl_Coleccion.ConvertirLista(tercero, separador);
                List<string> transacciones = Cl_Coleccion.ConvertirLista(transaccion, separador);

                List<Documento> retorno = new List<Documento>();
                DocumentoDetalle doc_details = new DocumentoDetalle();
                // TblTransacciones.IntCausacion
                short tipoTransaccion = 1;

                var lista_documentos = (from item in context.TblDocumentos
                                        join vendedor in context.TblVendedores on item.StrDVendedor equals vendedor.StrIdVendedor
                                        join tercero_doc in context.TblTerceros on item.StrTercero equals tercero_doc.StrIdTercero
                                        where (item.IntEmpresa == (short)autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                        && (item.DatFecha >= fecha_inicial.Date && item.DatFecha <= fecha_final.Date)
                                        && (item.IntDocumento == id_documento || numero_documento.Equals("*"))
                                        && (item.IntGestion == id_estado || estado_compra.Equals("*"))
                                        && (terceros.Contains(item.StrTercero) || tercero.Equals("*"))
                                        && (transacciones.Contains(item.IntTransaccion) || transaccion.Equals("*"))
                                        && item.TblTransacciones.IntCausacion == tipoTransaccion
                                        select item).AsEnumerable().Select(item => new Documento
                                        {
                                            Fecha = item.DatFecha,
                                            Transaccion = item.IntTransaccion,
                                            Numero = item.IntDocumento,
                                            Sucursal = item.StrSucursal,
                                            Bodega = item.IntBodega,
                                            Vencimiento = item.DatVencimiento,
                                            Valor = item.IntValor,
                                            Subtotal = item.IntSubtotal,
                                            PorcentajeDescuento = item.IntDDescuento,
                                            Iva = item.IntIva,
                                            Total = item.IntTotal,
                                            Neto = item.IntNeto,
                                            DescuentoTotalDocumento = item.IntDDescuento,
                                            Pedido = item.IntPedido,

                                            Gestion = item.IntGestion,
                                            GestionDescripcion = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<GestionDocumento>(item.IntGestion)),
                                            GestionColor = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<GestionColores>(item.IntGestion)),

                                            Tercero = item.StrTercero,
                                            NombreTercero = item.TblTerceros.StrNombre,

                                            Vendedor = item.StrDVendedor,
                                            NombreVendedor = item.TblVendedores.StrNombre,

                                            DocumentoDetalle = (item.TblDetalleDocumentos != null && item.TblDetalleDocumentos.Count > 0) ? (from documento_detalle in item.TblDetalleDocumentos select doc_details.Convertir(documento_detalle)).ToList() : null,

                                        }).OrderByDescending(x => x.Fecha).ThenByDescending(x => x.Numero).ToList();

                return lista_documentos;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las ultimas compras realizadas por un comprador en HGI CRM.
        /// </summary>
        /// <param name="tercero">tercero</param>
        /// <param name="transaccion">transaccion</param>
        /// <returns>Compras realizadas por un comprador en HGI CRM.</returns>
        public List<Documento> ResumenCompras(string tercero, string transaccion)
        {
            try
            {
                List<Documento> retorno = new List<Documento>();
                DocumentoDetalle resumen_doc_details = new DocumentoDetalle();
                // TblTransacciones.IntCausacion
                short tipoTransaccion = 1;

                var lista_documentos = (from item in context.TblDocumentos
                                        join vendedor in context.TblVendedores on item.StrDVendedor equals vendedor.StrIdVendedor
                                        join tercero_doc in context.TblTerceros on item.StrTercero equals tercero_doc.StrIdTercero
                                        where (item.IntEmpresa == (short)autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                        && (item.StrTercero.Equals(tercero) || tercero.Equals("*"))
                                        && (item.IntTransaccion.Equals(transaccion) || transaccion.Equals("*"))
                                        && item.TblTransacciones.IntCausacion == tipoTransaccion
                                        select item).AsEnumerable().Select(item => new Documento
                                        {
                                            Fecha = item.DatFecha,
                                            Transaccion = item.IntTransaccion,
                                            Numero = item.IntDocumento,
                                            Sucursal = item.StrSucursal,
                                            Bodega = item.IntBodega,
                                            Vencimiento = item.DatVencimiento,
                                            Valor = item.IntValor,
                                            Subtotal = item.IntSubtotal,
                                            PorcentajeDescuento = item.IntDDescuento,
                                            Iva = item.IntIva,
                                            Total = item.IntTotal,
                                            Neto = item.IntNeto,
                                            DescuentoTotalDocumento = item.IntDDescuento,
                                            Pedido = item.IntPedido,

                                            Gestion = item.IntGestion,
                                            GestionDescripcion = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<GestionDocumento>(item.IntGestion)),
                                            GestionColor = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<GestionColores>(item.IntGestion)),

                                            Tercero = item.StrTercero,
                                            NombreTercero = item.TblTerceros.StrNombre,

                                            Vendedor = item.StrDVendedor,
                                            NombreVendedor = item.TblVendedores.StrNombre,

                                            DocumentoDetalle = (item.TblDetalleDocumentos != null && item.TblDetalleDocumentos.Count > 0) ? (from documento_detalle in item.TblDetalleDocumentos select resumen_doc_details.Convertir(documento_detalle)).ToList() : null,

                                        }).Take(4).OrderByDescending(x => x.Fecha).ThenByDescending(x => x.Numero).ToList();

                return lista_documentos;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        #endregion

        #region Convertir HGI Servicios web 
        /// <summary>
        /// Convierte los datos de producto a producto ecommerce
        /// </summary>
        /// <param name="objeto_bd">datos del producto</param>
        /// <param name="categorias">categorías del producto</param>
        /// <param name="equivalentes">productos equivalentes del producto</param>
        /// <param name="imagenes">imágenes del producto</param>
        /// <returns>producto ecommerce</returns>
        public ProductoEcommerce Convertir(TblProductos objeto_bd, List<TblImagenes> imagenes_producto, string nit_empresa, string ruta_ws)
        {
            try
            {
                List<TblProductosXCategoria> categorias = new List<TblProductosXCategoria>();
                if (objeto_bd.TblProductosXCategoria.Any())
                    categorias = objeto_bd.TblProductosXCategoria.Where(_categoria => _categoria.IntValor.Value).ToList();

                //Obtiene la lista de categorías del producto.
                ProductoCategoria producto_Categoria = new ProductoCategoria();
                List<ProductoCategoria> lista_categorias = (categorias.Any()) ? (from categoria in categorias select producto_Categoria.Convertir(categoria)).ToList() : null;

                List<TblProductosEquivalentes> retorno = new List<TblProductosEquivalentes>();
                if (objeto_bd.TblProductosEquivalentes.Any())
                    retorno = objeto_bd.TblProductosEquivalentes.ToList();

                //Obtiene la lista de equivalentes del producto.
                ProductoEquivalente producto_Equivalente = new ProductoEquivalente();
                List<ProductoEquivalente> lista_equivalentes = (retorno.Any()) ? (from item in retorno select producto_Equivalente.Convertir(item)).ToList() : null;

                Ctrl_Productos _producto = new Ctrl_Productos(autenticacion);
                Producto producto_padre = _producto.Convertir(objeto_bd, imagenes_producto, false, ruta_ws, nit_empresa);

                ProductoEcommerce productoEcommerce = new ProductoEcommerce
                {
                    Codigo = objeto_bd.StrIdProducto,
                    Descripcion = objeto_bd.StrDescripcion,
                    CodigoAlterno = objeto_bd.StrCodAlterno,
                    CodigoLinea = objeto_bd.StrLinea,
                    CodigoGrupo = objeto_bd.StrGrupo,
                    CodigoClase = objeto_bd.StrClase,
                    CodigoTipo = objeto_bd.StrTipo,

                    CodigoUnidad = objeto_bd.StrUnidad,
                    CodigoUnidadCompra = objeto_bd.StrUndCompra,
                    CodigoMoneda = objeto_bd.StrMoneda,
                    //StrProveedor
                    Precio1 = objeto_bd.IntPrecio1,
                    Precio2 = objeto_bd.IntPrecio2,
                    Precio3 = objeto_bd.IntPrecio3,
                    Precio4 = objeto_bd.IntPrecio4,
                    Precio5 = objeto_bd.IntPrecio5,
                    Precio6 = objeto_bd.IntPrecio6,
                    Precio7 = objeto_bd.IntPrecio7,
                    Precio8 = objeto_bd.IntPrecio8,
                    ImpuestoConsumo = objeto_bd.IntImpConsumo,
                    //IntPrecioSug
                    //IntPrecioCompra
                    ValidarKardex = objeto_bd.IntKardex,
                    ManejaLote = objeto_bd.IntManLote,
                    CodigoTarifaIVA = objeto_bd.IntIva,
                    //IntRetencion
                    CodigoTarifaImpuesto1 = objeto_bd.IntImpuesto1,
                    CodigoTarifaImpuesto2 = objeto_bd.IntImpuesto2,
                    AplicaICA = objeto_bd.IntIca,
                    Vigente = objeto_bd.IntVigente,
                    Marcado = objeto_bd.IntMarcado,
                    AIU = objeto_bd.IntAIU,
                    Porcentaje = objeto_bd.IntPorcentaje,
                    //IntPFactor
                    //IntActualizaDescripcion
                    ActualizaPrecio = objeto_bd.IntActualizaPrecio,
                    // StrDescripcion1
                    Orden = objeto_bd.StrOrden,
                    ParametroTexto1 = objeto_bd.StrParam1,
                    ParametroTexto2 = objeto_bd.StrParam2,
                    ParametroTexto3 = objeto_bd.StrParam3,

                    // Códigos de parametros
                    CodigoParametro1 = objeto_bd.StrPParametro1,
                    CodigoParametro2 = objeto_bd.StrPParametro2,
                    CodigoParametro3 = objeto_bd.StrPParametro3,
                    CodigoParametro4 = objeto_bd.StrPParametro4,
                    CodigoParametro5 = objeto_bd.StrPParametro5,
                    CodigoParametro6 = objeto_bd.StrPParametro6,

                    // StrPParametro1
                    Puntos = objeto_bd.IntPuntos,
                    // IntPresupuesto
                    //IntTotalCoef
                    Descuento = objeto_bd.IntDescuento,
                    // IntDescuentoMax
                    DescuentoPromocion = objeto_bd.IntDescPromocion,
                    FechaInicioPromocion = objeto_bd.DatFechaIPromocion,
                    FechaFinPromocion = objeto_bd.DatFechaFPromocion,
                    //  IntControl
                    //Foto = objeto_bd.Foto,
                    Peso = objeto_bd.IntPeso,
                    DescripcionCorta = objeto_bd.StrDescripcionCorta,
                    FechaInicialProductoHabilitado = objeto_bd.DatFechaIProdHab,
                    FechaFinalProductoHabilitado = objeto_bd.DatFechaFProdHab,
                    FechaInicialProductoNuevo = objeto_bd.DatFechaIProdNuevo,
                    FechaFinalProductoNuevo = objeto_bd.DatFechaFProdNuevo,
                    Habilitar = objeto_bd.IntHabilitar,
                    BajoPedido = objeto_bd.IntBajoPedido,
                    MostrarPedido = objeto_bd.IntMostrarPedido,
                    Visibilidad = objeto_bd.IntVisibilidad,
                    Maximos = objeto_bd.IntMaximos,
                    Minimos = objeto_bd.IntMinimos,
                    Ecommerce = objeto_bd.IntHabilitarProd,

                    CodigoEAN = producto_padre.CodigoEAN,
                    FotosUrl = producto_padre.FotosUrl,
                    MaximoMinimo = producto_padre.MaximoMinimo,
                    FotoEcommerce = producto_padre.FotoEcommerce,
                    DescripcionCortaEcommerce = producto_padre.DescripcionCortaEcommerce,
                    ProductosImagenUrl = producto_padre.ProductosImagenUrl,
                    IdSeguridad = producto_padre.IdSeguridad,

                    ProductosEquivalentes = lista_equivalentes,

                    //construye la lista de códigos de los productos rentables.
                    ProductosRentables = retorno.Where(s => s.IntProceso == 2).Select(a => a.StrEquivalente).ToList(),
                    //construye la lista de códigos de los productos relacionados.
                    ProductosRelacionados = retorno.Where(s => s.IntProceso == 1).Select(a => a.StrEquivalente).ToList(),
                    //construye la lista de códigos de los productos cruzados.
                    ProductosCruzados = retorno.Where(s => s.IntProceso == 3).Select(a => a.StrEquivalente).ToList(),

                    Categorias = lista_categorias,

                };

                return productoEcommerce;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte los datos de producto a producto ecommerce
        /// </summary>
        /// <param name="producto">datos del producto</param>
        /// <param name="categorias">categorías del producto</param>
        /// <param name="equivalentes">productos equivalentes del producto</param>
        /// <param name="imagenes">imágenes del producto</param>
        /// <returns>producto ecommerce</returns>
        public ProductoEcommerce Convertir(TblProductos objeto_bd, List<TblProductosXCategoria> categorias, List<TblProductosEquivalentes> equivalentes, List<TblImagenes> imagenes)
        {
            try
            {
                ProductoEcommerce retorno = new ProductoEcommerce();

                retorno.Codigo = objeto_bd.StrIdProducto;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.CodigoAlterno = objeto_bd.StrCodAlterno;
                retorno.CodigoLinea = objeto_bd.StrLinea;
                retorno.CodigoGrupo = objeto_bd.StrGrupo;
                retorno.CodigoClase = objeto_bd.StrClase;
                retorno.CodigoTipo = objeto_bd.StrTipo;
                retorno.CodigoUnidad = objeto_bd.StrUnidad;
                retorno.CodigoUnidadCompra = objeto_bd.StrUndCompra;
                retorno.CodigoMoneda = objeto_bd.StrMoneda;
                // StrProveedor
                retorno.Precio1 = objeto_bd.IntPrecio1;
                retorno.Precio2 = objeto_bd.IntPrecio2;
                retorno.Precio3 = objeto_bd.IntPrecio3;
                retorno.Precio4 = objeto_bd.IntPrecio4;
                retorno.Precio5 = objeto_bd.IntPrecio5;
                retorno.Precio6 = objeto_bd.IntPrecio6;
                retorno.Precio7 = objeto_bd.IntPrecio7;
                retorno.Precio8 = objeto_bd.IntPrecio8;
                retorno.ImpuestoConsumo = objeto_bd.IntImpConsumo;
                // IntPrecioSug
                // IntPrecioCompra
                retorno.ValidarKardex = objeto_bd.IntKardex;
                retorno.ManejaLote = objeto_bd.IntManLote;
                retorno.CodigoTarifaIVA = objeto_bd.IntIva;
                // IntRetencion
                retorno.CodigoTarifaImpuesto1 = objeto_bd.IntImpuesto1;
                retorno.CodigoTarifaImpuesto2 = objeto_bd.IntImpuesto2;
                retorno.AplicaICA = objeto_bd.IntIca;
                retorno.Vigente = objeto_bd.IntVigente;
                retorno.Marcado = objeto_bd.IntMarcado;
                retorno.AIU = objeto_bd.IntAIU;
                retorno.Porcentaje = objeto_bd.IntPorcentaje;
                // IntPFactor
                // IntActualizaDescripcion
                retorno.ActualizaPrecio = objeto_bd.IntActualizaPrecio;
                // StrDescripcion1
                retorno.Orden = objeto_bd.StrOrden;
                retorno.ParametroTexto1 = objeto_bd.StrParam1;
                retorno.ParametroTexto2 = objeto_bd.StrParam2;
                retorno.ParametroTexto3 = objeto_bd.StrParam3;
                // StrPParametro1
                retorno.Puntos = objeto_bd.IntPuntos;

                retorno.CodigoParametro1 = objeto_bd.StrPParametro1;
                retorno.CodigoParametro2 = objeto_bd.StrPParametro2;
                retorno.CodigoParametro3 = objeto_bd.StrPParametro3;
                retorno.CodigoParametro4 = objeto_bd.StrPParametro4;
                retorno.CodigoParametro5 = objeto_bd.StrPParametro5;
                retorno.CodigoParametro6 = objeto_bd.StrPParametro6;

                // IntPresupuesto
                // IntTotalCoef
                retorno.Descuento = objeto_bd.IntDescuento;
                // IntDescuentoMax
                retorno.DescuentoPromocion = objeto_bd.IntDescPromocion;
                retorno.FechaInicioPromocion = objeto_bd.DatFechaIPromocion;
                retorno.FechaFinPromocion = objeto_bd.DatFechaFPromocion;
                // IntControl
                //retorno.Foto = objeto_bd.Foto;
                retorno.Peso = objeto_bd.IntPeso;
                retorno.DescripcionCorta = objeto_bd.StrDescripcionCorta;
                retorno.FechaInicialProductoHabilitado = objeto_bd.DatFechaIProdHab;
                retorno.FechaFinalProductoHabilitado = objeto_bd.DatFechaFProdHab;
                retorno.FechaInicialProductoNuevo = objeto_bd.DatFechaIProdNuevo;
                retorno.FechaFinalProductoNuevo = objeto_bd.DatFechaFProdNuevo;
                retorno.Habilitar = objeto_bd.IntHabilitar;
                retorno.BajoPedido = objeto_bd.IntBajoPedido;
                retorno.MostrarPedido = objeto_bd.IntMostrarPedido;
                retorno.Visibilidad = objeto_bd.IntVisibilidad;
                retorno.Maximos = objeto_bd.IntMaximos;
                retorno.Minimos = objeto_bd.IntMinimos;
                retorno.Ecommerce = objeto_bd.IntHabilitarProd;
                retorno.IdSeguridad = (objeto_bd.IdSeguridad != null) ? objeto_bd.IdSeguridad : Guid.Empty;

                ProductoCategoria producto_Categoria = new ProductoCategoria();
                if (categorias.Any())
                    retorno.Categorias = (from cat in categorias select producto_Categoria.Convertir(cat)).ToList();

                ProductoEquivalente producto_Equivalente = new ProductoEquivalente();
                if (equivalentes.Any())
                    retorno.ProductosEquivalentes = (from equ in equivalentes select producto_Equivalente.Convertir(equ)).ToList();

                ProductoImagen producto_Imagen = new ProductoImagen();
                if (imagenes.Any())
                    retorno.Imagenes = (from img in imagenes select producto_Imagen.Convertir(img)).ToList();

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}
