using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class CambioTurno
    {
        public int CodigoEmpresa { get; set; }
        public DateTime Fecha { get; set; }
        public int CodigoTurno { get; set; }
        public string Caja { get; set; }
        public string Dispensador { get; set; }
        public string CodigoProducto { get; set; }
        public string CodigoVendedor { get; set; }
        public decimal Inicial { get; set; }
        public decimal Final { get; set; }
        public decimal Calibracion { get; set; }
        public decimal Cantidad { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal ValorTotal { get; set; }
        public int IdTurno { get; set; }
        public short Cargar { get; set; }
        public short Cerrado { get; set; }
        public Guid IdSeguridad { get; set; }
        public Error Error { get; set; }

        #region Convertir
        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="datos_tbl">datos_tbl</param>
        /// <returns></returns>
        public CambioTurno Convertir(TblCambioTurno datos_tbl)
        {
            try
            {
                if (datos_tbl == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "datos_tbl", "TblCambioTurno"));

                CambioTurno obj = new CambioTurno();

                obj.CodigoEmpresa = datos_tbl.IntEmpresa;
                obj.Fecha = datos_tbl.DatFecha;
                obj.CodigoTurno = datos_tbl.IntTurno;
                obj.Caja = datos_tbl.StrCaja;
                obj.Dispensador = datos_tbl.StrDispensador;
                obj.CodigoProducto = datos_tbl.StrProducto;
                obj.CodigoVendedor = datos_tbl.StrVendedor;
                obj.Inicial = datos_tbl.IntInicial;
                obj.Final = datos_tbl.IntFinal;
                obj.Calibracion = datos_tbl.IntCalibracion;
                obj.Cantidad = datos_tbl.IntCantidad;
                obj.ValorUnitario = datos_tbl.IntVrUnitario;
                obj.ValorTotal = datos_tbl.IntVrTotal;
                obj.IdTurno = datos_tbl.IdTurno;
                obj.Cargar = datos_tbl.IntCargar;
                obj.Cerrado = datos_tbl.IntCerrado;
                obj.IdSeguridad = datos_tbl.IdSeguridad;

                return obj;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="datos_obj">datos_obj</param>
        /// <returns></returns>
        public TblCambioTurno Convertir(CambioTurno datos_obj)
        {
            try
            {
                if (datos_obj == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "datos_tbl", "CambioTurno"));

                TblCambioTurno datos_tbl = new TblCambioTurno();

                datos_tbl.IntEmpresa = datos_obj.CodigoEmpresa;
                datos_tbl.DatFecha = datos_obj.Fecha;
                datos_tbl.IntTurno = datos_obj.CodigoTurno;
                datos_tbl.StrCaja = datos_obj.Caja;
                datos_tbl.StrDispensador = datos_obj.Dispensador;
                datos_tbl.StrProducto = datos_obj.CodigoProducto;
                datos_tbl.StrVendedor = datos_obj.CodigoVendedor;
                datos_tbl.IntInicial = datos_obj.Inicial;
                datos_tbl.IntFinal = datos_obj.Final;
                datos_tbl.IntCalibracion = datos_obj.Calibracion;
                datos_tbl.IntCantidad = datos_obj.Cantidad;
                datos_tbl.IntVrUnitario = datos_obj.ValorUnitario;
                datos_tbl.IntVrTotal = datos_obj.ValorTotal;
                datos_tbl.IdTurno = datos_obj.IdTurno;
                datos_tbl.IntCargar = datos_obj.Cargar;
                datos_tbl.IntCerrado = datos_obj.Cerrado;
                datos_tbl.IdSeguridad = datos_obj.IdSeguridad;

                return datos_tbl;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion
        
    }
}
