using HGICtrlGeneral;
using HGICtrlGeneral.Configuracion;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Productos
{
    public class Ctrl_Saldo : BaseObject<TblProductos>
    {
        #region Constructores 

        public Ctrl_Saldo(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Servicios web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los saldos de los productos Ecommerce
        /// </summary>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="codigo_lote">codigo_lote</param>
        /// <param name="codigo_talla">codigo_talla</param>
        /// <param name="codigo_color">codigo_color</param>
        /// <returns>Saldos de los productos</returns>
        public List<Saldo> ValidarSaldoEcommerce(string codigo_producto, string codigo_lote, string codigo_talla, string codigo_color)
        {
            try
            {
                List<Saldo> saldos_producto = new List<Saldo>();

                int mes = Cl_Fecha.GetFecha().Month;
                int anyo = Cl_Fecha.GetFecha().Year;

                Ctrl_Empresas empresa_bd = new Ctrl_Empresas(autenticacion);

                TblEmpresas datos_empresa = empresa_bd.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                if (datos_empresa == null)
                    throw new ApplicationException("No se encontraron los datos de la empresa.");

                if (string.IsNullOrWhiteSpace(datos_empresa.StrBodegaDocEcommerce))
                    throw new ApplicationException("No se encontró una Bodega configurada en los parámetros de la empresa.");

                char separador = ',';
                List<string> lista_productos = Cl_Coleccion.ConvertirLista(codigo_producto, separador);

                foreach (var cod_producto in lista_productos)
                {
                    var saldos = (from item in context.Sp_Inventario(autenticacion.App_Parametros.UsuarioCodigoEmpresa.ToString(), anyo, mes, cod_producto, datos_empresa.StrBodegaDocEcommerce, codigo_lote, codigo_talla, codigo_color, null, null)
                                  select new Saldo
                                  (
                                    codigo_empresa: (short)((item.IntEmpresa.HasValue) ? item.IntEmpresa.Value : 0),
                                    codigo_producto: item.StrIdProducto,
                                    codigo_bodega: item.IntBodega,
                                    lote: (!string.IsNullOrEmpty(item.StrLote)) ? (item.StrLote) : "0",
                                    anyo: (short)((item.IntAno.HasValue) ? item.IntAno.Value : 0),
                                    periodo: (short)((item.IntPeriodo.HasValue) ? item.IntPeriodo.Value : 0),
                                    codigo_talla: (!string.IsNullOrEmpty(item.StrTalla)) ? (item.StrTalla) : "0",
                                    codigo_color: (!string.IsNullOrEmpty(item.StrColor)) ? (item.StrColor) : "0",
                                    cantidad: (item.IntCantidadFinal.HasValue) ? item.IntCantidadFinal.Value : 0,
                                    costo: (item.IntValorFinal.HasValue) ? item.IntValorFinal.Value : 0,
                                    sku: (!string.IsNullOrEmpty(item.StrSKU)) ? (item.StrSKU) : "",
                                    ean: (!string.IsNullOrEmpty(item.StrEAN)) ? (item.StrEAN) : "",
                                    talla_descripcion: (!string.IsNullOrEmpty(item.TallaDescripcion)) ? (item.TallaDescripcion) : "",
                                    color_descripcion: (!string.IsNullOrEmpty(item.ColorDescripcion)) ? (item.ColorDescripcion) : "",
                                    vencimiento_lote: (item.VencimientoLote.HasValue) ? item.VencimientoLote.Value : new DateTime()
                                  )).ToList();

                    saldos_producto.AddRange(saldos);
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
        /// Obtiene los saldos de inventario
        /// </summary>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="codigo_bodega">codigo_bodega</param>
        /// <param name="codigo_lote">codigo_lote</param>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <returns>Saldos de inventario</returns>
        public List<Saldo> Obtener(string codigo_producto, string codigo_bodega, string codigo_lote, string codigo_empresa)
        {
            try
            {
                List<Saldo> saldos_producto = new List<Saldo>();

                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_producto"));

                if (string.IsNullOrWhiteSpace(codigo_bodega))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_bodega"));

                if (string.IsNullOrWhiteSpace(codigo_lote))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_lote"));

                if (string.IsNullOrWhiteSpace(codigo_empresa))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_empresa"));


                int mes = Cl_Fecha.GetFecha().Month;
                int anyo = Cl_Fecha.GetFecha().Year;

                var saldos = (from saldo in context.Sp_Inventario(codigo_empresa, anyo, mes, codigo_producto, codigo_bodega, codigo_lote, null, null, null, null)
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
                        string talla_descripcion = "";
                        string color_descripcion = "";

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
                            (!string.IsNullOrEmpty(talla_descripcion)) ? (talla_descripcion) : "",
                            (!string.IsNullOrEmpty(color_descripcion)) ? (color_descripcion) : "",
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
        /// Obtiene la lista de los saldos de inventario por ecommerce o móvil
        /// </summary>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="movil">movil</param>
        /// <param name="ecommerce">ecommerce</param>
        /// <param name="codigo_bodega">codigo_bodega</param>
        /// <param name="codigo_lote">codigo_lote</param>
        /// <param name="codigo_talla">codigo_talla</param>
        /// <param name="codigo_color">codigo_color</param>
        /// <param name="sku">sku</param>
        /// <param name="ean">ean</param>
        /// <returns>Lista de los saldos de inventario por ecommerce o móvil</returns>
        public List<Saldo> ConsultarLista(string codigo_producto, string movil, string ecommerce, string codigo_bodega, string codigo_lote, string codigo_talla, string codigo_color, string sku, string ean)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_producto"));

                if (string.IsNullOrWhiteSpace(movil))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "movil"));

                if (string.IsNullOrWhiteSpace(ecommerce))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "ecommerce"));

                if (string.IsNullOrWhiteSpace(codigo_bodega))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_bodega"));

                if (string.IsNullOrWhiteSpace(codigo_lote))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_lote"));

                if (string.IsNullOrWhiteSpace(codigo_talla))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_talla"));

                if (string.IsNullOrWhiteSpace(codigo_color))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_color"));

                if (string.IsNullOrWhiteSpace(sku))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "sku"));

                if (string.IsNullOrWhiteSpace(ean))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "ean"));

                int es_movil = -1;
                int.TryParse(movil, out es_movil);

                int es_ecommerce = -1;
                int.TryParse(ecommerce, out es_ecommerce);

                string codigo_empresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa.ToString();

                int mes = Cl_Fecha.GetFecha().Month;
                int anyo = Cl_Fecha.GetFecha().Year;

                List<Saldo> saldos_producto = new List<Saldo>();

                saldos_producto = (from item in context.Sp_Inventario(codigo_empresa, anyo, mes, codigo_producto, codigo_bodega, codigo_lote, codigo_talla, codigo_color, sku, ean)
                                   join producto in context.TblProductos on item.StrIdProducto equals producto.StrIdProducto
                                   where (producto.IntMovil == es_movil || movil.Equals("*")) && (producto.IntHabilitarProd == es_ecommerce || ecommerce.Equals("*"))
                                   select item).AsEnumerable().Select(item => new Saldo
                                   {
                                       CodigoEmpresa = (short)((item.IntEmpresa.HasValue) ? item.IntEmpresa.Value : 0),
                                       CodigoProducto = item.StrIdProducto,
                                       CodigoBodega = item.IntBodega,
                                       Lote = (!string.IsNullOrEmpty(item.StrLote)) ? (item.StrLote) : "0",
                                       Anyo = (short)((item.IntAno.HasValue) ? item.IntAno.Value : 0),
                                       Periodo = (short)((item.IntPeriodo.HasValue) ? item.IntPeriodo.Value : 0),
                                       Talla = (!string.IsNullOrEmpty(item.StrTalla)) ? (item.StrTalla) : "0",
                                       Color = (!string.IsNullOrEmpty(item.StrColor)) ? (item.StrColor) : "0",
                                       Cantidad = (item.IntCantidadFinal.HasValue) ? item.IntCantidadFinal.Value : 0,
                                       Costo = (item.IntValorFinal.HasValue) ? item.IntValorFinal.Value : 0,
                                       SKU = (!string.IsNullOrEmpty(item.StrSKU)) ? (item.StrSKU) : "",
                                       EAN = (!string.IsNullOrEmpty(item.StrEAN)) ? (item.StrEAN) : "",
                                       TallaDescripcion = (!string.IsNullOrEmpty(item.TallaDescripcion)) ? (item.TallaDescripcion) : "",
                                       ColorDescripcion = (!string.IsNullOrEmpty(item.ColorDescripcion)) ? (item.ColorDescripcion) : "",
                                       VencimientoLote = (item.VencimientoLote.HasValue) ? item.VencimientoLote.Value : new DateTime()
                                   }).ToList();

                return saldos_producto.OrderBy(a => a.Anyo).ThenBy(m => m.Periodo).ThenBy(m => m.CodigoProducto).ThenBy(m => m.Lote).ThenBy(m => m.Color).ThenBy(m => m.Talla).ToList();
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista del inventario con lotes
        /// </summary>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="codigo_bodega">codigo_bodega</param>
        /// <param name="codigo_lote">codigo_lote</param>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="sku">sku</param>
        /// <param name="ean">ean</param>
        /// <returns>Lista del inventario con lotes</returns>
        public List<Saldo> ObtenerInventarioLotes(string codigo_producto, string codigo_bodega, string codigo_lote, string codigo_empresa, string sku, string ean)
        {
            try
            {
                List<Saldo> saldos_producto = new List<Saldo>();

                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_producto"));

                if (string.IsNullOrWhiteSpace(codigo_bodega))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_bodega"));

                if (string.IsNullOrWhiteSpace(codigo_lote))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_lote"));

                if (string.IsNullOrWhiteSpace(codigo_empresa))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_empresa"));

                if (string.IsNullOrWhiteSpace(sku))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "sku"));

                if (string.IsNullOrWhiteSpace(ean))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "ean"));

                int mes = Cl_Fecha.GetFecha().Month;
                int anyo = Cl_Fecha.GetFecha().Year;

                var saldos = (from saldo in context.Sp_Inventario(codigo_empresa, anyo, mes, codigo_producto, codigo_bodega, codigo_lote, null, null, sku, ean)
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
                        string talla_descripcion = "";
                        string color_descripcion = "";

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
                            (!string.IsNullOrEmpty(talla_descripcion)) ? (talla_descripcion) : "",
                            (!string.IsNullOrEmpty(color_descripcion)) ? (color_descripcion) : "",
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
        /// Obtiene la lista de los saldos de inventario
        /// </summary>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="codigo_bodega">codigo_bodega</param>
        /// <param name="codigo_lote">codigo_lote</param>
        /// <param name="codigo_talla">codigo_talla</param>
        /// <param name="codigo_color">codigo_color</param>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <returns></returns>
        public List<Saldo> ConsultarListaSaldosProducto(string codigo_producto, string codigo_bodega, string codigo_lote, string codigo_talla, string codigo_color, string codigo_empresa)
        {
            try
            {
                List<Saldo> saldos_producto = new List<Saldo>();

                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_producto"));

                if (string.IsNullOrWhiteSpace(codigo_bodega))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_bodega"));

                if (string.IsNullOrWhiteSpace(codigo_lote))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_lote"));

                if (string.IsNullOrWhiteSpace(codigo_color))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_color"));

                if (string.IsNullOrWhiteSpace(codigo_talla))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_talla"));

                if (string.IsNullOrWhiteSpace(codigo_empresa))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_empresa"));

                int mes = Cl_Fecha.GetFecha().Month;
                int anyo = Cl_Fecha.GetFecha().Year;

                var saldos = (from saldo_invent in context.Sp_Inventario(codigo_empresa, anyo, mes, codigo_producto, codigo_bodega, codigo_lote, codigo_talla, codigo_color, null, null)
                              select saldo_invent).ToList();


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
                        string talla_descripcion = "";
                        string color_descripcion = "";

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
                            (!string.IsNullOrEmpty(talla_descripcion)) ? (talla_descripcion) : "",
                            (!string.IsNullOrEmpty(color_descripcion)) ? (color_descripcion) : "",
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
        /// Obtiene la lista del detalle de los saldos de inventario
        /// </summary>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="codigo_bodega">codigo_bodega</param>
        /// <param name="codigo_lote">codigo_lote</param>
        /// <param name="fecha_inventario">fecha_inventario</param>
        /// <returns>Lista del detalle de los saldos de inventario</returns>
		public List<SaldoDetallado> ObtenerSaldoDetallado(string codigo_empresa, string codigo_producto, string codigo_bodega, string codigo_lote, DateTime fecha_inventario)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_producto"));

                if (string.IsNullOrWhiteSpace(codigo_bodega))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_bodega"));

                if (string.IsNullOrWhiteSpace(codigo_lote))
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "string", "codigo_lote"));

                short id_empresa = -1;
                short.TryParse(codigo_empresa, out id_empresa);

                List<SaldoDetallado> saldos_producto = (from saldo in context.QrySaldosInv
                                                            //Inner Join 
                                                        join producto in context.TblProductos on saldo.StrProducto equals producto.StrIdProducto
                                                        join terceros in context.TblTerceros on producto.StrProveedor equals terceros.StrIdTercero
                                                        //Left Join 
                                                        join maxmin in context.TblMaximoMinimo on new { saldo.StrProducto, saldo.IntBodega }
                                                             equals new { maxmin.StrProducto, maxmin.IntBodega } into docu
                                                        from datamaxmin in docu.DefaultIfEmpty()
                                                        join bodega in context.TblBodegas on saldo.IntBodega equals bodega.IntIdBodega
                                                        join lote in context.TblLotes on saldo.StrLote equals lote.StrLote
                                                        join ubicacion in context.TblUbicaciones on datamaxmin.StrUbicacion equals ubicacion.StrIdUbicacion into ubica
                                                        from localiza in ubica.DefaultIfEmpty()
                                                        where (codigo_empresa.Equals("*") || saldo.IntEmpresa == id_empresa)
                                                        && (saldo.IntAno == fecha_inventario.Year)
                                                        && (saldo.IntPeriodo == fecha_inventario.Month)
                                                        && (lote.StrProducto.Equals(producto.StrIdProducto))
                                                        && (saldo.StrProducto.Equals(codigo_producto) || codigo_producto.Equals("*"))
                                                        && (saldo.IntBodega.Equals(codigo_bodega) || codigo_bodega.Equals("*"))
                                                        && (saldo.StrLote.Equals(codigo_lote) || codigo_lote.Equals("*"))
                                                        && (producto.IntKardex == 1)
                                                        && (saldo.IntCantidadFinal != saldo.IntCantidadFinal || saldo.IntCantidadFinal > 0 || saldo.IntCantidadFinal < 0)

                                                        select new SaldoDetallado
                                                        {
                                                            Anyo = saldo.IntAno,
                                                            Periodo = saldo.IntPeriodo,
                                                            CodigoEmpresa = saldo.IntEmpresa,
                                                            CodigoProducto = producto.StrIdProducto,
                                                            NombreProducto = producto.StrDescripcion,
                                                            CodigoBodega = bodega.IntIdBodega,
                                                            NombreBodega = bodega.StrBodega,
                                                            Lote = saldo.StrLote,
                                                            Cantidad = saldo.IntCantidadFinal.HasValue ? saldo.IntCantidadFinal.Value : 0,
                                                            Costo = saldo.IntValorFinal.HasValue ? saldo.IntValorFinal.Value : 0,
                                                            CostoTotal = saldo.IntValorTotalFinal,
                                                            FechaVencimiento = lote.DatVencimiento,
                                                            FechaProducto = lote.DatProduccion,
                                                            CodigoUbicacion = datamaxmin.StrUbicacion,
                                                            NombreUbicacion = localiza.StrDescripcion,
                                                            RegistroInvima = producto.StrParam3,
                                                            CodigoProveedor = producto.StrProveedor,
                                                            NombreProveedor = terceros.StrNombre,
                                                        }).ToList();

                return saldos_producto;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el saldo de inventario por tipo de tercero.
        /// </summary>
        /// <param name="tipo_tercero">tipo_tercero</param>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <param name="calcula_precio">calcula_precio</param>
        /// <param name="codigo_usuario">codigo_usuario</param>
        /// <returns>Saldo de inventario por tipo de tercero.</returns>
        public List<SaldoDetallado> ObtenerProductosPorTipoTercero(string tipo_tercero, string codigo_producto, string codigo_transaccion, string codigo_tercero, bool calcula_precio, string codigo_usuario = "")
        {
            try
            {
                char separador = ',';
                List<string> lista_productos = Cl_Coleccion.ConvertirLista(codigo_producto, separador);
                TblTransacciones tran_doc = new TblTransacciones();
                List<SaldoDetallado> productos = new List<SaldoDetallado>();
                Ctrl_Ubicaciones ctrl_Ubicaciones = new Ctrl_Ubicaciones(autenticacion);
                Ctrl_Productos ctrl_Productos = new Ctrl_Productos(autenticacion);

                if (calcula_precio)
                {
                    Ctrl_Transacciones transaccion = new Ctrl_Transacciones(autenticacion);
                    tran_doc = transaccion.ConsultarTransaccion(autenticacion.App_Parametros.UsuarioCodigoEmpresa, codigo_transaccion);
                }

                int mes = Cl_Fecha.GetFecha().Month;
                int anyo = Cl_Fecha.GetFecha().Year;

                foreach (string item in lista_productos)
                {
                    List<SaldoDetallado> productos_tmp = (from saldo in context.Sp_Inventario(autenticacion.App_Parametros.UsuarioCodigoEmpresa.ToString(), anyo, mes, null, null, null, null, null, null, null)

                                                          join producto in context.TblProductos on saldo.StrIdProducto equals producto.StrIdProducto
                                                          join linea in context.TblLineas on producto.StrLinea equals linea.StrIdLinea

                                                          join maxmin in context.TblMaximoMinimo on new { U = saldo.StrIdProducto, D = saldo.IntBodega } equals new { U = maxmin.StrProducto, D = maxmin.IntBodega } into docu
                                                          from datamaxmin in docu.DefaultIfEmpty()

                                                          join bodega in context.TblBodegas on saldo.IntBodega equals bodega.IntIdBodega

                                                          where (saldo.StrIdProducto.ToUpper().StartsWith(item.ToUpper()) || codigo_producto.Equals("*"))
                                                              && (saldo.IntPeriodo == Cl_Fecha.GetFecha().Month) && (saldo.IntAno == Cl_Fecha.GetFecha().Year)
                                                              && (producto.IntVigente == 1)

                                                          select new SaldoDetallado
                                                          {
                                                              CodigoProducto = saldo.StrIdProducto,
                                                              NombreProducto = producto.StrDescripcion,
                                                              Costo = saldo.IntValorFinal.HasValue ? saldo.IntValorFinal.Value : 0,
                                                              Lote = saldo.StrLote,
                                                              Talla = saldo.StrTalla,
                                                              Color = saldo.StrColor,
                                                              RegistroInvima = producto.StrParam3,
                                                              CodigoBodega = saldo.IntBodega,
                                                              NombreBodega = bodega.StrBodega,
                                                              CodigoLinea = producto.StrLinea,
                                                              NombreLinea = linea.StrDescripcion,
                                                              DtoMaximoLinea = linea.IntDescuentoMax,
                                                              CodigoUbicacion = (datamaxmin != null) ? datamaxmin.StrUbicacion : "",
                                                              NombreUbicacion = (datamaxmin != null) ? ctrl_Ubicaciones.Consultar(datamaxmin.StrUbicacion).StrDescripcion : "",
                                                              Cantidad = (saldo.IntCantidadFinal.HasValue) ? saldo.IntCantidadFinal.Value : 0,
                                                              Anyo = (saldo.IntAno.HasValue) ? saldo.IntAno.Value : 0,
                                                              Periodo = (saldo.IntPeriodo.HasValue) ? saldo.IntPeriodo.Value : 0,
                                                              PrecioProducto = (calcula_precio) ? Convert.ToDecimal(ctrl_Productos.ProcesoPrecioVenta(producto, codigo_tercero, saldo.IntBodega, saldo.StrLote, saldo.StrTalla, saldo.StrColor, producto.StrUnidad, tran_doc).PrecioFinal) : ctrl_Productos.ConsultarPrecioProducto(producto, tipo_tercero)
                                                          }).ToList();

                    if (productos_tmp.Any())
                        productos.AddRange(productos_tmp);
                }

                string identificador_clic = string.Empty;
                identificador_clic = Cl_Texto.DatosAleatorios(10, 1);

                foreach (var item in productos.GroupBy(x => x.CodigoProducto))
                {
                    try
                    {
                        Ctrl_HistoricoClics clase_historico = new Ctrl_HistoricoClics(autenticacion);

                        clase_historico.AgregarReporteProductos(codigo_tercero, item.First().CodigoProducto, codigo_usuario, identificador_clic);
                    }
                    catch (Exception excepcion)
                    {
                        throw new ApplicationException(excepcion.Message, excepcion.InnerException);
                    }
                }

                return productos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion
    }
}
