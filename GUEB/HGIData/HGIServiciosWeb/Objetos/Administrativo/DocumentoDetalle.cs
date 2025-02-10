using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public class DocumentoDetalle
    {
        public short Empresa { get; set; }
        public string Transaccion { get; set; }
        public int Documento { get; set; }
        public string Talla { get; set; }
        public string Color { get; set; }
        public string Serie2 { get; set; }
        public string Producto { get; set; }
        public string Lote { get; set; }
        public string Bodega { get; set; }
        public string Serie { get; set; }
        public string Serie1 { get; set; }
        public int Id { get; set; }
        public decimal CantidadDocumento { get; set; }
        public decimal Cantidad { get; set; }
        public string Unidad { get; set; }
        public decimal Factor { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal ValorTotal { get; set; }
        public decimal PorcentajeDescuento { get; set; }
        public decimal ValorDescuento { get; set; }
        public decimal ValorIva { get; set; }
        public decimal ValorImpuesto1 { get; set; }
        public decimal ValorImpuesto2 { get; set; }
        public decimal ValorCosto { get; set; }
        public int DocumentoRerenciaD { get; set; }
        public decimal CostoAgregado { get; set; }
        public decimal ReteFte { get; set; }
        public decimal SaldoInicial { get; set; }
        public decimal ValorUnitarioSaldoI { get; set; }
        public decimal SaldoFinal { get; set; }
        public decimal ValorUnitarioSaldoF { get; set; }
        public System.Nullable<System.DateTime> Fecha1 { get; set; }
        public System.Nullable<System.DateTime> Fecha2 { get; set; }
        public string Sucursal { get; set; }
        public string CentroCosto { get; set; }
        public string SubcentroCosto { get; set; }
        public string Descripcion1 { get; set; }
        public string Tercero { get; set; }
        public string Vinculado { get; set; }
        public string Vendedor { get; set; }
        public short Tipo { get; set; }
        public Error Error { get; set; }
        public string Serie3 { get; set; }
        public System.Guid IdSeguridad { get; set; }
        public bool ProductoGratis { get; set; }
        public string CodigoUbicacion { get; set; }
        public decimal ValorBaseImpuesto { get; set; }
        public string ProductoDescripcion { get; set; }
        public string ActivoFijo { get; set; }
        public bool RegistroTransporte { get; set; }


        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblDetalleDocumentos">objeto de base de datos</param>
        /// <returns type="DocumentoDetalle">objeto de servicios</returns>
        public DocumentoDetalle Convertir(TblDetalleDocumentos objeto_bd)
        {
            try
            {
                DocumentoDetalle retorno = new DocumentoDetalle();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblDetalleDocumentos"));

                retorno.Empresa = objeto_bd.IntEmpresa;
                retorno.Transaccion = objeto_bd.IntTransaccion;
                retorno.Documento = objeto_bd.IntDocumento;
                retorno.Producto = objeto_bd.StrProducto;
                retorno.ProductoDescripcion = (objeto_bd.TblProductos != null) ? objeto_bd.TblProductos.StrDescripcion : string.Empty;
                retorno.Lote = objeto_bd.StrLote;
                retorno.Bodega = objeto_bd.IntBodega;
                retorno.Serie = objeto_bd.StrSerie;
                retorno.Serie1 = objeto_bd.StrSerie1;
                retorno.Id = objeto_bd.IntId;
                retorno.CantidadDocumento = objeto_bd.IntCantidadDoc;
                retorno.Cantidad = objeto_bd.IntCantidad;
                retorno.Unidad = objeto_bd.StrUnidad;
                retorno.Factor = objeto_bd.IntFactor;
                retorno.ValorUnitario = objeto_bd.IntValorUnitario;
                retorno.ValorTotal = objeto_bd.IntValorTotal;
                retorno.PorcentajeDescuento = objeto_bd.IntPorDescuento;
                retorno.ValorDescuento = objeto_bd.IntValorDescuento;
                retorno.ValorIva = objeto_bd.IntValorIva;
                retorno.ValorImpuesto1 = objeto_bd.IntVrImpuesto1;
                retorno.ValorImpuesto2 = objeto_bd.IntVrImpuesto2;
                retorno.ValorCosto = objeto_bd.IntValorCosto;
                retorno.DocumentoRerenciaD = objeto_bd.IntDocRefD;
                retorno.CostoAgregado = objeto_bd.IntCostoAgregado;
                retorno.ReteFte = objeto_bd.IntReteFte;
                retorno.SaldoInicial = objeto_bd.IntSaldoI;
                retorno.ValorUnitarioSaldoI = objeto_bd.IntVUSaldoI;
                retorno.SaldoFinal = objeto_bd.IntSaldoF;
                retorno.ValorUnitarioSaldoF = objeto_bd.IntVUSaldoF;
                retorno.Fecha1 = objeto_bd.DatFecha1;
                retorno.Fecha2 = objeto_bd.DatFecha2;
                retorno.Sucursal = objeto_bd.StrSucursal;
                retorno.CentroCosto = objeto_bd.StrCCosto;
                retorno.SubcentroCosto = objeto_bd.StrSubCCosto;
                retorno.Descripcion1 = objeto_bd.StrDescripcion1.FormatString();
                retorno.Tercero = objeto_bd.StrTercero;
                retorno.Vinculado = objeto_bd.StrVinculado;
                retorno.Vendedor = objeto_bd.StrVendedor;
                retorno.Tipo = objeto_bd.IntTipo;
                retorno.Color = objeto_bd.StrColor;
                retorno.Talla = objeto_bd.StrTalla;
                retorno.Serie2 = objeto_bd.StrSerie2;
                retorno.Serie3 = objeto_bd.StrSerie3;
                retorno.IdSeguridad = (objeto_bd.IdSeguridad != null) ? objeto_bd.IdSeguridad : Guid.Empty;
                retorno.ProductoGratis = objeto_bd.IntGratis;
                retorno.CodigoUbicacion = objeto_bd.StrUbicacion;
                retorno.ValorBaseImpuesto = objeto_bd.IntVlrBaseImpto;
                retorno.ActivoFijo = objeto_bd.StrActivoFijo;
                retorno.RegistroTransporte = objeto_bd.IntRegistroTransporte;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="objeto_ws" type="DocumentoDetalle">objeto de servicios</param>
        /// <returns type="TblDetalleDocumentos">objeto de base de datos</returns>
        public TblDetalleDocumentos Convertir(DocumentoDetalle objeto_ws)
        {
            try
            {
                TblDetalleDocumentos retorno = new TblDetalleDocumentos();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "DocumentoDetalle"));

                //objeto_ws.Validar();
               

                retorno.IntEmpresa = objeto_ws.Empresa;
                retorno.IntTransaccion = objeto_ws.Transaccion;
                retorno.IntDocumento = objeto_ws.Documento;
                retorno.StrProducto = objeto_ws.Producto;
                retorno.StrLote = objeto_ws.Lote;
                retorno.IntBodega = objeto_ws.Bodega;
                retorno.StrSerie = objeto_ws.Serie;
                retorno.StrSerie1 = (!string.IsNullOrWhiteSpace(objeto_ws.Serie1)) ? objeto_ws.Serie1 : "0";
                retorno.IntId = objeto_ws.Id;
                retorno.IntCantidadDoc = objeto_ws.CantidadDocumento;
                retorno.IntCantidad = objeto_ws.Cantidad;
                retorno.StrUnidad = objeto_ws.Unidad;
                retorno.IntFactor = objeto_ws.Factor;
                retorno.IntValorUnitario = objeto_ws.ValorUnitario;
                retorno.IntValorTotal = objeto_ws.ValorTotal;
                retorno.IntPorDescuento = objeto_ws.PorcentajeDescuento;
                retorno.IntValorDescuento = objeto_ws.ValorDescuento;
                retorno.IntValorIva = objeto_ws.ValorIva;
                retorno.IntVrImpuesto1 = objeto_ws.ValorImpuesto1;
                retorno.IntVrImpuesto2 = objeto_ws.ValorImpuesto2;
                retorno.IntValorCosto = objeto_ws.ValorCosto;
                retorno.IntDocRefD = objeto_ws.DocumentoRerenciaD;
                retorno.IntCostoAgregado = objeto_ws.CostoAgregado;
                retorno.IntReteFte = objeto_ws.ReteFte;
                retorno.IntSaldoI = objeto_ws.SaldoInicial;
                retorno.IntVUSaldoI = objeto_ws.ValorUnitarioSaldoI;
                retorno.IntSaldoF = objeto_ws.SaldoFinal;
                retorno.IntVUSaldoF = objeto_ws.ValorUnitarioSaldoF;
                retorno.DatFecha1 = objeto_ws.Fecha1;
                retorno.DatFecha2 = objeto_ws.Fecha2;
                retorno.StrSucursal = objeto_ws.Sucursal;
                retorno.StrCCosto = objeto_ws.CentroCosto;
                retorno.StrSubCCosto = objeto_ws.SubcentroCosto;
                retorno.StrDescripcion1 = objeto_ws.Descripcion1.FormatString();
                retorno.StrTercero = objeto_ws.Tercero;
                retorno.StrVinculado = objeto_ws.Vinculado;
                retorno.StrVendedor = objeto_ws.Vendedor;
                retorno.IntTipo = objeto_ws.Tipo;
                retorno.StrTalla = objeto_ws.Talla;
                retorno.StrColor = objeto_ws.Color;
                retorno.StrSerie2 = (!string.IsNullOrWhiteSpace(objeto_ws.Serie2)) ? objeto_ws.Serie2 : "0";
                retorno.StrSerie3 = (!string.IsNullOrWhiteSpace(objeto_ws.Serie3)) ? objeto_ws.Serie3 : "0";
                retorno.IdSeguridad = objeto_ws.IdSeguridad;
                retorno.IntGratis = objeto_ws.ProductoGratis;
                retorno.StrUbicacion = (!string.IsNullOrWhiteSpace(objeto_ws.CodigoUbicacion)) ? objeto_ws.CodigoUbicacion : "0";
                retorno.IntVlrBaseImpto = objeto_ws.ValorBaseImpuesto;
                retorno.StrActivoFijo = (!string.IsNullOrWhiteSpace(objeto_ws.ActivoFijo)) ? objeto_ws.ActivoFijo : "0";
                retorno.IntRegistroTransporte = objeto_ws.RegistroTransporte;
                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
