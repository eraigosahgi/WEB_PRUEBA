using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ParametrosMovil
    {
        public short LoteSaldo { get; set; }
        public string LoteDescripcion { get; set; }
        public short TallaSaldo { get; set; }
        public string TallaDescripcion { get; set; }
        public short ColorSaldo { get; set; }
        public string ColorDescripcion { get; set; }
        public short Empresa { get; set; }
        public string SerieDescripcion { get; set; }
        public string SerieValidacion { get; set; }
        public string Serie1Descripcion { get; set; }
        public string Serie1Validacion { get; set; }
        public string Serie2Descripcion { get; set; }
        public string Serie2Validacion { get; set; }
        public string Serie3Descripcion { get; set; }
        public string Serie3Validacion { get; set; }
        public bool EdadPorFechaDocumento { get; set; }
        public short MovilCampo1 { get; set; }
        public short MovilCampo2 { get; set; }
        public short MovilCampo3 { get; set; }
        public short MovilCampo4 { get; set; }
        public string DescripcionParametro1 { get; set; }
        public string DescripcionParametro2 { get; set; }
        public string DescripcionParametro3 { get; set; }
        public string DescripcionParametro4 { get; set; }
        public string DescripcionParametro5 { get; set; }
        public string DescripcionParametro6 { get; set; }
        public string DescripcionDato1 { get; set; }
        public string DescripcionDato2 { get; set; }
        public string DescripcionDato3 { get; set; }
        public short MostrarSaldoCero { get; set; }
        public int TiempoSincronizacionGPS { get; set; }
        public bool EstadoPedidoMovil { get; set; }
        public short DecimalesCantidad { get; set; }

        /// convierte un objeto de base de datos a un objeto de servicios.
        /// </summary>
        /// <param name="empresa">objeto de servicios</param>
        /// <returns></returns>
        public ParametrosMovil Convertir(TblEmpresas objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "Tblobjeto_bds"));

                ParametrosMovil retorno = new ParametrosMovil();
                retorno.LoteSaldo = objeto_bd.IntInventarioLote;
                retorno.LoteDescripcion = objeto_bd.StrNombreLote;
                retorno.TallaSaldo = objeto_bd.IntInvTalla;
                retorno.TallaDescripcion = objeto_bd.StrInvDesTalla;
                retorno.ColorSaldo = objeto_bd.IntInvColor;
                retorno.ColorDescripcion = objeto_bd.StrInvDesColor;
                retorno.Empresa = objeto_bd.IntIdEmpresa;


                retorno.SerieDescripcion = (!string.IsNullOrEmpty(objeto_bd.StrDescSerie)) ? objeto_bd.StrDescSerie : "";
                retorno.SerieValidacion = (!string.IsNullOrEmpty(objeto_bd.StrValidaSerie)) ? objeto_bd.StrValidaSerie : "";

                retorno.Serie1Descripcion = (!string.IsNullOrEmpty(objeto_bd.StrDescSerie1)) ? objeto_bd.StrDescSerie1 : "";
                retorno.Serie1Validacion = (!string.IsNullOrEmpty(objeto_bd.StrValidaSerie1)) ? objeto_bd.StrValidaSerie1 : "";

                retorno.Serie2Descripcion = (!string.IsNullOrEmpty(objeto_bd.StrDescSerie2)) ? objeto_bd.StrDescSerie2 : "";
                retorno.Serie2Validacion = (!string.IsNullOrEmpty(objeto_bd.StrValidaSerie2)) ? objeto_bd.StrValidaSerie2 : "";

                retorno.Serie3Descripcion = (!string.IsNullOrEmpty(objeto_bd.StrDescSerie3)) ? objeto_bd.StrDescSerie3 : "";
                retorno.Serie3Validacion = (!string.IsNullOrEmpty(objeto_bd.StrValidaSerie3)) ? objeto_bd.StrValidaSerie3 : "";
                retorno.EdadPorFechaDocumento = (objeto_bd.BitEdadXFDoc.HasValue) ? objeto_bd.BitEdadXFDoc.Value : false;

                //Configuración de listas de precios y parametros disponibles/visibles para móvil
                retorno.MovilCampo1 = (objeto_bd.IntMovilCampo1.HasValue) ? objeto_bd.IntMovilCampo1.Value : (short)0;
                retorno.MovilCampo2 = (objeto_bd.IntMovilCampo2.HasValue) ? objeto_bd.IntMovilCampo2.Value : (short)0;
                retorno.MovilCampo3 = (objeto_bd.IntMovilCampo3.HasValue) ? objeto_bd.IntMovilCampo3.Value : (short)0;
                retorno.MovilCampo4 = (objeto_bd.IntMovilCampo4.HasValue) ? objeto_bd.IntMovilCampo4.Value : (short)0;

                //Descripción de los parametros de productos.
                retorno.DescripcionParametro1 = objeto_bd.StrProductoParametro1;
                retorno.DescripcionParametro2 = objeto_bd.StrProductoParametro2;
                retorno.DescripcionParametro3 = objeto_bd.StrProductoParametro3;
                retorno.DescripcionParametro4 = objeto_bd.StrProductoParametro4;
                retorno.DescripcionParametro5 = objeto_bd.StrProductoParametro5;
                retorno.DescripcionParametro6 = objeto_bd.StrProductoParametro6;

                retorno.DescripcionDato1 = objeto_bd.StrParam1Producto;
                retorno.DescripcionDato2 = objeto_bd.StrParam2Producto;
                retorno.DescripcionDato3 = objeto_bd.StrParam3Producto;

                retorno.MostrarSaldoCero = (objeto_bd.IntMostrarSaldoCero.HasValue) ? objeto_bd.IntMostrarSaldoCero.Value : (short)0;

                retorno.TiempoSincronizacionGPS = (objeto_bd.IntTiempoSincronizacion != null) ? objeto_bd.IntTiempoSincronizacion : 0;
                retorno.EstadoPedidoMovil = (objeto_bd.IntEstadoPedidoMovil != null) ? objeto_bd.IntEstadoPedidoMovil : false;

                retorno.DecimalesCantidad = objeto_bd.IntDecimalesCan;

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
        /// <param name="_objeto_serv" >objeto de servicios</param>
        /// <returns type="TblEmpresas">objeto de base de datos</returns>
        public TblEmpresas Convertir(ParametrosMovil objeto_ws)
        {
            try
            {
                TblEmpresas retorno = new TblEmpresas();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "ParametrosMovil"));


                retorno.IntInventarioLote = objeto_ws.LoteSaldo;
                retorno.StrNombreLote = objeto_ws.LoteDescripcion;
                retorno.IntInvTalla = objeto_ws.TallaSaldo;
                retorno.StrInvDesTalla = objeto_ws.TallaDescripcion;
                retorno.IntInvColor = objeto_ws.ColorSaldo;
                retorno.StrInvDesColor = objeto_ws.ColorDescripcion;
                retorno.IntIdEmpresa = objeto_ws.Empresa;
                retorno.BitEdadXFDoc = objeto_ws.EdadPorFechaDocumento;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
