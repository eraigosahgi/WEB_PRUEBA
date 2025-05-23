using HGICtrlGeneral;
using HGICtrlUtilidades;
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

        #endregion
    }
}
