using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Liquidacion
    {
        public string CodigoConcepto { get; set; }
        public int Documento { get; set; }
        public DateTime Fecha { get; set; }
        public decimal HorasW { get; set; }
        public decimal Horas { get; set; }
        public decimal Valor { get; set; }
        public decimal Saldo { get; set; }
        public decimal Cuota { get; set; }
        public decimal SaldoAnterior { get; set; }
        public string Sucursal { get; set; }
        public string CentroCosto { get; set; }
        public string SubcentroCosto { get; set; }
        public decimal Base { get; set; }
        public decimal Acumulado { get; set; }
        public decimal Tasa { get; set; }
        public short Origen { get; set; }
        public string Observaciones { get; set; }
        public Error Error { get; set; }
        public Concepto Concepto { get; set; }


        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblLiquidacion">objeto de base de datos</param>
        /// <returns type="Liquidacion">objeto de servicios</returns>
        public Liquidacion Convertir(TblLiquidacion objeto_bd, bool objeto_completo = false)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "liquidacion", "TblLiquidacion"));

                Liquidacion retorno = new Liquidacion();

                retorno.CodigoConcepto = objeto_bd.StrConcepto;
                retorno.Documento = objeto_bd.IntDocumento;
                retorno.Fecha = objeto_bd.DatFecha;
                retorno.HorasW = objeto_bd.IntHorasW;
                retorno.Horas = objeto_bd.intHoras;
                retorno.Valor = objeto_bd.intValor;
                retorno.Saldo = objeto_bd.IntSaldo;
                retorno.Cuota = objeto_bd.IntCuota;
                retorno.SaldoAnterior = objeto_bd.IntSaldoAnt;
                retorno.Sucursal = objeto_bd.StrSucursal;
                retorno.CentroCosto = objeto_bd.StrCCosto;
                retorno.SubcentroCosto = objeto_bd.StrSubCCosto;
                retorno.Base = objeto_bd.IntBase;
                retorno.Acumulado = objeto_bd.intAcu;
                retorno.Tasa = objeto_bd.IntTasa;
                retorno.Origen = objeto_bd.IntOrigen;
                retorno.Observaciones = objeto_bd.StrObservaciones;

                //if (objeto_completo)
                //{
                //    // obtiene los datos del concepto de nómina
                //    TblConceptosNom concepto = this.Obtener<TblConceptosNom>("StrIdConcepto", objeto_bd.StrConcepto);

                //    // asigna el concepto como objeto al objeto liquidación previa conversión
                //    if (concepto != null)
                //        retorno.Concepto = ConceptoBD.Convertir(concepto);
                //}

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
        /// <param name="objeto_ws" type="Liquidacion">objeto de servicios</param>
        /// <returns type="TblLiquidacion">objeto de base de datos</returns>
        public TblLiquidacion Convertir(Liquidacion objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "objeto_ws"));

                TblLiquidacion retorno = new TblLiquidacion();

                retorno.StrConcepto = objeto_ws.CodigoConcepto;
                retorno.IntDocumento = objeto_ws.Documento;
                retorno.DatFecha = objeto_ws.Fecha;
                retorno.IntHorasW = objeto_ws.HorasW;
                retorno.intHoras = objeto_ws.Horas;
                retorno.intValor = objeto_ws.Valor;
                retorno.IntSaldo = objeto_ws.Saldo;
                retorno.IntCuota = objeto_ws.Cuota;
                retorno.IntSaldoAnt = objeto_ws.SaldoAnterior;
                retorno.StrSucursal = objeto_ws.Sucursal;
                retorno.StrCCosto = objeto_ws.CentroCosto;
                retorno.StrSubCCosto = objeto_ws.SubcentroCosto;
                retorno.IntBase = objeto_ws.Base;
                retorno.intAcu = objeto_ws.Acumulado;
                retorno.IntTasa = objeto_ws.Tasa;
                retorno.IntOrigen = objeto_ws.Origen;
                retorno.StrObservaciones = objeto_ws.Observaciones;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
